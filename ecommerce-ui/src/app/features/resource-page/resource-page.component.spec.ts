import { TestBed } from '@angular/core/testing';
import { ActivatedRoute } from '@angular/router';
import { of } from 'rxjs';
import { AdminApiService } from '../../services/admin-api.service';
import { ResourcePageComponent } from './resource-page.component';

describe('ResourcePageComponent forms', () => {
  async function createPage(
    resource: string,
    api: Record<string, unknown>,
  ): Promise<ResourcePageComponent> {
    await TestBed.configureTestingModule({
      imports: [ResourcePageComponent],
      providers: [
        { provide: ActivatedRoute, useValue: { data: of({ resource }) } },
        { provide: AdminApiService, useValue: api },
      ],
    }).compileComponents();
    const fixture = TestBed.createComponent(ResourcePageComponent);
    fixture.detectChanges();
    return fixture.componentInstance;
  }

  it('requires a category name and submits the category create contract', async () => {
    const createCategory = vi.fn(() => of({ categoryId: 1 }));
    const api = {
      getCategories: vi.fn(() => of([])),
      createCategory,
    };
    const page = await createPage('categories', api);

    page.openCreate();
    expect(page.form.controls['categoryName'].invalid).toBe(true);

    page.form.controls['categoryName'].setValue('Accessories');
    expect(page.form.valid).toBe(true);
    page.save();

    expect(createCategory).toHaveBeenCalledWith({
      categoryName: 'Accessories',
      description: null,
      isActive: true,
    });
  });

  it('creates an order with the numeric selected customer ID and database status values', async () => {
    const createOrder = vi.fn(() => of({ orderId: 13 }));
    const api = {
      getOrders: vi.fn(() => of([])),
      getCustomers: vi.fn(() => of([
        { customerId: 4, fullName: 'Alex Customer' },
      ])),
      createOrder,
    };
    const page = await createPage('orders', api);

    page.openCreate();
    page.form.controls['customerId'].setValue(4);
    page.form.controls['orderStatus'].setValue('Placed');
    page.form.controls['paymentStatus'].setValue('Pending');
    page.save();

    expect(createOrder).toHaveBeenCalledWith({
      customerId: 4,
      orderStatus: 'Placed',
      paymentStatus: 'Pending',
    });
  });

  it('requires a category and positive price for a product', async () => {
    const api = {
      getProducts: vi.fn(() => of([])),
      getCategories: vi.fn(() => of([
        { categoryId: 8, categoryName: 'Home', description: null, isActive: true },
      ])),
    };
    const page = await createPage('products', api);

    page.openCreate();
    page.form.controls['productName'].setValue('Desk lamp');
    page.form.controls['price'].setValue(0);
    page.form.controls['stockQuantity'].setValue(2);
    page.form.controls['categoryId'].setValue(8);
    expect(page.form.controls['price'].invalid).toBe(true);
    expect(page.form.valid).toBe(false);

    page.form.controls['price'].setValue(24.99);
    expect(page.form.valid).toBe(true);
  });

  it('validates customer email addresses', async () => {
    const createCustomer = vi.fn(() => of({ customerId: 2 }));
    const api = {
      getCustomers: vi.fn(() => of([])),
      createCustomer,
    };
    const page = await createPage('customers', api);

    page.openCreate();
    page.form.controls['fullName'].setValue('Taylor Customer');
    page.form.controls['email'].setValue('not-an-email');
    expect(page.form.controls['email'].invalid).toBe(true);

    page.form.controls['email'].setValue('taylor@example.com');
    expect(page.form.valid).toBe(true);
  });

  it('updates an order using the existing order and payment status fields', async () => {
    const updateOrder = vi.fn(() => of({ message: 'Order updated successfully.' }));
    const currentOrder = {
      orderId: 12,
      customerId: 4,
      customerName: 'Alex Customer',
      orderDate: '2026-12-07T10:00:00Z',
      totalAmount: 59.95,
       orderStatus: 'Placed',
       paymentStatus: 'Pending',
    };
    const api = {
      getOrders: vi.fn(() => of([currentOrder])),
      getCustomers: vi.fn(() => of([
        { customerId: 4, fullName: 'Alex Customer' },
      ])),
      updateOrder,
    };
    const page = await createPage('orders', api);

    page.openEdit(currentOrder);
    page.form.controls['orderStatus'].setValue('Completed');
    page.form.controls['paymentStatus'].setValue('Paid');
    page.save();

    expect(updateOrder).toHaveBeenCalledWith(12, {
      orderId: 12,
      customerId: 4,
      orderStatus: 'Completed',
      paymentStatus: 'Paid',
      orderDate: '2026-12-07T10:00:00Z',
      totalAmount: 59.95,
    });
  });

  it('keeps audit logs read-only', async () => {
    const page = await createPage('auditLogs', {
      getAuditLogs: vi.fn(() => of([])),
    });

    expect(page.canCreate).toBe(false);
    expect(page.config.fields).toHaveLength(0);
  });
});
