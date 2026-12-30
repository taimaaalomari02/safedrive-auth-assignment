import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';
import { Dashboard } from '../../../Core/services/dashboard';
import { DriverListItemDto } from '../../../Model/dashboard-dto';

@Component({
  selector: 'app-drivers-directory',
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './drivers-directory.html',
  styleUrl: './drivers-directory.css',
})
export class DriversDirectory implements OnInit {
  private dashboardService = inject(Dashboard);

  drivers = signal<DriverListItemDto[]>([]);
  loading = signal<boolean>(true);
  errorMessage = signal<string | null>(null);

  // Pagination & Filter State
  pageNumber = signal<number>(1);
  pageSize = signal<number>(10);
  totalCount = signal<number>(0);
  totalPages = signal<number>(0);

  searchTerm = '';
  selectedRiskLevel = '';
  sortBy = 'currentScore';
  sortDescending = false;

  ngOnInit(): void {
    this.loadDrivers();
  }

  loadDrivers(): void {
    this.loading.set(true);
    this.errorMessage.set(null);

    this.dashboardService
      .getDrivers({
        pageNumber: this.pageNumber(),
        pageSize: this.pageSize(),
        search: this.searchTerm,
        riskLevel: this.selectedRiskLevel,
        sortBy: this.sortBy,
        sortDescending: this.sortDescending,
      })
      .subscribe({
        next: (res) => {
          this.drivers.set(res.items);
          this.totalCount.set(res.totalCount);
          this.totalPages.set(res.totalPages);
          this.pageNumber.set(res.pageNumber);
          this.loading.set(false);
        },
        error: () => {
          this.errorMessage.set('Could not load drivers list. Ensure API is running and you are logged in.');
          this.loading.set(false);
        },
      });
  }

  onFilterChange(): void {
    this.pageNumber.set(1);
    this.loadDrivers();
  }

  resetFilters(): void {
    this.searchTerm = '';
    this.selectedRiskLevel = '';
    this.sortBy = 'currentScore';
    this.sortDescending = false;
    this.pageNumber.set(1);
    this.loadDrivers();
  }

  toggleSort(column: string): void {
    if (this.sortBy === column) {
      this.sortDescending = !this.sortDescending;
    } else {
      this.sortBy = column;
      this.sortDescending = false;
    }
    this.pageNumber.set(1);
    this.loadDrivers();
  }

  goToPage(page: number): void {
    if (page < 1 || page > this.totalPages() || page === this.pageNumber()) return;
    this.pageNumber.set(page);
    this.loadDrivers();
  }

  get pagesArray(): number[] {
    return Array.from({ length: this.totalPages() }, (_, i) => i + 1);
  }

  formatRiskLevel(level: number | string): { label: string; badgeClass: string } {
    const val = String(level);
    if (val === '0' || val === 'Low') {
      return { label: 'Low Risk', badgeClass: 'bg-success' };
    }
    if (val === '1' || val === 'Medium' || val === 'Moderate') {
      return { label: 'Medium Risk', badgeClass: 'bg-warning text-dark' };
    }
    if (val === '2' || val === 'High') {
      return { label: 'High Risk', badgeClass: 'bg-danger' };
    }
    return { label: val || 'Unknown', badgeClass: 'bg-secondary' };
  }
}
