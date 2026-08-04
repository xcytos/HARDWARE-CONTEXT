namespace HardwareContext.Runtime.Models;

public class ProviderInfo
{
    public string Name { get; set; } = string.Empty;
    public string Version { get; set; } = string.Empty;
    public string Vendor { get; set; } = string.Empty;
    public string DeviceType { get; set; } = string.Empty;

    public override string ToString() => $"{Name} v{Version} ({Vendor})";
}
