namespace MatchMaking.Domain;

public interface IMatchCompleter
{
    Task CompleteMatchAsync(string matchId, IReadOnlyList<string> userIds, CancellationToken token);
}