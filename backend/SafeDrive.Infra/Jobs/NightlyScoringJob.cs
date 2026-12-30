using Hangfire;
using Microsoft.Extensions.Logging;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Jobs;

public class NightlyScoringJob(
    IScoringService scoringService,
    IHighRiskNotifier highRiskNotifier,
    ILogger<NightlyScoringJob> logger)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteAsync()
    {
        logger.LogInformation("Starting nightly driver scoring recalculation...");

        var newlyHighRiskIds = await scoringService.RecalculateAllDriversAsync();

        if (newlyHighRiskIds.Count > 0)
        {
            await highRiskNotifier.NotifyHighRiskDriversAsync(newlyHighRiskIds);
        }

        logger.LogInformation("Nightly driver scoring job completed. Newly high-risk drivers: {Count}", newlyHighRiskIds.Count);
    }
}
