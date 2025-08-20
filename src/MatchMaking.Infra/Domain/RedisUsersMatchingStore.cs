using AnyOfTypes;
using Common;
using MatchMaking.Domain;
using MatchMaking.Infra.Core.Redis;
using StackExchange.Redis;

namespace MatchMaking.Infra.Domain;

public class RedisUsersMatchingStore : IUsersMatchingStore
{
    [Serializable]
    public class Settings
    {
        public string RedisKey { get; init; } = "match:users";
        public int UsersCount { get; init; } = 3;
    }

    private const string Script = """
            redis.call('SADD', KEYS[1], ARGV[1])
            local count = redis.call('SCARD', KEYS[1])
            if count >= tonumber(ARGV[2]) then
                local users = redis.call('SMEMBERS', KEYS[1])
                redis.call('DEL', KEYS[1])
                return users
            end
            return {}
        """;

    private readonly IRedisManager _redisManager;
    private readonly Settings _settings;

    public RedisUsersMatchingStore(IRedisManager redisManager, Settings settings)
    {
        _redisManager = redisManager;
        _settings = settings;
    }

    public async Task<AnyOf<Ok, IReadOnlyList<string>>> TryMatchAsync(string userId)
    {
        var db = _redisManager.GetDatabase();
        var result = (RedisValue[])(await db.ScriptEvaluateAsync(Script, [_settings.RedisKey], [userId, _settings.UsersCount]))!;

        if (result.Length == 0)
            return Types.Ok;

        var userList = result.ToStringArray().Select(id => id!).ToList();
        return userList;

    }
}
