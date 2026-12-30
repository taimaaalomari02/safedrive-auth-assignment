import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { ActivatedRoute, RouterLink } from '@angular/router';
import { BaseChartDirective } from 'ng2-charts';
import { ChartConfiguration, ChartData } from 'chart.js';
import { Dashboard } from '../../../Core/services/dashboard';
import { DriverListItemDto } from '../../../Model/dashboard-dto';

@Component({
  selector: 'app-driver-scorecard',
  imports: [CommonModule, RouterLink, BaseChartDirective],
  templateUrl: './driver-scorecard.html',
  styleUrl: './driver-scorecard.css',
})
export class DriverScorecard implements OnInit {
  private route = inject(ActivatedRoute);
  private dashboardService = inject(Dashboard);

  driverId = signal<number>(0);
  driver = signal<DriverListItemDto | null>(null);
  loading = signal<boolean>(true);
  errorMessage = signal<string | null>(null);

  weeklyChartData: ChartData<'line'> = {
    labels: ['Week 1', 'Week 2', 'Week 3', 'Week 4'],
    datasets: [
      {
        label: 'Safety Score',
        data: [],
        fill: true,
        tension: 0.35,
        borderColor: '#3b7ddd',
        backgroundColor: 'rgba(59, 125, 221, 0.12)',
      },
    ],
  };

  weeklyChartOptions: ChartConfiguration<'line'>['options'] = {
    responsive: true,
    maintainAspectRatio: false,
    plugins: { legend: { display: false } },
    scales: { y: { min: 0, max: 100 } },
  };

  ngOnInit(): void {
    const idParam = Number(this.route.snapshot.paramMap.get('id'));
    this.driverId.set(idParam);
    this.loadDriverDetails(idParam);
  }

  loadDriverDetails(id: number): void {
    this.loading.set(true);
    this.dashboardService.getDrivers({ pageNumber: 1, pageSize: 100 }).subscribe({
      next: (res) => {
        const found = res.items.find((d: DriverListItemDto) => d.id === id) ?? null;
        this.driver.set(found);
        if (!found) {
          this.errorMessage.set('Driver not found.');
        }
        this.loading.set(false);
      },
      error: () => {
        this.errorMessage.set('Could not load driver scorecard.');
        this.loading.set(false);
      },
    });
  }

  formatRiskLevel(level: number | string | undefined): { label: string; badgeClass: string } {
    const val = String(level ?? '');
    if (val === '0' || val === 'Low') return { label: 'Low Risk', badgeClass: 'bg-success' };
    if (val === '1' || val === 'Medium' || val === 'Moderate') return { label: 'Medium Risk', badgeClass: 'bg-warning text-dark' };
    if (val === '2' || val === 'High') return { label: 'High Risk', badgeClass: 'bg-danger' };
    return { label: val || 'Unknown', badgeClass: 'bg-secondary' };
  }
}
