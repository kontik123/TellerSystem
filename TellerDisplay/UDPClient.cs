using System.Net;
using System.Net.Sockets;
using Shared;

namespace TellerDisplay;

public static class UDPClient
{
    public static async Task<string?> SearchForServerIp()
    {
        try
        {
            Logger.Log("========== UDP DISCOVERY START ==========");

            using var udp = new UdpClient();

            Logger.Log("UdpClient created");

            udp.EnableBroadcast = true;

            Logger.Log("Broadcast enabled");

            var discoverPacket =
                DiscoveryPacket.CreateDiscoverPacket();

            Logger.Log(
                $"Packet created | Command={discoverPacket.Command:X2}"
            );

            byte[] data = discoverPacket.ToBytes();

            Logger.Log(
                $"Packet bytes: {BitConverter.ToString(data)}"
            );

            var endpoint = new IPEndPoint(
                IPAddress.Parse("192.168.0.255"),
                8888
            );

            Logger.Log(
                $"Sending UDP broadcast to {endpoint}"
            );

            await udp.SendAsync(
                data,
                data.Length,
                endpoint
            );

            Logger.Log("UDP broadcast sent");

            using var cts =
                new CancellationTokenSource(10000);

            Logger.Log("Waiting for UDP response...");

            var result =
                await udp.ReceiveAsync(cts.Token);

            Logger.Log(
                $"Received UDP response from {result.RemoteEndPoint}"
            );

            Logger.Log(
                $"Response bytes: {BitConverter.ToString(result.Buffer)}"
            );

            var responsePacket =
                DiscoveryPacket.FromBytes(result.Buffer);

            if (responsePacket == null)
            {
                Logger.Log("Response packet invalid");
                return null;
            }

            Logger.Log(
                $"Packet parsed successfully | Command={responsePacket.Command:X2}"
            );

            if (responsePacket.Command != DiscoveryCommand.INFO)
            {
                Logger.Log(
                    $"Unexpected command: {responsePacket.Command:X2}"
                );

                return null;
            }

            string ip =
                responsePacket.GetIpAddress().ToString();

            Logger.Log($"Server IP = {ip}");

            Logger.Log($"Server Port = {responsePacket.Port}");

            Logger.Log(
                "========== UDP DISCOVERY SUCCESS =========="
            );

            return ip;
        }
        catch (OperationCanceledException)
        {
            Logger.Log(
                "UDP discovery timeout after 5 seconds"
            );

            return null;
        }
        catch (SocketException ex)
        {
            Logger.Log(
                $"SocketException: {ex}"
            );

            return null;
        }
        catch (Exception ex)
        {
            Logger.Log(
                $"General exception: {ex}"
            );

            return null;
        }
    }
}