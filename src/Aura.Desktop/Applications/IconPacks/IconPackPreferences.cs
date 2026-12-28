namespace Aura.Desktop.Applications.IconPacks;

public sealed class IconPackPreferences
{
    public int SchemaVersion { get; set; } = 1;

    public string ActivePack { get; set; } = "macOS";

    public bool EnableImportedIcons { get; set; } = true;
}
