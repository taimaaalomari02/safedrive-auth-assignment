using System;

namespace SafeDrive.Core.Entities;

public class DriverScoreHistory
{
    public int Id { get; set; }
    public int DriverId { get; set; }
    public DateTime Date { get; set; }
    public decimal Score { get; set; }

    public User? Driver { get; set; }
}
