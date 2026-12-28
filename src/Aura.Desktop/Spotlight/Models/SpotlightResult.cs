using System.Windows.Media;

namespace Aura.Desktop.Spotlight.Models;

public sealed class SpotlightResult
{
    public string Name { get; init; } = string.Empty;

    public string Target { get; init; } = string.Empty;

    public ImageSource? Icon { get; init; }
}
