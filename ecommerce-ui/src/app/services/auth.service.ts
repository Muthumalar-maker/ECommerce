
import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable, tap } from 'rxjs';

import { API_BASE_URL } from '../core/api/api-base-url';
import {
  AuthResponse,
  LoginRequest,
  RegisterRequest,
} from '../models/auth/auth.model';
import { TokenService } from './token.service';

@Injectable({
  providedIn: 'root',
})
export class AuthService {
  private readonly http = inject(HttpClient);
  private readonly tokenService = inject(TokenService);
  private readonly baseUrl = `${API_BASE_URL}/Auth`;

  register(request: RegisterRequest): Observable<AuthResponse> {
    return this.http.post<AuthResponse>(
      `${this.baseUrl}/register`,
      request,
    );
  }

  login(request: LoginRequest): Observable<AuthResponse> {
    return this.http
      .post<AuthResponse>(`${this.baseUrl}/login`, request)
      .pipe(
        tap((response) => {
          this.tokenService.setToken(response.data.token);
          localStorage.setItem(
            'ecommerce_user',
            JSON.stringify({
              userId: response.data.userId,
              email: response.data.email,
              role: response.data.role,
            }),
          );
        }),
      );
  }

  logout(): void {
    this.tokenService.removeToken();
    localStorage.removeItem('ecommerce_user');
  }

  getCurrentUser(): {
    userId: number;
    email: string;
    role: string;
  } | null {
    const user = localStorage.getItem('ecommerce_user');

    return user ? JSON.parse(user) : null;
  }

  getUserRole(): string | null {
    return this.getCurrentUser()?.role ?? null;
  }

  isLoggedIn(): boolean {
    return this.tokenService.hasToken();
  }

  isAdmin(): boolean {
    return this.getUserRole() === 'Admin';
  }
}
