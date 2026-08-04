using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Core;

public class HardwareRuntime
{
    private readonly ContextGraph _graph;
    private readonly ProviderManager _providerManager;
    private readonly EventBus _eventBus;
    private readonly StateEngine _stateEngine;
    private bool _isRunning;

    public LightingContext Lighting => _graph.Lighting;
    public ProviderInfo? ProviderInfo => _graph.ProviderInfo;
    public IReadOnlyList<DeviceInfo> Devices => _graph.Devices;
    public CapabilityInfo? Capabilities => _graph.Capabilities;
    public QualityInfo? Quality => _graph.Quality;
    public bool IsRunning => _isRunning;

    private HardwareRuntime()
    {
        _graph = new ContextGraph();
        _eventBus = new EventBus();
        _providerManager = new ProviderManager(_graph, _eventBus);
        _stateEngine = new StateEngine();
    }

    public static HardwareRuntime Create()
    {
        return new HardwareRuntime();
    }

    public void RegisterProvider(IProvider provider)
    {
        _providerManager.RegisterProvider(provider);
    }

    public async Task<bool> StartAsync()
    {
        var success = await _providerManager.InitializeAsync();
        if (success)
        {
            _isRunning = true;
            _eventBus.Publish("runtime.started");

            var ctx = new RuntimeContext
            {
                Provider = _graph.ProviderInfo ?? new ProviderInfo(),
                Devices = _graph.Devices,
                Capabilities = _graph.Capabilities ?? new CapabilityInfo(),
                Quality = _graph.Quality ?? new QualityInfo(),
                LastUpdated = _graph.LastUpdated,
                Lighting = _graph.Lighting
            };
            _stateEngine.UpdateContext(ctx);
        }
        return success;
    }

    public async Task StopAsync()
    {
        _isRunning = false;
        await _providerManager.ShutdownAsync();
        _eventBus.Publish("runtime.stopped");
    }

    public void On(string eventType, Action<object?> handler) => _eventBus.Subscribe(eventType, handler);
}
