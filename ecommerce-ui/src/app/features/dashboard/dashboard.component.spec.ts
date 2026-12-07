import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { provideRouter } from '@angular/router';
import { API_BASE_URL } from '../../core/api/api-base-url';
import { DashboardComponent } from './dashboard.component';

describe('DashboardComponent', () => {
  let http: HttpTestingController;

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [DashboardComponent],
      providers: [provideHttpClient(), provideHttpClientTesting(), provideRouter([])],
    });
    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('renders live resource counts, recent orders, and status totals', async () => {
    const fixture = TestBed.createComponent(DashboardComponent);
    fixture.detectChanges();

    http.expectOne(`${API_BASE_URL}/categories`).flush([
      { categoryId: 1, categoryName: 'Books' },
      { categoryId: 2, categoryName: 'Home' },
    ]);
    http.expectOne(`${API_BASE_URL}/products`).flush([
      { productId: 1, productName: 'Lamp' },
    ]);
    http.expectOne(`${API_BASE_URL}/customers`).flush([
      { customerId: 1, fullName: 'Ada Buyer' },
      { customerId: 2, fullName: 'Lin Buyer' },
      { customerId: 3, fullName: 'Sam Buyer' },
    ]);
    http.expectOne(`${API_BASE_URL}/orders`).flush([
      {
        orderId: 3,
        customerId: 1,
        customerName: 'Ada Buyer',
        orderDate: '2026-12-07T10:00:00Z',
        totalAmount: 55,
        orderStatus: 'Pending',
        paymentStatus: 'Unpaid',
      },
      {
        orderId: 2,
        customerId: 2,
        customerName: 'Lin Buyer',
        orderDate: '2026-12-06T10:00:00Z',
        totalAmount: 40,
        orderStatus: 'Pending',
        paymentStatus: 'Paid',
      },
    ]);
    expect(fixture.componentInstance.loading).toBe(false);
    expect(fixture.componentInstance.categories).toHaveLength(2);
    await fixture.whenStable();
    fixture.detectChanges(false);

    const page = fixture.nativeElement as HTMLElement;
    expect(page.textContent).toContain('Total categories');
    expect(page.textContent).toContain('Total products');
    expect(page.textContent).toContain('Total customers');
    expect(page.textContent).toContain('Total orders');
    expect(page.querySelector('.stats-grid')?.textContent).toContain('2');
    expect(page.querySelector('.orders-panel')?.textContent).toContain('Ada Buyer');
    expect(page.querySelector('.orders-panel')?.textContent).toContain('#3');
    expect(page.querySelector('.status-panel')?.textContent).toContain('Pending');
    expect(page.querySelector('.status-panel')?.textContent).toContain('2');
  });

  it('shows a useful connection message when the backend cannot be reached', async () => {
    const fixture = TestBed.createComponent(DashboardComponent);
    fixture.detectChanges();

    const categories = http.expectOne(`${API_BASE_URL}/categories`);
    http.expectOne(`${API_BASE_URL}/products`).flush([]);
    http.expectOne(`${API_BASE_URL}/customers`).flush([]);
    http.expectOne(`${API_BASE_URL}/orders`).flush([]);
    categories.error(new ProgressEvent('error'));
    await fixture.whenStable();
    fixture.detectChanges(false);

    expect(fixture.nativeElement.textContent).toContain('Could not connect to the API');
  });
});
