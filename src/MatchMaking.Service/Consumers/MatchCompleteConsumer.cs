using MatchMaking.Domain;
using MatchMaking.Domain.DTO;
using MatchMaking.Infra;

namespace MatchMaking.Service.Consumers;

public class MatchCompleteConsumer : IConsumerHandler<MatchCompleteMessage>
{
    private readonly IMatchingService _matchingService;

    public MatchCompleteConsumer(IMatchingService matchingService)
    {
        _matchingService = matchingService;
    }

    public Task HandleMessageAsync(MatchCompleteMessage message, CancellationToken token)
    {
        _matchingService.CompleteMatch(message.MatchId, message.UserIds);
        return Task.CompletedTask;
    }
}