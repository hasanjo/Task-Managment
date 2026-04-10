import { Component, OnInit, computed, inject } from '@angular/core';
import { CommonModule } from '@angular/common';
import { RouterLink } from '@angular/router';
import { AuthService } from '../../core/services/auth.service';
import { TaskStateService } from '../../core/services/task.state';
import { UserStateService } from '../../core/services/user.state';
import { getStatusClass, getStatusColor, getProgressWidth } from '../../shared/utils/status.utils';

interface StatusSlice {
  label: string;
  count: number;
  color: string;
  percent: number;
}

interface WorkloadItem {
  name: string;
  count: number;
  percent: number;
}

@Component({
  selector: 'app-dashboard',
  standalone: true,
  imports: [CommonModule, RouterLink],
  templateUrl: './dashboard.html',
  styleUrl: './dashboard.scss'
})
export class DashboardComponent implements OnInit {
  private authService = inject(AuthService);
  private taskState = inject(TaskStateService);
  private userState = inject(UserStateService);

  currentUser = this.authService.currentUser;
  isAdmin = this.authService.isAdmin;

  tasks = this.taskState.tasks;
  users = this.userState.users;
  loading = this.taskState.loading;

  // Chart data
  readonly CIRCUMFERENCE = 2 * Math.PI * 54; // radius=54

  statusChartData = computed<StatusSlice[]>(() => {
    const tasks = this.tasks();
    const total = tasks.length || 1;
    return [
      { label: 'Pending', count: tasks.filter(t => t.status === 'Pending').length, color: '#f59e0b', percent: 0 },
      { label: 'In Progress', count: tasks.filter(t => t.status === 'InProgress').length, color: '#3b82f6', percent: 0 },
      { label: 'Completed', count: tasks.filter(t => t.status === 'Completed').length, color: '#10b981', percent: 0 },
    ].map(s => ({ ...s, percent: Math.round((s.count / total) * 100) }));
  });

  completionRate = computed(() => {
    const tasks = this.tasks();
    if (tasks.length === 0) return 0;
    return Math.round((tasks.filter(t => t.status === 'Completed').length / tasks.length) * 100);
  });

  userWorkload = computed<WorkloadItem[]>(() => {
    const tasks = this.tasks();
    const map = new Map<string, number>();
    tasks.forEach(t => {
      const name = t.assignedToUserName || 'Unassigned';
      map.set(name, (map.get(name) || 0) + 1);
    });
    const max = Math.max(...Array.from(map.values()), 1);
    return Array.from(map.entries())
      .map(([name, count]) => ({ name, count, percent: Math.round((count / max) * 100) }))
      .sort((a, b) => b.count - a.count);
  });

  donutOffset = computed(() => {
    const data = this.statusChartData();
    const total = data.reduce((s, d) => s + d.count, 0) || 1;
    let offset = 0;
    return data.map(d => {
      const segment = (d.count / total) * this.CIRCUMFERENCE;
      const entry = { offset, segment };
      offset += segment;
      return entry;
    });
  });

  ngOnInit(): void {
    this.taskState.loadAll();
    if (this.isAdmin()) {
      this.userState.loadAll();
    }
  }

  getStatusClass = getStatusClass;
  getProgressWidth = getProgressWidth;
  getProgressColor = getStatusColor;
}
