using Microsoft.ML.OnnxRuntime;
using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Detectors;

public enum InspectionVerdict { Good, Ng, Review }

public sealed record InspectionResult(
    InspectionVerdict Verdict, float? Score = null, byte[]? Preview = null, string? Detail = null,
    string? DefectName = null);

public sealed class PartsInspector : IDisposable
{
    private readonly InspectionRecipe _recipe;
    private readonly InferenceSession _session;
    private readonly int _inputSize;
    private readonly Dictionary<int, NgClassRule> _ngRules;

    public string? CropSizeError =>
        _recipe.Preprocessing == RecipePreprocessing.PadRgbBytes &&
        (_recipe.Crop.Height != _inputSize || _recipe.Crop.Width > _inputSize)
            ? $"Gray padding requires Crop H = {_inputSize} px and Crop W ≤ {_inputSize} px. " +
              $"Current crop: {_recipe.Crop.Width} × {_recipe.Crop.Height} px."
            : null;

    public PartsInspector(InspectionRecipe recipe)
    {
        recipe.Validate();
        _recipe = recipe;
        _ngRules = recipe.GetNgRules().ToDictionary(rule => rule.OutputIndex);

        string model = recipe.GetModelPath();
        if (!File.Exists(model))
            throw new FileNotFoundException($"The ONNX model for {recipe.PartNumber} is missing: {model}", model);

        var session = new InferenceSession(model);
        try
        {
            _inputSize = ClassifierInfo.ValidateRecipe(session, recipe);
            _session = session;
        }
        catch
        {
            session.Dispose();
            throw;
        }
    }

    public InspectionResult Inspect(byte[] snapshot)
    {
        using var frame = Cv2.ImDecode(snapshot, ImreadModes.Color);
        return InspectDecoded(frame, snapshot);
    }

    internal InspectionResult InspectDecoded(Mat frame, byte[] snapshot, bool includeOverlay = true)
    {
        if (frame.Empty())
            return new(InspectionVerdict.Review, Detail: "Camera frame could not be decoded.");
        if (frame.Width != _recipe.FrameWidth || frame.Height != _recipe.FrameHeight)
        {
            return new(InspectionVerdict.Review, Preview: snapshot, Detail:
                $"Camera returned {frame.Width} × {frame.Height}. Expected the calibrated {_recipe.FrameWidth} × {_recipe.FrameHeight} view for {_recipe.PartNumber}.");
        }
        if (CropSizeError is { } cropSizeError)
            return new(InspectionVerdict.Review, Preview: snapshot, Detail: cropSizeError);

        var region = _recipe.Crop;
        using var crop = new Mat(frame, new Rect(region.X, region.Y, region.Width, region.Height));
        bool useSingleAlignment = _ngRules.Count == 1 && _ngRules.Values.Single().Alignment is not null;
        PixelRegion? alignedBox = null;
        if (useSingleAlignment)
        {
            alignedBox = AlignBox(crop, _ngRules.Values.Single());
            if (alignedBox is null)
                return new(InspectionVerdict.Review, Preview: snapshot, Detail: "The NG box could not be aligned inside the crop.");
        }

        float[] rgb = MakeInput(crop);
        using var input = OrtValue.CreateTensorValueFromMemory(rgb, new long[] { 1, 3, _inputSize, _inputSize });
        using var options = new RunOptions();
        using var outputs = _session.Run(options,
            new Dictionary<string, OrtValue> { [_session.InputNames[0]] = input }, _session.OutputNames);
        var scores = outputs.First().GetTensorDataAsSpan<float>();
        const string invalidScores = "The classifier must return one probability per class.";
        if (scores.Length != _ngRules.Count + 1)
            return new(InspectionVerdict.Review, Preview: snapshot, Detail: invalidScores);

        int winner = _recipe.GoodClassIndex;
        double total = 0;
        for (int index = 0; index < scores.Length; index++)
        {
            float score = scores[index];
            if (!float.IsFinite(score) || score is < 0 or > 1)
                return new(InspectionVerdict.Review, Preview: snapshot, Detail: invalidScores);
            total += score;
            if (score > scores[winner])
                winner = index;
        }
        if (Math.Abs(total - 1) > 0.01)
            return new(InspectionVerdict.Review, Preview: snapshot, Detail: invalidScores);
        if (winner == _recipe.GoodClassIndex)
            return new(InspectionVerdict.Good, scores[winner], snapshot);

        var rule = _ngRules[winner];
        if ((alignedBox ?? AlignBox(crop, rule)) is not { } box)
            return new(InspectionVerdict.Review, Preview: snapshot,
                Detail: $"The NG box for {rule.DefectName} could not be aligned inside the crop.");
        if (!includeOverlay)
            return new(InspectionVerdict.Ng, scores[winner], DefectName: rule.DefectName);
        var topLeft = new Point(region.X + box.X, region.Y + box.Y);
        var bottomRight = new Point(topLeft.X + box.Width - 1, topLeft.Y + box.Height - 1);
        Cv2.Rectangle(frame, topLeft, bottomRight, new Scalar(0, 0, 255), 3);
        if (!Cv2.ImEncode(".png", frame, out byte[] preview))
            throw new IOException("Could not encode the inspection preview.");
        return new(InspectionVerdict.Ng, scores[winner], preview, DefectName: rule.DefectName);
    }

    private static PixelRegion? AlignBox(Mat crop, NgClassRule rule)
    {
        var box = rule.Box;
        if (rule.Alignment is { } alignment)
        {
            if (FindShoulderOffset(crop, alignment) is not { } offset)
                return null;
            box = box with { X = box.X + offset.X, Y = box.Y + offset.Y };
        }
        return box.Fits(crop.Width, crop.Height) ? box : null;
    }

    private float[] MakeInput(Mat crop)
    {
        using var image = new Mat();
        bool pad = _recipe.Preprocessing == RecipePreprocessing.PadRgbBytes;
        if (pad)
        {
            int padding = _inputSize - crop.Width;
            Cv2.CopyMakeBorder(crop, image, 0, 0, padding / 2, padding - padding / 2,
                BorderTypes.Constant | BorderTypes.Isolated, Scalar.All(114));
        }
        else if (_recipe.Preprocessing == RecipePreprocessing.PadResizeNormalizedRgb)
        {
            using var square = new Mat();
            int side = Math.Max(crop.Width, crop.Height);
            int horizontal = side - crop.Width;
            int vertical = side - crop.Height;
            Cv2.CopyMakeBorder(crop, square, vertical / 2, vertical - vertical / 2,
                horizontal / 2, horizontal - horizontal / 2, BorderTypes.Constant | BorderTypes.Isolated,
                Scalar.All(114));
            Cv2.Resize(square, image, new Size(_inputSize, _inputSize), 0, 0, InterpolationFlags.Area);
        }
        else
        {
            Cv2.Resize(crop, image, new Size(_inputSize, _inputSize), 0, 0, InterpolationFlags.Area);
        }

        float divisor = pad ? 1f : 255f;
        int plane = _inputSize * _inputSize;
        var rgb = new float[3 * plane];
        for (int y = 0; y < _inputSize; y++)
        {
            var row = image.RowSpan<Vec3b>(y);
            for (int x = 0; x < _inputSize; x++)
            {
                int offset = y * _inputSize + x;
                rgb[offset] = row[x].Item2 / divisor;
                rgb[plane + offset] = row[x].Item1 / divisor;
                rgb[2 * plane + offset] = row[x].Item0 / divisor;
            }
        }
        return rgb;
    }

    private static Point? FindShoulderOffset(Mat crop, ShoulderAlignment reference)
    {
        int rows = crop.Rows;
        int columns = crop.Cols;
        using var white = new Mat(rows, columns, MatType.CV_8UC1);
        for (int y = 0; y < rows; y++)
        {
            var input = crop.RowSpan<Vec3b>(y);
            var output = white.RowSpan<byte>(y);
            for (int x = 0; x < columns; x++)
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
        using var edge = new Mat(rows, 1, MatType.CV_16UC1);
        for (int y = 0; y < rows; y++)
        {
            var row = labels.RowSpan<int>(y);
            int x = row.IndexOf(part);
            if (top < 0 && x >= 0)
                top = y;
            edge.Set(y, 0, (ushort)(x >= 0 ? x : columns));
        }

        using var smooth = new Mat();
        Cv2.MedianBlur(edge, smooth, 5);
        int shoulder = -1;
        int largestStep = 0;
        for (int y = top + 155; y + 7 < rows; y++)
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

        return new Point(uprightX - reference.UprightX, shoulder - reference.ShoulderY);
    }

    public void Dispose() => _session.Dispose();
}
