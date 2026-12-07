export interface Category extends Record<string, unknown> {
  categoryId: number;
  categoryName: string;
  description: string | null;
  isActive: boolean;
}

export type CategoryWrite = Pick<
  Category,
  'categoryName' | 'description' | 'isActive'
>;
