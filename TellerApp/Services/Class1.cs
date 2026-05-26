using Shared;
using System;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;

namespace TellerApp.Services;

public static class UDPClient
{
    public static async Task<string?> SearchForServer()
    {
        try
        {
            Logger.Log("========== UDP DISCOVERY Client START ==========");
            using var udp = new UdpClient();

            udp.EnableBroadcast = true;
            Logger.Log("Broadcast enabled");
            var packet = DiscoveryPacket.CreateDiscoverPacket();
            byte[] data = packet.ToBytes();
            Logger.Log($"{IPAddress.Broadcast}");

            await udp.SendAsync(
                data,
                data.Length,
                new IPEndPoint(IPAddress.Parse("192.168.0.255"), 8888)
            );
            Logger.Log("UDP broadcast sent");
            
            Logger.Log("Waiting for UDP response...");
            using var cts = new CancellationTokenSource(3000);
            
            var result = await udp.ReceiveAsync(cts.Token);
            Logger.Log(
                $"Received UDP response from {result.RemoteEndPoint}"
            );
            var response = DiscoveryPacket.FromBytes(result.Buffer);
            Logger.Log(
                $"Response bytes: {BitConverter.ToString(result.Buffer)}"
            );

            if (response == null) {
                Logger.Log("Response packet invalid");
                return null;
            }
            
            if (response.Command != DiscoveryCommand.INFO)
                return null;

            string ip = response.GetIpAddress().ToString();
            Logger.Log("Something Wrong");
            return $"https://{ip}:{response.Port}";    
        } catch (Exception e)
        {
            Logger.Log("Something wrong");
            return "https://10.12.115.186:7062";
        }
    }
}