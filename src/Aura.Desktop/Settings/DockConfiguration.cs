using System.Collections.Generic;
using Aura.Desktop.Models;

namespace Aura.Desktop.Settings;

public sealed class DockConfiguration
{
    public int SchemaVersion { get; set; } = 1;

    public List<DockItemConfig> Items { get; set; } = new();
}
