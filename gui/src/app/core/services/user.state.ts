import { Injectable, signal, inject } from '@angular/core';
import { User, CreateUserRequest, UpdateUserRequest } from '../../shared/models/user.model';
import { UserService } from './user.service';
import { ToastService } from '../../shared/services/toast.service';

@Injectable({ providedIn: 'root' })
export class UserStateService {
  private userService = inject(UserService);
  private toastService = inject(ToastService);

  private usersSignal = signal<User[]>([]);
  private loadingSignal = signal(false);
  private errorSignal = signal('');

  readonly users = this.usersSignal.asReadonly();
  readonly loading = this.loadingSignal.asReadonly();
  readonly error = this.errorSignal.asReadonly();

  loadAll(): void {
    this.loadingSignal.set(true);
    this.errorSignal.set('');

    this.userService.getAll().subscribe({
      next: (users) => {
        this.usersSignal.set(users);
        this.loadingSignal.set(false);
      },
      error: (err) => {
        this.errorSignal.set('Failed to load users.');
        this.loadingSignal.set(false);
        console.error('User load error:', err);
      }
    });
  }

  create(user: CreateUserRequest, onSuccess: () => void): void {
    this.userService.create(user).subscribe({
      next: () => {
        this.loadAll();
        onSuccess();
      },
      error: (err) => console.error('User create error:', err)
    });
  }

  update(id: string, user: UpdateUserRequest, onSuccess: () => void): void {
    this.userService.update(id, user).subscribe({
      next: () => {
        this.loadAll();
        onSuccess();
      },
      error: (err) => console.error('User update error:', err)
    });
  }

  delete(id: string): void {
    this.userService.delete(id).subscribe({
      next: () => {
        this.loadAll();
        this.toastService.success('User deleted successfully.');
      },
      error: () => {
        this.errorSignal.set('Failed to delete user.');
      }
    });
  }
}
