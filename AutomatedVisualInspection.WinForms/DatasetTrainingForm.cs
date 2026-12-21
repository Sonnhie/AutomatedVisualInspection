using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Vision.Training;

namespace AutomatedVisualInspection.WinForms;

public partial class DatasetTrainingForm : Form
{
    private readonly string? _datasetRoot;
    private readonly Func<IWin32Window, string, string, bool>? _openCandidateRecipe;
    private readonly Dictionary<string, PartTrainingState> _states = new(StringComparer.Ordinal);
    private bool _busy;
    private PartTrainingState? CurrentState =>
        TryReadPartNumber() is { } part ? _states.GetValueOrDefault(part) : null;

    public DatasetTrainingForm()
    {
        InitializeComponent();
        ConfigureControls();
        UpdateButtons();
    }

    public DatasetTrainingForm(IEnumerable<string> partNumbers, string? selectedPartNumber, string? datasetRoot)
        : this(partNumbers, selectedPartNumber, datasetRoot, null)
    {
    }

    internal DatasetTrainingForm(IEnumerable<string> partNumbers, string? selectedPartNumber, string? datasetRoot,
        Func<IWin32Window, string, string, bool>? openCandidateRecipe) : this()
    {
        _datasetRoot = datasetRoot;
        _openCandidateRecipe = openCandidateRecipe;
        CmbPartNumber.Items.AddRange(partNumbers.ToArray());
        CmbPartNumber.Text = selectedPartNumber ?? "";
        ShowSelectedPart();
    }

    private void ConfigureControls()
    {
        StartPosition = FormStartPosition.CenterParent;
        CmbPartNumber.DrawMode = DrawMode.Normal;
        CmbPartNumber.DropDownStyle = ComboBoxStyle.DropDown;
        CmbPartNumber.ForeColor = Color.White;
        CmbPartNumber.MaxLength = 64;
        CmbPartNumber.TextChanged += (_, _) => ShowSelectedPart();
        TxtBoxFolderPath.TextChanged += (_, _) => UpdateButtons();
        label2.Text = "Part number (select or type)";
        label11.Text = "Epochs";
        numericUpDown1.Minimum = 1;
        numericUpDown1.Maximum = 1000;
        numericUpDown1.Value = 30;
        numericUpDown2.Minimum = 64;
        numericUpDown2.Maximum = 2048;
        numericUpDown2.Increment = 32;
        numericUpDown2.Value = 320;
        richTextBox1.ForeColor = Color.FromArgb(241, 246, 255);
        label10.AutoSize = false;
        label10.AutoEllipsis = true;
        label10.Size = new Size(panel2.Width - 6, panel2.Height - 2);
        DatasetView.ReadOnly = true;

        var close = new Button
        {
            Text = "Close", Dock = DockStyle.Right, Width = 82, FlatStyle = FlatStyle.Flat, ForeColor = Color.White
        };
        close.Click += (_, _) => Close();
        HeaderPanel.Controls.Add(close);
        button5.Click += TrainModel_Click;
        button3.Click += ValidateModel_Click;
        button4.Click += UseModel_Click;
        ConfigureDetectionControls();
    }

    private void HeaderPanel_MouseDown(object sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left)
            return;
        HeaderPanel.Capture = false;
        Message drag = Message.Create(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
        WndProc(ref drag);
    }

    private string? TryReadPartNumber()
    {
        try { return InspectionRecipeStore.NormalizePartNumber(CmbPartNumber.Text); }
        catch (InvalidDataException) { return null; }
    }

    private void BtnBrowseDataset_Click(object sender, EventArgs e)
    {
        if (folderBrowserDialog1.ShowDialog(this) != DialogResult.OK)
            return;
        TxtBoxFolderPath.Text = folderBrowserDialog1.SelectedPath;
        LblStatus.Text = "Folder selected. Click Import Dataset.";
    }

    private async void BtnImport_Click(object sender, EventArgs e)
    {
        if (IsDetectionMode)
        {
            await ImportDetectionAsync();
            return;
        }
        if (TryReadPartNumber() is not string part || _datasetRoot is not string root ||
            string.IsNullOrWhiteSpace(TxtBoxFolderPath.Text))
            return;

        string source = TxtBoxFolderPath.Text;
        SetBusy(true);
        LblStatus.Text = "Importing dataset…";
        try
        {
            var dataset = await Task.Run(() =>
                DatasetImporter.CopyDataset(source, Path.Combine(root, "Imported", part)));
            _states[part] = new PartTrainingState(source, dataset);
            ShowSelectedPart();
            AppendLog($"Imported {dataset.Folder}");
            AppendLog($"Classes  {string.Join(", ", dataset.Classes)}");
        }
        catch (Exception ex)
        {
            LblStatus.Text = "Import failed. See the log.";
            AppendLog(ex.Message);
        }
        finally { SetBusy(false); }
    }

    private async void TrainModel_Click(object? sender, EventArgs e)
    {
        if (_busy || TryReadPartNumber() is not string part)
            return;

        if (IsDetectionMode)
        {
            if (ActiveDetectionState is { } detection && _datasetRoot is { } root)
            {
                await RunTrainingJobAsync("YOLO detector ready", async (epochs, imageSize, progress) =>
                {
                    detection.Candidate = await DetectorTraining.RunAsync(root, part, detection.Dataset, epochs, imageSize, progress);
                    detection.Validation = null;
                    ShowDetectorCandidate(detection);
                });
            }
            return;
        }

        if (CurrentState is not { } state || state.Source != TxtBoxFolderPath.Text)
            return;
        await RunTrainingJobAsync("ONNX candidate ready", async (epochs, imageSize, progress) =>
        {
            state.ModelPath = await ClassifierTraining.RunAsync(state.Dataset, part, epochs, imageSize, progress);
            state.Validation = null;
            ShowCandidate(state);
        });
    }

    private async Task RunTrainingJobAsync(string success, Func<int, int, IProgress<TrainingUpdate>, Task> train)
    {
        int epochs = (int)numericUpDown1.Value;
        int imageSize = (int)numericUpDown2.Value;
        if (imageSize % 32 != 0)
        {
            label7.Text = "Use an image size divisible by 32.";
            return;
        }

        SetBusy(true);
        label7.Text = "Starting training…";
        ResetProgress(epochs, $"0/{epochs} epochs");
        richTextBox1.Clear();
        var output = new Progress<TrainingUpdate>(update =>
        {
            if (!_busy || IsDisposed || Disposing)
                return;
            if (update.Epoch is int epoch)
            {
                progressBar1.Value = Math.Max(progressBar1.Value, Math.Min(epoch, epochs));
                label8.Text = $"{progressBar1.Value}/{epochs} epochs";
                label7.Text = epoch >= epochs ? "Exporting ONNX…" : "Training…";
            }
            else if (update.Message is { } message)
                AppendLog(message);
        });

        try
        {
            await train(epochs, imageSize, output);
            progressBar1.Value = epochs;
            label8.Text = $"{epochs}/{epochs} epochs";
            label7.Text = success;
        }
        catch (Exception ex)
        {
            label7.Text = "Training failed. See the log.";
            AppendLog(ex.Message);
        }
        finally { SetBusy(false); }
    }

    private async void ValidateModel_Click(object? sender, EventArgs e)
    {
        if (IsDetectionMode)
        {
            await ValidateDetectorAsync();
            return;
        }
        if (CurrentState is not { ModelPath: { } path } state)
            return;
        SetBusy(true);
        label7.Text = "Validating exported ONNX…";
        int total = state.Dataset.ValGood + state.Dataset.ValNg;
        ResetProgress(total, $"0/{total} images");
        var progress = new Progress<int>(done =>
        {
            progressBar1.Value = done;
            label8.Text = $"{done}/{total} images";
        });
        try
        {
            var result = await Task.Run(() => CandidateValidator.Validate(state.Dataset, path, progress));
            state.Validation = result;
            ShowCandidate(state);
            label7.Text = "Validation complete";
            AppendLog($"Validation  {result.Correct}/{result.Total} correct · " +
                $"{result.FalseGood} false GOOD · {result.FalseNg} false NG · {result.WrongDefect} wrong defect class");
        }
        catch (Exception ex)
        {
            state.Validation = null;
            ShowCandidate(state);
            label7.Text = "Validation failed. See the log.";
            AppendLog(ex.Message);
        }
        finally { SetBusy(false); }
    }

    private void UseModel_Click(object? sender, EventArgs e)
    {
        if (IsDetectionMode)
        {
            OpenDetectionResults();
            return;
        }
        if (TryReadPartNumber() is not string part || CurrentState is not { ModelPath: { } path } state)
            return;
        if (_openCandidateRecipe?.Invoke(this, part, path) == true)
            ShowCandidate(state, $"Recipe saved for {part}.");
    }

    private void ShowSelectedPart()
    {
        ApplyTrainingMode();
        if (IsDetectionMode)
        {
            ShowSelectedDetection();
            return;
        }
        var state = CurrentState;
        TxtBoxFolderPath.Text = state?.Source ?? "";
        DatasetView.Rows.Clear();
        if (state is not null)
        {
            var dataset = state.Dataset;
            DatasetView.Rows.Add("Train", dataset.TrainGood, dataset.TrainNg, dataset.TrainGood + dataset.TrainNg);
            DatasetView.Rows.Add("Validation", dataset.ValGood, dataset.ValNg, dataset.ValGood + dataset.ValNg);
            LblStatus.Text = $"Imported {Path.GetFileName(dataset.Folder)} · {dataset.Classes.Count} classes";
        }
        else
            LblStatus.Text = "Browse to a dataset folder for this part.";
        ShowCandidate(state);
        ResetProgress((int)numericUpDown1.Value, $"0/{numericUpDown1.Value} epochs");
        label7.Text = state is null ? "Import a dataset to train" : "Ready to train";
        UpdateButtons();
    }

    private void ShowCandidate(PartTrainingState? state, string? message = null)
    {
        label10.Text = state?.ModelPath ?? "No candidate for this dataset";
        label9.Text = message ?? (state?.Validation is { } result
            ? $"{result.Correct}/{result.Total} correct · {result.FalseGood} false GOOD · " +
              $"{result.FalseNg} false NG · {result.WrongDefect} wrong defect class"
            : "Run Validate Model to measure the candidate on your validation crops.");
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        _trainingMode.Enabled = !_busy;
        CmbPartNumber.Enabled = numericUpDown1.Enabled = numericUpDown2.Enabled = !_busy;
        if (IsDetectionMode)
        {
            UpdateDetectionButtons();
            return;
        }
        var state = CurrentState;
        BtnBrowseDataset.Enabled = !_busy && TryReadPartNumber() is not null;
        BtnImport.Enabled = BtnBrowseDataset.Enabled && _datasetRoot is not null &&
            !string.IsNullOrWhiteSpace(TxtBoxFolderPath.Text);
        // If another source was browsed, require importing it before starting a job.
        bool active = !_busy && state is not null && state.Source == TxtBoxFolderPath.Text;
        button5.Enabled = active;
        button3.Enabled = active && File.Exists(state!.ModelPath);
        button4.Enabled = button3.Enabled && _openCandidateRecipe is not null;
    }

    private void ResetProgress(int maximum, string text)
    {
        progressBar1.Style = ProgressBarStyle.Blocks;
        progressBar1.Value = 0;
        progressBar1.Maximum = maximum;
        label8.Text = text;
    }

    private void AppendLog(string line)
    {
        richTextBox1.AppendText(line + Environment.NewLine);
        richTextBox1.ScrollToCaret();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_busy && e.CloseReason == CloseReason.UserClosing)
            e.Cancel = true;
        base.OnFormClosing(e);
    }

    private sealed record PartTrainingState(string Source, ImportedDataset Dataset)
    {
        public string? ModelPath { get; set; }
        public CandidateValidation? Validation { get; set; }
    }
}
