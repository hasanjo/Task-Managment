import { Injectable, signal } from '@angular/core';
import { ChangeDetectorRef } from '@angular/core';

export type ToastType = 'success' | 'error' | 'info' | 'warning';

export interface Toast {
  message: string;
  type: ToastType;
  duration: number;
}

@Injectable({ providedIn: 'root' })
export class ToastService {
  private toastsSignal = signal<Toast[]>([]);
  readonly toasts = this.toastsSignal.asReadonly();
  cdr: ChangeDetectorRef | null = null;

  show(message: string, type: ToastType = 'info', duration: number = 4000): void {
    const toast: Toast = { message, type, duration };
    this.toastsSignal.update(toasts => [...toasts, toast]);
    this.cdr?.detectChanges();

    if (duration > 0) {
      setTimeout(() => {
        this.remove(toast);
        this.cdr?.detectChanges();
      }, duration);
    }
  }

  success(message: string, duration?: number): void {
    this.show(message, 'success', duration);
  }

  error(message: string, duration?: number): void {
    this.show(message, 'error', duration);
  }

  warning(message: string, duration?: number): void {
    this.show(message, 'warning', duration);
  }

  info(message: string, duration?: number): void {
    this.show(message, 'info', duration);
  }

  remove(toast: Toast): void {
    this.toastsSignal.update(toasts => toasts.filter(t => t !== toast));
  }

  clear(): void {
    this.toastsSignal.set([]);
  }
}