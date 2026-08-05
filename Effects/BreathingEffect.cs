namespace HardwareContext.Runtime.Effects;

public class BreathingEffect : ILightingEffect
{
    public string Name => "Breathing";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var r = ctx.Colors is { Length: >= 3 } ? ctx.Colors[0] : (byte)255;
        var g = ctx.Colors is { Length: >= 3 } ? ctx.Colors[1] : (byte)255;
        var b = ctx.Colors is { Length: >= 3 } ? ctx.Colors[2] : (byte)255;
        var bri = (Math.Sin(ctx.Elapsed.TotalSeconds * Math.PI * 2 / ctx.Speed) + 1.0) / 2.0;

        return new LightingFrame
        {
            R = (byte)(r * bri), G = (byte)(g * bri), B = (byte)(b * bri),
            Sr = r, Sg = g, Sb = b,
            EffectName = Name, Brightness = bri, Elapsed = ctx.Elapsed,
            TransitionDuration = TimeSpan.FromMilliseconds(100),
            Metadata = new Dictionary<string, object> { ["type"] = "breathing", ["baseColor"] = $"#{r:X2}{g:X2}{b:X2}" }
        };
    }
}
