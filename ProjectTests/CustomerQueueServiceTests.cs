using IRepository;
using QueueService;

namespace QMSTests;

public class CustomerQueueServiceTests
{
    [Fact]
    public async Task EnqueueCustomer_UsesFirstAvailableNumber()
    {
        var repo = new FakeCustomerQueueRepository();
        var queue = new CustomerQueue(repo);

        int first = await queue.EnqueueCustomer();
        int second = await queue.EnqueueCustomer();

        Assert.Equal(1, first);
        Assert.Equal(2, second);
        Assert.Equal(new[] { 1, 2 }, repo.Enqueued);
    }

    [Fact]
    public async Task EnqueueCustomer_SkipsActiveNumbersAndWraps()
    {
        var repo = new FakeCustomerQueueRepository(
            Enumerable.Range(1, 254).ToList()
        );
        var queue = new CustomerQueue(repo);

        int value = await queue.EnqueueCustomer();

        Assert.Equal(255, value);
        Assert.Equal(255, repo.Enqueued.Single());
    }

    [Fact]
    public async Task EnqueueCustomer_ThrowsWhenQueueIsFull()
    {
        var repo = new FakeCustomerQueueRepository(
            Enumerable.Range(1, 255).ToList()
        );
        var queue = new CustomerQueue(repo);

        await Assert.ThrowsAsync<InvalidOperationException>(
            () => queue.EnqueueCustomer()
        );
        Assert.Empty(repo.Enqueued);
    }

    [Fact]
    public async Task CleanQueue_ResetsNextNumber()
    {
        var repo = new FakeCustomerQueueRepository();
        var queue = new CustomerQueue(repo);

        Assert.Equal(1, await queue.EnqueueCustomer());
        await queue.CleanQueue();
        Assert.Equal(1, await queue.EnqueueCustomer());

        Assert.Equal(1, repo.CleanCount);
    }

    [Fact]
    public async Task DequeueCustomer_ReturnsRepositoryValue()
    {
        var repo = new FakeCustomerQueueRepository { NextDequeued = 42 };
        var queue = new CustomerQueue(repo);

        Assert.Equal(42, await queue.DequeueCustomer());

        repo.NextDequeued = null;
        Assert.Null(await queue.DequeueCustomer());
    }

    private sealed class FakeCustomerQueueRepository : ICustomerQueueRepository
    {
        private readonly List<int> _activeNumbers;

        public FakeCustomerQueueRepository(List<int>? activeNumbers = null)
        {
            _activeNumbers = activeNumbers ?? new List<int>();
        }

        public List<int> Enqueued { get; } = new();
        public int? NextDequeued { get; set; }
        public int CleanCount { get; private set; }

        public Task Enqueue(int value)
        {
            Enqueued.Add(value);
            _activeNumbers.Add(value);
            return Task.CompletedTask;
        }

        public Task<int?> Dequeue()
        {
            return Task.FromResult(NextDequeued);
        }

        public Task<List<int>> GetActiveNumbers()
        {
            return Task.FromResult(_activeNumbers.ToList());
        }

        public Task CleanQueue()
        {
            CleanCount++;
            _activeNumbers.Clear();
            return Task.CompletedTask;
        }
    }
}
