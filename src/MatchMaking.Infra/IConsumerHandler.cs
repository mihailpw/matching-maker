namespace MatchMaking.Infra;

public interface IConsumerHandler<in TMessage> where TMessage : class
{
    Task HandleMessageAsync(TMessage message, CancellationToken token);
}