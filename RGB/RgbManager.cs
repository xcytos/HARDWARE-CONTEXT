using RGBSync.State;
using RGBSync.Types;
using RGBSync.Effects;
using RGBSync.RGB.Providers.OpenRGB;
using RGBSync.RGB.Providers.Mock;

namespace RGBSync.RGB;

public class RgbManager : IDisposable
{
    private readonly RgbState _state;
    private readonly EffectSimulator _effectSimulator;
    private OpenRgbProvider? _openRgbProvider;
    private MockProvider? _mockProvider;
    private System.Timers.Timer? _pollTimer;
    private bool _useMock;

    public RgbManager(RgbState state)
    {
        _state = state;
        _effectSimulator = new EffectSimulator();
    }

    public EffectSimulator EffectSimulator => _effectSimulator;

    public bool Initialize(bool useMock = false)
    {
        _useMock = useMock;

        if (_useMock)
        {
            _mockProvider = new MockProvider();
            _mockProvider.Connect();
            _state.Update(new RgbColor(0, 0, 0), "Mock", _mockProvider.DeviceName, true);
            return true;
        }

        _openRgbProvider = new OpenRgbProvider();
        if (_openRgbProvider.Connect())
        {
            var color = _openRgbProvider.GetCurrentColor();
            _state.Update(color, "OpenRGB", _openRgbProvider.DeviceName, true);
            _effectSimulator.SetEffect(_openRgbProvider.ActiveModeName);
            _state.UpdateEffect(_effectSimulator.CurrentEffect);
            return true;
        }

        _useMock = true;
        _mockProvider = new MockProvider();
        _mockProvider.Connect();
        _state.Update(new RgbColor(0, 0, 0), "Mock", _mockProvider.DeviceName, true);
        return true;
    }

    public void StartPolling(int intervalMs = 100)
    {
        _pollTimer = new System.Timers.Timer(intervalMs);
        _pollTimer.Elapsed += (s, e) => PollColor();
        _pollTimer.Start();
    }

    public void StopPolling()
    {
        _pollTimer?.Stop();
        _pollTimer?.Dispose();
        _pollTimer = null;
    }

    private void PollColor()
    {
        if (_useMock || _openRgbProvider == null || !_openRgbProvider.IsConnected)
            return;

        // Read mode and base color from OpenRGB
        var baseColor = _openRgbProvider.GetCurrentColor();
        _effectSimulator.SetEffect(_openRgbProvider.ActiveModeName);

        // Simulate the actual running color based on the detected mode
        var simulatedColor = _effectSimulator.GetSimulatedColor(baseColor);

        _state.Update(simulatedColor, "OpenRGB", _openRgbProvider.DeviceName, true);
        _state.UpdateEffect(_effectSimulator.CurrentEffect);
    }

    public bool SetColor(RgbColor color)
    {
        if (_useMock && _mockProvider != null)
        {
            var result = _mockProvider.SetColor(color);
            if (result)
                _state.Update(color, "Mock", _mockProvider.DeviceName, true);
            return result;
        }

        if (_openRgbProvider != null && _openRgbProvider.IsConnected)
        {
            var result = _openRgbProvider.SetColor(color);
            if (result)
            {
                _state.Update(color, "OpenRGB", _openRgbProvider.DeviceName, true);
                _effectSimulator.SetEffect("static");
                _state.UpdateEffect(KeyboardEffect.Static);
            }
            return result;
        }

        return false;
    }

    public void Dispose()
    {
        StopPolling();
        _openRgbProvider?.Dispose();
        _mockProvider?.Dispose();
    }
}
