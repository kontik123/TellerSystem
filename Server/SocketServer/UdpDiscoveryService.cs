using System.Net;
using System.Net.Sockets;
using Shared;
public class UdpDiscoveryService : BackgroundService
{
    private const int UdpPort = 8888;
    private const ushort ApiPort = 7062;

    protected override async Task ExecuteAsync(
        CancellationToken stoppingToken)
    {
        Logger.Log("========== UDP DISCOVERY SERVER START ==========");

        using var udp = new UdpClient(UdpPort);

        Logger.Log($"UdpClient bound to port {UdpPort}");
        Logger.Log($"broadcast : {IPAddress.Broadcast}");
        udp.EnableBroadcast = true;

        Logger.Log("Broadcast enabled");

        Logger.Log(
            $"UDP discovery server started on port {UdpPort}"
        );

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                Logger.Log("Waiting for UDP packet...");

                var result = await udp.ReceiveAsync(stoppingToken);

                Logger.Log(
                    $"Received UDP packet from {result.RemoteEndPoint}"
                );

                Logger.Log(
                    $"Raw bytes: {BitConverter.ToString(result.Buffer)}"
                );

                var packet =
                    DiscoveryPacket.FromBytes(result.Buffer);

                if (packet == null)
                {
                    Logger.Log("Packet checksum invalid");
                    continue;
                }

                Logger.Log(
                    $"Packet parsed | Command={packet.Command:X2}"
                );

                if (packet.Command != DiscoveryCommand.HI)
                {
                    Logger.Log(
                        $"Ignoring packet with invalid command {packet.Command:X2}"
                    );

                    continue;
                }

                Logger.Log("Valid HI packet received");

                var serverIp = GetLocalIpAddress();

                Logger.Log($"Selected local IP: {serverIp}");

                var response =
                    DiscoveryPacket.CreateServerInfoPacket(
                        serverIp,
                        ApiPort
                    );

                Logger.Log(
                    $"Response packet created | Command={response.Command:X2}"
                );

                var responseBytes = response.ToBytes();

                Logger.Log(
                    $"Response bytes: {BitConverter.ToString(responseBytes)}"
                );

                await udp.SendAsync(
                    responseBytes,
                    responseBytes.Length,
                    result.RemoteEndPoint
                );

                Logger.Log(
                    $"Sent server info to {result.RemoteEndPoint}"
                );

                Logger.Log(
                    $"Server info payload: {serverIp}:{ApiPort}"
                );
            }
            catch (OperationCanceledException)
            {
                Logger.Log(
                    "UDP discovery service cancellation requested"
                );

                break;
            }
            catch (SocketException ex)
            {
                Logger.Log(
                    $"SocketException: {ex}"
                );
            }
            catch (Exception ex)
            {
                Logger.Log(
                    $"General exception: {ex}"
                );
            }
        }

        Logger.Log(
            "========== UDP DISCOVERY SERVER STOPPED =========="
        );
    }

    private static IPAddress GetLocalIpAddress()
    {
        Logger.Log("Resolving local IP address...");

        var host = Dns.GetHostEntry(Dns.GetHostName());

        foreach (var ip in host.AddressList)
        {
            Logger.Log(
                $"Found address: {ip} | Family={ip.AddressFamily}"
            );

            if (ip.AddressFamily == AddressFamily.InterNetwork &&
                !IPAddress.IsLoopback(ip))
            {
                Logger.Log($"Using IPv4 address: {ip}");

                return ip;
            }
        }

        Logger.Log(
            "No external IPv4 found, returning loopback"
        );

        return IPAddress.Loopback;
    }
}