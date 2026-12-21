using System.Text;

namespace AutomatedVisualInspection.Test;

// A tiny ONNX ReduceMean(image, axes=[2,3]) graph. For an RGB image with
// R+G+B=255 per pixel, the three channel means are class probabilities.
internal sealed class TestClassifier : IDisposable
{
    private const string Graph =
        "CAk6gAEKOwoFaW1hZ2USBnNjb3JlcyIKUmVkdWNlTWVhbioNCgRheGVzQAJAA6ABByoPCghrZWVwZGltcxgAoAECEgZTYW1wbGVaHwoFaW1hZ2USFgoUCAESEAoCCAEKAggDCgIICAoCCAhiGAoGc2NvcmVzEg4KDAgBEggKAggBCgIIA0IECgAQEXIjChFhdmlfcHJlcHJvY2Vzc2luZxIOcGFkX3Jlc2l6ZV9yZ2JyEAoEdGFzaxIIY2xhc3NpZnk=";

    public string ModelPath { get; } = Path.Combine(Path.GetTempPath(), $"test-{Guid.NewGuid():N}.onnx");

    public TestClassifier(string? names = "{0: 'broken_ng', 1: 'good', 2: 'short_ng'}")
    {
        using var file = new BinaryWriter(File.Open(ModelPath, FileMode.CreateNew));
        file.Write(Convert.FromBase64String(Graph));
        if (names is null)
            return;

        // Append a metadata_props message (ONNX field 14) with the test class names.
        using var entry = new MemoryStream();
        using var pair = new BinaryWriter(entry, Encoding.UTF8);
        pair.Write((byte)0x0A);
        pair.Write("names");
        pair.Write((byte)0x12);
        pair.Write(names);
        file.Write((byte)0x72);
        file.Write7BitEncodedInt((int)entry.Length);
        file.Write(entry.ToArray());
    }

    public void Dispose() => File.Delete(ModelPath);
}
