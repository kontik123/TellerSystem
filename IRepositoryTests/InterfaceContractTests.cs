using IRepository;
using Repository;

namespace IRepositoryTests;

public class InterfaceImplementationTests
{
    [Fact]
    public void TellerRepository_ImplementsITellerRepository()
    {
        Assert.True(typeof(ITellerRepository).IsAssignableFrom(typeof(TellerRepository)));
    }

    [Fact]
    public void AccountRepository_ImplementsIAccountRepository()
    {
        Assert.True(typeof(IAccountRepository).IsAssignableFrom(typeof(AccountRepository)));
    }

    [Fact]
    public void CustomerQueueRepository_ImplementsICustomerQueueRepository()
    {
        Assert.True(typeof(ICustomerQueueRepository).IsAssignableFrom(typeof(CustomerQueueRepository)));
    }

    [Fact]
    public void CurrencyRateRepository_ImplementsICurrencyRateRepository()
    {
        Assert.True(typeof(ICurrencyRateRepository).IsAssignableFrom(typeof(CurrencyRateRepository)));
    }

    [Fact]
    public void CustomerRepository_ImplementsICustomerRepository()
    {
        Assert.True(typeof(ICustomerRepository).IsAssignableFrom(typeof(CustomerRepository)));
    }

    [Fact]
    public void ITellerRepository_HasAddTellerMethod()
    {
        var method = typeof(ITellerRepository).GetMethod("AddTeller");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITellerRepository_HasGetTellerMethod()
    {
        var method = typeof(ITellerRepository).GetMethod("GetTeller");
        Assert.NotNull(method);
    }

    [Fact]
    public void ITellerRepository_HasGetAllTellersMethod()
    {
        var method = typeof(ITellerRepository).GetMethod("GetAllTellers");
        Assert.NotNull(method);
    }

    [Fact]
    public void IAccountRepository_HasAddAccountMethod()
    {
        Assert.NotNull(typeof(IAccountRepository).GetMethod("AddAccount"));
    }

    [Fact]
    public void IAccountRepository_HasGetAccountMethod()
    {
        Assert.NotNull(typeof(IAccountRepository).GetMethod("GetAccount"));
    }

    [Fact]
    public void IAccountRepository_HasUpdateBalanceMethod()
    {
        Assert.NotNull(typeof(IAccountRepository).GetMethod("UpdateBalance"));
    }

    [Fact]
    public void IAccountRepository_HasDeleteAccountMethod()
    {
        Assert.NotNull(typeof(IAccountRepository).GetMethod("DeleteAccount"));
    }

    [Fact]
    public void ICustomerQueueRepository_HasEnqueueMethod()
    {
        Assert.NotNull(typeof(ICustomerQueueRepository).GetMethod("Enqueue"));
    }

    [Fact]
    public void ICustomerQueueRepository_HasDequeueMethod()
    {
        Assert.NotNull(typeof(ICustomerQueueRepository).GetMethod("Dequeue"));
    }

    [Fact]
    public void ICustomerQueueRepository_HasGetActiveNumbersMethod()
    {
        Assert.NotNull(typeof(ICustomerQueueRepository).GetMethod("GetActiveNumbers"));
    }

    [Fact]
    public void ICustomerQueueRepository_HasCleanQueueMethod()
    {
        Assert.NotNull(typeof(ICustomerQueueRepository).GetMethod("CleanQueue"));
    }

    [Fact]
    public void ICurrencyRateRepository_HasGetAllMethod()
    {
        Assert.NotNull(typeof(ICurrencyRateRepository).GetMethod("GetAll"));
    }

    [Fact]
    public void ICurrencyRateRepository_HasUpsertMethod()
    {
        Assert.NotNull(typeof(ICurrencyRateRepository).GetMethod("Upsert"));
    }

    [Fact]
    public void ICustomerRepository_HasAddCustomerMethod()
    {
        Assert.NotNull(typeof(ICustomerRepository).GetMethod("AddCustomer"));
    }

    [Fact]
    public void ICustomerRepository_HasGetCustomerByRegistNumberMethod()
    {
        Assert.NotNull(typeof(ICustomerRepository).GetMethod("GetCustomerByRegistNumber"));
    }

    [Fact]
    public void ICustomerRepository_HasGetAllCustomersMethod()
    {
        Assert.NotNull(typeof(ICustomerRepository).GetMethod("GetAllCustomers"));
    }
}
