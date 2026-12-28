
using System;
using System.Collections.ObjectModel;
using System.IO;
using System.Windows;
using System.Windows.Controls;
using Aura.Desktop.Models;
using Aura.Desktop.Services;

namespace Aura.Desktop;

public partial class MainWindow : Window
{
    public ObservableCollection<DockItem> DockItems { get; }
        = new();

    public MainWindow()
    {
        InitializeComponent();
        LoadDockItems();
        DataContext = this;
    }

    private void LoadDockItems()
    {
        string windows = Environment.GetFolderPath(
            Environment.SpecialFolder.Windows);

        string system = Environment.SystemDirectory;

        AddDockItem(
            "File Explorer",
            Path.Combine(windows, "explorer.exe"));

        AddDockItem(
            "Command Prompt",
            Path.Combine(system, "cmd.exe"));

        AddDockItem(
            "Notepad",
            Path.Combine(system, "notepad.exe"));

        AddDockItem(
            "Calculator",
            Path.Combine(system, "calc.exe"));

        AddDockItem(
            "Task Manager",
            Path.Combine(system, "Taskmgr.exe"));

        AddDockItem(
            "Control Panel",
            Path.Combine(system, "control.exe"));

        AddDockItem(
            "Settings",
            "ms-settings:");

        AddDockItem(
            "Browser",
            "https://www.google.com");
    }

    private void AddDockItem(string name, string target)
    {
        DockItems.Add(new DockItem
        {
            Name = name,
            Target = target,
            Icon = IconService.GetIcon(target)
        });
    }


    private void Window_Loaded(
        object sender,
        RoutedEventArgs e)
    {
        PositionDock();

        SystemParameters.StaticPropertyChanged +=
            SystemParameters_Changed;
    }

    private void PositionDock()
    {
        Rect workArea = SystemParameters.WorkArea;

        MaxWidth = Math.Max(1, workArea.Width - 24);

        Left = workArea.Left +
               Math.Max(0, (workArea.Width - ActualWidth) / 2);

        Top = Math.Max(
            workArea.Top,
            workArea.Bottom - ActualHeight - 12);
    }

    private void SystemParameters_Changed(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        Dispatcher.InvokeAsync(PositionDock);
    }

    protected override void OnClosed(EventArgs e)
    {
        SystemParameters.StaticPropertyChanged -=
            SystemParameters_Changed;

        base.OnClosed(e);
    }


    private void LaunchApp(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not Button button ||
            button.Tag is not string target)
            return;

        try
        {
            LauncherService.Launch(target);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                ex.Message,
                "AURA",
                MessageBoxButton.OK,
                MessageBoxImage.Error);
        }
    }

    private void ExitApp(
        object sender,
        RoutedEventArgs e)
    {
        Application.Current.Shutdown();
    }
}
