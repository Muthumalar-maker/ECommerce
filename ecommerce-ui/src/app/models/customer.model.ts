export interface Customer extends Record<string, unknown> {
  customerId: number;
  fullName: string;
  email: string;
  phone: string | null;
  address: string | null;
  registeredAt: string;
  isActive: boolean;
}

export type CustomerWrite = Pick<
  Customer,
  'fullName' | 'email' | 'phone' | 'address' | 'isActive'
>;
