namespace HardwareContext.Runtime.Contracts;

public interface IEvent
{
    string EventType { get; }
    DateTime Timestamp { get; }
    object? Data { get; }
}
