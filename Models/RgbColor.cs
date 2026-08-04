namespace HardwareContext.Runtime.Models;

public struct RgbColor
{
    public byte R { get; set; }
    public byte G { get; set; }
    public byte B { get; set; }

    public RgbColor(byte r, byte g, byte b)
    {
        R = r;
        G = g;
        B = b;
    }

    public string ToHexString() => $"#{R:X2}{G:X2}{B:X2}";
    public override string ToString() => $"RGB({R},{G},{B})";

    public static bool operator ==(RgbColor a, RgbColor b) => a.R == b.R && a.G == b.G && a.B == b.B;
    public static bool operator !=(RgbColor a, RgbColor b) => !(a == b);
    public override bool Equals(object? obj) => obj is RgbColor other && this == other;
    public override int GetHashCode() => HashCode.Combine(R, G, B);
}
