import { Routes } from '@angular/router';
import { AdminLayoutComponent } from './layout/admin-layout/admin-layout.component';

export const routes: Routes = [
  {
    path: '',
    component: AdminLayoutComponent,
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/dashboard/dashboard.component').then(
            (module) => module.DashboardComponent,
          ),
        title: 'Dashboard · Commerce Admin',
      },
      {
        path: 'categories',
        data: { resource: 'categories' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Categories · Commerce Admin',
      },
      {
        path: 'products',
        data: { resource: 'products' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Products · Commerce Admin',
      },
      {
        path: 'customers',
        data: { resource: 'customers' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Customers · Commerce Admin',
      },
      {
        path: 'orders',
        data: { resource: 'orders' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Orders · Commerce Admin',
      },
      {
        path: 'order-items',
        data: { resource: 'orderItems' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Order Items · Commerce Admin',
      },
      {
        path: 'audit-logs',
        data: { resource: 'auditLogs' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Audit Logs · Commerce Admin',
      },
    ],
  },
  { path: '**', redirectTo: '' },
];
