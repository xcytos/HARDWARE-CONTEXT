namespace HardwareContext.Runtime.Effects;

public class StaticEffect : ILightingEffect
{
    public string Name => "Static";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var r = ctx.Colors is { Length: >= 3 } ? ctx.Colors[0] : (byte)255;
        var g = ctx.Colors is { Length: >= 3 } ? ctx.Colors[1] : (byte)0;
        var b = ctx.Colors is { Length: >= 3 } ? ctx.Colors[2] : (byte)0;

        return new LightingFrame
        {
            R = r, G = g, B = b,
            Sr = (byte)(r / 2), Sg = (byte)(g / 2), Sb = (byte)(b / 2),
            EffectName = Name, Brightness = 1.0, Elapsed = ctx.Elapsed,
            TransitionDuration = TimeSpan.FromMilliseconds(150),
            Metadata = new Dictionary<string, object> { ["type"] = "static" }
        };
    }
}
