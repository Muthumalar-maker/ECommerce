export interface Product extends Record<string, unknown> {
  productId: number;
  productName: string;
  description: string | null;
  price: number;
  stockQuantity: number;
  categoryId: number;
  categoryName: string | null;
  isActive: boolean;
}

export type ProductWrite = Pick<
  Product,
  | 'productName'
  | 'description'
  | 'price'
  | 'stockQuantity'
  | 'categoryId'
  | 'isActive'
>;
