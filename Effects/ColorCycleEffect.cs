namespace HardwareContext.Runtime.Effects;

public class ColorCycleEffect : ILightingEffect
{
    public string Name => "ColorCycle";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var hue = (ctx.Elapsed.TotalSeconds * (360.0 / ctx.Speed) % 360 + 360) % 360;
        var (r, g, b) = HslToRgb(hue, 1.0, 0.5);
        var (sr, sg, sb) = HslToRgb((hue + 180) % 360, 1.0, 0.5);

        return new LightingFrame
        {
            R = r, G = g, B = b,
            Sr = sr, Sg = sg, Sb = sb,
            EffectName = Name, Brightness = 1.0, Elapsed = ctx.Elapsed,
            TransitionDuration = TimeSpan.FromMilliseconds(150),
            Metadata = new Dictionary<string, object> { ["type"] = "colorcycle", ["hue"] = hue }
        };
    }

    private static (byte R, byte G, byte B) HslToRgb(double h, double s, double l)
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
        return ((byte)((r + m) * 255), (byte)((g + m) * 255), (byte)((b + m) * 255));
    }
}
