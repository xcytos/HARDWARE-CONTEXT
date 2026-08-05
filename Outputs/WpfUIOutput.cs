using System.Windows.Threading;
using HardwareContext.Runtime.Effects;

namespace HardwareContext.Runtime.Outputs;

public class WpfUIOutput : IOutput
{
    private readonly Action<LightingFrame> _onFrame;
    private readonly Dispatcher _dispatcher;

    public string Name => "WPF UI";

    public WpfUIOutput(Action<LightingFrame> onFrame, Dispatcher dispatcher)
    {
        _onFrame = onFrame;
        _dispatcher = dispatcher;
    }

    public Task ApplyAsync(LightingFrame frame)
    {
        _dispatcher.Invoke(() => _onFrame(frame));
        return Task.CompletedTask;
    }
}
