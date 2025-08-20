namespace MatchMaking.Infra;

public interface IProducerService<in TMessage> where TMessage : class
{
    Task ProduceMessageAsync(TMessage message, CancellationToken token);
}
