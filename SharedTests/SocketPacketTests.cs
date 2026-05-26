using Shared;

namespace SharedTests;

public class SocketPacketTests
{
    [Fact]
    public void ToBytes_ProducesEightBytes()
    {
        var packet = new SocketPacket { Command = SocketCommand.HELLO, DisplayId = 1 };
        Assert.Equal(8, packet.ToBytes().Length);
    }

    [Fact]
    public void ToBytes_LastByteIsChecksum()
    {
        var packet = new SocketPacket
        {
            Command = SocketCommand.HELLO,
            DisplayId = 1,
            CustomerNumber = 2,
            TellerId = 3,
            Key1 = 0x12,
            Key2 = 0x34,
            Key3 = 0x56
        };
        var bytes = packet.ToBytes();
        Assert.Equal(SocketPacket.CalculateChecksum(bytes), bytes[7]);
    }

    [Fact]
    public void FromBytes_RoundTrip_PreservesAllFields()
    {
        var original = new SocketPacket
        {
            Command = SocketCommand.CALL,
            DisplayId = 2,
            CustomerNumber = 42,
            TellerId = 5,
            Key1 = 0x12,
            Key2 = 0x34,
            Key3 = 0x56
        };
        var restored = SocketPacket.FromBytes(original.ToBytes());

        Assert.NotNull(restored);
        Assert.Equal(SocketCommand.CALL, restored.Command);
        Assert.Equal(2, restored.DisplayId);
        Assert.Equal(42, restored.CustomerNumber);
        Assert.Equal(5, restored.TellerId);
        Assert.Equal(0x12, restored.Key1);
        Assert.Equal(0x34, restored.Key2);
        Assert.Equal(0x56, restored.Key3);
    }

    [Fact]
    public void FromBytes_BadChecksum_ReturnsNull()
    {
        var bytes = new SocketPacket { Command = SocketCommand.OK }.ToBytes();
        bytes[7] ^= 0xFF;
        Assert.Null(SocketPacket.FromBytes(bytes));
    }

    [Fact]
    public void FromBytes_WrongLength_ReturnsNull()
    {
        Assert.Null(SocketPacket.FromBytes(new byte[5]));
    }

    [Fact]
    public void FromBytes_EmptyArray_ReturnsNull()
    {
        Assert.Null(SocketPacket.FromBytes([]));
    }

    [Fact]
    public void IsChecksumValid_CorrectChecksum_ReturnsTrue()
    {
        var bytes = new SocketPacket { Command = SocketCommand.HI, DisplayId = 3 }.ToBytes();
        Assert.True(SocketPacket.IsChecksumValid(bytes));
    }

    [Fact]
    public void IsChecksumValid_CorruptedPayload_ReturnsFalse()
    {
        var bytes = new SocketPacket { Command = SocketCommand.HI }.ToBytes();
        bytes[0] ^= 0x01;
        Assert.False(SocketPacket.IsChecksumValid(bytes));
    }

    [Fact]
    public void IsChecksumValid_WrongLength_ReturnsFalse()
    {
        Assert.False(SocketPacket.IsChecksumValid(new byte[7]));
    }

    [Theory]
    [InlineData(0x01)] // HELLO
    [InlineData(0x02)] // HI
    [InlineData(0x03)] // OK
    [InlineData(0x04)] // CALL
    public void IsCommandValid_KnownCommands_ReturnTrue(byte cmd)
    {
        Assert.True(new SocketPacket { Command = cmd }.IsCommandValid());
    }

    [Fact]
    public void IsCommandValid_UnknownCommand_ReturnsFalse()
    {
        Assert.False(new SocketPacket { Command = 0xFF }.IsCommandValid());
    }

    [Fact]
    public void CalculateChecksum_IsXorOfFirst7Bytes()
    {
        var bytes = new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x00 };
        byte expected = (byte)(0x01 ^ 0x02 ^ 0x03 ^ 0x04 ^ 0x05 ^ 0x06 ^ 0x07);
        Assert.Equal(expected, SocketPacket.CalculateChecksum(bytes));
    }

    [Fact]
    public void CalculateChecksum_AllZeroPayload_IsZero()
    {
        Assert.Equal(0, SocketPacket.CalculateChecksum(new byte[8]));
    }

    [Fact]
    public void FromBytes_InvalidCommand_WithValidChecksum_ReturnsNull()
    {
        var bytes = new byte[8];
        bytes[0] = 0xAB;
        bytes[7] = SocketPacket.CalculateChecksum(bytes);
        Assert.Null(SocketPacket.FromBytes(bytes));
    }

    [Fact]
    public void HelloPacket_RoundTrip_CommandIsHello()
    {
        var packet = new SocketPacket
        {
            Command = SocketCommand.HELLO,
            DisplayId = 1,
            Key1 = 0x12,
            Key2 = 0x34,
            Key3 = 0x56
        };
        var restored = SocketPacket.FromBytes(packet.ToBytes());
        Assert.NotNull(restored);
        Assert.Equal(SocketCommand.HELLO, restored.Command);
    }

    [Fact]
    public void CallPacket_MaxValues_RoundTrip()
    {
        var packet = new SocketPacket
        {
            Command = SocketCommand.CALL,
            DisplayId = 255,
            CustomerNumber = 255,
            TellerId = 255
        };
        var restored = SocketPacket.FromBytes(packet.ToBytes());
        Assert.NotNull(restored);
        Assert.Equal(255, restored.CustomerNumber);
        Assert.Equal(255, restored.TellerId);
    }
}
