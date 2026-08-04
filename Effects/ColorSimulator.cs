using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public class ColorSimulator
{
    private double _timeOffset;
    private string _lastMode = "static";
    private RgbColor _lastBaseColor;
    private DateTime _cycleStart = DateTime.Now;

    public void Reset()
    {
        _timeOffset = 0;
        _lastMode = "static";
        _cycleStart = DateTime.Now;
    }

    public RgbColor Simulate(string mode, RgbColor baseColor, bool forceReset = false)
    {
        if (forceReset)
        {
            _timeOffset = 0;
            _cycleStart = DateTime.Now;
        }

        var elapsed = (DateTime.Now - _cycleStart).TotalSeconds + _timeOffset;

        if (mode != _lastMode)
        {
            SyncOffset(mode, baseColor);
            _lastMode = mode;
            _lastBaseColor = baseColor;
        }

        return mode.ToLowerInvariant() switch
        {
            "static" => baseColor,
            "color cycle" => Cycle(elapsed),
            "breathing" => Breathe(baseColor, elapsed),
            "strobing" => Strobe(baseColor, elapsed),
            _ => baseColor
        };
    }

    private void SyncOffset(string mode, RgbColor color)
    {
        if (mode.ToLowerInvariant() == "color cycle")
        {
            var hue = RgbToHue(color);
            _timeOffset = hue / 60.0;
            _cycleStart = DateTime.Now;
        }
        else if (mode.ToLowerInvariant() == "breathing")
        {
            var brightness = (color.R + color.G + color.B) / (3.0 * 255);
            var phase = Math.Asin(brightness * 2 - 1);
            _timeOffset = (phase / (Math.PI * 2)) * 3.0;
            _cycleStart = DateTime.Now;
        }
        else
        {
            _timeOffset = 0;
            _cycleStart = DateTime.Now;
        }
    }

    private static float RgbToHue(RgbColor c)
    {
        float r = c.R / 255f, g = c.G / 255f, b = c.B / 255f;
        float max = Math.Max(r, Math.Max(g, b));
        float min = Math.Min(r, Math.Min(g, b));
        float delta = max - min;
        if (delta == 0) return 0;
        float hue = 60 * (max == r ? ((g - b) / delta % 6) : max == g ? ((b - r) / delta + 2) : ((r - g) / delta + 4));
        if (hue < 0) hue += 360;
        return hue;
    }

    private static RgbColor Cycle(double t)
    {
        var hue = ((t * 60) % 360 + 360) % 360;
        return HslToRgb(hue, 1.0, 0.5);
    }

    private static RgbColor Breathe(RgbColor c, double t)
    {
        var b = (Math.Sin(t * Math.PI * 2 / 4.0) + 1.0) / 2.0;
        return new RgbColor((byte)(c.R * b), (byte)(c.G * b), (byte)(c.B * b));
    }

    private static RgbColor Strobe(RgbColor c, double t)
    {
        return (t % 1.0) < 0.1 ? c : new RgbColor(0, 0, 0);
    }

    private static RgbColor HslToRgb(double h, double s, double l)
    {
        double c = (1 - Math.Abs(2 * l - 1)) * s;
        double x = c * (1 - Math.Abs((h / 60) % 2 - 1));
        double m = l - c / 2;
        double r, g, b;
        if (h < 60) { r = c; g = x; b = 0; }
        else if (h < 120) { r = x; g = c; b = 0; }
        else if (h < 180) { r = 0; g = c; b = x; }
        else if (h < 240) { r = 0; g = x; b = c; }
        else if (h < 300) { r = x; g = 0; b = c; }
        else { r = c; g = 0; b = x; }
        return new RgbColor((byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
    }
}
