using HardwareContext.Runtime.Contracts;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Core;

public class ProviderManager
{
    private readonly List<IProvider> _providers = new();
    private IProvider? _activeProvider;
    private readonly ContextGraph _graph;
    private readonly EventBus _eventBus;

    public ProviderManager(ContextGraph graph, EventBus eventBus)
    {
        _graph = graph;
        _eventBus = eventBus;
    }

    public IProvider? ActiveProvider => _activeProvider;
    public IReadOnlyList<IProvider> Providers => _providers;

    public void RegisterProvider(IProvider provider)
    {
        _providers.Add(provider);
    }

    public async Task<bool> InitializeAsync()
    {
        foreach (var provider in _providers)
        {
            try
            {
                await provider.InitializeAsync();
                _activeProvider = provider;
                _graph.SetProvider(provider);

                await provider.DiscoverAsync();
                var devices = await provider.DiscoverAsync();
                _graph.ClearDevices();
                foreach (var device in devices)
                    _graph.AddDevice(device);

                var caps = await provider.GetCapabilitiesAsync();
                _graph.UpdateCapabilities(caps);

                var quality = await provider.GetQualityAsync();
                _graph.UpdateQuality(quality);

                _graph.Touch();
                _eventBus.Publish("provider.connected", provider.Name);
                return true;
            }
            catch
            {
                _eventBus.Publish("provider.failed", provider.Name);
            }
        }

        return false;
    }

    public async Task ShutdownAsync()
    {
        if (_activeProvider != null)
            await _activeProvider.ShutdownAsync();
    }
}
