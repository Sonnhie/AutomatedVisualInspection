using System.Text.Json;
using System.Text.RegularExpressions;
using AutomatedVisualInspection.Vision.Detectors;
using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Training;

public enum CaptureSplit { Train, Validation }
public enum CaptureLabel { Good, FullLockNg }
public enum CapturePurpose { Classification, Annotation }

public sealed record CaptureCrop(int FrameWidth, int FrameHeight, PixelRegion Region);
public sealed record SavedClassificationPhoto(string Path, byte[] Png, int Width, int Height);

public static class ClassificationCapture
{
    private const string FormatFile = ".dataset-capture.json";
    private static readonly string[] Splits = ["train", "val"];
    private static readonly JsonSerializerOptions JsonOptions = new() { WriteIndented = true };

    public static SavedClassificationPhoto Save(string datasetFolder, string partNumber, string sampleId,
        CaptureSplit split, CaptureLabel label, byte[] snapshot, InspectionRecipe? cropRecipe = null)
    {
        string className = label switch
        {
            CaptureLabel.Good => "good",
            CaptureLabel.FullLockNg => "full_lock_ng",
            _ => throw new InvalidDataException("Choose a class for this capture.")
        };
        if (cropRecipe is not null && cropRecipe.PartNumber != InspectionRecipeStore.NormalizePartNumber(partNumber))
            throw new InvalidDataException("The selected recipe belongs to another part.");
        var crop = cropRecipe is null ? null : new CaptureCrop(cropRecipe.FrameWidth, cropRecipe.FrameHeight, cropRecipe.Crop);
        return Save(datasetFolder, partNumber, sampleId, split, CapturePurpose.Classification, className, snapshot, crop);
    }

    public static string NormalizeDefectName(string name)
    {
        string label = Regex.Replace(name.Trim().ToLowerInvariant(), @"\s+", "_");
        if (label == "good")
            throw new InvalidDataException("GOOD is reserved for images of passing parts. Enter a defect name.");
        if (!Regex.IsMatch(label, @"\A[a-z0-9][a-z0-9_-]{0,63}\z") ||
            Regex.IsMatch(label, @"\A(?:con|prn|aux|nul|com[0-9]|lpt[0-9])\z"))
            throw new InvalidDataException("Enter a defect name using letters, digits, spaces, hyphens or underscores.");
        return label;
    }

    public static CaptureCrop? LoadCrop(string datasetFolder, string partNumber, CapturePurpose purpose)
    {
        string path = Path.Combine(datasetFolder, FormatFile);
        using var stream = File.OpenRead(path);
        var format = JsonSerializer.Deserialize<CaptureFormat>(stream);
        if (format is null || format.PartNumber != InspectionRecipeStore.NormalizePartNumber(partNumber) || format.Purpose != purpose)
            throw new InvalidDataException("This dataset folder belongs to a different part or capture purpose.");
        if (format.Crop is not { } region)
            return null;
        if (InspectionRecipe.GetCropValidationError(format.FrameWidth, format.FrameHeight, region) is { } error)
            throw new InvalidDataException(error);
        return new(format.FrameWidth, format.FrameHeight, region);
    }

    public static SavedClassificationPhoto Save(string datasetFolder, string partNumber, string sampleId,
        CaptureSplit split, CapturePurpose purpose, string? label, byte[] snapshot, CaptureCrop? crop = null)
    {
        if (!Path.IsPathFullyQualified(datasetFolder))
            throw new InvalidDataException("Choose a full path for the dataset folder.");
        datasetFolder = Path.GetFullPath(datasetFolder);
        partNumber = InspectionRecipeStore.NormalizePartNumber(partNumber);
        sampleId = sampleId.Trim().ToUpperInvariant();
        if (!Regex.IsMatch(sampleId, @"\A[A-Z0-9][A-Z0-9_-]{0,63}\z"))
            throw new InvalidDataException("Enter a physical part ID using letters, digits, hyphens or underscores.");
        if (!Enum.IsDefined(split) || !Enum.IsDefined(purpose))
            throw new InvalidDataException("Choose a split and capture purpose.");
        string? className = label is null or "good" ? label : NormalizeDefectName(label);
        if (purpose == CapturePurpose.Classification && className is null)
            throw new InvalidDataException("Choose GOOD or enter a defect class for this capture.");

        if (snapshot.Length == 0)
            throw new InvalidDataException("The camera returned no image.");
        using var frame = Cv2.ImDecode(snapshot, ImreadModes.Color);
        if (frame.Empty())
            throw new InvalidDataException("The camera frame could not be decoded.");
        PixelRegion region = new(0, 0, frame.Width, frame.Height);
        if (crop is not null)
        {
            if (frame.Width != crop.FrameWidth || frame.Height != crop.FrameHeight)
                throw new InvalidDataException($"The camera delivers {frame.Width} × {frame.Height}. " +
                    $"The crop expects {crop.FrameWidth} × {crop.FrameHeight}. Redraw the crop or use Full View.");
            region = crop.Region;
            if (InspectionRecipe.GetCropValidationError(frame.Width, frame.Height, region) is { } error)
                throw new InvalidDataException(error);
        }

        using var image = new Mat(frame, new Rect(region.X, region.Y, region.Width, region.Height));
        if (!Cv2.ImEncode(".png", image, out byte[] png))
            throw new IOException("The capture could not be encoded as a PNG.");

        string splitName = Splits[(int)split];
        string otherSplit = Splits[1 - (int)split];
        bool annotation = purpose == CapturePurpose.Annotation;
        string imagesFolder = annotation ? Path.Combine(datasetFolder, "images") : datasetFolder;
        // The prefix also keeps operator-entered IDs clear of Windows device names.
        string sampleFolder = "sample-" + sampleId;
        Directory.CreateDirectory(datasetFolder);
        // Serialize app writes to this dataset even if two stations open it at once.
        using var writeLock = File.Open(Path.Combine(datasetFolder, ".dataset-capture.lock"),
            FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.None);
        var format = new CaptureFormat(partNumber, frame.Width, frame.Height, crop?.Region, purpose);
        CheckFormat(datasetFolder, format);
        string otherFolder = Path.Combine(imagesFolder, otherSplit);
        string? existingSample = annotation ? Path.Combine(otherFolder, sampleFolder) : null;
        if (!annotation && Directory.Exists(otherFolder))
        {
            existingSample = Directory.EnumerateDirectories(otherFolder)
                .Select(classFolder => Path.Combine(classFolder, sampleFolder))
                .FirstOrDefault(Directory.Exists);
        }
        if (existingSample is not null && Directory.Exists(existingSample))
            throw new InvalidDataException($"Part {sampleId} is already saved under {Path.GetRelativePath(datasetFolder, existingSample)}. " +
                "Keep repeat captures of a physical part in the same split.");

        string targetFolder = annotation
            ? Path.Combine(imagesFolder, splitName, sampleFolder)
            : Path.Combine(imagesFolder, splitName, className!, sampleFolder);
        Directory.CreateDirectory(targetFolder);
        string prefix = annotation ? $"{sampleId}-{className ?? "unlabeled"}-" : "";
        string target = Path.Combine(targetFolder, $"{prefix}{DateTime.UtcNow:yyyyMMdd-HHmmss-fff}-{Guid.NewGuid():N}.png");
        WriteNewFile(target, png);
        return new(target, png, region.Width, region.Height);
    }

    private static void CheckFormat(string folder, CaptureFormat format)
    {
        string path = Path.Combine(folder, FormatFile);
        if (!File.Exists(path))
        {
            string incompatibleRoot = format.Purpose == CapturePurpose.Annotation ? folder : Path.Combine(folder, "images");
            if (Splits.Any(split => Directory.Exists(Path.Combine(incompatibleRoot, split))))
                throw new InvalidDataException("This folder already has images for the other capture purpose. Choose a separate dataset folder.");
            WriteNewFile(path, JsonSerializer.SerializeToUtf8Bytes(format, JsonOptions));
            return;
        }

        using var stream = File.OpenRead(path);
        if (JsonSerializer.Deserialize<CaptureFormat>(stream) != format)
            throw new InvalidDataException("This capture folder is already configured for another part, purpose, frame size or crop. " +
                "Choose a different dataset folder to keep its images consistent.");
    }

    private static void WriteNewFile(string target, byte[] content)
    {
        string temporary = Path.Combine(Path.GetDirectoryName(target)!, $"{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = File.Open(temporary, FileMode.CreateNew, FileAccess.Write, FileShare.None))
                stream.Write(content);
            File.Move(temporary, target);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private sealed record CaptureFormat(string PartNumber, int FrameWidth, int FrameHeight, PixelRegion? Crop,
        CapturePurpose Purpose = CapturePurpose.Classification);
}
