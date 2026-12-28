namespace Aura.Desktop.Spotlight.Models;

public sealed class FileSearchResult
{
    public string Name { get; init; } = string.Empty;

    public string Path { get; init; } = string.Empty;

    public bool IsFolder { get; init; }
}
