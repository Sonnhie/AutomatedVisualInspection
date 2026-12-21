using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace AutomatedVisualInspection.Vision.Detectors;

public sealed class InspectionRecipeStore(string directory)
{
    private const string Prefix = "recipe-";
    private const string PartNumberPattern = @"\A[A-Z0-9][A-Z0-9_-]{0,63}\z";
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        WriteIndented = true,
        Converters = { new JsonStringEnumConverter() }
    };

    public static string NormalizePartNumber(string partNumber)
    {
        string normalized = (partNumber ?? "").Trim().ToUpperInvariant();
        if (!Regex.IsMatch(normalized, PartNumberPattern))
            throw new InvalidDataException("Enter a part number using letters, digits, hyphens or underscores.");
        return normalized;
    }

    public string[] PartNumbers()
    {
        IEnumerable<string> saved = Directory.Exists(directory)
            ? Directory.EnumerateFiles(directory, Prefix + "*.json")
                .Select(path => Path.GetFileNameWithoutExtension(path)[Prefix.Length..].ToUpperInvariant())
                .Where(part => Regex.IsMatch(part, PartNumberPattern))
            : [];
        return saved.Append(InspectionRecipe.Part001.PartNumber).Distinct().Order(StringComparer.Ordinal).ToArray();
    }

    public InspectionRecipe Load(string partNumber)
    {
        partNumber = NormalizePartNumber(partNumber);
        string path = GetPath(partNumber);
        if (!File.Exists(path) && partNumber == InspectionRecipe.Part001.PartNumber)
            return InspectionRecipe.Part001;

        using var stream = File.OpenRead(path);
        var recipe = JsonSerializer.Deserialize<InspectionRecipe>(stream, JsonOptions);
        if (recipe is null || recipe.PartNumber != partNumber)
            throw new InvalidDataException($"The recipe file does not match {partNumber}.");
        recipe.Validate();
        return recipe;
    }

    public void Save(InspectionRecipe recipe)
    {
        recipe = recipe with { PartNumber = NormalizePartNumber(recipe.PartNumber) };
        recipe.Validate();
        Directory.CreateDirectory(directory);
        string temporary = Path.Combine(directory, $"{Guid.NewGuid():N}.tmp");
        try
        {
            using (var stream = File.Open(temporary, FileMode.CreateNew, FileAccess.Write))
                JsonSerializer.Serialize(stream, recipe, JsonOptions);
            File.Move(temporary, GetPath(recipe.PartNumber), overwrite: true);
        }
        finally
        {
            File.Delete(temporary);
        }
    }

    private string GetPath(string normalizedPartNumber) =>
        Path.Combine(directory, $"{Prefix}{normalizedPartNumber}.json");
}
