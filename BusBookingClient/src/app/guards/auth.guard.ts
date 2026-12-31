import { inject } from '@angular/core';
import { CanActivateFn, Router } from '@angular/router';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isAuthenticated() && authService.hasValidToken()) {
    return true;
  }

  return router.createUrlTree(['/login'], {
    queryParams: {
      returnUrl: state.url,
      reason: 'auth_required',
    },
  });
};

export const adminGuard: CanActivateFn = (_route, state) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated() || !authService.hasValidToken()) {
    return router.createUrlTree(['/login'], {
      queryParams: {
        returnUrl: state.url,
        reason: 'auth_required',
      },
    });
  }

  if (authService.isAdmin()) {
    return true;
  }

  return router.createUrlTree(['/'], {
    queryParams: { access: 'denied' },
  });
};

export const guestGuard: CanActivateFn = () => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (!authService.isAuthenticated() || !authService.hasValidToken()) {
    return true;
  }

  return router.createUrlTree([authService.isAdmin() ? '/admin' : '/trips']);
};
