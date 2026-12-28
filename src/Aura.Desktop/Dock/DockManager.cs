using Aura.Desktop.Applications.Icons;
using System;
using System.IO;
using System.Linq;
using System.Collections.ObjectModel;
using Aura.Desktop.Models;
using Aura.Desktop.Services;
using Aura.Desktop.Settings;

namespace Aura.Desktop.Dock;

public sealed class DockManager
{
    public ObservableCollection<DockItem> Items { get; }
        = new();

    public void Load()
    {
        Items.Clear();

        var configuration = ConfigurationService.Load();

        if (configuration is null)
        {
            RestoreDefaults();
            return;
        }

        foreach (var item in configuration.Items)
        {
            if (item is null ||
                string.IsNullOrWhiteSpace(item.Target))
                continue;

            AddItem(item);
        }
    }

    private void AddItem(DockItemConfig item)
    {
        Items.Add(new DockItem
        {
            Id = item.Id,
            Name = item.Name,
            Target = item.Target,
            IconPath = item.IconPath,
            Icon = ApplicationIconEngine.GetIcon(item.Name, item.Target, item.IconPath)
        });
    }

    public bool Pin(
        string name,
        string target,
        string? iconPath = null)
    {
        if (string.IsNullOrWhiteSpace(target))
            return false;

        var existing = Items.FirstOrDefault(item =>
            string.Equals(
                item.Target,
                target,
                StringComparison.OrdinalIgnoreCase));

        if (existing is not null)
        {
            if (existing.IsPinned)
                return false;

            existing.IsPinned = true;

            int destination =
                Items.Count(item => item.IsPinned) - 1;

            Items.Move(
                Items.IndexOf(existing),
                destination);

            Save();
            return true;
        }

        AddItem(new DockItemConfig
        {
            Name = name,
            Target = target,
            IconPath = iconPath
        });

        int last = Items.Count - 1;

        int pinnedIndex =
            Items.Count(item => item.IsPinned) - 1;

        if (last != pinnedIndex)
            Items.Move(last, pinnedIndex);

        Save();
        return true;
    }

    public void Unpin(string id)
    {
        var item = Items.FirstOrDefault(x => x.Id == id);

        if (item is null || !item.IsPinned)
            return;

        if (item.IsRunning)
        {
            item.IsPinned = false;

            Items.Move(
                Items.IndexOf(item),
                Items.Count - 1);
        }
        else
        {
            Items.Remove(item);
        }

        Save();
    }

    public void Move(int oldIndex, int newIndex)
    {
        if (oldIndex < 0 ||
            newIndex < 0 ||
            oldIndex >= Items.Count ||
            newIndex >= Items.Count ||
            oldIndex == newIndex)
            return;

        if (!Items[oldIndex].IsPinned ||
            !Items[newIndex].IsPinned)
            return;

        Items.Move(oldIndex, newIndex);
        Save();
    }

    public void Save()
    {
        var configuration = new DockConfiguration
        {
            Items = Items.Where(item => item.IsPinned).Select(item =>
                new DockItemConfig
                {
                    Id = item.Id,
                    Name = item.Name,
                    Target = item.Target,
                    IconPath = item.IconPath
                }).ToList()
        };

        ConfigurationService.Save(configuration);
    }

    public void RestoreDefaults()
    {
        Items.Clear();

        string windows = Environment.GetFolderPath(
            Environment.SpecialFolder.Windows);

        AddItem(new DockItemConfig
        {
            Name = "File Explorer",
            Target = Path.Combine(windows, "explorer.exe")
        });

        AddDefault("Command Prompt", "cmd.exe");
        AddDefault("Notepad", "notepad.exe");
        AddDefault("Calculator", "calc.exe");
        AddDefault("Task Manager", "Taskmgr.exe");
        AddDefault("Control Panel", "control.exe");

        AddItem(new DockItemConfig
        {
            Name = "Browser",
            Target = "https://www.google.com",
            IconPath = AppDiscoveryService.FindDefaultBrowser()
        });

        AddDefault("Visual Studio Code", "Code.exe");
        AddDefault("Microsoft Word", "WINWORD.EXE");
        AddDefault("Microsoft Excel", "EXCEL.EXE");

        AddItem(new DockItemConfig
        {
            Name = "Settings",
            Target = "ms-settings:",
            IconPath = Path.Combine(
                windows,
                "ImmersiveControlPanel",
                "SystemSettings.exe")
        });

        Save();
    }

    private void AddDefault(string name, string executable)
    {
        string? path =
            AppDiscoveryService.FindApplication(executable);

        if (path is null)
            return;

        AddItem(new DockItemConfig
        {
            Name = name,
            Target = path
        });
    }
}




