using System;
using System.IO;
using System.Collections.Concurrent;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Icons;

public static class NativeApplicationIconService
{
    private const int CacheLimit = 256;
    private static readonly ConcurrentDictionary<string, ImageSource>
        Cache = new(StringComparer.OrdinalIgnoreCase);

    private const uint SHGFI_ICON = 0x000000100;
    private const uint SHGFI_LARGEICON = 0x000000000;

    [StructLayout(LayoutKind.Sequential, CharSet = CharSet.Unicode)]
    private struct SHFILEINFO
    {
        public IntPtr hIcon;

        public int iIcon;

        public uint dwAttributes;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 260)]
        public string szDisplayName;

        [MarshalAs(UnmanagedType.ByValTStr, SizeConst = 80)]
        public string szTypeName;
    }

    [DllImport("shell32.dll", CharSet = CharSet.Unicode)]
    private static extern IntPtr SHGetFileInfo(
        string pszPath,
        uint dwFileAttributes,
        out SHFILEINFO psfi,
        uint cbFileInfo,
        uint uFlags);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr hIcon);

    public static ImageSource? GetIcon(InstalledApplication app)
    {
        return GetIcon(app.IconPath)
            ?? GetIcon(app.ExecutablePath)
            ?? GetIcon(app.LaunchTarget);
    }

    public static ImageSource? GetIcon(string? path)
    {
        if (Cache.Count >= CacheLimit)
            Cache.Clear();

        if (string.IsNullOrWhiteSpace(path))
            return null;

        if (!File.Exists(path) && !Directory.Exists(path))
            return null;

        if (Cache.TryGetValue(path, out var cached))
            return cached;

        var result = SHGetFileInfo(
            path,
            0,
            out SHFILEINFO info,
            (uint)Marshal.SizeOf<SHFILEINFO>(),
            SHGFI_ICON | SHGFI_LARGEICON);

        if (info.hIcon == IntPtr.Zero)
            return null;

        try
        {
            if (result == IntPtr.Zero)
                return null;

            var image = Imaging.CreateBitmapSourceFromHIcon(
                info.hIcon,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());

            image.Freeze();

            Cache.TryAdd(path, image);

            return image;
        }
        catch
        {
            return null;
        }
        finally
        {
            DestroyIcon(info.hIcon);
        }
    }

    public static void ClearCache()
    {
        Cache.Clear();
    }

    public static int CachedIconCount => Cache.Count;
}

