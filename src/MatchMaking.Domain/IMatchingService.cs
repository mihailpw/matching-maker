using AnyOfTypes;
using Common;
using MatchMaking.Domain.Entities;

namespace MatchMaking.Domain;

public interface IMatchingService
{
    Task<AnyOf<Ok, AlreadyExists>> RequestMatchAsync(string userId, CancellationToken token);
    void CompleteMatch(string matchId, IReadOnlyCollection<string> userIds);
    AnyOf<CompletedMatchEntity, NotExists, NotReady> AskForMatchCompleted(string userId);
}