
import { Component } from '@angular/core';
import { RouterLink, RouterLinkActive } from '@angular/router';

@Component({
  selector: 'app-sidebar',
  imports: [RouterLink, RouterLinkActive],
  templateUrl: './sidebar.component.html',
  styleUrl: './sidebar.component.css',
})
export class SidebarComponent {
  readonly links = [
    { label: 'Dashboard', icon: 'bi-grid-1x2-fill', path: '/' },
    { label: 'Categories', icon: 'bi-tags', path: '/categories' },
    { label: 'Products', icon: 'bi-box-seam', path: '/products' },
    { label: 'Inventory', icon: 'bi-boxes', path: '/inventory' },
    { label: 'Customers', icon: 'bi-people', path: '/customers' },
    { label: 'Orders', icon: 'bi-bag-check', path: '/orders' },
    { label: 'Order Items', icon: 'bi-card-list', path: '/order-items' },
    { label: 'Audit Logs', icon: 'bi-clock-history', path: '/audit-logs' },

    // Customer shopping features
    { label: 'Shop Products', icon: 'bi-shop', path: '/shop' },
    { label: 'My Cart', icon: 'bi-cart3', path: '/cart' },
  ];
}
