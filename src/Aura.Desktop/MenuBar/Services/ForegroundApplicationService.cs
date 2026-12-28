using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.IO;

namespace Aura.Desktop.MenuBar.Services;

public sealed class ForegroundApplicationService : IDisposable
{
    private const uint EVENT_SYSTEM_FOREGROUND = 0x0003;
    private const uint WINEVENT_OUTOFCONTEXT = 0x0000;
    private const uint WINEVENT_SKIPOWNPROCESS = 0x0002;

    private IntPtr _hook;
    private readonly WinEventDelegate _callback;

    private string _lastApplication = string.Empty;

    public event Action<string>? ApplicationChanged;

    private delegate void WinEventDelegate(
        IntPtr hook,
        uint eventType,
        IntPtr hwnd,
        int idObject,
        int idChild,
        uint eventThread,
        uint eventTime);

    [DllImport("user32.dll", SetLastError = true)]
    private static extern IntPtr SetWinEventHook(
        uint eventMin,
        uint eventMax,
        IntPtr module,
        WinEventDelegate callback,
        uint processId,
        uint threadId,
        uint flags);

    [DllImport("user32.dll")]
    private static extern bool UnhookWinEvent(IntPtr hook);

    [DllImport("user32.dll")]
    private static extern IntPtr GetForegroundWindow();

    [DllImport("user32.dll")]
    private static extern uint GetWindowThreadProcessId(
        IntPtr hwnd,
        out uint processId);

    public ForegroundApplicationService()
    {
        _callback = OnForegroundChanged;
    }

    public void Start()
    {
        if (_hook != IntPtr.Zero)
            return;

        _hook = SetWinEventHook(
            EVENT_SYSTEM_FOREGROUND,
            EVENT_SYSTEM_FOREGROUND,
            IntPtr.Zero,
            _callback,
            0,
            0,
            WINEVENT_OUTOFCONTEXT |
            WINEVENT_SKIPOWNPROCESS);

        if (_hook == IntPtr.Zero)
        {
            throw new System.ComponentModel.Win32Exception(
                Marshal.GetLastWin32Error());
        }

        PublishApplication(GetForegroundWindow());
    }

    private void OnForegroundChanged(
        IntPtr hook,
        uint eventType,
        IntPtr hwnd,
        int idObject,
        int idChild,
        uint eventThread,
        uint eventTime)
    {
        PublishApplication(hwnd);
    }

    private void PublishApplication(IntPtr hwnd)
    {
        if (hwnd == IntPtr.Zero)
            return;

        GetWindowThreadProcessId(hwnd, out uint processId);

        if (processId == 0 ||
            processId == (uint)Environment.ProcessId)
            return;

        string name;

        try
        {
            using var process =
                Process.GetProcessById((int)processId);

            name = GetFriendlyName(process);
        }
        catch
        {
            return;
        }

        if (string.Equals(
            name,
            _lastApplication,
            StringComparison.Ordinal))
            return;

        _lastApplication = name;

        ApplicationChanged?.Invoke(name);
    }

    private static string GetFriendlyName(Process process)
    {
        string name = process.ProcessName;

        string? friendlyName = name.ToLowerInvariant() switch
        {
            "explorer" => "File Explorer",
            "chrome" => "Google Chrome",
            "msedge" => "Microsoft Edge",
            "firefox" => "Firefox",
            "code" => "Visual Studio Code",
            "devenv" => "Visual Studio",
            "winword" => "Microsoft Word",
            "excel" => "Microsoft Excel",
            "powerpnt" => "Microsoft PowerPoint",
            "notepad" => "Notepad",
            "calculatorapp" => "Calculator",
            "windowsterminal" => "Terminal",
            "cmd" => "Command Prompt",
            "powershell" => "PowerShell",
            "pwsh" => "PowerShell",
            "taskmgr" => "Task Manager",
            "systemsettings" => "Settings",
            "discord" => "Discord",
            "spotify" => "Spotify",
            "steam" => "Steam",
            _ => null
        };

        if (friendlyName is not null)
            return friendlyName;

        try
        {
            string? description =
                process.MainModule?.FileVersionInfo.FileDescription;

            if (!string.IsNullOrWhiteSpace(description))
                return description;
        }
        catch
        {
            // Protected processes may restrict access.
        }

        return name;
    }

    public void Dispose()
    {
        if (_hook != IntPtr.Zero)
        {
            UnhookWinEvent(_hook);
            _hook = IntPtr.Zero;
        }
    }
}
