using System;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Collections.Generic;

namespace Aura.Desktop.Spotlight.Services;

public static class ApplicationUsageService
{
    private static readonly object Sync = new();

    private static readonly string DirectoryPath =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "AURA");

    private static readonly string FilePath =
        Path.Combine(DirectoryPath, "application-usage.json");

    private static readonly Dictionary<string, int> Usage =
        Load();

    public static int GetScore(string target)
    {
        lock (Sync)
        {
            return Usage.TryGetValue(target, out int count)
                ? Math.Min(count * 5, 100)
                : 0;
        }
    }

    public static void RecordLaunch(string target)
    {
        if (string.IsNullOrWhiteSpace(target))
            return;

        lock (Sync)
        {
            Usage.TryGetValue(target, out int count);

            Usage[target] = Math.Min(count + 1, 1000);

            if (Usage.Count > 500)
            {
                var remove = Usage
                    .OrderBy(item => item.Value)
                    .Take(Usage.Count - 500)
                    .Select(item => item.Key)
                    .ToArray();

                foreach (string key in remove)
                    Usage.Remove(key);
            }

            Save();
        }
    }

    private static Dictionary<string, int> Load()
    {
        try
        {
            if (File.Exists(FilePath))
            {
                var data = JsonSerializer.Deserialize<
                    Dictionary<string, int>>(
                        File.ReadAllText(FilePath));

                if (data is not null)
                {
                    return data
                        .Where(item => item.Value > 0)
                        .OrderByDescending(item => item.Value)
                        .Take(500)
                        .ToDictionary(
                            item => item.Key,
                            item => Math.Min(item.Value, 1000),
                            StringComparer.OrdinalIgnoreCase);
                }
            }
        }
        catch
        {
        }

        return new Dictionary<string, int>(
            StringComparer.OrdinalIgnoreCase);
    }

    private static void Save()
    {
        try
        {
            Directory.CreateDirectory(DirectoryPath);

            string temporary = FilePath + ".tmp";

            File.WriteAllText(
                temporary,
                JsonSerializer.Serialize(Usage));

            File.Move(temporary, FilePath, true);
        }
        catch
        {
        }
    }
}
