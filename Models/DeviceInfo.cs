namespace HardwareContext.Runtime.Models;

public class DeviceInfo
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public int TypeCode { get; set; }
    public string Provider { get; set; } = string.Empty;
    public int LedCount { get; set; }
    public int ZoneCount { get; set; }
    public int ModeCount { get; set; }
    public string? Location { get; set; }

    public override string ToString() => $"{Name} ({Type})";
}
