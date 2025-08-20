using Confluent.Kafka;

namespace MatchMaking.Infra.Core.Kafka;

[Serializable]
public class KafkaProducerSettings
{
    public required string BootstrapServers { get; init; }
    public required string Topic { get; init; }
    public int NumPartitions { get; init; } = 1;
    public short ReplicationFactor { get; init; } = 1;

    public ProducerConfig ToProducerConfig()
    {
        return new ProducerConfig
        {
            BootstrapServers = BootstrapServers,
        };
    }
}