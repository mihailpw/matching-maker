using System.Text.Json;
using Confluent.Kafka;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MatchMaking.Infra.Core.Kafka;

public class KafkaConsumer<TMessage> : BackgroundService where TMessage : class
{
    private readonly ILogger<KafkaConsumer<TMessage>> _logger;
    private readonly KafkaConsumerSettings _kafkaSettings;
    private readonly IConsumerHandler<TMessage> _consumerHandler;
    private IConsumer<Ignore, string>? _kafkaConsumer;

    public KafkaConsumer(ILogger<KafkaConsumer<TMessage>> logger, KafkaConsumerSettings settings,
        IConsumerHandler<TMessage> consumerHandler)
    {
        _logger = logger;
        _kafkaSettings = settings;
        _consumerHandler = consumerHandler;
    }

    public override async Task StartAsync(CancellationToken cancellationToken)
    {
        await base.StartAsync(cancellationToken);

        var config = new ConsumerConfig
        {
            BootstrapServers = _kafkaSettings.BootstrapServers,
            GroupId = _kafkaSettings.GroupId,
            AutoOffsetReset = AutoOffsetReset.Earliest,
            EnableAutoCommit = true,
        };

        _kafkaConsumer = new ConsumerBuilder<Ignore, string>(config)
            .SetLogHandler((_, logMessage) =>
            {
                if (!logMessage.Message.Contains("brokers are down"))
                    _logger.LogInformation("Kafka log: {LogMessage}", logMessage.Message);
            })
            .SetErrorHandler((_, e) =>
            {
                if (e.IsFatal)
                    _logger.LogError("Kafka fatal error: {Reason}", e.Reason);
            }).Build();
        _kafkaConsumer.Subscribe(_kafkaSettings.Topic);

        _logger.LogInformation("Kafka consumer started and subscribed to topic: {Topic}", _kafkaSettings.Topic);
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        await Task.Yield();

        while (!stoppingToken.IsCancellationRequested)
        {
            try
            {
                var result = _kafkaConsumer?.Consume(stoppingToken);
                if (result == null || string.IsNullOrWhiteSpace(result.Message?.Value))
                    continue;

                TMessage? message;
                try
                {
                    message = JsonSerializer.Deserialize<TMessage>(result.Message.Value);
                }
                catch (JsonException ex)
                {
                    _logger.LogError(ex, "Failed to deserialize message: {Message}", result.Message.Value);
                    continue;
                }

                if (message == null)
                {
                    _logger.LogWarning("Received null or malformed order event");
                    continue;
                }

                _logger.LogInformation("Message received");
                await _consumerHandler.HandleMessageAsync(message, stoppingToken);
            }
            catch (ConsumeException ex)
            {
                _logger.LogError(ex, "Kafka consume error: {Reason}", ex.Error.Reason);
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Failed to deserialize Kafka message");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error processing Kafka message");
            }
        }
    }

    public override async Task StopAsync(CancellationToken cancellationToken)
    {
        if (_kafkaConsumer != null)
        {
            _logger.LogInformation("Closing Kafka consumer...");
            _kafkaConsumer.Close();
            _kafkaConsumer.Dispose();
        }

        await base.StopAsync(cancellationToken);
    }
}