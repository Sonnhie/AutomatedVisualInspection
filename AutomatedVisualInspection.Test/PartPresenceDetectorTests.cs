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
    public void ExcludesTintedGlareTouchingThePart()
    {
        using var frame = new Mat(480, 640, MatType.CV_8UC3, GreenFixture);
        var part = new Rect(278, 100, 105, 203);
        Cv2.Rectangle(frame, part, new Scalar(188, 187, 190), -1);
        Cv2.Rectangle(frame, new Rect(part.Right, 65, 117, 285), new Scalar(215, 188, 177), -1);

        Assert.Equal(part, PartPresenceDetector.FindBounds(frame));
    }

    [Fact]
    public void SmoothsSmallChangesAndConfirmsLargeMoves()
    {
        var tracker = new PartPresenceTracker();
        var frameSize = new Size(640, 480);
        var part = new Rect(225, 110, 100, 200);
        var glare = new Rect(420, 60, 180, 330);

        Assert.Null(tracker.Update(frameSize, part));
        Assert.Equal(part, tracker.Update(frameSize, part));
        Assert.Equal(part, tracker.Update(frameSize, glare));
        Assert.Equal(part, tracker.Update(frameSize, part));

        var shifted = new Rect(235, 110, 100, 200);
        Assert.Equal(new Rect(228, 110, 100, 200), tracker.Update(frameSize, shifted));
        Assert.NotEqual(glare, tracker.Update(frameSize, glare));
        Assert.Equal(glare, tracker.Update(frameSize, glare));
    }

    [Fact]
    public void ClearsTheBoxAfterMissingFramesOrAFrameSizeChange()
    {
        var tracker = new PartPresenceTracker();
        var frameSize = new Size(640, 480);
        var part = new Rect(225, 110, 100, 200);
        tracker.Update(frameSize, part);
        Assert.Equal(part, tracker.Update(frameSize, part));

        Assert.Equal(part, tracker.Update(frameSize, null));
        Assert.Equal(part, tracker.Update(frameSize, null));
        Assert.Null(tracker.Update(frameSize, null));

        tracker.Update(frameSize, part);
        Assert.Equal(part, tracker.Update(frameSize, part));
        Assert.Null(tracker.Update(new Size(800, 600), part));
    }

    [Fact]
    public void RequiresTheGreenFixtureAroundTheLightObject()
    {
        using var frame = new Mat(480, 640, MatType.CV_8UC3, Scalar.All(70));
        Cv2.Rectangle(frame, new Rect(230, 110, 170, 250), Scalar.All(245), -1);

        Assert.Null(PartPresenceDetector.FindBounds(frame));
    }
}
