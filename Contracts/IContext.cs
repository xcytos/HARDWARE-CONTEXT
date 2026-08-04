using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Contracts;

public interface IContext
{
    ProviderInfo Provider { get; }
    IReadOnlyList<DeviceInfo> Devices { get; }
    CapabilityInfo Capabilities { get; }
    QualityInfo Quality { get; }
    DateTime LastUpdated { get; }
    LightingContext? Lighting { get; }
}

public class LightingContext
{
    public RgbColor CurrentColor { get; set; }
    public string CurrentEffect { get; set; } = "Static";
    public int? Brightness { get; set; }

    public event EventHandler<RgbColor>? ColorChanged;
    public event EventHandler<string>? EffectChanged;

    public void NotifyColorChanged(RgbColor color)
    {
        CurrentColor = color;
        ColorChanged?.Invoke(this, color);
    }

    public void NotifyEffectChanged(string effect)
    {
        CurrentEffect = effect;
        EffectChanged?.Invoke(this, effect);
    }
}
