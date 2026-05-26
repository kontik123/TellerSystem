using System.Net;
using System.Reflection;
using System.Text.Json;
using Shared;
using TellerApp.Services;

namespace TellerAppTests;

public class ApiClientTests
{
    private static ApiClient CreateWithFakeHttp(string response, HttpStatusCode status = HttpStatusCode.OK)
    {
        var client = new ApiClient();

        var httpField = typeof(ApiClient).GetField("_http", BindingFlags.NonPublic | BindingFlags.Instance)!;
        httpField.SetValue(client, new HttpClient(new FakeHttpHandler(response, status))
        {
            BaseAddress = new Uri("https://localhost:7062/")
        });

        var baseUrlProp = typeof(ApiClient).GetProperty("BaseUrl")!;
        baseUrlProp.SetValue(client, "https://localhost:7062");

        return client;
    }

    [Fact]
    public async Task Login_ValidCredentials_ReturnsTeller()
    {
        var teller = new Teller(1, "Alice", "pass");
        var json = JsonSerializer.Serialize(teller);
        var client = CreateWithFakeHttp(json);

        var result = await client.Login("Alice", "pass");

        Assert.Equal("Alice", result.Name);
        Assert.Equal(1, result.Id);
    }

    [Fact]
    public async Task Login_ServerReturns401_ThrowsInvalidOperation()
    {
        var client = CreateWithFakeHttp("Unauthorized", HttpStatusCode.Unauthorized);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.Login("bad", "bad"));
    }

    [Fact]
    public async Task Login_ServerReturns404_ThrowsInvalidOperation()
    {
        var client = CreateWithFakeHttp("No such teller", HttpStatusCode.NotFound);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.Login("ghost", "pw"));
    }

    [Fact]
    public async Task AddCustomer_Success_ReturnsCustomer()
    {
        var customer = new Customer(5, "Bob", "BB9876543");
        var json = JsonSerializer.Serialize(customer);
        var client = CreateWithFakeHttp(json);

        var result = await client.AddCustomer("Bob", "BB9876543");
        Assert.Equal("Bob", result.Name);
        Assert.Equal(5, result.Id);
    }

    [Fact]
    public async Task AddCustomer_ServerError_ThrowsInvalidOperation()
    {
        var client = CreateWithFakeHttp("Duplicate", HttpStatusCode.BadRequest);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.AddCustomer("X", "XX0000000"));
    }

    [Fact]
    public async Task Deposit_Success_ReturnsBalanceChange()
    {
        var resp = new BalanceChangeResponse("5000000000000001", 0.0, 1000.0);
        var json = JsonSerializer.Serialize(resp);
        var client = CreateWithFakeHttp(json);

        var result = await client.Deposit(1, "5000000000000001", 1000.0);
        Assert.Equal(1000.0, result.NewBalance);
        Assert.Equal(0.0, result.OldBalance);
    }

    [Fact]
    public async Task Withdraw_Success_ReturnsBalanceChange()
    {
        var resp = new BalanceChangeResponse("5000000000000001", 1000.0, 500.0);
        var json = JsonSerializer.Serialize(resp);
        var client = CreateWithFakeHttp(json);

        var result = await client.Withdraw(1, "5000000000000001", 500.0);
        Assert.Equal(500.0, result.NewBalance);
    }

    [Fact]
    public async Task Withdraw_InsufficientFunds_ThrowsInvalidOperation()
    {
        var client = CreateWithFakeHttp("Not enough balance", HttpStatusCode.BadRequest);
        await Assert.ThrowsAsync<InvalidOperationException>(
            () => client.Withdraw(1, "5000000000000001", 99999.0));
    }

    [Fact]
    public async Task Transfer_Success_ReturnsTransferResponse()
    {
        var resp = new TransferResponse("5000000000000001", 1000.0, 500.0, "5000000000000002", 0.0, 500.0);
        var json = JsonSerializer.Serialize(resp);
        var client = CreateWithFakeHttp(json);

        var result = await client.Transfer(1, "5000000000000001", "5000000000000002", 500.0);
        Assert.Equal(500.0, result.NewFromBalance);
        Assert.Equal(500.0, result.NewToBalance);
    }

    [Fact]
    public async Task GetCurrencyRates_Success_ReturnsList()
    {
        var rates = new List<CurrencyRate>
        {
            new() { Code = "USD", Rate = 3450.0 },
            new() { Code = "EUR", Rate = 3800.0 }
        };
        var json = JsonSerializer.Serialize(rates);
        var client = CreateWithFakeHttp(json);

        var result = await client.GetCurrencyRates();
        Assert.Equal(2, result.Count);
        Assert.Equal("USD", result[0].Code);
    }

    [Fact]
    public async Task UpdateCurrencyRate_Success_ReturnsUpdatedRate()
    {
        var rate = new CurrencyRate { Code = "USD", Rate = 3500.0 };
        var json = JsonSerializer.Serialize(rate);
        var client = CreateWithFakeHttp(json);

        var result = await client.UpdateCurrencyRate("USD", 3500.0);
        Assert.Equal("USD", result.Code);
        Assert.Equal(3500.0, result.Rate);
    }

    [Fact]
    public async Task CallNext_Success_ReturnsNextCustomerResponse()
    {
        var resp = new NextCustomerResponse(1, 1, 42);
        var json = JsonSerializer.Serialize(resp);
        var client = CreateWithFakeHttp(json);

        var result = await client.CallNext(1, 1);
        Assert.Equal(42, result.CustomerNumber);
    }

    [Fact]
    public async Task CallNext_NoCustomers_ThrowsInvalidOperation()
    {
        var client = CreateWithFakeHttp("No customers waiting.", HttpStatusCode.NotFound);
        await Assert.ThrowsAsync<InvalidOperationException>(() => client.CallNext(1, 1));
    }

    [Fact]
    public void BaseUrl_SetViaReflection_IsReadablePublicly()
    {
        var client = CreateWithFakeHttp("{}");
        Assert.Equal("https://localhost:7062", client.BaseUrl);
    }
}
