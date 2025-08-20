namespace MatchMaking.Domain.Entities;

public record CompletedMatchEntity
{
    public CompletedMatchEntity(string matchId, IEnumerable<string> userIds)
    {
        MatchId = matchId;
        UserIds = userIds.ToList();
    }

    public string MatchId { get; }
    public IReadOnlyList<string> UserIds { get; }
}