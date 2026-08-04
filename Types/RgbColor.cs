namespace RGBSync.Types;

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

    public static RgbColor operator +(RgbColor a, RgbColor b) =>
        new((byte)Math.Min(255, a.R + b.R), (byte)Math.Min(255, a.G + b.G), (byte)Math.Min(255, a.B + b.B));

    public static RgbColor Lerp(RgbColor a, RgbColor b, float t) =>
        new(
            (byte)(a.R + (b.R - a.R) * t),
            (byte)(a.G + (b.G - a.G) * t),
            (byte)(a.B + (b.B - a.B) * t));

    public static bool operator ==(RgbColor a, RgbColor b) => a.R == b.R && a.G == b.G && a.B == b.B;
    public static bool operator !=(RgbColor a, RgbColor b) => !(a == b);

    public override bool Equals(object? obj) => obj is RgbColor other && this == other;
    public override int GetHashCode() => HashCode.Combine(R, G, B);
}
