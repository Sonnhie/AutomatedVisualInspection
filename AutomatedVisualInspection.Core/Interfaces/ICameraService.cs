using System;
using System.Collections.Generic;
using System.Text;

namespace AutomatedVisualInspection.Core.Interfaces
{
    public interface ICameraService : IDisposable
    {
        bool IsConnected { get; }
        bool Connect(int cameraIndex = 0);
        byte[]? CaptureFrame();
        void Disconnect();
    }
}
