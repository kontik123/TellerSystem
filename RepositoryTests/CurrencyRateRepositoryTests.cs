using Repository;

namespace RepositoryTests;

public class CurrencyRateRepositoryTests : IDisposable
{
    private readonly TestDbContext _db = new();
    private readonly CurrencyRateRepository _repo = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task GetAll_EmptyDb_ReturnsEmpty()
    {
        Assert.Empty(await _repo.GetAll());
    }

    [Fact]
    public async Task Upsert_NewCode_AddsRate()
    {
        await _repo.Upsert("USD", 3450.0);
        var rates = await _repo.GetAll();
        Assert.Single(rates);
        Assert.Equal("USD", rates[0].Code);
        Assert.Equal(3450.0, rates[0].Rate);
    }

    [Fact]
    public async Task Upsert_ExistingCode_UpdatesRate()
    {
        await _repo.Upsert("EUR", 3700.0);
        await _repo.Upsert("EUR", 3800.0);

        var rates = await _repo.GetAll();
        Assert.Single(rates);
        Assert.Equal(3800.0, rates[0].Rate);
    }

    [Fact]
    public async Task Upsert_NormalizesCodeToUppercase()
    {
        await _repo.Upsert("usd", 3450.0);
        var rates = await _repo.GetAll();
        Assert.Equal("USD", rates[0].Code);
    }

    [Fact]
    public async Task GetAll_ReturnsSortedByCode()
    {
        await _repo.Upsert("USD", 1.0);
        await _repo.Upsert("EUR", 2.0);
        await _repo.Upsert("CNY", 3.0);

        var rates = await _repo.GetAll();
        Assert.Equal(3, rates.Count);
        Assert.Equal("CNY", rates[0].Code);
        Assert.Equal("EUR", rates[1].Code);
        Assert.Equal("USD", rates[2].Code);
    }

    [Fact]
    public async Task Upsert_MultipleCurrencies_AllStored()
    {
        await _repo.Upsert("USD", 3450.0);
        await _repo.Upsert("EUR", 3800.0);
        await _repo.Upsert("JPY", 23.5);

        Assert.Equal(3, (await _repo.GetAll()).Count);
    }

    [Fact]
    public async Task Upsert_RateCanBeDecimal()
    {
        await _repo.Upsert("JPY", 23.456789);
        var rate = (await _repo.GetAll())[0];
        Assert.Equal(23.456789, rate.Rate, precision: 5);
    }

    [Fact]
    public async Task Upsert_SameCodeTwice_OnlyOneEntry()
    {
        await _repo.Upsert("GBP", 4200.0);
        await _repo.Upsert("GBP", 4300.0);
        Assert.Single(await _repo.GetAll());
    }
}
