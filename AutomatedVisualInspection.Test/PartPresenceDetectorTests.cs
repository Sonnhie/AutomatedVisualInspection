using AutomatedVisualInspection.Vision.Detectors;
using OpenCvSharp;

namespace AutomatedVisualInspection.Test;

public class PartPresenceDetectorTests
{
    private static readonly Scalar GreenFixture = new(50, 140, 35);

    [Fact]
    public void FindsTheWholePartInsteadOfLargerGlareAtTheFrameEdge()
    {
        using var frame = new Mat(1080, 1920, MatType.CV_8UC3, GreenFixture);
        var part = new Rect(829, 230, 301, 583);
        Cv2.Rectangle(frame, part, Scalar.All(245), -1);
        Cv2.Rectangle(frame, new Rect(0, 0, 340, 1080), Scalar.All(245), -1);

        Rect box = Assert.IsType<Rect>(PartPresenceDetector.FindBounds(frame));

        Assert.InRange(box.Left, part.Left - 4, part.Left + 4);
        Assert.InRange(box.Top, part.Top - 4, part.Top + 4);
        Assert.InRange(box.Right, part.Right - 4, part.Right + 4);
        Assert.InRange(box.Bottom, part.Bottom - 4, part.Bottom + 4);
    }

    [Fact]
    public void IgnoresSmallBrightMarksOnAnEmptyFixture()
    {
        using var frame = new Mat(480, 640, MatType.CV_8UC3, GreenFixture);
        Cv2.Rectangle(frame, new Rect(300, 200, 15, 15), Scalar.All(245), -1);

        Assert.Null(PartPresenceDetector.FindBounds(frame));
    }

    [Fact]
    public void RequiresTheGreenFixtureAroundTheLightObject()
    {
        using var frame = new Mat(480, 640, MatType.CV_8UC3, Scalar.All(70));
        Cv2.Rectangle(frame, new Rect(230, 110, 170, 250), Scalar.All(245), -1);

        Assert.Null(PartPresenceDetector.FindBounds(frame));
    }
}
