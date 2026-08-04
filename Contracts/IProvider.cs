using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Contracts;

public interface IProvider
{
    string Name { get; }
    string Version { get; }
    ProviderState State { get; }

    Task InitializeAsync();
    Task<IReadOnlyList<DeviceInfo>> DiscoverAsync();
    Task<IContext> GetContextAsync();
    Task<CapabilityInfo> GetCapabilitiesAsync();
    Task<QualityInfo> GetQualityAsync();
    Task SetColorAsync(byte r, byte g, byte b);
    Task ShutdownAsync();
}

public enum ProviderState
{
    Uninitialized,
    Initializing,
    Discovering,
    Connected,
    Monitoring,
    Recovering,
    Failed,
    Shutdown
}
