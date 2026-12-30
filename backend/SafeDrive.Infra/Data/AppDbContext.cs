using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;

namespace SafeDrive.Infra.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Role> Roles => Set<Role>();
    public DbSet<Vehicle> Vehicles => Set<Vehicle>();
    public DbSet<Trip> Trips => Set<Trip>();
    public DbSet<DrivingEvent> DrivingEvents => Set<DrivingEvent>();
    public DbSet<ScoreRule> ScoreRules => Set<ScoreRule>();
    public DbSet<CoachingSession> CoachingSessions => Set<CoachingSession>();
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<CoachingSessionEvent> CoachingSessionEvents => Set<CoachingSessionEvent>();
    public DbSet<DriverScoreHistory> DriverScoreHistories => Set<DriverScoreHistory>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(AppDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}
