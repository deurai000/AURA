namespace Aura.Desktop.Applications.Models;

public sealed class ShortcutInformation
{
    public string ShortcutPath { get; init; } = string.Empty;

    public string TargetPath { get; init; } = string.Empty;

    public string Arguments { get; init; } = string.Empty;

    public string IconLocation { get; init; } = string.Empty;

    public string WorkingDirectory { get; init; } = string.Empty;

    public string Description { get; init; } = string.Empty;
}
