using IRepository;
using Repository;
using QueueService;

namespace Services;

/// <summary>
/// Server төслийн dependency injection бүртгэлийг нэг газар төвлөрүүлнэ.
/// </summary>
public static class ServiceCollection
{
    /// <summary>
    /// API, SignalR, repository, queue болон background service-үүдийг бүртгэнэ.
    /// </summary>
    public static IServiceCollection AddServices(
        this IServiceCollection services)
    {
        services.AddOpenApi();
        services.AddSignalR();

        services.AddSingleton<ITellerRepository, TellerRepository>();
        services.AddSingleton<ICustomerRepository, CustomerRepository>();
        services.AddSingleton<IAccountRepository, AccountRepository>();
        services.AddSingleton<ICurrencyRateRepository, CurrencyRateRepository>();
        services.AddSingleton<ICustomerQueueRepository, CustomerQueueRepository>();
        services.AddSingleton<CustomerQueue>();
        services.AddSingleton<SocketServer>();
        services.AddHostedService<UdpDiscoveryService>();

        services.AddHostedService(provider =>
            provider.GetRequiredService<SocketServer>());

        return services;
    }
}
