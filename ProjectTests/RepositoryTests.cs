using db;
using Microsoft.Data.Sqlite;
using Repository;
using Shared;

namespace QMSTests;

public class RepositoryTests
{
    [Fact]
    public async Task CustomerRepository_AddsFindsAndListsCustomers()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var repo = new CustomerRepository();

        await repo.AddCustomer("Alice", "AA123");
        await repo.AddCustomer("Bob", "BB456");

        Customer? aliceByReg = await repo.GetCustomerByRegistNumber("AA123");
        Customer? aliceById = await repo.GetCustomerByCustomerId(aliceByReg!.Id);
        List<Customer> customers = await repo.GetAllCustomers();

        Assert.Equal(("Alice", "AA123"), (aliceByReg.Name, aliceByReg.RegistNumber));
        Assert.Equal(aliceByReg, aliceById);
        Assert.Equal(new[] { "Alice", "Bob" }, customers.Select(x => x.Name));
        Assert.Null(await repo.GetCustomerByRegistNumber("missing"));
        Assert.Null(await repo.GetCustomerByCustomerId(-1));
    }

    [Fact]
    public async Task TellerRepository_AddsFindsAndListsTellers()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var repo = new TellerRepository();

        await repo.AddTeller("teller1", "pw1");
        await repo.AddTeller("teller2", "pw2");

        Teller? teller = await repo.GetTeller("teller1");
        List<Teller> tellers = await repo.GetAllTellers();

        Assert.NotNull(teller);
        Assert.Equal(("teller1", "pw1"), (teller.Name, teller.Password));
        Assert.Equal(new[] { "teller1", "teller2" }, tellers.Select(x => x.Name));
        Assert.Null(await repo.GetTeller("missing"));
    }

    [Fact]
    public async Task AccountRepository_ManagesAccountsAndBalances()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var customerRepo = new CustomerRepository();
        var accountRepo = new AccountRepository();

        await customerRepo.AddCustomer("Alice", "AA123");
        Customer customer = (await customerRepo.GetCustomerByRegistNumber("AA123"))!;

        await accountRepo.AddAccount(customer.Id, "Savings");
        await accountRepo.AddAccount(customer.Id, "Checking");

        List<Account> accounts = await accountRepo.GetAccountsByCustomerId(customer.Id);
        List<Account> customerAccounts = await customerRepo.GetAccountsByCustomerId(customer.Id);

        Assert.Equal(new[] { "5000000000000001", "5000000000000002" }, accounts.Select(x => x.AccountNumber));
        Assert.Equal(accounts, customerAccounts);

        Account first = (await accountRepo.GetAccount("5000000000000001"))!;
        Assert.Equal((customer.Id, "Savings", 0), (first.CustomerId, first.AccountType, first.Balance));

        await accountRepo.UpdateBalance(customer.Id, first.AccountNumber, 150);
        Assert.Equal(150, (await accountRepo.GetAccount(first.AccountNumber))!.Balance);

        await accountRepo.DeleteAccount(customer.Id, first.AccountNumber);
        Assert.Null(await accountRepo.GetAccount(first.AccountNumber));
        Assert.Single(await accountRepo.GetAccountsByCustomerId(customer.Id));
        Assert.Empty(await accountRepo.GetAccountsByCustomerId(-1));
    }

    [Fact]
    public async Task AccountRepository_CreateAccountNumber_ReturnsNullForInvalidLatestAccount()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var db = new DB();

        using var connection = db.Connect();
        await connection.OpenAsync();
        using var transaction = connection.BeginTransaction();

        using var command = connection.CreateCommand();
        command.Transaction = transaction;
        command.CommandText = """
            INSERT INTO Customer(id, name, registNumber)
            VALUES (1, 'Alice', 'AA123');

            INSERT INTO Account(
                customer_id,
                account_number,
                account_type,
                balance,
                created_date
            )
            VALUES (1, 'not-a-number', 'Savings', 0, 1);
        """;
        await command.ExecuteNonQueryAsync();

        var repo = new AccountRepository();

        Assert.Null(await repo.CreateAccountNumber(connection, transaction));

        transaction.Commit();
    }

    [Fact]
    public async Task AccountRepository_AddAccount_RollsBackWhenSchemaIsMissing()
    {
        using var context = DatabaseTestContext.CreateEmpty();
        var repo = new AccountRepository();

        await Assert.ThrowsAsync<SqliteException>(
            () => repo.AddAccount(1, "Savings")
        );
    }

    [Fact]
    public async Task CustomerQueueRepository_EnqueuesDequeuesAndCleansQueue()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var repo = new CustomerQueueRepository();

        Assert.Null(await repo.Dequeue());

        await repo.Enqueue(10);
        await repo.Enqueue(11);

        Assert.Equal(new[] { 10, 11 }, await repo.GetActiveNumbers());
        Assert.Equal(10, await repo.Dequeue());
        Assert.Equal(new[] { 10, 11 }, await repo.GetActiveNumbers());
        Assert.Equal(11, await repo.Dequeue());
        Assert.Null(await repo.Dequeue());

        await repo.CleanQueue();
        Assert.Empty(await repo.GetActiveNumbers());
    }

    [Fact]
    public async Task CurrencyRateRepository_UpsertsAndSortsRates()
    {
        using var context = DatabaseTestContext.CreateInitialized();
        var repo = new CurrencyRateRepository();

        Assert.Empty(await repo.GetAll());

        await repo.Upsert("usd", 3450.25);
        await repo.Upsert("eur", 3700);
        await repo.Upsert("USD", 3500);

        List<CurrencyRate> rates = await repo.GetAll();

        Assert.Equal(new[] { "EUR", "USD" }, rates.Select(x => x.Code));
        Assert.Equal(new[] { 3700.0, 3500.0 }, rates.Select(x => x.Rate));
    }

    private sealed class DatabaseTestContext : IDisposable
    {
        private readonly string _originalConnectionString;
        private readonly string _databasePath;

        private DatabaseTestContext(bool initialize)
        {
            _originalConnectionString = DB.ConnectionString;
            _databasePath = Path.Combine(
                Path.GetTempPath(),
                $"{Guid.NewGuid():N}.db"
            );
            DB.ConnectionString = $"Data Source={_databasePath};Pooling=False";

            if (initialize)
                new DB().Init();
        }

        public static DatabaseTestContext CreateInitialized()
        {
            return new DatabaseTestContext(initialize: true);
        }

        public static DatabaseTestContext CreateEmpty()
        {
            return new DatabaseTestContext(initialize: false);
        }

        public void Dispose()
        {
            SqliteConnection.ClearAllPools();
            DB.ConnectionString = _originalConnectionString;

            for (int attempt = 0; attempt < 5 && File.Exists(_databasePath); attempt++)
            {
                try
                {
                    File.Delete(_databasePath);
                    break;
                }
                catch (IOException)
                {
                    Thread.Sleep(50);
                }
            }
        }
    }
}
