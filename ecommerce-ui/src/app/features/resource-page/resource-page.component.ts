import { HttpErrorResponse } from '@angular/common/http';
import { ChangeDetectorRef, Component, OnInit, inject } from '@angular/core';
import {
  FormControl,
  FormRecord,
  FormsModule,
  ReactiveFormsModule,
  ValidatorFn,
  Validators,
} from '@angular/forms';
import { ActivatedRoute } from '@angular/router';
import { forkJoin, map, Observable, of } from 'rxjs';
import { AdminApiService } from '../../services/admin-api.service';
import { NotificationService } from '../../services/notification.service';
import { AuditLog } from '../../models/audit-log.model';
import { Category } from '../../models/category.model';
import { Customer } from '../../models/customer.model';
import { Order } from '../../models/order.model';
import { OrderItem } from '../../models/order-item.model';
import { Product } from '../../models/product.model';
import { ConfirmDialogComponent } from '../../shared/confirm-dialog/confirm-dialog.component';
import {
  LookupKey,
  RESOURCE_CONFIGS,
  ResourceConfig,
  ResourceField,
  ResourceKey,
} from './resource-config';

type ResourceRow = Category | Product | Customer | Order | OrderItem | AuditLog;
type FieldValue = string | number | boolean;
type LookupData = Partial<Record<LookupKey, ResourceRow[]>>;

@Component({
  selector: 'app-resource-page',
  imports: [FormsModule, ReactiveFormsModule, ConfirmDialogComponent],
  templateUrl: './resource-page.component.html',
  styleUrl: './resource-page.component.css',
})
export class ResourcePageComponent implements OnInit {
  private readonly api = inject(AdminApiService);
  private readonly route = inject(ActivatedRoute);
  private readonly notifications = inject(NotificationService);
  private readonly changeDetector = inject(ChangeDetectorRef);

  config!: ResourceConfig;
  rows: ResourceRow[] = [];
  lookups: LookupData = {};
  loading = true;
  saving = false;
  detailsLoading = false;
  error = '';
  search = '';
  editorAction: 'create' | 'edit' | 'view' | null = null;
  selectedRow: ResourceRow | null = null;
  pendingDelete: ResourceRow | null = null;
  readonly form = new FormRecord<FormControl<FieldValue>>({});

  ngOnInit(): void {
    this.route.data.subscribe((data) => {
      const key = data['resource'];
      if (!this.isResourceKey(key)) {
        throw new Error('A supported resource key is required for this route.');
      }

      this.config = RESOURCE_CONFIGS[key];
      this.search = '';
      this.closeEditor();
      this.load();
    });
  }

  get filteredRows(): ResourceRow[] {
    const query = this.search.trim().toLocaleLowerCase();
    if (!query) {
      return this.rows;
    }

    return this.rows.filter((row) =>
      Object.values(row).some((value) =>
        String(value ?? '').toLocaleLowerCase().includes(query),
      ),
    );
  }

  get canCreate(): boolean {
    return !this.config.readOnly;
  }

  load(): void {
    this.loading = true;
    this.error = '';
    forkJoin({
      rows: this.getRows(),
      lookups: this.getLookups(),
    }).subscribe({
      next: ({ rows, lookups }) => {
        this.rows = rows;
        this.lookups = lookups;
        this.loading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => {
        this.error = this.getErrorMessage(error);
        this.loading = false;
        this.changeDetector.markForCheck();
      },
    });
  }

  openCreate(): void {
    if (!this.canCreate) {
      return;
    }

    this.openEditor('create', null);
  }

  openEdit(row: ResourceRow): void {
    if (!this.canCreate) {
      return;
    }

    this.openEditor('edit', row);
  }

  openDetails(row: ResourceRow): void {
    this.selectedRow = row;
    this.editorAction = 'view';
    this.detailsLoading = true;
    this.getDetail(this.rowId(row)).subscribe({
      next: (details) => {
        this.selectedRow = details;
        this.detailsLoading = false;
        this.changeDetector.markForCheck();
      },
      error: (error: unknown) => {
        this.detailsLoading = false;
        this.notifications.show(this.getErrorMessage(error), 'error');
        this.changeDetector.markForCheck();
      },
    });
  }

  closeEditor(): void {
    this.editorAction = null;
    this.selectedRow = null;
    this.form.reset();
    this.clearForm();
  }

  hasFieldError(field: ResourceField): boolean {
    const control = this.form.controls[field.key];
    return Boolean(control && control.invalid && (control.touched || control.dirty));
  }

  fieldError(field: ResourceField): string {
    const control = this.form.controls[field.key];
    if (control?.hasError('required')) {
      return `${field.label} is required.`;
    }
    if (control?.hasError('email')) {
      return 'Enter a valid email address.';
    }
    if (control?.hasError('maxlength')) {
      return `${field.label} is too long.`;
    }
    if (control?.hasError('min')) {
      return `${field.label} must be ${field.min} or greater.`;
    }
    return 'Enter a valid value.';
  }

  optionsFor(field: ResourceField): ResourceRow[] {
    return field.lookup ? (this.lookups[field.lookup] ?? []) : [];
  }

  optionValue(field: ResourceField, row: ResourceRow): FieldValue {
    const key = field.optionId;
    if (!key) {
      return '';
    }

    const value = row[key];
    return typeof value === 'number' || typeof value === 'string' ? value : '';
  }

  optionLabel(field: ResourceField, row: ResourceRow): string {
    const labelKey = field.optionLabel;
    if (!labelKey) {
      return '';
    }

    const value = row[labelKey];
    return field.lookup === 'orders' && labelKey === 'orderId'
      ? `Order #${String(value ?? '')}`
      : String(value ?? '');
  }

  rowId(row: ResourceRow): number {
    return Number(row[this.config.idKey]);
  }

  displayValue(row: ResourceRow, key: string): string {
    const value = row[key];
    if (value === null || value === undefined || value === '') {
      return '—';
    }
    if (typeof value === 'boolean') {
      return value ? 'Active' : 'Inactive';
    }
    if (key.toLowerCase().includes('date') || key === 'createdAt' || key === 'registeredAt') {
      const date = new Date(String(value));
      return Number.isNaN(date.getTime())
        ? String(value)
        : new Intl.DateTimeFormat(undefined, { dateStyle: 'medium' }).format(date);
    }
    if (['price', 'totalAmount', 'unitPrice', 'subtotal'].includes(key)) {
      const amount = Number(value);
      return Number.isFinite(amount)
        ? new Intl.NumberFormat(undefined, { style: 'currency', currency: 'USD' }).format(amount)
        : String(value);
    }
    return String(value);
  }

  statusClass(row: ResourceRow, key: string): string {
    const value = String(row[key] ?? '').toLowerCase();
    if (key === 'isActive') {
      return value === 'true' ? 'positive' : 'neutral';
    }
    if (['completed', 'delivered', 'paid', 'active', 'create', 'created'].includes(value)) {
      return 'positive';
    }
    if (['pending', 'processing', 'shipped', 'update', 'updated'].includes(value)) {
      return 'warning';
    }
    if (['cancelled', 'failed', 'delete', 'deleted', 'inactive'].includes(value)) {
      return 'danger';
    }
    return 'neutral';
  }

  askDelete(row: ResourceRow): void {
    this.pendingDelete = row;
  }

  cancelDelete(): void {
    this.pendingDelete = null;
  }

  deleteSelected(): void {
    const row = this.pendingDelete;
    if (!row || !this.canCreate) {
      return;
    }

    this.deleteRow(this.rowId(row)).subscribe({
      next: () => {
        this.pendingDelete = null;
        this.notifications.show(`${this.config.singular} deleted.`, 'success');
        this.changeDetector.markForCheck();
        this.load();
      },
      error: (error: unknown) => {
        this.pendingDelete = null;
        this.notifications.show(this.getErrorMessage(error), 'error');
        this.changeDetector.markForCheck();
      },
    });
  }

  save(): void {
    if (!this.form.valid || this.saving || !this.editorAction || this.editorAction === 'view') {
      this.form.markAllAsTouched();
      return;
    }

    this.saving = true;
    const values = this.form.getRawValue();
    this.saveRow(values).subscribe({
      next: () => {
        const verb = this.editorAction === 'create' ? 'created' : 'updated';
        this.closeEditor();
        this.saving = false;
        this.notifications.show(`${this.config.singular} ${verb} successfully.`, 'success');
        this.changeDetector.markForCheck();
        this.load();
      },
      error: (error: unknown) => {
        this.saving = false;
        this.notifications.show(this.getErrorMessage(error), 'error');
        this.changeDetector.markForCheck();
      },
    });
  }

  private openEditor(action: 'create' | 'edit', row: ResourceRow | null): void {
    this.clearForm();
    this.selectedRow = row;
    this.editorAction = action;

    for (const field of this.config.fields) {
      const validators: ValidatorFn[] = [];
      if (field.required) {
        validators.push(Validators.required);
      }
      if (field.maxLength) {
        validators.push(Validators.maxLength(field.maxLength));
      }
      if (field.type === 'email') {
        validators.push(Validators.email);
      }
      if (field.min !== undefined) {
        validators.push(Validators.min(field.min));
      }

      const initialValue = this.initialValue(field, row);
      const control = new FormControl<FieldValue>(initialValue, {
        nonNullable: true,
        validators,
      });
      if (action === 'edit' && field.lockOnEdit) {
        control.disable();
      }
      this.form.addControl(field.key, control);
    }
  }

  private initialValue(field: ResourceField, row: ResourceRow | null): FieldValue {
    const value = row?.[field.key];
    if (field.type === 'checkbox') {
      return typeof value === 'boolean' ? value : true;
    }
    if (field.type === 'number') {
      return typeof value === 'number' ? value : '';
    }
    if (field.type === 'select') {
      return typeof value === 'number' || typeof value === 'string' ? value : '';
    }
    return typeof value === 'string' ? value : '';
  }

  private getRows(): Observable<ResourceRow[]> {
    switch (this.config.key) {
      case 'categories': return this.api.getCategories();
      case 'products': return this.api.getProducts();
      case 'customers': return this.api.getCustomers();
      case 'orders': return this.api.getOrders();
      case 'orderItems': return this.api.getOrderItems();
      case 'auditLogs': return this.api.getAuditLogs();
    }
  }

  private getDetail(id: number): Observable<ResourceRow> {
    switch (this.config.key) {
      case 'categories': return this.api.getCategory(id);
      case 'products': return this.api.getProduct(id);
      case 'customers': return this.api.getCustomer(id);
      case 'orders': return this.api.getOrder(id);
      case 'orderItems': return this.api.getOrderItem(id);
      case 'auditLogs': return this.api.getAuditLog(id);
    }
  }

  private getLookups(): Observable<LookupData> {
    switch (this.config.key) {
      case 'products':
        return this.api.getCategories().pipe(map((categories) => ({ categories })));
      case 'orders':
        return this.api.getCustomers().pipe(map((customers) => ({ customers })));
      case 'orderItems':
        return forkJoin({
          orders: this.api.getOrders(),
          products: this.api.getProducts(),
        });
      default:
        return of({});
    }
  }

  private saveRow(values: Record<string, FieldValue>): Observable<unknown> {
    const editing = this.editorAction === 'edit';
    const id = this.selectedRow ? this.rowId(this.selectedRow) : 0;

    switch (this.config.key) {
      case 'categories': {
        const body = {
          categoryName: this.stringValue(values, 'categoryName'),
          description: this.nullableString(values, 'description'),
          isActive: this.booleanValue(values, 'isActive'),
        };
        return editing
          ? this.api.updateCategory(id, { ...body, categoryId: id })
          : this.api.createCategory(body);
      }
      case 'products': {
        const body = {
          productName: this.stringValue(values, 'productName'),
          description: this.nullableString(values, 'description'),
          price: this.numberValue(values, 'price'),
          stockQuantity: this.numberValue(values, 'stockQuantity'),
          categoryId: this.numberValue(values, 'categoryId'),
          isActive: this.booleanValue(values, 'isActive'),
        };
        return editing
          ? this.api.updateProduct(id, { ...body, productId: id })
          : this.api.createProduct(body);
      }
      case 'customers': {
        const body = {
          fullName: this.stringValue(values, 'fullName'),
          email: this.stringValue(values, 'email'),
          phone: this.nullableString(values, 'phone'),
          address: this.nullableString(values, 'address'),
          isActive: this.booleanValue(values, 'isActive'),
        };
        if (!editing) {
          return this.api.createCustomer(body);
        }
        const customer = this.selectedRow as Customer;
        return this.api.updateCustomer(id, {
          ...body,
          customerId: id,
          registeredAt: customer.registeredAt,
        });
      }
      case 'orders': {
        const body = {
          customerId: this.numberValue(values, 'customerId'),
          orderStatus: this.stringValue(values, 'orderStatus'),
          paymentStatus: this.stringValue(values, 'paymentStatus'),
        };
        if (!editing) {
          return this.api.createOrder(body);
        }
        const order = this.selectedRow as Order;
        return this.api.updateOrder(id, {
          ...body,
          orderId: id,
          orderDate: order.orderDate,
          totalAmount: order.totalAmount,
        });
      }
      case 'orderItems': {
        const body = {
          orderId: this.numberValue(values, 'orderId'),
          productId: this.numberValue(values, 'productId'),
          quantity: this.numberValue(values, 'quantity'),
        };
        if (!editing) {
          return this.api.createOrderItem(body);
        }
        return this.api.updateOrderItem(id, {
          ...body,
          orderItemId: id,
        });
      }
      case 'auditLogs':
        return of(undefined);
    }
  }

  private deleteRow(id: number): Observable<unknown> {
    switch (this.config.key) {
      case 'categories': return this.api.deleteCategory(id);
      case 'products': return this.api.deleteProduct(id);
      case 'customers': return this.api.deleteCustomer(id);
      case 'orders': return this.api.deleteOrder(id);
      case 'orderItems': return this.api.deleteOrderItem(id);
      case 'auditLogs': return of(undefined);
    }
  }

  private stringValue(values: Record<string, FieldValue>, key: string): string {
    const value = values[key];
    return typeof value === 'string' ? value.trim() : '';
  }

  private nullableString(values: Record<string, FieldValue>, key: string): string | null {
    return this.stringValue(values, key) || null;
  }

  private numberValue(values: Record<string, FieldValue>, key: string): number {
    const value = values[key];
    return typeof value === 'number' ? value : Number(value);
  }

  private booleanValue(values: Record<string, FieldValue>, key: string): boolean {
    return values[key] === true;
  }

  private isResourceKey(value: unknown): value is ResourceKey {
    return typeof value === 'string' &&
      Object.prototype.hasOwnProperty.call(RESOURCE_CONFIGS, value);
  }

  private clearForm(): void {
    for (const key of Object.keys(this.form.controls)) {
      this.form.removeControl(key);
    }
  }

  private getErrorMessage(error: unknown): string {
    if (error instanceof HttpErrorResponse && error.status === 0) {
      return 'Could not connect to the API. Check that the backend is running at the configured API URL.';
    }
    if (error instanceof HttpErrorResponse) {
      const message = error.error?.message;
      return typeof message === 'string'
        ? message
        : `The request failed (HTTP ${error.status}).`;
    }
    return 'The request could not be completed.';
  }
}
