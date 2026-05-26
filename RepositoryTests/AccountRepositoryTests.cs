using Repository;

namespace RepositoryTests;

public class AccountRepositoryTests : IDisposable
{
    private readonly TestDbContext _db = new();
    private readonly AccountRepository _accountRepo = new();
    private readonly CustomerRepository _customerRepo = new();

    public void Dispose() => _db.Dispose();

    private async Task<int> CreateCustomer(string name = "Test", string regist = "AA0000001")
    {
        await _customerRepo.AddCustomer(name, regist);
        var c = await _customerRepo.GetCustomerByRegistNumber(regist);
        return c!.Id;
    }

    [Fact]
    public async Task AddAccount_ThenGetAccount_ReturnsAccount()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");

        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        Assert.Single(accounts);
        Assert.Equal("Savings", accounts[0].AccountType);
        Assert.Equal(customerId, accounts[0].CustomerId);
    }

    [Fact]
    public async Task AddAccount_FirstAccount_StartsAt5000000000000001()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Checking");

        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        Assert.Equal("5000000000000001", accounts[0].AccountNumber);
    }

    [Fact]
    public async Task AddAccount_SecondAccount_NumberIncremented()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");
        await _accountRepo.AddAccount(customerId, "Checking");

        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        Assert.Equal(2, accounts.Count);

        var numbers = accounts.Select(a => long.Parse(a.AccountNumber)).ToList();
        Assert.Equal(1, numbers.Max() - numbers.Min());
    }

    [Fact]
    public async Task GetAccount_ByAccountNumber_ReturnsCorrectAccount()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");

        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        var number = accounts[0].AccountNumber;

        var account = await _accountRepo.GetAccount(number);
        Assert.NotNull(account);
        Assert.Equal(customerId, account.CustomerId);
    }

    [Fact]
    public async Task GetAccount_UnknownNumber_ReturnsNull()
    {
        Assert.Null(await _accountRepo.GetAccount("0000000000000000"));
    }

    [Fact]
    public async Task AddAccount_InitialBalanceIsZero()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");

        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        Assert.Equal(0, accounts[0].Balance);
    }

    [Fact]
    public async Task UpdateBalance_ChangesBalance()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");
        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        var number = accounts[0].AccountNumber;

        await _accountRepo.UpdateBalance(customerId, number, 5000.0);
        var updated = await _accountRepo.GetAccount(number);

        Assert.NotNull(updated);
        Assert.Equal(5000.0, updated.Balance);
    }

    [Fact]
    public async Task DeleteAccount_RemovesAccount()
    {
        var customerId = await CreateCustomer();
        await _accountRepo.AddAccount(customerId, "Savings");
        var accounts = await _accountRepo.GetAccountsByCustomerId(customerId);
        var number = accounts[0].AccountNumber;

        await _accountRepo.DeleteAccount(customerId, number);
        Assert.Null(await _accountRepo.GetAccount(number));
    }

    [Fact]
    public async Task GetAccountsByCustomerId_NoAccounts_ReturnsEmpty()
    {
        var customerId = await CreateCustomer();
        Assert.Empty(await _accountRepo.GetAccountsByCustomerId(customerId));
    }

    [Fact]
    public async Task GetAccountsByCustomerId_TwoCustomers_ReturnsSeparateAccounts()
    {
        var c1 = await CreateCustomer("C1", "AA1111111");
        var c2 = await CreateCustomer("C2", "AA2222222");

        await _accountRepo.AddAccount(c1, "Savings");
        await _accountRepo.AddAccount(c2, "Checking");

        Assert.Single(await _accountRepo.GetAccountsByCustomerId(c1));
        Assert.Single(await _accountRepo.GetAccountsByCustomerId(c2));
    }
}
