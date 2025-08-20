using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

namespace MatchMaking.Infra.Intializing;

public class InitializerBackgroundService : BackgroundService
{
    private readonly ILogger<InitializerBackgroundService> _logger;
    private readonly IEnumerable<IInitializer> _initializers;

    public InitializerBackgroundService(ILogger<InitializerBackgroundService> logger,
        IEnumerable<IInitializer> initializers)
    {
        _logger = logger;
        _initializers = initializers;
    }

    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        foreach (var initializer in _initializers)
        {
            try
            {
                await initializer.InitializeAsync(stoppingToken);
                _logger.LogInformation("Initialization success (initializer: {Type})", initializer.GetType());
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Initialization failed: {ExMessage} (initializer: {Type})", 
                    ex.Message, initializer.GetType());
                if (initializer.Important)
                    throw;
            }
        }
    }
}