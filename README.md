# AURA

A lightweight, macOS-inspired desktop customization application for Windows.

![Version](https://img.shields.io/badge/version-0.3.0-blue)
![Platform](https://img.shields.io/badge/platform-Windows-0078D4)
![Framework](https://img.shields.io/badge/.NET-10-512BD4)
![Language](https://img.shields.io/badge/language-C%23-239120)
![Status](https://img.shields.io/badge/status-In%20Development-orange)

## Overview

AURA brings a customizable floating dock and macOS-inspired
desktop controls to Windows using native desktop technologies.

The project prioritizes responsiveness, low resource usage,
local configuration and straightforward installation.

## Features

### Floating Dock

- Rounded, translucent dock interface
- Native Windows application launching
- macOS-inspired application icons
- Native icon fallback
- Smooth icon hover magnification
- Automatic dock positioning
- Horizontal scrolling for additional applications

### Application Management

- Pin custom executable applications
- Unpin applications through context menus
- Drag-and-drop application rearrangement
- Duplicate application prevention
- Installed application discovery
- Default browser detection
- Restore default dock configuration

### Persistent Configuration

- Automatically saves pinned applications
- Preserves application arrangement between sessions
- Stores configuration locally using JSON
- Requires no account or cloud service

### Performance

- Native C# and WPF implementation
- Event-driven application architecture
- Cached application icons
- Coalesced network and audio updates
- Reduced clock timer frequency
- Explicit application shutdown
- CPU and memory measurement script
- No Electron or embedded browser engine
- Event-driven updates where supported, with periodic clock and battery refresh
- Single-instance protection


## Development Preview

Version 0.4.0 is currently under development.

### Desktop Menu Bar

- Independent floating top menu bar
- Native Windows AppBar integration
- Reserved screen space for the menu bar
- DPI-aware menu bar positioning
- Automatic work area restoration on exit
- Overlay fallback when AppBar registration fails
- Event-driven active application detection
- Friendly application names
- Battery percentage, charging and external power status
- Low battery indication
- Automatic battery indicator hiding on desktop PCs
- Network availability indication
- Windows Core Audio integration
- System volume indicator
- Interactive volume adjustment
- Mute and unmute controls
- Default audio output device information
- Windows Sound Settings shortcut
- Integrated Control Center panel
- Shared system volume and mute controls
- Battery and network status overview
- Bluetooth, Focus and Display settings shortcuts
- Windows Settings and Task Manager shortcuts
- Workstation locking
- Automatic Control Center dismissal
- Battery and network settings shortcuts
- Event-driven system status updates
- Native Windows foreground event integration
- AURA application menu
- Local date and time
- Show and hide dock controls
- Windows Settings shortcut
- Task Manager shortcut

Remaining work includes compatibility, performance and reliability testing.

## Installation

When a Windows executable is available for a release:

1. Open the GitHub Releases page.
2. Download the Windows x64 executable or portable package.
3. Extract the package if necessary.
4. Run AURA.exe.

[GitHub Releases](https://github.com/deurai000/AURA/releases)

Self-contained release builds include the required .NET runtime.
The .NET SDK and Visual Studio Code are not required for end users.

## Usage

| Action | Control |
| --- | --- |
| Launch application | Left-click an icon |
| Pin application | Click the + button |
| Unpin application | Right-click an icon |
| Rearrange applications | Drag an icon |
| Restore defaults | Right-click the options button |
| Close AURA | Click the close button |

## System Requirements

- Windows x64
- Windows version supported by .NET 10
- Standard desktop environment

Windows 11 is the primary development target.
Other Windows versions require compatibility testing.

## Technology Stack

| Technology | Purpose |
| --- | --- |
| C# | Application logic |
| .NET 10 | Application runtime |
| WPF | Native desktop interface |
| Win32 API | Windows integration |
| JSON | Persistent configuration |
| NAudio | Windows Core Audio integration |
| GitHub | Version control and distribution |

## Project Structure

    AURA/
    |-- src/
    |   `-- Aura.Desktop/
    |       |-- Assets/
    |       |   `-- Icons/
    |       |       `-- macOS/
    |       |-- Dock/
    |       |-- Models/
    |       |-- Native/
    |       |-- Services/
    |       |-- Settings/
    |       |-- App.xaml
    |       |-- App.xaml.cs
    |       |-- MainWindow.xaml
    |       |-- MainWindow.xaml.cs
    |       `-- Aura.Desktop.csproj
    |-- AURA.slnx
    |-- .gitignore
    `-- README.md

## Build From Source

Requirements:

- .NET 10 SDK
- Git
- Windows

Clone the repository:

    git clone https://github.com/deurai000/AURA.git
    cd AURA

Build:

    dotnet restore
    dotnet build -c Release

Run:

    dotnet run --project src/Aura.Desktop -c Release

## Create a Portable Build

    dotnet publish src/Aura.Desktop/Aura.Desktop.csproj -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -o dist/win-x64

The published application is available in dist/win-x64.

## Configuration

AURA stores its dock configuration at:

    %LOCALAPPDATA%\AURA\dock.json

Configuration is stored locally and is not uploaded to a server.

## Development Roadmap

| Version | Milestone |
| --- | --- |
| v0.1.0 | Core foundation and floating dock |
| v0.2.0 | Native icons and dynamic dock |
| v0.3.0 | Customizable dock and persistent configuration |
| v0.4.0 | Desktop menu bar and system indicators |
| v0.5.0 | Spotlight-inspired search |
| v0.6.0 | Multi-monitor support and auto-hide |
| v0.7.0 | Themes and advanced settings |
| v0.8.0 | Performance and reliability optimization |
| v0.9.0 | Installer and automated release builds |
| v1.0.0 | Stable public release |


## Performance Testing

AURA includes a PowerShell performance measurement script.

Start AURA using a Release build, then run:

    powershell.exe -NoProfile -ExecutionPolicy Bypass -File scripts/Measure-AuraPerformance.ps1 -Duration 60

The script measures CPU usage, working-set memory,
private memory and process handle counts.

Performance results depend on the Windows version,
hardware, display configuration and active features.

## Known Limitations

- Dock positioning currently targets the primary monitor.
- Custom application selection supports executable files.
- Application discovery does not cover every installed application.
- The dock uses transparency rather than native background blur.
- Icon magnification currently affects individual icons.
- Custom icons are original macOS-inspired placeholders.
- Performance and Windows compatibility require further testing.
- Unsigned executables may trigger Windows SmartScreen warnings.

## Contributing

Bug reports, feature requests and contributions are welcome
through GitHub Issues and Pull Requests.

## Developer

Samir Rai

[GitHub](https://github.com/deurai000)

## Disclaimer

AURA is an independent Windows desktop customization project.
It is not affiliated with, endorsed by or developed by Apple
or Microsoft.








