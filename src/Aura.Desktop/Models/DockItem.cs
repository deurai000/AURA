using System.Windows.Media;

namespace Aura.Desktop.Models;

public sealed class DockItem
{
    public string Name { get; init; } = "";
    public string Target { get; init; } = "";
    public ImageSource? Icon { get; init; }
}