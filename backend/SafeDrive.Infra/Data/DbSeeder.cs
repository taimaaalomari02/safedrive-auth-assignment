using Microsoft.EntityFrameworkCore;
using SafeDrive.Core.Entities;
using SafeDrive.Core.Enums;
using System.Data;

namespace SafeDrive.Infra.Data;

public static class DbSeeder
{
    public static async Task SeedAsync(AppDbContext db)
    {
        await db.Database.MigrateAsync();

        //Roles
        if (!await db.Roles.AnyAsync()) 
        {
            db.Roles.AddRange(
                new Role { Name = "Admin" },
                new Role { Name = "SafetyManager" },
                new Role { Name = "Driver" }
            );
            await db.SaveChangesAsync();
        }

        //ScoreRules
        if (!await db.ScoreRules.AnyAsync())
        {
            db.ScoreRules.AddRange(
                new ScoreRule { EventType = DrivingEventType.Speeding, PenaltyPoints = 5, IsActive = true },//numbers are seeding example, it can be changed later
                new ScoreRule { EventType = DrivingEventType.HarshBraking, PenaltyPoints = 4, IsActive = true },
                new ScoreRule { EventType = DrivingEventType.HarshAcceleration, PenaltyPoints = 3, IsActive = true },
                new ScoreRule { EventType = DrivingEventType.SharpTurn, PenaltyPoints = 3, IsActive = true },
                new ScoreRule { EventType = DrivingEventType.PhoneUse, PenaltyPoints = 8, IsActive = true }
            );
            await db.SaveChangesAsync();
        }

        //Login Accounts
        if (!await db.Users.AnyAsync())
        {
            var adminRole = await db.Roles.FirstAsync(r => r.Name == "Admin");
            var managerRole = await db.Roles.FirstAsync(r => r.Name == "SafetyManager");
            var driverRole = await db.Roles.FirstAsync(r => r.Name == "Driver");

            db.Users.AddRange(
                new User
                {
                    RoleId = adminRole.Id,
                    FullName = "System Admin",
                    Email = "admin@safedrive.com",
                    PhoneNumber = "0790000001",
                    MustChangePassword = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123")
                },
                new User
                {
                    RoleId = managerRole.Id,
                    FullName = "Sara Manager",
                    Email = "manager1@safedrive.com",
                    PhoneNumber = "0790000002",
                    MustChangePassword = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Manager@123")
                },
                new User
                {
                    RoleId = driverRole.Id,
                    FullName = "Omar Driver",
                    Email = "driver1@safedrive.com",
                    PhoneNumber = "0790000003",
                    LicenceNumber = "LIC-0001",
                    JoinedAt = DateTime.UtcNow.AddYears(-1),
                    MustChangePassword = false,
                    PasswordHash = BCrypt.Net.BCrypt.HashPassword("Driver@123")
                }
            );
            await db.SaveChangesAsync();
        }

        // Vehicles
        if (!await db.Vehicles.AnyAsync())
        {
            db.Vehicles.AddRange(
                new Vehicle
                {
                    PlateNumber = "10-1001",
                    Model = "Toyota Hiace",
                    Type = VehicleType.Van,
                    Year = 2022,
                    PhotoUrl = null
                },
                new Vehicle
                {
                    PlateNumber = "11-2002",
                    Model = "Isuzu NPR",
                    Type = VehicleType.Truck,
                    Year = 2021,
                    PhotoUrl = null
                },
                new Vehicle
                {
                    PlateNumber = "12-3003",
                    Model = "Hyundai Elantra",
                    Type = VehicleType.Car,
                    Year = 2023,
                    PhotoUrl = null
                },
                new Vehicle
                {
                    PlateNumber = "13-4004",
                    Model = "Ford Transit",
                    Type = VehicleType.Van,
                    Year = 2020,
                    PhotoUrl = null
                },
                new Vehicle
                {
                    PlateNumber = "14-5005",
                    Model = "Mercedes-Benz Actros",
                    Type = VehicleType.Truck,
                    Year = 2024,
                    PhotoUrl = null
                }
            );
            await db.SaveChangesAsync();
        }

        // Sample Trip (for testing GET /api/vehicles/{id}/trips & delete-with-trips protection)
        if (!await db.Trips.AnyAsync())
        {
            var driver = await db.Users.FirstOrDefaultAsync(u => u.Email == "driver1@safedrive.com")
                         ?? await db.Users.FirstOrDefaultAsync();
            var firstVehicle = await db.Vehicles.FirstOrDefaultAsync(v => v.PlateNumber == "10-1001")
                               ?? await db.Vehicles.FirstOrDefaultAsync();

            if (driver is not null && firstVehicle is not null)
            {
                db.Trips.Add(new Trip
                {
                    DriverId = driver.Id,
                    VehicleId = firstVehicle.Id,
                    StartedAt = DateTime.UtcNow.AddHours(-2),
                    EndedAt = DateTime.UtcNow.AddHours(-1),
                    DistanceKm = 48.5m,
                    Status = TripStatus.Completed,
                    Score = 88.0m

                });
                await db.SaveChangesAsync();
            }
        }
        // Sample DriverScoreHistory (7 days for testing Dashboard charts)
        if (!await db.DriverScoreHistories.AnyAsync())
        {
            var driver = await db.Users.FirstOrDefaultAsync(u => u.Email == "driver1@safedrive.com");
            if (driver is not null)
            {
                var today = DateTime.SpecifyKind(DateTime.UtcNow.Date, DateTimeKind.Utc);
                decimal[] sampleScores = [82m, 85m, 84m, 88m, 90m, 87m, 88m];

                for (int i = 0; i < sampleScores.Length; i++)
                {
                    db.DriverScoreHistories.Add(new DriverScoreHistory
                    {
                        DriverId = driver.Id,
                        Date = today.AddDays(-(6 - i)),
                        Score = sampleScores[i]
                    });
                }

                driver.CurrentScore = 88.0m;
                driver.RiskLevel = RiskLevel.Low;
                await db.SaveChangesAsync();
            }
        }

    }
}
