using Hangfire;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;

namespace SafeDrive.Infra.Jobs;

public class RecalculateTripAndDriverJob(
    IScoringService scoringService,
    ITripRepository tripRepository)
{
    [AutomaticRetry(Attempts = 3)]
    public async Task ExecuteAsync(int tripId)
    {
        await tripRepository.ExecuteInTransactionAsync(
            () => scoringService
                .RecalculateTripAndDriverAsync(tripId));
    }
}