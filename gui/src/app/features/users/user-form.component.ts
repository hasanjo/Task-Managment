import { Component, OnInit, DestroyRef, inject, signal } from '@angular/core';
import { takeUntilDestroyed } from '@angular/core/rxjs-interop';
import { CommonModule } from '@angular/common';
import { ReactiveFormsModule, FormBuilder, FormGroup, Validators } from '@angular/forms';
import { Router, ActivatedRoute } from '@angular/router';
import { UserService } from '../../core/services/user.service';
import { ToastService } from '../../shared/services/toast.service';
import { UpdateUserRequest } from '../../shared/models/user.model';

@Component({
  selector: 'app-user-form',
  standalone: true,
  imports: [CommonModule, ReactiveFormsModule],
  templateUrl: './user-form.html',
  styleUrl: './user-form.scss'
})
export class UserFormComponent implements OnInit {
  private fb = inject(FormBuilder);
  private userService = inject(UserService);
  private destroyRef = inject(DestroyRef);
  private toastService = inject(ToastService);
  router = inject(Router);
  private route = inject(ActivatedRoute);

  form!: FormGroup;
  isEditMode = false;
  userId: string | null = null;
  loading = signal(false);
  errorMessage = signal('');

  ngOnInit(): void {
    const id = this.route.snapshot.paramMap.get('id');
    if (id) {
      this.isEditMode = true;
      this.userId = id;
      this.initForm(true);
      this.loadUser();
    } else {
      this.initForm(false);
    }
  }

  private initForm(editMode: boolean): void {
    this.form = this.fb.group({
      name: ['', [Validators.required, Validators.minLength(2)]],
      email: ['', [Validators.required, Validators.email]],
      password: editMode ? [''] : ['', [Validators.required, Validators.minLength(6)]],
      role: ['User']
    });
  }

  private loadUser(): void {
    this.userService.getById(this.userId!).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
      next: (user) => {
        this.form.patchValue({
          name: user.name,
          email: user.email,
          role: user.role
        });
      },
      error: () => this.toastService.error('Failed to load user.')
    });
  }

  onSubmit(): void {
    if (this.form.invalid) {
      this.form.markAllAsTouched();
      return;
    }

    this.loading.set(true);
    this.errorMessage.set('');

    if (this.isEditMode) {
      const { name, email, role, password } = this.form.value;
      const payload: UpdateUserRequest = { name, email, role };
      if (password) payload.password = password;
      this.userService.update(this.userId!, payload).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => {
          this.toastService.success('User updated successfully.');
          this.router.navigate(['/users']);
        },
        error: (err) => {
          this.errorMessage.set(err.error?.message || 'An error occurred.');
          this.loading.set(false);
        }
      });
    } else {
      this.userService.create(this.form.value).pipe(takeUntilDestroyed(this.destroyRef)).subscribe({
        next: () => {
          this.toastService.success('User created successfully.');
          this.router.navigate(['/users']);
        },
        error: (err) => {
          this.errorMessage.set(err.error?.message || 'An error occurred.');
          this.loading.set(false);
        }
      });
    }
  }
}
