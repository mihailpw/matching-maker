using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Hosting;

namespace MatchMaking.Infra.Intializing;

public static class ServicesExt
{
    public static IServiceCollection AddInitializerService(this IServiceCollection services)
    {
        services.TryAddSingleton<IHostedService, InitializerBackgroundService>();
        return services;
    }
}