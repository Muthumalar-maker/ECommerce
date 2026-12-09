
import { HttpClient, HttpParams } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

import { API_BASE_URL } from '../../core/api/api-base-url';
import {
  ProductPagedResponse,
  ProductSearchRequest,
} from '../../models/product/product.model';

@Injectable({
  providedIn: 'root',
})
export class ProductService {
  private readonly http = inject(HttpClient);
  private readonly apiUrl = `${API_BASE_URL}/Products`;

  searchProducts(
    request: ProductSearchRequest,
  ): Observable<ProductPagedResponse> {
    let params = new HttpParams()
      .set('sortBy', request.sortBy)
      .set('sortOrder', request.sortOrder)
      .set('pageNumber', request.pageNumber)
      .set('pageSize', request.pageSize);

    if (request.keyword?.trim()) {
      params = params.set('keyword', request.keyword.trim());
    }

    if (request.categoryId) {
      params = params.set('categoryId', request.categoryId);
    }

    if (request.minPrice !== undefined) {
      params = params.set('minPrice', request.minPrice);
    }

    if (request.maxPrice !== undefined) {
      params = params.set('maxPrice', request.maxPrice);
    }

    return this.http.get<ProductPagedResponse>(
      `${this.apiUrl}/search`,
      { params },
    );
  }

  getProductById(id: number): Observable<unknown> {
    return this.http.get(`${this.apiUrl}/${id}`);
  }
}
