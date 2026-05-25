namespace Shared;

public record TellerLoginRequest(
    string Name,
    string Password
);

public record TellerRegisterRequest(
    string Name,
    string Password
);

public record AddCustomerRequest(
    string Name,
    string RegistNumber
);

public record AddAccountRequest(
    int CustomerId,
    string AccountType
);

public record ChangeBalanceRequest(
    int CustomerId,
    string AccountNumber,
    double Amount
);

public record CustomerInfoResponse(
    int Id,
    string Name,
    string RegistNumber,
    List<Account> Accounts
);

public record Teller(
    int Id,
    string Name,
    string Password
);

public record Customer(
    int Id,
    string Name,
    string RegistNumber
);

public record Account(
    int Id,
    int CustomerId,
    string AccountNumber,
    string AccountType,
    int Balance,
    long CreatedDate
);

public record CurrencyRate
{
    public string Code { get; set; } = "";
    public double Rate { get; set; }
}
public record NextCustomerResponse(int TellerId, int DisplayId, int CustomerNumber);
public record BalanceChangeResponse(string AccountNumber, double OldBalance, double NewBalance);
public record TransferResponse(
    string FromAccount, double OldFromBalance, double NewFromBalance,
    string ToAccount, double OldToBalance, double NewToBalance);

public class CurrencyRateEditItem
{
    public string Code { get; set; } = "";
    public string Name { get; set; } = "";
    public double Rate { get; set; }
    public double OriginalRate { get; set; }

    public bool IsChanged => Math.Abs(Rate - OriginalRate) > 0.0001;
}