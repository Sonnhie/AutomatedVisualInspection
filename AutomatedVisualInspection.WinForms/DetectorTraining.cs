using System.Text.Json;
using System.Text.Json.Serialization;

namespace AutomatedVisualInspection.WinForms;

internal sealed record DetectionSources(string Train, string Val, string TrainImages, string ValImages);
internal sealed record DetectionSplitSummary(int Images, int Backgrounds, int Boxes, Dictionary<int, int> ClassBoxes);
internal sealed record DetectionDatasetSummary(Dictionary<int, string> Classes, DetectionSplitSummary Train, DetectionSplitSummary Val);
internal sealed record ImportedDetectionDataset(string DataPath, DetectionDatasetSummary Summary);
internal sealed record DetectionCandidate(string Folder, string Checkpoint, string OnnxPath, int ImageSize);
internal sealed record DetectionMetrics(double? Precision, double? Recall, double? Map50,
    [property: JsonPropertyName("map50_95")] double? Map50To95);
internal sealed record DetectionValidation(string PreviewFolder, DetectionMetrics Metrics);

internal static class DetectorTraining
{
    private const string CombineScript = "combine_cvat_yolo_exports.py";
    private const string TrainerScript = "train_yolo.py";
    private static readonly JsonSerializerOptions Json = new() { PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower };

    public static async Task<ImportedDetectionDataset> ImportAsync(string datasetRoot, string partNumber,
        DetectionSources sources, IProgress<string> log)
    {
        string root = TrainingPython.FindRoot(CombineScript);
        string folder = NewRunFolder(Path.Combine(datasetRoot, "Imported", "Detection", partNumber));
        var arguments = new List<string> { "--train", sources.Train, "--val", sources.Val, "--output", folder, "--report-json" };
        if (sources.TrainImages.Length > 0)
            arguments.AddRange(["--train-images", sources.TrainImages]);
        if (sources.ValImages.Length > 0)
            arguments.AddRange(["--val-images", sources.ValImages]);

        string? summary = null;
        await TrainingPython.RunAsync(root, CombineScript, arguments, line =>
        {
            const string prefix = "AVI_DATASET|";
            if (line.StartsWith(prefix, StringComparison.Ordinal))
                summary = line[prefix.Length..];
            else
                log.Report(line);
        }, log.Report).ConfigureAwait(false);

        string data = TrainingPython.RequireFile(folder, "data.yaml");
        return new(data, ReadReport<DetectionDatasetSummary>(summary, "dataset summary"));
    }

    public static async Task<DetectionCandidate> RunAsync(string datasetRoot, string partNumber,
        ImportedDetectionDataset dataset, int epochs, int imageSize, IProgress<TrainingUpdate> progress)
    {
        string root = TrainingPython.FindRoot(TrainerScript);
        string weights = TrainingPython.RequireFile(root, "yolo26n.pt");
        string run = NewRunFolder(Path.Combine(datasetRoot, "Training", "Detection", partNumber));
        string[] arguments = [dataset.DataPath, "--run-dir", run, "--weights", weights,
            "--epochs", epochs.ToString(), "--imgsz", imageSize.ToString(), "--device", "cpu"];
        progress.Report(new($"Dataset  {dataset.DataPath}"));
        progress.Report(new($"Run folder  {run}"));
        await TrainingPython.RunAsync(root, TrainerScript, arguments,
            line => TrainingPython.ReportTrainingLine(line, epochs, progress), line => progress.Report(new(line)))
            .ConfigureAwait(false);

        string checkpoint = TrainingPython.RequireFile(run, "training", "weights", "best.pt");
        string onnx = TrainingPython.RequireFile(run, "training", "weights", "best.onnx");
        progress.Report(new($"Exported  {onnx}"));
        return new(run, checkpoint, onnx, imageSize);
    }

    public static async Task<DetectionValidation> ValidateAsync(ImportedDetectionDataset dataset,
        DetectionCandidate candidate, IProgress<string> log)
    {
        string root = TrainingPython.FindRoot(TrainerScript);
        string run = NewRunFolder(Path.Combine(candidate.Folder, "Validation"));
        string[] arguments = [dataset.DataPath, "--run-dir", run, "--validate-model", candidate.Checkpoint,
            "--imgsz", candidate.ImageSize.ToString(), "--device", "cpu"];
        string? summary = null;
        await TrainingPython.RunAsync(root, TrainerScript, arguments, line =>
        {
            const string prefix = "AVI_VALIDATION|";
            if (line.StartsWith(prefix, StringComparison.Ordinal))
                summary = line[prefix.Length..];
            else
                log.Report(line);
        }, log.Report).ConfigureAwait(false);

        string previews = Path.Combine(run, "previews");
        if (!Directory.EnumerateFiles(previews, "*.png", SearchOption.AllDirectories).Any())
            throw new InvalidDataException("Detector validation did not save any preview images.");
        log.Report($"Saved prediction previews  {previews}");
        return new(previews, ReadReport<DetectionMetrics>(summary, "validation metrics"));
    }

    private static string NewRunFolder(string parent) =>
        Path.Combine(parent, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");

    private static T ReadReport<T>(string? report, string name) where T : class =>
        report is not null && JsonSerializer.Deserialize<T>(report, Json) is { } result
            ? result : throw new InvalidDataException($"Python did not report the {name}.");
}
