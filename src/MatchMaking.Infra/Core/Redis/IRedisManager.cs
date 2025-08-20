using StackExchange.Redis;

namespace MatchMaking.Infra.Core.Redis;

public interface IRedisManager
{
    IDatabase GetDatabase();
}