using System.Net;
namespace Shared;

/// <summary>
/// Сервер хайх UDP discovery protocol-ийн command byte-ууд.
/// </summary>
public static class DiscoveryCommand
{
    public const byte HI = 0x10;
    public const byte INFO = 0x11;
}

/// <summary>
/// Серверийн IP болон port-ыг дотоод сүлжээнд дамжуулах 8 byte UDP packet.
/// </summary>
public class DiscoveryPacket
{
    /// <summary>
    /// UDP discovery packet-ийн тогтмол byte хэмжээ.
    /// </summary>
    public const int Size = 8;

    /// <summary>
    /// Packet сервер хайх хүсэлт үү, серверийн мэдээлэл үү гэдгийг заана.
    /// </summary>
    public byte Command { get; set; }

    /// <summary>
    /// IPv4 хаягийн эхний byte.
    /// </summary>
    public byte Ip1 { get; set; }

    /// <summary>
    /// IPv4 хаягийн хоёр дахь byte.
    /// </summary>
    public byte Ip2 { get; set; }

    /// <summary>
    /// IPv4 хаягийн гурав дахь byte.
    /// </summary>
    public byte Ip3 { get; set; }

    /// <summary>
    /// IPv4 хаягийн дөрөв дэх byte.
    /// </summary>
    public byte Ip4 { get; set; }

    /// <summary>
    /// Серверийн HTTPS API ажиллаж буй port.
    /// </summary>
    public ushort Port { get; set; }

    /// <summary>
    /// Packet-ийг UDP-ээр илгээх byte array болгож хөрвүүлнэ.
    /// </summary>
    /// <returns>UDP-ээр илгээхэд бэлэн 8 byte хэмжээтэй packet.</returns>
    public byte[] ToBytes()
    {
        byte[] data = new byte[Size];

        data[0] = Command;
        data[1] = Ip1;
        data[2] = Ip2;
        data[3] = Ip3;
        data[4] = Ip4;

        data[5] = (byte)(Port >> 8);
        data[6] = (byte)(Port & 0xFF);

        data[7] = CalculateChecksum(data);

        return data;
    }

    /// <summary>
    /// UDP-ээр ирсэн byte array-г packet болгон уншина. Checksum буруу бол null буцаана.
    /// </summary>
    /// <param name="data">UDP-ээр ирсэн 8 byte хэмжээтэй өгөгдөл.</param>
    /// <returns>Зөв packet бол <see cref="DiscoveryPacket"/> объект, checksum буруу бол null.</returns>
    public static DiscoveryPacket? FromBytes(byte[] data)
    {
        if (!IsChecksumValid(data))
            return null;

        ushort port = (ushort)((data[5] << 8) | data[6]);

        return new DiscoveryPacket
        {
            Command = data[0],
            Ip1 = data[1],
            Ip2 = data[2],
            Ip3 = data[3],
            Ip4 = data[4],
            Port = port
        };
    }

    /// <summary>
    /// Packet-д хадгалсан дөрвөн byte-оос IPv4 хаяг үүсгэнэ.
    /// </summary>
    /// <returns>Packet-ийн Ip1-Ip4 талбараас үүсгэсэн IPv4 хаяг.</returns>
    public IPAddress GetIpAddress()
    {
        return new IPAddress(new byte[]
        {
            Ip1,
            Ip2,
            Ip3,
            Ip4
        });
    }

    /// <summary>
    /// Клиентээс сервер хайх broadcast packet үүсгэнэ.
    /// </summary>
    /// <returns>HI command-той, IP болон port хоосон discovery packet.</returns>
    public static DiscoveryPacket CreateDiscoverPacket()
    {
        return new DiscoveryPacket
        {
            Command = DiscoveryCommand.HI,
            Ip1 = 0,
            Ip2 = 0,
            Ip3 = 0,
            Ip4 = 0,
            Port = 0
        };
    }

    /// <summary>
    /// Сервер өөрийн IP болон API port-ыг буцаах response packet үүсгэнэ.
    /// </summary>
    /// <param name="ip">Клиентэд буцаах серверийн IPv4 хаяг.</param>
    /// <param name="port">Клиент холбогдох серверийн HTTPS API port.</param>
    /// <returns>INFO command-той, серверийн IP болон port агуулсан discovery packet.</returns>
    public static DiscoveryPacket CreateServerInfoPacket(
        IPAddress ip,
        ushort port)
    {
        var bytes = ip.GetAddressBytes();

        return new DiscoveryPacket
        {
            Command = DiscoveryCommand.INFO, 
            Ip1 = bytes[0],
            Ip2 = bytes[1],
            Ip3 = bytes[2],
            Ip4 = bytes[3],
            Port = port
        };
    }

    /// <summary>
    /// Packet-ийн эхний 7 byte дээр XOR хийж checksum тооцно.
    /// </summary>
    /// <param name="data">Checksum тооцох packet-ийн byte массив.</param>
    /// <returns>Тооцсон XOR checksum byte.</returns>
    private static byte CalculateChecksum(byte[] data)
    {
        byte checksum = 0;

        for (int i = 0; i < Size - 1; i++)
        {
            checksum ^= data[i];
        }

        return checksum;
    }

    /// <summary>
    /// Packet хэмжээ болон checksum зөв эсэхийг шалгана.
    /// </summary>
    /// <param name="data">Шалгах packet-ийн byte массив.</param>
    /// <returns>Packet зөв хэмжээтэй бөгөөд checksum таарч байвал true, бусад үед false.</returns>
    private static bool IsChecksumValid(byte[] data)
    {
        if (data.Length != Size)
            return false;

        return data[7] == CalculateChecksum(data);
    }
}
