using System.Net.Sockets;
using System.Text;
using HardwareContext.Runtime.Effects;
using HardwareContext.Runtime.Providers.OpenRGB;

namespace HardwareContext.Runtime.Outputs;

public class OpenRGBKeyboardOutput : IOutput
{
    private readonly OpenRgbProvider _provider;
    private const string Host = "127.0.0.1";
    private const int Port = 6742;

    public string Name => "OpenRGB Keyboard";

    public OpenRGBKeyboardOutput(OpenRgbProvider provider)
    {
        _provider = provider;
    }

    public Task ApplyAsync(LightingFrame frame)
    {
        if (!_provider.IsConnected) return Task.CompletedTask;

        try
        {
            using var tcp = new TcpClient(Host, Port);
            var stream = tcp.GetStream();
            Handshake(stream);
            SendPacket(stream, 0, 1100, Array.Empty<byte>());
            WriteColor(stream, frame.R, frame.G, frame.B);
        }
        catch { }

        return Task.CompletedTask;
    }

    private static void Handshake(NetworkStream stream)
    {
        SendPacket(stream, 0, 52, BitConverter.GetBytes((uint)0x00010001));
        SendPacket(stream, 0, 50, Encoding.UTF8.GetBytes("RGBSync\0"));
    }

    private static void WriteColor(NetworkStream stream, byte r, byte g, byte b)
    {
        var payload = new byte[8];
        BitConverter.GetBytes((uint)0).CopyTo(payload, 0);
        payload[4] = r; payload[5] = g; payload[6] = b;
        SendPacket(stream, 0, 1052, payload);
    }

    private static void SendPacket(NetworkStream stream, uint devId, uint pktId, byte[] payload)
    {
        var header = new byte[16];
        Encoding.ASCII.GetBytes("ORGB").CopyTo(header, 0);
        BitConverter.GetBytes(devId).CopyTo(header, 4);
        BitConverter.GetBytes(pktId).CopyTo(header, 8);
        BitConverter.GetBytes(payload.Length).CopyTo(header, 12);
        stream.Write(header, 0, 16);
        if (payload.Length > 0) stream.Write(payload, 0, payload.Length);
    }
}
