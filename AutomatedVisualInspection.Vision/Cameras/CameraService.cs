using AutomatedVisualInspection.Core.Interfaces;
using OpenCvSharp;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices.Marshalling;
using System.Text;
using static System.Net.Mime.MediaTypeNames;

namespace AutomatedVisualInspection.Vision.Cameras
{
    public class CameraService : ICameraService
    {
        private VideoCapture? _capture;

        public bool IsConnected => _capture?.IsOpened() == true;

        public bool Connect(int cameraIndex = 0)
        {
            Disconnect();

            _capture = new VideoCapture(cameraIndex, VideoCaptureAPIs.MSMF);

            if (!_capture.IsOpened())
            {
                Disconnect();
                return false;
            }

            //_capture.Set(VideoCaptureProperties.FrameHeight, 720);
            //_capture.Set(VideoCaptureProperties.FrameWidth, 1280);
            //_capture.Set(VideoCaptureProperties.Fps, 60);

            return true;
        }

        public byte[]? CaptureFrame()
        {
            if (!IsConnected) return null;

            using var frame = new Mat();

            if (!_capture!.Read(frame) || frame.Empty()) return null;

            if(!Cv2.ImEncode(".png", frame, out byte[] pngBytes))
            {
                return null;
            }
           
            return pngBytes;
        }

        public void Disconnect()
        {
            _capture?.Release();
            _capture?.Dispose();
            _capture = null;
        }

        public void Dispose()
        {
            Disconnect();
        }
    }
}
