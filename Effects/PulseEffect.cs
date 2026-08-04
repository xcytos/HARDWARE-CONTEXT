namespace HardwareContext.Runtime.Effects;

public class PulseEffect : ILightingEffect
{
    public string Name => "Pulse";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var r = ctx.Colors is { Length: >= 3 } ? ctx.Colors[0] : (byte)255;
        var g = ctx.Colors is { Length: >= 3 } ? ctx.Colors[1] : (byte)255;
        var b = ctx.Colors is { Length: >= 3 } ? ctx.Colors[2] : (byte)255;
        var phase = (ctx.Elapsed.TotalSeconds % ctx.Speed) / ctx.Speed;
        var brightness = phase < 0.15 ? phase / 0.15 : 0;
        return new LightingFrame { R = (byte)(r * brightness), G = (byte)(g * brightness), B = (byte)(b * brightness), EffectName = Name, Brightness = brightness, Elapsed = ctx.Elapsed };
    }
}
