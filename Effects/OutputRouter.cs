using HardwareContext.Runtime.Providers.OpenRGB;

namespace HardwareContext.Runtime.Effects;

public class OutputRouter
{
    private readonly List<Action<LightingFrame>> _outputs = new();
    private OpenRgbProvider? _keyboard;
    private int _frameCount;

    public void SetKeyboard(OpenRgbProvider provider) => _keyboard = provider;
    public void AddOutput(Action<LightingFrame> output) => _outputs.Add(output);

    public void Route(LightingFrame frame)
    {
        _frameCount++;

        // Keyboard: write every 3rd frame (~150ms)
        if (_frameCount % 3 == 0 && _keyboard != null)
        {
            try { _keyboard.SetColorAsync(frame.R, frame.G, frame.B); }
            catch { }
        }

        // All other outputs (UI, etc.)
        foreach (var output in _outputs)
        {
            try { output(frame); }
            catch { }
        }
    }
}
