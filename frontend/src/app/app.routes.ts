import { Routes } from '@angular/router';
import { NotFound } from './pages/not-found/not-found';


export const routes: Routes = [
  {
    path: '',
    loadComponent: () => import('./Layout/public-layout/public-layout').then(m => m.PublicLayout),
    children: [
      {
        path: '',
        loadComponent: () => import('./pages/home/home').then(m => m.Home)
      },
      {
        path: 'login',
        loadComponent: () => import('./pages/login/login').then(m => m.Login)
      }
    ]
  },
  {
    path: 'admin',
    loadComponent: () => import('./pages/admin/admin-layout/admin-layout').then(m => m.AdminLayout),
    loadChildren: () => import('./pages/admin/admin.routes').then(m => m.ADMIN_ROUTES)
  },
  {path:'**',
    component:NotFound}
];
