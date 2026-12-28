using System;
using System.IO;
using System.Collections.Generic;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Icons;

public static class ApplicationIconMap
{
    private static readonly Dictionary<string, string> Executables =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["explorer.exe"] = "finder",
            ["notepad.exe"] = "textedit",
            ["calc.exe"] = "calculator",
            ["calculatorapp.exe"] = "calculator",
            ["cmd.exe"] = "terminal",
            ["powershell.exe"] = "terminal",
            ["pwsh.exe"] = "terminal",
            ["wt.exe"] = "terminal",
            ["windowsterminal.exe"] = "terminal",
            ["systemsettings.exe"] = "settings",
            ["control.exe"] = "settings",
            ["taskmgr.exe"] = "activity-monitor",
            ["microsoft.photos.exe"] = "photos",
            ["outlook.exe"] = "mail",
            ["olk.exe"] = "mail",
            ["mspaint.exe"] = "paint",
            ["snippingtool.exe"] = "screenshot",
            ["camera.exe"] = "camera",
            ["charmap.exe"] = "characters"
        };

    private static readonly Dictionary<string, string> Names =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["File Explorer"] = "finder",
            ["Windows Explorer"] = "finder",
            ["Notepad"] = "textedit",
            ["Calculator"] = "calculator",
            ["Terminal"] = "terminal",
            ["Windows Terminal"] = "terminal",
            ["Command Prompt"] = "terminal",
            ["Windows PowerShell"] = "terminal",
            ["Settings"] = "settings",
            ["Control Panel"] = "settings",
            ["Task Manager"] = "activity-monitor",
            ["Photos"] = "photos",
            ["Microsoft Photos"] = "photos",
            ["Mail"] = "mail",
            ["Outlook"] = "mail",
            ["Calendar"] = "calendar",
            ["Camera"] = "camera",
            ["Microsoft Store"] = "app-store",
            ["Paint"] = "paint",
            ["Snipping Tool"] = "screenshot",
            ["Clock"] = "clock",
            ["Character Map"] = "characters"
        };

    public static string? Resolve(InstalledApplication app)
    {
        return Resolve(
            app.Name,
            app.ExecutablePath ?? app.LaunchTarget);
    }

    public static string? Resolve(
        string? name,
        string? target)
    {
        if (!string.IsNullOrWhiteSpace(target))
        {
            if (target.StartsWith(
                "ms-settings:",
                StringComparison.OrdinalIgnoreCase))
            {
                return "settings";
            }

            string executable = Path.GetFileName(target);

            if (Executables.TryGetValue(
                executable, out var icon))
            {
                return icon;
            }
        }

        if (!string.IsNullOrWhiteSpace(name) &&
            Names.TryGetValue(name.Trim(), out var namedIcon))
        {
            return namedIcon;
        }

        return null;
    }
}
