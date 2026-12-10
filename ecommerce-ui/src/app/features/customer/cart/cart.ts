
import {
  Component,
  OnInit,
  inject,
  ChangeDetectorRef
} from '@angular/core';

import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { finalize } from 'rxjs';

import { CartService } from '../../../services/cart/cart.service';
import { Cart, CartItem } from '../../../models/cart/cart.model';

@Component({
  selector: 'app-cart',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './cart.html',
  styleUrl: './cart.css',
})
export class CartComponent implements OnInit {

  private readonly cartService = inject(CartService);
  private readonly cdr = inject(ChangeDetectorRef);

  cart: Cart | null = null;

  loading = false;
  errorMessage = '';
  successMessage = '';

  updatingItemId: number | null = null;
  removingItemId: number | null = null;

  ngOnInit(): void {
    this.loadCart();
  }

  loadCart(): void {
    this.loading = true;
    this.errorMessage = '';

    this.cartService.getCart()
      .pipe(
        finalize(() => {
          this.loading = false;
          this.cdr.markForCheck();
          console.log('Cart loading completed:', this.loading);
        })
      )
      .subscribe({
        next: (response) => {
          this.cart = response;
          console.log('Cart API response:', response);
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage =
            error.error?.message ?? 'Unable to load your cart.';

          console.error('Cart API error:', error);
          this.cdr.markForCheck();
        },
      });
  }

  increaseQuantity(item: CartItem): void {
    if (item.quantity >= item.stockQuantity) {
      this.errorMessage = 'You cannot exceed available stock.';
      return;
    }

    this.updateQuantity(item, item.quantity + 1);
  }

  decreaseQuantity(item: CartItem): void {
    if (item.quantity > 1) {
      this.updateQuantity(item, item.quantity - 1);
    }
  }

  private updateQuantity(item: CartItem, quantity: number): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.updatingItemId = item.cartItemId;

    this.cartService
      .updateCartItem(item.cartItemId, { quantity })
      .pipe(
        finalize(() => {
          this.updatingItemId = null;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (response) => {
          this.cart = response;
          this.successMessage = 'Cart quantity updated successfully.';
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage =
            error.error?.message ?? 'Unable to update quantity.';
          this.cdr.markForCheck();
        },
      });
  }

  removeItem(item: CartItem): void {
    this.errorMessage = '';
    this.successMessage = '';

    this.removingItemId = item.cartItemId;

    this.cartService
      .removeCartItem(item.cartItemId)
      .pipe(
        finalize(() => {
          this.removingItemId = null;
          this.cdr.markForCheck();
        })
      )
      .subscribe({
        next: (response) => {
          this.cart = response;
          this.successMessage = 'Product removed from your cart.';
          this.cdr.markForCheck();
        },
        error: (error) => {
          this.errorMessage =
            error.error?.message ?? 'Unable to remove product.';
          this.cdr.markForCheck();
        },
      });
  }
}
