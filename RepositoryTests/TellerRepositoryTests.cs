using Repository;
using Shared;

namespace RepositoryTests;

public class TellerRepositoryTests : IDisposable
{
    private readonly TestDbContext _db = new();
    private readonly TellerRepository _repo = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task AddTeller_ThenGetTeller_ReturnsSameTeller()
    {
        await _repo.AddTeller("Alice", "secret");
        var teller = await _repo.GetTeller("Alice");

        Assert.NotNull(teller);
        Assert.Equal("Alice", teller.Name);
        Assert.Equal("secret", teller.Password);
    }

    [Fact]
    public async Task GetTeller_UnknownName_ReturnsNull()
    {
        Assert.Null(await _repo.GetTeller("nobody"));
    }

    [Fact]
    public async Task GetAllTellers_EmptyDb_ReturnsEmptyList()
    {
        Assert.Empty(await _repo.GetAllTellers());
    }

    [Fact]
    public async Task GetAllTellers_AfterAdding_ReturnsAll()
    {
        await _repo.AddTeller("T1", "p1");
        await _repo.AddTeller("T2", "p2");

        var tellers = await _repo.GetAllTellers();
        Assert.Equal(2, tellers.Count);
        Assert.Contains(tellers, t => t.Name == "T1");
        Assert.Contains(tellers, t => t.Name == "T2");
    }

    [Fact]
    public async Task GetTeller_ReturnsCorrectPasswordForMultipleTellers()
    {
        await _repo.AddTeller("T1", "pass1");
        await _repo.AddTeller("T2", "pass2");

        var t2 = await _repo.GetTeller("T2");
        Assert.NotNull(t2);
        Assert.Equal("pass2", t2.Password);
    }

    [Fact]
    public async Task AddTeller_AssignsPositiveId()
    {
        await _repo.AddTeller("Bob", "pw");
        var teller = await _repo.GetTeller("Bob");
        Assert.NotNull(teller);
        Assert.True(teller.Id > 0);
    }
}
