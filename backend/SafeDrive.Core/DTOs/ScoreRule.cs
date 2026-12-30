using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs
{
    public record CreateScoreRuleDto(DrivingEventType EventType, int PenaltyPoints);
    public record UpdateScoreRuleDto(DrivingEventType EventType, int PenaltyPoints, bool IsActive);
    public record ScoreRuleResponseDto(int Id, DrivingEventType EventType, int PenaltyPoints, bool IsActive);
}
