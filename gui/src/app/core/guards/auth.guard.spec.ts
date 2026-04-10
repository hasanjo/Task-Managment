import { TestBed } from '@angular/core/testing';
import { Router, ActivatedRouteSnapshot } from '@angular/router';
import { authGuard } from './auth.guard';
import { AuthService } from '../services/auth.service';

describe('authGuard', () => {
  let router: Router;

  beforeEach(() => {
    localStorage.setItem('task_mgmt_token', 'test-token');
    localStorage.setItem('task_mgmt_user', JSON.stringify({ id: '1', name: 'Test', email: 'test@test.com', role: 'User' }));
  });

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [
        AuthService,
        { provide: Router, useValue: { navigate: () => {} } }
      ]
    });

    router = TestBed.inject(Router);
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should allow access when user is logged in', () => {
    const mockRoute = { url: [] } as unknown as ActivatedRouteSnapshot;
    
    const result = TestBed.runInInjectionContext(() => authGuard(mockRoute, {} as any));
    
    expect(result).toBe(true);
  });

  it('should redirect to login when user is not logged in', () => {
    const navigateSpy = spyOn(router, 'navigate');
    localStorage.clear();
    
    const mockRoute = { url: [] } as unknown as ActivatedRouteSnapshot;
    
    const result = TestBed.runInInjectionContext(() => authGuard(mockRoute, {} as any));
    
    expect(result).toBe(false);
    expect(navigateSpy).toHaveBeenCalledWith(['/login']);
  });
});