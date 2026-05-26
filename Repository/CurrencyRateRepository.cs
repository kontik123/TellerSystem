using db;
using IRepository;
using Shared;

namespace Repository;


/// <summary>
/// CurrencyRate хүснэгттэй ажиллах SQLite repository.
/// Валютын ханшийн жагсаалт авах болон ханш нэмэх/шинэчлэх үйлдлүүдийг гүйцэтгэнэ.
/// </summary>
public class CurrencyRateRepository : ICurrencyRateRepository
{
    private readonly DB _db = new();

    /// <summary>
    /// CurrencyRate хүснэгтээс бүх валютын ханшийг кодоор эрэмбэлж уншина.
    /// </summary>
    /// <returns>Валютын ханшийн жагсаалт. Ханш байхгүй бол хоосон жагсаалт.</returns>
    public async Task<List<CurrencyRate>> GetAll()
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT code, rate
            FROM CurrencyRate
            ORDER BY code;
        """;

        using var reader = await command.ExecuteReaderAsync();

        var rates = new List<CurrencyRate>();

        while (await reader.ReadAsync())
        {
            rates.Add(new CurrencyRate
            {
                Code = reader.GetString(0),
                Rate = reader.GetDouble(1)
            });
        }

        return rates;
    }

    /// <summary>
    /// Валютын ханшийг нэмнэ. Тухайн код өмнө нь байвал ханшийг шинэчилнэ.
    /// </summary>
    /// <param name="code">Валютын ISO код.</param>
    /// <param name="rate">Хадгалах шинэ ханш.</param>
    public async Task Upsert(string code, double rate)
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO CurrencyRate(code, rate)
            VALUES ($code, $rate)
            ON CONFLICT(code) DO UPDATE SET
                rate = excluded.rate;
        """;

        command.Parameters.AddWithValue("$code", code.ToUpper());
        command.Parameters.AddWithValue("$rate", rate);

        await command.ExecuteNonQueryAsync();
    }
}
