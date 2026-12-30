public record DriverScorecardRowDto(
    int DriverId,
    string DriverName,
    int Trips,
    decimal DistanceKm,
    decimal? Score,
    string RiskLevel,
    int Speeding,
    int HarshBraking,
    int HarshAcceleration,
    int SharpTurn,
    int PhoneUse,
    int CoachingSessions);