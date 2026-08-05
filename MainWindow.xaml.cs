using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using HardwareContext.Runtime.Core;
using HardwareContext.Runtime.Effects;
using HardwareContext.Runtime.Models;
using HardwareContext.Runtime.Outputs;
using HardwareContext.Runtime.Providers.OpenRGB;
using HardwareContext.Runtime.Providers.Mock;
using HardwareContext.Runtime.Theme;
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
    private readonly ThemeMapper _themeMapper = new();
    private byte _cr = 255, _cg = 0, _cb = 0;
    private string _currentEffect = "colorcycle";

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

            _jsonRpc = new JsonRpcServer(_runtime, 9245);
            await _jsonRpc.StartAsync();
            _logger.LogInfo("JSON-RPC server started on port 9245");

            // Register IOutput pipeline
            _router.AddOutput(new OpenRGBKeyboardOutput(_openRgb));
            _router.AddOutput(new WpfUIOutput(OnFrame, Dispatcher));
            _router.AddOutput(new JsonRpcOutput(_jsonRpc));

            // Theme mapping: UI elements mapped to frame colors
            _themeMapper.Map("syncbox", "primary", (r, g, b) =>
                Dispatcher.Invoke(() => SyncBox.BorderBrush = new SolidColorBrush(Color.FromRgb(r, g, b))));
            _themeMapper.Map("primaryAccent", "primary", (r, g, b) =>
                Dispatcher.Invoke(() => PrimaryAccent.Background = new SolidColorBrush(Color.FromRgb(r, g, b))));
            _themeMapper.Map("secondaryAccent", "secondary", (r, g, b) =>
                Dispatcher.Invoke(() => SecondaryAccent.Background = new SolidColorBrush(Color.FromRgb(r, g, b))));

            _renderer.SwitchTo(_currentEffect, speed: 6.0);
            HighlightEffect();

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
        _themeMapper.Apply(frame);
    }

    private void OnEffectClick(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        _currentEffect = btn.Content.ToString()!.ToLowerInvariant();
        _renderer.SwitchTo(_currentEffect, speed: SpeedSlider.Value);
        HighlightEffect();
        _logger.LogInfo($"Effect: {_currentEffect}");
    }

    private void OnColorClick(object sender, RoutedEventArgs e)
    {
        var btn = (Button)sender;
        var hex = btn.Tag.ToString()!;
        _cr = Convert.ToByte(hex[1..3], 16);
        _cg = Convert.ToByte(hex[3..5], 16);
        _cb = Convert.ToByte(hex[5..7], 16);
    }

    private void OnSpeedChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        _renderer.SwitchTo(_currentEffect, speed: SpeedSlider.Value);
        SpeedLabel.Text = $"{SpeedSlider.Value:F1}s";
    }

    private void HighlightEffect()
    {
        var buttons = new[] { BtnStatic, BtnBreathing, BtnCycle, BtnPulse, BtnRainbow };
        foreach (var b in buttons)
        {
            var isActive = (b.Content.ToString()!.ToLowerInvariant() == _currentEffect);
            b.Background = isActive ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(0x2a, 0x2a, 0x4e));
            b.Foreground = isActive ? new SolidColorBrush(Colors.White) : new SolidColorBrush(Color.FromRgb(0xaa, 0xaa, 0xaa));
        }
    }

    private void Render(object? sender, EventArgs e)
    {
        if (_runtime == null || !_runtime.IsRunning) return;
        try { _renderer.Render(new[] { _cr, _cg, _cb }); }
        catch (Exception ex) { _logger.LogError($"Render: {ex.Message}"); }
    }

    private void UpdateUI(object? sender, EventArgs e)
    {
        if (_runtime == null) return;
        var color = _runtime.Lighting.CurrentColor;

        RgbHexText.Text = color.ToHexString();
        var brush = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B));
        ColorSwatch.Background = brush;
        SyncBox.BorderBrush = brush;

        double brightness = (color.R * 299 + color.G * 587 + color.B * 114) / 1000.0;
        SyncBoxLabel.Foreground = brightness > 128 ? new SolidColorBrush(Colors.Black) : new SolidColorBrush(Colors.White);

        StatusText.Text = _runtime.IsRunning ? "CONNECTED" : "DISCONNECTED";
        StatusText.Foreground = _runtime.IsRunning ? new SolidColorBrush(Color.FromRgb(76, 175, 80)) : new SolidColorBrush(Color.FromRgb(244, 67, 54));
    }

    private async void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _logger.LogInfo("Closing...");
        _uiTimer.Stop(); _renderTimer.Stop();
        if (_jsonRpc != null) await _jsonRpc.StopAsync();
        if (_runtime != null) await _runtime.StopAsync();
        _logger.Dispose();
    }
}
