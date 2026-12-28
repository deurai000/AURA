using System;
using System.Runtime.InteropServices;
using System.Windows.Threading;

namespace Aura.Desktop.Applications.Services;

public sealed class RunningApplicationMonitor : IDisposable
{
    private const uint EVENT_OBJECT_CREATE = 0x8000;
    private const uint EVENT_OBJECT_HIDE = 0x8003;

    private const uint WINEVENT_OUTOFCONTEXT = 0;
    private const uint WINEVENT_SKIPOWNPROCESS = 2;

    private readonly Dispatcher _dispatcher;
    private readonly DispatcherTimer _debounce;
    private readonly WinEventDelegate _callback;

    private IntPtr _hook;
    private bool _disposed;

    public event Action? ApplicationsChanged;

    private delegate void WinEventDelegate(
        IntPtr hook,
        uint eventType,
        IntPtr hwnd,
        int objectId,
        int childId,
        uint thread,
        uint time);

    [DllImport("user32.dll")]
    private static extern IntPtr SetWinEventHook(
        uint eventMin,
        uint eventMax,
        IntPtr module,
        WinEventDelegate callback,
        uint processId,
        uint threadId,
        uint flags);

    [DllImport("user32.dll")]
    private static extern bool UnhookWinEvent(
        IntPtr hook);

    public RunningApplicationMonitor(Dispatcher dispatcher)
    {
        _dispatcher = dispatcher;
        _callback = OnWindowEvent;

        _debounce = new DispatcherTimer(
            DispatcherPriority.Background,
            dispatcher)
        {
            Interval = TimeSpan.FromMilliseconds(500)
        };

        _debounce.Tick += OnDebounce;
    }

    public bool Start()
    {
        _dispatcher.VerifyAccess();

        if (_disposed)
            throw new ObjectDisposedException(
                nameof(RunningApplicationMonitor));

        if (_hook != IntPtr.Zero)
            return true;

        _hook = SetWinEventHook(
            EVENT_OBJECT_CREATE,
            EVENT_OBJECT_HIDE,
            IntPtr.Zero,
            _callback,
            0,
            0,
            WINEVENT_OUTOFCONTEXT |
            WINEVENT_SKIPOWNPROCESS);

        return _hook != IntPtr.Zero;
    }

    private void OnWindowEvent(
        IntPtr hook,
        uint eventType,
        IntPtr hwnd,
        int objectId,
        int childId,
        uint thread,
        uint time)
    {
        if (_disposed ||
            hwnd == IntPtr.Zero ||
            objectId != 0 ||
            childId != 0)
            return;

        _dispatcher.InvokeAsync(() =>
        {
            if (_disposed)
                return;

            _debounce.Stop();
            _debounce.Start();
        });
    }

    private void OnDebounce(
        object? sender, EventArgs e)
    {
        _debounce.Stop();

        if (!_disposed)
            ApplicationsChanged?.Invoke();
    }

    public void Dispose()
    {
        _dispatcher.VerifyAccess();

        if (_disposed)
            return;

        _disposed = true;

        _debounce.Stop();
        _debounce.Tick -= OnDebounce;

        if (_hook != IntPtr.Zero)
        {
            UnhookWinEvent(_hook);
            _hook = IntPtr.Zero;
        }
    }
}
