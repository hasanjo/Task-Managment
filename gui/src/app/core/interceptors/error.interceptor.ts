import { HttpInterceptorFn, HttpErrorResponse } from '@angular/common/http';
import { inject } from '@angular/core';
import { catchError, throwError } from 'rxjs';
import { Router } from '@angular/router';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../../shared/services/toast.service';

export const errorInterceptor: HttpInterceptorFn = (req, next) => {
  const router = inject(Router);
  const toastService = inject(ToastService);
  const authService = inject(AuthService);

  return next(req).pipe(
    catchError((error: HttpErrorResponse) => {
      const apiMessage = error.error?.error || error.error?.message;
      let message = apiMessage || 'An unexpected error occurred.';

      if (error.status === 0) {
        message = 'Unable to connect to server. Please check your connection.';
      } else if (error.status === 401) {
        message = 'Your session has expired. Please log in again.';
        authService.logout();
        router.navigate(['/login']);
        return throwError(() => error);
      } else if (error.status === 403) {
        message = apiMessage || 'You do not have permission to perform this action.';
      } else if (error.status === 404) {
        message = apiMessage || 'The requested resource was not found.';
      } else if (error.status >= 500) {
        message = 'Server error. Please try again later.';
      }

      toastService.error(message);
      return throwError(() => error);
    })
  );
};