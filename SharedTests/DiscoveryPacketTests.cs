using System.Net;
using Shared;

namespace SharedTests;

public class DiscoveryPacketTests
{
    [Fact]
    public void CreateDiscoverPacket_HasHiCommandAndZeroIpAndPort()
    {
        var packet = DiscoveryPacket.CreateDiscoverPacket();
        Assert.Equal(DiscoveryCommand.HI, packet.Command);
        Assert.Equal(0, packet.Ip1);
        Assert.Equal(0, packet.Ip2);
        Assert.Equal(0, packet.Ip3);
        Assert.Equal(0, packet.Ip4);
        Assert.Equal(0, packet.Port);
    }

    [Fact]
    public void ToBytes_ProducesEightBytes()
    {
        var bytes = DiscoveryPacket.CreateDiscoverPacket().ToBytes();
        Assert.Equal(8, bytes.Length);
    }

    [Fact]
    public void ToBytes_FromBytes_RoundTrip_PreservesIpAndPort()
    {
        var ip = IPAddress.Parse("192.168.1.100");
        var packet = DiscoveryPacket.CreateServerInfoPacket(ip, 7062);
        var restored = DiscoveryPacket.FromBytes(packet.ToBytes());

        Assert.NotNull(restored);
        Assert.Equal(DiscoveryCommand.INFO, restored.Command);
        Assert.Equal("192.168.1.100", restored.GetIpAddress().ToString());
        Assert.Equal(7062, restored.Port);
    }

    [Fact]
    public void CreateServerInfoPacket_EncodesIpOctetsCorrectly()
    {
        var ip = IPAddress.Parse("10.20.30.40");
        var packet = DiscoveryPacket.CreateServerInfoPacket(ip, 9000);
        Assert.Equal(10, packet.Ip1);
        Assert.Equal(20, packet.Ip2);
        Assert.Equal(30, packet.Ip3);
        Assert.Equal(40, packet.Ip4);
    }

    [Fact]
    public void Port_IsEncodedHighByteFirst()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(IPAddress.Loopback, 0x1F4E);
        var bytes = packet.ToBytes();
        Assert.Equal(0x1F, bytes[5]);
        Assert.Equal(0x4E, bytes[6]);
    }

    [Fact]
    public void Port_MaxValue_RoundTrip()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(IPAddress.Loopback, 65535);
        var restored = DiscoveryPacket.FromBytes(packet.ToBytes());
        Assert.NotNull(restored);
        Assert.Equal(65535, restored.Port);
    }

    [Fact]
    public void Port_Zero_RoundTrip()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(IPAddress.Loopback, 0);
        var restored = DiscoveryPacket.FromBytes(packet.ToBytes());
        Assert.NotNull(restored);
        Assert.Equal(0, restored.Port);
    }

    [Fact]
    public void FromBytes_BadChecksum_ReturnsNull()
    {
        var bytes = DiscoveryPacket.CreateDiscoverPacket().ToBytes();
        bytes[7] ^= 0xFF;
        Assert.Null(DiscoveryPacket.FromBytes(bytes));
    }

    [Fact]
    public void FromBytes_TooShort_ReturnsNull()
    {
        Assert.Null(DiscoveryPacket.FromBytes(new byte[4]));
    }

    [Fact]
    public void FromBytes_EmptyArray_ReturnsNull()
    {
        Assert.Null(DiscoveryPacket.FromBytes([]));
    }

    [Fact]
    public void GetIpAddress_ReturnsCorrectIp()
    {
        var ip = IPAddress.Parse("172.16.254.1");
        var packet = DiscoveryPacket.CreateServerInfoPacket(ip, 7062);
        Assert.Equal("172.16.254.1", packet.GetIpAddress().ToString());
    }

    [Fact]
    public void GetIpAddress_LoopbackAddress_ReturnsLoopback()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(IPAddress.Loopback, 8888);
        Assert.Equal("127.0.0.1", packet.GetIpAddress().ToString());
    }

    [Fact]
    public void DiscoverPacket_ToBytes_HasValidChecksum()
    {
        var bytes = DiscoveryPacket.CreateDiscoverPacket().ToBytes();
        byte checksum = 0;
        for (int i = 0; i < 7; i++) checksum ^= bytes[i];
        Assert.Equal(checksum, bytes[7]);
    }

    [Fact]
    public void ServerInfoPacket_HasInfoCommand()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(IPAddress.Loopback, 7062);
        Assert.Equal(DiscoveryCommand.INFO, packet.Command);
    }
}
