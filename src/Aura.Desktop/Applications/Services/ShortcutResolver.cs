using System;
using System.IO;
using System.Runtime.InteropServices;
using Aura.Desktop.Applications.Models;

namespace Aura.Desktop.Applications.Services;

public static class ShortcutResolver
{
    public static ShortcutInformation? Resolve(string path)
    {
        if (!File.Exists(path))
            return null;

        object? shell = null;
        object? shortcut = null;

        try
        {
            var shellType = Type.GetTypeFromProgID("WScript.Shell");

            if (shellType is null)
                return null;

            shell = Activator.CreateInstance(shellType);

            if (shell is null)
                return null;

            dynamic dynamicShell = shell;

            shortcut = dynamicShell.CreateShortcut(path);

            if (shortcut is null)
                return null;

            dynamic link = shortcut;

            return new ShortcutInformation
            {
                ShortcutPath = path,

                TargetPath = Environment.ExpandEnvironmentVariables(
                    (string?)link.TargetPath ?? string.Empty),

                Arguments = (string?)link.Arguments ?? string.Empty,

                IconLocation = (string?)link.IconLocation ?? string.Empty,

                WorkingDirectory =
                    (string?)link.WorkingDirectory ?? string.Empty,

                Description =
                    (string?)link.Description ?? string.Empty
            };
        }
        catch
        {
            return null;
        }
        finally
        {
            if (shortcut is not null &&
                Marshal.IsComObject(shortcut))
            {
                Marshal.ReleaseComObject(shortcut);
            }

            if (shell is not null &&
                Marshal.IsComObject(shell))
            {
                Marshal.ReleaseComObject(shell);
            }
        }
    }
}
