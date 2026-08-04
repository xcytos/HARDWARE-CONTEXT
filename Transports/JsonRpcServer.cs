using System.Net;
using System.Net.WebSockets;
using System.Text;
using System.Text.Json;
using HardwareContext.Runtime.Core;
using HardwareContext.Runtime.Models;

namespace HardwareContext.Runtime.Transports;

public class JsonRpcServer
{
    private readonly HardwareRuntime _runtime;
    private readonly int _port;
    private HttpListener? _listener;
    private CancellationTokenSource? _cts;
    private readonly List<WebSocket> _clients = new();
    private readonly object _lock = new();

    public bool IsRunning { get; private set; }

    public JsonRpcServer(HardwareRuntime runtime, int port = 9245)
    {
        _runtime = runtime;
        _port = port;
    }

    public async Task StartAsync()
    {
        _cts = new CancellationTokenSource();
        _listener = new HttpListener();
        _listener.Prefixes.Add($"http://localhost:{_port}/");
        _listener.Start();
        IsRunning = true;

        // Subscribe to runtime events to broadcast
        _runtime.Lighting.ColorChanged += OnColorChanged;
        _runtime.Lighting.EffectChanged += OnEffectChanged;

        _ = Task.Run(() => AcceptLoop(_cts.Token));
    }

    public async Task StopAsync()
    {
        _cts?.Cancel();
        IsRunning = false;

        _runtime.Lighting.ColorChanged -= OnColorChanged;
        _runtime.Lighting.EffectChanged -= OnEffectChanged;

        lock (_lock)
        {
            foreach (var client in _clients)
            {
                try { client.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None).Wait(1000); }
                catch { }
            }
            _clients.Clear();
        }

        _listener?.Stop();
        _listener?.Close();
    }

    private async Task AcceptLoop(CancellationToken ct)
    {
        while (!ct.IsCancellationRequested && _listener != null)
        {
            try
            {
                var context = await _listener.GetContextAsync();
                if (context.Request.IsWebSocketRequest)
                {
                    var wsContext = await context.AcceptWebSocketAsync(null);
                    var ws = wsContext.WebSocket;
                    lock (_lock) { _clients.Add(ws); }
                    _ = Task.Run(() => HandleClient(ws, ct));
                }
                else
                {
                    context.Response.StatusCode = 400;
                    context.Response.Close();
                }
            }
            catch when (ct.IsCancellationRequested) { break; }
            catch { }
        }
    }

    private async Task HandleClient(WebSocket ws, CancellationToken ct)
    {
        var buffer = new byte[4096];
        try
        {
            while (ws.State == WebSocketState.Open && !ct.IsCancellationRequested)
            {
                var result = await ws.ReceiveAsync(new ArraySegment<byte>(buffer), ct);
                if (result.MessageType == WebSocketMessageType.Close) break;

                var json = Encoding.UTF8.GetString(buffer, 0, result.Count);
                var response = await ProcessMessage(json);

                var responseBytes = Encoding.UTF8.GetBytes(response);
                await ws.SendAsync(new ArraySegment<byte>(responseBytes),
                    WebSocketMessageType.Text, true, ct);
            }
        }
        catch { }
        finally
        {
            lock (_lock) { _clients.Remove(ws); }
            try { await ws.CloseAsync(WebSocketCloseStatus.NormalClosure, "", CancellationToken.None); }
            catch { }
        }
    }

    private async Task<string> ProcessMessage(string json)
    {
        JsonRpcRequest? request = null;
        try
        {
            request = JsonSerializer.Deserialize<JsonRpcRequest>(json);
            if (request == null) return ErrorResponse(null, -32700, "Parse error");

            var result = await HandleMethod(request.Method, request.Params);
            return ResultResponse(request.Id, result);
        }
        catch (Exception ex)
        {
            return ErrorResponse(request?.Id, -32603, ex.Message);
        }
    }

    private async Task<object?> HandleMethod(string method, JsonElement? @params)
    {
        switch (method)
        {
            case "getColor":
                return new
                {
                    r = _runtime.Lighting.CurrentColor.R,
                    g = _runtime.Lighting.CurrentColor.G,
                    b = _runtime.Lighting.CurrentColor.B,
                    hex = _runtime.Lighting.CurrentColor.ToHexString()
                };

            case "getEffect":
                return new { effect = _runtime.Lighting.CurrentEffect };

            case "getDevices":
                return _runtime.Devices.Select(d => new
                {
                    name = d.Name,
                    type = d.Type,
                    typeCode = d.TypeCode,
                    provider = d.Provider,
                    leds = d.LedCount
                });

            case "getCapabilities":
                return new
                {
                    provider = _runtime.Capabilities?.ProviderName ?? "unknown",
                    readColor = _runtime.Capabilities?.CanReadColor ?? false,
                    writeColor = _runtime.Capabilities?.CanWriteColor ?? false,
                    effects = _runtime.Capabilities?.SupportsEffects ?? false,
                    events = _runtime.Capabilities?.SupportsEvents ?? false,
                    perKey = _runtime.Capabilities?.SupportsPerKey ?? false,
                    brightness = _runtime.Capabilities?.CanReadBrightness ?? false,
                    latencyMs = _runtime.Capabilities?.LatencyMs ?? 0
                };

            case "getQuality":
                return new
                {
                    level = _runtime.Quality?.Level.ToString(),
                    confidence = _runtime.Quality?.Confidence,
                    latencyMs = _runtime.Quality?.LatencyMs
                };

            case "getProvider":
                return new { name = _runtime.ProviderInfo?.Name, version = _runtime.ProviderInfo?.Version };

            case "subscribe":
                return new { subscribed = true, events = new[] { "colorChanged", "effectChanged" } };

            default:
                return new { error = $"Unknown method: {method}" };
        }
    }

    private void OnColorChanged(object? sender, RgbColor color)
    {
        Broadcast(new
        {
            jsonrpc = "2.0",
            method = "colorChanged",
            @params = new
            {
                r = color.R,
                g = color.G,
                b = color.B,
                hex = color.ToHexString()
            }
        });
    }

    private void OnEffectChanged(object? sender, string effect)
    {
        Broadcast(new
        {
            jsonrpc = "2.0",
            method = "effectChanged",
            @params = new { effect }
        });
    }

    private void Broadcast(object notification)
    {
        var json = JsonSerializer.Serialize(notification);
        var bytes = Encoding.UTF8.GetBytes(json);

        lock (_lock)
        {
            foreach (var client in _clients)
            {
                try
                {
                    if (client.State == WebSocketState.Open)
                        client.SendAsync(new ArraySegment<byte>(bytes),
                            WebSocketMessageType.Text, true, CancellationToken.None);
                }
                catch { }
            }
        }
    }

    private static string ResultResponse(int? id, object? result)
    {
        return JsonSerializer.Serialize(new JsonRpcResponse { Id = id, Result = result });
    }

    private static string ErrorResponse(int? id, int code, string message)
    {
        return JsonSerializer.Serialize(new JsonRpcResponse
        {
            Id = id,
            Error = new JsonRpcError { Code = code, Message = message }
        });
    }
}
