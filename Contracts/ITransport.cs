namespace HardwareContext.Runtime.Contracts;

public interface ITransport
{
    string Name { get; }
    bool IsRunning { get; }
    Task StartAsync();
    Task StopAsync();
    event EventHandler<byte[]>? OnMessageReceived;
    Task SendAsync(byte[] message);
}
