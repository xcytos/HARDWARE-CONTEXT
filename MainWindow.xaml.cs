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
    private readonly DispatcherTimer _uiTimer;
    private readonly DispatcherTimer _renderTimer;
    private readonly FrameClock _clock = new(20);
    private readonly OutputRouter _router = new();
    private readonly LightingRenderer _renderer;

    public MainWindow()
    {
        InitializeComponent();

        _renderer = new LightingRenderer(_clock, _router);
        _logger = new FileLogger();

        _uiTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _uiTimer.Tick += UpdateUI;

        _renderTimer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(16) };
        _renderTimer.Tick += Render;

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

            _router.SetKeyboard(_openRgb);
            _router.AddOutput(OnFrame);

            _renderer.SwitchTo("colorcycle", speed: 6.0);

            _jsonRpc = new JsonRpcServer(_runtime, 9245);
            await _jsonRpc.StartAsync();
            _logger.LogInfo("JSON-RPC server started on port 9245");

            _renderTimer.Start();
            _uiTimer.Start();
        }
        else
        {
            _logger.LogError("Failed to start runtime");
        }

        UpdateUI(null, EventArgs.Empty);
    }

    private void OnFrame(LightingFrame frame)
    {
        var color = new RgbColor(frame.R, frame.G, frame.B);
        _runtime?.Lighting.NotifyColorChanged(color);
        _runtime?.Lighting.NotifyEffectChanged(frame.EffectName);
    }

    private void Render(object? sender, EventArgs e)
    {
        if (_runtime == null || !_runtime.IsRunning) return;
        try { _renderer.Render(); }
        catch (Exception ex) { _logger.LogError($"Render: {ex.Message}"); }
    }

    private void UpdateUI(object? sender, EventArgs e)
    {
        if (_runtime == null) return;

        var color = _runtime.Lighting.CurrentColor;
        var effect = _runtime.Lighting.CurrentEffect;

        ProviderText.Text = "Lighting Renderer";
        EffectText.Text = effect;
        EffectText.Foreground = effect switch
        {
            "Static" => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
            "Breathing" => new SolidColorBrush(Color.FromRgb(156, 39, 176)),
            "ColorCycle" => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
            "Pulse" => new SolidColorBrush(Color.FromRgb(255, 152, 0)),
            "Rainbow" => new SolidColorBrush(Color.FromRgb(0, 188, 212)),
            _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
        };

        RgbHexText.Text = color.ToHexString();

        var brush = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
        ColorSwatch.Background = brush;
        SyncBox.BorderBrush = brush;

        double brightness = (color.R * 299 + color.G * 587 + color.B * 114) / 1000.0;
        SyncBoxLabel.Foreground = brightness > 128
            ? new SolidColorBrush(Colors.Black)
            : new SolidColorBrush(Colors.White);

        StatusText.Text = _runtime.IsRunning ? "CONNECTED" : "DISCONNECTED";
        StatusText.Foreground = _runtime.IsRunning
            ? new SolidColorBrush(Color.FromRgb(76, 175, 80))
            : new SolidColorBrush(Color.FromRgb(244, 67, 54));
    }

    private async void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _logger.LogInfo("Closing...");
        _uiTimer.Stop();
        _renderTimer.Stop();
        if (_jsonRpc != null) await _jsonRpc.StopAsync();
        if (_runtime != null) await _runtime.StopAsync();
        _logger.Dispose();
    }
}
