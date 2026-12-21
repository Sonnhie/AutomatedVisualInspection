using AutomatedVisualInspection.Vision.Detectors;
using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Training;

public sealed record CandidateValidation(int Total, int Correct, int FalseGood, int FalseNg)
{
    public int WrongDefect => Total - Correct - FalseGood - FalseNg;
}

public static class CandidateValidator
{
    public static CandidateValidation Validate(ImportedDataset dataset, string modelPath,
        IProgress<int>? progress = null, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        modelPath = Path.GetFullPath(modelPath);
        var model = ClassifierInfo.Read(modelPath);
        if (!model.PadBeforeResize)
            throw new InvalidDataException("Choose a candidate exported by Train Model with gray padding and normalized RGB.");

        string val = Path.Combine(dataset.Folder, "val");
        var classes = DatasetImporter.ReadClasses(val);
        if (!classes.SequenceEqual(dataset.Classes.Order(StringComparer.Ordinal)) ||
            !classes.SequenceEqual(model.Labels.Order(StringComparer.Ordinal)))
            throw new InvalidDataException("The candidate class names must match the imported dataset and validation folders.");

        var images = DatasetImporter.ReadImages(val, classes, cancellationToken).ToArray();
        if (images.Length != dataset.ValGood + dataset.ValNg ||
            images.Count(image => DatasetImporter.IsGood(image.Label)) != dataset.ValGood)
            throw new InvalidDataException("The validation image counts have changed. Import the dataset again.");

        int total = 0, correct = 0, falseGood = 0, falseNg = 0;
        PartsInspector? inspector = null;
        (int Width, int Height) size = default;
        try
        {
            foreach (var (label, image) in images)
            {
                cancellationToken.ThrowIfCancellationRequested();
                byte[] bytes = File.ReadAllBytes(image);
                using var frame = Cv2.ImDecode(bytes, ImreadModes.Color);
                if (frame.Empty())
                    throw new InvalidDataException($"Could not decode validation image {image}.");

                if (inspector is null || size != (frame.Width, frame.Height))
                {
                    var recipe = ValidationRecipe(model, modelPath, frame.Width, frame.Height);
                    inspector?.Dispose();
                    inspector = null;
                    inspector = new PartsInspector(recipe);
                    size = (frame.Width, frame.Height);
                }

                var result = inspector.InspectDecoded(frame, bytes, includeOverlay: false);
                if (result.Verdict == InspectionVerdict.Review)
                    throw new InvalidDataException($"Cannot validate {image}. {result.Detail}");
                bool predictedGood = result.Verdict == InspectionVerdict.Good;
                string predicted = predictedGood ? model.Labels[model.GoodClassIndex] :
                    result.DefectName ?? throw new InvalidDataException("The candidate returned an unnamed NG class.");
                if (label == predicted)
                    correct++;
                else if (predictedGood)
                    falseGood++;
                else if (DatasetImporter.IsGood(label))
                    falseNg++;

                total++;
                progress?.Report(total);
            }
            cancellationToken.ThrowIfCancellationRequested();
            return new(total, correct, falseGood, falseNg);
        }
        finally
        {
            inspector?.Dispose();
        }
    }

    private static InspectionRecipe ValidationRecipe(ClassifierInfo model, string modelPath, int width, int height)
    {
        // The dataset already contains crops. Boxes here satisfy the inspector's geometry
        // contract only. Operators draw the actual per-class boxes in Recipe Setup.
        PixelRegion fullImage = new(0, 0, width, height);
        var rules = model.Labels.Select((label, index) =>
            new NgClassRule(index, label, fullImage, ModelLabel: label))
            .Where(rule => rule.OutputIndex != model.GoodClassIndex)
            .ToArray();
        return new InspectionRecipe("VALIDATION", modelPath, width, height, fullImage, fullImage,
            RecipePreprocessing.PadResizeNormalizedRgb, model.GoodClassIndex, rules[0].DefectName, null)
        {
            NgClasses = rules
        };
    }
}
