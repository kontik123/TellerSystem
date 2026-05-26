using IRepository;

namespace ServerTests;

internal class FakeQueueRepository : ICustomerQueueRepository
{
    private readonly List<int> _waiting = new();

    public Task Enqueue(int value)
    {
        _waiting.Add(value);
        return Task.CompletedTask;
    }

    public Task<int?> Dequeue()
    {
        if (_waiting.Count == 0)
            return Task.FromResult<int?>(null);

        var value = _waiting[0];
        _waiting.RemoveAt(0);
        return Task.FromResult<int?>(value);
    }

    public Task<List<int>> GetActiveNumbers() =>
        Task.FromResult(_waiting.ToList());

    public Task CleanQueue()
    {
        _waiting.Clear();
        return Task.CompletedTask;
    }
}
