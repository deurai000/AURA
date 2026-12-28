using System;
using System.IO;
using System.Text.Json;
using System.Collections.Generic;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Icons;

namespace Aura.Desktop.Applications.IconPacks;

public static class ImportedIconService
{
    private const int CacheLimit = 256;

    private static readonly object Sync = new();

    private static readonly Dictionary<string, ImageSource>
        Cache = new(StringComparer.OrdinalIgnoreCase);

    private static readonly Queue<string> CacheOrder = new();

    private static readonly string RootDirectory =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "AURA",
            "IconPacks");

    private static readonly string PreferencesPath =
        Path.Combine(RootDirectory, "preferences.json");

    private static IconPackPreferences Preferences =
        LoadPreferences();

    public static string PackDirectory =>
        Path.Combine(RootDirectory, Preferences.ActivePack);

    public static ImageSource? GetIcon(
        InstalledApplication app)
    {
        lock (Sync)
        {
            if (!Preferences.EnableImportedIcons)
                return null;

            string? themedKey =
                ApplicationIconMap.Resolve(app);

            string executable =
                Path.GetFileNameWithoutExtension(
                    app.ExecutablePath ?? app.LaunchTarget);

            string[] candidates =
            {
                executable,
                themedKey ?? string.Empty,
                app.Name
            };

            foreach (string candidate in candidates)
            {
                if (!IsSafeName(candidate))
                    continue;

                foreach (string extension in
                    new[] { ".png", ".ico" })
                {
                    string path = Path.Combine(
                        PackDirectory,
                        candidate + extension);

                    var icon = LoadImage(path);

                    if (icon is not null)
                        return icon;
                }
            }

            return null;
        }
    }

    private static ImageSource? LoadImage(string path)
    {
        if (Cache.TryGetValue(path, out var cached))
            return cached;

        if (!File.Exists(path))
            return null;

        try
        {
            var file = new FileInfo(path);

            if (file.Length > 16 * 1024 * 1024)
                return null;

            var bitmap = new BitmapImage();

            bitmap.BeginInit();
            bitmap.UriSource =
                new Uri(path, UriKind.Absolute);

            bitmap.CacheOption =
                BitmapCacheOption.OnLoad;

            bitmap.CreateOptions =
                BitmapCreateOptions.IgnoreImageCache;

            bitmap.DecodePixelWidth = 256;

            bitmap.EndInit();
            bitmap.Freeze();

            while (Cache.Count >= CacheLimit &&
                   CacheOrder.Count > 0)
            {
                Cache.Remove(CacheOrder.Dequeue());
            }

            Cache[path] = bitmap;
            CacheOrder.Enqueue(path);

            return bitmap;
        }
        catch
        {
            return null;
        }
    }

    private static bool IsSafeName(string name)
    {
        return !string.IsNullOrWhiteSpace(name) &&
               name != "." &&
               name != ".." &&
               name.IndexOfAny(
                   Path.GetInvalidFileNameChars()) < 0;
    }

    private static IconPackPreferences LoadPreferences()
    {
        try
        {
            Directory.CreateDirectory(RootDirectory);

            if (File.Exists(PreferencesPath))
            {
                var preferences =
                    JsonSerializer.Deserialize<IconPackPreferences>(
                        File.ReadAllText(PreferencesPath));

                if (preferences is not null &&
                    preferences.SchemaVersion == 1 &&
                    IsSafeName(preferences.ActivePack))
                {
                    return preferences;
                }
            }
        }
        catch
        {
        }

        return new IconPackPreferences();
    }

    public static void SetActivePack(string name)
    {
        if (!IsSafeName(name))
            throw new ArgumentException("Invalid icon pack name.");

        lock (Sync)
        {
            Preferences.ActivePack = name;

            Directory.CreateDirectory(PackDirectory);

            SavePreferences();
            ClearCache();
        }
    }

    public static void SetEnabled(bool enabled)
    {
        lock (Sync)
        {
            Preferences.EnableImportedIcons = enabled;

            SavePreferences();
            ClearCache();
        }
    }

    private static void SavePreferences()
    {
        Directory.CreateDirectory(RootDirectory);

        string json = JsonSerializer.Serialize(
            Preferences,
            new JsonSerializerOptions
            {
                WriteIndented = true
            });

        string temporary = PreferencesPath + ".tmp";

        File.WriteAllText(temporary, json);

        File.Move(
            temporary,
            PreferencesPath,
            true);
    }

    public static void ClearCache()
    {
        lock (Sync)
        {
            Cache.Clear();
            CacheOrder.Clear();
        }
    }
}
