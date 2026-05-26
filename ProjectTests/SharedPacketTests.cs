using System.Net;
using System.Net.Sockets;
using System.Reflection;
using Shared;

namespace QMSTests;

public class SharedPacketTests
{
    [Fact]
    public void DiscoveryPacket_RoundTripsServerInfo()
    {
        var packet = DiscoveryPacket.CreateServerInfoPacket(
            IPAddress.Parse("192.168.1.24"),
            7062
        );

        byte[] bytes = packet.ToBytes();
        var parsed = DiscoveryPacket.FromBytes(bytes);

        Assert.NotNull(parsed);
        Assert.Equal(DiscoveryCommand.INFO, parsed.Command);
        Assert.Equal(192, parsed.Ip1);
        Assert.Equal(168, parsed.Ip2);
        Assert.Equal(1, parsed.Ip3);
        Assert.Equal(24, parsed.Ip4);
        Assert.Equal((ushort)7062, parsed.Port);
        Assert.Equal("192.168.1.24", parsed.GetIpAddress().ToString());
    }

    [Fact]
    public void DiscoveryPacket_CreatesDiscoverPacket()
    {
        var packet = DiscoveryPacket.CreateDiscoverPacket();

        Assert.Equal(DiscoveryCommand.HI, packet.Command);
        Assert.Equal(0, packet.Ip1);
        Assert.Equal(0, packet.Ip2);
        Assert.Equal(0, packet.Ip3);
        Assert.Equal(0, packet.Ip4);
        Assert.Equal(0, packet.Port);
        var parsed = DiscoveryPacket.FromBytes(packet.ToBytes());
        Assert.NotNull(parsed);
        Assert.Equal(packet.Command, parsed.Command);
        Assert.Equal(packet.Ip1, parsed.Ip1);
        Assert.Equal(packet.Ip2, parsed.Ip2);
        Assert.Equal(packet.Ip3, parsed.Ip3);
        Assert.Equal(packet.Ip4, parsed.Ip4);
        Assert.Equal(packet.Port, parsed.Port);
    }

    [Fact]
    public void DiscoveryPacket_RejectsInvalidBytes()
    {
        Assert.Null(DiscoveryPacket.FromBytes(new byte[] { 1, 2, 3 }));

        byte[] bytes = DiscoveryPacket
            .CreateServerInfoPacket(IPAddress.Loopback, 7062)
            .ToBytes();
        bytes[7] ^= 0xFF;

        Assert.Null(DiscoveryPacket.FromBytes(bytes));
    }

    [Theory]
    [InlineData(SocketCommand.HELLO)]
    [InlineData(SocketCommand.HI)]
    [InlineData(SocketCommand.OK)]
    [InlineData(SocketCommand.CALL)]
    public void SocketPacket_RoundTripsValidCommands(byte command)
    {
        var packet = new Shared.SocketPacket
        {
            Command = command,
            DisplayId = 2,
            CustomerNumber = 25,
            TellerId = 4,
            Key1 = 0x12,
            Key2 = 0x34,
            Key3 = 0x56
        };

        byte[] bytes = packet.ToBytes();
        var parsed = Shared.SocketPacket.FromBytes(bytes);

        Assert.True(packet.IsCommandValid());
        Assert.True(Shared.SocketPacket.IsChecksumValid(bytes));
        Assert.Equal(Shared.SocketPacket.CalculateChecksum(bytes), bytes[7]);
        Assert.NotNull(parsed);
        Assert.Equal(command, parsed.Command);
        Assert.Equal(packet.DisplayId, parsed.DisplayId);
        Assert.Equal(packet.CustomerNumber, parsed.CustomerNumber);
        Assert.Equal(packet.TellerId, parsed.TellerId);
        Assert.Equal(packet.Key1, parsed.Key1);
        Assert.Equal(packet.Key2, parsed.Key2);
        Assert.Equal(packet.Key3, parsed.Key3);
    }

    [Fact]
    public void SocketPacket_RejectsInvalidChecksumAndCommand()
    {
        Assert.False(Shared.SocketPacket.IsChecksumValid(new byte[] { 1, 2, 3 }));
        Assert.Null(Shared.SocketPacket.FromBytes(new byte[] { 1, 2, 3 }));

        var invalidCommand = new Shared.SocketPacket { Command = 0xFF };
        Assert.False(invalidCommand.IsCommandValid());
        Assert.Null(Shared.SocketPacket.FromBytes(invalidCommand.ToBytes()));

        byte[] bytes = new Shared.SocketPacket
        {
            Command = SocketCommand.OK
        }.ToBytes();
        bytes[7] ^= 0xFF;

        Assert.Null(Shared.SocketPacket.FromBytes(bytes));
    }

    [Fact]
    public async Task SocketPacket_CanBeReadWhenTcpStreamArrivesInTwoParts()
    {
        var packet = new global::SocketPacket
        {
            Command = global::SocketCommand.CALL,
            DisplayId = 3,
            CustomerNumber = 42,
            TellerId = 7
        };
        byte[] bytes = packet.ToBytes();

        using var listener = new TcpListener(IPAddress.Loopback, 0);
        listener.Start();
        int port = ((IPEndPoint)listener.LocalEndpoint).Port;

        Task<TcpClient> acceptTask = listener.AcceptTcpClientAsync();

        using var client = new TcpClient();
        await client.ConnectAsync(IPAddress.Loopback, port);
        using TcpClient serverClient = await acceptTask;
        await using NetworkStream serverStream = serverClient.GetStream();
        await using NetworkStream clientStream = client.GetStream();

        Task<byte[]> readTask = InvokeServerReadExactlyAsync(
            serverStream,
            global::SocketPacket.Size
        );

        await clientStream.WriteAsync(bytes.AsMemory(0, 3));
        await clientStream.FlushAsync();
        await Task.Delay(50);
        await clientStream.WriteAsync(bytes.AsMemory(3));
        await clientStream.FlushAsync();

        byte[] received = await readTask;
        var parsed = global::SocketPacket.FromBytes(received);

        Assert.Equal(bytes, received);
        Assert.NotNull(parsed);
        Assert.Equal(packet.Command, parsed.Command);
        Assert.Equal(packet.DisplayId, parsed.DisplayId);
        Assert.Equal(packet.CustomerNumber, parsed.CustomerNumber);
        Assert.Equal(packet.TellerId, parsed.TellerId);
    }

    private static Task<byte[]> InvokeServerReadExactlyAsync(
        NetworkStream stream,
        int size)
    {
        MethodInfo method = typeof(global::SocketServer).GetMethod(
            "ReadExactlyAsync",
            BindingFlags.NonPublic | BindingFlags.Static
        ) ?? throw new MissingMethodException(
            typeof(global::SocketServer).FullName,
            "ReadExactlyAsync"
        );

        return (Task<byte[]>)method.Invoke(
            null,
            new object[] { stream, size, CancellationToken.None }
        )!;
    }
}
