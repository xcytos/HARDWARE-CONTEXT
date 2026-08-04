namespace HardwareContext.Runtime.Effects;

public class StaticEffect : ILightingEffect
{
    public string Name => "Static";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var c = ctx.Colors is { Length: >= 3 } ? (ctx.Colors[0], ctx.Colors[1], ctx.Colors[2]) : ((byte)0, (byte)0, (byte)0);
        return new LightingFrame { R = c.Item1, G = c.Item2, B = c.Item3, EffectName = Name, Brightness = 1.0, Elapsed = ctx.Elapsed };
    }
}
