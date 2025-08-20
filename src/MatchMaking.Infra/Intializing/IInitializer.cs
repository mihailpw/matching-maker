namespace MatchMaking.Infra.Intializing;

public interface IInitializer
{
    bool Important { get; }
    Task InitializeAsync(CancellationToken token);
}