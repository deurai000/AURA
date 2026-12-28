using Aura.Desktop.Applications.IconPacks;
using System;
using System.IO;
using System.Windows.Media;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Services;

namespace Aura.Desktop.Applications.Icons;

public static class ApplicationIconEngine
{
    public static ImageSource GetIcon(
        InstalledApplication application)
    {
        var importedIcon =
            ImportedIconService.GetIcon(application);

        if (importedIcon is not null)
            return importedIcon;

        string? key =
            ApplicationIconMap.Resolve(application);

        if (key is not null)
            return ThemedIconLibrary.GetIcon(key);

        var nativeIcon =
            NativeApplicationIconService.GetIcon(application);

        if (nativeIcon is null)
            return ThemedIconLibrary.GetIcon("default");

        try
        {
            return AutomaticIconStyler.Style(
                application,
                nativeIcon);
        }
        catch
        {
            return nativeIcon;
        }
    }

    public static ImageSource GetIcon(
        string name,
        string target,
        string? iconPath = null)
    {
        string executable = target;

        if (target.EndsWith(
            ".lnk",
            StringComparison.OrdinalIgnoreCase))
        {
            var shortcut = ShortcutResolver.Resolve(target);

            if (!string.IsNullOrWhiteSpace(
                shortcut?.TargetPath))
            {
                executable = shortcut.TargetPath;
            }
        }

        if (string.IsNullOrWhiteSpace(name))
        {
            name = Path.GetFileNameWithoutExtension(target);
        }

        return GetIcon(new InstalledApplication
        {
            Id = $"dock:{target}",
            Name = name,
            LaunchTarget = target,
            ExecutablePath = executable,
            IconPath = iconPath,
            Source = ApplicationSource.Manual
        });
    }
}

