using System;
using System.IO;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Win32;
using Aura.Desktop.Models;
using Aura.Desktop.Services;
using Aura.Desktop.Dock;

namespace Aura.Desktop;

public partial class MainWindow : Window
{
    private readonly DockManager _dock = new();

    public ObservableCollection<DockItem> DockItems
        => _dock.Items;

    public MainWindow()
    {
        InitializeComponent();

        DataContext = this;

        ExecuteSafely(_dock.Load);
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

    protected override void OnRenderSizeChanged(
        SizeChangedInfo sizeInfo)
    {
        base.OnRenderSizeChanged(sizeInfo);

        if (IsLoaded)
            PositionDock();
    }

    private void SystemParameters_Changed(
        object? sender,
        System.ComponentModel.PropertyChangedEventArgs e)
    {
        Dispatcher.InvokeAsync(PositionDock);
    }

    private void LaunchApp(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is Button button &&
            button.Tag is string target)
        {
            ExecuteSafely(() =>
                LauncherService.Launch(target));
        }
    }

    private void PinApplication(
        object sender,
        RoutedEventArgs e)
    {
        var dialog = new OpenFileDialog
        {
            Title = "Select an application",
            Filter = "Applications (*.exe)|*.exe",
            CheckFileExists = true,
            Multiselect = false
        };

        if (dialog.ShowDialog(this) != true)
            return;

        string path = dialog.FileName;

        ExecuteSafely(() =>
        {
            string name =
                Path.GetFileNameWithoutExtension(path);

            if (!_dock.Pin(name, path))
            {
                MessageBox.Show(
                    this,
                    "This application is already pinned.",
                    "AURA",
                    MessageBoxButton.OK,
                    MessageBoxImage.Information);
            }
        });
    }

    private void UnpinApplication(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not MenuItem menu ||
            menu.Parent is not ContextMenu context ||
            context.PlacementTarget is not Button button ||
            button.DataContext is not DockItem item)
            return;

        ExecuteSafely(() => _dock.Unpin(item.Id));
    }

    private void RestoreDefaults(
        object sender,
        RoutedEventArgs e)
    {
        var result = MessageBox.Show(
            this,
            "Replace your pinned applications with the default dock?",
            "Restore default dock",
            MessageBoxButton.YesNo,
            MessageBoxImage.Question);

        if (result == MessageBoxResult.Yes)
            ExecuteSafely(_dock.RestoreDefaults);
    }

    private void ExecuteSafely(Action action)
    {
        try
        {
            action();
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

    protected override void OnClosed(EventArgs e)
    {
        SystemParameters.StaticPropertyChanged -=
            SystemParameters_Changed;

        base.OnClosed(e);
    }
}
