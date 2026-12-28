using System.Windows.Media;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Icons;

public static class ApplicationIconEngine
{
    public static ImageSource GetIcon(
        InstalledApplication application)
    {
        string? key = ApplicationIconMap.Resolve(application);

        if (key is not null)
            return ThemedIconLibrary.GetIcon(key);

        return NativeApplicationIconService.GetIcon(application)
            ?? ThemedIconLibrary.GetIcon("default");
    }

    public static ImageSource GetIcon(
        string name,
        string target,
        string? iconPath = null)
    {
        return GetIcon(new InstalledApplication
        {
            Name = name,
            LaunchTarget = target,
            ExecutablePath = target,
            IconPath = iconPath,
            Source = ApplicationSource.Manual
        });
    }
}
