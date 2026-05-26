using IRepository;
using Microsoft.Extensions.DependencyInjection;
using QueueService;
using Repository;
using Services;
using DiServiceCollection = Microsoft.Extensions.DependencyInjection.ServiceCollection;

namespace QMSTests;

public class ServiceCollectionTests
{
    [Fact]
    public void AddServices_RegistersApplicationServices()
    {
        var services = new DiServiceCollection();

        services.AddServices();
        using ServiceProvider provider = services.BuildServiceProvider();

        Assert.IsType<TellerRepository>(provider.GetRequiredService<ITellerRepository>());
        Assert.IsType<CustomerRepository>(provider.GetRequiredService<ICustomerRepository>());
        Assert.IsType<AccountRepository>(provider.GetRequiredService<IAccountRepository>());
        Assert.IsType<CurrencyRateRepository>(provider.GetRequiredService<ICurrencyRateRepository>());
        Assert.IsType<CustomerQueueRepository>(provider.GetRequiredService<ICustomerQueueRepository>());
        Assert.NotNull(provider.GetRequiredService<CustomerQueue>());
        Assert.NotNull(provider.GetRequiredService<global::SocketServer>());
    }
}
