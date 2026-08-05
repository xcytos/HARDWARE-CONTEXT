namespace HardwareContext.Runtime.Effects;

public class PulseEffect : ILightingEffect
{
    public string Name => "Pulse";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var r = ctx.Colors is { Length: >= 3 } ? ctx.Colors[0] : (byte)255;
        var g = ctx.Colors is { Length: >= 3 } ? ctx.Colors[1] : (byte)0;
        var b = ctx.Colors is { Length: >= 3 } ? ctx.Colors[2] : (byte)0;
        var phase = (ctx.Elapsed.TotalSeconds % ctx.Speed) / ctx.Speed;
        var bri = phase < 0.15 ? phase / 0.15 : 0;

        return new LightingFrame
        {
            R = (byte)(r * bri), G = (byte)(g * bri), B = (byte)(b * bri),
            Sr = r, Sg = g, Sb = b,
            EffectName = Name, Brightness = bri, Elapsed = ctx.Elapsed,
            TransitionDuration = TimeSpan.FromMilliseconds(50),
            Metadata = new Dictionary<string, object> { ["type"] = "pulse" }
        };
    }
}
