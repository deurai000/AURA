using System;
using System.Runtime.InteropServices;

namespace Aura.Desktop.Applications.Services;

public static class WindowActivationService
{
    private const int SW_RESTORE = 9;

    [DllImport("user32.dll")]
    private static extern bool IsWindow(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern bool IsIconic(IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern bool ShowWindowAsync(
        IntPtr hwnd, int command);

    [DllImport("user32.dll")]
    private static extern bool SetForegroundWindow(
        IntPtr hwnd);

    public static bool Activate(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero || !IsWindow(hwnd))
            return false;

        if (IsIconic(hwnd))
            ShowWindowAsync(hwnd, SW_RESTORE);

        return SetForegroundWindow(hwnd);
    }
}
