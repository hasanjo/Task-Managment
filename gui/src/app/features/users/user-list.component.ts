import { Component, OnInit, inject, signal } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { UserStateService } from '../../core/services/user.state';
import { ToastService } from '../../shared/services/toast.service';

@Component({
  selector: 'app-user-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './user-list.html',
  styleUrl: './user-list.scss'
})
export class UserListComponent implements OnInit {
  private userState = inject(UserStateService);
  private toastService = inject(ToastService);

  users = this.userState.users;
  loading = this.userState.loading;
  errorMessage = signal('');

  ngOnInit(): void {
    this.userState.loadAll();
  }

  deleteUser(id: string): void {
    if (!confirm('Are you sure you want to delete this user?')) return;
    this.errorMessage.set('');
    this.userState.delete(id);
  }

  getRoleBadgeClass(role: string): string {
    return role === 'Admin' ? 'badge-admin' : 'badge-user';
  }
}
