using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.WinForms;

public partial class MainForm
{
    private readonly Dictionary<string, IInspectionRecipe> _inspectionRecipes =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["PART-001"] = new Part001Recipe()
        };

    private bool _inspectionBusy;
    private bool _closeAfterInspection;

    private void InitializeRecipeInspection()
    {
        LastInspectionBox.SizeMode = PictureBoxSizeMode.Zoom;
        InspectionVerdictLbl.ForeColor = InspectionDetailLbl.ForeColor = Color.White;
        InspectPart001Btn.Text = "Inspect";

        foreach (string partNumber in _inspectionRecipes.Keys)
        {
            if (!PartNumbercmb.Items.Contains(partNumber))
                PartNumbercmb.Items.Add(partNumber);
        }

        PartNumbercmb.SelectedIndex = -1;
        PartNumbercmb.SelectedIndexChanged += (_, _) => UpdateRecipeSelection();
        InspectPart001Btn.Click += InspectSelectedPartBtn_Click;
        UpdateRecipeSelection();
    }

    private (string PartNumber, IInspectionRecipe Recipe)? SelectedRecipe()
    {
        if (PartNumbercmb.SelectedItem is string partNumber &&
            _inspectionRecipes.TryGetValue(partNumber, out var recipe))
        {
            return (partNumber, recipe);
        }
        return null;
    }

    private void UpdateRecipeSelection()
    {
        if (_inspectionBusy)
            return;

        var selected = SelectedRecipe();
        InspectPart001Btn.Enabled = selected is not null;
        ReplaceInspectionImage(null);

        if (selected is { } entry)
        {
            SetResultStatus("Waiting", $"Ready to inspect {entry.PartNumber}", Color.FromArgb(34, 57, 111));
        }
        else if (PartNumbercmb.SelectedItem is string unavailable)
        {
            SetResultStatus("REVIEW", $"No inspection recipe for {unavailable}", Color.FromArgb(146, 94, 20));
        }
        else
        {
            SetResultStatus("Waiting", "Select a part number", Color.FromArgb(34, 57, 111));
        }
    }

    private async void InspectSelectedPartBtn_Click(object? sender, EventArgs e)
    {
        if (_inspectionBusy || SelectedRecipe() is not { } selected)
            return;
        if (!_cameraService.IsConnected || !PreviewTimer.Enabled)
        {
            ShowInspection(selected.PartNumber, new(InspectionStatus.Review, Detail: "Connect and start the camera."));
            return;
        }

        _inspectionBusy = true;
        InspectPart001Btn.Enabled = false;
        PartNumbercmb.Enabled = false;
        SetResultStatus("Inspecting…", selected.PartNumber, Color.FromArgb(34, 57, 111));

        try
        {
            byte[]? snapshot = _cameraService.CaptureFrame();
            if (snapshot is not { Length: > 0 })
            {
                ShowInspection(selected.PartNumber, new(InspectionStatus.Review, Detail: "No camera frame was returned."));
                return;
            }

            // Both the recipe and the frame are captured before the background work starts.
            var result = await Task.Run(() => selected.Recipe.Inspect(snapshot));
            if (!IsDisposed && !Disposing)
                ShowInspection(selected.PartNumber, result);
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                ShowInspection(selected.PartNumber, new(InspectionStatus.Review, Detail: ex.Message));
        }
        finally
        {
            _inspectionBusy = false;
            if (IsDisposed || Disposing)
                DisposeRecipes();
            else if (_closeAfterInspection)
                Close();
            else
            {
                PartNumbercmb.Enabled = true;
                InspectPart001Btn.Enabled = SelectedRecipe() is not null;
            }
        }
    }

    private void ShowInspection(string partNumber, InspectionResult result)
    {
        ReplaceInspectionImage(result.Preview);
        var (text, color) = result.Status switch
        {
            InspectionStatus.Good => ("GOOD", Color.FromArgb(23, 97, 55)),
            InspectionStatus.Ng => ("NG", Color.FromArgb(145, 32, 42)),
            _ => ("REVIEW", Color.FromArgb(146, 94, 20))
        };
        string detail = result.Detail ?? (result.Defect is { } defect
            ? $"{defect} · {result.Score:P1}"
            : $"Score {result.Score:P1}");
        SetResultStatus(text, $"{partNumber} · {detail}", color);
    }

    private void ReplaceInspectionImage(byte[]? preview)
    {
        Image? image = null;
        if (preview is not null)
        {
            using var stream = new MemoryStream(preview);
            using var decoded = Image.FromStream(stream);
            image = new Bitmap(decoded);
        }
        var oldImage = LastInspectionBox.Image;
        LastInspectionBox.Image = image;
        oldImage?.Dispose();
    }

    private void SetResultStatus(string verdict, string detail, Color background)
    {
        panel1.BackColor = background;
        InspectionVerdictLbl.Text = verdict;
        InspectionDetailLbl.Text = detail;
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
        if (!_inspectionBusy)
            DisposeRecipes();
        ReplaceInspectionImage(null);
        base.OnFormClosed(e);
    }

    private void DisposeRecipes()
    {
        foreach (var recipe in _inspectionRecipes.Values)
            recipe.Dispose();
    }

    private enum InspectionStatus { Good, Ng, Review }

    private sealed record InspectionResult(
        InspectionStatus Status, float? Score = null, byte[]? Preview = null,
        string? Defect = null, string? Detail = null);

    private interface IInspectionRecipe : IDisposable
    {
        InspectionResult Inspect(byte[] snapshot);
    }

    private sealed class Part001Recipe : IInspectionRecipe
    {
        private Part001Inspector? _inspector;

        public InspectionResult Inspect(byte[] snapshot)
        {
            string path = Path.Combine(AppContext.BaseDirectory, "AIModels", "part001-tab-classifier.onnx");
            _inspector ??= new Part001Inspector(path);
            var result = _inspector.Inspect(snapshot);

            return result.Verdict switch
            {
                Part001Verdict.Good => new(InspectionStatus.Good, result.Score, result.Preview),
                Part001Verdict.FullLockNg => new(InspectionStatus.Ng, result.Score, result.Preview, "FullLock"),
                _ => new(InspectionStatus.Review, Preview: result.Preview, Detail: result.Detail)
            };
        }

        public void Dispose() => _inspector?.Dispose();
    }
}
