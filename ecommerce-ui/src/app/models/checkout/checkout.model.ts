
export interface CheckoutRequest {
  paymentMethod: string;
}

export interface CheckoutResponse {
  message: string;
  data: {
    orderId: number;
    customerId: number;
    orderDate: string;
    totalAmount: number;
    orderStatus: string;
    paymentStatus: string;
    paymentId: number;
    paymentMethod: string;
    transactionReference: string;
  };
}
