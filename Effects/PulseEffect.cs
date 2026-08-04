using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public class PulseEffect : ILightingEffect
{
    public string Name => "Pulse";
    public RgbColor GetColor(TimeSpan elapsed, double speed, RgbColor[]? colors)
    {
        var c = colors is { Length: > 0 } ? colors[0] : new RgbColor(255, 255, 255);
        var phase = (elapsed.TotalSeconds % speed) / speed;
        var b = phase < 0.15 ? phase / 0.15 : 0;
        return new RgbColor((byte)(c.R * b), (byte)(c.G * b), (byte)(c.B * b));
    }
}
