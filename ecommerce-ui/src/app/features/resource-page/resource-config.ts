export type ResourceKey =
  | 'categories'
  | 'products'
  | 'customers'
  | 'orders'
  | 'orderItems'
  | 'auditLogs';

export type ResourceFieldType =
  | 'text'
  | 'email'
  | 'number'
  | 'textarea'
  | 'select'
  | 'checkbox';

export type LookupKey = 'categories' | 'customers' | 'orders' | 'products';

export interface ResourceField {
  key: string;
  label: string;
  type: ResourceFieldType;
  required?: boolean;
  maxLength?: number;
  min?: number;
  lookup?: LookupKey;
  optionId?: string;
  optionLabel?: string;
  lockOnEdit?: boolean;
  options?: ResourceOption[];
}

export interface ResourceOption {
  value: string;
  label: string;
}

export interface ResourceColumn {
  key: string;
  label: string;
}

export interface ResourceConfig {
  key: ResourceKey;
  title: string;
  singular: string;
  description: string;
  idKey: string;
  columns: ResourceColumn[];
  fields: ResourceField[];
  readOnly?: boolean;
}

export const RESOURCE_CONFIGS: Record<ResourceKey, ResourceConfig> = {
  categories: {
    key: 'categories',
    title: 'Categories',
    singular: 'Category',
    description: 'Organize your products into clear, easy-to-browse groups.',
    idKey: 'categoryId',
    columns: [
      { key: 'categoryId', label: 'ID' },
      { key: 'categoryName', label: 'Category' },
      { key: 'description', label: 'Description' },
      { key: 'isActive', label: 'Status' },
    ],
    fields: [
      { key: 'categoryName', label: 'Category name', type: 'text', required: true, maxLength: 100 },
      { key: 'description', label: 'Description', type: 'textarea', maxLength: 300 },
      { key: 'isActive', label: 'Active category', type: 'checkbox' },
    ],
  },
  products: {
    key: 'products',
    title: 'Products',
    singular: 'Product',
    description: 'Manage your catalog, pricing, and available inventory.',
    idKey: 'productId',
    columns: [
      { key: 'productId', label: 'ID' },
      { key: 'productName', label: 'Product' },
      { key: 'categoryName', label: 'Category' },
      { key: 'price', label: 'Price' },
      { key: 'stockQuantity', label: 'Stock' },
      { key: 'isActive', label: 'Status' },
    ],
    fields: [
      { key: 'productName', label: 'Product name', type: 'text', required: true, maxLength: 150 },
      { key: 'description', label: 'Description', type: 'textarea', maxLength: 500 },
      { key: 'price', label: 'Price', type: 'number', required: true, min: 0.01 },
      { key: 'stockQuantity', label: 'Stock quantity', type: 'number', required: true, min: 0 },
      { key: 'categoryId', label: 'Category', type: 'select', required: true, lookup: 'categories', optionId: 'categoryId', optionLabel: 'categoryName' },
      { key: 'isActive', label: 'Active product', type: 'checkbox' },
    ],
  },
  customers: {
    key: 'customers',
    title: 'Customers',
    singular: 'Customer',
    description: 'Customer profiles and account contact information.',
    idKey: 'customerId',
    columns: [
      { key: 'customerId', label: 'ID' },
      { key: 'fullName', label: 'Customer' },
      { key: 'email', label: 'Email' },
      { key: 'phone', label: 'Phone' },
      { key: 'registeredAt', label: 'Registered' },
      { key: 'isActive', label: 'Status' },
    ],
    fields: [
      { key: 'fullName', label: 'Full name', type: 'text', required: true, maxLength: 100 },
      { key: 'email', label: 'Email address', type: 'email', required: true, maxLength: 255 },
      { key: 'phone', label: 'Phone', type: 'text', maxLength: 20 },
      { key: 'address', label: 'Address', type: 'textarea', maxLength: 300 },
      { key: 'isActive', label: 'Active customer', type: 'checkbox' },
    ],
  },
  orders: {
    key: 'orders',
    title: 'Orders',
    singular: 'Order',
    description: 'Review purchases, payment status, and order progress.',
    idKey: 'orderId',
    columns: [
      { key: 'orderId', label: 'Order' },
      { key: 'customerName', label: 'Customer' },
      { key: 'orderDate', label: 'Order date' },
      { key: 'totalAmount', label: 'Total' },
      { key: 'orderStatus', label: 'Order status' },
      { key: 'paymentStatus', label: 'Payment' },
    ],
    fields: [
      { key: 'customerId', label: 'Customer', type: 'select', required: true, lookup: 'customers', optionId: 'customerId', optionLabel: 'fullName' },
      {
        key: 'orderStatus',
        label: 'Order status',
        type: 'select',
        required: true,
        options: [
          { value: 'Placed', label: 'Placed' },
          { value: 'Completed', label: 'Completed' },
          { value: 'Cancelled', label: 'Cancelled' },
        ],
      },
      {
        key: 'paymentStatus',
        label: 'Payment status',
        type: 'select',
        required: true,
        options: [
          { value: 'Pending', label: 'Pending' },
          { value: 'Paid', label: 'Paid' },
          { value: 'Failed', label: 'Failed' },
          { value: 'Refunded', label: 'Refunded' },
        ],
      },
    ],
  },
  orderItems: {
    key: 'orderItems',
    title: 'Order Items',
    singular: 'Order item',
    description: 'Line items connect placed orders to products and quantities.',
    idKey: 'orderItemId',
    columns: [
      { key: 'orderItemId', label: 'ID' },
      { key: 'orderId', label: 'Order' },
      { key: 'productName', label: 'Product' },
      { key: 'quantity', label: 'Quantity' },
      { key: 'unitPrice', label: 'Unit price' },
      { key: 'subtotal', label: 'Subtotal' },
    ],
    fields: [
      { key: 'orderId', label: 'Order', type: 'select', required: true, lookup: 'orders', optionId: 'orderId', optionLabel: 'orderId', lockOnEdit: true },
      { key: 'productId', label: 'Product', type: 'select', required: true, lookup: 'products', optionId: 'productId', optionLabel: 'productName', lockOnEdit: true },
      { key: 'quantity', label: 'Quantity', type: 'number', required: true, min: 1 },
    ],
  },
  auditLogs: {
    key: 'auditLogs',
    title: 'Audit Logs',
    singular: 'Audit log',
    description: 'Read-only history of recorded changes in the system.',
    idKey: 'auditId',
    readOnly: true,
    columns: [
      { key: 'auditId', label: 'ID' },
      { key: 'action', label: 'Action' },
      { key: 'entityName', label: 'Entity' },
      { key: 'entityId', label: 'Entity ID' },
      { key: 'createdAt', label: 'Date' },
      { key: 'details', label: 'Details' },
    ],
    fields: [],
  },
};
