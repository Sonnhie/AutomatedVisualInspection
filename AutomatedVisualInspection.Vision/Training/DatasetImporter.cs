namespace AutomatedVisualInspection.Vision.Training;

public sealed record ImportedDataset(
    string Folder, int TrainGood, int TrainNg, int ValGood, int ValNg, IReadOnlyList<string> Classes);

public static class DatasetImporter
{
    private static readonly HashSet<string> Extensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".jpg", ".jpeg", ".png", ".bmp"
    };

    public static ImportedDataset CopyDataset(
        string source, string partFolder, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        source = Path.GetFullPath(source);
        partFolder = Path.GetFullPath(partFolder);
        var relative = Path.GetRelativePath(source, partFolder);
        if (!Path.IsPathRooted(relative) && relative != ".." &&
            !relative.StartsWith(".." + Path.DirectorySeparatorChar, StringComparison.Ordinal))
            throw new InvalidDataException("The import destination must be outside the source dataset.");

        string train = Path.Combine(source, "train");
        string val = Path.Combine(source, "val");
        string[] classes = ReadClasses(train);
        string[] validationClasses = ReadClasses(val);
        if (!classes.SequenceEqual(validationClasses))
            throw new InvalidDataException("Use identical class folder names in train and val. " +
                $"Train has [{string.Join(", ", classes)}]. Val has [{string.Join(", ", validationClasses)}].");

        RejectLinks(partFolder);
        Directory.CreateDirectory(partFolder);
        string staging = Path.Combine(partFolder, $".import-{Guid.NewGuid():N}");
        Directory.CreateDirectory(staging);
        try
        {
            var training = CopySplit(train);
            var validation = CopySplit(val);

            // Publish the complete dataset in one rename. Two imports can finish concurrently.
            for (int version = 1; ; version++)
            {
                cancellationToken.ThrowIfCancellationRequested();
                string destination = Path.Combine(partFolder, $"v{version:D3}");
                if (Path.Exists(destination))
                    continue;
                try
                {
                    Directory.Move(staging, destination);
                    return new(destination, training.Good, training.Ng, validation.Good, validation.Ng, classes);
                }
                catch (IOException) when (Path.Exists(destination))
                {
                    // Another import claimed this version. Try the next version.
                }
            }
        }
        finally
        {
            if (Directory.Exists(staging))
                Directory.Delete(staging, recursive: true);
        }

        (int Good, int Ng) CopySplit(string split)
        {
            int good = 0, ng = 0;
            foreach (var (label, image) in ReadImages(split, classes, cancellationToken))
            {
                string target = Path.Combine(staging, Path.GetRelativePath(source, image));
                Directory.CreateDirectory(Path.GetDirectoryName(target)!);
                File.Copy(image, target);
                if (IsGood(label))
                    good++;
                else
                    ng++;
            }
            return (good, ng);
        }
    }

    internal static bool IsGood(string label) => label.Equals("good", StringComparison.OrdinalIgnoreCase);

    internal static string[] ReadClasses(string split)
    {
        if (!Directory.Exists(split))
            throw new InvalidDataException($"Missing {Path.GetFileName(split)} folder. Select the folder containing train and val.");
        RejectLinks(split);
        string[] classes = new DirectoryInfo(split).EnumerateDirectories()
            .Select(folder => folder.Name)
            .Order(StringComparer.Ordinal)
            .ToArray();
        if (classes.Length < 2 || classes.Count(IsGood) != 1)
            throw new InvalidDataException($"{Path.GetFileName(split)} needs one good folder and at least one NG class folder.");
        if (classes.Distinct(StringComparer.OrdinalIgnoreCase).Count() != classes.Length ||
            classes.Any(name => name.Trim() != name))
            throw new InvalidDataException("Use unique class names without leading or trailing spaces.");
        return classes;
    }

    internal static IEnumerable<(string Label, string Image)> ReadImages(
        string split, IReadOnlyList<string> classes, CancellationToken cancellationToken)
    {
        var options = new EnumerationOptions
        {
            RecurseSubdirectories = true,
            AttributesToSkip = FileAttributes.ReparsePoint,
            IgnoreInaccessible = false
        };
        foreach (string label in classes)
        {
            cancellationToken.ThrowIfCancellationRequested();
            string folder = Path.Combine(split, label);
            RejectLinks(folder);
            bool found = false;
            foreach (string file in Directory.EnumerateFiles(folder, "*", options))
            {
                cancellationToken.ThrowIfCancellationRequested();
                if (!Extensions.Contains(Path.GetExtension(file)))
                    continue;
                found = true;
                yield return (label, file);
            }
            if (!found)
                throw new InvalidDataException($"No JPG, JPEG, PNG or BMP images found in {Path.GetFileName(split)}/{label}.");
        }
    }

    private static void RejectLinks(string path)
    {
        for (DirectoryInfo? folder = new(path); folder is not null; folder = folder.Parent)
        {
            if (folder.Exists && folder.Attributes.HasFlag(FileAttributes.ReparsePoint))
                throw new InvalidDataException($"Choose a regular folder instead of a linked folder: {folder.FullName}");
        }
    }
}
