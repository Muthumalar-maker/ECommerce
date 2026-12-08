
import { HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';

import { TokenService } from '../../services/token.service';

export const authInterceptor: HttpInterceptorFn = (request, next) => {
  const tokenService = inject(TokenService);
  const token = tokenService.getToken();

  // Do not attach an existing token to login or registration requests.
  const isAuthRequest =
    request.url.includes('/Auth/login') ||
    request.url.includes('/Auth/register');

  if (!token || isAuthRequest) {
    return next(request);
  }

  const authRequest = request.clone({
    setHeaders: {
      Authorization: `Bearer ${token}`,
    },
  });

  return next(authRequest);
};
