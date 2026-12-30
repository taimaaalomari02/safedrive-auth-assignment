using SafeDrive.Core.Common;
using SafeDrive.Core.DTOs;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Repository;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Repository;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Infra.Service
{
   public class ScoringService(IScoringRepository scoringRepository):IScoringService
    {
       public async Task<decimal> RecalculateTripAsync(int tripId)
        {
            var events = await scoringRepository.GetTripEventsForScoringAsync(tripId)
           ?? throw new KeyNotFoundException($"Trip {tripId} was not found.");

            var penalties = await scoringRepository.GetActivePenaltiesAsync();

            var score = ScoreCalculator.CalculateTripScore(events, penalties);
             await scoringRepository.UpdateTripScoreAsync(tripId, score);
            return score;
        }
        public async Task<DriverScoreResult> RecalculateDriverAsync(int driverId, bool saveHistory = false)
        {//calculate driver score based on all completed trips in the last 30 days
            var previousRisk = await scoringRepository.GetDriverRiskLevelAsync(driverId) ??
                 throw new KeyNotFoundException($"Driver {driverId} was not found.");
            var since = DateTime.UtcNow.AddDays(-30);
            var completedTrips = await scoringRepository.GetCompletedDriverTripsSinceAsync(driverId, since);
            var driverScore = ScoreCalculator.CalculateDriverScore(completedTrips);
            var riskLevel = ScoreCalculator.GetRiskLevel(driverScore);
            await scoringRepository.UpdateDriverScoreAndRiskAsync(driverId, driverScore, riskLevel);
            if (saveHistory && driverScore.HasValue)
            {
                await scoringRepository.UpsertDriverScoreHistoryAsync(driverId, DateTime.UtcNow, driverScore.Value);
            }
            return new DriverScoreResult(driverId, driverScore, previousRisk, riskLevel);
        }
        public async Task<DriverScoreResult> RecalculateTripAndDriverAsync(int tripId)
        {
            await RecalculateTripAsync(tripId);
            var driverId = await scoringRepository.GetTripDriverIdAsync(tripId)
                ?? throw new KeyNotFoundException($"Trip {tripId} was not found.");

            return await RecalculateDriverAsync(driverId);

        }
        public async Task<List<int>> RecalculateAllDriversAsync()
        {
            var driverIds = await scoringRepository.GetActiveDriverIdsAsync();
            var newlyHighRiskIds = new List<int>();
            foreach (var driverId in driverIds)
            {
                var result = await RecalculateDriverAsync(driverId, saveHistory: true);
                if (result.BecameHigh)
                {
                    newlyHighRiskIds.Add(driverId);
                }
            }
            return newlyHighRiskIds;

        }
    }
}
