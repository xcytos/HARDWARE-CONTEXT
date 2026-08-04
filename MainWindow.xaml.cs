using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using HardwareContext.Runtime.Core;
using HardwareContext.Runtime.Effects;
using HardwareContext.Runtime.Models;
using HardwareContext.Runtime.Providers.OpenRGB;
using HardwareContext.Runtime.Providers.Mock;
using HardwareContext.Runtime.Transports;
using RGBSync.Logger;

namespace RGBSync;

public partial class MainWindow : Window
{
    private HardwareRuntime? _runtime;
    private OpenRgbProvider? _openRgb;
    private MockProvider? _mock;
    private JsonRpcServer? _jsonRpc;
    private readonly FileLogger _logger;
    private readonly DispatcherTimer _uiUpdateTimer;
    private readonly DispatcherTimer _pollTimer;
    private readonly ColorSimulator _simulator = new();
    private bool _needsReset;

    public MainWindow()
    {
        InitializeComponent();

        _logger = new FileLogger();
        _uiUpdateTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(30) };
        _uiUpdateTimer.Tick += UpdateUI;

        _pollTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(100) };
        _pollTimer.Tick += PollColor;

        Loaded += OnLoaded;
        Closing += OnClosing;
    }

    private async void OnLoaded(object sender, RoutedEventArgs e)
    {
        _logger.LogInfo("Application starting...");

        _runtime = HardwareRuntime.Create();

        _openRgb = new OpenRgbProvider();
        _mock = new MockProvider();
        _runtime.RegisterProvider(_openRgb);
        _runtime.RegisterProvider(_mock);

        var started = await _runtime.StartAsync();
        if (started)
        {
            _logger.LogInfo($"Runtime started. Provider: {_runtime.ProviderInfo?.Name}");

            _jsonRpc = new JsonRpcServer(_runtime, 9245);
            await _jsonRpc.StartAsync();
            _logger.LogInfo("JSON-RPC server started on port 9245");

            // Force-reset the keyboard if it is in a dynamic effect mode
            if (_openRgb != null && _openRgb.IsConnected)
            {
                var mode = _openRgb.GetActiveMode() ?? "";
                if (mode.Contains("Cycle") || mode.Contains("Breathing") || mode.Contains("Strobing"))
                {
                    _logger.LogInfo($"Dynamic mode '{mode}' detected at startup - forcing reset");
                    await _openRgb.SetColorAsync(0, 0, 0);
                    await Task.Delay(500);
                    _needsReset = true;
                }
            }

            _pollTimer.Start();
            _uiUpdateTimer.Start();
        }
        else
        {
            _logger.LogError("Failed to start runtime");
        }

        UpdateUI(null, EventArgs.Empty);
    }

    private void PollColor(object? sender, EventArgs e)
    {
        if (_runtime == null || !_runtime.IsRunning) return;

        if (_openRgb != null && _openRgb.IsConnected)
        {
            var (r, g, b) = _openRgb.GetCurrentColor();
            var baseColor = new RgbColor(r, g, b);
            var mode = _openRgb.GetActiveMode() ?? "Static";

            var simulatedColor = _simulator.Simulate(mode, baseColor, _needsReset);
            _needsReset = false;

            _runtime.Lighting.NotifyColorChanged(simulatedColor);
            _runtime.Lighting.NotifyEffectChanged(mode);
        }
        else if (_mock != null && _mock.IsConnected)
        {
            var (r, g, b) = _mock.GetCurrentColor();
            var color = new RgbColor(r, g, b);
            _runtime.Lighting.NotifyColorChanged(color);
        }
    }

    private void UpdateUI(object? sender, EventArgs e)
    {
        if (_runtime == null) return;

        var color = _runtime.Lighting.CurrentColor;
        var effect = _runtime.Lighting.CurrentEffect;

        ProviderText.Text = _runtime.ProviderInfo?.Name ?? "None";

        // Update effect text with color coding
        EffectText.Text = effect;
        EffectText.Foreground = effect switch
        {
            "Static" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
            "Breathing" => new SolidColorBrush(Color.FromRgb(156, 39, 176)),
            "Color Cycle" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
            "Strobing" => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
            _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
        };

        // Update RGB hex text
        RgbHexText.Text = color.ToHexString();

        // Update color swatch
        var brush = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
        ColorSwatch.Background = brush;

        // Update SYNC BOX border
        SyncBox.BorderBrush = brush;

        // Text contrast
        double brightness = (color.R * 299 + color.G * 587 + color.B * 114) / 1000.0;
        SyncBoxLabel.Foreground = brightness > 128
            ? new SolidColorBrush(Colors.Black)
            : new SolidColorBrush(Colors.White);

        // Status
        StatusText.Text = _runtime.IsRunning ? "CONNECTED" : "DISCONNECTED";
        StatusText.Foreground = _runtime.IsRunning
            ? new SolidColorBrush(Color.FromRgb(76, 175, 80))
            : new SolidColorBrush(Color.FromRgb(244, 67, 54));
    }

    private async void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _logger.LogInfo("Closing...");
        _uiUpdateTimer.Stop();
        _pollTimer.Stop();
        if (_jsonRpc != null)
            await _jsonRpc.StopAsync();
        if (_runtime != null)
            await _runtime.StopAsync();
        _logger.Dispose();
    }
}
