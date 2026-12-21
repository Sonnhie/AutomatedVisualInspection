using System.Diagnostics;
using System.Text;

namespace AutomatedVisualInspection.WinForms;

internal sealed record TrainingUpdate(string? Message = null, int? Epoch = null);

internal static class TrainingPython
{
    public static async Task RunAsync(string root, string script, IEnumerable<string> arguments,
        Action<string> output, Action<string> error)
    {
        string python = RequireFile(root, "AITraining", ".venv", "Scripts", "python.exe");
        var start = new ProcessStartInfo(python)
        {
            WorkingDirectory = root,
            UseShellExecute = false,
            CreateNoWindow = true,
            RedirectStandardOutput = true,
            RedirectStandardError = true,
            StandardOutputEncoding = Encoding.UTF8,
            StandardErrorEncoding = Encoding.UTF8
        };
        foreach (string argument in new[] { "-B", "-u", RequireFile(root, "AITraining", script) }.Concat(arguments))
            start.ArgumentList.Add(argument);
        start.Environment["PYTHONUTF8"] = "1";

        using var process = Process.Start(start) ?? throw new IOException($"Could not start {script}.");
        string? lastError = null;
        var stdout = ReadLinesAsync(process.StandardOutput, output);
        var stderr = ReadLinesAsync(process.StandardError, line =>
        {
            lastError = line;
            error(line);
        });
        await Task.WhenAll(stdout, stderr, process.WaitForExitAsync()).ConfigureAwait(false);
        if (process.ExitCode != 0)
            throw new InvalidDataException($"Python exited with code {process.ExitCode}. {lastError}");
    }

    public static void ReportTrainingLine(string line, int epochs, IProgress<TrainingUpdate> progress)
    {
        var fields = line.Split('|');
        if (fields is ["AVI_EPOCH", var done, var total] && int.TryParse(done, out int epoch) &&
            int.TryParse(total, out int count) && count == epochs && epoch >= 0 && epoch <= count)
            progress.Report(new(Epoch: epoch));
        else if (!line.StartsWith("AVI_EXPORT|", StringComparison.Ordinal))
            progress.Report(new(line));
    }

    private static async Task ReadLinesAsync(StreamReader reader, Action<string> receive)
    {
        while (await reader.ReadLineAsync().ConfigureAwait(false) is { } line)
        {
            if (!string.IsNullOrWhiteSpace(line))
                receive(line);
        }
    }

    public static string FindRoot(string script)
    {
        if (Environment.GetEnvironmentVariable("AVI_TRAINING_ROOT") is { Length: > 0 } configured)
            return Path.GetFullPath(configured);

        for (DirectoryInfo? directory = new(AppContext.BaseDirectory); directory is not null; directory = directory.Parent)
        {
            if (File.Exists(Path.Combine(directory.FullName, "AITraining", script)))
                return directory.FullName;
        }
        throw new DirectoryNotFoundException(
            $"Could not find AITraining/{script}. Set AVI_TRAINING_ROOT to the project folder on the training computer.");
    }

    public static string RequireFile(params string[] segments)
    {
        string path = Path.Combine(segments);
        if (!File.Exists(path))
            throw new FileNotFoundException($"Missing training dependency. Check {path}", path);
        return path;
    }
}
