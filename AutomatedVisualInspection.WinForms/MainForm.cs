using AutomatedVisualInspection.Core.Interfaces;
using AutomatedVisualInspection.Vision.Cameras;
using AutomatedVisualInspection.Vision.Detectors;
using OpenCvSharp;
using OpenCvSharp.Extensions;

namespace AutomatedVisualInspection.WinForms
{
    public partial class MainForm : Form
    {
        private readonly ICameraService _cameraService = new CameraService();
        private bool _previewInFlight;
        private int _previewGeneration;
        private string? _physicalPartId;

        private string? _currentPartNumber;

        private int _currentViewIndex = 0;

        private readonly string[] _requiredViews =
        {
            "Top",
            "Bottom"
        };

        private readonly string _datasetRoot = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.CommonApplicationData),
            "VisionQuest",
            "Datasets"
        );


        public MainForm()
        {
            InitializeComponent();
            InitializePart001Inspection();
            CameraStatusLbl.Text = "●  Disconnected";
            CameraStatusLbl.ForeColor = Color.Red;
        }

        public MainForm(ICameraService cameraService) : this()
        {
            _cameraService = cameraService ?? throw new ArgumentNullException(nameof(cameraService));
        }

        private void ConnectBtn_Click(object sender, EventArgs e)
        {
            if (!int.TryParse(CameraPortCmb.Text, out int cameraIndex))
            {
                CameraStatusLbl.Text = $"●  Invalid camera index {cameraIndex}";
                return;
            }

            bool resumePreview = PreviewTimer.Enabled;
            StopPreview();
            ReplaceFrameImage(null);
            if (!_cameraService.Connect(cameraIndex))
            {
                CameraStatusLbl.Text = $"●  Camera could not open at index {cameraIndex}";
                CameraStatusLbl.ForeColor = Color.Red;
                return;
            }

            CameraStatusLbl.Text = $"●  Camera Connected at index {cameraIndex}";
            CameraStatusLbl.ForeColor = Color.Lime;
            if (resumePreview)
                StartPreview();
        }

        private void ManualCaptureBtn_Click_1(object sender, EventArgs e)
        {
            if (_physicalPartId == null ||
                _currentPartNumber == null)
            {
                MessageBox.Show("Please start a new sample.");
                return;
            }

            byte[]? frame = _cameraService.CaptureFrame();

            if (frame == null || frame.Length == 0)
            {
                CameraStatusLbl.Text = $"●  Could not captue the frame";
                return;
            }

            string viewName = _requiredViews[_currentViewIndex];

            string sampleFolder = Path.Combine(
                _datasetRoot,
                _currentPartNumber,
                _physicalPartId
            );

            string filePath = Path.Combine(
                sampleFolder,
                $"{viewName}.png"
            );

            try
            {
                Directory.CreateDirectory(sampleFolder);

                File.WriteAllBytes(filePath, frame);

                _currentViewIndex++;
               
                if (_currentViewIndex >= _requiredViews.Length)
                {
                    CompleteSample();
                }
                else
                {
                    UpdateCurrentView();

                    lblSampleStatus.Text =
                        $"Captured {viewName}. " +
                        "Prepare the next view.";
                }
                if (!PreviewTimer.Enabled)
                    ShowFrame(frame);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void CompleteSample()
        {
            lblSampleStatus.Text = "Sample completed";

            lblCurrentView.Text = "All views captured";
            _physicalPartId = null;

            _currentPartNumber = null;

            _currentViewIndex = 0;

            ManualCaptureBtn.Enabled = false;

            NewSampleBtn.Enabled = true;
        }

        private Bitmap? ReadPreviewImage()
        {
            byte[]? bytes = _cameraService.CaptureFrame();
            if (bytes is not { Length: > 0 })
                return null;

            using var preview = Cv2.ImDecode(bytes, ImreadModes.Color);
            if (preview.Empty())
                return null;

            if (PartPresenceDetector.FindBounds(preview) is { } bounds)
            {
                int thickness = Math.Max(3, Math.Max(preview.Cols, preview.Rows) / 180);
                Cv2.Rectangle(preview, bounds, new Scalar(0, 255, 0), thickness);
            }

            return BitmapConverter.ToBitmap(preview);
        }

        private void ShowFrame(byte[] pngBytes)
        {
            using var stream = new MemoryStream(pngBytes);
            using var image = Image.FromStream(stream);

            ReplaceFrameImage(new Bitmap(image));
        }

        private void ReplaceFrameImage(Image? image)
        {
            var oldImage = Frame.Image;
            Frame.Image = image;
            oldImage?.Dispose();
        }


        private void StopBtn_Click(object sender, EventArgs e)
        {
            if (!PreviewTimer.Enabled)
                return;

            StopPreview();
            CameraStatusLbl.Text = "●  Preview stopped";
            CameraStatusLbl.ForeColor = Color.DarkOrange;
        }

        private void DisconnectBtn_Click(object sender, EventArgs e)
        {
            StopPreview();
            _cameraService.Disconnect();
            ReplaceFrameImage(null);
            CameraStatusLbl.Text = "●  Disconnected";
            CameraStatusLbl.ForeColor = Color.Red;
        }

        private async void PreviewTimer_Tick(object sender, EventArgs e)
        {
            if (_previewInFlight || !PreviewTimer.Enabled)
                return;

            int generation = _previewGeneration;
            _previewInFlight = true;
            Bitmap? image = null;
            string? error = null;
            try
            {
                image = await Task.Run(ReadPreviewImage);
            }
            catch (Exception ex)
            {
                error = ex.Message;
            }
            finally
            {
                _previewInFlight = false;
            }

            if (IsDisposed || Disposing || generation != _previewGeneration || !PreviewTimer.Enabled)
            {
                image?.Dispose();
                return;
            }

            ReplaceFrameImage(image);
            if (error is not null)
            {
                StopPreview();
                CameraStatusLbl.Text = $"●  Camera preview error: {error}";
                CameraStatusLbl.ForeColor = Color.Red;
            }
            else if (image is null)
            {
                CameraStatusLbl.Text = "●  Waiting for camera frame";
                CameraStatusLbl.ForeColor = Color.DarkOrange;
            }
            else
            {
                CameraStatusLbl.Text = "●  Live camera";
                CameraStatusLbl.ForeColor = Color.Lime;
            }
        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            if (!_cameraService.IsConnected)
            {
                CameraStatusLbl.Text = "●  Connect the camera first";
                CameraStatusLbl.ForeColor = Color.Red;
                return;
            }

            if (!PreviewTimer.Enabled)
                StartPreview();
        }

        private void StartPreview()
        {
            CameraStatusLbl.Text = "●  Starting camera preview";
            CameraStatusLbl.ForeColor = Color.DarkOrange;
            PreviewTimer.Start();
        }

        private void StopPreview()
        {
            PreviewTimer.Stop();
            _previewGeneration++;
        }

        private void NewSampleBtn_Click(object sender, EventArgs e)
        {
            if (_physicalPartId != null)
            {
                MessageBox.Show(
                    "Complete the current sample first.");

                return;
            }

            _currentPartNumber = "PART-001";

            _physicalPartId = Guid.NewGuid().ToString("N");

            _currentViewIndex = 0;

            lblPhysicalPartId.Text = _physicalPartId;

            lblSampleStatus.Text = "Sample in progress";

            NewSampleBtn.Enabled = false;
            ManualCaptureBtn.Enabled = true;

            UpdateCurrentView();
        }

        private void UpdateCurrentView()
        {
            string viewName = _requiredViews[_currentViewIndex];

            lblCurrentView.Text =
                $"{viewName} · " +
                $"{_currentViewIndex + 1} of " +
                $"{_requiredViews.Length}";
        }
    }
}
