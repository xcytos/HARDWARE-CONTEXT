namespace HardwareContext.Runtime.Effects;

public class BreathingEffect : ILightingEffect
{
    public string Name => "Breathing";

    public LightingFrame RenderFrame(FrameContext ctx)
    {
        var r = ctx.Colors is { Length: >= 3 } ? ctx.Colors[0] : (byte)255;
        var g = ctx.Colors is { Length: >= 3 } ? ctx.Colors[1] : (byte)255;
        var b = ctx.Colors is { Length: >= 3 } ? ctx.Colors[2] : (byte)255;
        var brightness = (Math.Sin(ctx.Elapsed.TotalSeconds * Math.PI * 2 / ctx.Speed) + 1.0) / 2.0;
        return new LightingFrame { R = (byte)(r * brightness), G = (byte)(g * brightness), B = (byte)(b * brightness), EffectName = Name, Brightness = brightness, Elapsed = ctx.Elapsed };
    }
}
