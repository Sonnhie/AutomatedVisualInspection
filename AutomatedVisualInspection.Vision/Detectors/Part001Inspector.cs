using Microsoft.ML.OnnxRuntime;
using OpenCvSharp;
using Point = OpenCvSharp.Point;

namespace AutomatedVisualInspection.Vision.Detectors;

public enum Part001Verdict
{
    Good,
    FullLockNg,
    Review
}

public sealed record Part001Inspection(
    Part001Verdict Verdict, float? Score, byte[]? Preview, string? Detail = null);

public sealed class Part001Inspector : IDisposable
{
    private const int CropX = 500;
    private const int CropY = 650;
    private const int ImageSize = 450;
    private static readonly Rect CropRegion = new(CropX, CropY, 310, 450);
    private readonly InferenceSession _session;

    public Part001Inspector(string modelPath) => _session = new InferenceSession(modelPath);

    public Part001Inspection Inspect(byte[] snapshot)
    {
        using var frame = Cv2.ImDecode(snapshot, ImreadModes.Color);
        if (frame.Empty())
            return new(Part001Verdict.Review, null, null, "Camera frame could not be decoded.");
        if (frame.Width != 1536 || frame.Height != 2048)
            return new(Part001Verdict.Review, null, snapshot,
                $"Camera returned {frame.Width} × {frame.Height}. Expected the upright 1536 × 2048 view.");

        using var crop = new Mat(frame, CropRegion);
        var tabBox = FindTabBox(crop);
        if (tabBox is null)
            return new(Part001Verdict.Review, null, snapshot, "Tab area could not be aligned.");

        float[] rgb = MakeInput(crop);
        using var input = OrtValue.CreateTensorValueFromMemory(rgb, new long[] { 1, 3, 450, 450 });
        using var options = new RunOptions();
        using var outputs = _session.Run(
            options, new Dictionary<string, OrtValue> { ["rgb_pixels"] = input }, new[] { "output0" });
        var scores = outputs.First().GetTensorDataAsSpan<float>();
        float ng = scores[0];
        float good = scores[1];

        if (good >= ng)
            return new(Part001Verdict.Good, good, snapshot);

        var (topLeft, bottomRight) = tabBox.Value;
        Cv2.Rectangle(frame, topLeft, bottomRight, new Scalar(0, 0, 255), 3);
        if (!Cv2.ImEncode(".png", frame, out byte[] preview))
            throw new InvalidOperationException("Could not encode the inspection preview.");
        return new(Part001Verdict.FullLockNg, ng, preview);
    }

    private static float[] MakeInput(Mat crop)
    {
        using var padded = new Mat();
        Cv2.CopyMakeBorder(crop, padded, 0, 0, 70, 70,
            BorderTypes.Constant | BorderTypes.Isolated, new Scalar(114, 114, 114));

        int plane = ImageSize * ImageSize;
        var rgb = new float[3 * plane];
        for (int y = 0; y < ImageSize; y++)
        {
            var row = padded.RowSpan<Vec3b>(y);
            for (int x = 0; x < ImageSize; x++)
            {
                int offset = y * ImageSize + x;
                rgb[offset] = row[x].Item2;
                rgb[plane + offset] = row[x].Item1;
                rgb[2 * plane + offset] = row[x].Item0;
            }
        }
        return rgb;
    }

    private static (Point TopLeft, Point BottomRight)? FindTabBox(Mat crop)
    {
        using var white = new Mat(crop.Rows, crop.Cols, MatType.CV_8UC1);
        for (int y = 0; y < crop.Rows; y++)
        {
            var input = crop.RowSpan<Vec3b>(y);
            var output = white.RowSpan<byte>(y);
            for (int x = 0; x < crop.Cols; x++)
            {
                Vec3b pixel = input[x];
                output[x] = (byte)(pixel.Item2 > 135 && pixel.Item0 > 120
                    && pixel.Item1 - pixel.Item2 < 25 ? 255 : 0);
            }
        }

        using var labels = new Mat();
        using var stats = new Mat();
        using var centroids = new Mat();
        int count = Cv2.ConnectedComponentsWithStats(
            white, labels, stats, centroids, PixelConnectivity.Connectivity8);
        if (count < 2)
            return null;

        const int areaColumn = 4; // OpenCV CC_STAT_AREA.
        int part = Enumerable.Range(1, count - 1).MaxBy(i => stats.At<int>(i, areaColumn));

        int top = -1;
        using var edge = new Mat(crop.Rows, 1, MatType.CV_16UC1);
        for (int y = 0; y < crop.Rows; y++)
        {
            var row = labels.RowSpan<int>(y);
            int x = row.IndexOf(part);
            if (top < 0 && x >= 0)
                top = y;
            edge.Set(y, 0, (ushort)(x >= 0 ? x : crop.Cols));
        }

        using var smooth = new Mat();
        Cv2.MedianBlur(edge, smooth, 5);
        int shoulder = -1;
        int largestStep = 0;
        for (int y = top + 155; y + 7 < crop.Rows; y++)
        {
            int step = smooth.At<ushort>(y, 0) - smooth.At<ushort>(y + 7, 0);
            if (step > largestStep)
            {
                largestStep = step;
                shoulder = y + 3;
            }
        }
        if (shoulder < 0)
            return null;

        int height = shoulder - top;
        int start = top + (int)Math.Round(height * 0.30);
        int end = top + (int)Math.Round(height * 0.47);
        var upright = new int[end - start];
        for (int y = start; y < end; y++)
            upright[y - start] = smooth.At<ushort>(y, 0);
        Array.Sort(upright);
        int uprightX = (upright[(upright.Length - 1) / 2] + upright[upright.Length / 2]) / 2;

        // Translate the rectangle measured on the FullLock-01 reference crop.
        int dx = uprightX - 176;
        int dy = shoulder - 275;
        int x1 = 146 + dx, y1 = 182 + dy;
        int x2 = 194 + dx, y2 = 288 + dy;
        if (x1 < 0 || y1 < 0 || x2 >= crop.Cols || y2 >= crop.Rows)
            return null;
        return (new Point(CropX + x1, CropY + y1), new Point(CropX + x2, CropY + y2));
    }

    public void Dispose() => _session.Dispose();
}
