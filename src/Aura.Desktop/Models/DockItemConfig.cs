namespace Aura.Desktop.Models;

public sealed class DockItemConfig
{
    public string Id { get; set; } =
        System.Guid.NewGuid().ToString("N");

    public string Name { get; set; } = string.Empty;

    public string Target { get; set; } = string.Empty;

    public string? IconPath { get; set; }
}
