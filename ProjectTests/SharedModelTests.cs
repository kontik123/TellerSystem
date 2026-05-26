using Shared;

namespace QMSTests;

public class SharedModelTests
{
    [Fact]
    public void RequestAndResponseRecords_ExposeConstructorValues()
    {
        var login = new TellerLoginRequest("teller", "secret");
        var register = new TellerRegisterRequest("new", "pw");
        var addCustomer = new AddCustomerRequest("Customer", "AA123");
        var addAccount = new AddAccountRequest(12, "Savings");
        var change = new ChangeBalanceRequest(12, "5000000000000001", 15.5);
        var teller = new Teller(1, "Teller", "pw");
        var customer = new Customer(2, "Customer", "RR123");
        var account = new Account(3, 2, "5000000000000001", "Savings", 100, 123456);
        var info = new CustomerInfoResponse(2, "Customer", "RR123", new List<Account> { account });
        var next = new NextCustomerResponse(7, 8, 9);
        var balance = new BalanceChangeResponse("5000000000000001", 100, 125.5);
        var transfer = new TransferResponse("from", 100, 90, "to", 5, 15);

        Assert.Equal(("teller", "secret"), (login.Name, login.Password));
        Assert.Equal(("new", "pw"), (register.Name, register.Password));
        Assert.Equal(("Customer", "AA123"), (addCustomer.Name, addCustomer.RegistNumber));
        Assert.Equal((12, "Savings"), (addAccount.CustomerId, addAccount.AccountType));
        Assert.Equal((12, "5000000000000001", 15.5), (change.CustomerId, change.AccountNumber, change.Amount));
        Assert.Equal((1, "Teller", "pw"), (teller.Id, teller.Name, teller.Password));
        Assert.Equal((2, "Customer", "RR123"), (customer.Id, customer.Name, customer.RegistNumber));
        Assert.Equal((3, 2, "5000000000000001", "Savings", 100, 123456), (
            account.Id,
            account.CustomerId,
            account.AccountNumber,
            account.AccountType,
            account.Balance,
            account.CreatedDate
        ));
        Assert.Equal((2, "Customer", "RR123", account), (
            info.Id,
            info.Name,
            info.RegistNumber,
            info.Accounts.Single()
        ));
        Assert.Equal((7, 8, 9), (next.TellerId, next.DisplayId, next.CustomerNumber));
        Assert.Equal(("5000000000000001", 100, 125.5), (balance.AccountNumber, balance.OldBalance, balance.NewBalance));
        Assert.Equal(("from", 100, 90, "to", 5, 15), (
            transfer.FromAccount,
            transfer.OldFromBalance,
            transfer.NewFromBalance,
            transfer.ToAccount,
            transfer.OldToBalance,
            transfer.NewToBalance
        ));
    }

    [Fact]
    public void CurrencyRate_AndEditItem_TrackChanges()
    {
        var rate = new CurrencyRate { Code = "USD", Rate = 3450.75 };
        var unchanged = new CurrencyRateEditItem
        {
            Code = rate.Code,
            Name = "Dollar",
            Rate = rate.Rate,
            OriginalRate = rate.Rate
        };
        var tinyChange = new CurrencyRateEditItem
        {
            Rate = 10.00001,
            OriginalRate = 10
        };
        var changed = new CurrencyRateEditItem
        {
            Rate = 10.01,
            OriginalRate = 10
        };

        Assert.Equal(("USD", 3450.75), (rate.Code, rate.Rate));
        Assert.Equal(("USD", "Dollar", 3450.75, 3450.75), (
            unchanged.Code,
            unchanged.Name,
            unchanged.Rate,
            unchanged.OriginalRate
        ));
        Assert.False(unchanged.IsChanged);
        Assert.False(tinyChange.IsChanged);
        Assert.True(changed.IsChanged);
    }
}
