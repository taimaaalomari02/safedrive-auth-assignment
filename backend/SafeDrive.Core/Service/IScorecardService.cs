using SafeDrive.Core.DTOs;

namespace SafeDrive.Core.Service;

public interface IScorecardService
{
    Task<List<DriverScorecardRowDto>> GetScorecardsAsync(DateTime from, DateTime to, int? driverId);
    Task<byte[]> ExportExcelAsync(DateTime from, DateTime to, int? driverId);
    Task<byte[]> ExportPdfAsync(DateTime from, DateTime to, int? driverId);
}