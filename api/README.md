# Task Management System API

A .NET 10 REST API for managing tasks and users with role-based access control, built with Clean Architecture.

## Tech Stack

- **.NET 10** (ASP.NET Core Web API)
- **Entity Framework Core** (In-Memory Database)
- **JWT Bearer Authentication**
- **Scalar** (Swagger/OpenAPI UI)
- **Serilog** (Structured Logging)
- **xUnit** + **Moq** (Testing)

## Architecture

```
src/
├── API/                      # Web API host (Controllers, Middleware, Program.cs)
├── API.Application/          # DTOs, Interfaces, Services
├── API.Domain/               # Entities, Enums, Base classes
└── API.Infrastructure/       # EF Core, Repositories, JWT, Seed Data
tests/
└── API.Tests/                # Unit tests
```

**Layers follow Clean Architecture** — dependencies point inward only:
- `API` → `Application`, `Infrastructure`
- `Infrastructure` → `Application`, `Domain`
- `Application` → `Domain`
- `Domain` → nothing

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## How to Run

```bash
# Clone the repository
git clone https://github.com/hasanjo/Task-Managment
cd api

# Restore dependencies
dotnet restore

# Build the solution
dotnet build

# Run the API
dotnet run --project src/API
```

The API starts at `http://localhost:5079` or `https://localhost:7281` (check console output for the exact port).

### Swagger UI

Navigate to `http://localhost:5079/scalar/v1` for interactive API documentation.

## Seeded Data

The database is automatically seeded on startup:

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
# Run all unit tests
dotnet test

# Run with verbose output
dotnet test --verbosity detailed
```

24 tests cover:
- **Service layer**: GetAll, Create, Update (role checks), Delete, GetById (authorization)
- **Controller/Integration layer**: CRUD operations with in-memory database

## Quick Test with cURL

```bash
# Login as Admin
curl -X POST http://localhost:5079/api/auth/login \
  -H "Content-Type: application/json" \
  -d '{"email":"admin@example.com","password":"Admin@123"}'

# Use the token from login response
TOKEN="<your-token-here>"

# List all tasks (Admin)
curl http://localhost:5079/api/tasks -H "Authorization: Bearer $TOKEN"

# Create a task (Admin)
curl -X POST http://localhost:5079/api/tasks \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"title":"New Task","description":"Description","assignedToUserId":"<user-id>"}'

# Update task status (User - own task only)
curl -X PUT http://localhost:5079/api/tasks/<task-id> \
  -H "Authorization: Bearer $TOKEN" \
  -H "Content-Type: application/json" \
  -d '{"status":"Completed"}'
```

## Design Patterns

- **Clean Architecture** — 4-layer separation with inward dependencies
- **Repository Pattern** — `IUserRepository`, `ITaskRepository` abstract data access
- **Unit of Work Pattern** — `IUnitOfWork` manages transactional saves
- **Dependency Injection** — all services registered via interfaces
- **Result/DTO Pattern** — entities never exposed directly to API consumers
