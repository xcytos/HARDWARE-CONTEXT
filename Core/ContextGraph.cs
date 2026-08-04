using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Core;

public class ContextGraph
{
    private IProvider? _provider;
    private readonly List<DeviceInfo> _devices = new();
    private CapabilityInfo? _capabilities;
    private QualityInfo? _quality;
    private DateTime _lastUpdated;

    public ProviderInfo? ProviderInfo { get; private set; }
    public IReadOnlyList<DeviceInfo> Devices => _devices;
    public CapabilityInfo? Capabilities => _capabilities;
    public QualityInfo? Quality => _quality;
    public DateTime LastUpdated => _lastUpdated;

    public LightingContext Lighting { get; } = new();

    public void SetProvider(IProvider provider)
    {
        _provider = provider;
        ProviderInfo = new ProviderInfo { Name = provider.Name, Version = provider.Version };
    }

    public void AddDevice(DeviceInfo device)
    {
        _devices.Add(device);
    }

    public void ClearDevices() => _devices.Clear();

    public void UpdateCapabilities(CapabilityInfo capabilities)
    {
        _capabilities = capabilities;
    }

    public void UpdateQuality(QualityInfo quality)
    {
        _quality = quality;
    }

    public void Touch() => _lastUpdated = DateTime.UtcNow;
}
