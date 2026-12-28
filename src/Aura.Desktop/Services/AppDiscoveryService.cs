
using System;
using System.IO;
using Microsoft.Win32;

namespace Aura.Desktop.Services;

public static class AppDiscoveryService
{
    public static string? FindApplication(string executable)
    {
        string registryPath =
            $@"SOFTWARE\Microsoft\Windows\CurrentVersion\App Paths\{executable}";

        foreach (var hive in new[]
        {
            Registry.CurrentUser,
            Registry.LocalMachine
        })
        {
            using var key = hive.OpenSubKey(registryPath);

            if (key?.GetValue(null) is string path)
            {
                path = Environment.ExpandEnvironmentVariables(
                    path.Trim('"'));

                if (File.Exists(path))
                    return path;
            }
        }

        string[] directories =
        {
            Environment.SystemDirectory,
            Environment.GetFolderPath(
                Environment.SpecialFolder.Windows)
        };

        foreach (string directory in directories)
        {
            string path = Path.Combine(directory, executable);

            if (File.Exists(path))
                return path;
        }

        return null;
    }

    public static string? FindDefaultBrowser()
    {
        const string choicePath =
            @"Software\Microsoft\Windows\Shell\Associations\UrlAssociations\https\UserChoice";

        using var choice =
            Registry.CurrentUser.OpenSubKey(choicePath);

        string? progId = choice?.GetValue("ProgId") as string;

        if (string.IsNullOrWhiteSpace(progId))
            return null;

        using var commandKey =
            Registry.ClassesRoot.OpenSubKey(
                $@"{progId}\shell\open\command");

        string? command =
            commandKey?.GetValue(null) as string;

        if (string.IsNullOrWhiteSpace(command))
            return null;

        command = Environment.ExpandEnvironmentVariables(
            command.Trim());

        int end = command.IndexOf(
            ".exe", StringComparison.OrdinalIgnoreCase);

        if (end < 0)
            return null;

        string path = command[..(end + 4)].Trim('"');

        return File.Exists(path) ? path : null;
    }
}
