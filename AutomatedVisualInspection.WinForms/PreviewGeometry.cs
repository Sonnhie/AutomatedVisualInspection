using AutomatedVisualInspection.Vision.Detectors;

namespace AutomatedVisualInspection.WinForms;

internal static class PreviewGeometry
{
    public static Rectangle ImageBounds(PictureBox preview)
    {
        if (preview.Image is not { } image)
            return Rectangle.Empty;
        var client = preview.ClientSize;
        double scale = Math.Min((double)client.Width / image.Width, (double)client.Height / image.Height);
        int width = (int)(image.Width * scale);
        int height = (int)(image.Height * scale);
        return new((client.Width - width) / 2, (client.Height - height) / 2, width, height);
    }

    public static Point ImagePoint(PictureBox preview, Point point)
    {
        var bounds = ImageBounds(preview);
        if (bounds.Width == 0 || bounds.Height == 0 || preview.Image is not { } image)
            return Point.Empty;
        return new(
            (int)Math.Round(Math.Clamp((double)(point.X - bounds.X) / bounds.Width, 0, 1) * image.Width),
            (int)Math.Round(Math.Clamp((double)(point.Y - bounds.Y) / bounds.Height, 0, 1) * image.Height));
    }

    public static PixelRegion DragRegion(Point a, Point b) =>
        new(Math.Min(a.X, b.X), Math.Min(a.Y, b.Y), Math.Abs(b.X - a.X), Math.Abs(b.Y - a.Y));
}
