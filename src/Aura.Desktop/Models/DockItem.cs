using System;
using System.ComponentModel;
using System.Windows.Media;

namespace Aura.Desktop.Models;

public sealed class DockItem : INotifyPropertyChanged
{
    public string Id { get; init; } =
        Guid.NewGuid().ToString("N");

    public string Name { get; init; } = string.Empty;

    public string Target { get; init; } = string.Empty;

    public string? IconPath { get; init; }

    public ImageSource? Icon { get; init; }

    private bool _isPinned = true;

    public bool IsPinned
    {
        get => _isPinned;
        set
        {
            if (_isPinned == value)
                return;

            _isPinned = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(IsPinned)));
        }
    }

    private bool _isRunning;

    public bool IsRunning
    {
        get => _isRunning;
        set
        {
            if (_isRunning == value)
                return;

            _isRunning = value;

            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(
                    nameof(IsRunning)));
        }
    }

    public nint WindowHandle { get; set; }

    public event PropertyChangedEventHandler?
        PropertyChanged;
}

