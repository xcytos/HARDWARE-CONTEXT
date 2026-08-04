namespace HardwareContext.Runtime.Models;

public class CapabilityInfo
{
    public string ProviderName { get; set; } = string.Empty;
    public bool CanReadColor { get; set; }
    public bool CanWriteColor { get; set; }
    public bool SupportsEffects { get; set; }
    public bool SupportsEvents { get; set; }
    public bool SupportsPerKey { get; set; }
    public bool CanReadBrightness { get; set; }
    public int LatencyMs { get; set; }

    public IReadOnlyDictionary<string, object> ToDictionary()
    {
        return new Dictionary<string, object>
        {
            ["readColor"] = CanReadColor,
            ["writeColor"] = CanWriteColor,
            ["effects"] = SupportsEffects,
            ["events"] = SupportsEvents,
            ["perKey"] = SupportsPerKey,
            ["brightness"] = CanReadBrightness,
            ["latencyMs"] = LatencyMs
        };
    }
}
