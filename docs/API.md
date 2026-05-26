# API болон protocol-ийн баримт

Энэ баримт нь `Server` төслийн HTTP endpoint, SignalR hub, UDP/TCP packet-ийн үүргийг товч тайлбарлана.

## HTTP API

| Method | Path | Тайлбар |
| --- | --- | --- |
| `GET` | `/db/init` | SQLite хүснэгтүүд болон index-үүдийг үүсгэнэ. |
| `GET` | `/customer/queue` | Дараалалд шинэ харилцагчийн дугаар нэмээд дугаарыг буцаана. |
| `GET` | `/customer/queue/clean` | Дарааллын бүх бичлэгийг цэвэрлэж дугаарлалтыг 1-ээс эхлүүлнэ. |
| `GET` | `/customer/next?displayId=&tellerId=` | Хүлээгдэж буй дараагийн дугаарыг авч дэлгэц рүү илгээнэ. |
| `POST` | `/teller/login` | Теллерийн нэр, нууц үгийг шалгана. |
| `POST` | `/teller/add` | Шинэ теллер бүртгэнэ. |
| `POST` | `/customer/add` | Шинэ харилцагч бүртгэнэ. |
| `POST` | `/customer/account/add` | Харилцагчид шинэ данс үүсгэнэ. |
| `GET` | `/customer/{registerNumber}` | Регистрийн дугаараар харилцагч болон дансны мэдээлэл авна. |
| `POST` | `/account/deposit` | Дансанд орлого хийнэ. |
| `POST` | `/account/withdraw` | Дансаас зарлага гаргана. |
| `POST` | `/account/transfer/{targetAccountNumber}` | Нэг данснаас нөгөө данс руу шилжүүлэг хийнэ. |
| `GET` | `/currency-rates` | Бүх валютын ханшийг авна. |
| `PUT` | `/currency-rates/{code}?rate=` | Валютын ханшийг нэмэх эсвэл шинэчилж SignalR мэдэгдэл илгээнэ. |

## SignalR

Hub path: `/currencyRateHub`

| Event | Payload | Тайлбар |
| --- | --- | --- |
| `CurrencyRateUpdated` | `CurrencyRate` | Валютын ханш шинэчлэгдэхэд бүх холбогдсон дэлгэц рүү илгээгдэнэ. |

## UDP discovery

Клиент серверийн IP-г урьдчилж мэдэхгүй үед UDP broadcast ашиглана.

| Port | Packet | Тайлбар |
| --- | --- | --- |
| `8888` | `DiscoveryCommand.HI` | Клиентээс сервер хайх хүсэлт. |
| `8888` | `DiscoveryCommand.INFO` | Серверээс өөрийн IPv4 хаяг болон API port буцаана. |

`DiscoveryPacket` нь 8 byte хэмжээтэй. Сүүлийн byte нь өмнөх byte-уудын XOR checksum тул буруу эсвэл дутуу packet-ийг хаяна.

## TCP display socket

Дэлгэцийн клиент `9000` порт руу холбогдож эхний packet-ээр `HELLO` илгээнэ. Сервер зөв түлхүүр болон checksum шалгасны дараа `OK` packet буцаана.

| Command | Тайлбар |
| --- | --- |
| `HELLO` | Дэлгэц сервертэй handshake хийх хүсэлт. |
| `OK` | Handshake амжилттай болсон хариу. |
| `CALL` | Теллерээс дуудагдсан харилцагчийн дугаар, теллерийн дугаарыг дэлгэц рүү илгээнэ. |

`SocketPacket` нь 8 byte хэмжээтэй: command, display id, customer number, teller id, 3 түлхүүр byte, checksum.

