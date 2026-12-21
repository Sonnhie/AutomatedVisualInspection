namespace AutomatedVisualInspection.Vision.Detectors;

public enum RecipePreprocessing { PadRgbBytes = 1, ResizeNormalizedRgb, PadResizeNormalizedRgb }

public readonly record struct PixelRegion(int X, int Y, int Width, int Height)
{
    public bool Fits(int width, int height) =>
        X >= 0 && Y >= 0 && Width > 0 && Height > 0 &&
        X <= width - Width && Y <= height - Height;
}

public sealed record ShoulderAlignment(int UprightX, int ShoulderY);

// Box and Alignment use crop-local pixels. ModelLabel is the stable ONNX name,
// while DefectName is the text that the operator sees.
public sealed record NgClassRule(
    int OutputIndex,
    string DefectName,
    PixelRegion Box,
    ShoulderAlignment? Alignment = null,
    string? ModelLabel = null);

public sealed record InspectionRecipe(
    string PartNumber,
    string ModelPath,
    int FrameWidth,
    int FrameHeight,
    PixelRegion Crop,
    PixelRegion NgBox,
    RecipePreprocessing Preprocessing,
    int GoodClassIndex,
    string DefectName,
    ShoulderAlignment? Alignment)
{
    public IReadOnlyList<NgClassRule>? NgClasses { get; init; }

    public static InspectionRecipe Part001 { get; } = new(
        "PART-001", "AIModels/part001-tab-classifier.onnx", 1536, 2048,
        new(500, 650, 310, 450), new(146, 182, 49, 107),
        RecipePreprocessing.PadRgbBytes, 1, "FullLock", new(176, 275));

    public string GetModelPath() => Path.GetFullPath(ModelPath, AppContext.BaseDirectory);

    // Older two-class recipe files only stored the GOOD index and one NG box.
    public IReadOnlyList<NgClassRule> GetNgRules() =>
        NgClasses ?? [new(1 - GoodClassIndex, DefectName, NgBox, Alignment)];

    public bool SameSettingsAs(InspectionRecipe? other) =>
        other is not null &&
        (this with { NgClasses = other.NgClasses }) == other &&
        GetNgRules().SequenceEqual(other.GetNgRules());

    public void Validate()
    {
        if (GetValidationError() is { } error)
            throw new InvalidDataException(error);
    }

    public static string? GetCropValidationError(int frameWidth, int frameHeight, PixelRegion crop)
    {
        if (frameWidth <= 0 || frameHeight <= 0)
            return "Frame W / H are required. Open a full-frame photo or capture a reference.";
        if (crop.Width <= 0 || crop.Height <= 0)
            return "Draw the inspection crop on the full-frame reference or enter its X / Y / W / H.";
        if (!crop.Fits(frameWidth, frameHeight))
        {
            return $"Crop X={crop.X}, Y={crop.Y}, W={crop.Width}, H={crop.Height} does not fit the " +
                $"{frameWidth} × {frameHeight} frame. Open a full-frame photo or redraw the crop.";
        }

        return null;
    }

    public string? GetValidationError()
    {
        if (string.IsNullOrWhiteSpace(ModelPath))
            return "Choose an ONNX model.";
        if (GetCropValidationError(FrameWidth, FrameHeight, Crop) is { } cropError)
            return cropError;
        if (!Enum.IsDefined(Preprocessing))
            return "Choose a preprocessing method.";

        var rules = GetNgRules();
        if (rules.Count == 0 || GoodClassIndex < 0 || GoodClassIndex > rules.Count)
            return "The recipe needs a valid GOOD index and at least one NG class.";

        var indexes = new HashSet<int> { GoodClassIndex };
        var labels = new HashSet<string>(StringComparer.OrdinalIgnoreCase) { "good" };
        foreach (var rule in rules)
        {
            if (rule is null || rule.OutputIndex < 0 || rule.OutputIndex > rules.Count ||
                !indexes.Add(rule.OutputIndex))
                return "Map each model output to exactly one class.";
            if (rule.ModelLabel is { } label && (string.IsNullOrWhiteSpace(label) || !labels.Add(label)))
                return "Each NG model label must be unique and distinct from GOOD.";
            if (string.IsNullOrWhiteSpace(rule.DefectName))
                return $"Enter a defect name for output {rule.OutputIndex}.";
            if (!rule.Box.Fits(Crop.Width, Crop.Height))
                return $"Draw a box for {rule.DefectName} inside the inspection crop.";
            if (rule.Alignment is { } reference && (reference.UprightX < 0 || reference.UprightX >= Crop.Width ||
                reference.ShoulderY < 0 || reference.ShoulderY >= Crop.Height))
                return $"The reference edge and shoulder for {rule.DefectName} must be inside the crop.";
        }

        return null;
    }
}
