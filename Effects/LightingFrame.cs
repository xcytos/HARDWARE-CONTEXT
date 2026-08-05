namespace HardwareContext.Runtime.Effects;

public struct LightingFrame
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public byte Sr { get; set; }
    public byte Sg { get; set; }
    public byte Sb { get; set; }

    public string EffectName { get; set; }
    public double Brightness { get; set; }
    public TimeSpan Elapsed { get; set; }
    public double Speed { get; set; }
    public TimeSpan TransitionDuration { get; set; }

    public Dictionary<string, object> Metadata { get; set; }

    public string ToHex() => $"#{R:X2}{G:X2}{B:X2}";
    public string SecondaryHex() => $"#{Sr:X2}{Sg:X2}{Sb:X2}";

    public override string ToString() => $"FRAME({R},{G},{B}) {EffectName}";

    public LightingFrame()
    {
        Metadata = new Dictionary<string, object>();
    }
}
