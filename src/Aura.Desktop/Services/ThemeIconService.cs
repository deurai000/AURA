using System;
using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Collections.Generic;

namespace Aura.Desktop.Services;

public static class ThemeIconService
{
    private static readonly Dictionary<string, ImageSource>
        Cache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly Dictionary<string, string>
        IconMap = new(StringComparer.OrdinalIgnoreCase)
    {
        ["explorer.exe"] = "finder.png",
        ["cmd.exe"] = "terminal.png",
        ["powershell.exe"] = "terminal.png",
        ["wt.exe"] = "terminal.png",
        ["notepad.exe"] = "textedit.png",
        ["calc.exe"] = "calculator.png",
        ["taskmgr.exe"] = "activity-monitor.png",
        ["control.exe"] = "preferences.png",
        ["code.exe"] = "vscode.png",
        ["winword.exe"] = "word.png",
        ["excel.exe"] = "excel.png"
    };

    public static ImageSource? GetIcon(
        string target,
        string? nativeIconPath = null)
    {
        string? fileName = null;

        if (target.StartsWith(
            "https://",
            StringComparison.OrdinalIgnoreCase) ||
            target.StartsWith(
            "http://",
            StringComparison.OrdinalIgnoreCase))
        {
            fileName = "browser.png";
        }
        else if (target.StartsWith(
            "ms-settings:",
            StringComparison.OrdinalIgnoreCase))
        {
            fileName = "settings.png";
        }
        else
        {
            IconMap.TryGetValue(
                Path.GetFileName(target),
                out fileName);
        }

        if (fileName is not null)
        {
            var icon = LoadThemeIcon(fileName);

            if (icon is not null)
                return icon;
        }

        return IconService.GetIcon(
            nativeIconPath ?? target);
    }

    private static ImageSource? LoadThemeIcon(
        string fileName)
    {
        if (Cache.TryGetValue(fileName, out var cached))
            return cached;

        try
        {
            var uri = new Uri(
                $"pack://application:,,,/Assets/Icons/macOS/{fileName}",
                UriKind.Absolute);

            var image = new BitmapImage();

            image.BeginInit();
            image.UriSource = uri;
            image.DecodePixelWidth = 128;
            image.CacheOption = BitmapCacheOption.OnLoad;
            image.EndInit();
            image.Freeze();

            Cache[fileName] = image;

            return image;
        }
        catch
        {
            return null;
        }
    }
}
