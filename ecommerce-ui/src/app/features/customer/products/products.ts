import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef,
} from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';

import { ProductService } from '../../../services/product/product.service';
import { CartService } from '../../../services/cart/cart.service';

import {
  Product,
  ProductSearchRequest,
} from '../../../models/product/product.model';
import { RouterLink } from '@angular/router';

@Component({
  selector: 'app-products',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './products.html',
  styleUrl: './products.css',
})
export class ProductsComponent implements OnInit {
  private readonly productService = inject(ProductService);
  private readonly cartService = inject(CartService);
  private readonly cdr = inject(ChangeDetectorRef);

  products: Product[] = [];

  keyword = '';
  minPrice: number | null = null;
  maxPrice: number | null = null;

  sortBy: 'name' | 'price' = 'name';
  sortOrder: 'asc' | 'desc' = 'asc';

  pageNumber = 1;
  pageSize = 8;

  totalCount = 0;
  totalPages = 0;

  loading = false;
  errorMessage = '';
  successMessage = '';
  cartErrorMessage = '';
  addingProductId: number | null = null;

  ngOnInit(): void {
    this.loadProducts();
  }

  loadProducts(): void {
    this.loading = true;
    this.errorMessage = '';

    const request: ProductSearchRequest = {
      keyword: this.keyword,
      minPrice: this.minPrice ?? undefined,
      maxPrice: this.maxPrice ?? undefined,
      sortBy: this.sortBy,
      sortOrder: this.sortOrder,
      pageNumber: this.pageNumber,
      pageSize: this.pageSize,
    };

    console.log('Loading products with request:', request);

    this.productService.searchProducts(request).subscribe({
      next: (response) => {
        console.log('Products API response:', response);

        this.products = response.products ?? [];
        this.totalCount = response.totalCount ?? 0;
        this.totalPages = response.totalPages ?? 0;

        this.loading = false;
        this.cdr.detectChanges();

        console.log('Products:', this.products);
        console.log('Loading:', this.loading);
        console.log('Total count:', this.totalCount);
      },
      error: (error) => {
        console.error('Products API error:', error);

        this.errorMessage =
          error.error?.message ?? 'Unable to load products.';

        this.loading = false;
      },
    });
  }

  search(): void {
    this.pageNumber = 1;
    this.loadProducts();
  }

  clearFilters(): void {
    this.keyword = '';
    this.minPrice = null;
    this.maxPrice = null;
    this.sortBy = 'name';
    this.sortOrder = 'asc';
    this.pageNumber = 1;
    this.loadProducts();
  }

  changeSorting(): void {
    this.pageNumber = 1;
    this.loadProducts();
  }

  previousPage(): void {
    if (this.pageNumber > 1) {
      this.pageNumber--;
      this.loadProducts();
    }
  }

  nextPage(): void {
    if (this.pageNumber < this.totalPages) {
      this.pageNumber++;
      this.loadProducts();
    }
  }

  
addToCart(product: Product): void {
  this.successMessage = '';
  this.cartErrorMessage = '';

  if (product.stockQuantity <= 0) {
    this.cartErrorMessage = 'This product is out of stock.';
    return;
  }

  this.addingProductId = product.productId;
  this.cdr.detectChanges();

  this.cartService.addToCart({
    productId: product.productId,
    quantity: 1,
  }).subscribe({
    next: (response) => {
      console.log('Add to cart response:', response);

      this.successMessage =
        `${product.productName} added to cart successfully. ` +
        `Cart contains ${response?.totalItems ?? 'updated'} item(s).`;

      this.addingProductId = null;
      this.cdr.detectChanges();
    },
    error: (error) => {
      console.error('Add to cart error:', error);

      this.cartErrorMessage =
        error.error?.message ?? 'Unable to add product to cart.';

      this.addingProductId = null;
      this.cdr.detectChanges();
    },
  });
}
}