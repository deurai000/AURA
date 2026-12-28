using System;
using System.IO;
using System.Text;
using System.Diagnostics;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Services;

public static class RunningApplicationService
{
    private delegate bool EnumWindowsCallback(
        IntPtr hwnd, IntPtr parameter);

    private const uint GW_OWNER = 4;
    private const int GWL_EXSTYLE = -20;
    private const int WS_EX_TOOLWINDOW = 0x80;
    private const int DWMWA_CLOAKED = 14;

    [DllImport("user32.dll")]
    private static extern bool EnumWindows(
        EnumWindowsCallback callback,
        IntPtr parameter);

    [DllImport("user32.dll")]
    private static extern bool IsWindowVisible(
        IntPtr hwnd);

    [DllImport("user32.dll")]
    private static extern IntPtr GetWindow(
        IntPtr hwnd, uint command);

    [DllImport("user32.dll", CharSet = CharSet.Unicode)]
    private static extern int GetWindowText(
        IntPtr hwnd,
        StringBuilder text,
        int maximum);

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(
        IntPtr hwnd,
        out uint processId);

    [DllImport("user32.dll", EntryPoint = "GetWindowLongW")]
    private static extern int GetWindowLong(
        IntPtr hwnd, int index);

    [DllImport("dwmapi.dll")]
    private static extern int DwmGetWindowAttribute(
        IntPtr hwnd,
        int attribute,
        out int value,
        int size);

    public static IReadOnlyList<RunningApplication> Discover()
    {
        var applications = new List<RunningApplication>();

        var seen = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        int ownProcess = Environment.ProcessId;

        EnumWindows((hwnd, _) =>
        {
            try
            {
                if (!IsWindowVisible(hwnd))
                    return true;

                if (GetWindow(hwnd, GW_OWNER) != IntPtr.Zero)
                    return true;

                if ((GetWindowLong(hwnd, GWL_EXSTYLE) &
                    WS_EX_TOOLWINDOW) != 0)
                    return true;

                if (DwmGetWindowAttribute(
                    hwnd, DWMWA_CLOAKED,
                    out int cloaked, sizeof(int)) == 0 &&
                    cloaked != 0)
                    return true;

                var title = new StringBuilder(512);

                GetWindowText(hwnd, title, title.Capacity);

                if (title.Length == 0)
                    return true;

                GetWindowThreadProcessId(
                    hwnd, out uint processId);

                if (processId == 0 ||
                    processId == ownProcess)
                    return true;

                using var process =
                    Process.GetProcessById((int)processId);

                string? executable =
                    process.MainModule?.FileName;

                if (string.IsNullOrWhiteSpace(executable))
                    return true;

                if (!seen.Add(executable))
                    return true;

                string name = process.ProcessName;

                try
                {
                    string? description =
                        FileVersionInfo.GetVersionInfo(
                            executable).FileDescription;

                    if (!string.IsNullOrWhiteSpace(description))
                        name = description;
                }
                catch
                {
                }

                applications.Add(new RunningApplication
                {
                    ProcessId = (int)processId,
                    Name = name,
                    ExecutablePath = executable,
                    WindowTitle = title.ToString(),
                    WindowHandle = hwnd
                });
            }
            catch
            {
                // Applications may close during enumeration.
            }

            return true;

        }, IntPtr.Zero);

        return applications;
    }
}
