using System.Windows.Media;
using RGBSync.State;
using RGBSync.Types;

namespace RGBSync.Theme;

public class ThemeEngine
{
    private readonly RgbState _state;

    public ThemeEngine(RgbState state)
    {
        _state = state;
        _state.ColorChanged += OnColorChanged;
    }

    public event Action<ThemeColors>? ThemeChanged;

    public ThemeColors CurrentTheme { get; private set; } = new();

    private void OnColorChanged(RgbColor color)
    {
        CurrentTheme = GenerateTheme(color);
        ThemeChanged?.Invoke(CurrentTheme);
    }

    public ThemeColors GenerateTheme(RgbColor color)
    {
        return new ThemeColors
        {
            BorderColor = new SolidColorBrush(Color.FromRgb(color.R, color.G, color.B)),
            BackgroundAccent = new SolidColorBrush(Color.FromRgb(
                (byte)(color.R * 0.2),
                (byte)(color.G * 0.2),
                (byte)(color.B * 0.2))),
            TextAccent = new SolidColorBrush(IsLightColor(color) ? Colors.Black : Colors.White),
            RawColor = color
        };
    }

    private bool IsLightColor(RgbColor color)
    {
        // Calculate perceived brightness
        double brightness = (color.R * 299 + color.G * 587 + color.B * 114) / 1000.0;
        return brightness > 128;
    }
}

public class ThemeColors
{
    public SolidColorBrush BorderColor { get; set; } = new(Colors.White);
    public SolidColorBrush BackgroundAccent { get; set; } = new(Colors.DarkGray);
    public SolidColorBrush TextAccent { get; set; } = new(Colors.White);
    public RgbColor RawColor { get; set; }
}
