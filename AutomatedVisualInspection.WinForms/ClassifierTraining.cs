using AutomatedVisualInspection.Vision.Detectors;
using AutomatedVisualInspection.Vision.Training;

namespace AutomatedVisualInspection.WinForms;

internal static class ClassifierTraining
{
    public static async Task<string> RunAsync(ImportedDataset dataset, string partNumber, int epochs,
        int imageSize, IProgress<TrainingUpdate> progress)
    {
        const string script = "train_classifier.py";
        string root = TrainingPython.FindRoot(script);
        string weights = TrainingPython.RequireFile(root, "yolo26n-cls.pt");
        string run = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "VisionQuest", "Training", partNumber, $"{DateTime.UtcNow:yyyyMMdd-HHmmss}-{Guid.NewGuid():N}");
        string candidate = Path.Combine(run, "candidate.onnx");

        string[] arguments = ["--data", dataset.Folder, "--run-dir", run,
            "--weights", weights, "--epochs", epochs.ToString(), "--imgsz", imageSize.ToString(), "--device", "cpu"];

        progress.Report(new($"Dataset  {dataset.Folder}"));
        progress.Report(new($"Run folder  {run}"));
        await TrainingPython.RunAsync(root, script, arguments,
            line => TrainingPython.ReportTrainingLine(line, epochs, progress), line => progress.Report(new(line)))
            .ConfigureAwait(false);
        if (!File.Exists(candidate))
            throw new FileNotFoundException("Training finished without exporting candidate.onnx.", candidate);

        var model = await Task.Run(() => ClassifierInfo.Read(candidate)).ConfigureAwait(false);
        if (!model.PadBeforeResize || model.InputSize != imageSize ||
            !model.Labels.Order(StringComparer.Ordinal).SequenceEqual(dataset.Classes.Order(StringComparer.Ordinal)))
            throw new InvalidDataException("The exported candidate's input size, preprocessing or labels do not match the training run.");
        progress.Report(new($"Exported  {candidate}"));
        return candidate;
    }

}
