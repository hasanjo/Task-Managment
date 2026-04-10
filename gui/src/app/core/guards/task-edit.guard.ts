import { CanActivateFn, Router } from '@angular/router';
import { inject } from '@angular/core';
import { HttpBackend, HttpClient, HttpHeaders } from '@angular/common/http';
import { map, catchError, of } from 'rxjs';
import { AuthService } from '../services/auth.service';
import { ToastService } from '../../shared/services/toast.service';
import { environment } from '../../../environments/environment';

export const taskEditGuard: CanActivateFn = (route, state) => {
  const authService = inject(AuthService);
  const httpBackend = inject(HttpBackend);
  const router = inject(Router);
  const toastService = inject(ToastService);
  const token = authService.getToken();
  const http = new HttpClient(httpBackend);

  const taskId = route.paramMap.get('id');
  if (!taskId) {
    router.navigate(['/tasks']);
    return false;
  }

  const headers = token ? new HttpHeaders({ Authorization: `Bearer ${token}` }) : undefined;

  return http.get<any>(`${environment.apiUrl}/Tasks/${taskId}`, { headers }).pipe(
    map(task => {
      if (authService.isAdmin()) {
        return true;
      }
      const currentUser = authService.currentUser();
      if (!currentUser) {
        router.navigate(['/login']);
        return false;
      }
      if (task.assignedToUserId === currentUser.id) {
        return true;
      }
      router.navigate(['/tasks']);
      return false;
    }),
    catchError((error) => {
      const errorMessage = error.error?.error || error.error?.message || 'An error occurred';
      
      if (error.status === 401) {
        toastService.error('Your session has expired. Please log in again.');
        authService.logout();
        router.navigate(['/login']);
      } else {
        toastService.error(errorMessage);
        router.navigate(['/dashboard']);
      }
      return of(false);
    })
  );
};