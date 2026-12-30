using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs;

public record KpiCardsDto(
    int ActiveDrivers,
    decimal? FleetAverageScore,
    int HighRiskDrivers,
    int EventsThisWeek);

public record WeeklyScorePointDto(
    DateTime WeekStart,
    decimal AverageScore);

public record EventTypeCountDto(
    DrivingEventType EventType,
    int Count);

public record DriverScorecardDto(
    decimal? CurrentScore,
    RiskLevel RiskLevel,
    IReadOnlyList<WeeklyScorePointDto> WeeklyScores,
    IReadOnlyList<EventTypeCountDto> EventsByType);
