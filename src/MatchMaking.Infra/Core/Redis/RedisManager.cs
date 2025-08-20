using StackExchange.Redis;

namespace MatchMaking.Infra.Core.Redis;

public class RedisManager : IRedisManager
{
    private readonly ConnectionMultiplexer _connectionMultiplexer;

    public RedisManager(string connectionString)
    {
        _connectionMultiplexer = ConnectionMultiplexer.Connect(connectionString);
    }

    public IDatabase GetDatabase()
    {
        return _connectionMultiplexer.GetDatabase();
    }
}
