import { HttpErrorResponse, HttpInterceptorFn } from '@angular/common/http';
import { inject } from '@angular/core';
import { Router } from '@angular/router';
import { catchError, throwError } from 'rxjs';
import { API_BASE_URL } from '../config/api.config';
import { AuthService } from '../services/auth.service';

export const authInterceptor: HttpInterceptorFn = (req, next) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  const isApiRequest = req.url.startsWith(API_BASE_URL);
  const token = authService.token();

  const authReq =
    isApiRequest && token && authService.hasValidToken()
      ? req.clone({ setHeaders: { Authorization: `Bearer ${token}` } })
      : req;

  return next(authReq).pipe(
    catchError((error: HttpErrorResponse) => {
      const isAuthEndpoint = req.url.includes('/auth/login') || req.url.includes('/auth/register');
      if (error.status === 401 && isApiRequest && !isAuthEndpoint && authService.isAuthenticated()) {
        authService.logout();
        router.navigate(['/login'], {
          queryParams: { returnUrl: router.url, sessionExpired: 'true' },
        });
      }
      return throwError(() => error);
    })
  );
};
