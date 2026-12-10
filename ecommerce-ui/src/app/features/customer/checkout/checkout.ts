
import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { FormsModule } from '@angular/forms';
import { RouterLink } from '@angular/router';

import { CartService } from '../../../services/cart/cart.service';
import { CheckoutService } from '../../../services/checkout/checkout.service';
import { Cart } from '../../../models/cart/cart.model';
import { CheckoutResponse } from '../../../models/checkout/checkout.model';

@Component({
  selector: 'app-checkout',
  standalone: true,
  imports: [CommonModule, FormsModule, RouterLink],
  templateUrl: './checkout.html',
  styleUrl: './checkout.css',
})
export class CheckoutComponent implements OnInit {
  private readonly cartService = inject(CartService);
  private readonly checkoutService = inject(CheckoutService);

  cart: Cart | null = null;
  selectedPaymentMethod = 'UPI';

  loading = false;
  placingOrder = false;

  errorMessage = '';
  successMessage = '';

  orderConfirmation: CheckoutResponse['data'] | null = null;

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
        this.errorMessage =
          error.error?.message ?? 'Unable to load your cart.';
        this.loading = false;
      },
    });
  }

  placeOrder(): void {
    if (!this.cart || this.cart.items.length === 0) {
      this.errorMessage = 'Your cart is empty.';
      return;
    }

    this.placingOrder = true;
    this.errorMessage = '';

    this.checkoutService.checkout({
      paymentMethod: this.selectedPaymentMethod,
    }).subscribe({
      next: response => {
        this.orderConfirmation = response.data;
        this.successMessage = response.message;
        this.cart = null;
        this.placingOrder = false;
      },
      error: error => {
        this.errorMessage =
          error.error?.message ?? 'Unable to place your order.';
        this.placingOrder = false;
      },
    });
  }
}
