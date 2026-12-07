import { CurrencyPipe, DatePipe } from '@angular/common';
import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import { RouterLink } from '@angular/router';
import { forkJoin } from 'rxjs';
import { AdminApiService } from '../../services/admin-api.service';
import { Category } from '../../models/category.model';
import { Customer } from '../../models/customer.model';
import { Order } from '../../models/order.model';
import { Product } from '../../models/product.model';

@Component({
  selector: 'app-dashboard',
  imports: [CurrencyPipe, DatePipe, RouterLink],
  templateUrl: './dashboard.component.html',
  styleUrl: './dashboard.component.css',
})
export class DashboardComponent implements OnInit {
  private readonly api = inject(AdminApiService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  categories: Category[] = [];
  products: Product[] = [];
  customers: Customer[] = [];
  orders: Order[] = [];
  loading = true;
  error = '';

  get recentOrders(): Order[] {
    return [...this.orders]
      .sort(
        (left, right) =>
          new Date(right.orderDate).getTime() -
          new Date(left.orderDate).getTime(),
      )
      .slice(0, 5);
  }

  get statuses(): { name: string; count: number; width: number }[] {
    const counts = new Map<string, number>();
    for (const order of this.orders) {
      const name = order.orderStatus || 'Unknown';
      counts.set(name, (counts.get(name) ?? 0) + 1);
    }

    return [...counts.entries()]
      .sort((left, right) => right[1] - left[1])
      .map(([name, count]) => ({
        name,
        count,
        width: this.orders.length ? (count / this.orders.length) * 100 : 0,
      }));
  }

  ngOnInit(): void {
    this.loadDashboard();
  }

  loadDashboard(): void {
    this.loading = true;
    this.error = '';
    forkJoin({
      categories: this.api.getCategories(),
      products: this.api.getProducts(),
      customers: this.api.getCustomers(),
      orders: this.api.getOrders(),
    }).subscribe({
      next: (data) => {
        this.categories = data.categories;
        this.products = data.products;
        this.customers = data.customers;
        this.orders = data.orders;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => {
        this.error = this.getErrorMessage(error);
        this.loading = false;
        this.changeDetector.markForCheck();
      },
    });
  }

  statusClass(status: string): string {
    return status.toLowerCase().replace(/[^a-z0-9]+/g, '-');
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Could not connect to the API. Check that the backend is running and its HTTPS certificate is trusted.';
    }

    if (error instanceof HttpErrorResponse) {
      const message = error.error?.message;
      return typeof message === 'string'
        ? message
        : `Dashboard data could not be loaded (HTTP ${error.status}).`;
    }

    return 'Dashboard data could not be loaded.';
  }
}
