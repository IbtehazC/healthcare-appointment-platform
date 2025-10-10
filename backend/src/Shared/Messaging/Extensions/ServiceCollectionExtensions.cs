using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Shared.Messaging.Configuration;
using Shared.Messaging.Interfaces;
using Shared.Messaging.RabbitMq;

namespace Shared.Messaging.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddRabbitMqEventBus(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.Configure<RabbitMqSettings>(
            configuration.GetSection("RabbitMq").Bind);

        services.AddSingleton<IEventBus, RabbitMqEventBus>();

        return services;
    }
}
