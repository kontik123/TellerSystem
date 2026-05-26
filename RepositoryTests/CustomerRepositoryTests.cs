using Repository;

namespace RepositoryTests;

public class CustomerRepositoryTests : IDisposable
{
    private readonly TestDbContext _db = new();
    private readonly CustomerRepository _repo = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddCustomer_ThenGetByRegistNumber_ReturnsCustomer()
    {
        await _repo.AddCustomer("John Doe", "AA1234567");
        var customer = await _repo.GetCustomerByRegistNumber("AA1234567");

        Assert.NotNull(customer);
        Assert.Equal("John Doe", customer.Name);
        Assert.Equal("AA1234567", customer.RegistNumber);
    }

    [Fact]
    public async Task GetCustomerByRegistNumber_Unknown_ReturnsNull()
    {
        Assert.Null(await _repo.GetCustomerByRegistNumber("XX0000000"));
    }

    [Fact]
    public async Task GetCustomerByCustomerId_Unknown_ReturnsNull()
    {
        Assert.Null(await _repo.GetCustomerByCustomerId(999));
    }

    [Fact]
    public async Task GetCustomerByCustomerId_AfterAdd_ReturnsCustomer()
    {
        await _repo.AddCustomer("Jane", "BB9876543");
        var byRegist = await _repo.GetCustomerByRegistNumber("BB9876543");
        Assert.NotNull(byRegist);

        var byId = await _repo.GetCustomerByCustomerId(byRegist.Id);
        Assert.NotNull(byId);
        Assert.Equal("Jane", byId.Name);
    }

    [Fact]
    public async Task GetAllCustomers_EmptyDb_ReturnsEmpty()
    {
        Assert.Empty(await _repo.GetAllCustomers());
    }

    [Fact]
    public async Task GetAllCustomers_AfterAddingTwo_ReturnsBoth()
    {
        await _repo.AddCustomer("C1", "CC1111111");
        await _repo.AddCustomer("C2", "CC2222222");

        var all = await _repo.GetAllCustomers();
        Assert.Equal(2, all.Count);
    }

    [Fact]
    public async Task GetAccountsByCustomerId_NoAccounts_ReturnsEmpty()
    {
        await _repo.AddCustomer("Solo", "DD3333333");
        var customer = await _repo.GetCustomerByRegistNumber("DD3333333");
        Assert.NotNull(customer);

        var accounts = await _repo.GetAccountsByCustomerId(customer.Id);
        Assert.Empty(accounts);
    }

    [Fact]
    public async Task AddCustomer_AssignsPositiveId()
    {
        await _repo.AddCustomer("Test", "EE4444444");
        var customer = await _repo.GetCustomerByRegistNumber("EE4444444");
        Assert.NotNull(customer);
        Assert.True(customer.Id > 0);
    }
}
