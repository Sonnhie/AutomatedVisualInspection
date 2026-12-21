using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.Test;

public sealed class InspectionRecipeStoreTests
{
    [Fact]
    public void SavesAndReloadsTheValuesForTheSelectedPart()
    {
        using var workspace = new RecipeWorkspace();
        var original = InspectionRecipe.Part001;
        var anotherPart = original with
        {
            PartNumber = "PART-002",
            DefectName = "Short tab",
            Crop = original.Crop with { X = 520 },
            NgBox = new PixelRegion(160, 190, 40, 90),
            Alignment = null
        };
        workspace.Store.Save(anotherPart);

        var restarted = new InspectionRecipeStore(workspace.Directory.FullName);
        Assert.Equal(new[] { "PART-001", "PART-002" }, restarted.PartNumbers());
        Assert.Equal(anotherPart, restarted.Load("PART-002"));
        Assert.Equal(original, restarted.Load("PART-001"));
    }

    [Fact]
    public void RejectsAnInvalidEditAndKeepsThePreviouslySavedRecipe()
    {
        using var workspace = new RecipeWorkspace();
        var original = InspectionRecipe.Part001 with { PartNumber = "PART-002" };
        workspace.Store.Save(original);
        var invalid = original with { NgBox = original.NgBox with { X = original.Crop.Width } };

        Assert.Throws<InvalidDataException>(() => workspace.Store.Save(invalid));
        Assert.Equal(original, workspace.Store.Load("PART-002"));
    }

    [Fact]
    public void ExplainsWhyThePart001CropCannotFitAValidationCropPhoto()
    {
        var recipe = InspectionRecipe.Part001 with { FrameWidth = 450, FrameHeight = 450 };

        var error = Assert.Throws<InvalidDataException>(recipe.Validate);

        Assert.Contains("450 × 450", error.Message);
        Assert.Contains("X=500, Y=650, W=310, H=450", error.Message);
    }

    [Fact]
    public void ExplainsHowToSetMissingFrameDimensions()
    {
        var recipe = InspectionRecipe.Part001 with { FrameWidth = 0, FrameHeight = 0 };

        var error = Assert.Throws<InvalidDataException>(recipe.Validate);

        Assert.Contains("Open a full-frame photo", error.Message);
    }

    private sealed class RecipeWorkspace : IDisposable
    {
        public DirectoryInfo Directory { get; } = System.IO.Directory.CreateTempSubdirectory("avi-recipes-");
        public InspectionRecipeStore Store => new(Directory.FullName);
        public void Dispose()
        {
            foreach (var file in Directory.EnumerateFiles())
                file.Delete();
            Directory.Delete();
        }
    }
}
