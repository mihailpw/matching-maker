using MatchMaking.Domain;
using MatchMaking.Domain.DTO;

namespace MatchMaking.Infra.Domain;

public class KafkaMatchCompleter : IMatchCompleter
{
    private readonly IProducerService<MatchCompleteMessage> _matchRequestProducer;

    public KafkaMatchCompleter(IProducerService<MatchCompleteMessage> matchRequestProducer)
    {
        _matchRequestProducer = matchRequestProducer;
    }

    public async Task CompleteMatchAsync(string matchId, IReadOnlyList<string> userIds, CancellationToken token)
    {
        await _matchRequestProducer.ProduceMessageAsync(
            new MatchCompleteMessage { MatchId = matchId, UserIds = userIds }, token);
    }
}