namespace Aura.Desktop.Applications.Models;

public sealed class RunningApplication
{
    public int ProcessId { get; init; }

    public string Name { get; init; } = string.Empty;

    public string ExecutablePath { get; init; } = string.Empty;

    public string WindowTitle { get; init; } = string.Empty;

    public nint WindowHandle { get; init; }
}
