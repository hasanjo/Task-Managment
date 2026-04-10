import { TestBed } from '@angular/core/testing';
import { ToastService, Toast } from './toast.service';

describe('ToastService', () => {
  let service: ToastService;

  beforeEach(() => {
    TestBed.configureTestingModule({});
    service = TestBed.inject(ToastService);
  });

  it('should be created', () => {
    expect(service).toBeTruthy();
  });

  it('should add a toast on show', () => {
    service.show('Test message', 'info', 0);
    const toasts = service.toasts();
    expect(toasts.length).toBe(1);
    expect(toasts[0].message).toBe('Test message');
    expect(toasts[0].type).toBe('info');
  });

  it('should add success toast', () => {
    service.success('Success message');
    const toasts = service.toasts();
    expect(toasts.length).toBe(1);
    expect(toasts[0].type).toBe('success');
    expect(toasts[0].message).toBe('Success message');
  });

  it('should add error toast', () => {
    service.error('Error message');
    const toasts = service.toasts();
    expect(toasts.length).toBe(1);
    expect(toasts[0].type).toBe('error');
  });

  it('should add warning toast', () => {
    service.warning('Warning message');
    const toasts = service.toasts();
    expect(toasts.length).toBe(1);
    expect(toasts[0].type).toBe('warning');
  });

  it('should add info toast', () => {
    service.info('Info message');
    const toasts = service.toasts();
    expect(toasts.length).toBe(1);
    expect(toasts[0].type).toBe('info');
  });

  it('should remove a toast', () => {
    service.show('Test', 'info', 0);
    const toast = service.toasts()[0];
    service.remove(toast);
    expect(service.toasts().length).toBe(0);
  });

  it('should clear all toasts', () => {
    service.show('Test1', 'info', 0);
    service.show('Test2', 'error', 0);
    service.clear();
    expect(service.toasts().length).toBe(0);
  });
});