using IRepository;

namespace QueueService;

/// <summary>
/// Харилцагчийн дугаарын дарааллыг удирдана.
/// Дугаар нь display protocol-ийн byte талбарт багтахын тулд 1-255 хооронд эргэлдэнэ.
/// </summary>
public sealed class CustomerQueue
{
    private readonly ICustomerQueueRepository _customerQueueRepository;
    private readonly object _lock = new();

    private int _nextNumber = 1;

    public CustomerQueue(ICustomerQueueRepository customerQueueRepository)
    {
        _customerQueueRepository = customerQueueRepository;
    }

    /// <summary>
    /// Давхардаагүй дараагийн дугаарыг олж дараалалд нэмнэ.
    /// </summary>
    public async Task<int> EnqueueCustomer()
    {
        var activeNumbers = await _customerQueueRepository.GetActiveNumbers();

        int value;

        lock (_lock)
        {
            value = _nextNumber;

            while (activeNumbers.Contains(value))
            {
                value++;

                if (value > 255)
                    value = 1;

                if (value == _nextNumber)
                    throw new InvalidOperationException("Queue is full.");
            }

            _nextNumber = value + 1;

            if (_nextNumber > 255)
                _nextNumber = 1;
        }

        await _customerQueueRepository.Enqueue(value);

        return value;
    }

    /// <summary>
    /// Хамгийн эхэнд хүлээгдэж буй дугаарыг дуудаж status-ыг Called болгоно.
    /// </summary>
    public async Task<int?> DequeueCustomer()
    {
        return await _customerQueueRepository.Dequeue();
    }

    /// <summary>
    /// Дараалалд хүлээж буй (Waiting төлөвтэй) дугаарын тоог буцаана.
    /// </summary>
    public async Task<int> GetWaitingCount()
    {
        return await _customerQueueRepository.GetWaitingCount();
    }

    /// <summary>
    /// Дарааллыг цэвэрлэж дараагийн дугаарыг дахин 1-ээс эхлүүлнэ.
    /// </summary>
    public async Task CleanQueue()
    {
        await _customerQueueRepository.CleanQueue();

        lock (_lock)
        {
            _nextNumber = 1;
        }
    }
}
