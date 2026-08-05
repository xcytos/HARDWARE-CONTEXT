using HardwareContext.Runtime.Effects;

namespace HardwareContext.Runtime.Outputs;

public interface IOutput
{
    string Name { get; }
    Task ApplyAsync(LightingFrame frame);
}
