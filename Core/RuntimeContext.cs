using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Core;

public class RuntimeContext : IContext
{
    public ProviderInfo Provider { get; set; } = new();
    public IReadOnlyList<DeviceInfo> Devices { get; set; } = Array.Empty<DeviceInfo>();
    public CapabilityInfo Capabilities { get; set; } = new();
    public QualityInfo Quality { get; set; } = new();
    public DateTime LastUpdated { get; set; }
    public LightingContext? Lighting { get; set; }
}
