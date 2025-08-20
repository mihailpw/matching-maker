using MatchMaking.Infra.Intializing;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;

namespace MatchMaking.Infra.Core.Kafka;

public static class ServicesExt
{
    public static IServiceCollection AddKafkaProducer<TMessage>(this IServiceCollection services,
        KafkaProducerSettings settings)
        where TMessage : class
    {
        services.AddSingleton<IProducerService<TMessage>, KafkaProducerService<TMessage>>(sp =>
            ActivatorUtilities.CreateInstance<KafkaProducerService<TMessage>>(sp, settings));
        return services;
    }

    public static IServiceCollection AddKafkaConsumer<TConsumer, TMessage>(this IServiceCollection services,
        KafkaConsumerSettings settings)
        where TConsumer : class, IConsumerHandler<TMessage>
        where TMessage : class
    {
        services.AddSingleton<IConsumerHandler<TMessage>, TConsumer>();
        services.AddSingleton<IHostedService, KafkaConsumer<TMessage>>(sp =>
            ActivatorUtilities.CreateInstance<KafkaConsumer<TMessage>>(sp, settings));
        return services;
    }
}