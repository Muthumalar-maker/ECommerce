import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../core/api/api-base-url';
import { AdminApiService } from './admin-api.service';

describe('AdminApiService', () => {
  let service: AdminApiService;
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [provideHttpClient(), provideHttpClientTesting()],
    });
    service = TestBed.inject(AdminApiService);
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('uses the controller routes discovered in the backend for all resource lists', () => {
    service.getCategories().subscribe();
    service.getProducts().subscribe();
    service.getCustomers().subscribe();
    service.getOrders().subscribe();
    service.getOrderItems().subscribe();
    service.getAuditLogs().subscribe();

    const expectedPaths = [
      '/categories',
      '/products',
      '/customers',
      '/orders',
      '/orderitems',
      '/auditlogs',
    ];
    for (const path of expectedPaths) {
      const request = http.expectOne(`${API_BASE_URL}${path}`);
      expect(request.request.method).toBe('GET');
      request.flush([]);
    }
  });

  it('posts the category contract without response-only fields', () => {
    const body = {
      categoryName: 'Accessories',
      description: null,
      isActive: true,
    };

    service.createCategory(body).subscribe();

    const request = http.expectOne(`${API_BASE_URL}/categories`);
    expect(request.request.method).toBe('POST');
    expect(request.request.body).toEqual(body);
    request.flush({ categoryId: 7, ...body });
  });

  it('updates order status through the existing full order PUT endpoint', () => {
    const body = {
      orderId: 12,
      customerId: 4,
      orderDate: '2026-12-01T10:00:00Z',
      totalAmount: 89.5,
      orderStatus: 'Completed',
      paymentStatus: 'Paid',
    };

    service.updateOrder(12, body).subscribe();

    const request = http.expectOne(`${API_BASE_URL}/orders/12`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(body);
    request.flush({ message: 'Order updated successfully.' });
  });


  it('gets all inventory records', () => {
    service.getInventory().subscribe();

    const request = http.expectOne(`${API_BASE_URL}/Inventory`);
    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('gets inventory by product ID', () => {
    service.getInventoryByProductId(1).subscribe();

    const request = http.expectOne(
      `${API_BASE_URL}/Inventory/product/1`,
    );
    expect(request.request.method).toBe('GET');
    request.flush({});
  });

  it('gets low-stock inventory', () => {
    service.getLowStockInventory().subscribe();

    const request = http.expectOne(
      `${API_BASE_URL}/Inventory/low-stock`,
    );
    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('gets out-of-stock inventory', () => {
    service.getOutOfStockInventory().subscribe();

    const request = http.expectOne(
      `${API_BASE_URL}/Inventory/out-of-stock`,
    );
    expect(request.request.method).toBe('GET');
    request.flush([]);
  });

  it('updates inventory stock for a product', () => {
    const body = { availableStock: 25 };

    service.updateInventory(1, body).subscribe();

    const request = http.expectOne(`${API_BASE_URL}/Inventory/1`);
    expect(request.request.method).toBe('PUT');
    expect(request.request.body).toEqual(body);
    request.flush({ message: 'Inventory updated successfully.' });
  });

});
