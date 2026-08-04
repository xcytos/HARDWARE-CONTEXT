namespace HardwareContext.Runtime.Effects;

public interface ILightingEffect
{
    string Name { get; }
    LightingFrame RenderFrame(FrameContext ctx);
}

public struct FrameContext
{
    public TimeSpan Elapsed { get; set; }
    public double Speed { get; set; }
    public byte[]? Colors { get; set; }
}
