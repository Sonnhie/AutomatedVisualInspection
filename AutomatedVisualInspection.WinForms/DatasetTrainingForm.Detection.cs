using System.Diagnostics;

namespace AutomatedVisualInspection.WinForms;

public partial class DatasetTrainingForm
{
    private readonly ComboBox _trainingMode = new() { DropDownStyle = ComboBoxStyle.DropDownList, Width = 200 };
    private readonly TableLayoutPanel _detectionInputs = new() { ColumnCount = 3, RowCount = 4 };
    private readonly TextBox _trainExport = new();
    private readonly TextBox _valExport = new();
    private readonly TextBox _trainPhotos = new();
    private readonly TextBox _valPhotos = new();
    private readonly decimal[] _imageSizes = [320, 640];
    private readonly Dictionary<string, DetectionTrainingState> _detectionStates = new(StringComparer.Ordinal);
    private Rectangle _classificationGridBounds;

    private bool IsDetectionMode => _trainingMode.SelectedIndex == 1;
    private DetectionTrainingState? CurrentDetectionState =>
        TryReadPartNumber() is { } part ? _detectionStates.GetValueOrDefault(part) : null;
    private DetectionTrainingState? ActiveDetectionState =>
        CurrentDetectionState is { } state && state.Sources == ReadDetectionSources() && File.Exists(state.Dataset.DataPath)
            ? state : null;

    private void ConfigureDetectionControls()
    {
        var modeLabel = new Label
        {
            AutoSize = true, Text = "Training mode", Font = label2.Font, ForeColor = label2.ForeColor,
            Location = new Point(CmbPartNumber.Right + 24, label2.Top)
        };
        _trainingMode.Location = new Point(modeLabel.Left, CmbPartNumber.Top);
        _trainingMode.BackColor = TxtBoxFolderPath.BackColor;
        _trainingMode.ForeColor = TxtBoxFolderPath.ForeColor;
        _trainingMode.AccessibleName = modeLabel.Text;
        _trainingMode.Items.AddRange(["Classification", "Detection"]);
        _trainingMode.SelectedIndex = 0;
        Controls.Add(modeLabel);
        Controls.Add(_trainingMode);

        _classificationGridBounds = DatasetView.Bounds;
        _detectionInputs.SetBounds(DatasetView.Left, label3.Top - 5, DatasetView.Width, 149);
        _detectionInputs.ColumnStyles.Add(new(SizeType.Absolute, 116));
        _detectionInputs.ColumnStyles.Add(new(SizeType.Percent, 100));
        _detectionInputs.ColumnStyles.Add(new(SizeType.Absolute, BtnBrowseDataset.Width + 4));
        AddDetectionInput(0, "Train export", _trainExport, originals: false);
        AddDetectionInput(1, "Val export", _valExport, originals: false);
        AddDetectionInput(2, "Train photos", _trainPhotos, originals: true);
        AddDetectionInput(3, "Val photos", _valPhotos, originals: true);
        _detectionInputs.Visible = false;
        groupBox1.Controls.Add(_detectionInputs);

        _trainingMode.SelectedIndexChanged += (_, _) =>
        {
            numericUpDown2.Value = _imageSizes[_trainingMode.SelectedIndex];
            ShowSelectedPart();
        };
        numericUpDown2.ValueChanged += (_, _) => _imageSizes[_trainingMode.SelectedIndex] = numericUpDown2.Value;
    }

    private void AddDetectionInput(int row, string title, TextBox input, bool originals)
    {
        var label = new Label { Text = title, Font = label3.Font, Anchor = AnchorStyles.Left, AutoSize = true };
        input.Font = TxtBoxFolderPath.Font;
        input.BackColor = TxtBoxFolderPath.BackColor;
        input.ForeColor = TxtBoxFolderPath.ForeColor;
        input.BorderStyle = TxtBoxFolderPath.BorderStyle;
        input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        input.PlaceholderText = originals ? "Optional for annotation-only exports" : "CVAT ZIP or extracted folder path";
        input.AccessibleName = title;
        input.TextChanged += (_, _) => UpdateButtons();
        var browse = new Button
        {
            Text = BtnBrowseDataset.Text, Dock = DockStyle.Fill, Font = BtnBrowseDataset.Font,
            BackColor = BtnBrowseDataset.BackColor, ForeColor = BtnBrowseDataset.ForeColor, FlatStyle = FlatStyle.Flat,
            AccessibleName = $"Browse {title.ToLowerInvariant()}"
        };
        browse.FlatAppearance.BorderColor = BtnBrowseDataset.FlatAppearance.BorderColor;
        browse.Click += (_, _) => BrowseDetectionInput(input, title, originals);
        _detectionInputs.RowStyles.Add(new(SizeType.Percent, 25));
        _detectionInputs.Controls.Add(label, 0, row);
        _detectionInputs.Controls.Add(input, 1, row);
        _detectionInputs.Controls.Add(browse, 2, row);
    }

    private void BrowseDetectionInput(TextBox input, string title, bool originals)
    {
        if (originals)
        {
            using var folders = new FolderBrowserDialog { Description = $"Choose the original {title.ToLowerInvariant()}" };
            if (folders.ShowDialog(this) == DialogResult.OK)
                input.Text = folders.SelectedPath;
        }
        else
        {
            using var files = new OpenFileDialog { Title = $"Select the CVAT {title.ToLowerInvariant()}", Filter = "CVAT ZIP (*.zip)|*.zip" };
            if (files.ShowDialog(this) == DialogResult.OK)
                input.Text = files.FileName;
        }
    }

    private DetectionSources ReadDetectionSources() =>
        new(_trainExport.Text.Trim(), _valExport.Text.Trim(), _trainPhotos.Text.Trim(), _valPhotos.Text.Trim());

    private void ApplyTrainingMode()
    {
        bool detection = IsDetectionMode;
        _detectionInputs.Visible = detection;
        BtnBrowseDataset.Visible = TxtBoxFolderPath.Visible = label3.Visible = !detection;
        DatasetView.Bounds = detection
            ? Rectangle.FromLTRB(_classificationGridBounds.Left, _detectionInputs.Bottom + 6,
                _classificationGridBounds.Right, _classificationGridBounds.Bottom)
            : _classificationGridBounds;
        Good.HeaderText = detection ? "No Boxes" : "Good";
        NG.HeaderText = detection ? "Defect Boxes" : "NG";
        Total.HeaderText = detection ? "Images" : "Total";
        groupBox1.Text = detection ? "Import CVAT Dataset" : "Import Dataset";
        groupBox3.Text = detection ? "Detector Model" : "Candidate Model";
        button4.Text = detection ? "Open Results" : "Use Model";
    }

    private void ShowSelectedDetection()
    {
        var state = CurrentDetectionState;
        _trainExport.Text = state?.Sources.Train ?? "";
        _valExport.Text = state?.Sources.Val ?? "";
        _trainPhotos.Text = state?.Sources.TrainImages ?? "";
        _valPhotos.Text = state?.Sources.ValImages ?? "";
        DatasetView.Rows.Clear();
        if (state is not null)
        {
            var summary = state.Dataset.Summary;
            DatasetView.Rows.Add("Train", summary.Train.Backgrounds, summary.Train.Boxes, summary.Train.Images);
            DatasetView.Rows.Add("Validation", summary.Val.Backgrounds, summary.Val.Boxes, summary.Val.Images);
            LblStatus.Text = $"CVAT imported · {summary.Classes.Count} defect classes";
        }
        else
            LblStatus.Text = "Choose the Train and Val CVAT exports.";
        ShowDetectorCandidate(state);
        ResetProgress((int)numericUpDown1.Value, $"0/{numericUpDown1.Value} epochs");
        label7.Text = state is null ? "Import a dataset to train" : "Ready to train";
        UpdateButtons();
    }

    private async Task ImportDetectionAsync()
    {
        var sources = ReadDetectionSources();
        if (_busy || TryReadPartNumber() is not { } part || _datasetRoot is not { } root ||
            sources.Train.Length == 0 || sources.Val.Length == 0)
            return;
        SetBusy(true);
        LblStatus.Text = "Checking CVAT exports…";
        progressBar1.Style = ProgressBarStyle.Marquee;
        label8.Text = "";
        label7.Text = "Importing dataset…";
        richTextBox1.Clear();
        try
        {
            var dataset = await DetectorTraining.ImportAsync(root, part, sources, new Progress<string>(AppendLog));
            _detectionStates[part] = new(sources, dataset);
            ShowSelectedDetection();
            foreach (var (id, name) in dataset.Summary.Classes)
            {
                if (dataset.Summary.Train.ClassBoxes.GetValueOrDefault(id) == 0 ||
                    dataset.Summary.Val.ClassBoxes.GetValueOrDefault(id) == 0)
                    AppendLog($"{name} has zero boxes in at least one split. Check its coverage before relying on validation.");
            }
        }
        catch (Exception ex)
        {
            LblStatus.Text = "Import failed. See the log.";
            label7.Text = "Import failed";
            AppendLog(ex.Message);
        }
        finally
        {
            ResetProgress((int)numericUpDown1.Value, $"0/{numericUpDown1.Value} epochs");
            SetBusy(false);
        }
    }

    private async Task ValidateDetectorAsync()
    {
        if (_busy || ActiveDetectionState is not { Candidate: { } candidate } state)
            return;
        SetBusy(true);
        label7.Text = "Validating and saving previews…";
        label8.Text = "";
        progressBar1.Style = ProgressBarStyle.Marquee;
        try
        {
            state.Validation = await DetectorTraining.ValidateAsync(state.Dataset, candidate, new Progress<string>(AppendLog));
            label7.Text = "Validation previews ready";
            ShowDetectorCandidate(state);
        }
        catch (Exception ex)
        {
            label7.Text = "Validation failed. See the log.";
            AppendLog(ex.Message);
        }
        finally
        {
            progressBar1.Style = ProgressBarStyle.Blocks;
            SetBusy(false);
        }
    }

    private void ShowDetectorCandidate(DetectionTrainingState? state)
    {
        label10.Text = state?.Candidate?.OnnxPath ?? "No detector for this dataset";
        label9.Text = state?.Validation is { Metrics: { } metrics }
            ? $"Precision {Percent(metrics.Precision)} · Recall {Percent(metrics.Recall)} · " +
              $"mAP50 {Percent(metrics.Map50)} · mAP50–95 {Percent(metrics.Map50To95)}"
            : "Validate Model saves boxed previews for the validation images.";

        static string Percent(double? value) => value?.ToString("P1") ?? "—";
    }

    private void OpenDetectionResults()
    {
        if (ActiveDetectionState is not { Candidate: { } candidate } state)
            return;
        string folder = state.Validation?.PreviewFolder ?? candidate.Folder;
        try
        {
            if (!Directory.Exists(folder))
                throw new DirectoryNotFoundException(folder);
            Process.Start(new ProcessStartInfo(folder) { UseShellExecute = true })?.Dispose();
        }
        catch (Exception ex)
        {
            label7.Text = "Could not open the results folder.";
            AppendLog(ex.Message);
        }
    }

    private void UpdateDetectionButtons()
    {
        var sources = ReadDetectionSources();
        _detectionInputs.Enabled = !_busy && TryReadPartNumber() is not null;
        BtnImport.Enabled = _detectionInputs.Enabled && _datasetRoot is not null &&
            sources.Train.Length > 0 && sources.Val.Length > 0;
        var state = ActiveDetectionState;
        button5.Enabled = !_busy && state is not null;
        button3.Enabled = button4.Enabled = button5.Enabled && File.Exists(state?.Candidate?.Checkpoint);
    }

    private sealed record DetectionTrainingState(DetectionSources Sources, ImportedDetectionDataset Dataset)
    {
        public DetectionCandidate? Candidate { get; set; }
        public DetectionValidation? Validation { get; set; }
    }
}
