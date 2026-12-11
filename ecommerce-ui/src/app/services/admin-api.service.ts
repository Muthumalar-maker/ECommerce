import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';
import { API_BASE_URL } from '../core/api/api-base-url';
import { AuditLog } from '../models/audit-log.model';
import { Category, CategoryWrite } from '../models/category.model';
import { Customer, CustomerWrite } from '../models/customer.model';
import { Order, OrderWrite } from '../models/order.model';
import { OrderItem, OrderItemWrite } from '../models/order-item.model';
import { Product, ProductWrite } from '../models/product.model';
import { Inventory, InventoryUpdate } from '../models/inventory.model';

@Injectable({ providedIn: 'root' })
export class AdminApiService {
  private readonly http = inject(HttpClient);
  private readonly baseUrl = API_BASE_URL;

  getCategories(): Observable<Category[]> {
    return this.http.get<Category[]>(`${this.baseUrl}/categories`);
  }

  getCategory(id: number): Observable<Category> {
    return this.http.get<Category>(`${this.baseUrl}/categories/${id}`);
  }

  createCategory(body: CategoryWrite): Observable<Category> {
    return this.http.post<Category>(`${this.baseUrl}/categories`, body);
  }

  updateCategory(id: number, body: Category): Observable<unknown> {
    return this.http.put(`${this.baseUrl}/categories/${id}`, body);
  }

  deleteCategory(id: number): Observable<unknown> {
    return this.http.delete(`${this.baseUrl}/categories/${id}`);
  }

  getProducts(): Observable<Product[]> {
    return this.http.get<Product[]>(`${this.baseUrl}/products`);
  }

  getProduct(id: number): Observable<Product> {
    return this.http.get<Product>(`${this.baseUrl}/products/${id}`);
  }

  createProduct(body: ProductWrite): Observable<Product> {
    return this.http.post<Product>(`${this.baseUrl}/products`, body);
  }

  updateProduct(
    id: number,
    body: ProductWrite & Pick<Product, 'productId'>,
  ): Observable<unknown> {
    return this.http.put(`${this.baseUrl}/products/${id}`, body);
  }

  deleteProduct(id: number): Observable<unknown> {
    return this.http.delete(`${this.baseUrl}/products/${id}`);
  }

  getCustomers(): Observable<Customer[]> {
    return this.http.get<Customer[]>(`${this.baseUrl}/customers`);
  }

  getCustomer(id: number): Observable<Customer> {
    return this.http.get<Customer>(`${this.baseUrl}/customers/${id}`);
  }

  createCustomer(body: CustomerWrite): Observable<Customer> {
    return this.http.post<Customer>(`${this.baseUrl}/customers`, body);
  }

  updateCustomer(id: number, body: Customer): Observable<unknown> {
    return this.http.put(`${this.baseUrl}/customers/${id}`, body);
  }

  deleteCustomer(id: number): Observable<unknown> {
    return this.http.delete(`${this.baseUrl}/customers/${id}`);
  }

  // Inventory Management

  getInventory(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(`${this.baseUrl}/Inventory`);
  }

  getInventoryByProductId(productId: number): Observable<Inventory> {
    return this.http.get<Inventory>(
      `${this.baseUrl}/Inventory/product/${productId}`,
    );
  }

  getLowStockInventory(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(`${this.baseUrl}/Inventory/low-stock`);
  }

  getOutOfStockInventory(): Observable<Inventory[]> {
    return this.http.get<Inventory[]>(`${this.baseUrl}/Inventory/out-of-stock`);
  }

  updateInventory(
    productId: number,
    body: InventoryUpdate,
  ): Observable<unknown> {
    return this.http.put(
      `${this.baseUrl}/Inventory/${productId}`,
      body,
    );
  }

  getOrders(): Observable<Order[]> {
    return this.http.get<Order[]>(`${this.baseUrl}/orders`);
  }

  getOrder(id: number): Observable<Order> {
    return this.http.get<Order>(`${this.baseUrl}/orders/${id}`);
  }

  createOrder(body: OrderWrite): Observable<Order> {
    return this.http.post<Order>(`${this.baseUrl}/orders`, body);
  }

  updateOrder(
    id: number,
    body: OrderWrite & Pick<Order, 'orderId' | 'orderDate' | 'totalAmount'>,
  ): Observable<unknown> {
    return this.http.put(`${this.baseUrl}/orders/${id}`, body);
  }

  deleteOrder(id: number): Observable<unknown> {
    return this.http.delete(`${this.baseUrl}/orders/${id}`);
  }

  getOrderItems(): Observable<OrderItem[]> {
    return this.http.get<OrderItem[]>(`${this.baseUrl}/orderitems`);
  }

  getOrderItem(id: number): Observable<OrderItem> {
    return this.http.get<OrderItem>(`${this.baseUrl}/orderitems/${id}`);
  }

  createOrderItem(body: OrderItemWrite): Observable<OrderItem> {
    return this.http.post<OrderItem>(`${this.baseUrl}/orderitems`, body);
  }

  updateOrderItem(
    id: number,
    body: OrderItemWrite & Pick<OrderItem, 'orderItemId'>,
  ): Observable<unknown> {
    return this.http.put(`${this.baseUrl}/orderitems/${id}`, body);
  }

  deleteOrderItem(id: number): Observable<unknown> {
    return this.http.delete(`${this.baseUrl}/orderitems/${id}`);
  }

  getAuditLogs(): Observable<AuditLog[]> {
    return this.http.get<AuditLog[]>(`${this.baseUrl}/auditlogs`);
  }

  getAuditLog(id: number): Observable<AuditLog> {
    return this.http.get<AuditLog>(`${this.baseUrl}/auditlogs/${id}`);
  }
}
