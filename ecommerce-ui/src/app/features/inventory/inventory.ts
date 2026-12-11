
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { AdminApiService } from '../../services/admin-api.service';
import {
  Inventory as InventoryItem,
  InventoryUpdate,
} from '../../models/inventory.model';

@Component({
  selector: 'app-inventory',
  standalone: true,
  imports: [CommonModule, FormsModule],
  templateUrl: './inventory.html',
  styleUrl: './inventory.css',
})
export class InventoryComponent implements OnInit {
  private readonly adminApi = inject(AdminApiService);
  private readonly cdr = inject(ChangeDetectorRef);

  inventory: InventoryItem[] = [];
  filteredInventory: InventoryItem[] = [];

  productId: number | null = null;
  selectedFilter: 'all' | 'low' | 'out' = 'all';

  updatedStock: number | null = null;
  selectedProductId: number | null = null;

  loading = false;
  updating = false;
  errorMessage = '';
  successMessage = '';

  ngOnInit(): void {
    this.loadInventory();
  }

  loadInventory(): void {
    this.loading = true;
    this.errorMessage = '';

    this.adminApi.getInventory().subscribe({
      next: (response) => {
        this.inventory = response ?? [];
        this.applyFilter();
        this.loading = false;
        this.cdr.detectChanges();
      },
      error: (error) => {
        console.error('Inventory API error:', error);
        this.errorMessage =
          error.error?.message ?? 'Unable to load inventory.';
        this.loading = false;
      },
    });
  }

  applyFilter(): void {
    if (this.selectedFilter === 'low') {
      this.filteredInventory = this.inventory.filter(
        (item) => item.isLowStock && !item.isOutOfStock,
      );
    } else if (this.selectedFilter === 'out') {
      this.filteredInventory = this.inventory.filter(
        (item) => item.isOutOfStock,
      );
    } else {
      this.filteredInventory = [...this.inventory];
    }
  }

  changeFilter(filter: 'all' | 'low' | 'out'): void {
    this.selectedFilter = filter;
    this.applyFilter();
  }

  searchByProductId(): void {
  if (this.productId === null || this.productId <= 0) {
    this.errorMessage = 'Please enter a valid Product ID.';
    return;
  }

  this.loading = true;
  this.errorMessage = '';
  this.successMessage = '';

  this.adminApi.getInventoryByProductId(this.productId).subscribe({
    next: (response) => {
      this.selectedFilter = 'all';

      this.inventory = [response];
      this.filteredInventory = [response];

      this.loading = false;

      console.log('Search response:', response);
      console.log('Loading:', this.loading);
      console.log('Filtered inventory:', this.filteredInventory);

      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Inventory search error:', error);

      this.errorMessage =
        error.error?.message ?? 'Inventory not found for this Product ID.';

      this.loading = false;
      this.cdr.detectChanges();
    },
  });
}

  clearSearch(): void {
    this.productId = null;
    this.selectedFilter = 'all';
    this.loadInventory();
  }

  startUpdate(item: InventoryItem): void {
    this.selectedProductId = item.productId;
    this.updatedStock = item.availableStock;
    this.errorMessage = '';
    this.successMessage = '';
  }

  cancelUpdate(): void {
    this.selectedProductId = null;
    this.updatedStock = null;
  }

  updateStock(): void {
    if (
      this.selectedProductId === null ||
      this.updatedStock === null ||
      !Number.isInteger(this.updatedStock) ||
      this.updatedStock < 0
    ) {
      this.errorMessage = 'Enter a valid non-negative whole number for stock.';
      return;
    }

    const productId = this.selectedProductId;

    const body: InventoryUpdate = {
      availableStock: this.updatedStock,
    };

    this.updating = true;
    this.errorMessage = '';
    this.successMessage = '';

    this.adminApi.updateInventory(productId, body).subscribe({
      next: () => {
        this.successMessage = 'Inventory stock updated successfully.';
        this.selectedProductId = null;
        this.updatedStock = null;
        this.updating = false;
        this.loadInventory();
      },
      error: (error) => {
        console.error('Inventory update error:', error);
        this.errorMessage =
          error.error?.message ?? 'Unable to update inventory stock.';
        this.updating = false;
      },
    });
  }

  get lowStockCount(): number {
    return this.inventory.filter((item) => item.isLowStock).length;
  }

  get outOfStockCount(): number {
    return this.inventory.filter((item) => item.isOutOfStock).length;
  }
}
