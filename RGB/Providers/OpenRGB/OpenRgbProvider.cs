using OpenRGB.NET;
using OpenRGB.NET.Enums;
using RGBSync.Types;

namespace RGBSync.RGB.Providers.OpenRGB;

public class OpenRgbProvider : IDisposable
{
    private const string Host = "127.0.0.1";
    private const int Port = 6742;
    private const int KeyboardType = 19;

    private OpenRGBClient? _client;
    private bool _isConnected;
    private int _deviceIndex = -1;

    public bool IsConnected => _isConnected;
    public string DeviceName { get; private set; } = "Unknown";
    public string ActiveModeName { get; private set; } = "Unknown";
    public int ActiveModeIndex { get; private set; } = -1;
    public string[] AvailableModes { get; private set; } = Array.Empty<string>();

    public bool Connect()
    {
        try
        {
            _client = new OpenRGBClient(Host, Port);
            _client.Connect();
            _isConnected = true;

            var deviceCount = _client.GetControllerCount();
            for (int i = 0; i < deviceCount; i++)
            {
                var controller = _client.GetControllerData(i);
                if (controller.Type == OpenRGBDeviceType.Keyboard || (int)controller.Type == KeyboardType)
                {
                    _deviceIndex = i;
                    DeviceName = controller.Name;
                    RefreshModeInfo();
                    return true;
                }
            }

            _isConnected = false;
            return false;
        }
        catch
        {
            _isConnected = false;
            return false;
        }
    }

    public void RefreshModeInfo()
    {
        if (!_isConnected || _client == null || _deviceIndex < 0)
            return;

        try
        {
            var controller = _client.GetControllerData(_deviceIndex);
            ActiveModeIndex = controller.ActiveMode;
            ActiveModeName = controller.ActiveMode >= 0 && controller.ActiveMode < controller.Modes.Length
                ? controller.Modes[controller.ActiveMode].Name
                : "Unknown";
            AvailableModes = controller.Modes.Select(m => m.Name).ToArray();
        }
        catch
        {
            _isConnected = false;
        }
    }

    public RgbColor GetCurrentColor()
    {
        if (!_isConnected || _client == null || _deviceIndex < 0)
            return new RgbColor(0, 0, 0);

        try
        {
            var controller = _client.GetControllerData(_deviceIndex);
            RefreshModeInfo();

            if (controller.Colors.Length > 0)
            {
                var color = controller.Colors[0];
                return new RgbColor(color.Red, color.Green, color.Blue);
            }
        }
        catch
        {
            _isConnected = false;
        }

        return new RgbColor(0, 0, 0);
    }

    public bool SetColor(RgbColor color)
    {
        if (!_isConnected || _client == null || _deviceIndex < 0)
            return false;

        try
        {
            var colors = new OpenRGBColor[] { new(color.R, color.G, color.B) };
            _client.UpdateLeds(_deviceIndex, colors);
            return true;
        }
        catch
        {
            _isConnected = false;
            return false;
        }
    }

    public void Dispose()
    {
        _client?.Disconnect();
        _client = null;
        _isConnected = false;
    }
}
