namespace MatchMaking.Domain;

public interface IMatchRequester
{
    Task RequestMatchAsync(string userId, CancellationToken token);
}