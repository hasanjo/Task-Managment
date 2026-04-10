import { TaskStatus } from '../models/task.model';

export function getStatusClass(status: string): string {
  switch (status) {
    case 'Pending': return 'status-pending';
    case 'InProgress': return 'status-in-progress';
    case 'Completed': return 'status-completed';
    default: return '';
  }
}

export function getStatusColor(status: string): string {
  switch (status) {
    case 'Pending': return '#f59e0b';
    case 'InProgress': return '#3b82f6';
    case 'Completed': return '#10b981';
    default: return '#d1d5db';
  }
}

export function getProgressWidth(status: TaskStatus): number {
  switch (status) {
    case 'Pending': return 15;
    case 'InProgress': return 55;
    case 'Completed': return 100;
    default: return 0;
  }
}

export function getProgressColor(status: string): string {
  return getStatusColor(status);
}