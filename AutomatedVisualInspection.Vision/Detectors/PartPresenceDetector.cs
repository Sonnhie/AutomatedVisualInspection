using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Detectors;

public static class PartPresenceDetector
{
    private const int MaxAnalysisSide = 640;
    private const double MinimumGreenFraction = 0.05;
    private const double MinimumPartFraction = 0.005;
    private const int MaximumPartSaturation = 30;

    // Finds a complete light-colored part on the green inspection fixture.
    public static Rect? FindBounds(Mat frame)
    {
        if (frame.Empty())
            return null;

        int width = frame.Cols;
        int height = frame.Rows;
        double scale = Math.Min(1d, MaxAnalysisSide / (double)Math.Max(width, height));
        int analysisWidth = Math.Max(1, (int)Math.Round(width * scale));
        int analysisHeight = Math.Max(1, (int)Math.Round(height * scale));
        int pixelCount = analysisWidth * analysisHeight;

        using var resized = new Mat();
        using var hsv = new Mat();
        Cv2.Resize(frame, resized, new Size(analysisWidth, analysisHeight), 0, 0, InterpolationFlags.Area);
        Cv2.CvtColor(resized, hsv, ColorConversionCodes.BGR2HSV);

        using var green = new Mat();
        Cv2.InRange(hsv, new Scalar(33, 70, 35), new Scalar(105, 255, 255), green);
        if (Cv2.CountNonZero(green) < pixelCount * MinimumGreenFraction)
            return null;

        using var light = new Mat();
        using var kernel = Cv2.GetStructuringElement(MorphShapes.Rect, new Size(3, 3));
        // Keep the neutral plastic and exclude color-tinted reflections that can join its outline.
        Cv2.InRange(hsv, new Scalar(0, 0, 140), new Scalar(179, MaximumPartSaturation, 255), light);
        Cv2.MorphologyEx(light, light, MorphTypes.Close, kernel);

        using var labels = new Mat();
        using var stats = new Mat();
        using var centroids = new Mat();
        int count = Cv2.ConnectedComponentsWithStats(
            light, labels, stats, centroids, PixelConnectivity.Connectivity8);
        int largestArea = (int)Math.Ceiling(pixelCount * MinimumPartFraction) - 1;
        Rect? largest = null;
        for (int i = 1; i < count; i++)
        {
            // The stats columns give left, top, width, height, and area.
            var row = stats.RowSpan<int>(i);
            var candidate = new Rect(row[0], row[1], row[2], row[3]);
            int area = row[4];
            // Reflections at the fixture's border can be larger than the part.
            if (area > largestArea && candidate.Left > 0 && candidate.Top > 0 &&
                candidate.Right < analysisWidth && candidate.Bottom < analysisHeight)
            {
                largest = candidate;
                largestArea = area;
            }
        }
        if (largest is not { } bounds)
            return null;

        double scaleX = width / (double)analysisWidth;
        double scaleY = height / (double)analysisHeight;
        int left = (int)Math.Floor(bounds.Left * scaleX);
        int top = (int)Math.Floor(bounds.Top * scaleY);
        int right = (int)Math.Ceiling(bounds.Right * scaleX);
        int bottom = (int)Math.Ceiling(bounds.Bottom * scaleY);
        return new Rect(left, top, right - left, bottom - top);
    }
}
