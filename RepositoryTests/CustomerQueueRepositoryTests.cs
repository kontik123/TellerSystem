using Repository;

namespace RepositoryTests;

public class CustomerQueueRepositoryTests : IDisposable
{
    private readonly TestDbContext _db = new();
    private readonly CustomerQueueRepository _repo = new();

    public void Dispose() => _db.Dispose();

    [Fact]
    public async Task Dequeue_EmptyQueue_ReturnsNull()
    {
        Assert.Null(await _repo.Dequeue());
    }

    [Fact]
    public async Task Enqueue_ThenDequeue_ReturnsSameNumber()
    {
        await _repo.Enqueue(42);
        Assert.Equal(42, await _repo.Dequeue());
    }

    [Fact]
    public async Task Dequeue_ReturnsOldestFirst()
    {
        await _repo.Enqueue(5);
        await Task.Delay(10);
        await _repo.Enqueue(10);
        await Task.Delay(10);
        await _repo.Enqueue(3);

        Assert.Equal(5, await _repo.Dequeue());
        Assert.Equal(10, await _repo.Dequeue());
        Assert.Equal(3, await _repo.Dequeue());
    }

    [Fact]
    public async Task GetActiveNumbers_EmptyQueue_ReturnsEmpty()
    {
        Assert.Empty(await _repo.GetActiveNumbers());
    }

    [Fact]
    public async Task GetActiveNumbers_AfterEnqueue_ContainsNumber()
    {
        await _repo.Enqueue(7);
        var active = await _repo.GetActiveNumbers();
        Assert.Contains(7, active);
    }

    [Fact]
    public async Task GetActiveNumbers_AfterDequeue_StillContainsCalledNumber()
    {
        await _repo.Enqueue(9);
        await _repo.Dequeue();

        var active = await _repo.GetActiveNumbers();
        Assert.Contains(9, active);
    }

    [Fact]
    public async Task CleanQueue_RemovesAllEntries()
    {
        await _repo.Enqueue(1);
        await _repo.Enqueue(2);
        await _repo.CleanQueue();

        Assert.Null(await _repo.Dequeue());
        Assert.Empty(await _repo.GetActiveNumbers());
    }

    [Fact]
    public async Task Enqueue_MultipleNumbers_AllTrackedAsActive()
    {
        await _repo.Enqueue(10);
        await _repo.Enqueue(20);
        await _repo.Enqueue(30);

        var active = await _repo.GetActiveNumbers();
        Assert.Equal(3, active.Count);
        Assert.Contains(10, active);
        Assert.Contains(20, active);
        Assert.Contains(30, active);
    }

    [Fact]
    public async Task Dequeue_SecondCallWithOneItem_ReturnsNull()
    {
        await _repo.Enqueue(99);
        await _repo.Dequeue();
        Assert.Null(await _repo.Dequeue());
    }
}
