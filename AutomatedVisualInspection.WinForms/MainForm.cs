using AutomatedVisualInspection.Core.Interfaces;
using AutomatedVisualInspection.Vision.Cameras;
using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Core.Entities;
using OpenCvSharp;
using OpenCvSharp.Extensions;
using System.ComponentModel;

namespace AutomatedVisualInspection.WinForms
{
    public partial class MainForm : Form
    {
        private readonly ICameraService _cameraService = new CameraService();
        private readonly PartPresenceTracker _presenceTracker = new();
        private bool _previewInFlight;
        private int _previewGeneration;

        private readonly BindingList<InspectionDataResult> _inspectionResults = new();
        private readonly string _datasetRoot = Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.CommonApplicationData),
            "VisionQuest",
            "Datasets"
        );


        public MainForm()
        {
            InitializeComponent();
            InitializeRecipeInspection();
            CameraStatusLbl.Text = "●  Disconnected";
            CameraStatusLbl.ForeColor = Color.Red;
        }

        public MainForm(ICameraService cameraService) : this()
        {
            _cameraService = cameraService ?? throw new ArgumentNullException(nameof(cameraService));
        }

        private void InitializeInspectionResultsGrid()
        {
            dvgInspectionResult.AutoGenerateColumns = false;
            dvgInspectionResult.DataSource = _inspectionResults;
        }

        private void ConnectBtn_Click(object sender, EventArgs e)
        {
            CameraStatusLbl.Text = $"●  Connecting...";
            bool resumePreview = PreviewTimer.Enabled;
            StopPreview();
            ReplaceFrameImage(null);
            
            ConnectBtn.Enabled = false;
            if (!_cameraService.Connect())
            {
                CameraStatusLbl.Text = $"●  Camera could not open";
                CameraStatusLbl.ForeColor = Color.Red;
                return;
            }

            CameraStatusLbl.Text = $"●  Camera Connected";
            CameraStatusLbl.ForeColor = Color.Lime;

            if (resumePreview)
                StartPreview();

            if (!_cameraService.IsConnected)
            {
                CameraStatusLbl.Text = "●  Connect the camera first";
                CameraStatusLbl.ForeColor = Color.Red;
                return;
            }

            if (!PreviewTimer.Enabled)
                StartPreview();
            ConnectBtn.Enabled = true;
        }


        private (Bitmap? Image, Rect? Bounds) ReadPreviewImage()
        {
            byte[]? bytes = _cameraService.CaptureFrame();
            if (bytes is not { Length: > 0 })
                return (null, null);

            using var preview = Cv2.ImDecode(bytes, ImreadModes.Color);
            if (preview.Empty())
                return (null, null);

            Rect? bounds = PartPresenceDetector.FindBounds(preview);
            return (BitmapConverter.ToBitmap(preview), bounds);
        }


        private void ReplaceFrameImage(Image? image)
        {
            var oldImage = Frame.Image;
            Frame.Image = image;
            oldImage?.Dispose();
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
            Rect? bounds = null;
            string? error = null;
            try
            {
                (image, bounds) = await Task.Run(ReadPreviewImage);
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

            if (image is null)
                _presenceTracker.Reset();
            else if (_presenceTracker.Update(new OpenCvSharp.Size(image.Width, image.Height), bounds) is { } stable)
            {
                int thickness = Math.Max(3, Math.Max(image.Width, image.Height) / 180);
                using var graphics = Graphics.FromImage(image);
                using var pen = new Pen(Color.Lime, thickness);
                graphics.DrawRectangle(pen, stable.X, stable.Y, stable.Width - 1, stable.Height - 1);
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
            _presenceTracker.Reset();
        }


        private void BtnTrainModel_Click(object sender, EventArgs e)
        {
            if (_inspectionBusy)
                return;
            using var form = new DatasetTrainingForm(PartNumbercmb.Items.OfType<string>(),
                PartNumbercmb.SelectedItem as string, _datasetRoot, OpenTrainedModelRecipe);
            form.ShowDialog(this);
        }

        private void DatasetCaptureBtn_Click(object sender, EventArgs e)
        {
            if (_inspectionBusy)
                return;
            if (PartNumbercmb.SelectedItem is not string part)
            {
                MessageBox.Show(this, "Select a part number first.", "Dataset Capture");
                return;
            }
            if (!_cameraService.IsConnected)
            {
                MessageBox.Show(this, "Connect the phone camera first.", "Dataset Capture");
                return;
            }

            bool resumePreview = PreviewTimer.Enabled;
            StopPreview();
            try
            {
                using var form = new Dataset(_cameraService, _recipes, part);
                form.ShowDialog(this);
            }
            finally
            {
                if (resumePreview && _cameraService.IsConnected)
                    StartPreview();
            }
        }

        private void Btn_Reset_Click(object sender, EventArgs e)
        {
            Lbl_CycleTime.Text = "0.00 s";
            Lbl_Good.Text = "0";
            Lbl_NG.Text = "0";
            Lbl_TotalInspected.Text = "0";
            Lbl_Yield.Text = "0.00 %";

            _CycleTimer.Reset();
            _TotalGood = 0;
            _TotalNg = 0;
            _TotalInspections = 0;
        }
    }
}
