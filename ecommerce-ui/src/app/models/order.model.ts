export interface Order extends Record<string, unknown> {
  orderId: number;
  customerId: number;
  customerName: string | null;
  orderDate: string;
  totalAmount: number;
  orderStatus: string;
  paymentStatus: string;
}

export type OrderWrite = Pick<
  Order,
  'customerId' | 'orderStatus' | 'paymentStatus'
>;
