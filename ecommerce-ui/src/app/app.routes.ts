
import { Routes } from '@angular/router';

import { AdminLayoutComponent } from './layout/admin-layout/admin-layout.component';
import { adminGuard } from './core/guards/admin.guard';
import { authGuard } from './core/guards/auth.guard';

export const routes: Routes = [
  // Public authentication pages
  {
    path: 'login',
    loadComponent: () =>
      import('./features/auth/login/login').then(
        (module) => module.LoginComponent,
      ),
    title: 'Login | E-Commerce',
  },
  {
    path: 'register',
    loadComponent: () =>
      import('./features/auth/register/register').then(
        (module) => module.RegisterComponent,
      ),
    title: 'Register | E-Commerce',
  },

  // Customer product catalogue
  {
    path: 'shop',
    canActivate: [authGuard],
    loadComponent: () =>
      import('./features/customer/products/products').then(
        (module) => module.ProductsComponent,
      ),
    title: 'Shop Products | E-Commerce',
  },

// Customer protected pages
{
  path: 'shop',
  canActivate: [authGuard],
  loadComponent: () =>
    import('./features/customer/products/products').then(
      (module) => module.ProductsComponent,
    ),
  title: 'Shop Products | E-Commerce',
},
{
  path: 'cart',
  canActivate: [authGuard],
  loadComponent: () =>
    import('./features/customer/cart/cart').then(
      (module) => module.CartComponent,
    ),
  title: 'My Cart | E-Commerce',
},

{
  path: 'checkout',
  canActivate: [authGuard],
  loadComponent: () =>
    import('./features/customer/checkout/checkout').then(
      (module) => module.CheckoutComponent,
    ),
  title: 'Checkout | E-Commerce',
},

  // Admin protected pages
  {
    path: '',
    component: AdminLayoutComponent,
    canActivate: [adminGuard],
    children: [
      {
        path: '',
        loadComponent: () =>
          import('./features/dashboard/dashboard.component').then(
            (module) => module.DashboardComponent,
          ),
        title: 'Dashboard | Commerce Admin',
      },
      {
        path: 'categories',
        data: { resource: 'categories' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Categories | Commerce Admin',
      },
      {
        path: 'products',
        data: { resource: 'products' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Products | Commerce Admin',
      },
      {
        path: 'customers',
        data: { resource: 'customers' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Customers | Commerce Admin',
      },
      {
        path: 'orders',
        data: { resource: 'orders' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Orders | Commerce Admin',
      },
      {
        path: 'order-items',
        data: { resource: 'orderItems' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Order Items | Commerce Admin',
      },
      {
        path: 'audit-logs',
        data: { resource: 'auditLogs' },
        loadComponent: () =>
          import('./features/resource-page/resource-page.component').then(
            (module) => module.ResourcePageComponent,
          ),
        title: 'Audit Logs | Commerce Admin',
      },
    ],
  },

  {
    path: '**',
    redirectTo: 'login',
  },
];
