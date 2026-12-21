using OpenCvSharp;

namespace AutomatedVisualInspection.Vision.Detectors;

public sealed class PartPresenceTracker
{
    private const int HoldFrames = 2;
    private const double MinimumOverlap = 0.5;
    private const double MeasurementWeight = 0.3;

    private Size _frameSize;
    private Rect? _current;
    private Rect? _pending;
    private int _unconfirmedFrames;

    public Rect? Update(Size frameSize, Rect? observed)
    {
        if (_frameSize != frameSize)
        {
            Reset();
            _frameSize = frameSize;
        }

        if (observed is not { } candidate)
        {
            _pending = null;
            return HoldCurrent();
        }

        if (_current is { } current && Matches(current, candidate))
            return Accept(Blend(current, candidate));

        // Confirm a new location in two consecutive frames to reject a one-frame jump.
        if (_pending is { } pending && Matches(pending, candidate))
            return Accept(candidate);

        _pending = candidate;
        return HoldCurrent();
    }

    public void Reset()
    {
        _frameSize = default;
        _current = _pending = null;
        _unconfirmedFrames = 0;
    }

    private Rect Accept(Rect box)
    {
        _current = box;
        _pending = null;
        _unconfirmedFrames = 0;
        return box;
    }

    private Rect? HoldCurrent()
    {
        if (_current is not null && ++_unconfirmedFrames > HoldFrames)
            _current = null;
        return _current;
    }

    private static bool Matches(Rect first, Rect second)
    {
        int width = Math.Min(first.Right, second.Right) - Math.Max(first.Left, second.Left);
        int height = Math.Min(first.Bottom, second.Bottom) - Math.Max(first.Top, second.Top);
        double intersection = (double)Math.Max(0, width) * Math.Max(0, height);
        double union = (double)first.Width * first.Height + (double)second.Width * second.Height - intersection;
        return intersection >= MinimumOverlap * union;
    }

    private static Rect Blend(Rect current, Rect next)
    {
        int left = Mix(current.Left, next.Left);
        int top = Mix(current.Top, next.Top);
        int right = Mix(current.Right, next.Right);
        int bottom = Mix(current.Bottom, next.Bottom);
        return new Rect(left, top, right - left, bottom - top);

        static int Mix(int previous, int observed) =>
            (int)Math.Round(previous + (observed - previous) * MeasurementWeight);
    }
}
