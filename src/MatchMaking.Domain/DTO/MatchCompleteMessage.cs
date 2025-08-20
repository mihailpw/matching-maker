namespace MatchMaking.Domain.DTO;

public class MatchCompleteMessage
{
    public required string MatchId { get; set; }
    public required IReadOnlyList<string> UserIds { get; set; }
}