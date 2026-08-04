using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Effects;

public class ColorSimulator
{
    private readonly DateTime _startTime = DateTime.Now;

    public RgbColor Simulate(string mode, RgbColor baseColor)
    {
        var elapsed = (DateTime.Now - _startTime).TotalSeconds;

        return mode.ToLowerInvariant() switch
        {
            "static" => baseColor,
            "color cycle" => Cycle(elapsed),
            "breathing" => Breathe(baseColor, elapsed),
            "strobing" => Strobe(baseColor, elapsed),
            _ => baseColor
        };
    }

    private static RgbColor Cycle(double t)
    {
        var hue = (t * 72) % 360;
        return HslToRgb(hue, 1.0, 0.5);
    }

    private static RgbColor Breathe(RgbColor c, double t)
    {
        var b = (Math.Sin(t * Math.PI * 2 / 3.0) + 1.0) / 2.0;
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
