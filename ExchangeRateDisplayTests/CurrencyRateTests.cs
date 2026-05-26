using Shared;

namespace ExchangeRateDisplayTests;

public class CurrencyRateModelTests
{
    [Fact]
    public void CurrencyRate_DefaultCode_IsEmpty()
    {
        var rate = new CurrencyRate();
        Assert.Equal(string.Empty, rate.Code);
    }

    [Fact]
    public void CurrencyRate_DefaultRate_IsZero()
    {
        var rate = new CurrencyRate();
        Assert.Equal(0.0, rate.Rate);
    }

    [Fact]
    public void CurrencyRate_SetCode_Persists()
    {
        var rate = new CurrencyRate { Code = "USD", Rate = 3450.0 };
        Assert.Equal("USD", rate.Code);
    }

    [Fact]
    public void CurrencyRate_SetRate_Persists()
    {
        var rate = new CurrencyRate { Code = "EUR", Rate = 3800.0 };
        Assert.Equal(3800.0, rate.Rate);
    }

    [Fact]
    public void CurrencyRate_RateCanBeMutated()
    {
        var rate = new CurrencyRate { Code = "USD", Rate = 3450.0 };
        rate.Rate = 3500.0;
        Assert.Equal(3500.0, rate.Rate);
    }
}

public class CurrencyRateEditItemTests
{
    [Fact]
    public void IsChanged_WhenRateUnchanged_ReturnsFalse()
    {
        var item = new CurrencyRateEditItem { Rate = 3450.0, OriginalRate = 3450.0 };
        Assert.False(item.IsChanged);
    }

    [Fact]
    public void IsChanged_WhenRateChanged_ReturnsTrue()
    {
        var item = new CurrencyRateEditItem { Rate = 3500.0, OriginalRate = 3450.0 };
        Assert.True(item.IsChanged);
    }

    [Fact]
    public void IsChanged_SmallDifferenceBelowThreshold_ReturnsFalse()
    {
        var item = new CurrencyRateEditItem { Rate = 3450.00005, OriginalRate = 3450.0 };
        Assert.False(item.IsChanged);
    }

    [Fact]
    public void IsChanged_DifferenceAboveThreshold_ReturnsTrue()
    {
        var item = new CurrencyRateEditItem { Rate = 3450.01, OriginalRate = 3450.0 };
        Assert.True(item.IsChanged);
    }

    [Fact]
    public void IsChanged_NegativeDifference_ReturnsTrue()
    {
        var item = new CurrencyRateEditItem { Rate = 3400.0, OriginalRate = 3450.0 };
        Assert.True(item.IsChanged);
    }

    [Fact]
    public void IsChanged_BothZero_ReturnsFalse()
    {
        var item = new CurrencyRateEditItem { Rate = 0.0, OriginalRate = 0.0 };
        Assert.False(item.IsChanged);
    }

    [Fact]
    public void DefaultCode_IsEmpty()
    {
        var item = new CurrencyRateEditItem();
        Assert.Equal(string.Empty, item.Code);
    }

    [Fact]
    public void DefaultName_IsEmpty()
    {
        var item = new CurrencyRateEditItem();
        Assert.Equal(string.Empty, item.Name);
    }
}

public class SignalRRateUpdateSimulationTests
{
    [Fact]
    public void RateList_UpdateExisting_ChangesRateInPlace()
    {
        var rates = new List<CurrencyRate>
        {
            new() { Code = "USD", Rate = 3450.0 },
            new() { Code = "EUR", Rate = 3800.0 }
        };

        var updated = new CurrencyRate { Code = "USD", Rate = 3500.0 };
        var existing = rates.FirstOrDefault(x => x.Code == updated.Code);
        if (existing != null)
            existing.Rate = updated.Rate;

        Assert.Equal(3500.0, rates.First(x => x.Code == "USD").Rate);
        Assert.Equal(3800.0, rates.First(x => x.Code == "EUR").Rate);
    }

    [Fact]
    public void RateList_UpdateNonExistent_AddsNewRate()
    {
        var rates = new List<CurrencyRate>
        {
            new() { Code = "USD", Rate = 3450.0 }
        };

        var updated = new CurrencyRate { Code = "JPY", Rate = 23.5 };
        var existing = rates.FirstOrDefault(x => x.Code == updated.Code);
        if (existing == null)
            rates.Add(updated);

        Assert.Equal(2, rates.Count);
        Assert.Contains(rates, r => r.Code == "JPY" && r.Rate == 23.5);
    }

    [Fact]
    public void RateList_UpdateExisting_DoesNotAddDuplicate()
    {
        var rates = new List<CurrencyRate>
        {
            new() { Code = "USD", Rate = 3450.0 }
        };

        var updated = new CurrencyRate { Code = "USD", Rate = 3600.0 };
        var existing = rates.FirstOrDefault(x => x.Code == updated.Code);
        if (existing == null)
            rates.Add(updated);
        else
            existing.Rate = updated.Rate;

        Assert.Single(rates);
        Assert.Equal(3600.0, rates[0].Rate);
    }
}
