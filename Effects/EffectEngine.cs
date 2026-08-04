using HardwareContext.Runtime.Models;
using HardwareContext.Runtime.Providers.OpenRGB;

namespace HardwareContext.Runtime.Effects;

public class EffectEngine
{
    private readonly Dictionary<string, ILightingEffect> _effects = new();
    private ILightingEffect _current;
    private RgbColor[] _colors = Array.Empty<RgbColor>();
    private double _speed = 6.0;
    private readonly DateTime _startTime = DateTime.Now;
    private OpenRgbProvider? _provider;
    private int _tickCount;
    private const int WriteEveryN = 3; // write keyboard every 3rd tick (~150ms)

    public string CurrentEffectName => _current.Name;
    public double Speed => _speed;

    public EffectEngine()
    {
        _current = new ColorCycleEffect();
        Register(new StaticEffect());
        Register(new BreathingEffect());
        Register(new ColorCycleEffect());
        Register(new PulseEffect());
        Register(new RainbowEffect());
    }

    public void Register(ILightingEffect effect)
    {
        _effects[effect.Name.ToLowerInvariant()] = effect;
    }

    public void SetProvider(OpenRgbProvider provider)
    {
        _provider = provider;
    }

    public void SetEffect(string name, RgbColor[]? colors = null, double speed = 3.0)
    {
        var key = name.ToLowerInvariant();
        if (_effects.TryGetValue(key, out var effect))
        {
            _current = effect;
            _colors = colors ?? new[] { new RgbColor(0, 0, 0) };
            _speed = speed;
        }
    }

    public string[] GetAvailableEffects() => _effects.Keys.ToArray();

    public (RgbColor Color, string Effect) Tick()
    {
        var elapsed = DateTime.Now - _startTime;
        var color = _current.GetColor(elapsed, _speed, _colors);

        // Write to keyboard every N ticks to avoid overwhelming OpenRGB
        _tickCount++;
        if (_tickCount % WriteEveryN == 0 && _provider != null)
        {
            try { _provider.SetColorAsync(color.R, color.G, color.B); }
            catch { }
        }

        return (color, _current.Name);
    }
}
