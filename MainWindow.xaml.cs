using System.Windows;
using System.Windows.Media;
using System.Windows.Threading;
using RGBSync.State;
using RGBSync.Theme;
using RGBSync.RGB;
using RGBSync.Effects;
using RGBSync.Types;
using RGBSync.Logger;

namespace RGBSync;

public partial class MainWindow : Window
{
    private readonly RgbState _state;
    private readonly ThemeEngine _theme;
    private readonly RgbManager _manager;
    private readonly FileLogger _logger;
    private readonly DispatcherTimer _uiUpdateTimer;

    public MainWindow()
    {
        InitializeComponent();

        _logger = new FileLogger();
        _state = new RgbState();
        _theme = new ThemeEngine(_state);
        _manager = new RgbManager(_state);

        _state.ColorChanged += OnColorChanged;
        _state.EffectChanged += OnEffectChanged;

        _uiUpdateTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromMilliseconds(30)
        };
        _uiUpdateTimer.Tick += UpdateUI;
        _uiUpdateTimer.Start();

        Loaded += OnLoaded;
        Closing += OnClosing;
    }

    private void OnLoaded(object sender, RoutedEventArgs e)
    {
        _logger.LogInfo("Application starting...");

        var initialized = _manager.Initialize(useMock: false);
        if (initialized)
        {
            _logger.LogInfo($"Provider: {_state.ProviderName}, Device: {_state.DeviceName}");
            _manager.StartPolling(100);
            _logger.LogInfo("Polling started (100ms)");
        }
        else
        {
            _logger.LogError("Failed to initialize");
        }

        UpdateUI(null, EventArgs.Empty);
    }

    private void OnColorChanged(RgbColor color) { }

    private void OnEffectChanged(KeyboardEffect effect)
    {
        _logger.LogInfo($"Effect: {effect}");
    }

    private void UpdateUI(object? sender, EventArgs e)
    {
        var color = _state.CurrentColor;
        var theme = _theme.GenerateTheme(color);

        ProviderText.Text = _state.ProviderName;
        EffectText.Text = _state.CurrentEffect.ToString();

        EffectText.Foreground = _state.CurrentEffect switch
        {
            KeyboardEffect.Static => new SolidColorBrush(Color.FromRgb(76, 175, 80)),
            KeyboardEffect.Breathing => new SolidColorBrush(Color.FromRgb(156, 39, 176)),
            KeyboardEffect.ColorCycle => new SolidColorBrush(Color.FromRgb(33, 150, 243)),
            KeyboardEffect.Strobing => new SolidColorBrush(Color.FromRgb(244, 67, 54)),
            _ => new SolidColorBrush(Color.FromRgb(158, 158, 158))
        };

        RgbHexText.Text = color.ToHexString();
        ColorSwatch.Background = theme.BorderColor;
        SyncBox.BorderBrush = theme.BorderColor;
        SyncBoxLabel.Foreground = theme.TextAccent;

        StatusText.Text = _state.IsConnected ? "CONNECTED" : "DISCONNECTED";
        StatusText.Foreground = _state.IsConnected
            ? new SolidColorBrush(Color.FromRgb(76, 175, 80))
            : new SolidColorBrush(Color.FromRgb(244, 67, 54));
    }

    private void OnClosing(object? sender, System.ComponentModel.CancelEventArgs e)
    {
        _logger.LogInfo("Closing...");
        _uiUpdateTimer.Stop();
        _manager.Dispose();
        _logger.Dispose();
    }
}
