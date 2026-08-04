using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Core;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Providers.Mock;

public class MockProvider : IProvider
{
    private RgbColor _currentColor = new(0, 0, 0);
    private string _currentEffect = "Static";
    private readonly Random _random = new();

    public string Name => "Mock";
    public string Version => "1.0.0";
    public ProviderState State { get; private set; } = ProviderState.Uninitialized;

    public Task InitializeAsync()
    {
        State = ProviderState.Connected;
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<DeviceInfo>> DiscoverAsync()
    {
        State = ProviderState.Discovering;
        var devices = new List<DeviceInfo>
        {
            new()
            {
                Id = "mock-0",
                Name = "Mock Keyboard",
                Type = "Keyboard",
                TypeCode = 5,
                Provider = Name,
                LedCount = 1,
                ZoneCount = 1,
                ModeCount = 4
            }
        };
        State = ProviderState.Connected;
        return Task.FromResult<IReadOnlyList<DeviceInfo>>(devices);
    }

    public Task<IContext> GetContextAsync()
    {
        var context = new RuntimeContext
        {
            Provider = new ProviderInfo { Name = Name, Version = Version },
            Devices = new[] { new DeviceInfo { Name = "Mock Keyboard", Type = "Keyboard", TypeCode = 5, Provider = Name } },
            Capabilities = new CapabilityInfo
            {
                ProviderName = Name,
                CanReadColor = true,
                CanWriteColor = true,
                SupportsEffects = true,
                LatencyMs = 1
            },
            Quality = new QualityInfo
            {
                Level = QualityLevel.Synthetic,
                Confidence = 100,
                LatencyMs = 1,
                Description = "Simulated device for testing"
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
            LatencyMs = 1
        });
    }

    public Task<QualityInfo> GetQualityAsync()
    {
        return Task.FromResult(new QualityInfo
        {
            Level = QualityLevel.Synthetic,
            Confidence = 100,
            LatencyMs = 1,
            Description = "Simulated device for testing"
        });
    }

    public Task SetColorAsync(byte r, byte g, byte b)
    {
        _currentColor = new RgbColor(r, g, b);
        _currentEffect = "Static";
        return Task.CompletedTask;
    }

    public Task ShutdownAsync()
    {
        State = ProviderState.Shutdown;
        return Task.CompletedTask;
    }

    public bool IsConnected => State == ProviderState.Connected;

    public (byte R, byte G, byte B) GetCurrentColor() => (_currentColor.R, _currentColor.G, _currentColor.B);

    public string GetCurrentEffect() => _currentEffect;

    public (byte R, byte G, byte B) GetRandomColor()
    {
        return ((byte)_random.Next(256), (byte)_random.Next(256), (byte)_random.Next(256));
    }
}
