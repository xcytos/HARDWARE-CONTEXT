using HardwareContext.Runtime.Contracts;

namespace HardwareContext.Runtime.Core;

public class EventBus
{
    private readonly Dictionary<string, List<Action<object?>>> _subscribers = new();

    public void Subscribe(string eventType, Action<object?> handler)
    {
        if (!_subscribers.ContainsKey(eventType))
            _subscribers[eventType] = new List<Action<object?>>();
        _subscribers[eventType].Add(handler);
    }

    public void Publish(string eventType, object? data = null)
    {
        if (_subscribers.TryGetValue(eventType, out var handlers))
        {
            foreach (var handler in handlers)
                handler(data);
        }
    }

    public void Clear() => _subscribers.Clear();
}
