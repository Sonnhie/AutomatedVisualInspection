using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Vision.Training;
using OpenCvSharp;

namespace AutomatedVisualInspection.Test;

public sealed class ClassificationCaptureTests
{
    [Fact]
    public void SavesUnannotatedFullFramesToTheSelectedSplitAndClass()
    {
        using var folder = new Workspace();
        byte[] frame = CreateFrame();
        var good = ClassificationCapture.Save(folder.Path, "PART-001", "G01",
            CaptureSplit.Train, CaptureLabel.Good, frame);
        var ng = ClassificationCapture.Save(folder.Path, "PART-001", "N01",
            CaptureSplit.Validation, CaptureLabel.FullLockNg, frame);

        Assert.Equal(Path.Combine("train", "good", "sample-G01"), Path.GetDirectoryName(Path.GetRelativePath(folder.Path, good.Path)));
        Assert.Equal(Path.Combine("val", "full_lock_ng", "sample-N01"), Path.GetDirectoryName(Path.GetRelativePath(folder.Path, ng.Path)));
        Assert.Equal((10, 8), (good.Width, good.Height));
        using var fromCamera = Cv2.ImDecode(frame, ImreadModes.Color);
        using var saved = Cv2.ImRead(good.Path, ImreadModes.Color);
        Assert.Equal(0, Cv2.Norm(fromCamera, saved, NormTypes.INF));
    }

    [Fact]
    public void WritesExactlyTheSavedCropAndPreventsMixingWithFullViews()
    {
        using var folder = new Workspace();
        byte[] frame = CreateFrame();
        var recipe = InspectionRecipe.Part001 with { FrameWidth = 10, FrameHeight = 8, Crop = new(3, 2, 4, 5) };
        var photo = ClassificationCapture.Save(folder.Path, "PART-001", "A01",
            CaptureSplit.Train, CaptureLabel.FullLockNg, frame, recipe);
        using var original = Cv2.ImDecode(frame, ImreadModes.Color);
        using var expected = new Mat(original, new Rect(3, 2, 4, 5));
        using var saved = Cv2.ImRead(photo.Path, ImreadModes.Color);
        Assert.Equal((4, 5), (photo.Width, photo.Height));
        Assert.Equal(0, Cv2.Norm(expected, saved, NormTypes.INF));

        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-001", "A02",
            CaptureSplit.Train, CaptureLabel.Good, frame));
        Assert.Single(Directory.GetFiles(folder.Path, "*.png", SearchOption.AllDirectories));
    }

    [Fact]
    public void RejectsIncompatibleCameraSizeAndReusingAPartAcrossSplits()
    {
        using var folder = new Workspace();
        byte[] frame = CreateFrame();
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-001", "A01",
            CaptureSplit.Train, CaptureLabel.Good, frame, InspectionRecipe.Part001));
        Assert.Empty(Directory.EnumerateFileSystemEntries(folder.Path));

        ClassificationCapture.Save(folder.Path, "PART-001", "A01", CaptureSplit.Train, CaptureLabel.Good, frame);
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-001", "a01",
            CaptureSplit.Validation, CaptureLabel.FullLockNg, frame));
        Assert.Single(Directory.GetFiles(folder.Path, "*.png", SearchOption.AllDirectories));
    }

    [Fact]
    public void CapturesCustomDefectClassesAndKeepsEachPhysicalPartInOneSplit()
    {
        using var folder = new Workspace();
        byte[] frame = CreateFrame();
        var broken = ClassificationCapture.Save(folder.Path, "PART-002", "A01", CaptureSplit.Train,
            CapturePurpose.Classification, "Broken Tab", frame);
        var scratch = ClassificationCapture.Save(folder.Path, "PART-002", "A01", CaptureSplit.Train,
            CapturePurpose.Classification, "scratch-ng", frame);

        Assert.Equal(Path.Combine("train", "broken_tab", "sample-A01"),
            Path.GetDirectoryName(Path.GetRelativePath(folder.Path, broken.Path)));
        Assert.Equal(Path.Combine("train", "scratch-ng", "sample-A01"),
            Path.GetDirectoryName(Path.GetRelativePath(folder.Path, scratch.Path)));
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-002", "a01",
            CaptureSplit.Validation, CapturePurpose.Classification, "good", frame));
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-002", "A02",
            CaptureSplit.Train, CapturePurpose.Classification, "../escape", frame));
    }

    [Fact]
    public void SavesAnnotationImagesAndRecoversTheDrawnCrop()
    {
        using var folder = new Workspace();
        byte[] frame = CreateFrame();
        var crop = new CaptureCrop(10, 8, new(3, 2, 4, 5));
        var photo = ClassificationCapture.Save(folder.Path, "PART-002", "A01", CaptureSplit.Validation,
            CapturePurpose.Annotation, null, frame, crop);
        var hinted = ClassificationCapture.Save(folder.Path, "PART-002", "A01", CaptureSplit.Validation,
            CapturePurpose.Annotation, "Broken Tab", frame, crop);

        Assert.Equal(Path.Combine("images", "val", "sample-A01"),
            Path.GetDirectoryName(Path.GetRelativePath(folder.Path, photo.Path)));
        Assert.StartsWith("A01-unlabeled-", Path.GetFileName(photo.Path));
        Assert.StartsWith("A01-broken_tab-", Path.GetFileName(hinted.Path));
        Assert.Equal(crop, ClassificationCapture.LoadCrop(folder.Path, "PART-002", CapturePurpose.Annotation));
        using var original = Cv2.ImDecode(frame, ImreadModes.Color);
        using var expected = new Mat(original, new Rect(3, 2, 4, 5));
        using var saved = Cv2.ImRead(photo.Path, ImreadModes.Color);
        Assert.Equal((4, 5), (photo.Width, photo.Height));
        Assert.Equal(0, Cv2.Norm(expected, saved, NormTypes.INF));
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-002", "A01",
            CaptureSplit.Train, CapturePurpose.Annotation, null, frame, crop));
        Assert.Throws<InvalidDataException>(() => ClassificationCapture.Save(folder.Path, "PART-002", "A02",
            CaptureSplit.Validation, CapturePurpose.Classification, "good", frame, crop));
        Assert.Equal(2, Directory.GetFiles(folder.Path, "*.png", SearchOption.AllDirectories).Length);
    }

    [Fact]
    public void ContinuesUsingCaptureFoldersCreatedBeforeAnnotationSupport()
    {
        using var folder = new Workspace();
        File.WriteAllText(Path.Combine(folder.Path, ".dataset-capture.json"),
            """{"PartNumber":"PART-001","FrameWidth":10,"FrameHeight":8,"Crop":{"X":3,"Y":2,"Width":4,"Height":5}}""");
        var crop = ClassificationCapture.LoadCrop(folder.Path, "PART-001", CapturePurpose.Classification);
        var photo = ClassificationCapture.Save(folder.Path, "PART-001", "A01", CaptureSplit.Train,
            CapturePurpose.Classification, "full_lock_ng", CreateFrame(), crop);

        Assert.Equal(new CaptureCrop(10, 8, new(3, 2, 4, 5)), crop);
        Assert.True(File.Exists(photo.Path));
    }

    private static byte[] CreateFrame()
    {
        using var frame = new Mat(8, 10, MatType.CV_8UC3, new Scalar(9, 70, 100));
        frame.Set(4, 6, new Vec3b(6, 10, 200));
        Assert.True(Cv2.ImEncode(".png", frame, out byte[] png));
        return png;
    }

    private sealed class Workspace : IDisposable
    {
        private readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("avi-capture-");
        public string Path => _folder.FullName;
        public void Dispose() => _folder.Delete(recursive: true);
    }
}
