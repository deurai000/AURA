# AURA

![Version](https://img.shields.io/badge/version-0.4.0-blue)
![Platform](https://img.shields.io/badge/platform-Windows-blue)
![Framework](https://img.shields.io/badge/.NET-10-purple)
![Language](https://img.shields.io/badge/language-C%23-green)
![Status](https://img.shields.io/badge/status-Development-orange)

AURA is a lightweight, macOS-inspired desktop customization
application for Windows, built using C#, WPF and native Windows APIs.

## Features

### Floating Dock

- Floating desktop application dock
- Application launching
- Native Windows application icons
- Custom themed icons
- Hover magnification
- Application pinning and unpinning
- Drag-and-drop rearrangement
- Persistent dock configuration
- Default dock restoration

### Desktop Menu Bar

- Independent top menu bar
- Active application detection
- Friendly application names
- Date and time display
- AURA application menu
- Dock visibility controls
- Native Windows AppBar integration
- Reserved desktop work area
- DPI-aware menu bar positioning

### System Indicators

- Battery percentage
- Charging and external power status
- Low battery warning
- Network availability
- System volume
- Mute status
- Default audio output device

### Control Center

- System volume adjustment
- Mute and unmute controls
- Battery status overview
- Network status overview
- Bluetooth settings shortcut
- Focus settings shortcut
- Display settings shortcut
- Windows Settings shortcut
- Task Manager shortcut
- Workstation locking

### Performance

- Native WPF interface
- Event-driven foreground application detection
- Event-driven network and audio updates
- Cached application icons
- Periodic clock and battery refresh
- Coalesced system notifications
- Explicit resource cleanup
- No Electron or browser-based runtime

## Development Preview

Version 0.5.0 is under development.

### Smart Application Discovery

- Asynchronous Start Menu application discovery
- Current-user and system-wide application detection
- Shared application catalog
- Basic application search and ranking
- Windows shortcut resolution
- Executable target identification
- Native application icon extraction
- In-memory application icon caching
- Native icon resource cleanup
- Original vector icon library
- Automatic executable-based icon mapping
- Application name-based icon mapping
- Native icon fallback
- Cached scalable themed icons
- Dock integration with the new icon engine
- Automatic third-party icon styling
- Application-specific gradient backgrounds
- Consistent rounded-square icon shapes
- Native application logo preservation
- Bounded styled icon cache
- Offline icon generation

### Planned Features

- Microsoft Store application discovery
- Automatic macOS-inspired icon theming
- Running application detection
- Spotlight Search
- Persistent icon caching

### Running Application Detection

- Native Windows window enumeration
- Visible desktop application detection
- Executable-based application grouping
- Event-driven window monitoring
- Debounced application refresh notifications

### Icon Pack Support (Planned)

- User-imported macOS icon packs
- Automatic application-to-icon mapping
- Original AURA icon fallback
- Local icon storage without external API requirements

### Smart Dock

- Automatic running application detection
- Temporary dock entries for running applications
- Persistent pinned applications
- Background application enumeration
- Automatic removal of closed temporary applications
- Running application state tracking
- Visual running application indicators
- Existing window activation
- Temporary application pinning
- Dynamic application context menus
- Pinned-only dock rearrangement
- Browser executable matching

### Spotlight Search

- Native floating application search interface
- Global Alt + Space shortcut
- Event-driven native hotkey registration
- Automatic shortcut cleanup on exit
- Automatic installed application discovery
- Instant application name filtering
- Windows Search index integration
- File and folder search
- Direct document and folder launching
- Debounced asynchronous search
- Cancellation of outdated search requests
- No independent background disk indexing
- Keyboard navigation
- Application icon integration
- Launch applications directly from search
- Reusable in-memory application catalog


### Spotlight Calculator and Commands

- Built-in mathematical expression calculator
- Arithmetic, percentages and mathematical functions
- Copy calculation results to clipboard
- Predefined Windows system commands
- Quick access to system settings and folders
- Confirmation before shutdown or restart
- No arbitrary command execution

### v0.5.0 Performance Results

Measured during a 60-second performance session:

- Average CPU usage: 0.116%
- Peak CPU usage: 2.903%
- Average working memory: 113.16 MB
- Peak working memory: 128.25 MB
- Average private memory: 91.49 MB

Further memory optimization is planned for v0.8.0.

## Installation

Download the latest available build from:

https://github.com/incogniting/AURA/releases

1. Download the Windows x64 portable ZIP.
2. Extract the archive.
3. Open AURA.exe.

The self-contained release does not require users to install
Visual Studio, the .NET SDK or development tools.

## System Requirements

- Windows 11 x64 is the primary target.
- Other Windows versions require compatibility testing.
- Administrator privileges are not normally required.

## Technology Stack

| Technology | Purpose |
|------------|---------|
| C# | Application logic |
| .NET 10 | Application runtime |
| WPF | Native desktop interface |
| Win32 API | Windows integration |
| Windows Shell API | AppBar and application icons |
| NAudio | Windows Core Audio integration |
| JSON | Persistent configuration |
| PowerShell | Development and performance tools |
| GitHub | Version control and distribution |

## Project Structure

    AURA/
    ├── src/
    │   └── Aura.Desktop/
    │       ├── Assets/
    │       ├── Dock/
    │       ├── MenuBar/
    │       │   ├── Controls/
    │       │   ├── Models/
    │       │   └── Services/
    │       ├── Models/
    │       ├── Native/
    │       ├── Services/
    │       ├── Settings/
    │       ├── App.xaml
    │       └── MainWindow.xaml
    ├── scripts/
    ├── README.md
    ├── CHANGELOG.md
    └── AURA.slnx

## Build From Source

Install the .NET 10 SDK and run:

    git clone https://github.com/incogniting/AURA.git
    cd AURA
    dotnet restore
    dotnet build -c Release
    dotnet run --project src/Aura.Desktop -c Release

## Create a Portable Build

    dotnet publish src/Aura.Desktop/Aura.Desktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/win-x64

## Configuration

Dock configuration is stored locally at:

    %LOCALAPPDATA%\AURA\dock.json

## Performance Testing

Start AURA using a Release build and run:

    powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Measure-AuraPerformance.ps1 -Duration 60

The script measures CPU usage, working-set memory,
private memory and process handle counts.

Performance varies according to hardware and system configuration.

## Roadmap

| Version | Milestone |
|---------|-----------|
| v0.1.0 | Core foundation |
| v0.2.0 | Native icons and dynamic dock |
| v0.3.0 | Customizable dock |
| v0.4.0 | Menu bar and Control Center |
| v0.5.0 | Application discovery, icon theming and Spotlight Search |
| v0.6.0 | Multi-monitor support and auto-hide |
| v0.7.0 | Themes and settings |
| v0.8.0 | Performance optimization |
| v0.9.0 | Installer and automated releases |
| v1.0.0 | Stable public release |

## Known Limitations

- Primary monitor integration only.
- Network availability does not guarantee internet access.
- Wi-Fi signal strength is not displayed.
- Bluetooth, Focus and Display controls open Windows settings.
- Automatic audio output device switching is limited.
- Explorer restart recovery is not implemented.
- Full-screen application compatibility requires further testing.
- Application discovery is incomplete.
- Themed icons remain under development.
- Published executables may trigger Windows SmartScreen.
- Performance and compatibility testing are ongoing.

## Contributing

Bug reports, feature requests and contributions are welcome.

## Developer

Samir Rai

## Disclaimer

AURA is an independent Windows customization project.
It is not affiliated with Apple or Microsoft.












