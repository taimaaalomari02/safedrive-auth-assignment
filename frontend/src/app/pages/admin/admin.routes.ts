import { Routes } from '@angular/router';

export const ADMIN_ROUTES: Routes = [
  {
    path: '',
    loadComponent: () => import('./admin-dashboard/admin-dashboard').then(m => m.AdminDashboard)
  },
  {
    path: 'drivers',
    loadComponent: () => import('./drivers-directory/drivers-directory').then(m => m.DriversDirectory)
  },
  {
    path: 'drivers/:id',
    loadComponent: () => import('./driver-scorecard/driver-scorecard').then(m => m.DriverScorecard)
  }
];
