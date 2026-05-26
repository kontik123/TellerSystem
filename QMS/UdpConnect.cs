using System.Net;
using System.Net.Sockets;
using Shared;
namespace QMS;

public static class UDPClient
{
    public static async Task<string?> SearchForServer(int timeoutMs = 5000)
    {
        try
        {
            using var udp = new UdpClient();

            udp.EnableBroadcast = true;

            var packet = DiscoveryPacket.CreateDiscoverPacket();
            byte[] data = packet.ToBytes();

            using var cts = new CancellationTokenSource(timeoutMs);

            await udp.SendAsync(
                data,
                data.Length,
                new IPEndPoint(IPAddress.Parse("192.168.0.255"), 8888)
            );

            try
            {
                var result = await udp.ReceiveAsync(cts.Token);

                var response = DiscoveryPacket.FromBytes(result.Buffer);

                if (response == null)
                    return null;

                if (response.Command != DiscoveryCommand.INFO)
                    return null;

                string ip = response.GetIpAddress().ToString();

                return $"https://{ip}:{response.Port}/";
            }
            catch (OperationCanceledException)
            {
                return null;
            }
            catch (SocketException)
            {
                return null;
            }    
        } catch (Exception e)
        {
            return null;
        }
        
    }
}