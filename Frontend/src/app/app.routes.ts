import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { roleGuard } from './core/guards/role.guard';
import { ShellComponent } from './shared/layout/shell.component';

export const routes: Routes = [
  { path: 'login', loadComponent: () => import('./features/auth/login.component').then((m) => m.LoginComponent) },
  {
    path: 'r/:qrToken',
    loadComponent: () => import('./features/public/report.component').then((m) => m.ReportComponent)
  },
  { path: 'scan', loadComponent: () => import('./features/public/scan.component').then((m) => m.ScanComponent) },
  {
    path: '',
    component: ShellComponent,
    canActivate: [authGuard],
    children: [
      { path: '', pathMatch: 'full', redirectTo: 'dashboard' },
      {
        path: 'dashboard',
        loadComponent: () => import('./features/dashboard/dashboard.component').then((m) => m.DashboardComponent)
      },
      {
        path: 'work-orders',
        loadComponent: () =>
          import('./features/work-orders/work-order-list.component').then((m) => m.WorkOrderListComponent)
      },
      {
        path: 'work-orders/:id',
        loadComponent: () =>
          import('./features/work-orders/work-order-detail.component').then((m) => m.WorkOrderDetailComponent)
      },
      {
        path: 'assets',
        loadComponent: () => import('./features/assets/asset-list.component').then((m) => m.AssetListComponent)
      },
      {
        path: 'assets/:id',
        loadComponent: () => import('./features/assets/asset-detail.component').then((m) => m.AssetDetailComponent)
      },
      {
        path: 'locations',
        loadComponent: () =>
          import('./features/locations/location-list.component').then((m) => m.LocationListComponent)
      },
      {
        path: 'sites',
        loadComponent: () => import('./features/sites/site-list.component').then((m) => m.SiteListComponent)
      },
      {
        path: 'asset-categories',
        loadComponent: () =>
          import('./features/asset-categories/asset-category-list.component').then(
            (m) => m.AssetCategoryListComponent
          )
      },
      {
        path: 'pm-schedules',
        loadComponent: () =>
          import('./features/pm-schedules/pm-schedule-list.component').then((m) => m.PmScheduleListComponent),
        canActivate: [roleGuard('Admin', 'Supervisor')]
      },
      {
        path: 'notifications',
        loadComponent: () =>
          import('./features/notifications/notification-list.component').then((m) => m.NotificationListComponent)
      }
    ]
  },
  { path: '**', redirectTo: 'dashboard' }
];
