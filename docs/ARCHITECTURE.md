# Архитектурын тайлбар

TellerSystem нь төв сервертэй, хэд хэдэн клиенттэй бүтэцтэй. Сервер өгөгдлийн сан болон бүх real-time харилцааг удирдаж, клиентүүд UDP discovery-ээр серверийг автоматаар олдог.

```mermaid
flowchart LR
    QMS["QMS\nДугаар авах"] -->|HTTPS API| Server["Server\nAPI + SignalR + Socket"]
    TellerApp["TellerApp\nТеллер"] -->|HTTPS API| Server
    Server -->|TCP 9000\nCALL packet| TellerDisplay["TellerDisplay\nДугаарын дэлгэц"]
    Server -->|SignalR\nCurrencyRateUpdated| ExchangeRateDisplay["ExchangeRateDisplay\nХаншийн дэлгэц"]
    Server -->|SQLite| DB[(Bank.db)]
    QMS -. UDP 8888 .-> Server
    TellerApp -. UDP 8888 .-> Server
    TellerDisplay -. UDP 8888 .-> Server
    ExchangeRateDisplay -. UDP 8888 .-> Server
```

## Гол бүрэлдэхүүн

- `Server/Program.cs` нь endpoint-уудыг бүртгэж, HTTPS pipeline-ийг тохируулна.
- `Server/Services.cs` нь dependency injection-д repository, queue service, socket server, UDP discovery service-үүдийг бүртгэнэ.
- `Server/QueueService/CustomerQueue.cs` нь дарааллын дугаар давхардахгүй байх болон 1-255 хүрээнд эргэлдэх логикийг барина.
- `Repository/DB.cs` нь SQLite connection string болон schema init SQL-ийг хадгална.
- `Shared/SocketPacket.cs` болон `Shared/UdpPacket.cs` нь сүлжээний fixed-size packet-уудыг byte array болгон хөрвүүлнэ.

## Өгөгдлийн сан

`Bank.db` нь дараах хүснэгтүүдтэй.

| Хүснэгт | Тайлбар |
| --- | --- |
| `CustomerQueue` | Хүлээгдэж буй болон дуудагдсан дугаарууд. |
| `Customer` | Харилцагчийн үндсэн мэдээлэл. |
| `Teller` | Теллерийн нэвтрэх мэдээлэл. |
| `CurrencyRate` | Валютын код болон ханш. |
| `Account` | Харилцагчийн данс, үлдэгдэл, үүсгэсэн огноо. |

## Хөгжүүлэх үед анхаарах зүйл

- Socket болон UDP packet-ийн `Size` өөрчлөгдвөл сервер, клиент, тестүүдийг хамтад нь шинэчилнэ.
- `Server` self-signed сертификат ашиглаж байгаа тул клиентүүд хөгжүүлэлтийн үед сертификатын шалгалтыг сулруулсан.
- `CustomerQueue` дугаарын хүрээ 1-255 тул display protocol-ийн byte хэмжээтэй уялдсан.
- Repository-үүд SQLite command parameter ашиглаж байгаа тул SQL текстэнд хэрэглэгчийн оролтыг шууд залгахгүй байх хэрэгтэй.

