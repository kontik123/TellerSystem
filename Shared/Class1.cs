namespace Shared;

/// <summary>
/// Теллер системд нэвтрэхэд сервер рүү илгээх хүсэлт.
/// </summary>
/// <param name="Name">Теллерийн нэвтрэх нэр.</param>
/// <param name="Password">Теллерийн нууц үг.</param>
public record TellerLoginRequest(
    string Name,
    string Password
);

/// <summary>
/// Шинэ теллер бүртгэхэд сервер рүү илгээх хүсэлт.
/// </summary>
/// <param name="Name">Бүртгэх теллерийн нэр.</param>
/// <param name="Password">Бүртгэх теллерийн нууц үг.</param>
public record TellerRegisterRequest(
    string Name,
    string Password
);

/// <summary>
/// Шинэ харилцагч бүртгэхэд сервер рүү илгээх хүсэлт.
/// </summary>
/// <param name="Name">Харилцагчийн нэр.</param>
/// <param name="RegistNumber">Харилцагчийн регистрийн дугаар.</param>
public record AddCustomerRequest(
    string Name,
    string RegistNumber
);

/// <summary>
/// Харилцагчид шинэ данс үүсгэхэд сервер рүү илгээх хүсэлт.
/// </summary>
/// <param name="CustomerId">Данс үүсгэх харилцагчийн дотоод ID.</param>
/// <param name="AccountType">Үүсгэх дансны төрөл.</param>
public record AddAccountRequest(
    int CustomerId,
    string AccountType
);

/// <summary>
/// Дансны үлдэгдэл өөрчлөх үйлдэлд ашиглах хүсэлт.
/// </summary>
/// <param name="CustomerId">Гүйлгээ хийх харилцагчийн ID.</param>
/// <param name="AccountNumber">Гүйлгээ хийх дансны дугаар.</param>
/// <param name="Amount">Орлого, зарлага эсвэл шилжүүлгийн мөнгөн дүн.</param>
public record ChangeBalanceRequest(
    int CustomerId,
    string AccountNumber,
    double Amount
);

/// <summary>
/// Харилцагчийн үндсэн мэдээлэл болон дансны жагсаалтыг буцаах response.
/// </summary>
/// <param name="Id">Харилцагчийн дотоод ID.</param>
/// <param name="Name">Харилцагчийн нэр.</param>
/// <param name="RegistNumber">Харилцагчийн регистрийн дугаар.</param>
/// <param name="Accounts">Харилцагчид харьяалагдах дансны жагсаалт.</param>
public record CustomerInfoResponse(
    int Id,
    string Name,
    string RegistNumber,
    List<Account> Accounts
);

/// <summary>
/// Теллерийн өгөгдлийн model.
/// </summary>
/// <param name="Id">Теллерийн дотоод ID.</param>
/// <param name="Name">Теллерийн нэр.</param>
/// <param name="Password">Теллерийн нууц үг.</param>
public record Teller(
    int Id,
    string Name,
    string Password
);

/// <summary>
/// Харилцагчийн өгөгдлийн model.
/// </summary>
/// <param name="Id">Харилцагчийн дотоод ID.</param>
/// <param name="Name">Харилцагчийн нэр.</param>
/// <param name="RegistNumber">Харилцагчийн регистрийн дугаар.</param>
public record Customer(
    int Id,
    string Name,
    string RegistNumber
);

/// <summary>
/// Банкны дансны өгөгдлийн model.
/// </summary>
/// <param name="Id">Дансны дотоод ID.</param>
/// <param name="CustomerId">Данс эзэмшигч харилцагчийн ID.</param>
/// <param name="AccountNumber">Дансны дугаар.</param>
/// <param name="AccountType">Дансны төрөл.</param>
/// <param name="Balance">Дансны одоогийн үлдэгдэл.</param>
/// <param name="CreatedDate">Данс үүсгэсэн Unix timestamp.</param>
public record Account(
    int Id,
    int CustomerId,
    string AccountNumber,
    string AccountType,
    int Balance,
    long CreatedDate
);

/// <summary>
/// Валютын код болон ханшийн model.
/// </summary>
public record CurrencyRate
{
    /// <summary>
    /// Валютын ISO код.
    /// </summary>
    public string Code { get; set; } = "";

    /// <summary>
    /// Тухайн валютын ханш.
    /// </summary>
    public double Rate { get; set; }
}

/// <summary>
/// Дараагийн харилцагчийг дэлгэц рүү дуудсаны дараа серверээс буцаах response.
/// </summary>
/// <param name="TellerId">Дуудлага хийсэн теллерийн ID.</param>
/// <param name="DisplayId">Дуудлага харуулах дэлгэцийн ID.</param>
/// <param name="CustomerNumber">Дуудагдсан харилцагчийн дарааллын дугаар.</param>
public record NextCustomerResponse(
    int TellerId,
    int DisplayId,
    int CustomerNumber
);

/// <summary>
/// Орлого эсвэл зарлагын дараа дансны үлдэгдлийн өөрчлөлтийг буцаах response.
/// </summary>
/// <param name="AccountNumber">Өөрчлөгдсөн дансны дугаар.</param>
/// <param name="OldBalance">Гүйлгээний өмнөх үлдэгдэл.</param>
/// <param name="NewBalance">Гүйлгээний дараах шинэ үлдэгдэл.</param>
public record BalanceChangeResponse(
    string AccountNumber,
    double OldBalance,
    double NewBalance
);

/// <summary>
/// Шилжүүлгийн дараа эх болон хүлээн авах дансны үлдэгдлийн өөрчлөлтийг буцаах response.
/// </summary>
/// <param name="FromAccount">Мөнгө шилжүүлсэн эх дансны дугаар.</param>
/// <param name="OldFromBalance">Эх дансны шилжүүлгийн өмнөх үлдэгдэл.</param>
/// <param name="NewFromBalance">Эх дансны шилжүүлгийн дараах үлдэгдэл.</param>
/// <param name="ToAccount">Мөнгө хүлээн авсан дансны дугаар.</param>
/// <param name="OldToBalance">Хүлээн авах дансны шилжүүлгийн өмнөх үлдэгдэл.</param>
/// <param name="NewToBalance">Хүлээн авах дансны шилжүүлгийн дараах үлдэгдэл.</param>
public record TransferResponse(
    string FromAccount,
    double OldFromBalance,
    double NewFromBalance,
    string ToAccount,
    double OldToBalance,
    double NewToBalance
);

/// <summary>
/// TellerApp дээр валютын ханш засах үед ашиглах view model.
/// </summary>
public class CurrencyRateEditItem
{
    /// <summary>
    /// Валютын ISO код.
    /// </summary>
    public string Code { get; set; } = "";

    /// <summary>
    /// UI дээр харуулах валютын нэр.
    /// </summary>
    public string Name { get; set; } = "";

    /// <summary>
    /// Одоогоор UI дээр засаж буй ханш.
    /// </summary>
    public double Rate { get; set; }

    /// <summary>
    /// Серверээс анх уншсан буюу хамгийн сүүлд хадгалсан ханш.
    /// </summary>
    public double OriginalRate { get; set; }

    /// <summary>
    /// Одоогийн ханш эх утгаасаа өөрчлөгдсөн эсэхийг харуулна.
    /// </summary>
    public bool IsChanged => Math.Abs(Rate - OriginalRate) > 0.0001;
}
