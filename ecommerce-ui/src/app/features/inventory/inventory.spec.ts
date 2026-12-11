
import { provideHttpClient } from '@angular/common/http';
import {
  HttpTestingController,
  provideHttpClientTesting,
} from '@angular/common/http/testing';
import { TestBed } from '@angular/core/testing';
import { API_BASE_URL } from '../../core/api/api-base-url';
import { InventoryComponent } from './inventory';

describe('InventoryComponent', () => {
  let http: HttpTestingController;

  const mockInventory = [
    {
      inventoryId: 1,
      productId: 1,
      productName: 'Wireless Mouse',
      availableStock: 20,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00Z',
      isLowStock: false,
      isOutOfStock: false,
    },
    {
      inventoryId: 2,
      productId: 2,
      productName: 'Wireless Keyboard',
      availableStock: 3,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00Z',
      isLowStock: true,
      isOutOfStock: false,
    },
    {
      inventoryId: 3,
      productId: 3,
      productName: 'Headphones',
      availableStock: 0,
      reorderLevel: 5,
      lastUpdated: '2026-12-11T10:00:00Z',
      isLowStock: true,
      isOutOfStock: true,
    },
  ];

  beforeEach(() => {
    TestBed.configureTestingModule({
      imports: [InventoryComponent],
      providers: [
        provideHttpClient(),
        provideHttpClientTesting(),
      ],
    });

    http = TestBed.inject(HttpTestingController);
  });

  afterEach(() => http.verify());

  it('loads and displays inventory records', () => {
    const fixture = TestBed.createComponent(InventoryComponent);
    fixture.detectChanges();

    http.expectOne(`${API_BASE_URL}/Inventory`).flush(mockInventory);

    expect(fixture.componentInstance.inventory.length).toBe(3);
    expect(fixture.componentInstance.filteredInventory.length).toBe(3);
    expect(fixture.componentInstance.loading).toBe(false);
  });

  it('filters low-stock products', () => {
    const fixture = TestBed.createComponent(InventoryComponent);
    fixture.detectChanges();

    http.expectOne(`${API_BASE_URL}/Inventory`).flush(mockInventory);

    fixture.componentInstance.changeFilter('low');

    expect(fixture.componentInstance.filteredInventory.length).toBe(1);
    expect(
      fixture.componentInstance.filteredInventory[0].productName,
    ).toBe('Wireless Keyboard');
  });

  it('filters out-of-stock products', () => {
    const fixture = TestBed.createComponent(InventoryComponent);
    fixture.detectChanges();

    http.expectOne(`${API_BASE_URL}/Inventory`).flush(mockInventory);

    fixture.componentInstance.changeFilter('out');

    expect(fixture.componentInstance.filteredInventory.length).toBe(1);
    expect(
      fixture.componentInstance.filteredInventory[0].productName,
    ).toBe('Headphones');
  });

  it('calculates low-stock and out-of-stock counts', () => {
    const fixture = TestBed.createComponent(InventoryComponent);
    fixture.detectChanges();

    http.expectOne(`${API_BASE_URL}/Inventory`).flush(mockInventory);

    expect(fixture.componentInstance.lowStockCount).toBe(2);
    expect(fixture.componentInstance.outOfStockCount).toBe(1);
  });

  it('validates Product ID before searching', () => {
    const fixture = TestBed.createComponent(InventoryComponent);

    fixture.componentInstance.productId = 0;
    fixture.componentInstance.searchByProductId();

    expect(fixture.componentInstance.errorMessage).toBe(
      'Please enter a valid Product ID.',
    );
  });
});
