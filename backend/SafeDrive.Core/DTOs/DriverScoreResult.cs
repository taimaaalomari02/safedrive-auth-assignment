using SafeDrive.Core.Enums;

namespace SafeDrive.Core.DTOs;
public record DriverScoreResult(int DriverId,
    decimal? Score,              //for new driver who has no any trips,the score will be null
    RiskLevel PreviousRisk,
    RiskLevel NewRisk)
         {
    public bool BecameHigh => NewRisk == RiskLevel.High && PreviousRisk != RiskLevel.High; //became high risk from low or medium
        }
