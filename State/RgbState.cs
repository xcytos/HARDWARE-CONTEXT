using RGBSync.Types;
using RGBSync.Effects;

namespace RGBSync.State;

public class RgbState
{
    private RgbColor _currentColor;
    private DateTime _lastUpdated;
    private string _providerName;
    private string _deviceName;
    private bool _isConnected;
    private KeyboardEffect _currentEffect;

    public event Action<RgbColor>? ColorChanged;
    public event Action<KeyboardEffect>? EffectChanged;

    public RgbColor CurrentColor
    {
        get => _currentColor;
        set
        {
            _currentColor = value;
            _lastUpdated = DateTime.Now;
            ColorChanged?.Invoke(_currentColor);
        }
    }

    public DateTime LastUpdated => _lastUpdated;

    public string ProviderName
    {
        get => _providerName;
        set => _providerName = value;
    }

    public string DeviceName
    {
        get => _deviceName;
        set => _deviceName = value;
    }

    public bool IsConnected
    {
        get => _isConnected;
        set => _isConnected = value;
    }

    public KeyboardEffect CurrentEffect
    {
        get => _currentEffect;
        set
        {
            if (_currentEffect != value)
            {
                _currentEffect = value;
                EffectChanged?.Invoke(_currentEffect);
            }
        }
    }

    public RgbState()
    {
        _currentColor = new RgbColor(0, 0, 0);
        _lastUpdated = DateTime.MinValue;
        _providerName = "None";
        _deviceName = "None";
        _isConnected = false;
        _currentEffect = KeyboardEffect.Static;
    }

    public void Update(RgbColor color, string provider, string device, bool connected)
    {
        ProviderName = provider;
        DeviceName = device;
        IsConnected = connected;
        CurrentColor = color;
    }

    public void UpdateEffect(KeyboardEffect effect)
    {
        CurrentEffect = effect;
    }
}
