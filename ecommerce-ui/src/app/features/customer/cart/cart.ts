
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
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

    this.cartService.getCart().subscribe({
      next: response => {
        this.cart = response;
        this.loading = false;
      },
      error: error => {
        this.errorMessage = error.error?.message ?? 'Unable to load your cart.';
        this.loading = false;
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

    this.cartService.updateCartItem(item.cartItemId, { quantity }).subscribe({
      next: response => {
        this.cart = response;
        this.updatingItemId = null;
        this.successMessage = 'Cart quantity updated successfully.';
      },
      error: error => {
        this.errorMessage = error.error?.message ?? 'Unable to update quantity.';
        this.updatingItemId = null;
      },
    });
  }

  removeItem(item: CartItem): void {
    this.errorMessage = '';
    this.successMessage = '';
    this.removingItemId = item.cartItemId;

    this.cartService.removeCartItem(item.cartItemId).subscribe({
      next: response => {
        this.cart = response;
        this.removingItemId = null;
        this.successMessage = 'Product removed from your cart.';
      },
      error: error => {
        this.errorMessage = error.error?.message ?? 'Unable to remove product.';
        this.removingItemId = null;
      },
    });
  }
}
