using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public class StaticEffect : ILightingEffect
{
    public string Name => "Static";
    public RgbColor GetColor(TimeSpan elapsed, double speed, RgbColor[]? colors)
    {
        return colors is { Length: > 0 } ? colors[0] : new RgbColor(0, 0, 0);
    }
}
