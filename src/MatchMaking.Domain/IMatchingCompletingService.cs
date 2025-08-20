using Common;
using Microsoft.Extensions.Logging;

namespace MatchMaking.Domain;

public interface IMatchingCompletingService
{
    Task AddUserAndTryMatchAsync(string userId, CancellationToken token);
}

public class MatchingCompletingService : IMatchingCompletingService
{
    private readonly ILogger<MatchingCompletingService> _logger;
    private readonly IUsersMatchingStore _usersMatchingStore;
    private readonly IMatchCompleter _matchCompleter;

    public MatchingCompletingService(ILogger<MatchingCompletingService> logger, IUsersMatchingStore usersMatchingStore, IMatchCompleter matchCompleter)
    {
        _logger = logger;
        _usersMatchingStore = usersMatchingStore;
        _matchCompleter = matchCompleter;
    }

    public async Task AddUserAndTryMatchAsync(string userId, CancellationToken token)
    {
        var addResult = await _usersMatchingStore.TryMatchAsync(userId);
        switch (addResult.CurrentValue)
        {
            case IReadOnlyList<string> userIds:
                _logger.LogInformation("Match completed for users: {UserIds}", string.Join(", ", userIds));
                await _matchCompleter.CompleteMatchAsync(Guid.NewGuid().ToString(), userIds, token);
                break;
            case Ok:
                _logger.LogInformation("User {UserId} accepted for matching", userId);
                break;
            default:
                throw new ArgumentOutOfRangeException();
        }
    }
}