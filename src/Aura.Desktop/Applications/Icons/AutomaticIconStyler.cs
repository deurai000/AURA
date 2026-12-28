using System;
using System.IO;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Icons;

public static class AutomaticIconStyler
{
    private const int CacheLimit = 256;

    private static readonly object CacheLock = new();

    private static readonly Dictionary<string, ImageSource>
        Cache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly Queue<string> CacheOrder = new();

    private static readonly Dictionary<string, string> AppColors =
        new(StringComparer.OrdinalIgnoreCase)
        {
            ["chrome.exe"] = "#F5F5F7",
            ["msedge.exe"] = "#E7F4FF",
            ["firefox.exe"] = "#30234D",
            ["code.exe"] = "#172C42",
            ["discord.exe"] = "#5865F2",
            ["spotify.exe"] = "#171C19",
            ["steam.exe"] = "#172A45",
            ["winword.exe"] = "#E8F0FF",
            ["excel.exe"] = "#E3F3E9",
            ["powerpnt.exe"] = "#FCECE5",
            ["devenv.exe"] = "#EDE5FA",
            ["obs64.exe"] = "#25262A",
            ["vlc.exe"] = "#FFF0DF",
            ["notion.exe"] = "#F5F5F5",
            ["figma.exe"] = "#242424",
            ["slack.exe"] = "#F5EDF5",
            ["teams.exe"] = "#EAE7FF",
            ["zoom.exe"] = "#E5F0FF",
            ["githubdesktop.exe"] = "#EDE5F7",
            ["whatsapp.exe"] = "#E4F7EA"
        };

    public static ImageSource Style(
        InstalledApplication app,
        ImageSource nativeIcon)
    {
        string key = $"{app.Id}|{app.Name}|" +
            $"{app.ExecutablePath}|{app.IconPath}";

        lock (CacheLock)
        {
            if (Cache.TryGetValue(key, out var cached))
                return cached;
        }

        var styled = CreateStyledIcon(
            nativeIcon,
            ResolveBackground(app));

        lock (CacheLock)
        {
            if (Cache.TryGetValue(key, out var cached))
                return cached;

            while (Cache.Count >= CacheLimit &&
                   CacheOrder.Count > 0)
            {
                Cache.Remove(CacheOrder.Dequeue());
            }

            Cache[key] = styled;
            CacheOrder.Enqueue(key);
        }

        return styled;
    }

    private static ImageSource CreateStyledIcon(
        ImageSource nativeIcon,
        Color background)
    {
        var group = new DrawingGroup();

        using (var dc = group.Open())
        {
            var bounds = new Rect(8, 8, 112, 112);

            var shape = new RectangleGeometry(
                bounds, 26, 26);

            dc.DrawRectangle(
                Brushes.Transparent,
                null,
                new Rect(0, 0, 128, 128));

            dc.DrawRoundedRectangle(
                new SolidColorBrush(
                    Color.FromArgb(30, 0, 0, 0)),
                null,
                new Rect(9, 11, 110, 112),
                26, 26);

            dc.PushClip(shape);

            var gradient = new LinearGradientBrush(
                AdjustColor(background, 18),
                AdjustColor(background, -12),
                new Point(0, 0),
                new Point(0, 1));

            dc.DrawGeometry(
                gradient,
                null,
                shape);

            var highlight = new LinearGradientBrush(
                Color.FromArgb(42, 255, 255, 255),
                Color.FromArgb(0, 255, 255, 255),
                new Point(0, 0),
                new Point(0, 1));

            dc.DrawRectangle(
                highlight,
                null,
                new Rect(8, 8, 112, 56));

            double width = nativeIcon.Width;
            double height = nativeIcon.Height;

            if (!double.IsFinite(width) ||
                !double.IsFinite(height) ||
                width <= 0 || height <= 0)
            {
                width = 1;
                height = 1;
            }

            double scale = Math.Min(
                76 / width,
                76 / height);

            double iconWidth = width * scale;
            double iconHeight = height * scale;

            dc.DrawImage(
                nativeIcon,
                new Rect(
                    (128 - iconWidth) / 2,
                    (128 - iconHeight) / 2,
                    iconWidth,
                    iconHeight));

            dc.Pop();

            dc.DrawGeometry(
                null,
                new Pen(
                    new SolidColorBrush(
                        Color.FromArgb(40, 255, 255, 255)),
                    1),
                shape);
        }

        group.Freeze();

        var image = new DrawingImage(group);
        image.Freeze();

        return image;
    }

    private static Color ResolveBackground(
        InstalledApplication app)
    {
        string target =
            app.ExecutablePath ?? app.LaunchTarget;

        string executable = Path.GetFileName(target);

        if (AppColors.TryGetValue(
            executable, out string? color))
        {
            return ParseColor(color);
        }

        string name = app.Name.ToLowerInvariant();

        if (name.Contains("discord"))
            return ParseColor("#5865F2");

        if (name.Contains("spotify"))
            return ParseColor("#171C19");

        if (name.Contains("visual studio code"))
            return ParseColor("#172C42");

        if (name.Contains("chrome"))
            return ParseColor("#F5F5F7");

        if (name.Contains("steam"))
            return ParseColor("#172A45");

        return ParseColor("#E8EBF0");
    }

    private static Color AdjustColor(
        Color color,
        int amount)
    {
        return Color.FromRgb(
            (byte)Math.Clamp(color.R + amount, 0, 255),
            (byte)Math.Clamp(color.G + amount, 0, 255),
            (byte)Math.Clamp(color.B + amount, 0, 255));
    }

    private static Color ParseColor(string value)
    {
        return (Color)ColorConverter.ConvertFromString(value);
    }

    public static void ClearCache()
    {
        lock (CacheLock)
        {
            Cache.Clear();
            CacheOrder.Clear();
        }
    }

    public static int CachedIconCount
    {
        get
        {
            lock (CacheLock)
            {
                return Cache.Count;
            }
        }
    }
}
