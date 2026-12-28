using System;
using System.Linq;
using System.Net.NetworkInformation;

namespace Aura.Desktop.MenuBar.Services;

public static class NetworkService
{
    public static NetworkStatus Read()
    {
        try
        {
            var interfaces = NetworkInterface
                .GetAllNetworkInterfaces()
                .Where(adapter =>
                    adapter.OperationalStatus ==
                        OperationalStatus.Up &&
                    adapter.NetworkInterfaceType !=
                        NetworkInterfaceType.Loopback &&
                    adapter.NetworkInterfaceType !=
                        NetworkInterfaceType.Tunnel)
                .ToArray();

            bool wifi = interfaces.Any(adapter =>
                adapter.NetworkInterfaceType ==
                    NetworkInterfaceType.Wireless80211);

            bool ethernet = interfaces.Any(adapter =>
                adapter.NetworkInterfaceType ==
                    NetworkInterfaceType.Ethernet ||
                adapter.NetworkInterfaceType ==
                    NetworkInterfaceType.GigabitEthernet);

            return new NetworkStatus(
                NetworkInterface.GetIsNetworkAvailable(),
                wifi,
                ethernet);
        }
        catch
        {
            return new NetworkStatus(false, false, false);
        }
    }
}

public sealed record NetworkStatus(
    bool IsConnected,
    bool HasWifi,
    bool HasEthernet);
