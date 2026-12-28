using System;
using System.IO;
using System.Linq;
using System.Diagnostics;
using System.Windows;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using Aura.Desktop.Spotlight.Models;
using Aura.Desktop.Applications.Icons;
using Aura.Desktop.Services;

namespace Aura.Desktop.Spotlight.Services;

public static class QuickCommandService
{
    private sealed record Command(
        string Keyword,
        string Name,
        string Description,
        string Icon);

    private static readonly Command[] Commands =
    {
        new("lock", "Lock computer",
            "Lock your Windows session", "settings"),

        new("settings", "Windows Settings",
            "Open Windows Settings", "settings"),

        new("task manager", "Task Manager",
            "View running processes", "activity-monitor"),

        new("wifi", "Wi-Fi settings",
            "Manage wireless networks", "settings"),

        new("bluetooth", "Bluetooth settings",
            "Manage Bluetooth devices", "settings"),

        new("display", "Display settings",
            "Manage connected displays", "settings"),

        new("sound", "Sound settings",
            "Manage audio devices", "settings"),

        new("downloads", "Downloads",
            "Open Downloads folder", "finder"),

        new("documents", "Documents",
            "Open Documents folder", "finder"),

        new("desktop", "Desktop",
            "Open Desktop folder", "finder"),

        new("restart", "Restart computer",
            "Restart Windows with confirmation", "settings"),

        new("shutdown", "Shut down computer",
            "Shut down Windows with confirmation", "settings")
    };

    public static IReadOnlyList<SpotlightResult> Search(
        string query)
    {
        query = query.Trim();

        if (query.Length < 2)
            return Array.Empty<SpotlightResult>();

        return Commands
            .Where(command =>
                command.Keyword.StartsWith(
                    query,
                    StringComparison.OrdinalIgnoreCase) ||
                command.Name.Contains(
                    query,
                    StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(command =>
                command.Keyword.Equals(
                    query,
                    StringComparison.OrdinalIgnoreCase))
            .Take(4)
            .Select(command => new SpotlightResult
            {
                Name = command.Name,
                Target = command.Keyword,
                Description = command.Description,
                Type = SpotlightResultType.Command,
                Icon = ThemedIconLibrary.GetIcon(command.Icon)
            })
            .ToArray();
    }

    public static void Execute(string command)
    {
        switch (command)
        {
            case "lock":
                if (!LockWorkStation())
                    throw new InvalidOperationException(
                        "Unable to lock Windows.");
                break;

            case "settings":
                LauncherService.Launch("ms-settings:");
                break;

            case "task manager":
                LauncherService.Launch("taskmgr.exe");
                break;

            case "wifi":
                LauncherService.Launch("ms-settings:network-wifi");
                break;

            case "bluetooth":
                LauncherService.Launch("ms-settings:bluetooth");
                break;

            case "display":
                LauncherService.Launch("ms-settings:display");
                break;

            case "sound":
                LauncherService.Launch("ms-settings:sound");
                break;

            case "downloads":
                LauncherService.Launch("shell:Downloads");
                break;

            case "documents":
                LauncherService.Launch(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.MyDocuments));
                break;

            case "desktop":
                LauncherService.Launch(
                    Environment.GetFolderPath(
                        Environment.SpecialFolder.DesktopDirectory));
                break;

            case "restart":
                ConfirmPowerAction(true);
                break;

            case "shutdown":
                ConfirmPowerAction(false);
                break;

            default:
                throw new InvalidOperationException(
                    "Unsupported system command.");
        }
    }

    private static void ConfirmPowerAction(bool restart)
    {
        string action = restart ? "restart" : "shut down";

        var answer = MessageBox.Show(
            $"Save your work before continuing.\n\n" +
            $"Do you want to {action} this computer?",
            "AURA Spotlight",
            MessageBoxButton.YesNo,
            MessageBoxImage.Warning,
            MessageBoxResult.No);

        if (answer != MessageBoxResult.Yes)
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = Path.Combine(
                Environment.SystemDirectory,
                "shutdown.exe"),

            Arguments = restart ? "/r /t 0" : "/s /t 0",

            UseShellExecute = false,
            CreateNoWindow = true
        });
    }

    [DllImport("user32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool LockWorkStation();
}
