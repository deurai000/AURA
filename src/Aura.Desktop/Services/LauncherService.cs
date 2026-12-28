
using System.Diagnostics;

namespace Aura.Desktop.Services;

public static class LauncherService
{
    public static void Launch(string target)
    {
        if (string.IsNullOrWhiteSpace(target))
            return;

        Process.Start(new ProcessStartInfo
        {
            FileName = target,
            UseShellExecute = true
        });
    }
}
