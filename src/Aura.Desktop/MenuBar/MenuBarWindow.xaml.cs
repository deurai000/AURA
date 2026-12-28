using Aura.Desktop.Native;
using Aura.Desktop.Spotlight;
using System.Windows.Media;
using System.Net.NetworkInformation;
using Microsoft.Win32;
using Aura.Desktop.MenuBar.Services;
using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Threading;
using Aura.Desktop.Services;

namespace Aura.Desktop.MenuBar;

public partial class MenuBarWindow : Window
{
    private readonly DispatcherTimer _clockTimer;
    private AppBarService? _appBar;

    private readonly ForegroundApplicationService _foreground
        = new();

    public MenuBarWindow()
    {
        InitializeComponent();

        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(5)
        };

        _clockTimer.Tick += ClockTimer_Tick;

        UpdateClock();
    }

    private void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        InitializeSpotlightHotkey();
        PositionMenuBar();

        _appBar = new AppBarService(this, 30);

        if (!_appBar.Register())
        {
            _appBar.Dispose();
            _appBar = null;
        }

        SystemParameters.StaticPropertyChanged +=
            SystemParameters_Changed;

        _clockTimer.Start();
        InitializeSystemIndicators();
        InitializeAudio();

        _foreground.ApplicationChanged += ForegroundChanged;

        try
        {
            _foreground.Start();
        }
        catch (System.ComponentModel.Win32Exception)
        {
            ActiveApplicationText.Text = "Desktop";
        }
    }

    private void PositionMenuBar()
    {
        if (_appBar?.IsRegistered == true)
            return;

        Left = 0;
        Top = 0;
        Width = SystemParameters.PrimaryScreenWidth;
    }

    private void SystemParameters_Changed(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        Dispatcher.InvokeAsync(PositionMenuBar);
    }

    private void ClockTimer_Tick(
        object? sender,
        EventArgs e)
    {
        UpdateClock();

        if (_indicatorsInitialized &&
            DateTime.UtcNow - _lastBatteryRefresh >=
                TimeSpan.FromSeconds(30))
        {
            UpdateBattery();
            _lastBatteryRefresh = DateTime.UtcNow;
        }
    }

    private void UpdateClock()
    {
        string value = DateTime.Now.ToString(
            "ddd MMM d   HH:mm");

        if (ClockText.Text != value)
            ClockText.Text = value;
    }

    private void OpenAuraMenu(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.ContextMenu is ContextMenu menu)
        {
            menu.PlacementTarget = button;
            menu.Placement = PlacementMode.Bottom;
            menu.IsOpen = true;
        }
    }

    private void ShowAbout(
        object sender,
        RoutedEventArgs e)
    {
        MessageBox.Show(
            "AURA v0.4.0\n" +
            "macOS-inspired Windows customization.\n\n" +
            "Developed by Samir Rai.",
            "About AURA",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
    }

    private void ShowDock(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.MainWindow?.Show();
    }

    private void HideDock(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.MainWindow?.Hide();
    }

    private void OpenSettings(
        object sender,
        RoutedEventArgs e)
    {
        LaunchSafely("ms-settings:");
    }

    private void OpenTaskManager(
        object sender,
        RoutedEventArgs e)
    {
        LaunchSafely("taskmgr.exe");
    }

    private void LaunchSafely(string target)
    {
        try
        {
            LauncherService.Launch(target);
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "AURA");
        }
    }

    private void QuitAura(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }

    protected override void OnClosed(EventArgs e)
    {
        DisposeSpotlightHotkey();
        _clockTimer.Stop();

        _appBar?.Dispose();
        _appBar = null;
        DisposeSystemIndicators();
        _controlCenter?.Close();
        DisposeAudio();

        _foreground.ApplicationChanged -= ForegroundChanged;
        _foreground.Dispose();

        _clockTimer.Tick -= ClockTimer_Tick;

        SystemParameters.StaticPropertyChanged -=
            SystemParameters_Changed;

        base.OnClosed(e);
    }

    private void ForegroundChanged(string name)
    {
        Dispatcher.InvokeAsync(() =>
        {
            ActiveApplicationText.Text = name;
        });
    }

    private bool _indicatorsInitialized;
    private int _networkUpdateQueued;
    private DateTime _lastBatteryRefresh = DateTime.MinValue;

    private void InitializeSystemIndicators()
    {
        if (_indicatorsInitialized)
            return;

        _indicatorsInitialized = true;

        SystemEvents.PowerModeChanged += PowerModeChanged;

        NetworkChange.NetworkAvailabilityChanged +=
            NetworkAvailabilityChanged;

        NetworkChange.NetworkAddressChanged +=
            NetworkAddressChanged;

        UpdateBattery();
        UpdateNetwork();
    }

    private void DisposeSystemIndicators()
    {
        _indicatorsInitialized = false;

        SystemEvents.PowerModeChanged -= PowerModeChanged;

        NetworkChange.NetworkAvailabilityChanged -=
            NetworkAvailabilityChanged;

        NetworkChange.NetworkAddressChanged -=
            NetworkAddressChanged;
    }

    private void PowerModeChanged(
        object sender,
        PowerModeChangedEventArgs e)
    {
        Dispatcher.InvokeAsync(() =>
        {
            if (_indicatorsInitialized)
                UpdateBattery();
        });
    }

    private void NetworkAvailabilityChanged(
        object? sender,
        NetworkAvailabilityEventArgs e)
    {
        QueueNetworkUpdate();
    }

    private void NetworkAddressChanged(
        object? sender,
        EventArgs e)
    {
        QueueNetworkUpdate();
    }

    private void QueueNetworkUpdate()
    {
        if (System.Threading.Interlocked.Exchange(
            ref _networkUpdateQueued, 1) != 0)
            return;

        Dispatcher.InvokeAsync(() =>
        {
            System.Threading.Interlocked.Exchange(
                ref _networkUpdateQueued, 0);

            if (_indicatorsInitialized)
                UpdateNetwork();
        });
    }

private void UpdateBattery()
    {
        var battery = BatteryService.Read();

        BatteryButton.Visibility = battery.HasBattery
            ? Visibility.Visible
            : Visibility.Collapsed;

        if (!battery.HasBattery)
            return;

        BatteryText.Text = battery.Percentage is int percent
            ? $"{percent}%"
            : "?";

        BatteryFill.Width = battery.Percentage is int level
            ? 18.0 * level / 100.0
            : 0;

        BatteryFill.Fill = battery.IsPluggedIn
            ? Brushes.LightGreen
            : battery.Percentage is int p && p <= 20
                ? Brushes.OrangeRed
                : Brushes.White;

        ChargingIcon.Visibility = battery.IsPluggedIn
            ? Visibility.Visible
            : Visibility.Collapsed;

        BatteryButton.ToolTip = battery.IsPluggedIn
            ? battery.Percentage == 100
                ? "Fully charged - connected to power"
                : battery.IsCharging
                    ? "Battery charging"
                    : "Connected to power - not charging"
            : "Running on battery";
    }

    private void UpdateNetwork()
    {
        var network = NetworkService.Read();

        NetworkIcon.Opacity =
            network.IsConnected ? 1.0 : 0.35;

        NetworkButton.ToolTip = !network.IsConnected
            ? "No network connection"
            : network.HasWifi && network.HasEthernet
                ? "Wi-Fi and Ethernet available"
                : network.HasWifi
                    ? "Wi-Fi connected"
                    : network.HasEthernet
                        ? "Ethernet available"
                        : "Network available";
    }

    private void OpenNetworkSettings(
        object sender,
        RoutedEventArgs e)
    {
        LaunchSafely("ms-settings:network");
    }

    private void OpenBatterySettings(
        object sender,
        RoutedEventArgs e)
    {
        LaunchSafely("ms-settings:powersleep");
    }

    private AudioService? _audio;
    private bool _updatingAudio;
    private int _audioUpdateQueued;

    private void InitializeAudio()
    {
        try
        {
            _audio = new AudioService();

            _audio.AudioChanged += AudioChanged;

            _audio.Connect();

            UpdateAudio();
        }
        catch
        {
            VolumeButton.IsEnabled = false;
        }
    }

    private void DisposeAudio()
    {
        if (_audio is null)
            return;

        _audio.AudioChanged -= AudioChanged;
        _audio.Dispose();
        _audio = null;
    }

    private void AudioChanged()
    {
        if (System.Threading.Interlocked.Exchange(
            ref _audioUpdateQueued, 1) != 0)
            return;

        Dispatcher.InvokeAsync(() =>
        {
            System.Threading.Interlocked.Exchange(
                ref _audioUpdateQueued, 0);

            if (_audio is not null)
                UpdateAudio();
        });
    }

private void UpdateAudio()
    {
        if (_audio is null)
            return;

        try
        {
            _updatingAudio = true;

            int volume = _audio.Volume;
            bool muted = _audio.IsMuted;

            VolumeSlider.IsEnabled = _audio.IsAvailable;
            MuteButton.IsEnabled = _audio.IsAvailable;

            VolumeSlider.Value = volume;

            VolumeText.Text = muted
                ? "Muted"
                : $"{volume}%";

            MuteButton.Content = muted
                ? "Unmute"
                : "Mute";

            AudioDeviceText.Text = _audio.DeviceName;

            VolumeIcon.Opacity =
                muted || volume == 0 ? 0.45 : 1.0;

            VolumeButton.ToolTip = muted
                ? "Sound muted"
                : $"Volume: {volume}%";
        }
        catch
        {
            VolumeText.Text = "Unavailable";
        }
        finally
        {
            _updatingAudio = false;
        }
    }

    private void OpenVolumePanel(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            _audio?.Connect();

            UpdateAudio();

            VolumePopup.IsOpen = true;
        }
        catch (Exception ex)
        {
            MessageBox.Show(ex.Message, "AURA");
        }
    }

    private void VolumeSlider_Changed(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updatingAudio || _audio is null)
            return;

        try
        {
            _audio.SetVolume((int)e.NewValue);
        }
        catch
        {
            UpdateAudio();
        }
    }

    private void ToggleMute(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            _audio?.ToggleMute();
            UpdateAudio();
        }
        catch
        {
            UpdateAudio();
        }
    }

    private void OpenSoundSettings(
        object sender,
        RoutedEventArgs e)
    {
        VolumePopup.IsOpen = false;

        LaunchSafely("ms-settings:sound");
    }

    private ControlCenterWindow? _controlCenter;

    private void OpenControlCenter(
        object sender,
        RoutedEventArgs e)
    {
        if (_controlCenter is not null)
        {
            _controlCenter.Close();
            return;
        }

        VolumePopup.IsOpen = false;

        try
        {
            _audio?.Connect();
            UpdateAudio();
        }
        catch
        {
            // Control Center remains usable without audio.
        }

        var panel = new ControlCenterWindow(_audio)
        {
            Owner = this,
            WindowStartupLocation = WindowStartupLocation.Manual
        };

        Rect workArea = SystemParameters.WorkArea;

        panel.Left = Math.Max(
            workArea.Left,
            workArea.Right - panel.Width - 12);

        panel.Top = Math.Max(
            workArea.Top,
            Top + ActualHeight + 8);

        panel.Closed += (_, _) =>
        {
            _controlCenter = null;
        };

        _controlCenter = panel;

        panel.Show();
        panel.Activate();
    }

    protected override void OnClosing(
        System.ComponentModel.CancelEventArgs e)
    {
        base.OnClosing(e);

        if (!e.Cancel)
        {
            _appBar?.Dispose();
            _appBar = null;
        }
    }

    private SpotlightWindow? _spotlight;

    private void OpenSpotlight(
        object sender,
        RoutedEventArgs e)
    {
        if (_spotlight is not null)
        {
            _spotlight.Activate();
            return;
        }

        var window = new SpotlightWindow
        {
            Owner = this
        };

        _spotlight = window;

        window.Closed += (_, _) =>
        {
            _spotlight = null;
        };

        window.Show();
        window.Activate();
    }

    private readonly GlobalHotkeyService
        _spotlightHotkey = new();

    private void InitializeSpotlightHotkey()
    {
        _spotlightHotkey.HotkeyPressed += ToggleSpotlight;

        if (!_spotlightHotkey.Register(this))
        {
            System.Diagnostics.Debug.WriteLine(
                "AURA: Alt+Space is unavailable.");
        }
    }

    private void ToggleSpotlight()
    {
        if (_spotlight is not null)
        {
            _spotlight.Close();
            return;
        }

        OpenSpotlight(this, new RoutedEventArgs());
    }

    private void DisposeSpotlightHotkey()
    {
        _spotlightHotkey.HotkeyPressed -= ToggleSpotlight;
        _spotlightHotkey.Dispose();
    }
}













