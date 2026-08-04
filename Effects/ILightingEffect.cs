using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public interface ILightingEffect
{
    string Name { get; }
    RgbColor GetColor(TimeSpan elapsed, double speed, RgbColor[]? colors);
}
