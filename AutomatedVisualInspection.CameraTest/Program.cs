using OpenCvSharp;

using var camera = new VideoCapture(0, VideoCaptureAPIs.DSHOW);

if (!camera.IsOpened())
{
    Console.WriteLine("Camera not detected.");
}

camera.Set(VideoCaptureProperties.FrameWidth, 1920);
camera.Set(VideoCaptureProperties.FrameHeight, 1080);
camera.Set(VideoCaptureProperties.Fps, 30);

Console.WriteLine("Camera Connected");
Console.WriteLine($"Width: {camera.Get(VideoCaptureProperties.FrameWidth)}");
Console.WriteLine($"Height: {camera.Get(VideoCaptureProperties.FrameHeight)}");
Console.WriteLine($"Fps: {camera.Get(VideoCaptureProperties.Fps)}");


using var frame = new Mat();

while (true)
{
    if (!camera.Read(frame) || frame.Empty())
    {
        break;
    }

    Cv2.ImShow("Visual Camera Test", frame);
    int key = Cv2.WaitKey(1);

    if(key == 32)
    {
        string filename =
        $"Sample_{DateTime.Now:yyyyMMdd_HHmmssfff}.png";

        Cv2.ImWrite(filename, frame);

        Console.WriteLine($"Image saved: {filename}");
    }

    if (key == 27)
        break;

    Cv2.DestroyAllWindows();
}