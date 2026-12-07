export interface OrderItem extends Record<string, unknown> {
  orderItemId: number;
  orderId: number;
  productId: number;
  productName: string | null;
  quantity: number;
  unitPrice: number;
  subtotal: number | null;
}

export type OrderItemWrite = Pick<
  OrderItem,
  'orderId' | 'productId' | 'quantity'
>;
