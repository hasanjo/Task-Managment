# Task Management System — Frontend

Angular 21 frontend for the Task Management System. Connects to a .NET backend API at `https://localhost:7281`.

## Table of Contents

- [Features](#features)
- [Tech Stack](#tech-stack)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
- [Project Structure](#project-structure)
- [API Endpoints](#api-endpoints)
- [Seed Data](#seed-data)
- [Architecture](#architecture)
- [Testing](#testing)
- [Environment Configuration](#environment-configuration)

## Features

### Authentication
- JWT-based login with role-based access control (Admin / User)
- HTTP interceptors for automatic token attachment and global error handling
- Login with return URL support (redirects to originally requested page after login)
- Session expiry handling with automatic redirect to login

### User Management (Admin only)
- Create, update, and delete users
- Assign roles (Admin / User) and set passwords
- Card-based user list with avatars and role badges
- Reactive forms with email/password validation
- Toast notifications for all operations

### Task Management
- **Admin**: Full CRUD — create, view, edit, delete all tasks
- **User**: View and update status of assigned tasks only
- Card-based task list with status badges and assignment info
- Status options: Pending, In Progress, Completed
- Toast notifications for all operations

### Dashboard
- Statistics cards (total, pending, in progress, completed)
- SVG donut chart for status distribution
- Horizontal bar chart for tasks per user
- Enhanced recent tasks table with progress bars and avatars

### UI / UX
- Responsive design for mobile and desktop
- Role-based route guards and navigation
- Signal-based state management
- Lazy-loaded routes
- Toast notifications for user feedback
- Global error handling with API message display
- Empty states for lists

### Security
- Route guards: authGuard, adminGuard, taskEditGuard
- Task edit restricted to assigned user or admin
- JWT token authentication
- 401 handling with automatic logout

## Tech Stack

| Layer | Technology |
|-------|-----------|
| Framework | Angular 21 (standalone components) |
| Styling | SCSS |
| State | Angular Signals |
| Auth | JWT Bearer Tokens |
| Charts | Pure SVG (no external library) |
| Backend API | `https://localhost:7281` |
| Notifications | ToastService (custom) |

## Prerequisites

- **Node.js 18+** — [Download](https://nodejs.org/)
- **Angular CLI** — `npm install -g @angular/cli`
- **Backend API** running on `https://localhost:7281`

## Getting Started

```bash
# Install dependencies
npm install

# Run the development server
ng serve
```

Open `http://localhost:4200` in your browser.

## Project Structure

```
src/app/
├── core/
│   ├── interceptors/
│   │   ├── auth.interceptor.ts      # JWT token attachment
│   │   └── error.interceptor.ts     # Global error handling + toast
│   ├── guards/
│   │   ├── auth.guard.ts             # Login required
│   │   ├── admin.guard.ts            # Admin role required
│   │   └── task-edit.guard.ts       # Task edit authorization
│   └── services/
│       ├── auth.service.ts           # Login/logout + signal state
│       ├── user.service.ts          # User HTTP calls
│       ├── task.service.ts          # Task HTTP calls
│       ├── user.state.ts            # Shared user signal state
│       └── task.state.ts            # Shared task signal state
├── shared/
│   ├── components/
│   │   └── toast.component.ts       # Toast notification UI
│   ├── services/
│   │   └── toast.service.ts         # Toast notification service
│   ├── utils/
│   │   └── status.utils.ts          # Status helper functions
│   └── models/
│       ├── user.model.ts
│       ├── task.model.ts
│       └── auth.model.ts
├── features/
│   ├── auth/                         # Login page
│   ├── dashboard/                    # Dashboard with charts
│   ├── users/                        # User list & form (admin)
│   └── tasks/                        # Task list & form
├── environments/
│   ├── environment.ts               # Dev API configuration
│   └── environment.prod.ts          # Prod API configuration
├── app.routes.ts                    # Lazy-loaded routes
└── app.config.ts                    # HttpClient + interceptors
```

## API Endpoints

The frontend communicates with the following backend endpoints:

| Method | Endpoint | Access | Description |
|--------|----------|--------|-------------|
| POST | `/api/Auth/login` | Public | Authenticate user |
| GET | `/api/Tasks` | Admin | List all tasks |
| GET | `/api/Tasks/my` | User | List current user's tasks |
| GET | `/api/Tasks/{id}` | Admin/User* | Get task by ID |
| POST | `/api/Tasks` | Admin | Create a task |
| PUT | `/api/Tasks/{id}` | Admin/User** | Update a task |
| DELETE | `/api/Tasks/{id}` | Admin | Delete a task |
| GET | `/api/Users` | Admin | List all users |
| GET | `/api/Users/{id}` | Admin | Get user by ID |
| POST | `/api/Users` | Admin | Create a user |
| PUT | `/api/Users/{id}` | Admin | Update a user |
| DELETE | `/api/Users/{id}` | Admin | Delete a user |

> *Users can only retrieve tasks assigned to them.
> **Users can only update the status field of their assigned tasks.

## Seed Data

The backend is seeded with:

| Role | Email | Password |
|------|-------|----------|
| Admin | admin@example.com | Admin@123 |
| User | ahmad@example.com | User@123 |

## Architecture

- **Standalone Components** — no NgModules
- **Signal-based State Management** — `TaskStateService` and `UserStateService` hold shared reactive state
- **Lazy Loading** — all feature routes loaded on demand
- **Reactive Forms** — validators for email, password, required fields
- **HTTP Interceptors**:
  - `authInterceptor` — attaches `Authorization: Bearer <token>` to all API requests
  - `errorInterceptor` — handles 401/403/404/500 errors with toast notifications
- **Route Guards**:
  - `authGuard` — must be logged in
  - `adminGuard` — Admin role required
  - `taskEditGuard` — assigned user or admin only
- **Toast Notifications** — centralized user feedback for all operations
- **Environment Configuration** — centralized API URL in `environment.ts`

## Error Handling

The app includes comprehensive error handling:

- **401 Unauthorized** — Session expiry detection, automatic logout, redirect to login
- **403 Forbidden** — Display API error message in toast
- **404 Not Found** — Display API error message in toast
- **500 Server Error** — Generic server error message
- **Network Errors** — Connection failure detection
- **API Response Messages** — Extracts `error` field from API response for user-friendly messages

## Testing

```bash
# Run all tests
ng test

# Run tests in headless mode (CI/automated)
ng test --no-watch --browsers=ChromeHeadless

# Run a specific test file
ng test --include="src/app/core/guards/auth.guard.spec.ts" --no-watch --browsers=ChromeHeadless
```

**Test Results**: 36 tests passing across 4 test files:
- `auth.service.spec.ts` — Auth service unit tests
- `toast.service.spec.ts` — Toast service unit tests
- `status.utils.spec.ts` — Status utility unit tests
- `auth.guard.spec.ts` — Auth guard unit tests

## Environment Configuration

The API base URL is centralized in environment files:

- `src/environments/environment.ts` — Development
- `src/environments/environment.prod.ts` — Production

```typescript
export const environment = {
  apiUrl: 'https://localhost:7281/api'
};
```