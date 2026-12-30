using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SafeDrive.Core.Common
{
    public static class ScoreCalculator
    {
        public static int SeverityMultiplier(EventSeverity severity)
        {
            return severity switch
            {
                EventSeverity.Low => 1,
                EventSeverity.Medium => 2,
                EventSeverity.High => 3,
                _ => 1
            };
        }
        public static decimal CalculateTripScore(IEnumerable<DrivingEvent> events,
                 IReadOnlyDictionary<DrivingEventType, int> activePenalties)
        {
            var acceptedEvents = events.Where(e => e.ReviewStatus != EventReviewStatus.Dismissed);
            var totalPenalty = acceptedEvents.Sum(e =>
                activePenalties.TryGetValue(e.Type, out var points)
                    ? points * SeverityMultiplier(e.Severity)
                    : 0);

            return Math.Max(0m, 100m - totalPenalty);
        }

        public static decimal? CalculateDriverScore(IEnumerable<(decimal Score, decimal DistanceKm)> trips)
        {
            var list = trips.ToList();
            if (list.Count == 0)
                return null;

            var totalDistance = list.Sum(t => t.DistanceKm);
            if (totalDistance <= 0)
                return Math.Round(list.Average(t => t.Score), 2);
            else return Math.Round(list.Sum(t => t.Score * t.DistanceKm) / totalDistance, 2);
        }
         
        public static RiskLevel GetRiskLevel(decimal? score)
        {
            if (!score.HasValue)
                return RiskLevel.NoData;
            else if (score.Value >= 80)
                return RiskLevel.Low;
            else if (score.Value >= 60)
                return RiskLevel.Medium;
            else return RiskLevel.High;
        }

    }
}
