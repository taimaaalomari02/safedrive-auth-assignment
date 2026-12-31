import { Component, OnInit, computed, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData } from 'chart.js';
import { Dashboard } from '../../../Core/services/dashboard';
import { KpiCardsDto, EventTypeCountDto, DriverScorecardDto } from '../../../Model/dashboard-dto';
import { Auth } from '../../../Core/services/auth';

@Component({
  selector: 'app-admin-dashboard',
  imports: [CommonModule, BaseChartDirective, RouterLink],
  templateUrl: './admin-dashboard.html',
  styleUrl: './admin-dashboard.css',
})
export class AdminDashboard implements OnInit {
  auth = inject(Auth);
  private dashboardService = inject(Dashboard);

  isDriver = computed(() => this.auth.currentUser()?.roleName === 'Driver');
  driverCard = signal<DriverScorecardDto | null>(null);

  kpis = signal<KpiCardsDto | null>(null);
  eventsBreakdown = signal<EventTypeCountDto[]>([]);
  loading = signal<boolean>(true);
  errorMessage = signal<string | null>(null);

  // 1. Line Chart: Weekly Fleet Safety Score
  lineChartData: ChartData<'line'> = {
    labels: [],
    datasets: [
      {
        label: 'Fleet Avg Score',
        data: [],
        fill: true,
        tension: 0.35,
        borderColor: '#3b7ddd',
        backgroundColor: 'rgba(59, 125, 221, 0.12)',
        pointBackgroundColor: '#3b7ddd',
      },
    ],
  };

  lineChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
    },
    scales: {
      y: { min: 0, max: 100 },
    },
  };

  // 2. Doughnut Chart: Events by Type
  pieChartData: ChartData<'doughnut'> = {
    labels: [],
    datasets: [
      {
        data: [],
        backgroundColor: ['#3b7ddd', '#fcb92c', '#dc3545', '#1cbb8c', '#6f42c1'],
        borderWidth: 2,
      },
    ],
  };

  pieChartOptions: ChartConfiguration<'doughnut'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: {
      legend: { display: false },
    },
  };

  ngOnInit(): void {
    this.loadDashboardData();
  }

  loadDashboardData(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    if (this.isDriver()) {
      this.dashboardService.getDriverScorecard().subscribe({
        next: (card) => {
          this.driverCard.set(card);
          this.loading.set(false);
        },
        error: () => {
          this.errorMessage.set('Could not load your driver scorecard.');
          this.loading.set(false);
        },
      });
      return;
    }

    this.dashboardService.getKpis().subscribe({
      next: (data) => {
        this.kpis.set(data);
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load dashboard metrics. Ensure API is running and you are logged in.');
        this.loading.set(false);
      },
    });

    this.dashboardService.getWeeklyFleetScores().subscribe({
      next: (points) => {
        this.lineChartData = {
          ...this.lineChartData,
          labels: points.map((p) =>
            new Date(p.weekStart).toLocaleDateString('en-US', { month: 'short', day: 'numeric' })
          ),
          datasets: [
            {
              ...this.lineChartData.datasets[0],
              data: points.map((p) => Number(p.averageScore)),
            },
          ],
        };
      },
    });

    this.dashboardService.getFleetEventsByType().subscribe({
      next: (items) => {
        this.eventsBreakdown.set(items);
        this.pieChartData = {
          ...this.pieChartData,
          labels: items.map((i) => this.formatEventType(i.eventType)),
          datasets: [
            {
              ...this.pieChartData.datasets[0],
              data: items.map((i) => i.count),
            },
          ],
        };
      },
    });
  }

  formatEventType(type: number | string): string {
    const map: Record<string, string> = {
      '0': 'Harsh Braking',
      '1': 'Rapid Acceleration',
      '2': 'Speeding',
      '3': 'Sharp Cornering',
      '4': 'Distracted Driving',
      HarshBraking: 'Harsh Braking',
      RapidAcceleration: 'Rapid Acceleration',
      Speeding: 'Speeding',
      SharpCornering: 'Sharp Cornering',
      DistractedDriving: 'Distracted Driving',
    };
    return map[String(type)] ?? String(type);
  }
  formatRiskLevel(level: number | string | undefined): string {
  const map: Record<string, string> = {
    '0': 'No Data',
    '1': 'Low Risk',
    '2': 'Medium Risk',
    '3': 'High Risk',
    NoData: 'No Data',
    Low: 'Low Risk',
    Medium: 'Medium Risk',
    High: 'High Risk',
  };
  return map[String(level ?? '0')] ?? String(level);
}

}
