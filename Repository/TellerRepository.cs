using db;
using IRepository;
using Shared;

namespace Repository;

/// <summary>
/// Teller хүснэгттэй ажиллах SQLite repository.
/// Теллер бүртгэх, нэрээр хайх, бүх теллерийг унших үйлдлүүдийг гүйцэтгэнэ.
/// </summary>
public class TellerRepository : ITellerRepository
{
    private readonly DB _db = new();

    /// <summary>
    /// Шинэ теллерийг Teller хүснэгтэд нэмнэ.
    /// </summary>
    /// <param name="name">Теллерийн нэр.</param>
    /// <param name="password">Теллерийн нууц үг.</param>
    public async Task AddTeller(string name, string password)
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            INSERT INTO Teller(name, password)
            VALUES ($name, $password);
        """;

        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$password", password);

        await command.ExecuteNonQueryAsync();
    }

    /// <summary>
    /// Теллерийг нэрээр хайна.
    /// </summary>
    /// <param name="name">Хайх теллерийн нэр.</param>
    /// <returns>Теллер олдвол <see cref="Teller"/> объект, олдохгүй бол null.</returns>
    public async Task<Teller?> GetTeller(string name)
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, name, password
            FROM Teller
            WHERE name = $name
            LIMIT 1;
        """;

        command.Parameters.AddWithValue("$name", name);

        using var reader = await command.ExecuteReaderAsync();

        if (!await reader.ReadAsync())
            return null;

        return new Teller(
            reader.GetInt32(0),
            reader.GetString(1),
            reader.GetString(2)
        );
    }

    /// <summary>
    /// Teller хүснэгтэд байгаа бүх теллерийг уншина.
    /// </summary>
    /// <returns>Бүх теллерийн жагсаалт. Теллер байхгүй бол хоосон жагсаалт.</returns>
    public async Task<List<Teller>> GetAllTellers()
    {
        using var connection = _db.Connect();
        await connection.OpenAsync();

        using var command = connection.CreateCommand();

        command.CommandText = """
            SELECT id, name, password
            FROM Teller;
        """;

        using var reader = await command.ExecuteReaderAsync();

        var tellers = new List<Teller>();

        while (await reader.ReadAsync())
        {
            tellers.Add(new Teller(
                reader.GetInt32(0),
                reader.GetString(1),
                reader.GetString(2)
            ));
        }

        return tellers;
    }
}
