using RGBSync.Types;

namespace RGBSync.RGB.Providers.Mock;

public class MockProvider : IDisposable
{
    private RgbColor _currentColor = new(0, 0, 0);
    private bool _isConnected = true;
    private Random _random = new();

    public bool IsConnected => _isConnected;
    public string DeviceName => "Mock Keyboard";

    public bool Connect()
    {
        _isConnected = true;
        return true;
    }

    public RgbColor GetCurrentColor()
    {
        return _currentColor;
    }

    public bool SetColor(RgbColor color)
    {
        _currentColor = color;
        return true;
    }

    public RgbColor GetRandomColor()
    {
        return new RgbColor((byte)_random.Next(256), (byte)_random.Next(256), (byte)_random.Next(256));
    }

    public void Dispose()
    {
        _isConnected = false;
    }
}
