using MatchMaking.Domain;
using MatchMaking.Domain.DTO;

namespace MatchMaking.Infra.Domain;

public class KafkaMatchRequester : IMatchRequester
{
    private readonly IProducerService<MatchRequestMessage> _matchRequestProducer;

    public KafkaMatchRequester(IProducerService<MatchRequestMessage> matchRequestProducer)
    {
        _matchRequestProducer = matchRequestProducer;
    }

    public async Task RequestMatchAsync(string userId, CancellationToken token)
    {
        await _matchRequestProducer.ProduceMessageAsync(new MatchRequestMessage { UserId = userId }, token);
    }
}