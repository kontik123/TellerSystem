using QMS;

namespace QMSTests;

public class QMSAdditionalTests
{
    [Fact]
    public async Task GenerateTicketImageAsync_QueueNumber1_ReturnsImageBytes()
    {
        var handler = new FakeHttpMessageHandler("1");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_QueueNumber255_ReturnsImageBytes()
    {
        var handler = new FakeHttpMessageHandler("255");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_EmptyResponse_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler(string.Empty);
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_NumberAbove255_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler("256");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_NegativeNumber_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler("-1");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_WhitespaceResponse_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler("   ");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.Null(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_QueueNumber0_ReturnsImageBytes()
    {
        var handler = new FakeHttpMessageHandler("0");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.NotNull(result);
        Assert.NotEmpty(result);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_ReturnedImageIsPng()
    {
        var handler = new FakeHttpMessageHandler("42");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.NotNull(result);
        // PNG magic bytes: 0x89 0x50 0x4E 0x47
        Assert.Equal(0x89, result[0]);
        Assert.Equal(0x50, result[1]);
        Assert.Equal(0x4E, result[2]);
        Assert.Equal(0x47, result[3]);
    }

    [Fact]
    public async Task GenerateTicketImageAsync_FloatString_ReturnsNull()
    {
        var handler = new FakeHttpMessageHandler("42.5");
        var client = new HttpClient(handler) { BaseAddress = new Uri("http://localhost/") };
        var service = new QueueTicketService(client);

        var result = await service.GenerateTicketImageAsync();

        Assert.Null(result);
    }
}
