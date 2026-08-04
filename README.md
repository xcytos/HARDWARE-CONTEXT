# RGB Keyboard → Desktop UI Synchronization

A Windows desktop application that synchronizes the UI with your keyboard's RGB lighting.

## Target Hardware

- ASUS TUF Gaming F15 FX506HE
- Single Zone RGB Keyboard
- Windows 11

## Features

- Real-time RGB color synchronization
- Effect detection (Static, Breathing, ColorCycle, Strobing)
- Color simulation for dynamic effects
- Sub-millisecond polling latency
- Automatic provider fallback

## Prerequisites

1. **.NET 8.0 SDK** - [Download](https://dotnet.microsoft.com/download/dotnet/8.0)
2. **OpenRGB** - [Download](https://openrgb.org)
   - Open OpenRGB
   - Go to **Settings → SDK Server**
   - Enable **Start SDK Server on application launch**
   - Ensure server is running on `localhost:6742`

## Installation

```bash
# Clone the repository
git clone <repository-url>
cd rgb-sync

# Build the application
dotnet build

# Run the application
dotnet run
```

## Usage

1. Start OpenRGB with SDK server enabled
2. Run the RGB Sync application
3. The SYNC BOX border will automatically match your keyboard's RGB color

### Supported Effects

| Effect | Behavior |
|--------|----------|
| **Static** | SYNC BOX shows exact keyboard color |
| **Breathing** | SYNC BOX simulates breathing effect |
| **Color Cycle** | SYNC BOX cycles through hue wheel |
| **Strobing** | SYNC BOX flashes on/off |

### Changing Effects

Use OpenRGB to change your keyboard's lighting mode:
- Open OpenRGB
- Select your keyboard device
- Choose a mode (Static, Breathing, Color Cycle, Strobing)
- The UI will automatically detect and display the effect

## Architecture

```
Application
    │
    ├── UI (WPF)
    │       └── SYNC BOX with dynamic border
    │
    ├── Theme Engine
    │       └── RGB → UI theme conversion
    │
    ├── RGB Manager
    │       ├── OpenRGB Provider (TCP localhost:6742)
    │       └── Mock Provider (fallback)
    │
    ├── Effect Simulator
    │       └── Color simulation for dynamic effects
    │
    └── Logger
            └── File logging to Logs/
```

## Project Structure

```
rgb-sync/
├── App.xaml / App.xaml.cs         # Application entry point
├── MainWindow.xaml / .xaml.cs     # Main UI window
├── Effects/
│   └── EffectDetector.cs          # Effect detection & simulation
├── Logger/
│   └── FileLogger.cs              # File logging system
├── RGB/
│   ├── RgbManager.cs              # Provider coordination
│   └── Providers/
│       ├── OpenRGB/
│       │   └── OpenRgbProvider.cs # OpenRGB TCP client
│       └── Mock/
│           └── MockProvider.cs    # Mock provider for testing
├── State/
│   └── RgbState.cs                # Single source of truth
├── Theme/
│   └── ThemeEngine.cs             # RGB to UI theme
└── Types/
    └── RgbColor.cs                # RGB color struct
```

## Configuration

### Polling Interval

Default: 100ms

To change, edit `MainWindow.xaml.cs`:
```csharp
_manager.StartPolling(100); // Change to desired interval (ms)
```

### UI Update Interval

Default: 30ms

To change, edit `MainWindow.xaml.cs`:
```csharp
_uiUpdateTimer = new DispatcherTimer
{
    Interval = TimeSpan.FromMilliseconds(30) // Change to desired interval
};
```

## Troubleshooting

### "DISCONNECTED" Status

1. Ensure OpenRGB is running
2. Check SDK Server is enabled in OpenRGB settings
3. Verify port 6742 is not blocked

### No Color Changes

1. Verify keyboard is detected in OpenRGB
2. Check that keyboard supports RGB control
3. Try setting a static color first

### Effect Not Detected

1. Ensure you're using a supported effect (Static, Breathing, Color Cycle, Strobing)
2. Some effects may take 1-2 seconds to detect

## Known Limitations

- OpenRGB must be running for hardware control
- Color buffer doesn't update for hardware-driven effects (uses ActiveMode detection)
- Single zone RGB only (no per-key control)
- Requires OpenRGB SDK server enabled

## License

MIT
