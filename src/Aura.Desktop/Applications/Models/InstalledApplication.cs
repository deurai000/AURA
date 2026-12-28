namespace Aura.Desktop.Applications.Models;

public enum ApplicationSource
{
    StartMenu,
    MicrosoftStore,
    Registry,
    RunningProcess,
    Manual
}

public sealed class InstalledApplication
{
    public string Id { get; init; } = string.Empty;

    public string Name { get; init; } = string.Empty;

    public string LaunchTarget { get; init; } = string.Empty;

    public string? ExecutablePath { get; init; }

    public string? IconPath { get; init; }

    public string? Publisher { get; init; }

    public string? AppUserModelId { get; init; }

    public ApplicationSource Source { get; init; }

    public bool IsRunning { get; set; }
}
