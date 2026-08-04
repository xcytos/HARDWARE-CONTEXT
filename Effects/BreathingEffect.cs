using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public class BreathingEffect : ILightingEffect
{
    public string Name => "Breathing";
    public RgbColor GetColor(TimeSpan elapsed, double speed, RgbColor[]? colors)
    {
        var c = colors is { Length: > 0 } ? colors[0] : new RgbColor(255, 255, 255);
        var b = (Math.Sin(elapsed.TotalSeconds * Math.PI * 2 / speed) + 1.0) / 2.0;
        return new RgbColor((byte)(c.R * b), (byte)(c.G * b), (byte)(c.B * b));
    }
}
