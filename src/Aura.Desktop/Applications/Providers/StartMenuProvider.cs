using System;
using System.IO;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Services;

namespace Aura.Desktop.Applications.Providers;

public sealed class StartMenuProvider : IApplicationProvider
{
    public Task<IReadOnlyList<InstalledApplication>> DiscoverAsync(
        CancellationToken cancellationToken = default)
    {
        return Task.Run<IReadOnlyList<InstalledApplication>>(
            () => Discover(cancellationToken),
            cancellationToken);
    }

    private static IReadOnlyList<InstalledApplication> Discover(
        CancellationToken cancellationToken)
    {
        var applications = new List<InstalledApplication>();

        var seen = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        string[] directories =
        {
            Environment.GetFolderPath(
                Environment.SpecialFolder.Programs),

            Environment.GetFolderPath(
                Environment.SpecialFolder.CommonPrograms)
        };

        foreach (string directory in directories)
        {
            cancellationToken.ThrowIfCancellationRequested();

            if (string.IsNullOrWhiteSpace(directory) ||
                !Directory.Exists(directory))
                continue;

            var options = new EnumerationOptions
            {
                RecurseSubdirectories = true,
                IgnoreInaccessible = true,
                AttributesToSkip = FileAttributes.ReparsePoint
            };

            foreach (string path in Directory.EnumerateFiles(
                directory, "*.lnk", options))
            {
                cancellationToken.ThrowIfCancellationRequested();

                string name =
                    Path.GetFileNameWithoutExtension(path);

                if (string.IsNullOrWhiteSpace(name))
                    continue;

                if (ShouldIgnore(name))
                    continue;

                if (!seen.Add(path))
                    continue;

                var shortcut = ShortcutResolver.Resolve(path);

                applications.Add(new InstalledApplication
                {
                    Id = $"startmenu:{path.ToLowerInvariant()}",
                    Name = name,
                    LaunchTarget = path,
                    ExecutablePath = shortcut?.TargetPath,
                    IconPath = path,
                    Source = ApplicationSource.StartMenu
                });
            }
        }

        return applications;
    }

    private static bool ShouldIgnore(string name)
    {
        return name.StartsWith(
                   "Uninstall ",
                   StringComparison.OrdinalIgnoreCase) ||

               name.Equals(
                   "Uninstall",
                   StringComparison.OrdinalIgnoreCase) ||

               name.Equals(
                   "Readme",
                   StringComparison.OrdinalIgnoreCase);
    }
}

