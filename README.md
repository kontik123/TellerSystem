# TellerSystem

TellerSystem нь банкны теллерийн үйлчилгээ, дугаарын дараалал, валютын ханшийн дэлгэц, харилцагчийн дансны үндсэн үйлдлүүдийг нэгтгэсэн .NET шийдэл юм. Системийн гол сервер нь HTTPS API, SignalR hub, TCP socket, UDP discovery үйлчилгээг хамтад нь ажиллуулдаг.

## Төслийн бүтэц

| Төсөл | Үүрэг |
| --- | --- |
| `Server` | HTTP API, SignalR hub, TCP дэлгэцийн socket сервер, UDP discovery service. |
| `Repository` | SQLite `Bank.db` сантай ажиллах repository хэрэгжилтүүд. |
| `IRepository` | Repository contract/interface-үүд. |
| `Shared` | API request/response record, валют, данс, UDP/TCP packet model. |
| `TellerApp` | Теллерийн WinUI клиент: нэвтрэх, дараагийн харилцагч дуудах, харилцагч/данс/гүйлгээ/ханш удирдах. |
| `TellerDisplay` | Дэлгэцийн Windows Forms клиент: серверийг UDP-ээр олж TCP socket-оор дуудлага хүлээн авна. |
| `QMS` | Queue Management System: шинэ дугаар үүсгэж тасалбар хэвлэх/харуулах хэрэглээ. |
| `ExchangeRateDisplay` | Blazor дэлгэц: валютын ханшийг уншиж SignalR-ээр realtime шинэчилнэ. |
| `ProjectTests` | Unit/integration маягийн тестүүд. |

## Ажиллуулах урьдчилсан нөхцөл

- .NET SDK 10.0 эсвэл төслийн `TargetFramework`-тэй таарах SDK
- Windows орчин, WinUI/Windows Forms клиентүүд ажиллуулах боломжтой байх
- SQLite өгөгдлийн сангийн файл: сервер эхлээд `Bank.db` файлыг ашиглана
- Дотоод сүлжээнд UDP `8888`, HTTPS `7062`, TCP `9000` портууд нээлттэй байх

## Сервер эхлүүлэх

```powershell
dotnet run --project Server\Server.csproj
```

Сервер `https://0.0.0.0:7062` дээр API-г, `7062/currencyRateHub` дээр SignalR hub-г, `9000` дээр дэлгэцийн TCP socket серверийг, `8888` дээр UDP discovery үйлчилгээг ажиллуулна.

Анх удаа ажиллуулахдаа хүснэгтүүдийг үүсгэхийн тулд:

```powershell
Invoke-WebRequest https://localhost:7062/db/init -SkipCertificateCheck
```

## Гол урсгал

1. `QMS` клиент `/customer/queue` endpoint-оор шинэ дугаар авна.
2. Теллер `TellerApp`-аар нэвтэрч `/customer/next` endpoint-оор дараагийн дугаарыг дуудна.
3. `Server` дуудагдсан дугаарыг `TellerDisplay` рүү TCP socket packet хэлбэрээр илгээнэ.
4. Валютын ханш өөрчлөгдөхөд `/currency-rates/{code}` endpoint санг шинэчилж, SignalR hub бүх `ExchangeRateDisplay` клиентэд мэдэгдэнэ.

## Тест ажиллуулах

```powershell
dotnet test ProjectTests\QMSTests.csproj
```

## Дэлгэрэнгүй баримт

- API endpoint болон packet protocol-ийн тайлбар: [docs/API.md](docs/API.md)
- Архитектур болон өгөгдлийн урсгал: [docs/ARCHITECTURE.md](docs/ARCHITECTURE.md)

