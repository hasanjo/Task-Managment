import { Injectable, signal, inject } from '@angular/core';
import { Task, CreateTaskRequest, UpdateTaskRequest } from '../../shared/models/task.model';
import { TaskService } from './task.service';
import { AuthService } from './auth.service';
import { ToastService } from '../../shared/services/toast.service';

@Injectable({ providedIn: 'root' })
export class TaskStateService {
  private taskService = inject(TaskService);
  private authService = inject(AuthService);
  private toastService = inject(ToastService);

  private tasksSignal = signal<Task[]>([]);
  private loadingSignal = signal(false);
  private errorSignal = signal('');

  readonly tasks = this.tasksSignal.asReadonly();
  readonly loading = this.loadingSignal.asReadonly();
  readonly error = this.errorSignal.asReadonly();

  loadAll(): void {
    this.loadingSignal.set(true);
    this.errorSignal.set('');

    const req = this.authService.isAdmin()
      ? this.taskService.getAll()
      : this.taskService.getMyTasks();

    req.subscribe({
      next: (tasks) => {
        this.tasksSignal.set(tasks);
        this.loadingSignal.set(false);
      },
      error: (err) => {
        this.errorSignal.set('Failed to load tasks.');
        this.loadingSignal.set(false);
        console.error('Task load error:', err);
      }
    });
  }

  create(task: CreateTaskRequest, onSuccess: () => void): void {
    this.taskService.create(task).subscribe({
      next: () => this.loadAll(),
      error: (err) => console.error('Task create error:', err)
    });
    onSuccess();
  }

  update(id: string, task: UpdateTaskRequest, onSuccess: () => void): void {
    this.taskService.update(id, task).subscribe({
      next: () => {
        this.loadAll();
        onSuccess();
      },
      error: (err) => console.error('Task update error:', err)
    });
  }

  delete(id: string): void {
    this.taskService.delete(id).subscribe({
      next: () => {
        this.loadAll();
        this.toastService.success('Task deleted successfully.');
      },
      error: () => {
        this.errorSignal.set('Failed to delete task.');
      }
    });
  }
}
