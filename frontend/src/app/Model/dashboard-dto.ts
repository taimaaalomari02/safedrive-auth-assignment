export interface KpiCardsDto {
  activeDrivers: number;
  fleetAverageScore: number | null;
  highRiskDrivers: number;
  eventsThisWeek: number;
}

export interface WeeklyScorePointDto {
  weekStart: string;
  averageScore: number;
}

export interface EventTypeCountDto {
  eventType: number | string;
  count: number;
}


export interface DriverScorecardDto {
  currentScore: number | null;
  riskLevel: number | string;
  weeklyScores: WeeklyScorePointDto[];
  eventsByType: EventTypeCountDto[];
}

export interface DriverListItemDto {
  id: number;
  fullName: string;
  email: string;
  phoneNumber: string;
  roleName: string;
  isActive: boolean;
  joinedAt: string | null;
  currentScore: number | null;
  riskLevel: number | string;
  licenceNumber: string | null;
}

export interface GetDriversQuery {
  pageNumber?: number;
  pageSize?: number;
  search?: string;
  riskLevel?: number | string | null;
  sortBy?: string;
  sortDescending?: boolean;
}
