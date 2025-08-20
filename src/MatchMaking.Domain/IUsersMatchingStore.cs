using AnyOfTypes;
using Common;

namespace MatchMaking.Domain;

public interface IUsersMatchingStore
{
    Task<AnyOf<Ok, IReadOnlyList<string>>> TryMatchAsync(string userId);
}