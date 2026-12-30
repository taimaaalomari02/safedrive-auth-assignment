import { Service, inject } from '@angular/core';
import { HttpClient, HttpParams } from '@angular/common/http';
import { Observable } from 'rxjs';
import { environment } from '../../../environments/environment';
import { PaginatedResponse } from '../../Model/paginated-response';
import {
  KpiCardsDto,
  WeeklyScorePointDto,
  EventTypeCountDto,
  DriverScorecardDto,
  DriverListItemDto,
  GetDriversQuery,
} from '../../Model/dashboard-dto';

@Service()
export class Dashboard {
  private http = inject(HttpClient);
  private baseUrl = `${environment.apiUrl}Dashboard`;
  private usersUrl = `${environment.apiUrl}Users`;

  getKpis(): Observable<KpiCardsDto> {
    return this.http.get<KpiCardsDto>(`${this.baseUrl}/kpis`);
  }

  getWeeklyFleetScores(): Observable<WeeklyScorePointDto[]> {
    return this.http.get<WeeklyScorePointDto[]>(`${this.baseUrl}/charts/weekly-scores`);
  }

  getFleetEventsByType(): Observable<EventTypeCountDto[]> {
    return this.http.get<EventTypeCountDto[]>(`${this.baseUrl}/charts/events-by-type`);
  }

  getDriverScorecard(): Observable<DriverScorecardDto> {
    return this.http.get<DriverScorecardDto>(`${this.baseUrl}/driver`);
  }

  getDrivers(query: GetDriversQuery = {}): Observable<PaginatedResponse<DriverListItemDto>> {
    let params = new HttpParams()
      .set('pageNumber', query.pageNumber ?? 1)
      .set('pageSize', query.pageSize ?? 10);

    if (query.search?.trim()) {
      params = params.set('search', query.search.trim());
    }
    if (query.riskLevel !== null && query.riskLevel !== undefined && query.riskLevel !== '') {
      params = params.set('riskLevel', query.riskLevel);
    }
    if (query.sortBy) {
      params = params.set('sortBy', query.sortBy);
      params = params.set('sortDescending', query.sortDescending ?? false);
    }

    return this.http.get<PaginatedResponse<DriverListItemDto>>(`${this.usersUrl}/GetDrivers`, { params });
  }
}
