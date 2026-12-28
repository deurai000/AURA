using Aura.Desktop.Services;
using System;
using System.IO;
using System.Linq;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using Aura.Desktop.Models;
using Aura.Desktop.Applications.Models;
using Aura.Desktop.Applications.Icons;
using Aura.Desktop.Applications.Services;

namespace Aura.Desktop.Dock;

public static class SmartDockService
{
    public static void Synchronize(
        ObservableCollection<DockItem> items,
        IReadOnlyList<RunningApplication> running)
    {
        var active = running
            .Where(app => !string.IsNullOrWhiteSpace(
                app.ExecutablePath))
            .GroupBy(
                app => app.ExecutablePath,
                StringComparer.OrdinalIgnoreCase)
            .ToDictionary(
                group => group.Key,
                group => group.First(),
                StringComparer.OrdinalIgnoreCase);

        var represented = new HashSet<string>(
            StringComparer.OrdinalIgnoreCase);

        foreach (var item in items.ToArray())
        {
            string target = ResolveTarget(item);

            if (active.TryGetValue(target, out var app))
            {
                item.IsRunning = true;
                item.WindowHandle = app.WindowHandle;

                represented.Add(app.ExecutablePath);
            }
            else
            {
                item.IsRunning = false;
                item.WindowHandle = IntPtr.Zero;

                if (!item.IsPinned)
                    items.Remove(item);
            }
        }

        foreach (var app in active.Values)
        {
            if (!represented.Add(app.ExecutablePath))
                continue;

            items.Add(new DockItem
            {
                Id = $"running:{app.ExecutablePath}",
                Name = app.Name,
                Target = app.ExecutablePath,
                IconPath = app.ExecutablePath,

                Icon = ApplicationIconEngine.GetIcon(
                    app.Name,
                    app.ExecutablePath,
                    app.ExecutablePath),

                IsPinned = false,
                IsRunning = true,
                WindowHandle = app.WindowHandle
            });
        }
    }

    private static string ResolveTarget(DockItem item)
    {
        string target = item.Target;

        if ((target.StartsWith(
                "https://",
                StringComparison.OrdinalIgnoreCase) ||
             target.StartsWith(
                "http://",
                StringComparison.OrdinalIgnoreCase) ||
             target.StartsWith(
                "ms-settings:",
                StringComparison.OrdinalIgnoreCase)) &&
            !string.IsNullOrWhiteSpace(item.IconPath) &&
            File.Exists(item.IconPath))
        {
            target = item.IconPath;
        }

        if (target.EndsWith(
            ".lnk",
            StringComparison.OrdinalIgnoreCase))
        {
            var shortcut = ShortcutResolver.Resolve(target);

            if (!string.IsNullOrWhiteSpace(
                shortcut?.TargetPath))
            {
                target = shortcut.TargetPath;
            }
        }

        if (!Path.IsPathRooted(target) &&
            !target.Contains(':'))
        {
            target = AppDiscoveryService.FindApplication(
                target) ?? target;
        }

        return target;
    }
}


