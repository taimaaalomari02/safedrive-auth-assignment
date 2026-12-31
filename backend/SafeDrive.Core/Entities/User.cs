using SafeDrive.Core.Enums;

namespace SafeDrive.Core.Entities;

public class User
{
    public int Id { get; set; }
    public int RoleId { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string PhoneNumber { get; set; } = string.Empty;
    public string PasswordHash { get; set; } = string.Empty;
    public string? PhotoUrl { get; set; }
    public string? LicenceNumber { get; set; }
    public DateTime? JoinedAt { get; set; }
    public decimal? CurrentScore { get; set; }
    public RiskLevel RiskLevel { get; set; } = RiskLevel.NoData;
    public bool IsActive { get; set; } = true;
    public bool MustChangePassword { get; set; } = true;

    public Role? Role { get; set; }
    public List<Trip> Trips { get; set; } = [];
    public List<CoachingSession> DriverCoachingSessions { get; set; } = [];
    public List<CoachingSession> ManagedCoachingSessions { get; set; } = [];
    public List<DrivingEvent> ReviewedEvents { get; set; } = [];

    public List<Notification> Notifications { get; set; } = [];
    public List<DriverScoreHistory> ScoreHistory { get; set; } = [];
    public string? PasswordResetToken { get; set; }
    public DateTime? PasswordResetTokenExpiresAt { get; set; }

}
