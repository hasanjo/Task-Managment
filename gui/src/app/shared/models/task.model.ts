export type TaskStatus = 'Pending' | 'InProgress' | 'Completed';

export interface Task {
  id: string;
  title: string;
  description: string | null;
  status: TaskStatus;
  assignedToUserId: string;
  assignedToUserName: string;
  createdByUserId: string;
  createdByUserName: string;
  createdAt: string;
  updatedAt: string | null;
}

export interface CreateTaskRequest {
  title: string;
  description?: string | null;
  assignedToUserId: string;
  status?: TaskStatus;
}

export interface UpdateTaskRequest {
  title?: string | null;
  description?: string | null;
  status?: TaskStatus | null;
  assignedToUserId?: string | null;
}
