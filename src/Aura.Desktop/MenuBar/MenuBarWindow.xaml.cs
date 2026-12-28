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

    private readonly ForegroundApplicationService _foreground
        = new();

    public MenuBarWindow()
    {
        InitializeComponent();

        _clockTimer = new DispatcherTimer
        {
            Interval = TimeSpan.FromSeconds(1)
        };

        _clockTimer.Tick += ClockTimer_Tick;

        UpdateClock();
    }

    private void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        PositionMenuBar();

        SystemParameters.StaticPropertyChanged +=
            SystemParameters_Changed;

        _clockTimer.Start();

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
        _clockTimer.Stop();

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
}

