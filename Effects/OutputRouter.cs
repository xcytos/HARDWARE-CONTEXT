using HardwareContext.Runtime.Providers.OpenRGB;

namespace HardwareContext.Runtime.Effects;

public class OutputRouter
{
    private readonly List<Action<LightingFrame>> _outputs = new();
    private OpenRgbProvider? _keyboard;
    private int _frameCount;
    private DateTime _lastKeyboardWrite = DateTime.MinValue;

    public void SetKeyboard(OpenRgbProvider provider) => _keyboard = provider;

    public void AddOutput(Action<LightingFrame> output) => _outputs.Add(output);

    public void Route(LightingFrame frame)
    {
        _frameCount++;

        foreach (var output in _outputs)
        {
            try { output(frame); }
            catch (Exception ex) { System.Diagnostics.Debug.WriteLine($"Output error: {ex.Message}"); }
        }

        if (_frameCount % 2 == 0 && _keyboard != null && _keyboard.IsConnected)
        {
            try
            {
                _keyboard.SetColorAsync(frame.R, frame.G, frame.B);
                _lastKeyboardWrite = DateTime.Now;
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Keyboard write failed: {ex.Message}");
            }
        }
    }
}
