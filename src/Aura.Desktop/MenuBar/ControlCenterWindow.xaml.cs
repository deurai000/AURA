using System;
using System.Runtime.InteropServices;
using System.Windows;
using Aura.Desktop.Services;
using Aura.Desktop.MenuBar.Services;

namespace Aura.Desktop.MenuBar;

public partial class ControlCenterWindow : Window
{
    private readonly AudioService? _audio;
    private bool _updating;
    private bool _closed;

    [DllImport("user32.dll")]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool LockWorkStation();

    public ControlCenterWindow(AudioService? audio)
    {
        InitializeComponent();

        _audio = audio;

        if (_audio is not null)
            _audio.AudioChanged += AudioChanged;

        RefreshStatus();
    }

    public void RefreshStatus()
    {
        var network = NetworkService.Read();

        NetworkText.Text = !network.IsConnected
            ? "Disconnected"
            : network.HasWifi
                ? "Wi-Fi connected"
                : network.HasEthernet
                    ? "Ethernet connected"
                    : "Connected";

        var battery = BatteryService.Read();

        BatteryPanel.Visibility = battery.HasBattery
            ? Visibility.Visible
            : Visibility.Collapsed;

        if (battery.HasBattery)
        {
            BatteryLevel.Value = battery.Percentage ?? 0;

            string percentage = battery.Percentage is int p
                ? $"{p}%"
                : "Unknown";

            string status = battery.IsPluggedIn
                ? battery.Percentage == 100
                    ? "Fully charged - plugged in"
                    : battery.IsCharging
                        ? "Charging"
                        : "Connected to power"
                : "Running on battery";

            BatteryText.Text = $"{percentage} - {status}";
        }

        RefreshAudio();
    }

    private void RefreshAudio()
    {
        if (_closed)
            return;

        _updating = true;

        try
        {
            bool available = _audio?.IsAvailable == true;

            VolumeSlider.IsEnabled = available;
            MuteButton.IsEnabled = available;

            if (!available)
            {
                VolumeText.Text = "Unavailable";
                DeviceText.Text = "No audio device";
                return;
            }

            VolumeSlider.Value = _audio!.Volume;

            VolumeText.Text = _audio.IsMuted
                ? "Muted"
                : $"{_audio.Volume}%";

            MuteButton.Content = _audio.IsMuted
                ? "Unmute"
                : "Mute";

            DeviceText.Text = _audio.DeviceName;
        }
        catch
        {
            VolumeText.Text = "Unavailable";
            VolumeSlider.IsEnabled = false;
            MuteButton.IsEnabled = false;
        }
        finally
        {
            _updating = false;
        }
    }

    private void AudioChanged()
    {
        if (!_closed)
            Dispatcher.InvokeAsync(RefreshAudio);
    }

    private void VolumeChanged(
        object sender,
        RoutedPropertyChangedEventArgs<double> e)
    {
        if (_updating || _audio is null)
            return;

        try
        {
            _audio.SetVolume((int)e.NewValue);
        }
        catch
        {
            RefreshAudio();
        }
    }

    private void ToggleMute(
        object sender,
        RoutedEventArgs e)
    {
        try
        {
            _audio?.ToggleMute();
        }
        catch
        {
            // Audio device may have disconnected.
        }

        RefreshAudio();
    }

    private void OpenNetwork(
        object sender, RoutedEventArgs e)
        => Launch("ms-settings:network");

    private void OpenBluetooth(
        object sender, RoutedEventArgs e)
        => Launch("ms-settings:bluetooth");

    private void OpenFocus(
        object sender, RoutedEventArgs e)
        => Launch("ms-settings:quiethours");

    private void OpenDisplay(
        object sender, RoutedEventArgs e)
        => Launch("ms-settings:display");

    private void OpenSettings(
        object sender, RoutedEventArgs e)
        => Launch("ms-settings:");

    private void OpenTaskManager(
        object sender, RoutedEventArgs e)
        => Launch("taskmgr.exe");

    private void LockComputer(
        object sender, RoutedEventArgs e)
    {
        if (!LockWorkStation())
        {
            MessageBox.Show(
                "Windows could not lock the workstation.",
                "AURA");
        }
    }

    private void Launch(string target)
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

    private void Window_Deactivated(
        object? sender, EventArgs e)
    {
        Close();
    }

    protected override void OnClosed(EventArgs e)
    {
        _closed = true;

        if (_audio is not null)
            _audio.AudioChanged -= AudioChanged;

        base.OnClosed(e);
    }
}
