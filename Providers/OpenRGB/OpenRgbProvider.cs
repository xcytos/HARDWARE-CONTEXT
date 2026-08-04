using System.Net.Sockets;
using System.Text;
using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Core;
using HardwareContext.Runtime.Models;
using OpenRGB.NET;
using OpenRGB.NET.Enums;

namespace HardwareContext.Runtime.Providers.OpenRGB;

public class OpenRgbProvider : IProvider
{
    private const string Host = "127.0.0.1";
    private const int Port = 6742;
    private const int KeyboardType = 19;

    private OpenRGBClient? _client;
    private int _deviceIndex = -1;
    private string? _activeModeName;
    private string[] _availableModes = Array.Empty<string>();
    private bool _customModeSet;

    public string Name => "OpenRGB";
    public string Version => "1.0.0";
    public ProviderState State { get; private set; } = ProviderState.Uninitialized;

    public async Task InitializeAsync()
    {
        State = ProviderState.Initializing;
        try
        {
            _client = new OpenRGBClient(Host, Port);
            _client.Connect();

            SetCustomModeRaw();

            State = ProviderState.Connected;
        }
        catch (Exception ex)
        {
            State = ProviderState.Failed;
            throw new InvalidOperationException($"Failed to connect to OpenRGB at {Host}:{Port}", ex);
        }
    }

    public Task<IReadOnlyList<DeviceInfo>> DiscoverAsync()
    {
        State = ProviderState.Discovering;
        var devices = new List<DeviceInfo>();

        if (_client == null)
            return Task.FromResult<IReadOnlyList<DeviceInfo>>(devices);

        var deviceCount = _client.GetControllerCount();
        for (int i = 0; i < deviceCount; i++)
        {
            var controller = _client.GetControllerData(i);
            if (controller.Type == OpenRGBDeviceType.Keyboard || (int)controller.Type == KeyboardType)
            {
                _deviceIndex = i;
                _activeModeName = controller.ActiveMode >= 0 && controller.ActiveMode < controller.Modes.Length
                    ? controller.Modes[controller.ActiveMode].Name
                    : "Unknown";
                _availableModes = controller.Modes.Select(m => m.Name).ToArray();
            }

            devices.Add(new DeviceInfo
            {
                Id = i.ToString(),
                Name = controller.Name,
                Type = controller.Type.ToString(),
                TypeCode = (int)controller.Type,
                Provider = Name,
                LedCount = controller.Leds.Length,
                ZoneCount = controller.Zones.Length,
                ModeCount = controller.Modes.Length,
                Location = controller.Location
            });
        }

        State = ProviderState.Connected;
        return Task.FromResult<IReadOnlyList<DeviceInfo>>(devices);
    }

    public Task<IContext> GetContextAsync()
    {
        var context = new RuntimeContext
        {
            Provider = new ProviderInfo { Name = Name, Version = Version },
            Devices = Array.Empty<DeviceInfo>(),
            Capabilities = new CapabilityInfo
            {
                ProviderName = Name,
                CanReadColor = true,
                CanWriteColor = true,
                SupportsEffects = true,
                SupportsEvents = false,
                SupportsPerKey = false,
                CanReadBrightness = false,
                LatencyMs = 4
            },
            Quality = new QualityInfo
            {
                Level = QualityLevel.Realtime,
                Confidence = 100,
                LatencyMs = 4,
                Description = "Direct TCP connection to OpenRGB SDK server"
            },
            Lighting = new LightingContext()
        };

        return Task.FromResult<IContext>(context);
    }

    public Task<CapabilityInfo> GetCapabilitiesAsync()
    {
        return Task.FromResult(new CapabilityInfo
        {
            ProviderName = Name,
            CanReadColor = true,
            CanWriteColor = true,
            SupportsEffects = true,
            SupportsEvents = false,
            SupportsPerKey = false,
            CanReadBrightness = false,
            LatencyMs = 4
        });
    }

    public Task<QualityInfo> GetQualityAsync()
    {
        return Task.FromResult(new QualityInfo
        {
            Level = QualityLevel.Realtime,
            Confidence = 100,
            LatencyMs = 4,
            Description = "Direct TCP connection to OpenRGB SDK server"
        });
    }

    public Task SetColorAsync(byte r, byte g, byte b)
    {
        if (_deviceIndex < 0 || State != ProviderState.Connected)
            return Task.CompletedTask;

        try
        {
            if (!_customModeSet)
            {
                SetCustomModeRaw();
                _customModeSet = true;
            }
            WriteSingleLedRaw(r, g, b);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Write failed: {ex.Message}");
            _customModeSet = false;
        }

        return Task.CompletedTask;
    }

    private void SetCustomModeRaw()
    {
        try
        {
            using var tcp = new TcpClient(Host, Port);
            var stream = tcp.GetStream();
            HandshakeRaw(stream);
            SendRaw(stream, (uint)_deviceIndex, 1100, Array.Empty<byte>());
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SetCustomModeRaw: {ex.Message}");
        }
    }

    private void WriteSingleLedRaw(byte r, byte g, byte b)
    {
        using var tcp = new TcpClient(Host, Port);
        var stream = tcp.GetStream();
        HandshakeRaw(stream);

        var payload = new byte[8];
        BitConverter.GetBytes((uint)0).CopyTo(payload, 0);
        payload[4] = r;
        payload[5] = g;
        payload[6] = b;

        SendRaw(stream, (uint)_deviceIndex, 1052, payload);
    }

    private static void HandshakeRaw(NetworkStream stream)
    {
        SendRaw(stream, 0, 52, BitConverter.GetBytes((uint)0x00010001));
        SendRaw(stream, 0, 50, Encoding.UTF8.GetBytes("RGBSync\0"));
    }

    private static void SendRaw(NetworkStream stream, uint deviceId, uint packetId, byte[] payload)
    {
        var header = new byte[16];
        Encoding.ASCII.GetBytes("ORGB").CopyTo(header, 0);
        BitConverter.GetBytes(deviceId).CopyTo(header, 4);
        BitConverter.GetBytes(packetId).CopyTo(header, 8);
        BitConverter.GetBytes(payload.Length).CopyTo(header, 12);
        stream.Write(header, 0, 16);
        if (payload.Length > 0) stream.Write(payload, 0, payload.Length);
    }

    public Task ShutdownAsync()
    {
        _client?.Disconnect();
        _customModeSet = false;
        State = ProviderState.Shutdown;
        return Task.CompletedTask;
    }

    public bool IsConnected => State == ProviderState.Connected;

    public (byte R, byte G, byte B) GetCurrentColor()
    {
        if (!IsConnected || _client == null || _deviceIndex < 0)
            return (0, 0, 0);

        try
        {
            var controller = _client.GetControllerData(_deviceIndex);
            _activeModeName = controller.ActiveMode >= 0 && controller.ActiveMode < controller.Modes.Length
                ? controller.Modes[controller.ActiveMode].Name
                : "Unknown";

            if (controller.Colors.Length > 0)
            {
                var c = controller.Colors[0];
                return (c.Red, c.Green, c.Blue);
            }
        }
        catch { }

        return (0, 0, 0);
    }

    public string? GetActiveMode() => _activeModeName;
}
