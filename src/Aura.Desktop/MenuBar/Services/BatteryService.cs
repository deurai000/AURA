using System;
using System.Runtime.InteropServices;

namespace Aura.Desktop.MenuBar.Services;

public static class BatteryService
{
    [StructLayout(LayoutKind.Sequential)]
    private struct SystemPowerStatus
    {
        public byte ACLineStatus;
        public byte BatteryFlag;
        public byte BatteryLifePercent;
        public byte SystemStatusFlag;
        public uint BatteryLifeTime;
        public uint BatteryFullLifeTime;
    }

    [DllImport("kernel32.dll", SetLastError = true)]
    [return: MarshalAs(UnmanagedType.Bool)]
    private static extern bool GetSystemPowerStatus(
        out SystemPowerStatus status);

    public static BatteryStatus Read()
    {
        if (!GetSystemPowerStatus(out var status))
            return new BatteryStatus(false, null, false, false);

        bool hasBattery =
            status.BatteryFlag != 255 &&
            (status.BatteryFlag & 128) == 0;

        int? percentage =
            status.BatteryLifePercent <= 100
                ? status.BatteryLifePercent
                : null;

        bool pluggedIn = status.ACLineStatus == 1;

        bool charging =
            status.BatteryFlag != 255 &&
            (status.BatteryFlag & 8) != 0;

        return new BatteryStatus(
            hasBattery,
            percentage,
            pluggedIn,
            charging);
    }
}

public sealed record BatteryStatus(
    bool HasBattery,
    int? Percentage,
    bool IsPluggedIn,
    bool IsCharging);
