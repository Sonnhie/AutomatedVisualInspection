using System.IO;
using System.Text.Json;
using System.Text.RegularExpressions;
using Microsoft.ML.OnnxRuntime;
using OpenCvSharp;
using Point = OpenCvSharp.Point;
using Size = OpenCvSharp.Size;

namespace AutomatedVisualInspection.Vision.Detectors;

public enum FixedRegionVerdict { Good, Ng, Review }

public sealed record FixedRegionResult(
    FixedRegionVerdict Verdict, float? Score = null, byte[]? Preview = null,
    string? Defect = null, string? Detail = null);

public sealed class FixedRegionClassifier : IDisposable
{
    private sealed record CropSettings(int X, int Y, int Size);
    private sealed record BoxSettings(int X, int Y, int Width, int Height);
    private sealed record Settings(
        int FrameWidth, int FrameHeight, CropSettings Crop,
        BoxSettings NgBox, int InputSize, string DefectName);

    private readonly Settings _settings;
    private readonly InferenceSession _session;

    public FixedRegionClassifier(string recipePath, string modelPath)
    {
        _settings = JsonSerializer.Deserialize<Settings>(File.ReadAllText(recipePath),
            new JsonSerializerOptions { PropertyNameCaseInsensitive = true })
            ?? throw new InvalidDataException("The recipe file is empty.");

        if (_settings.Crop is not { } crop || _settings.NgBox is not { } box ||
            !Fits(crop.X, crop.Y, crop.Size, crop.Size, _settings.FrameWidth, _settings.FrameHeight) ||
            !Fits(box.X, box.Y, box.Width, box.Height, crop.Size, crop.Size) ||
            _settings.InputSize <= 0 || string.IsNullOrWhiteSpace(_settings.DefectName))
        {
            throw new InvalidDataException("Set the frame size, square crop, NG box, input size, and defect name.");
        }

        var session = new InferenceSession(modelPath);
        try
        {
            int size = _settings.InputSize;
            var input = session.InputMetadata.Values.Single();
            var output = session.OutputMetadata.Values.Single();
            if (input.ElementType != typeof(float) || !input.Dimensions.SequenceEqual(new[] { 1, 3, size, size }) ||
                output.ElementType != typeof(float) || !output.Dimensions.SequenceEqual(new[] { 1, 2 }) ||
                !session.ModelMetadata.CustomMetadataMap.TryGetValue("names", out string? names) ||
                !Regex.IsMatch(names, """^\{\s*0\s*:\s*['"]good['"]\s*,\s*1\s*:\s*['"]ng['"]\s*\}$"""))
            {
                throw new InvalidDataException("Expected a static classifier export with class 0 good and class 1 ng.");
            }
        }
        catch
        {
            session.Dispose();
            throw;
        }
        _session = session;
    }

    public FixedRegionResult Inspect(byte[] snapshot)
    {
        using var frame = Cv2.ImDecode(snapshot, ImreadModes.Color);
        if (frame.Empty())
            return new(FixedRegionVerdict.Review, Detail: "Camera frame could not be decoded.");
        if (frame.Width != _settings.FrameWidth || frame.Height != _settings.FrameHeight)
        {
            return new(FixedRegionVerdict.Review, Preview: snapshot,
                Detail: $"Expected the calibrated {_settings.FrameWidth} × {_settings.FrameHeight} view.");
        }

        var cropArea = _settings.Crop;
        using var crop = new Mat(frame, new Rect(cropArea.X, cropArea.Y, cropArea.Size, cropArea.Size));
        int size = _settings.InputSize;
        using var resized = new Mat();
        Cv2.Resize(crop, resized, new Size(size, size), 0, 0, InterpolationFlags.Area);
        int plane = size * size;
        var rgb = new float[3 * plane];
        for (int y = 0; y < size; y++)
        {
            var row = resized.RowSpan<Vec3b>(y);
            for (int x = 0; x < size; x++)
            {
                int offset = y * size + x;
                rgb[offset] = row[x].Item2 / 255f;
                rgb[plane + offset] = row[x].Item1 / 255f;
                rgb[2 * plane + offset] = row[x].Item0 / 255f;
            }
        }

        using var input = OrtValue.CreateTensorValueFromMemory(rgb, new long[] { 1, 3, size, size });
        using var options = new RunOptions();
        using var outputs = _session.Run(options,
            new Dictionary<string, OrtValue> { [_session.InputNames[0]] = input }, _session.OutputNames);
        var scores = outputs.First().GetTensorDataAsSpan<float>();
        float good = scores[0], ng = scores[1];
        if (!float.IsFinite(good) || !float.IsFinite(ng) || good < 0 || ng < 0 ||
            Math.Abs(good + ng - 1f) > 0.01f)
        {
            return new(FixedRegionVerdict.Review, Preview: snapshot, Detail: "The model returned invalid scores.");
        }
        if (good >= ng)
            return new(FixedRegionVerdict.Good, good, snapshot);

        var box = _settings.NgBox;
        var topLeft = new Point(cropArea.X + box.X, cropArea.Y + box.Y);
        var bottomRight = new Point(topLeft.X + box.Width - 1, topLeft.Y + box.Height - 1);
        Cv2.Rectangle(frame, topLeft, bottomRight, new Scalar(0, 0, 255), 3);
        if (!Cv2.ImEncode(".png", frame, out byte[] preview))
            throw new IOException("Could not encode the inspection preview.");
        return new(FixedRegionVerdict.Ng, ng, preview, _settings.DefectName);
    }

    private static bool Fits(int x, int y, int width, int height, int outerWidth, int outerHeight) =>
        x >= 0 && y >= 0 && width > 0 && height > 0 &&
        (long)x + width <= outerWidth && (long)y + height <= outerHeight;

    public void Dispose() => _session.Dispose();
}
