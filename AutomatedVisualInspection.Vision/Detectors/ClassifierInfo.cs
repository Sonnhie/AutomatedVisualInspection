using Microsoft.ML.OnnxRuntime;
using System.Globalization;
using System.Text.Json;
using System.Text.RegularExpressions;

namespace AutomatedVisualInspection.Vision.Detectors;

public sealed record ClassifierInfo(int InputSize, int GoodClassIndex, IReadOnlyList<string> Labels)
{
    public bool PadBeforeResize { get; init; }
    public bool HasClassNames { get; init; } = true;

    public static ClassifierInfo Read(string modelPath, InspectionRecipe? legacyRecipe = null)
    {
        using var session = new InferenceSession(modelPath);
        if (legacyRecipe is { NgClasses: null } &&
            string.Equals(legacyRecipe.GetModelPath(), Path.GetFullPath(modelPath), StringComparison.OrdinalIgnoreCase) &&
            !session.ModelMetadata.CustomMetadataMap.ContainsKey("names"))
        {
            var (size, count) = ReadShape(session);
            if (count != 2 || legacyRecipe.GoodClassIndex is < 0 or > 1)
                throw new InvalidDataException("The saved recipe requires two classifier outputs.");
            var labels = legacyRecipe.GoodClassIndex == 0 ? ["good", "ng"] : new[] { "ng", "good" };
            return new(size, legacyRecipe.GoodClassIndex, Array.AsReadOnly(labels)) { HasClassNames = false };
        }
        return Read(session);
    }

    private static (int Size, int Classes) ReadShape(InferenceSession session)
    {
        if (session.InputMetadata.Count != 1 || session.OutputMetadata.Count != 1)
            throw new InvalidDataException("Choose a classifier with one input and one output.");

        var input = session.InputMetadata.Values.Single();
        var output = session.OutputMetadata.Values.Single();
        if (!input.IsTensor || !output.IsTensor ||
            input.ElementType != typeof(float) || input.Dimensions is not [1, 3, > 0, > 0] ||
            input.Dimensions[2] != input.Dimensions[3] ||
            output.ElementType != typeof(float) || output.Dimensions is not [1, >= 2])
            throw new InvalidDataException("Expected a fixed float32 RGB classifier with input [1,3,S,S] and output [1,N].");
        return (input.Dimensions[2], output.Dimensions[1]);
    }

    private static ClassifierInfo Read(InferenceSession session)
    {
        var (size, count) = ReadShape(session);
        var metadata = session.ModelMetadata.CustomMetadataMap;
        if (metadata.TryGetValue("task", out string? task) && task is not ("classify" or "classification"))
            throw new InvalidDataException("Choose a classification ONNX model.");
        if (!metadata.TryGetValue("names", out string? names) || string.IsNullOrWhiteSpace(names))
            throw new InvalidDataException("The model needs 'names' metadata. Export it again with class names.");

        var labels = new string[count];
        var unique = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        int goodIndex = -1;
        try
        {
            foreach (var (key, label) in ParseNames(names.Trim()))
            {
                if (!int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out int index) ||
                    index >= count || labels[index] is not null)
                    throw new InvalidDataException($"Expected one entry per output index from 0 to {count - 1}.");
                if (string.IsNullOrWhiteSpace(label) || label != label.Trim() || !unique.Add(label))
                    throw new InvalidDataException("Choose unique class names with no surrounding spaces.");
                labels[index] = label;
                if (label.Equals("good", StringComparison.OrdinalIgnoreCase))
                    goodIndex = index;
            }
        }
        catch (Exception ex) when (ex is JsonException or InvalidOperationException or RegexMatchTimeoutException)
        {
            throw new InvalidDataException("Could not read the model's 'names' metadata.", ex);
        }

        if (unique.Count != count || goodIndex < 0)
            throw new InvalidDataException($"The model requires {count} class names, including exactly one 'good'.");

        return new(size, goodIndex, Array.AsReadOnly(labels))
        {
            PadBeforeResize = metadata.TryGetValue("avi_preprocessing", out var mode) && mode == "pad_resize_rgb"
        };
    }

    // Ultralytics also writes a Python dict literal, e.g. {0: 'broken_ng', 1: 'good'}.
    // Read one quoted value at a time without evaluating model-supplied expressions.
    private static readonly Regex PythonEntry = new(
        """\G\s*(?<key>[0-9]+)\s*:\s*(?<value>'(?:[^'\\]|\\.)*'|"(?:[^"\\]|\\.)*")\s*(?<end>,|})""",
        RegexOptions.CultureInvariant, TimeSpan.FromSeconds(1));

    private static IEnumerable<(string Key, string? Label)> ParseNames(string names)
    {
        if (names.StartsWith('{') && names[1..].TrimStart() is [>= '0' and <= '9', ..])
        {
            int position = 1;
            while (true)
            {
                var match = PythonEntry.Match(names, position);
                if (!match.Success)
                    throw new InvalidDataException("Invalid class entry in ONNX 'names' metadata.");
                string value = match.Groups["value"].Value;
                if (value[0] == '\'')
                    value = "\"" + value[1..^1].Replace("\\'", "'").Replace("\"", "\\\"") + "\"";
                yield return (match.Groups["key"].Value, JsonSerializer.Deserialize<string>(value));
                position += match.Length;
                if (match.Groups["end"].Value == "}")
                    break;
            }
            if (position != names.Length)
                throw new InvalidDataException("Unexpected text after the model class names.");
            yield break;
        }

        using var json = JsonDocument.Parse(names);
        if (json.RootElement.ValueKind == JsonValueKind.Array)
        {
            int index = 0;
            foreach (var item in json.RootElement.EnumerateArray())
                yield return ((index++).ToString(CultureInfo.InvariantCulture), item.GetString());
        }
        else
        {
            foreach (var item in json.RootElement.EnumerateObject())
                yield return (item.Name, item.Value.GetString());
        }
    }

    internal static int ValidateRecipe(InferenceSession session, InspectionRecipe recipe)
    {
        // A legacy manually configured binary classifier may have no label metadata.
        if (recipe.NgClasses is null && !session.ModelMetadata.CustomMetadataMap.ContainsKey("names"))
        {
            var (size, count) = ReadShape(session);
            if (count != 2)
                throw new InvalidDataException("The legacy recipe requires two classifier outputs.");
            return size;
        }

        var info = Read(session);
        var rules = recipe.GetNgRules();
        if (info.GoodClassIndex != recipe.GoodClassIndex || info.Labels.Count != rules.Count + 1 ||
            rules.Any(rule => rule.ModelLabel is not null && rule.ModelLabel != info.Labels[rule.OutputIndex]))
            throw new InvalidDataException("The model classes have changed. Reload the model in Recipe Setup.");
        if (info.PadBeforeResize && recipe.Preprocessing != RecipePreprocessing.PadResizeNormalizedRgb)
            throw new InvalidDataException("This trained model requires gray padding, resize and RGB normalization.");
        return info.InputSize;
    }

    public IReadOnlyList<NgClassRule> CreateNgRules(InspectionRecipe? previous)
    {
        if (!HasClassNames && previous is not null)
            return previous.GetNgRules();
        var existing = previous?.GetNgRules() ?? [];
        if (previous is { NgClasses: null })
        {
            // The original recipe stored only an index. Recover its label from the
            // previous file before mapping any boxes to a new set of output indexes.
            try
            {
                var original = Read(previous.GetModelPath());
                if (original.Labels.Count == 2 && original.GoodClassIndex == previous.GoodClassIndex)
                    existing = [existing[0] with { ModelLabel = original.Labels[existing[0].OutputIndex] }];
            }
            catch (Exception ex) when (ex is IOException or OnnxRuntimeException or InvalidDataException or UnauthorizedAccessException)
            {
                // The user can still replace an unavailable model by drawing fresh boxes.
            }
        }

        var rules = new List<NgClassRule>();
        for (int index = 0; index < Labels.Count; index++)
        {
            if (index == GoodClassIndex)
                continue;
            string label = Labels[index];
            var prior = existing.FirstOrDefault(rule => rule.ModelLabel == label);
            rules.Add(prior is null
                ? new NgClassRule(index, label, default, ModelLabel: label)
                : prior with { OutputIndex = index });
        }
        return rules;
    }
}
