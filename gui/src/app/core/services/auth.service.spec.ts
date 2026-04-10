import { TestBed } from '@angular/core/testing';
import { AuthService } from './auth.service';

describe('AuthService', () => {
  let service: AuthService;

  beforeEach(() => {
    TestBed.configureTestingModule({
      providers: [AuthService]
    });
    service = TestBed.inject(AuthService);
    localStorage.clear();
  });

  afterEach(() => {
    localStorage.clear();
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  describe('isLoggedIn', () => {
    it('should return false initially', () => {
      expect(service.isLoggedIn()).toBe(false);
    });

    it('should return false when no token in localStorage', () => {
      expect(service.isLoggedIn()).toBe(false);
    });
  });

  describe('isAdmin', () => {
    it('should return false when no user', () => {
      expect(service.isAdmin()).toBe(false);
    });

    it('should return false when user role is User', () => {
      service['currentUserSignal'].set({ id: '1', name: 'Test', email: 'test@test.com', role: 'User' });
      expect(service.isAdmin()).toBe(false);
    });

    it('should return true when user role is Admin', () => {
      service['currentUserSignal'].set({ id: '1', name: 'Test', email: 'test@test.com', role: 'Admin' });
      expect(service.isAdmin()).toBe(true);
    });
  });

  describe('currentUser', () => {
    it('should return null when no user stored', () => {
      expect(service.currentUser()).toBeNull();
    });

    it('should return user from signal', () => {
      const user = { id: '1', name: 'Test User', email: 'test@test.com', role: 'Admin' };
      service['currentUserSignal'].set(user);
      expect(service.currentUser()).toEqual(user);
    });
  });

  describe('getToken', () => {
    it('should return null when no token', () => {
      expect(service.getToken()).toBeNull();
    });

    it('should return token from localStorage', () => {
      localStorage.setItem('task_mgmt_token', 'test-token');
      expect(service.getToken()).toBe('test-token');
    });
  });

  describe('logout', () => {
    it('should clear localStorage', () => {
      localStorage.setItem('task_mgmt_token', 'test-token');
      localStorage.setItem('task_mgmt_user', JSON.stringify({ id: '1', name: 'Test' }));
      
      service.logout();
      
      expect(localStorage.getItem('task_mgmt_token')).toBeNull();
      expect(localStorage.getItem('task_mgmt_user')).toBeNull();
    });

    it('should set currentUser to null after logout', () => {
      service['currentUserSignal'].set({ id: '1', name: 'Test', email: 'test@test.com', role: 'Admin' });
      
      service.logout();
      
      expect(service.currentUser()).toBeNull();
      expect(service.isLoggedIn()).toBe(false);
    });
  });
});