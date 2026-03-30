using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using ByTheNumbers.Domain.Interfaces.Messaging;
using ByTheNumbers.Domain.Interfaces.Repositories;
using ByTheNumbers.Infrastructure.Caching;
using ByTheNumbers.Infrastructure.Configuration;
using ByTheNumbers.Infrastructure.Messaging;

namespace ByTheNumbers.Infrastructure.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddKafkaInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<KafkaSettings>(configuration.GetSection(KafkaSettings.SectionName));

        var kafkaSettings = configuration.GetSection(KafkaSettings.SectionName).Get<KafkaSettings>();

        if (kafkaSettings?.Enabled == true)
        {
            services.AddSingleton<IEventPublisher, KafkaEventPublisher>();
            services.AddHostedService<KafkaConsumerService>();
        }
        else
        {
            services.AddSingleton<IEventPublisher, NullEventPublisher>();
        }

        return services;
    }

    public static IServiceCollection AddRedisCache(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<RedisSettings>(configuration.GetSection(RedisSettings.SectionName));

        var redisSettings = configuration.GetSection(RedisSettings.SectionName).Get<RedisSettings>();

        if (redisSettings?.Enabled == true)
        {
            services.AddStackExchangeRedisCache(options =>
            {
                options.Configuration = redisSettings.ConnectionString;
                options.InstanceName = redisSettings.InstanceName;
            });
            services.AddSingleton<ICacheService, RedisCacheService>();
        }
        else
        {
            services.AddDistributedMemoryCache();
            services.AddSingleton<ICacheService, InMemoryCacheService>();
        }

        return services;
    }
}
