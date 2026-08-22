[README.md](https://github.com/user-attachments/files/31333290/README.md)
# Task-Sales-Management-System (EMS)

A full-stack Task-Sales-Management-System demonstrating Clean Architecture, ASP.NET Core Web API, EF Core, JWT authentication, and a React (or Blazor WebAssembly) frontend.

![.NET](https://img.shields.io/badge/.NET-8.0-512BD4?logo=dotnet&logoColor=white)
![EF Core](https://img.shields.io/badge/EF%20Core-8.0-512BD4)
![React](https://img.shields.io/badge/React-18-61DAFB?logo=react&logoColor=black)
![Blazor](https://img.shields.io/badge/Blazor-WebAssembly-512BD4?logo=blazor&logoColor=white)
![SQL Server](https://img.shields.io/badge/SQL%20Server-CC2927?logo=microsoftsqlserver&logoColor=white)
![Docker](https://img.shields.io/badge/Docker-Ready-2496ED?logo=docker&logoColor=white)
![License](https://img.shields.io/badge/License-Not%20Specified-lightgrey)

---

## Table of Contents

1. [Overview](#overview)
2. [Key Features](#key-features)
3. [Technology Stack](#technology-stack)
4. [Architecture](#architecture)
5. [Project Structure](#project-structure)
6. [Database Design](#database-design)
7. [Authentication & Authorization](#authentication--authorization)
8. [API Endpoints](#api-endpoints)
9. [HTTP Status Codes](#http-status-codes)
10. [Getting Started](#getting-started)
11. [Backend Setup](#backend-setup)
12. [Database & Migrations](#database--migrations)
13. [Configuration](#configuration)
14. [Running with Docker](#running-with-docker)
15. [Testing](#testing)
16. [Logging & Error Handling](#logging--error-handling)
17. [Architecture Patterns Used](#architecture-patterns-used)
18. [Development Rules / Best Practices](#development-rules--best-practices)
19. [CI/CD & Deployment](#cicd--deployment)
20. [Learning / Architecture Reference](#learning--architecture-reference)
21. [Future Improvements](#future-improvements)
22. [Contributing](#contributing)
23. [License](#license)

---

## Overview

The Task-Sales-Management-System (EMS) is a complete full-stack reference application. It is built to demonstrate how a production-style system can be organized across all layers of a modern web application — from the database schema up to the user interface.

The application covers:

- **Backend:** ASP.NET Core Web API (C#) organized using Clean Architecture
- **Data access:** Entity Framework Core with SQL Server
- **Authentication:** JWT-based authentication with role-based authorization
- **Frontend:** React (JavaScript/TypeScript) with Axios, or an alternative Blazor Serverclient
- **Infrastructure:** Serilog logging, Docker containerization, and GitHub Actions CI/CD, with deployment options for Azure App Service or IIS

The core domain modeled by the project is employee and department management, including salary history tracking, employee skills, and leave requests, with e-commerce patterns also documented as an extension scenario.

---

## Key Features

- Employee CRUD (create, read, update, soft delete)
- Department management
- Employee search, filtering, and sorting
- Pagination of employee lists
- Salary history tracking
- Employee skills (many-to-many relationship)
- User registration, login, and logout
- JWT access tokens and refresh tokens
- Role-based authorization (e.g., Admin, HRManager, Manager, Employee)
- Soft deletion (via `IsDeleted` flag and global query filters)
- Request validation with FluentValidation
- Structured logging with Serilog
- API documentation via Swagger
- Database schema versioning via EF Core migrations
- Transaction handling for multi-entity operations (e.g., salary promotion + salary history)

> Only features documented in the project's theory notes are listed here.

---

## Technology Stack

| Layer | Technology | Purpose |
|---|---|---|
| Backend Framework | ASP.NET Core Web API (C#) | HTTP API, routing, middleware pipeline |
| ORM | Entity Framework Core | Database access, migrations, LINQ queries |
| Database | SQL Server | Relational data persistence |
| Authentication | JWT (JSON Web Tokens) | Stateless authentication and claims |
| Identity | ASP.NET Core Identity | User store, password hashing, roles |
| Object Mapping | AutoMapper / Mapster | Entity ↔ DTO mapping |
| Validation | FluentValidation | Request/DTO validation rules |
| Logging | Serilog | Structured, sinks-based logging (console, file) |
| API Documentation | Swashbuckle (Swagger) | Interactive API docs and testing UI |
| Frontend (Option A) | React + TypeScript/JavaScript + Axios | SPA frontend, HTTP client |
| Frontend (Option B) | Blazor Server(C#) + HttpClient | Alternative C# frontend |
| Server State (React) | TanStack React Query | Server state caching/fetching |
| Client State (React) | Zustand | Auth/UI state management |
| Containerization | Docker | Consistent build/runtime environments |
| CI/CD | GitHub Actions | Automated build, test, and deployment pipelines |
| Hosting | Azure App Service / IIS | Production hosting options |

---

## Architecture

The backend follows **Clean Architecture** (Robert C. Martin). Business rules live at the center of the application and have no dependency on frameworks, databases, or UI technologies. Outer layers (infrastructure, presentation) depend inward on the core — never the other way around.

**Dependency Rule:** dependencies always point **inward**. The Domain layer has no dependencies at all; the Application layer depends only on Domain; Infrastructure depends on Application; the API (presentation) layer depends on both Infrastructure and Application.

```mermaid
flowchart TD
    FE["Frontend (React / Blazor)"] --> API["API / Controllers"]
    API --> APP["Application / Use Cases"]
    APP --> DOM["Domain (Entities, Interfaces)"]
    INFRA["Infrastructure (EF Core, Repositories)"] --> APP
    API --> INFRA

    style DOM fill:#4f46e5,color:#fff
    style APP fill:#6366f1,color:#fff
    style INFRA fill:#818cf8,color:#000
    style API fill:#a5b4fc,color:#000
    style FE fill:#c7d2fe,color:#000
```

**Layer responsibilities:**

| Layer | Depends On | Responsibility |
|---|---|---|
| Domain | Nothing | Entities, enums, domain exceptions, repository/UoW interfaces |
| Application | Domain | DTOs, services (use cases), validators, mapping profiles |
| Infrastructure | Application | `DbContext`, EF Core configurations, repository implementations, Unit of Work |
| API | Infrastructure, Application | Controllers, middleware, `Program.cs`, service wiring |

An alternative, simpler **N-Tier architecture** (Presentation → Business Logic → Data Access → Database) is also documented as a starting point for smaller applications, with the recommendation to migrate to Clean Architecture as complexity grows.

---

## Project Structure

```
EmployeeManagement.sln
│
├── src/
│   ├── EmployeeManagement.Domain/          # Entities, Interfaces, Enums, Exceptions
│   │   ├── Entities/
│   │   ├── Interfaces/
│   │   ├── Enums/
│   │   └── Exceptions/
│   │
│   ├── EmployeeManagement.Application/     # DTOs, Services, Validators, Mappings
│   │   ├── DTOs/
│   │   ├── Services/
│   │   ├── Validators/
│   │   ├── Mappings/
│   │   └── Common/
│   │
│   ├── EmployeeManagement.Infrastructure/  # DbContext, Repositories, Migrations
│   │   ├── Data/
│   │   ├── Repositories/
│   │   ├── Migrations/
│   │   └── DependencyInjection.cs
│   │
│   └── EmployeeManagement.API/             # Controllers, Middleware, Program.cs
│       ├── Controllers/
│       ├── Middleware/
│       ├── Extensions/
│       ├── Program.cs
│       └── appsettings.json
│
├── frontend/
│   ├── react-app/                          # React frontend
│   └── blazor-app/                         # Optional Blazor Serverfrontend
│
└── tests/
    ├── EmployeeManagement.UnitTests/
    ├── EmployeeManagement.IntegrationTests/
    └── EmployeeManagement.E2ETests/
```

**Project responsibilities:**

| Project | Responsibility |
|---|---|
| `EmployeeManagement.Domain` | Core business entities (`Employee`, `Department`, etc.), enums, domain exceptions, and abstraction interfaces (`IRepository`, `IUnitOfWork`). No external dependencies. |
| `EmployeeManagement.Application` | Application/business logic: DTOs, service interfaces and implementations, FluentValidation validators, AutoMapper profiles. |
| `EmployeeManagement.Infrastructure` | EF Core `DbContext`, entity configurations, repository and Unit of Work implementations, migrations. |
| `EmployeeManagement.API` | ASP.NET Core Web API host: controllers, middleware, JWT/CORS/Swagger configuration, `Program.cs` composition root. |
| `frontend/react-app` | React + TypeScript SPA client using Axios, React Query, and Zustand. |
| `frontend/blazor-app` | Optional Blazor Serverclient using `HttpClient` and a custom `AuthenticationStateProvider`. |
| `tests/` | Unit, integration, and end-to-end test projects. |

---

## Database Design

Core entities and relationships documented in the project notes:

- **Department → Employees**: one-to-many (`Department.Employees`)
- **Employee → SalaryHistory**: one-to-many, tracks salary change history
- **Employee → LeaveRequest**: one-to-many, tracks leave requests
- **Employee ↔ Skill**: many-to-many via the `EmployeeSkill` junction entity (composite key)
- **ApplicationUser → EmployeeProfile**: one-to-one (Identity user linked to an employee profile)
- **Employee → Employee (Manager hierarchy)**: self-referencing relationship (one manager, many direct reports)

```mermaid
erDiagram
    DEPARTMENT ||--o{ EMPLOYEE : "has"
    EMPLOYEE ||--o{ SALARYHISTORY : "has"
    EMPLOYEE ||--o{ LEAVEREQUEST : "submits"
    EMPLOYEE ||--o{ EMPLOYEESKILL : "has"
    SKILL ||--o{ EMPLOYEESKILL : "assigned to"
    APPLICATIONUSER ||--|| EMPLOYEE : "linked to"
    EMPLOYEE ||--o{ EMPLOYEE : "manages"

    DEPARTMENT {
        int Id PK
        string Name
        string Location
        decimal Budget
        bool IsDeleted
    }
    EMPLOYEE {
        int Id PK
        string FirstName
        string LastName
        string Email
        decimal Salary
        int Status
        int DepartmentId FK
        bool IsDeleted
    }
    SALARYHISTORY {
        int Id PK
        int EmployeeId FK
        decimal OldSalary
        decimal NewSalary
        string Reason
        datetime EffectiveDate
    }
    LEAVEREQUEST {
        int Id PK
        int EmployeeId FK
        int LeaveType
        date StartDate
        date EndDate
        int Status
    }
    SKILL {
        int Id PK
        string Name
    }
    EMPLOYEESKILL {
        int EmployeeId FK
        int SkillId FK
    }
    APPLICATIONUSER {
        string Id PK
        string Email
        string RefreshToken
    }
```

Entity relationships are configured using EF Core's Fluent API (`IEntityTypeConfiguration<T>`), with soft delete implemented via a global query filter (`IsDeleted`).

---

## Authentication & Authorization

Authentication is implemented using **JWT (JSON Web Tokens)**:

- On login, the server validates credentials and issues a **short-lived access token** plus a **refresh token**.
- The access token payload includes claims such as `sub`, `email`, `name`, `roles`, `iat`, `exp`, `iss`, and `aud`.
- The client sends the access token on each request via the `Authorization: Bearer {token}` header.
- The server validates the token signature and claims on each request — no database lookup is required for standard requests.
- When the access token expires, the client uses the refresh token to obtain a new access token.
- Refresh tokens are stored server-side (per user) to allow revocation.

**Authorization** is role-based, using ASP.NET Core's `[Authorize]` attribute:

- `[Authorize]` — requires any authenticated user
- `[Authorize(Roles = "Admin")]` — restricts to specific roles
- `[Authorize(Roles = "Admin,HRManager")]` — allows any of the listed roles
- Policy-based authorization is also supported (e.g., a `CanManageEmployees` policy requiring the `Admin` or `HRManager` role)

Documented roles: `Admin`, `HRManager`, `Manager`, `Employee`.

```mermaid
sequenceDiagram
    participant Client
    participant API as AuthController
    participant DB as Database

    Client->>API: POST /api/auth/login (email, password)
    API->>DB: Validate credentials
    DB-->>API: User + roles
    API->>API: Generate access token + refresh token
    API->>DB: Store refresh token
    API-->>Client: 200 OK (accessToken, refreshToken)

    Client->>API: GET /api/employees (Authorization: Bearer accessToken)
    API->>API: Validate JWT signature & claims
    API-->>Client: 200 OK (data)

    Client->>API: POST /api/auth/refresh (refreshToken)
    API->>DB: Validate stored refresh token
    API-->>Client: 200 OK (new accessToken)
```

---

## API Endpoints

### Auth

| Method | Endpoint | Purpose | Auth Requirement |
|---|---|---|---|
| POST | `/api/auth/login` | Log in and receive JWT tokens | Anonymous |
| POST | `/api/auth/register` | Create a new account | Anonymous |
| POST | `/api/auth/refresh` | Refresh an access token | Anonymous |
| POST | `/api/auth/logout` | Invalidate the refresh token | Authenticated |
| GET | `/api/auth/me` | Get the current authenticated user | Authenticated |

### Employees

| Method | Endpoint | Purpose | Auth Requirement |
|---|---|---|---|
| GET | `/api/employees` | List employees (pagination, search, sort, filter) | Authenticated |
| GET | `/api/employees/{id}` | Get employee detail | Authenticated |
| POST | `/api/employees` | Create a new employee | Admin, HRManager |
| PUT | `/api/employees/{id}` | Update an employee | Admin, HRManager |
| DELETE | `/api/employees/{id}` | Soft delete an employee | Admin |
| GET | `/api/employees/{id}/salary-history` | Get an employee's salary change history | Authenticated |
| POST | `/api/employees/{id}/promote` | Promote an employee with a salary change (transactional) | Admin |
| POST | `/api/employees/{id}/upload-photo` | Upload a profile image | Authenticated |

### Departments

| Method | Endpoint | Purpose | Auth Requirement |
|---|---|---|---|
| GET | `/api/departments` | List all departments | Authenticated |
| GET | `/api/departments/{id}` | Get a department and its employees | Authenticated |
| POST | `/api/departments` | Create a department | Admin |
| PUT | `/api/departments/{id}` | Update a department | Admin |
| DELETE | `/api/departments/{id}` | Delete a department | Admin |

### Leave Requests

| Method | Endpoint | Purpose | Auth Requirement |
|---|---|---|---|
| GET | `/api/leaves` | List leave requests (filtered by role) | Authenticated |
| POST | `/api/leaves` | Submit a leave request | Authenticated |
| PUT | `/api/leaves/{id}/approve` | Approve a leave request | Manager and above |
| PUT | `/api/leaves/{id}/reject` | Reject a leave request | Manager and above |
| GET | `/api/leaves/my-requests` | Get the current user's leave requests | Authenticated |

### Dashboard

| Method | Endpoint | Purpose | Auth Requirement |
|---|---|---|---|
| GET | `/api/dashboard/stats` | Get summary counts and averages | Authenticated |

> Endpoints listed reflect what is documented in the project's theory notes. No endpoints beyond these are implied.

---

## HTTP Status Codes

| Code | Meaning | Typical Use |
|---|---|---|
| 200 | OK | Successful GET/PUT |
| 201 | Created | Successful POST (includes `Location` header) |
| 204 | No Content | Successful DELETE or PUT with no response body |
| 400 | Bad Request | Invalid input / validation failure |
| 401 | Unauthorized | Missing or invalid authentication token |
| 403 | Forbidden | Authenticated but lacking permission |
| 404 | Not Found | Resource does not exist |
| 409 | Conflict | Duplicate resource (e.g., email already exists) |
| 422 | Unprocessable Entity | Semantically invalid request |
| 500 | Internal Server Error | Unhandled server error |

---

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/) (or the SDK version matching the solution)
- SQL Server (local or remote instance) — e.g., LocalDB, SQL Server Express, or a full instance
- Node.js and npm (for the React frontend)
- Docker (optional, for containerized runs)
- EF Core CLI tools: `dotnet tool install --global dotnet-ef`

### 1. Clone the repository

```bash
git clone https://github.com/<your-username>/<your-repo>.git
cd <your-repo>
```

> Replace `<your-username>/<your-repo>` with your actual repository path.

### 2. Restore backend dependencies

```bash
dotnet restore
```

### 3. Configure the connection string

Set your SQL Server connection string in `appsettings.json`, `appsettings.Development.json`, or via user secrets (recommended for local development):

```bash
dotnet user-secrets init --project src/EmployeeManagement.API
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "<YOUR_SQL_SERVER_CONNECTION_STRING>" --project src/EmployeeManagement.API
```

### 4. Configure JWT settings

```bash
dotnet user-secrets set "Jwt:Key" "<YOUR_JWT_SIGNING_KEY_MIN_32_CHARS>" --project src/EmployeeManagement.API
dotnet user-secrets set "Jwt:Issuer" "EmployeeManagement.API" --project src/EmployeeManagement.API
dotnet user-secrets set "Jwt:Audience" "EmployeeManagement.Client" --project src/EmployeeManagement.API
```

> Never commit real secrets. Use user secrets locally and environment variables / a secrets manager in production. See [Configuration](#configuration).

### 5. Apply EF Core migrations

```bash
dotnet ef database update \
    --project src/EmployeeManagement.Infrastructure \
    --startup-project src/EmployeeManagement.API
```

### 6. Run the backend

```bash
dotnet run --project src/EmployeeManagement.API
```

The API will be available at the URL shown in the console output (Swagger UI available in the Development environment).

### 7. Run the frontend (React)

```bash
cd frontend/react-app
npm install
npm run dev
```

Configure the API base URL in `frontend/react-app/.env.development`:

```
VITE_API_URL=<YOUR_LOCAL_API_URL>/api
```

### 7 (alternative). Run the frontend (Blazor WebAssembly)

```bash
cd frontend/blazor-app
dotnet run
```

Configure the API base URL in `wwwroot/appsettings.json`:

```json
{
  "ApiBaseUrl": "<YOUR_LOCAL_API_URL>/api/"
}
```

---

## Backend Setup

Commands for creating the solution and projects from scratch:

```bash
dotnet new sln -n EmployeeManagement
dotnet new webapi -n EmployeeManagement.API
dotnet new classlib -n EmployeeManagement.Domain
dotnet new classlib -n EmployeeManagement.Application
dotnet new classlib -n EmployeeManagement.Infrastructure

dotnet sln add src/EmployeeManagement.API
dotnet sln add src/EmployeeManagement.Domain
dotnet sln add src/EmployeeManagement.Application
dotnet sln add src/EmployeeManagement.Infrastructure

dotnet add src/EmployeeManagement.Application reference src/EmployeeManagement.Domain
dotnet add src/EmployeeManagement.Infrastructure reference src/EmployeeManagement.Application
dotnet add src/EmployeeManagement.API reference src/EmployeeManagement.Infrastructure
dotnet add src/EmployeeManagement.API reference src/EmployeeManagement.Application
```

Key NuGet packages:

```bash
# API project
dotnet add src/EmployeeManagement.API package Microsoft.AspNetCore.Authentication.JwtBearer
dotnet add src/EmployeeManagement.API package Serilog.AspNetCore
dotnet add src/EmployeeManagement.API package Swashbuckle.AspNetCore

# Infrastructure
dotnet add src/EmployeeManagement.Infrastructure package Microsoft.EntityFrameworkCore.SqlServer
dotnet add src/EmployeeManagement.Infrastructure package Microsoft.EntityFrameworkCore.Tools
dotnet add src/EmployeeManagement.Infrastructure package Microsoft.AspNetCore.Identity.EntityFrameworkCore

# Application
dotnet add src/EmployeeManagement.Application package AutoMapper.Extensions.Microsoft.DependencyInjection
dotnet add src/EmployeeManagement.Application package FluentValidation.AspNetCore
dotnet add src/EmployeeManagement.Application package Microsoft.AspNetCore.Http.Abstractions
```

---

## Database & Migrations

```bash
# Create a migration
dotnet ef migrations add InitialCreate \
    --project src/EmployeeManagement.Infrastructure \
    --startup-project src/EmployeeManagement.API

# Apply migrations
dotnet ef database update \
    --project src/EmployeeManagement.Infrastructure \
    --startup-project src/EmployeeManagement.API

# Remove the last migration (only if not yet applied)
dotnet ef migrations remove

# Generate an idempotent SQL script (for production deployment)
dotnet ef migrations script \
    --idempotent \
    --output migrations.sql

# List all migrations
dotnet ef migrations list
```

---

## Configuration

Configuration is managed through `appsettings.json`, environment-specific override files (`appsettings.Development.json`, `appsettings.Production.json`), environment variables, and user secrets, in the following priority order (highest to lowest):

1. Command-line arguments
2. Environment variables (`__` represents nested keys, e.g., `Jwt__Key`)
3. `appsettings.{Environment}.json`
4. `appsettings.json`
5. Default values in code

### Key configuration sections

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "<YOUR_SQL_SERVER_CONNECTION_STRING>"
  },
  "Jwt": {
    "Key": "<YOUR_JWT_SIGNING_KEY_MIN_32_CHARS>",
    "Issuer": "EmployeeManagement.API",
    "Audience": "EmployeeManagement.Client",
    "ExpiryMinutes": 60,
    "RefreshTokenExpiryDays": 7
  },
  "Frontend": {
    "Url": "<YOUR_FRONTEND_URL>"
  },
  "Serilog": {
    "MinimumLevel": {
      "Default": "Information",
      "Override": {
        "Microsoft": "Warning",
        "System": "Warning"
      }
    }
  }
}
```

> **Security requirement:** Do **not** commit real connection strings, JWT signing keys, or any credentials to source control. Use `dotnet user-secrets` for local development and environment variables or a secrets manager (e.g., Azure Key Vault) in staging/production. Placeholder values (`<...>`) above must be replaced per environment and kept out of version control.

---

## Running with Docker

The project notes describe multi-stage Dockerfiles for both the API and the React frontend, along with a `docker-compose.yml` that runs the API, frontend, and SQL Server together.

**API Dockerfile** — multi-stage build using the .NET SDK image to build/publish, and the ASP.NET runtime image to run.

**Frontend Dockerfile** — builds the React app with Node, then serves the static build with nginx (including SPA fallback routing).

**docker-compose** — orchestrates three services: `api`, `frontend`, and `db` (SQL Server), with a health check on the database so the API waits for it to be ready.

```bash
docker compose build
docker compose up -d
docker compose down
docker compose logs -f api
```

> Do not hardcode secrets (e.g., `Jwt__Key`, `ConnectionStrings__DefaultConnection`) directly in `docker-compose.yml` for real deployments — use an environment file or a secrets manager instead.

---

## Testing

The solution includes three test projects, following the standard testing pyramid (unit tests as the majority, fewer integration tests, fewest end-to-end tests):

| Project | Purpose |
|---|---|
| `EmployeeManagement.UnitTests` | Tests individual units (e.g., services) in isolation using mocked dependencies (`IUnitOfWork`, `IMapper`, etc.) |
| `EmployeeManagement.IntegrationTests` | Tests the API using `WebApplicationFactory`, typically against an in-memory database |
| `EmployeeManagement.E2ETests` | End-to-end tests exercising the full application flow |

```bash
dotnet test
```

> Specific test coverage numbers and full test case lists are not documented in the source material and are therefore not claimed here.

---

## Logging & Error Handling

**Logging** is implemented with **Serilog**, configured early in `Program.cs`:

- Sinks: console and rolling file (`logs/app-.log`), with optional Seq integration for structured log viewing
- Enrichers: log context, environment name, thread ID
- Structured logging pattern: `_logger.LogInformation("User {UserId} logged in", userId)` (not string interpolation)
- Request logging via `UseSerilogRequestLogging()`
- Sensitive data (passwords, tokens) is never logged

**Error handling** is centralized through a custom `ExceptionHandlingMiddleware` (or the built-in `IExceptionHandler` / `ProblemDetails` approach), registered first in the middleware pipeline:

- Domain exceptions (`NotFoundException`, `ConflictException`, `ForbiddenException`, `ValidationException`) are mapped to appropriate HTTP status codes
- Unhandled exceptions return a `500` with a generic message — no stack traces are exposed to clients
- Every error response includes a `traceId` for correlation with logs

---

## Architecture Patterns Used

- **Clean Architecture** — business rules isolated in the Domain layer; dependencies point inward only.
- **Repository Pattern** — abstracts EF Core data access behind `IRepository<T>` and entity-specific interfaces (e.g., `IEmployeeRepository`), enabling swappable data sources and easier testing.
- **Unit of Work** — coordinates multiple repository operations within a single transaction (`IUnitOfWork`), ensuring `SaveChangesAsync` is called from one place.
- **Dependency Injection** — interfaces defined in Domain/Application, implementations registered in Infrastructure/API via extension methods (`AddApplicationServices`, `AddInfrastructureServices`).
- **CQRS** — mentioned in the source notes as an architectural overview/option for the Application layer; not documented in implementation detail here.

---

## Development Rules / Best Practices

- Keep controllers **thin** — delegate business logic to services.
- Keep the **Domain** layer free of EF Core or any framework-specific code.
- Follow the **Dependency Rule** strictly — dependencies always point inward.
- Register `DbContext`, repositories, and `IUnitOfWork` with **Scoped** lifetime — never Singleton.
- Use `AsNoTracking()` for read-only queries.
- Never call `SaveChanges()` inside a repository — only the Unit of Work should save.
- Use transactions (`BeginTransactionAsync` / `CommitTransactionAsync` / `RollbackTransactionAsync`) for multi-entity operations.
- Keep JWT secrets and connection strings out of source control — use user secrets or environment variables.
- Middleware order matters: Exception Handling → HTTPS Redirection → CORS → Authentication → Authorization → Controllers.
- `UseAuthentication()` must be called before `UseAuthorization()`.
- Avoid an anemic domain model — entities should not be pure property bags with no behavior.

---

## CI/CD & Deployment

**CI/CD** is implemented with **GitHub Actions**, with a documented pipeline that:

- Builds and tests the backend (`dotnet restore`, `dotnet build`, `dotnet test`)
- Lints, type-checks, tests, and builds the frontend (`npm ci`, `npm run lint`, `npm test`, `npm run build`)
- Builds and pushes Docker images (API and frontend) on merges to `main`
- Deploys to a staging environment, then to production (behind a manual approval gate) via `azure/webapps-deploy`

**Deployment targets** described in the source material:

| Target | Notes |
|---|---|
| **Azure App Service** | Deploy via VS Publish Wizard, Azure CLI, or GitHub Actions; app settings configured with `__` for nested keys |
| **IIS** | Requires the .NET Hosting Bundle, an app pool set to "No Managed Code", and a generated `web.config` |
| **Docker** | Multi-stage builds for API and frontend; orchestrated with `docker-compose` |

Branching strategy documented: `main` (production), `develop` (staging), and short-lived `feature/*` branches, with pull requests required and CI checks enforced before merging.

---

## Learning / Architecture Reference

This repository is also intended as a **learning and architecture reference project**. It walks through a complete full-stack system — from database schema design, through Clean Architecture layering, JWT security, and structured logging, to containerization and CI/CD — using a realistic Task-Sales-Management-System as the running example. The accompanying notes also describe how the same patterns extend to an e-commerce domain (products, orders, carts, payments).

---

## Future Improvements

The following are reasonable extensions of the documented project and are **not** currently implemented:

- File upload storage integration (e.g., blob storage) for profile images
- Background job processing for email notifications (on hire/promotion)
- Report export to Excel/PDF
- Full-text or Elasticsearch-based search
- CQRS implementation details beyond the architectural overview
- Additional e-commerce modules (products, cart, orders, payments) as a separate/extended module

---

## Contributing

1. Fork the repository
2. Create a feature branch: `git checkout -b feature/your-feature-name`
3. Make your changes, following the [Development Rules / Best Practices](#development-rules--best-practices) above
4. Ensure the solution builds and existing tests pass: `dotnet build` / `dotnet test`
5. Commit your changes with a clear message
6. Push your branch and open a Pull Request against `develop` (or `main`, per repository convention)
7. Ensure CI checks pass and address any review feedback

---

## License

License: Not specified.
