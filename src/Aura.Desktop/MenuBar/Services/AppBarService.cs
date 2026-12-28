using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Aura.Desktop.MenuBar.Services;

public sealed class AppBarService : IDisposable
{
    private const uint ABM_NEW = 0;
    private const uint ABM_REMOVE = 1;
    private const uint ABM_QUERYPOS = 2;
    private const uint ABM_SETPOS = 3;

    private const uint ABE_TOP = 1;
    private const int ABN_POSCHANGED = 1;

    private const int WM_DISPLAYCHANGE = 0x007E;
    private const int WM_DPICHANGED = 0x02E0;

    private const uint MONITOR_DEFAULTTOPRIMARY = 1;

    private const uint SWP_NOACTIVATE = 0x0010;
    private const uint SWP_NOZORDER = 0x0004;

    private readonly Window _window;
    private readonly double _height;

    private IntPtr _handle;
    private HwndSource? _source;
    private uint _callbackMessage;

    private bool _registered;
    private bool _positioning;
    private bool _updateQueued;
    private bool _disposed;

    [StructLayout(LayoutKind.Sequential)]
    private struct RECT
    {
        public int Left;
        public int Top;
        public int Right;
        public int Bottom;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct APPBARDATA
    {
        public uint cbSize;
        public IntPtr hWnd;
        public uint uCallbackMessage;
        public uint uEdge;
        public RECT rc;
        public IntPtr lParam;
    }

    [StructLayout(LayoutKind.Sequential)]
    private struct MONITORINFO
    {
        public uint cbSize;
        public RECT rcMonitor;
        public RECT rcWork;
        public uint dwFlags;
    }

    [DllImport("shell32.dll")]
    private static extern UIntPtr SHAppBarMessage(
        uint message,
        ref APPBARDATA data);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern uint RegisterWindowMessage(
        string message);

    [DllImport("user32.dll")]
    private static extern IntPtr MonitorFromWindow(
        IntPtr hwnd,
        uint flags);

    [DllImport("user32.dll", CharSet = CharSet.Auto)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetMonitorInfo(
        IntPtr monitor,
        ref MONITORINFO info);

    [DllImport("user32.dll")]
    private static extern uint GetDpiForWindow(
        IntPtr hwnd);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool SetWindowPos(
        IntPtr hwnd,
        IntPtr insertAfter,
        int x,
        int y,
        int width,
        int height,
        uint flags);

    public AppBarService(Window window, double height)
    {
        _window = window;
        _height = height;
    }

    public bool IsRegistered => _registered;

    public bool Register()
    {
        if (_disposed)
            return false;

        if (_registered)
            return true;

        _handle = new WindowInteropHelper(_window).Handle;

        if (_handle == IntPtr.Zero)
            return false;

        _source = HwndSource.FromHwnd(_handle);

        if (_source is null)
            return false;

        _callbackMessage = RegisterWindowMessage(
            "AURA.AppBar.Notification");

        if (_callbackMessage == 0)
            return false;

        _source.AddHook(WindowProcedure);

        var data = CreateData();

        data.uCallbackMessage = _callbackMessage;

        _registered =
            SHAppBarMessage(ABM_NEW, ref data)
                != UIntPtr.Zero;

        if (!_registered)
        {
            _source.RemoveHook(WindowProcedure);
            return false;
        }

        if (!UpdatePosition())
        {
            Dispose();
            return false;
        }

        return true;
    }

    private APPBARDATA CreateData()
    {
        return new APPBARDATA
        {
            cbSize = (uint)Marshal.SizeOf<APPBARDATA>(),
            hWnd = _handle,
            uEdge = ABE_TOP
        };
    }

    public bool UpdatePosition()
    {
        if (!_registered || _disposed)
            return false;

        if (_positioning)
            return true;

        _positioning = true;

        try
        {
            IntPtr monitor = MonitorFromWindow(
                IntPtr.Zero,
                MONITOR_DEFAULTTOPRIMARY);

            var info = new MONITORINFO
            {
                cbSize = (uint)Marshal.SizeOf<MONITORINFO>()
            };

            if (!GetMonitorInfo(monitor, ref info))
                return false;

            uint dpi = GetDpiForWindow(_handle);

            if (dpi == 0)
                dpi = 96;

            int heightPixels = Math.Max(
                1,
                (int)Math.Round(_height * dpi / 96.0));

            var data = CreateData();

            data.rc = info.rcMonitor;
            data.rc.Bottom = data.rc.Top + heightPixels;

            SHAppBarMessage(ABM_QUERYPOS, ref data);

            data.rc.Bottom = data.rc.Top + heightPixels;

            SHAppBarMessage(ABM_SETPOS, ref data);

            return SetWindowPos(
                _handle,
                IntPtr.Zero,
                data.rc.Left,
                data.rc.Top,
                data.rc.Right - data.rc.Left,
                data.rc.Bottom - data.rc.Top,
                SWP_NOACTIVATE | SWP_NOZORDER);
        }
        finally
        {
            _positioning = false;
        }
    }

    private void QueuePositionUpdate()
    {
        if (_updateQueued || _disposed || _positioning)
            return;

        _updateQueued = true;

        _window.Dispatcher.InvokeAsync(() =>
        {
            _updateQueued = false;

            if (!_disposed)
                UpdatePosition();
        });
    }

    private IntPtr WindowProcedure(
        IntPtr hwnd,
        int message,
        IntPtr wParam,
        IntPtr lParam,
        ref bool handled)
    {
        if ((uint)message == _callbackMessage &&
            wParam.ToInt64() == ABN_POSCHANGED)
        {
            QueuePositionUpdate();
        }

        if (message == WM_DISPLAYCHANGE ||
            message == WM_DPICHANGED)
        {
            QueuePositionUpdate();
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        if (_registered)
        {
            var data = CreateData();

            SHAppBarMessage(ABM_REMOVE, ref data);

            _registered = false;
        }

        _source?.RemoveHook(WindowProcedure);
        _source = null;
    }
}
