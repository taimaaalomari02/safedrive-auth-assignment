using ClosedXML.Excel;
using Microsoft.EntityFrameworkCore;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using SafeDrive.Core.Common;
using SafeDrive.Core.Enums;
using SafeDrive.Core.Service;
using SafeDrive.Infra.Data;

namespace SafeDrive.Infra.Service;

public class ScorecardService(AppDbContext db) : IScorecardService
{
    public async Task<List<DriverScorecardRowDto>> GetScorecardsAsync(DateTime from, DateTime to, int? driverId)
    {
        // Date range [start, end) in UTC. "to" is included (the whole day).
        var start = DateTime.SpecifyKind(from.Date, DateTimeKind.Utc);
        var end = DateTime.SpecifyKind(to.Date.AddDays(1), DateTimeKind.Utc);

        // 1) The drivers
        var drivers = await db.Users
            .AsNoTracking()
            .Where(u => u.IsActive && u.Role != null && u.Role.Name == "Driver"
                        && (driverId == null || u.Id == driverId))
            .OrderBy(u => u.FullName)
            .Select(u => new { u.Id, u.FullName, u.CurrentScore, u.RiskLevel })
            .ToListAsync();

        var driverIds = drivers.Select(d => d.Id).ToList();

        // 2) Completed trips in the range
        var trips = await db.Trips
            .AsNoTracking()
            .Where(t => driverIds.Contains(t.DriverId)
                        && t.Status == TripStatus.Completed
                        && t.StartedAt >= start && t.StartedAt < end)
            .Select(t => new { t.DriverId, t.DistanceKm, t.Score })
            .ToListAsync();

        // 3) Events of completed trips in the range (dismissed events are not counted)
        var events = await db.DrivingEvents
            .AsNoTracking()
            .Where(e => driverIds.Contains(e.Trip!.DriverId)
                        && e.ReviewStatus != EventReviewStatus.Dismissed
                        && e.Trip.Status == TripStatus.Completed
                        && e.Trip.StartedAt >= start && e.Trip.StartedAt < end)
            .Select(e => new { e.Trip!.DriverId, e.Type })
            .ToListAsync();

        // 4) Coaching sessions in the range
        var sessions = await db.CoachingSessions
            .AsNoTracking()
            .Where(c => driverIds.Contains(c.DriverId)
                        && c.ScheduledAt >= start && c.ScheduledAt < end)
            .Select(c => c.DriverId)
            .ToListAsync();

        // 5) Build one row per driver
        return drivers.Select(d =>
        {
            var myTrips = trips.Where(t => t.DriverId == d.Id).ToList();
            var myEvents = events.Where(e => e.DriverId == d.Id).ToList();

            var distance = myTrips.Sum(t => t.DistanceKm ?? 0m);

            // Score of the range = trip scores weighted by distance
            var scored = myTrips.Where(t => t.Score != null && (t.DistanceKm ?? 0m) > 0m).ToList();
            var scoredDistance = scored.Sum(t => t.DistanceKm!.Value);
            decimal? score = scoredDistance > 0
                ? Math.Round(scored.Sum(t => t.Score!.Value * t.DistanceKm!.Value) / scoredDistance, 2)
                : null;

            return new DriverScorecardRowDto(
                d.Id,
                d.FullName,
                myTrips.Count,
                distance,
                score,
                ScoreCalculator.GetRiskLevel(score) == RiskLevel.NoData ? "No data" : ScoreCalculator.GetRiskLevel(score).ToString(),
                myEvents.Count(e => e.Type == DrivingEventType.Speeding),
                myEvents.Count(e => e.Type == DrivingEventType.HarshBraking),
                myEvents.Count(e => e.Type == DrivingEventType.HarshAcceleration),
                myEvents.Count(e => e.Type == DrivingEventType.SharpTurn),
                myEvents.Count(e => e.Type == DrivingEventType.PhoneUse),
                sessions.Count(s => s == d.Id));
        }).ToList();
    }

    public async Task<byte[]> ExportExcelAsync(DateTime from, DateTime to, int? driverId)
    {
        var rows = await GetScorecardsAsync(from, to, driverId);

        using var workbook = new XLWorkbook();
        var sheet = workbook.Worksheets.Add("Driver scorecards");

        var headers = new[]
        {
        "Driver", "Trips", "Distance (km)", "Score", "Risk level",
        "Speeding", "Harsh braking", "Harsh acceleration", "Sharp turn", "Phone use",
        "Coaching sessions"
    };

        for (int i = 0; i < headers.Length; i++)
            sheet.Cell(1, i + 1).Value = headers[i];

        var headerRow = sheet.Range(1, 1, 1, headers.Length);
        headerRow.Style.Font.Bold = true;
        headerRow.Style.Fill.BackgroundColor = XLColor.LightGray;

        for (int r = 0; r < rows.Count; r++)
        {
            var row = rows[r];
            var line = r + 2;

            sheet.Cell(line, 1).Value = row.DriverName;
            sheet.Cell(line, 2).Value = row.Trips;
            sheet.Cell(line, 3).Value = (double)row.DistanceKm;
            if (row.Score.HasValue)
                sheet.Cell(line, 4).Value = (double)row.Score.Value;
            else
                sheet.Cell(line, 4).Value = "No data";
            sheet.Cell(line, 5).Value = row.RiskLevel;
            sheet.Cell(line, 6).Value = row.Speeding;
            sheet.Cell(line, 7).Value = row.HarshBraking;
            sheet.Cell(line, 8).Value = row.HarshAcceleration;
            sheet.Cell(line, 9).Value = row.SharpTurn;
            sheet.Cell(line, 10).Value = row.PhoneUse;
            sheet.Cell(line, 11).Value = row.CoachingSessions;
        }

        sheet.Columns().AdjustToContents();

        using var stream = new MemoryStream();
        workbook.SaveAs(stream);
        return stream.ToArray();
    }

    public async Task<byte[]> ExportPdfAsync(DateTime from, DateTime to, int? driverId)
    {
        var rows = await GetScorecardsAsync(from, to, driverId);

        QuestPDF.Settings.License = LicenseType.Community;

        var document = Document.Create(container =>
        {
            container.Page(page =>
            {
                page.Size(PageSizes.A4.Landscape());
                page.Margin(30);
                page.DefaultTextStyle(x => x.FontSize(10));

                page.Header().Column(col =>
                {
                    col.Item().Text("SafeDrive - Driver Scorecards").FontSize(18).Bold();
                    col.Item().Text($"{from:yyyy-MM-dd} to {to:yyyy-MM-dd}").FontSize(11);
                });

                page.Content().PaddingVertical(10).Table(table =>
                {
                    table.ColumnsDefinition(c =>
                    {
                        c.RelativeColumn(3);   // Driver
                        c.RelativeColumn();    // Trips
                        c.RelativeColumn(1.5f);// Distance
                        c.RelativeColumn();    // Score
                        c.RelativeColumn(1.5f);// Risk
                        c.RelativeColumn();    // Speeding
                        c.RelativeColumn();    // Braking
                        c.RelativeColumn();    // Acceleration
                        c.RelativeColumn();    // Turn
                        c.RelativeColumn();    // Phone
                        c.RelativeColumn();    // Coaching
                    });

                    static IContainer HeaderCell(IContainer c) =>
                        c.Background(Colors.Grey.Lighten2).Padding(4).DefaultTextStyle(x => x.Bold());
                    static IContainer BodyCell(IContainer c) =>
                        c.BorderBottom(1).BorderColor(Colors.Grey.Lighten2).Padding(4);

                    table.Header(h =>
                    {
                        h.Cell().Element(HeaderCell).Text("Driver");
                        h.Cell().Element(HeaderCell).Text("Trips");
                        h.Cell().Element(HeaderCell).Text("Km");
                        h.Cell().Element(HeaderCell).Text("Score");
                        h.Cell().Element(HeaderCell).Text("Risk");
                        h.Cell().Element(HeaderCell).Text("Speed");
                        h.Cell().Element(HeaderCell).Text("Brake");
                        h.Cell().Element(HeaderCell).Text("Accel");
                        h.Cell().Element(HeaderCell).Text("Turn");
                        h.Cell().Element(HeaderCell).Text("Phone");
                        h.Cell().Element(HeaderCell).Text("Coach");
                    });

                    foreach (var r in rows)
                    {
                        table.Cell().Element(BodyCell).Text(r.DriverName);
                        table.Cell().Element(BodyCell).Text(r.Trips.ToString());
                        table.Cell().Element(BodyCell).Text(r.DistanceKm.ToString("0.0"));
                        table.Cell().Element(BodyCell).Text(r.Score?.ToString("0.0") ?? "No data");
                        table.Cell().Element(BodyCell).Text(r.RiskLevel);
                        table.Cell().Element(BodyCell).Text(r.Speeding.ToString());
                        table.Cell().Element(BodyCell).Text(r.HarshBraking.ToString());
                        table.Cell().Element(BodyCell).Text(r.HarshAcceleration.ToString());
                        table.Cell().Element(BodyCell).Text(r.SharpTurn.ToString());
                        table.Cell().Element(BodyCell).Text(r.PhoneUse.ToString());
                        table.Cell().Element(BodyCell).Text(r.CoachingSessions.ToString());
                    }
                });

                page.Footer().AlignCenter().Text(t =>
                {
                    t.Span("Page ");
                    t.CurrentPageNumber();
                    t.Span(" / ");
                    t.TotalPages();
                });
            });
        });

        return document.GeneratePdf();
    }
}