import { Routes } from '@angular/router';
import { authGuard } from './core/guards/auth.guard';
import { adminGuard } from './core/guards/role.guard';
import { taskEditGuard } from './core/guards/task-edit.guard';

export const routes: Routes = [
  { path: '', redirectTo: '/login', pathMatch: 'full' },
  {
    path: 'login',
    loadComponent: () => import('./features/auth/login.component').then(m => m.LoginComponent)
  },
  {
    path: 'dashboard',
    loadComponent: () => import('./features/dashboard/dashboard.component').then(m => m.DashboardComponent),
    canActivate: [authGuard],
    runGuardsAndResolvers: 'always'
  },
  {
    path: 'users',
    loadComponent: () => import('./features/users/user-list.component').then(m => m.UserListComponent),
    canActivate: [authGuard, adminGuard],
    runGuardsAndResolvers: 'always'
  },
  {
    path: 'users/new',
    loadComponent: () => import('./features/users/user-form.component').then(m => m.UserFormComponent),
    canActivate: [authGuard, adminGuard]
  },
  {
    path: 'users/:id/edit',
    loadComponent: () => import('./features/users/user-form.component').then(m => m.UserFormComponent),
    canActivate: [authGuard, adminGuard]
  },
  {
    path: 'tasks',
    loadComponent: () => import('./features/tasks/task-list.component').then(m => m.TaskListComponent),
    canActivate: [authGuard],
    runGuardsAndResolvers: 'always'
  },
  {
    path: 'tasks/new',
    loadComponent: () => import('./features/tasks/task-form.component').then(m => m.TaskFormComponent),
    canActivate: [authGuard, adminGuard]
  },
  {
    path: 'tasks/:id/edit',
    loadComponent: () => import('./features/tasks/task-form.component').then(m => m.TaskFormComponent),
    canActivate: [authGuard, taskEditGuard]
  },
  { path: '**', redirectTo: '/login' }
];
