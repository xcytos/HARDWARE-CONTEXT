namespace HardwareContext.Runtime.Contracts;

public interface ILifecycle
{
    Task InitializeAsync();
    Task DiscoverAsync();
    Task ValidateAsync();
    Task ConnectAsync();
    Task StartMonitoringAsync();
    Task RecoverAsync();
    Task ShutdownAsync();
}
