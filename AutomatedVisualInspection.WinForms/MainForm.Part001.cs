using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.WinForms;

public partial class MainForm
{
    private Part001Inspector? _part001Inspector;
    private bool _part001Busy;
    private bool _closeAfterInspection;

    private void InitializePart001Inspection()
    {
        LastInspectionBox.SizeMode = PictureBoxSizeMode.Zoom;
        InspectionVerdictLbl.Text = "Waiting";
        InspectionDetailLbl.Text = "Start the live camera";
        panel1.BackColor = Color.FromArgb(34, 57, 111);
        InspectionVerdictLbl.ForeColor = InspectionDetailLbl.ForeColor = Color.White;
        InspectPart001Btn.Click += InspectPart001Btn_Click;
    }

    private async void InspectPart001Btn_Click(object? sender, EventArgs e)
    {
        if (_part001Busy)
            return;
        if (!_cameraService.IsConnected || !PreviewTimer.Enabled)
        {
            ShowPart001Inspection(new(Part001Verdict.Review, null, null, "Connect and start the camera."));
            return;
        }

        _part001Busy = true;
        InspectPart001Btn.Enabled = false;
        InspectionVerdictLbl.Text = "Inspecting…";
        InspectionDetailLbl.Text = "";
        panel1.BackColor = Color.FromArgb(34, 57, 111);

        try
        {
            // The camera service serializes this read with live preview reads.
            byte[]? snapshot = _cameraService.CaptureFrame();
            if (snapshot is not { Length: > 0 })
            {
                ShowPart001Inspection(new(Part001Verdict.Review, null, null, "No camera frame was returned."));
                return;
            }

            var result = await Task.Run(() =>
            {
                string path = Path.Combine(AppContext.BaseDirectory, "AIModels", "part001-tab-classifier.onnx");
                _part001Inspector ??= new Part001Inspector(path);
                return _part001Inspector.Inspect(snapshot);
            });

            if (!IsDisposed && !Disposing)
                ShowPart001Inspection(result);
        }
        catch (Exception ex)
        {
            if (!IsDisposed && !Disposing)
                ShowPart001Inspection(new(Part001Verdict.Review, null, null, ex.Message));
        }
        finally
        {
            _part001Busy = false;
            if (IsDisposed || Disposing)
                _part001Inspector?.Dispose();
            else if (_closeAfterInspection)
                Close();
            else
                InspectPart001Btn.Enabled = true;
        }
    }

    private void ShowPart001Inspection(Part001Inspection result)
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
            Part001Verdict.Good => ("GOOD", Color.FromArgb(23, 97, 55)),
            Part001Verdict.FullLockNg => ("NG", Color.FromArgb(145, 32, 42)),
            _ => ("REVIEW", Color.FromArgb(146, 94, 20))
        };
        panel1.BackColor = background;
        InspectionVerdictLbl.Text = text;
        InspectionDetailLbl.Text = result.Detail ?? (result.Verdict == Part001Verdict.FullLockNg
            ? $"FullLock · {result.Score:P1}"
            : $"Score {result.Score:P1}");
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_part001Busy && e.CloseReason == CloseReason.UserClosing)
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
        if (!_part001Busy)
            _part001Inspector?.Dispose();
        LastInspectionBox.Image?.Dispose();
        base.OnFormClosed(e);
    }
}
