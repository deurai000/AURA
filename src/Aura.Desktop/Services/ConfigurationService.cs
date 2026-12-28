using System;
using System.IO;
using System.Text.Json;
using Aura.Desktop.Settings;

namespace Aura.Desktop.Services;

public static class ConfigurationService
{
    public static string DirectoryPath { get; } =
        Path.Combine(
            Environment.GetFolderPath(
                Environment.SpecialFolder.LocalApplicationData),
            "AURA");

    public static string FilePath { get; } =
        Path.Combine(DirectoryPath, "dock.json");

    private static readonly JsonSerializerOptions Options = new()
    {
        WriteIndented = true,
        PropertyNameCaseInsensitive = true
    };

    public static DockConfiguration? Load()
    {
        if (!File.Exists(FilePath))
            return null;

        try
        {
            string json = File.ReadAllText(FilePath);

            var config =
                JsonSerializer.Deserialize<DockConfiguration>(
                    json, Options);

            if (config is null ||
                config.SchemaVersion != 1 ||
                config.Items is null)
            {
                return null;
            }

            return config;
        }
        catch (JsonException)
        {
            return null;
        }
        catch (IOException)
        {
            return null;
        }
        catch (UnauthorizedAccessException)
        {
            return null;
        }
    }

    public static void Save(DockConfiguration configuration)
    {
        Directory.CreateDirectory(DirectoryPath);

        string json = JsonSerializer.Serialize(
            configuration, Options);

        string temporaryPath = FilePath + ".tmp";

        File.WriteAllText(temporaryPath, json);

        File.Move(temporaryPath, FilePath, true);
    }
}
