using db;
using Microsoft.Data.Sqlite;
using IRepository;
using Shared;

namespace Repository;

/// <summary>
/// Account хүснэгттэй ажиллах SQLite repository.
/// Данс үүсгэх, данс хайх, харилцагчийн дансууд авах, үлдэгдэл шинэчлэх, данс устгах үйлдлүүдийг гүйцэтгэнэ.
/// </summary>
public class AccountRepository : IAccountRepository
{
    private readonly DB _db = new();

    /// <summary>
    /// Харилцагчид шинэ данс үүсгэнэ. Дансны дугаарыг хамгийн сүүлийн дансны дугаараас нэгээр нэмэгдүүлж үүсгэнэ.
    /// </summary>
    /// <param name="customerId">Данс үүсгэх харилцагчийн ID.</param>
    /// <param name="accountType">Үүсгэх дансны төрөл.</param>
    public async Task AddAccount(
        int customerId,
        string accountType
    )
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var transaction = connection.BeginTransaction();

        try
        {
            long accountNumber =
                await CreateAccountNumber(connection, transaction)
                ?? 5000000000000000;

            accountNumber++;

            using var command = connection.CreateCommand();

            command.Transaction = transaction;

            command.CommandText = """
                INSERT INTO Account(
                    customer_id,
                    account_number,
                    account_type,
                    balance,
                    created_date
                )
                VALUES (
                    $customerId,
                    $accountNumber,
                    $accountType,
                    0,
                    $createdDate
                );
            """;

            command.Parameters.AddWithValue(
                "$customerId",
                customerId
            );

            command.Parameters.AddWithValue(
                "$accountNumber",
                accountNumber.ToString()
            );

            command.Parameters.AddWithValue(
                "$accountType",
                accountType
            );

            command.Parameters.AddWithValue(
                "$createdDate",
                DateTimeOffset.UtcNow.ToUnixTimeSeconds()
            );

            await command.ExecuteNonQueryAsync();

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }
    }

    /// <summary>
    /// Account хүснэгтээс хамгийн их дансны дугаарыг уншиж дараагийн дугаар үүсгэх суурь утгыг буцаана.
    /// </summary>
    /// <param name="connection">Ашиглах SQLite connection.</param>
    /// <param name="transaction">Данс үүсгэх үйлдэлтэй хамт ашиглах SQLite transaction.</param>
    /// <returns>Хамгийн сүүлийн дансны дугаар long хэлбэрээр, данс байхгүй эсвэл parse хийх боломжгүй бол null.</returns>
    public async Task<long?> CreateAccountNumber(
        SqliteConnection connection,
        SqliteTransaction transaction
    )
    {
        using var command = connection.CreateCommand();

        command.Transaction = transaction;

        command.CommandText = """
            SELECT account_number
            FROM Account
            ORDER BY account_number DESC
            LIMIT 1
        """;

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
        {
            return null;
        }

        string accountNumber = reader.GetString(0);

        return long.TryParse(accountNumber, out long value)
            ? value
            : null;
    }

    /// <summary>
    /// Дансны дугаараар нэг дансны мэдээлэл хайна.
    /// </summary>
    /// <param name="accountNumber">Хайх дансны дугаар.</param>
    /// <returns>Данс олдвол <see cref="Account"/> объект, олдохгүй бол null.</returns>
    public async Task<Account?> GetAccount(
        string accountNumber
    )
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                id,
                customer_id,
                account_number,
                account_type,
                balance,
                created_date
            FROM Account
            WHERE account_number = $accountNumber
            LIMIT 1;
        """;

        command.Parameters.AddWithValue("$accountNumber", accountNumber);

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Account(
            reader.GetInt32(0),
            reader.GetInt32(1),
            reader.GetString(2),
            reader.GetString(3),
            reader.GetInt32(4),
            reader.GetInt64(5)
        );
    }

    /// <summary>
    /// Тухайн харилцагчид харьяалагдах бүх дансыг уншина.
    /// </summary>
    /// <param name="customerId">Данснуудыг нь авах харилцагчийн ID.</param>
    /// <returns>Харилцагчийн дансны жагсаалт. Данс байхгүй бол хоосон жагсаалт.</returns>
    public async Task<List<Account>> GetAccountsByCustomerId(int customerId)
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT
                id,
                customer_id,
                account_number,
                account_type,
                balance,
                created_date
            FROM Account
            WHERE customer_id = $customerId;
        """;

        command.Parameters.AddWithValue("$customerId", customerId);

        using var reader = await command.ExecuteReaderAsync();

        var accounts = new List<Account>();

        while (await reader.ReadAsync())
        {
            accounts.Add(new Account(
                reader.GetInt32(0),
                reader.GetInt32(1),
                reader.GetString(2),
                reader.GetString(3),
                reader.GetInt32(4),
                reader.GetInt64(5)
            ));
        }

        return accounts;
    }

    /// <summary>
    /// Харилцагчийн тодорхой дансны үлдэгдлийг шинэчилнэ.
    /// </summary>
    /// <param name="customerId">Данс эзэмшигч харилцагчийн ID.</param>
    /// <param name="accountNumber">Шинэчлэх дансны дугаар.</param>
    /// <param name="balance">Шинэ үлдэгдэл.</param>
    public async Task UpdateBalance(
        int customerId,
        string accountNumber,
        double balance
    )
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            UPDATE Account
            SET balance = $balance
            WHERE customer_id = $customerId
            AND account_number = $accountNumber;
        """;

        command.Parameters.AddWithValue("$balance", balance);
        command.Parameters.AddWithValue("$customerId", customerId);
        command.Parameters.AddWithValue("$accountNumber", accountNumber);

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Харилцагчийн тодорхой дансыг устгана.
    /// </summary>
    /// <param name="customerId">Данс эзэмшигч харилцагчийн ID.</param>
    /// <param name="accountNumber">Устгах дансны дугаар.</param>
    public async Task DeleteAccount(
        int customerId,
        string accountNumber
    )
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            DELETE FROM Account
            WHERE customer_id = $customerId
            AND account_number = $accountNumber;
        """;

        command.Parameters.AddWithValue("$customerId", customerId);
        command.Parameters.AddWithValue("$accountNumber", accountNumber);

        await command.ExecuteNonQueryAsync();
    }
}
