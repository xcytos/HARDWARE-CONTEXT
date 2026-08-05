using HardwareContext.Runtime.Effects;

namespace HardwareContext.Runtime.Theme;

public class ThemeMapper
{
    private readonly Dictionary<string, Action<LightingFrame>> _elements = new();

    public void Map(string elementKey, string colorKey, Action<byte, byte, byte> apply)
    {
        _elements[elementKey] = frame =>
        {
            var (r, g, b) = colorKey == "primary" ? (frame.R, frame.G, frame.B)
                         : colorKey == "secondary" ? (frame.Sr, frame.Sg, frame.Sb) : (frame.R, frame.G, frame.B);
            apply(r, g, b);
        };
    }

    public void Apply(LightingFrame frame)
    {
        foreach (var element in _elements.Values)
            element(frame);
    }
}
