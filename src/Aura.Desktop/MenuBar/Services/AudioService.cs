using System;
using NAudio.CoreAudioApi;

namespace Aura.Desktop.MenuBar.Services;

public sealed class AudioService : IDisposable
{
    private readonly MMDeviceEnumerator _enumerator = new();

    private MMDevice? _device;
    private bool _disposed;

    public event Action? AudioChanged;

    public bool IsAvailable => _device is not null;

    public string DeviceName =>
        _device?.FriendlyName ?? "No audio device";

    public int Volume =>
        _device is null
            ? 0
            : (int)Math.Round(
                _device.AudioEndpointVolume
                    .MasterVolumeLevelScalar * 100);

    public bool IsMuted =>
        _device?.AudioEndpointVolume.Mute ?? false;

    public void Connect()
    {
        Disconnect();

        try
        {
            _device = _enumerator.GetDefaultAudioEndpoint(
                DataFlow.Render,
                Role.Multimedia);

            _device.AudioEndpointVolume.OnVolumeNotification +=
                OnVolumeNotification;
        }
        catch
        {
            Disconnect();
        }
    }

    public void SetVolume(int value)
    {
        if (_device is null)
            return;

        value = Math.Clamp(value, 0, 100);

        _device.AudioEndpointVolume.MasterVolumeLevelScalar =
            value / 100f;
    }

    public void ToggleMute()
    {
        if (_device is null)
            return;

        _device.AudioEndpointVolume.Mute =
            !_device.AudioEndpointVolume.Mute;
    }

    private void OnVolumeNotification(
        AudioVolumeNotificationData data)
    {
        AudioChanged?.Invoke();
    }

    private void Disconnect()
    {
        if (_device is null)
            return;

        _device.AudioEndpointVolume.OnVolumeNotification -=
            OnVolumeNotification;

        _device.Dispose();
        _device = null;
    }

    public void Dispose()
    {
        if (_disposed)
            return;

        _disposed = true;

        Disconnect();
        _enumerator.Dispose();
    }
}
