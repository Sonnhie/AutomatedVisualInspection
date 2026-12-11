using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.WinForms;

public partial class MainForm
{
    private sealed class Part002Recipe : IInspectionRecipe
    {
        private FixedRegionClassifier? _inspector;

        public InspectionResult Inspect(byte[] snapshot)
        {
            string root = AppContext.BaseDirectory;
            _inspector ??= new FixedRegionClassifier(
                Path.Combine(root, "Recipes", "part002.json"),
                Path.Combine(root, "AIModels", "part002-classifier.onnx"));
            var result = _inspector.Inspect(snapshot);

            return result.Verdict switch
            {
                FixedRegionVerdict.Good => new(InspectionStatus.Good, result.Score, result.Preview),
                FixedRegionVerdict.Ng => new(InspectionStatus.Ng, result.Score, result.Preview, result.Defect),
                _ => new(InspectionStatus.Review, Preview: result.Preview, Detail: result.Detail)
            };
        }

        public void Dispose() => _inspector?.Dispose();
    }
}
