using Microsoft.Extensions.DependencyInjection;

namespace MatchMaking.Infra.Core.Redis;

public static class ServicesExt
{
    public static IServiceCollection AddRedisManager(this IServiceCollection services,
        string connectionString)
    {
        services.AddSingleton<IRedisManager, RedisManager>(sp =>
            ActivatorUtilities.CreateInstance<RedisManager>(sp, connectionString));
        return services;
    }
}