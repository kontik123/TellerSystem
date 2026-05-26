using QueueService;

namespace ServerTests;

public class CustomerQueueTests
{
    private static CustomerQueue MakeQueue(FakeQueueRepository? repo = null)
        => new CustomerQueue(repo ?? new FakeQueueRepository());

    [Fact]
    public async Task EnqueueCustomer_FirstCall_Returns1()
    {
        var result = await MakeQueue().EnqueueCustomer();
        Assert.Equal(1, result);
    }

    [Fact]
    public async Task EnqueueCustomer_SecondCall_Returns2()
    {
        var queue = MakeQueue();
        await queue.EnqueueCustomer();
        Assert.Equal(2, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_SkipsNumberAlreadyInRepo()
    {
        var repo = new FakeQueueRepository();
        await repo.Enqueue(1);
        var queue = new CustomerQueue(repo);

        Assert.Equal(2, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_SkipsMultipleActiveNumbers()
    {
        var repo = new FakeQueueRepository();
        await repo.Enqueue(1);
        await repo.Enqueue(2);
        await repo.Enqueue(3);
        var queue = new CustomerQueue(repo);

        Assert.Equal(4, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task DequeueCustomer_EmptyQueue_ReturnsNull()
    {
        Assert.Null(await MakeQueue().DequeueCustomer());
    }

    [Fact]
    public async Task DequeueCustomer_AfterEnqueue_ReturnsEnqueuedValue()
    {
        var queue = MakeQueue();
        await queue.EnqueueCustomer();
        Assert.Equal(1, await queue.DequeueCustomer());
    }

    [Fact]
    public async Task DequeueCustomer_MultipleItems_ReturnsFifo()
    {
        var queue = MakeQueue();
        await queue.EnqueueCustomer(); // 1
        await queue.EnqueueCustomer(); // 2
        await queue.EnqueueCustomer(); // 3

        Assert.Equal(1, await queue.DequeueCustomer());
        Assert.Equal(2, await queue.DequeueCustomer());
        Assert.Equal(3, await queue.DequeueCustomer());
    }

    [Fact]
    public async Task CleanQueue_ResetsNextNumberTo1()
    {
        var queue = MakeQueue();
        await queue.EnqueueCustomer(); // 1
        await queue.EnqueueCustomer(); // 2
        await queue.CleanQueue();

        Assert.Equal(1, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task CleanQueue_EmptiesTheRepo()
    {
        var repo = new FakeQueueRepository();
        var queue = new CustomerQueue(repo);
        await queue.EnqueueCustomer();
        await queue.CleanQueue();

        Assert.Null(await queue.DequeueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_AllSlotsFull_ThrowsInvalidOperation()
    {
        var repo = new FakeQueueRepository();
        for (int i = 1; i <= 255; i++)
            await repo.Enqueue(i);

        var queue = new CustomerQueue(repo);
        await Assert.ThrowsAsync<InvalidOperationException>(() => queue.EnqueueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_WrapsAroundAt255()
    {
        var repo = new FakeQueueRepository();
        for (int i = 2; i <= 255; i++)
            await repo.Enqueue(i);

        var queue = new CustomerQueue(repo);
        Assert.Equal(1, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_ConcurrentCalls_ProduceUniqueNumbers()
    {
        var queue = MakeQueue();
        var tasks = Enumerable.Range(0, 20)
            .Select(_ => queue.EnqueueCustomer())
            .ToArray();

        var results = await Task.WhenAll(tasks);
        Assert.Equal(20, results.Distinct().Count());
    }

    [Fact]
    public async Task EnqueueCustomer_AfterDequeue_ReusesSlot()
    {
        var queue = MakeQueue();
        await queue.EnqueueCustomer(); // 1
        await queue.DequeueCustomer(); // removes 1 from repo

        // _nextNumber is now 2, and repo is empty, so next should be 2
        Assert.Equal(2, await queue.EnqueueCustomer());
    }

    [Fact]
    public async Task EnqueueCustomer_Returns255AtMostBeforeWrap()
    {
        var queue = MakeQueue();
        int last = 0;
        for (int i = 0; i < 255; i++)
        {
            last = await queue.EnqueueCustomer();
        }
        Assert.InRange(last, 1, 255);
    }
}
