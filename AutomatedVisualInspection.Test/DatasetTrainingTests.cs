using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Vision.Training;
using OpenCvSharp;

namespace AutomatedVisualInspection.Test;

public sealed class DatasetTrainingTests
{
    [Fact]
    public void CopiesMultipleDefectClassesAndValidatesAllThreeClassNames()
    {
        using var workspace = new Workspace();
        using var model = new TestClassifier("""{"2":"short_ng","0":"broken_ng","1":"good"}""");
        foreach (string split in new[] { "train", "val" })
        {
            workspace.WriteImage(split, "good", new Scalar(45, 160, 50));
            workspace.WriteImage(split, "short_ng", new Scalar(160, 45, 50));
            workspace.WriteImage(split, "broken_ng", new Scalar(45, 50, 160));
        }

        var imported = DatasetImporter.CopyDataset(workspace.Source, workspace.Imports);
        Assert.Equal("v001", Path.GetFileName(imported.Folder));
        Assert.Equal((1, 2, 1, 2), (imported.TrainGood, imported.TrainNg, imported.ValGood, imported.ValNg));
        Assert.Equal(new[] { "broken_ng", "good", "short_ng" }, imported.Classes);
        Assert.Equal("v002", Path.GetFileName(DatasetImporter.CopyDataset(workspace.Source, workspace.Imports).Folder));
        Assert.Equal(new CandidateValidation(3, 3, 0, 0), CandidateValidator.Validate(imported, model.ModelPath));
    }

    [Fact]
    public void RejectsDifferentClassFoldersWithoutPublishingAnImport()
    {
        using var workspace = new Workspace();
        workspace.WriteImage("train", "good", Scalar.All(0));
        workspace.WriteImage("train", "broken_ng", Scalar.All(0));
        workspace.WriteImage("val", "good", Scalar.All(0));
        workspace.WriteImage("val", "short_ng", Scalar.All(0));
        Assert.Throws<InvalidDataException>(() => DatasetImporter.CopyDataset(workspace.Source, workspace.Imports));
        Assert.False(Directory.Exists(workspace.Imports));
    }

    [Fact]
    public void InspectorDrawsTheWinningDefectBoxAtTheCropOffset()
    {
        using var model = new TestClassifier();
        var info = ClassifierInfo.Read(model.ModelPath);
        Assert.Equal(1, info.GoodClassIndex);
        Assert.Equal(new[] { "broken_ng", "good", "short_ng" }, info.Labels);

        var broken = new NgClassRule(0, "Broken edge", new(0, 0, 6, 6), ModelLabel: "broken_ng");
        var shortTab = new NgClassRule(2, "Short tab", new(10, 10, 8, 8), ModelLabel: "short_ng");
        var recipe = new InspectionRecipe("PART-TEST", model.ModelPath, 30, 30, new(5, 6, 20, 20), broken.Box,
            RecipePreprocessing.PadResizeNormalizedRgb, 1, broken.DefectName, null)
        {
            NgClasses = [broken, shortTab]
        };
        using var inspector = new PartsInspector(recipe);
        using var frame = new Mat(30, 30, MatType.CV_8UC3, new Scalar(160, 45, 50));
        Cv2.ImEncode(".png", frame, out byte[] snapshot);
        var result = inspector.Inspect(snapshot);

        Assert.Equal(InspectionVerdict.Ng, result.Verdict);
        Assert.Equal("Short tab", result.DefectName);
        using var preview = Cv2.ImDecode(Assert.IsType<byte[]>(result.Preview), ImreadModes.Color);
        Assert.Equal(new Vec3b(0, 0, 255), preview.At<Vec3b>(16, 15));
        Assert.Equal(new Vec3b(160, 45, 50), preview.At<Vec3b>(6, 5));
    }

    [Fact]
    public void KeepsBoxByClassLabelWhenAReplacementModelMovesTheOutput()
    {
        using var previous = new TestClassifier();
        using var candidate = new TestClassifier("""{"0":"short_ng","1":"good","2":"broken_ng"}""");
        var rules = ClassifierInfo.Read(previous.ModelPath).CreateNgRules(null).ToArray();
        rules[0] = rules[0] with { Box = new(1, 2, 3, 4) };
        var recipe = InspectionRecipe.Part001 with { ModelPath = previous.ModelPath, NgClasses = rules };
        var reloaded = ClassifierInfo.Read(candidate.ModelPath).CreateNgRules(recipe);
        Assert.Equal(default, reloaded[0].Box);
        Assert.Equal(rules[0] with { OutputIndex = 2 }, reloaded[1]);
    }

    private sealed class Workspace : IDisposable
    {
        private readonly DirectoryInfo _directory = Directory.CreateTempSubdirectory("avi-dataset-");
        public string Source => Path.Combine(_directory.FullName, "source");
        public string Imports => Path.Combine(_directory.FullName, "imports");

        public void WriteImage(string split, string label, Scalar color)
        {
            string folder = Path.Combine(Source, split, label);
            Directory.CreateDirectory(folder);
            using var image = new Mat(8, 8, MatType.CV_8UC3, color);
            Assert.True(Cv2.ImWrite(Path.Combine(folder, "image.png"), image));
        }

        public void Dispose() => _directory.Delete(recursive: true);
    }
}
