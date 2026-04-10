import { CanActivateFn, Router, ActivatedRouteSnapshot } from '@angular/router';
import { inject } from '@angular/core';
import { AuthService } from '../services/auth.service';

export const authGuard: CanActivateFn = (route: ActivatedRouteSnapshot) => {
  const authService = inject(AuthService);
  const router = inject(Router);

  if (authService.isLoggedIn()) {
    return true;
  }

  const returnUrl = route.url.join('/');
  if (returnUrl) {
    sessionStorage.setItem('returnUrl', returnUrl);
  }

  router.navigate(['/login']);
  return false;
};
