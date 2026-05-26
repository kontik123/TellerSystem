namespace Shared;

/// <summary>
/// Дэлгэцийн TCP socket protocol-д ашиглагдах command byte-ууд.
/// </summary>
public static class SocketCommand
{
    public const byte HELLO = 0x01;
    public const byte HI    = 0x02;
    public const byte OK    = 0x03;
    public const byte CALL  = 0x04;
}

/// <summary>
/// Teller display-тэй солилцох 8 byte хэмжээтэй TCP packet.
/// Сүүлийн byte нь өмнөх бүх талбарын XOR checksum тул packet бүрэн, зөв ирсэн эсэхийг шалгана.
/// </summary>
public class SocketPacket
{
    /// <summary>
    /// TCP packet-ийн тогтмол byte хэмжээ.
    /// </summary>
    public const int Size = 8;

    /// <summary>
    /// Packet ямар үйлдэл илэрхийлж байгааг заана.
    /// </summary>
    public byte Command { get; set; }

    /// <summary>
    /// Дуудлага хүлээн авах дэлгэцийн дугаар.
    /// </summary>
    public byte DisplayId { get; set; }

    /// <summary>
    /// Дэлгэц дээр харуулах харилцагчийн дарааллын дугаар.
    /// </summary>
    public byte CustomerNumber { get; set; }

    /// <summary>
    /// Харилцагчийг дуудсан теллерийн дугаар.
    /// </summary>
    public byte TellerId { get; set; }

    /// <summary>
    /// HELLO handshake үед display зөв эсэхийг шалгах эхний түлхүүр byte.
    /// </summary>
    public byte Key1 { get; set; }

    /// <summary>
    /// HELLO handshake үед display зөв эсэхийг шалгах хоёр дахь түлхүүр byte.
    /// </summary>
    public byte Key2 { get; set; }

    /// <summary>
    /// HELLO handshake үед display зөв эсэхийг шалгах гурав дахь түлхүүр byte.
    /// </summary>
    public byte Key3 { get; set; }

    /// <summary>
    /// Объектыг socket-оор илгээх byte array хэлбэрт хөрвүүлнэ.
    /// </summary>
    /// <returns>Socket-оор илгээхэд бэлэн 8 byte хэмжээтэй packet.</returns>
    public byte[] ToBytes()
    {
        byte[] data = new byte[Size];

        data[0] = Command;
        data[1] = DisplayId;
        data[2] = CustomerNumber;
        data[3] = TellerId;
        data[4] = Key1;
        data[5] = Key2;
        data[6] = Key3;
        data[7] = CalculateChecksum(data);

        return data;
    }

    /// <summary>
    /// Byte array-г packet болгон уншина. Checksum эсвэл command буруу бол null буцаана.
    /// </summary>
    /// <param name="data">Socket-оор ирсэн 8 byte хэмжээтэй өгөгдөл.</param>
    /// <returns>Зөв packet бол <see cref="SocketPacket"/> объект, буруу бол null.</returns>
    public static SocketPacket? FromBytes(byte[] data)
    {
        if (!IsChecksumValid(data))
            return null;

        var packet = new SocketPacket
        {
            Command = data[0],
            DisplayId = data[1],
            CustomerNumber = data[2],
            TellerId = data[3],
            Key1 = data[4],
            Key2 = data[5],
            Key3 = data[6]
        };

        if (!packet.IsCommandValid())
            return null;

        return packet;
    }

    /// <summary>
    /// Packet-ийн эхний 7 byte дээр XOR хийж checksum тооцно.
    /// </summary>
    /// <param name="data">Checksum тооцох packet-ийн byte массив.</param>
    /// <returns>Тооцсон XOR checksum byte.</returns>
    public static byte CalculateChecksum(byte[] data)
    {
        byte checksum = 0;

        for (int i = 0; i < Size - 1; i++)
            checksum ^= data[i];

        return checksum;
    }

    /// <summary>
    /// Packet хэмжээ болон checksum зөв эсэхийг шалгана.
    /// </summary>
    /// <param name="data">Шалгах packet-ийн byte массив.</param>
    /// <returns>Packet зөв хэмжээтэй бөгөөд checksum таарч байвал true, бусад үед false.</returns>
    public static bool IsChecksumValid(byte[] data)
    {
        return data.Length == Size && data[7] == CalculateChecksum(data);
    }

    /// <summary>
    /// Protocol-д зөвшөөрөгдсөн command эсэхийг шалгана.
    /// </summary>
    /// <returns>Command нь зөвшөөрөгдсөн утгуудын нэг бол true, бусад үед false.</returns>
    public bool IsCommandValid()
    {
        return Command == SocketCommand.HELLO ||
               Command == SocketCommand.HI ||
               Command == SocketCommand.OK ||
               Command == SocketCommand.CALL;
    }
}
