using Shared;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace TellerApp.Services;

public static class UDPClient
{
    public static async Task<string?> SearchForServer()
    {
        using var udp = new UdpClient();

        udp.EnableBroadcast = true;

        var packet = DiscoveryPacket.CreateDiscoverPacket();
        byte[] data = packet.ToBytes();

        await udp.SendAsync(
            data,
            data.Length,
            new IPEndPoint(IPAddress.Broadcast, 8888)
        );

        using var cts = new CancellationTokenSource(3000);

        var result = await udp.ReceiveAsync(cts.Token);

        var response = DiscoveryPacket.FromBytes(result.Buffer);

        if (response == null)
            return null;

        if (response.Command != DiscoveryCommand.INFO)
            return null;

        string ip = response.GetIpAddress().ToString();

        return $"https://{ip}:{response.Port}";
    }
}