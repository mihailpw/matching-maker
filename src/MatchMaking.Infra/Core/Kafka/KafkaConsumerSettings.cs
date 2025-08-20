namespace MatchMaking.Infra.Core.Kafka;

[Serializable]
public class KafkaConsumerSettings
{
    public required string BootstrapServers { get; init; }
    public required string GroupId { get; init; }
    public required string Topic { get; init; }
}