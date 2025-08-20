using AnyOfTypes;
using Common;
using MatchMaking.Domain.Entities;
using Microsoft.Extensions.Logging;

namespace MatchMaking.Domain;

public class MatchingService : IMatchingService
{
    private readonly ILogger<MatchingService> _logger;
    private readonly IMatchRequester _matchRequester;

    private readonly Lock _lock = new();
    private readonly HashSet<string> _awaitingUsers = [];
    private readonly Dictionary<string, CompletedMatchEntity> _userIdToMatches = [];

    public MatchingService(ILogger<MatchingService> logger, IMatchRequester matchRequester)
    {
        _logger = logger;
        _matchRequester = matchRequester;
    }

    public async Task<AnyOf<Ok, AlreadyExists>> RequestMatchAsync(string userId, CancellationToken token)
    {
        lock (_lock)
        {
            if (!_awaitingUsers.Add(userId)) // O(1)*
                return Types.AlreadyExists;
            RemoveMatchByUserId(userId);
        }

        try
        {
            await _matchRequester.RequestMatchAsync(userId, token);
            return Types.Ok;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error while producing message");
            lock (_lock)
            {
                _awaitingUsers.Remove(userId);
            }
            throw;
        }
    }

    public void CompleteMatch(string matchId, IReadOnlyCollection<string> userIds)
    {
        lock (_lock)
        {
            var matchEntity = new CompletedMatchEntity(matchId, userIds);
            foreach (var userId in userIds)
            {
                _awaitingUsers.Remove(userId); // O(1)
                _userIdToMatches[userId] = matchEntity; // O(1)*
            }
        }
    }

    public AnyOf<CompletedMatchEntity, NotExists, NotReady> AskForMatchCompleted(string userId)
    {
        lock (_lock)
        {
            if (_userIdToMatches.ContainsKey(userId)) // O(1)
                return _userIdToMatches[userId];
            if (_awaitingUsers.Contains(userId)) // O(1)
                return Types.NotReady;
            return Types.NotExists;
        }
    }

    private void RemoveMatchByUserId(string userId)
    {
        if (!_userIdToMatches.TryGetValue(userId, out var match))
            return;
        foreach (var matchUserId in match.UserIds)
            _userIdToMatches.Remove(matchUserId);
    }
}