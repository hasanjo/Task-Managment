import { Component, OnInit, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { TaskStateService } from '../../core/services/task.state';
import { AuthService } from '../../core/services/auth.service';
import { getStatusClass } from '../../shared/utils/status.utils';

@Component({
  selector: 'app-task-list',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './task-list.html',
  styleUrl: './task-list.scss'
})
export class TaskListComponent implements OnInit {
  private taskState = inject(TaskStateService);
  private authService = inject(AuthService);

  tasks = this.taskState.tasks;
  loading = this.taskState.loading;
  error = this.taskState.error;
  isAdmin = this.authService.isAdmin;

  ngOnInit(): void {
    this.taskState.loadAll();
  }

  deleteTask(id: string): void {
    if (!confirm('Are you sure you want to delete this task?')) return;
    this.taskState.delete(id);
  }

  getStatusClass = getStatusClass;
}
