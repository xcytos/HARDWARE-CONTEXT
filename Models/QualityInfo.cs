namespace HardwareContext.Runtime.Models;

public enum QualityLevel
{
    Realtime,
    Polling,
    Approximate,
    Synthetic,
    Unavailable
}

public class QualityInfo
{
    public QualityLevel Level { get; set; } = QualityLevel.Unavailable;
    public int Confidence { get; set; }
    public int LatencyMs { get; set; }
    public string Description { get; set; } = string.Empty;

    public override string ToString() => $"{Level} (confidence: {Confidence}%, latency: {LatencyMs}ms)";
}
