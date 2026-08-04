using RGBSync.Types;

namespace RGBSync.Effects;

public enum KeyboardEffect
{
    Static,
    Breathing,
    ColorCycle,
    Strobing,
    Unknown
}

public class EffectSimulator
{
    private readonly DateTime _startTime = DateTime.Now;

    public KeyboardEffect CurrentEffect { get; private set; } = KeyboardEffect.Static;
    public string EffectName => CurrentEffect.ToString();

    public void SetEffect(string modeName)
    {
        CurrentEffect = modeName.ToLowerInvariant() switch
        {
            "static" => KeyboardEffect.Static,
            "breathing" => KeyboardEffect.Breathing,
            "color cycle" => KeyboardEffect.ColorCycle,
            "strobing" => KeyboardEffect.Strobing,
            _ => KeyboardEffect.Unknown
        };
    }

    public RgbColor GetSimulatedColor(RgbColor baseColor)
    {
        var elapsed = (DateTime.Now - _startTime).TotalSeconds;

        return CurrentEffect switch
        {
            KeyboardEffect.Static => baseColor,
            KeyboardEffect.ColorCycle => GetColorCycleColor(elapsed),
            KeyboardEffect.Breathing => GetBreathingColor(baseColor, elapsed),
            KeyboardEffect.Strobing => GetStrobingColor(baseColor, elapsed),
            _ => baseColor
        };
    }

    private static RgbColor GetColorCycleColor(double elapsed)
    {
        // Cycle through hue wheel, ~5 seconds per full cycle
        var hue = (elapsed * 72) % 360;
        return HslToRgb(hue, 1.0, 0.5);
    }

    private static RgbColor GetBreathingColor(RgbColor baseColor, double elapsed)
    {
        // Breathe in/out over ~3 seconds
        var phase = Math.Sin(elapsed * Math.PI * 2 / 3.0);
        var brightness = (phase + 1.0) / 2.0; // 0 to 1

        return new RgbColor(
            (byte)(baseColor.R * brightness),
            (byte)(baseColor.G * brightness),
            (byte)(baseColor.B * brightness));
    }

    private static RgbColor GetStrobingColor(RgbColor baseColor, double elapsed)
    {
        // Flash on/off every 0.5 seconds
        var on = (elapsed % 1.0) < 0.1;
        return on ? baseColor : new RgbColor(0, 0, 0);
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

        return new RgbColor(
            (byte)((r + m) * 255),
            (byte)((g + m) * 255),
            (byte)((b + m) * 255));
    }
}
