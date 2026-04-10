import { Component, OnInit, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { TaskService } from '../../core/services/task.service';
import { UserService } from '../../core/services/user.service';
import { AuthService } from '../../core/services/auth.service';
import { User } from '../../shared/models/user.model';
import { TaskStatus } from '../../shared/models/task.model';
import { ToastService } from '../../shared/services/toast.service';

@Component({
  selector: 'app-task-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './task-form.html',
  styleUrl: './task-form.scss'
})
export class TaskFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private taskService = inject(TaskService);
  private userService = inject(UserService);
  private authService = inject(AuthService);
  private destroyRef = inject(DestroyRef);
  private toastService = inject(ToastService);
  router = inject(Router);
  private route = inject(ActivatedRoute);

  form!: FormGroup;
  isEditMode = false;
  isUserMode = false;
  taskId: string | null = null;
  users = signal<User[]>([]);
  loading = signal(false);
  errorMessage = signal('');
  isAdmin = this.authService.isAdmin;

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.taskId = id;
      this.isUserMode = !this.isAdmin();
    }
    this.initForm();
    this.loadUsers();
  }

  private initForm(): void {
    this.form = this.fb.group({
      title: ['', [Validators.required, Validators.minLength(3)]],
      description: [''],
      status: ['Pending' as TaskStatus],
      assignedToUserId: ['', [Validators.required]]
    });

    if (this.isUserMode) {
      this.form.get('title')?.disable();
      this.form.get('description')?.disable();
      this.form.get('assignedToUserId')?.disable();
    }
  }

  private loadUsers(): void {
    if (this.isAdmin()) {
      this.userService.getAll().pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (users) => this.users.set(users)
      });
    }

    if (this.isEditMode) {
      this.taskService.getById(this.taskId!).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: (task) => {
          this.form.patchValue({
            title: task.title,
            description: task.description || '',
            status: task.status,
            assignedToUserId: task.assignedToUserId
          });
        },
        error: () => this.toastService.error('Failed to load task.')
      });
    }
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');
    const value = this.form.getRawValue();

    if (this.isEditMode) {
      this.taskService.update(this.taskId!, value).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => {
          this.toastService.success('Task updated successfully.');
          this.router.navigate(['/tasks']);
        },
        error: (err) => {
          this.errorMessage.set(err.error?.message || 'Failed to update task.');
          this.loading.set(false);
        }
      });
    } else {
      this.taskService.create(value).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => {
          this.toastService.success('Task created successfully.');
          this.router.navigate(['/tasks']);
        },
        error: (err) => {
          this.errorMessage.set(err.error?.message || 'Failed to create task.');
          this.loading.set(false);
        }
      });
    }
  }
}
