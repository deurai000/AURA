using Aura.Desktop.Applications.Services;
using System.Windows.Media;
using System.Windows.Input;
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
        InitializeSmartDock();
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
        if (sender is not Button button ||
            button.DataContext is not DockItem item)
            return;

        ExecuteSafely(() =>
        {
            if (item.IsRunning &&
                item.WindowHandle != IntPtr.Zero)
            {
                WindowActivationService.Activate(
                    item.WindowHandle);

                RefreshRunningApplications();
                return;
            }

            LauncherService.Launch(item.Target);
        });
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
        DisposeSmartDock();
        SystemParameters.StaticPropertyChanged -=
            SystemParameters_Changed;

        base.OnClosed(e);
    }

    private Point _dragStart;
    private DockItem? _draggedItem;
    private bool _dragInProgress;

    private void DockItem_MouseDown(
        object sender,
        MouseButtonEventArgs e)
    {
        _dragStart = e.GetPosition(this);

        _draggedItem =
            (sender as Button)?.DataContext as DockItem;
    }

    private void DockItem_MouseMove(
        object sender,
        MouseEventArgs e)
    {
        if (_dragInProgress ||
            _draggedItem is null || !_draggedItem.IsPinned ||
            e.LeftButton != MouseButtonState.Pressed)
            return;

        Point position = e.GetPosition(this);

        if (Math.Abs(position.X - _dragStart.X) <
                SystemParameters.MinimumHorizontalDragDistance &&
            Math.Abs(position.Y - _dragStart.Y) <
                SystemParameters.MinimumVerticalDragDistance)
            return;

        if (sender is not Button button)
            return;

        var data = new DataObject(
            "AURA.DockItem",
            _draggedItem.Id);

        _dragInProgress = true;

        try
        {
            DragDrop.DoDragDrop(
                button,
                data,
                DragDropEffects.Move);
        }
        finally
        {
            _dragInProgress = false;
            _draggedItem = null;
        }
    }

    private void DockItem_DragOver(
        object sender,
        DragEventArgs e)
    {
        e.Effects =
            e.Data.GetDataPresent("AURA.DockItem") &&
            sender is Button targetButton &&
            targetButton.DataContext is DockItem targetItem &&
            targetItem.IsPinned &&
            _draggedItem?.IsPinned == true
                ? DragDropEffects.Move
                : DragDropEffects.None;

        if (sender is Button button)
        {
            if (e.Effects == DragDropEffects.Move)
                button.Background = Brushes.DodgerBlue;
            else
                button.ClearValue(Control.BackgroundProperty);
        }

        e.Handled = true;
    }

    private void DockItem_Drop(
        object sender,
        DragEventArgs e)
    {
        if (sender is Button dropButton)
            dropButton.ClearValue(Control.BackgroundProperty);

        if (!e.Data.GetDataPresent("AURA.DockItem") ||
            sender is not Button button ||
            button.DataContext is not DockItem target ||
            e.Data.GetData("AURA.DockItem") is not string sourceId)
            return;

        int oldIndex = -1;

        for (int i = 0; i < DockItems.Count; i++)
        {
            if (DockItems[i].Id == sourceId)
            {
                oldIndex = i;
                break;
            }
        }

        int newIndex = DockItems.IndexOf(target);

        if (oldIndex >= 0 && newIndex >= 0 && DockItems[oldIndex].IsPinned && target.IsPinned)
        {
            ExecuteSafely(() =>
                _dock.Move(oldIndex, newIndex));
        }

        e.Handled = true;
    }

    private void DockItem_DragLeave(
        object sender,
        DragEventArgs e)
    {
        if (sender is Button button)
            button.ClearValue(Control.BackgroundProperty);
    }

    private RunningApplicationMonitor? _runningMonitor;
    private bool _refreshingRunningApps;
    private bool _runningRefreshPending;
    private bool _smartDockClosed;

    private void InitializeSmartDock()
    {
        if (_runningMonitor is not null)
            return;

        _runningMonitor =
            new RunningApplicationMonitor(Dispatcher);

        _runningMonitor.ApplicationsChanged +=
            RefreshRunningApplications;

        _runningMonitor.Start();

        RefreshRunningApplications();
    }

    private async void RefreshRunningApplications()
    {
        if (_smartDockClosed)
            return;

        if (_refreshingRunningApps)
        {
            _runningRefreshPending = true;
            return;
        }

        _refreshingRunningApps = true;

        try
        {
            do
            {
                _runningRefreshPending = false;

                var applications =
                    await System.Threading.Tasks.Task.Run(
                        RunningApplicationService.Discover);

                if (_smartDockClosed)
                    return;

                SmartDockService.Synchronize(
                    _dock.Items,
                    applications);

            } while (_runningRefreshPending);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex);
        }
        finally
        {
            _refreshingRunningApps = false;
        }
    }

    private void DisposeSmartDock()
    {
        _smartDockClosed = true;

        if (_runningMonitor is null)
            return;

        _runningMonitor.ApplicationsChanged -=
            RefreshRunningApplications;

        _runningMonitor.Dispose();
        _runningMonitor = null;
    }

    private void PinRunningApplication(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not MenuItem menu ||
            menu.Parent is not ContextMenu context ||
            context.PlacementTarget is not Button button ||
            button.DataContext is not DockItem item)
            return;

        ExecuteSafely(() =>
        {
            _dock.Pin(
                item.Name,
                item.Target,
                item.IconPath);
        });
    }

    private void DockContextMenu_Opened(
        object sender,
        RoutedEventArgs e)
    {
        if (sender is not ContextMenu menu ||
            menu.PlacementTarget is not Button button ||
            button.DataContext is not DockItem item)
            return;

        foreach (var entry in menu.Items)
        {
            if (entry is not MenuItem option)
                continue;

            if (option.Tag is string action)
            {
                option.Visibility = action switch
                {
                    "pin" => item.IsPinned
                        ? Visibility.Collapsed
                        : Visibility.Visible,

                    "unpin" => item.IsPinned
                        ? Visibility.Visible
                        : Visibility.Collapsed,

                    _ => Visibility.Visible
                };
            }
        }
    }
}






