using Microsoft.Extensions.Configuration;

namespace MatchMaking.Infra;

public static class ConfigurationExt
{
    public static T Parse<T>(this IConfiguration configuration, string section)
    {
        return configuration.GetSection(section).Get<T>()!;
    }
    public static int ParseInt(this IConfiguration configuration, string section)
    {
        return int.Parse(configuration.GetSection(section).Value!);
    }
}