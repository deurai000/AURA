
using System.Collections.Generic;
using System.IO;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Runtime.InteropServices;

namespace Aura.Desktop.Services;

public static class IconService
{
    private static readonly Dictionary<string, ImageSource> Cache =
        new(StringComparer.OrdinalIgnoreCase);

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
        string path,
        uint attributes,
        out SHFILEINFO info,
        uint size,
        uint flags);

    [DllImport("user32.dll")]
    private static extern bool DestroyIcon(IntPtr handle);

    public static ImageSource? GetIcon(string path)
    {
        if (!File.Exists(path))
            return null;

        if (Cache.TryGetValue(path, out var cached))
            return cached;

        IntPtr result = SHGetFileInfo(
            path,
            0,
            out var info,
            (uint)Marshal.SizeOf<SHFILEINFO>(),
            0x100);

        if (result == IntPtr.Zero ||
            info.hIcon == IntPtr.Zero)
            return null;

        try
        {
            var image = Imaging.CreateBitmapSourceFromHIcon(
                info.hIcon,
                Int32Rect.Empty,
                BitmapSizeOptions.FromEmptyOptions());

            image.Freeze();

            Cache[path] = image;

            return image;
        }
        finally
        {
            DestroyIcon(info.hIcon);
        }
    }
}
