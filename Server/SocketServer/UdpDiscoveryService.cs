using System.Net;
using System.Net.Sockets;
using Shared;

public class UdpDiscoveryService : BackgroundService
{
    private const int UdpPort = 8888;
    private const ushort ApiPort = 7062;

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        using var udp = new UdpClient(UdpPort);
        udp.EnableBroadcast = true;

        Console.WriteLine($"UDP discovery server started on port {UdpPort}");

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = await udp.ReceiveAsync(stoppingToken);

                var packet = DiscoveryPacket.FromBytes(result.Buffer);

                if (packet == null)
                    continue;

                if (packet.Command != DiscoveryCommand.HI)
                    continue;

                var serverIp = GetLocalIpAddress();

                var response = DiscoveryPacket.CreateServerInfoPacket(
                    serverIp,
                    ApiPort
                );

                var responseBytes = response.ToBytes();

                await udp.SendAsync(
                    responseBytes,
                    responseBytes.Length,
                    result.RemoteEndPoint
                );

                Console.WriteLine($"Sent server info: {serverIp}:{ApiPort}");
            }
            catch (OperationCanceledException)
            {
                break;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"UDP discovery error: {ex.Message}");
            }
        }
    }

    private static IPAddress GetLocalIpAddress()
    {
        var host = Dns.GetHostEntry(Dns.GetHostName());

        foreach (var ip in host.AddressList)
        {
            if (ip.AddressFamily == AddressFamily.InterNetwork &&
                !IPAddress.IsLoopback(ip))
            {
                return ip;
            }
        }

        return IPAddress.Loopback;
    }
}