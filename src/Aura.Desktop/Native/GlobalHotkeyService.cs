using System;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace Aura.Desktop.Native;

public sealed class GlobalHotkeyService : IDisposable
{
    private const int WM_HOTKEY = 0x0312;
    private const uint MOD_ALT = 0x0001;
    private const uint MOD_NOREPEAT = 0x4000;
    private const uint VK_SPACE = 0x20;
    private const int HOTKEY_ID = 0x4155;

    private HwndSource? _source;
    private IntPtr _handle;
    private bool _registered;

    public event Action? HotkeyPressed;

    public bool Register(Window window)
    {
        if (_registered)
            return true;

        _handle = new WindowInteropHelper(window)
            .EnsureHandle();

        _source = HwndSource.FromHwnd(_handle);

        if (_source is null)
            return false;

        _source.AddHook(WindowProc);

        _registered = RegisterHotKey(
            _handle,
            HOTKEY_ID,
            MOD_ALT | MOD_NOREPEAT,
            VK_SPACE);

        if (!_registered)
        {
            _source.RemoveHook(WindowProc);
            _source = null;
        }

        return _registered;
    }

    private IntPtr WindowProc(
        IntPtr hwnd,
        int msg,
        IntPtr wParam,
        IntPtr lParam,
        ref bool handled)
    {
        if (msg == WM_HOTKEY &&
            wParam.ToInt64() == HOTKEY_ID)
        {
            handled = true;
            HotkeyPressed?.Invoke();
        }

        return IntPtr.Zero;
    }

    public void Dispose()
    {
        if (_registered)
        {
            UnregisterHotKey(_handle, HOTKEY_ID);
            _registered = false;
        }

        _source?.RemoveHook(WindowProc);
        _source = null;
        HotkeyPressed = null;
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool RegisterHotKey(
        IntPtr hWnd,
        int id,
        uint fsModifiers,
        uint vk);

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool UnregisterHotKey(
        IntPtr hWnd,
        int id);
}
