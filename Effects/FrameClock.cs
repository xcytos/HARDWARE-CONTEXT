namespace HardwareContext.Runtime.Effects;

public class FrameClock
{
    private readonly DateTime _startTime = DateTime.Now;
    private readonly int _targetFps;
    private DateTime _lastFrame;

    public TimeSpan Elapsed => DateTime.Now - _startTime;
    public TimeSpan DeltaTime { get; private set; }
    public int Fps => _targetFps;

    public FrameClock(int fps = 20)
    {
        _targetFps = fps;
        _lastFrame = _startTime;
    }

    public bool ShouldRender()
    {
        var frameInterval = TimeSpan.FromMilliseconds(1000.0 / _targetFps);
        var now = DateTime.Now;
        if ((now - _lastFrame) >= frameInterval)
        {
            DeltaTime = now - _lastFrame;
            _lastFrame = now;
            return true;
        }
        return false;
    }

    public void Reset()
    {
        _lastFrame = DateTime.Now;
    }
}
