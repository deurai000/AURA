using System.Threading;
using System.Windows;
using Aura.Desktop.MenuBar;

namespace Aura.Desktop;

public partial class App : Application
{
    private Mutex? _mutex;
    private bool _ownsMutex;
    private MenuBarWindow? _menuBar;

    protected override void OnStartup(
        StartupEventArgs e)
    {
        _mutex = new Mutex(
            true,
            @"Local\AURA.Desktop.SingleInstance",
            out _ownsMutex);

        if (!_ownsMutex)
        {
            Shutdown();
            return;
        }

        base.OnStartup(e);

        Dispatcher.BeginInvoke(new System.Action(() =>
        {
            if (MainWindow is null)
                return;

            MainWindow.Closed += (_, _) =>
            {
                if (!Dispatcher.HasShutdownStarted)
                    Shutdown();
            };

            _menuBar = new MenuBarWindow();
            _menuBar.Show();
        }));
    }

    protected override void OnExit(ExitEventArgs e)
    {
        if (_ownsMutex)
            _mutex?.ReleaseMutex();

        _mutex?.Dispose();

        base.OnExit(e);
    }
}

