using Shared;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;

namespace TellerApp.Services;

public sealed class ApiClient
{
    private readonly HttpClient _http;
    private readonly JsonSerializerOptions _json = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public string? BaseUrl { get; private set; }

    public ApiClient()
    {
        var handler = new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback =
                HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        };

        _http = new HttpClient(handler);
    }

    private async Task EnsureServerFound()
    {
        if (!string.IsNullOrWhiteSpace(BaseUrl))
            return;

        BaseUrl = await UDPClient.SearchForServer();

        if (BaseUrl == null)
            throw new InvalidOperationException("Server not found through UDP broadcast.");
    }

    private async Task<string> Url(string path)
    {
        await EnsureServerFound();
        return $"{BaseUrl!.TrimEnd('/')}/{path.TrimStart('/')}";
    }

    private async Task<T> ReadOrThrow<T>(HttpResponseMessage res)
    {
        var body = await res.Content.ReadAsStringAsync();

        if (!res.IsSuccessStatusCode)
            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(body)
                    ? res.ReasonPhrase
                    : body
            );

        var data = JsonSerializer.Deserialize<T>(body, _json);

        return data ?? throw new InvalidOperationException(
            "Server returned empty response."
        );
    }

    private async Task OkOrThrow(HttpResponseMessage res)
    {
        if (!res.IsSuccessStatusCode)
        {
            var body = await res.Content.ReadAsStringAsync();

            throw new InvalidOperationException(
                string.IsNullOrWhiteSpace(body)
                    ? res.ReasonPhrase
                    : body
            );
        }
    }

    public async Task<Teller> Login(string name, string password)
    {
        var res = await _http.PostAsJsonAsync(
            await Url("/teller/login"),
            new TellerLoginRequest(name, password)
        );

        return await ReadOrThrow<Teller>(res);
    }

    public async Task<NextCustomerResponse> CallNext(int displayId, int tellerId)
    {
        var res = await _http.GetAsync(
            await Url($"/customer/next?displayId={displayId}&tellerId={tellerId}")
        );

        return await ReadOrThrow<NextCustomerResponse>(res);
    }

    public async Task<Customer> AddCustomer(string name, string registNumber)
    {
        var res = await _http.PostAsJsonAsync(
            await Url("/customer/add"),
            new AddCustomerRequest(name, registNumber)
        );

        return await ReadOrThrow<Customer>(res);
    }

    public async Task<CustomerInfoResponse> GetCustomer(string registNumber)
    {
        var res = await _http.GetAsync(
            await Url($"/customer/{Uri.EscapeDataString(registNumber)}")
        );

        return await ReadOrThrow<CustomerInfoResponse>(res);
    }

    public async Task AddAccount(int customerId, string accountType)
    {
        var res = await _http.PostAsJsonAsync(
            await Url("/customer/account/add"),
            new AddAccountRequest(customerId, accountType)
        );

        await OkOrThrow(res);
    }

    public async Task<BalanceChangeResponse> Deposit(
        int customerId,
        string accountNumber,
        double amount)
    {
        var res = await _http.PostAsJsonAsync(
            await Url("/account/deposit"),
            new ChangeBalanceRequest(customerId, accountNumber, amount)
        );

        return await ReadOrThrow<BalanceChangeResponse>(res);
    }

    public async Task<BalanceChangeResponse> Withdraw(
        int customerId,
        string accountNumber,
        double amount)
    {
        var res = await _http.PostAsJsonAsync(
            await Url("/account/withdraw"),
            new ChangeBalanceRequest(customerId, accountNumber, amount)
        );

        return await ReadOrThrow<BalanceChangeResponse>(res);
    }

    public async Task<TransferResponse> Transfer(
        int customerId,
        string fromAccount,
        string targetAccount,
        double amount)
    {
        var res = await _http.PostAsJsonAsync(
            await Url($"/account/transfer/{targetAccount}"),
            new ChangeBalanceRequest(customerId, fromAccount, amount)
        );

        return await ReadOrThrow<TransferResponse>(res);
    }

    public async Task<CurrencyRate> UpdateCurrencyRate(string code, double rate)
    {
        var res = await _http.PutAsync(
            await Url($"/currency-rates/{code.ToUpper()}?rate={rate}"),
            null
        );

        return await ReadOrThrow<CurrencyRate>(res);
    }

    public async Task<List<CurrencyRate>> GetCurrencyRates()
    {
        return await _http.GetFromJsonAsync<List<CurrencyRate>>(
            await Url("/currency-rates")
        ) ?? new();
    }
}
