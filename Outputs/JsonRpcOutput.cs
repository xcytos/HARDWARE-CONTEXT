using System.Text.Json;
using HardwareContext.Runtime.Effects;
using HardwareContext.Runtime.Transports;

namespace HardwareContext.Runtime.Outputs;

public class JsonRpcOutput : IOutput
{
    private readonly JsonRpcServer? _server;

    public string Name => "JSON-RPC";

    public JsonRpcOutput(JsonRpcServer? server)
    {
        _server = server;
    }

    public Task ApplyAsync(LightingFrame frame)
    {
        if (_server == null || !_server.IsRunning) return Task.CompletedTask;

        _server.Broadcast(new
        {
            jsonrpc = "2.0",
            method = "colorChanged",
            @params = new
            {
                r = frame.R, g = frame.G, b = frame.B,
                hex = frame.ToHex(),
                secondary = new { r = frame.Sr, g = frame.Sg, b = frame.Sb, hex = frame.SecondaryHex() },
                brightness = frame.Brightness,
                effect = frame.EffectName,
                transition = frame.TransitionDuration.TotalMilliseconds
            }
        });

        return Task.CompletedTask;
    }
}
