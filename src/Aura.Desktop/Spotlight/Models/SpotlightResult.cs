using System.Windows.Media;

namespace Aura.Desktop.Spotlight.Models;

public enum SpotlightResultType
{
    Application,
    File,
    Folder,
    Calculation,
    Command
}

public sealed class SpotlightResult
{
    public string Name { get; init; } = string.Empty;

    public string Target { get; init; } = string.Empty;

    public string Description { get; init; } = "Application";

    public SpotlightResultType Type { get; init; } =
        SpotlightResultType.Application;

    public ImageSource? Icon { get; init; }
}
