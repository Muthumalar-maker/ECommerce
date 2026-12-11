export interface Inventory {
  inventoryId: number;
  productId: number;
  productName: string;
  availableStock: number;
  reorderLevel: number;
  lastUpdated: string;
  isLowStock: boolean;
  isOutOfStock: boolean;
}

export interface InventoryUpdate {
  availableStock: number;
}
