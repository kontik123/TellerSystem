using Microsoft.Data.Sqlite;
using Xunit;

[assembly: CollectionBehavior(DisableTestParallelization = true)]

namespace RepositoryTests;

public sealed class TestDbContext : IDisposable
{
    private readonly string _originalDir;
    public readonly string TempDir;

    public TestDbContext()
    {
        SqliteConnection.ClearAllPools();

        _originalDir = Directory.GetCurrentDirectory();
        TempDir = Path.Combine(Path.GetTempPath(), Path.GetRandomFileName());
        Directory.CreateDirectory(TempDir);
        Directory.SetCurrentDirectory(TempDir);

        new db.DB().Init();
    }

    public void Dispose()
    {
        SqliteConnection.ClearAllPools();
        Directory.SetCurrentDirectory(_originalDir);

        try { Directory.Delete(TempDir, true); } catch { }
    }
}
