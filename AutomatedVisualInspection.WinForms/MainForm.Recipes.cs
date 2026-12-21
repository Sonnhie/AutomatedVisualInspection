using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.WinForms.Forms;
using System.Diagnostics;

namespace AutomatedVisualInspection.WinForms;

public partial class MainForm
{
    private static readonly string RecipeDirectory = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "VisionQuest", "Recipes");
    private readonly InspectionRecipeStore _recipes = new(RecipeDirectory);
    private PartsInspector? _inspector;
    private InspectionRecipe? _loadedRecipe;
    private bool _inspectionBusy;
    private bool _closeAfterInspection;
    private int _TotalInspections;
    private int _TotalGood;
    private int _TotalNg;
    private decimal _TotalYield => _TotalInspections > 0 ? (decimal)_TotalGood / _TotalInspections : 0;
    private readonly Stopwatch _CycleTimer = new();

    private void InitializeRecipeInspection()
    {
        LastInspectionBox.SizeMode = PictureBoxSizeMode.Zoom;
        InspectionVerdictLbl.Text = "Waiting";
        InspectionDetailLbl.Text = "Start the live camera";
        panel1.BackColor = Color.FromArgb(34, 57, 111);
        InspectionVerdictLbl.ForeColor = InspectionDetailLbl.ForeColor = Color.White;
        BtnRecipeSetup.Click += OpenRecipeSetup;
        InspectBtn.Click += InspectSelectedPart;
        try
        {
            RefreshPartNumbers(InspectionRecipe.Part001.PartNumber);
        }
        catch (Exception ex)
        {
            ShowInspection(InspectionRecipe.Part001.PartNumber, new(InspectionVerdict.Review, Detail: ex.Message));
        }
    }

    private void RefreshPartNumbers(string selected)
    {
        var partNumbers = _recipes.PartNumbers();
        PartNumbercmb.Items.Clear();
        PartNumbercmb.Items.AddRange(partNumbers);
        PartNumbercmb.SelectedItem = selected;
    }

    private void OpenRecipeSetup(object? sender, EventArgs e)
    {
        EditRecipe(this, PartNumbercmb.SelectedItem as string);
    }

    private bool OpenTrainedModelRecipe(IWin32Window owner, string partNumber, string modelPath) =>
        EditRecipe(owner, partNumber, modelPath);

    private bool EditRecipe(IWin32Window owner, string? partNumber, string? candidateModelPath = null)
    {
        if (_inspectionBusy)
            return false;
        try
        {
            var recipe = partNumber is not null && _recipes.PartNumbers().Contains(partNumber)
                ? _recipes.Load(partNumber) : null;
            using var setup = new RecipeSetupForm(_recipes, recipe, CaptureRecipeReference,
                candidateModelPath, partNumber);
            var result = setup.ShowDialog(owner);
            string? saved = setup.SavedPartNumber;
            if (result == DialogResult.Retry && candidateModelPath is null)
            {
                using var newSetup = new RecipeSetupForm(_recipes, null, CaptureRecipeReference);
                result = newSetup.ShowDialog(owner);
                saved = newSetup.SavedPartNumber;
            }
            if (result != DialogResult.OK || saved is null)
                return false;

            _inspector?.Dispose();
            _inspector = null;
            _loadedRecipe = null;
            RefreshPartNumbers(saved);
            return true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(owner, ex.Message, "Recipe Setup", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return false;
        }
    }

    private byte[]? CaptureRecipeReference() =>
        _cameraService.IsConnected && PreviewTimer.Enabled ? _cameraService.CaptureFrame() : null;

    private async void InspectSelectedPart(object? sender, EventArgs e)
    {
        _CycleTimer.Reset();
        if (_inspectionBusy)
            return;
        if (PartNumbercmb.SelectedItem is not string partNumber)
        {
            ShowInspection(null, new(InspectionVerdict.Review, Detail: "Select a part number."));
            return;
        }
        if (!_cameraService.IsConnected || !PreviewTimer.Enabled)
        {
            ShowInspection(partNumber, new(InspectionVerdict.Review, Detail: "Connect and start the camera."));
            return;
        }
        
        _inspectionBusy = true;
        InspectBtn.Enabled = BtnRecipeSetup.Enabled = PartNumbercmb.Enabled = BtnTrainModel.Enabled =
            DatasetCaptureBtn.Enabled = false;
        InspectionVerdictLbl.Text = "Inspecting…";
        InspectionDetailLbl.Text = partNumber;
        panel1.BackColor = Color.FromArgb(34, 57, 111);

        try
        {
            byte[]? snapshot = _cameraService.CaptureFrame();
            if (snapshot is not { Length: > 0 })
            {
                ShowInspection(partNumber, new(InspectionVerdict.Review, Detail: "No camera frame was returned."));
                return;
            }

            _CycleTimer.Start();
            var (recipe, result) = await Task.Run(() =>
            {
                var selectedRecipe = _recipes.Load(partNumber);
                if (_inspector is null || !selectedRecipe.SameSettingsAs(_loadedRecipe))
                {
                    var replacement = new PartsInspector(selectedRecipe);
                    _inspector?.Dispose();
                    _inspector = replacement;
                    _loadedRecipe = selectedRecipe;
                }
                return (selectedRecipe, _inspector.Inspect(snapshot));
            });

            if (!IsDisposed && !Disposing)
                ShowInspection(recipe.PartNumber, result);
            Lbl_CycleTime.Text = $"{_CycleTimer.Elapsed.TotalSeconds:F2} sec";
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                ShowInspection(partNumber, new(InspectionVerdict.Review, Detail: ex.Message));
        }
        finally
        {
            _inspectionBusy = false;
            if (IsDisposed || Disposing)
                _inspector?.Dispose();
            else if (_closeAfterInspection)
                Close();
            else
                InspectBtn.Enabled = BtnRecipeSetup.Enabled = PartNumbercmb.Enabled = BtnTrainModel.Enabled =
                    DatasetCaptureBtn.Enabled = true;
        }
    }

    private void ShowInspection(string? partNumber, InspectionResult result)
    {
        
        Image? replacement = null;
        if (result.Preview is { } bytes)
        {
            using var stream = new MemoryStream(bytes);
            using var decoded = Image.FromStream(stream);
            replacement = new Bitmap(decoded);
        }

        var oldImage = LastInspectionBox.Image;
        LastInspectionBox.Image = replacement;
        oldImage?.Dispose();

        var (text, background) = result.Verdict switch
        {
            InspectionVerdict.Good => ("GOOD", Color.FromArgb(23, 97, 55)),
            InspectionVerdict.Ng => ("NG", Color.FromArgb(145, 32, 42)),
            _ => ("REVIEW", Color.FromArgb(146, 94, 20))
        };
        panel1.BackColor = background;
        InspectionVerdictLbl.Text = text;
        string detail = result.Detail ?? (result.Verdict == InspectionVerdict.Ng
            ? $" {result.Score:P1}"
            : $"Score {result.Score:P1}");
        InspectionDetailLbl.Text = partNumber is null ? detail : $"{partNumber} · {detail}";
        Lbl_DefectName.Text = result.DefectName ?? string.Empty;

        if (result.Verdict == InspectionVerdict.Good)
            _TotalGood++;
        else if (result.Verdict == InspectionVerdict.Ng)
            _TotalNg++;
        _TotalInspections++;
        Lbl_TotalInspected.Text = _TotalInspections.ToString();
        Lbl_Good.Text = _TotalGood.ToString();
        Lbl_NG.Text = _TotalNg.ToString();
        Lbl_Yield.Text = _TotalYield.ToString("P1");
        _CycleTimer.Stop();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_inspectionBusy && e.CloseReason == CloseReason.UserClosing)
        {
            _closeAfterInspection = true;
            e.Cancel = true;
        }
        base.OnFormClosing(e);
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        StopPreview();
        ReplaceFrameImage(null);
        if (!_inspectionBusy)
            _inspector?.Dispose();
        LastInspectionBox.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
