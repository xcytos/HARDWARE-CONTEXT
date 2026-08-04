namespace HardwareContext.Runtime.Effects;

public class LightingRenderer
{
    private readonly Dictionary<string, ILightingEffect> _renderers = new();
    private ILightingEffect _current;
    private double _speed = 6.0;
    private readonly FrameClock _clock;
    private readonly OutputRouter _router;

    public FrameClock Clock => _clock;
    public string CurrentEffect => _current.Name;
    public double Speed => _speed;

    public LightingRenderer(FrameClock clock, OutputRouter router)
    {
        _clock = clock;
        _router = router;
        _current = new ColorCycleEffect();
        Register(new StaticEffect());
        Register(new BreathingEffect());
        Register(new ColorCycleEffect());
        Register(new PulseEffect());
        Register(new RainbowEffect());
    }

    public void Register(ILightingEffect effect)
    {
        _renderers[effect.Name.ToLowerInvariant()] = effect;
    }

    public void SwitchTo(string name, double speed = 6.0)
    {
        if (_renderers.TryGetValue(name.ToLowerInvariant(), out var effect))
        {
            _current = effect;
            _speed = speed;
        }
    }

    public string[] Available() => _renderers.Keys.ToArray();

    public LightingFrame? Render(byte[]? colors = null)
    {
        if (!_clock.ShouldRender()) return null;

        var ctx = new FrameContext { Elapsed = _clock.Elapsed, Speed = _speed, Colors = colors };
        var frame = _current.RenderFrame(ctx);
        frame.Speed = _speed;

        _router.Route(frame);
        return frame;
    }
}
