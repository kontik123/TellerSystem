using System.Net;
using System.Net.Sockets;
using Shared;
namespace TellerDisplay;

public static class UDPClient
{
    public static async Task<string?> SearchForServerIp()
    {
        using var udp = new UdpClient();

        udp.EnableBroadcast = true;

        var discoverPacket = DiscoveryPacket.CreateDiscoverPacket();
        byte[] data = discoverPacket.ToBytes();

        await udp.SendAsync(
            data,
            data.Length,
            new IPEndPoint(IPAddress.Broadcast, 8888)
        );

        using var cts = new CancellationTokenSource(3000);

        var result = await udp.ReceiveAsync(cts.Token);

        var responsePacket = DiscoveryPacket.FromBytes(result.Buffer);

        if (responsePacket == null)
            return null;

        if (responsePacket.Command != DiscoveryCommand.INFO)
            return null;

        return responsePacket.GetIpAddress().ToString();
    }
}