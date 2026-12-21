using AutomatedVisualInspection.Core.Interfaces;
using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Cameras
{
    public class CameraService : ICameraService
    {
        private readonly object _captureGate = new();
        private volatile VideoCapture? _capture;

        public bool IsConnected => _capture is not null;

        public bool Connect()
        {

            int[] cameraIndex = { 0, 1, 2};
            lock (_captureGate)
            {
                
                foreach (var index in cameraIndex)
                {
                    ReleaseCapture();
                    if (TryConnect(index))
                        return true;
                }
            }

            ReleaseCapture();
            return false;
        }

        private bool TryConnect(int index)
        {
            var capture = new VideoCapture(index, VideoCaptureAPIs.MSMF);
            if (!capture.IsOpened())
            {
                capture.Dispose();
                return false;
            }
            _capture = capture;
            return true;
        }

        public byte[]? CaptureFrame()
        {
            if (!IsConnected)
                return null;

            using var frame = new Mat();
            lock (_captureGate)
            {
                var capture = _capture;
                if (capture is null || !capture.Read(frame) || frame.Empty())
                    return null;
            }

            return Cv2.ImEncode(".png", frame, out byte[] pngBytes) ? pngBytes : null;
        }

        public void Disconnect()
        {
            lock (_captureGate)
            ReleaseCapture();
        }

        private void ReleaseCapture()
        {
            var capture = _capture;
            _capture = null;
            capture?.Dispose();
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
