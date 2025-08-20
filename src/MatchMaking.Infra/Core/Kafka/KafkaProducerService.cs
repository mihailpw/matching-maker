using System.Text.Json;
using Confluent.Kafka;
using Confluent.Kafka.Admin;
using MatchMaking.Infra.Intializing;
using Microsoft.Extensions.Logging;

namespace MatchMaking.Infra.Core.Kafka;

public class KafkaProducerService<TMessage> : IProducerService<TMessage> where TMessage : class
{
    private readonly ILogger<KafkaProducerService<TMessage>> _logger;
    private readonly KafkaProducerSettings _settings;
    private readonly IProducer<Null, string> _producer;

    public KafkaProducerService(ILogger<KafkaProducerService<TMessage>> logger, KafkaProducerSettings settings)
    {
        _logger = logger;
        _settings = settings;
        _producer = new ProducerBuilder<Null, string>(settings.ToProducerConfig()).Build();
    }

    public async Task ProduceMessageAsync(TMessage message, CancellationToken token)
    {
        var messageString = JsonSerializer.Serialize(message);
        await _producer.ProduceAsync(_settings.Topic, new Message<Null, string> { Value = messageString }, token);
        _logger.LogInformation("Message sent: {MessageType}", message.GetType());
    }
}
