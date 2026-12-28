using System;
using System.Windows.Media;

namespace Aura.Desktop.Models;

public sealed class DockItem
{
    public string Id { get; init; } =
        Guid.NewGuid().ToString("N");

    public string Name { get; init; } = string.Empty;

    public string Target { get; init; } = string.Empty;

    public string? IconPath { get; init; }

    public ImageSource? Icon { get; init; }
}
