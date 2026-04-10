# Task Management System

A full-stack Task Management System with a .NET 10 REST API backend and Angular 21 frontend, featuring role-based access control.

## Tech Stack

| Layer | Technology |
|-------|-----------|
| **Backend** | .NET 10, ASP.NET Core Web API, EF Core (In-Memory), JWT Auth |
| **Frontend** | Angular 21, TypeScript, SCSS |
| **API Docs** | Scalar (Swagger/OpenAPI) |
| **Logging** | Serilog (Console + File) |
| **Testing** | xUnit + Moq (API), Jasmine + Karma (GUI) |

## Project Structure

```
├── api/                     # .NET 10 REST API (Clean Architecture)
│   ├── src/
│   │   ├── API/             # Controllers, Middleware, Program.cs
│   │   ├── API.Application/ # DTOs, Interfaces, Services
│   │   ├── API.Domain/      # Entities, Enums, Base classes
│   │   └── API.Infrastructure/ # EF Core, Repositories, JWT, Seed Data
│   └── tests/
│       └── API.Tests/       # Unit tests (24 tests)
│
└── gui/                     # Angular 21 Frontend
    └── src/
        └── app/
            ├── core/        # Auth guards, interceptors, services
            └── features/    # Auth, Dashboard, Users, Tasks
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- [Node.js](https://nodejs.org/) (v18+)
- [Angular CLI](https://angular.dev/cli) (`npm install -g @angular/cli`)

## How to Run

### Backend (API)

```bash
cd api

# Restore and build
dotnet restore
dotnet build

# Run the API
dotnet run --project src/API
```

The API starts at `http://localhost:5079` or `https://localhost:7281`.

Swagger UI: `http://localhost:5079/scalar/v1`

### Frontend (GUI)

```bash
cd gui

# Install dependencies
npm install

# Run the development server
ng serve
```

The app starts at `http://localhost:4200`.

## Seeded Data

The database is automatically seeded on API startup:

| User | Email | Password | Role |
|------|-------|----------|------|
| Hasan | admin@example.com | Admin@123 | Admin |
| Ahmad Hassan | ahmad@example.com | User@123 | User |
| Sara Ali | sara@example.com | User@123 | User |
| Omar Khalid | omar@example.com | User@123 | User |

15 tasks are seeded with varying statuses (Completed, InProgress, Pending, Cancelled) distributed across all users.

## API Endpoints

### Authentication
| Method | Endpoint | Auth | Description |
|--------|----------|------|-------------|
| POST | `/api/auth/login` | No | Login and get JWT token |

### Users
| Method | Endpoint | Auth | Role | Description |
|--------|----------|------|------|-------------|
| GET | `/api/users` | Yes | Admin | List all users |
| GET | `/api/users/{id}` | Yes | Any | Get user by ID |
| POST | `/api/users` | Yes | Admin | Create a user |
| PUT | `/api/users/{id}` | Yes | Admin | Update user details |
| DELETE | `/api/users/{id}` | Yes | Admin | Delete a user |

### Tasks
| Method | Endpoint | Auth | Role | Description |
|--------|----------|------|------|-------------|
| GET | `/api/tasks` | Yes | Admin | List all tasks |
| GET | `/api/tasks/my` | Yes | Any | List current user's assigned tasks |
| GET | `/api/tasks/{id}` | Yes | Any* | Get task by ID (Users: own tasks only) |
| POST | `/api/tasks` | Yes | Admin | Create a task |
| PUT | `/api/tasks/{id}` | Yes | Any* | Update task (Users: status only, own tasks) |
| DELETE | `/api/tasks/{id}` | Yes | Admin | Delete a task |

## How to Test

```bash
# API tests
cd api
dotnet test

# GUI tests
cd gui
ng test
```

## Design Patterns

- **Clean Architecture** — 4-layer separation with inward dependencies
- **Repository Pattern** — `IUserRepository`, `ITaskRepository` abstract data access
- **Unit of Work Pattern** — `IUnitOfWork` manages transactional saves
- **Dependency Injection** — all services registered via interfaces
- **Result/DTO Pattern** — entities never exposed directly to API consumers
- **Route Guards** — `authGuard`, `adminGuard`, `taskEditGuard` for frontend access control
