namespace QMSTests;

public class ServerPacketTests
{
    [Theory]
    [InlineData(global::SocketCommand.HELLO)]
    [InlineData(global::SocketCommand.HI)]
    [InlineData(global::SocketCommand.OK)]
    [InlineData(global::SocketCommand.CALL)]
    public void SocketPacket_RoundTripsValidCommands(byte command)
    {
        var packet = new global::SocketPacket
        {
            Command = command,
            DisplayId = 3,
            CustomerNumber = 44,
            TellerId = 9,
            Key1 = 0x12,
            Key2 = 0x34,
            Key3 = 0x56
        };

        byte[] bytes = packet.ToBytes();
        var parsed = global::SocketPacket.FromBytes(bytes);

        Assert.True(packet.IsCommandValid());
        Assert.True(global::SocketPacket.IsChecksumValid(bytes));
        Assert.Equal(global::SocketPacket.CalculateChecksum(bytes), bytes[7]);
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
        Assert.False(global::SocketPacket.IsChecksumValid(new byte[] { 1, 2, 3 }));
        Assert.Null(global::SocketPacket.FromBytes(new byte[] { 1, 2, 3 }));

        var invalidCommand = new global::SocketPacket { Command = 0xFF };
        Assert.False(invalidCommand.IsCommandValid());
        Assert.Null(global::SocketPacket.FromBytes(invalidCommand.ToBytes()));

        byte[] bytes = new global::SocketPacket
        {
            Command = global::SocketCommand.OK
        }.ToBytes();
        bytes[7] ^= 0xFF;

        Assert.Null(global::SocketPacket.FromBytes(bytes));
    }
}
