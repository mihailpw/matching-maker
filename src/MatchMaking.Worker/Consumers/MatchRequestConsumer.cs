using MatchMaking.Domain;
using MatchMaking.Domain.DTO;
using MatchMaking.Infra;

namespace MatchMaking.Worker.Consumers;

public sealed class MatchRequestConsumer : IConsumerHandler<MatchRequestMessage>
{
    private readonly IMatchingCompletingService _matchingCompletingService;

    public MatchRequestConsumer(IMatchingCompletingService matchingCompletingService)
    {
        _matchingCompletingService = matchingCompletingService;
    }

    public async Task HandleMessageAsync(MatchRequestMessage message, CancellationToken token)
    {
        await _matchingCompletingService.AddUserAndTryMatchAsync(message.UserId, token);
    }
}