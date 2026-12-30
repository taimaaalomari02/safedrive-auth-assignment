namespace SafeDrive.Core.DTOs
{
    public record DriverScoreHistoryResponseDto(int Id, int DriverId, DateTime Date, decimal Score);
}
