using AutomatedVisualInspection.Core.Interfaces;
using AutomatedVisualInspection.Vision.Cameras;
using OpenCvSharp;

namespace AutomatedVisualInspection.WinForms
{
    public partial class MainForm : Form
    {
        private readonly ICameraService _cameraService = new CameraService();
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

            if (!_cameraService.Connect(cameraIndex))
            {
                CameraStatusLbl.Text = $"●  Camera could not open at index {cameraIndex}";
                return;
            }

            CameraStatusLbl.Text = $"●  Camera Connected at index {cameraIndex}";
            CameraStatusLbl.ForeColor = Color.Lime;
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

        private bool TryShowFrame()
        {
            if (_cameraService == null || !_cameraService.IsConnected)
            {
                return false;
            }

            byte[]? frame = _cameraService.CaptureFrame();

            if (frame == null || frame.Length == 0)
            {
                CameraStatusLbl.Text = $"●  Could not captue the frame";
                return false;
            }

            ShowFrame(frame);
            return true;
        }

        private void ShowFrame(byte[] pngBytes)
        {
            using var stream = new MemoryStream(pngBytes);
            using var image = Image.FromStream(stream);

            var oldImage = Frame.Image;
            Frame.Image = new Bitmap(image);
            oldImage?.Dispose();
        }


        private void StopBtn_Click(object sender, EventArgs e)
        {
            PreviewTimer.Stop();
        }

        private void DisconnectBtn_Click(object sender, EventArgs e)
        {
            PreviewTimer.Stop();
            _cameraService.Disconnect();
            var oldImage = Frame.Image;
            Frame.Image = null;
            oldImage?.Dispose();
            CameraStatusLbl.Text = "●  Disconnected";
            CameraStatusLbl.ForeColor = Color.Red;
        }

        private void PreviewTimer_Tick(object sender, EventArgs e)
        {
            if (!TryShowFrame())
            {
                PreviewTimer.Stop();
            }
        }

        private void StartBtn_Click(object sender, EventArgs e)
        {
            PreviewTimer.Start();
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
