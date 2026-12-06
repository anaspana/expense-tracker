# Expense Tracker

A REST API for tracking personal expenses and monthly budgets, built with **C# and ASP.NET Core** following **Clean Architecture** principles.

> **Status:** work in progress. See the [roadmap](#roadmap) for what is done and what is planned.

## Features

Implemented:

- CRUD for categories and expenses with strict per-user data ownership (other users' data is reported as `404`)
- Expenses can only be assigned to the current user's own categories
- Consistent error format (RFC 7807 `ProblemDetails`) via a global exception handler
- Input validation with proper `400` responses

Planned:

- User registration and login with JWT authentication (access and refresh tokens)
- Filtering by date range and category, with pagination
- Monthly report with totals per category (aggregation done in SQL)
- Monthly budget limits per category

## Tech Stack

| Area | Technology |
|---|---|
| Language / Framework | C#, ASP.NET Core Web API (.NET 10 LTS) |
| Data access | Entity Framework Core 10 (code-first migrations) |
| Database | PostgreSQL 17 (Docker) |
| Authentication | JWT (planned) |
| Testing | xUnit, Testcontainers (planned) |
| API docs | Swagger / OpenAPI (planned) |
| DevOps | Docker, Docker Compose, GitHub Actions, Azure App Service (planned) |

## Architecture

The solution is split into four projects. Dependencies point **inwards only**:

```
Api ──────────────┐
                  ▼
Infrastructure ──► Application ──► Domain
```

| Project | Responsibility |
|---|---|
| `ExpenseTracker.Domain` | Entities and business rules. References no other project. |
| `ExpenseTracker.Application` | Use cases, services, DTOs and interfaces (e.g. repositories). |
| `ExpenseTracker.Infrastructure` | EF Core `DbContext`, migrations, repository implementations. |
| `ExpenseTracker.Api` | Controllers, middleware, DI composition root, configuration. |

Keeping `Domain` free of framework dependencies makes business logic easy to unit test, and lets infrastructure details (such as the database) be swapped without touching it.

A request flows through: `Controller` → `Service` → `Repository` → `DbContext` → PostgreSQL. Services throw domain exceptions (`NotFoundException`, `ConflictException`, `BadRequestException`) and a global exception handler maps them to HTTP status codes.

## Getting Started

### Prerequisites

- [.NET SDK 10](https://dotnet.microsoft.com/download)
- [Git](https://git-scm.com/)
- [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### Setup

1. **Clone the repository**

   ```bash
   git clone https://github.com/anaspana/expense-tracker.git
   cd expense-tracker
   ```

2. **Configure and start the database.** Copy `.env.example` to `.env`, set a value for `POSTGRES_PASSWORD`, then:

   ```bash
   docker compose up -d
   ```

   PostgreSQL is exposed on port `5433` of your machine.

3. **Store the connection string in user-secrets** (use the same password as in `.env`):

   ```bash
   dotnet user-secrets set "ConnectionStrings:Default" "Host=localhost;Port=5433;Database=expensetracker;Username=expense_user;Password=YOUR_PASSWORD" --project src/ExpenseTracker.Api
   ```

4. **Apply database migrations:**

   ```bash
   dotnet tool install --global dotnet-ef --version 10.0.0
   dotnet ef database update --project src/ExpenseTracker.Infrastructure --startup-project src/ExpenseTracker.Api
   ```

5. **Run the API:**

   ```bash
   dotnet run --project src/ExpenseTracker.Api
   ```

   The API listens on `http://localhost:5009` (see `launchSettings.json`).

### Verify it works

```bash
curl http://localhost:5009/api/health
```

```json
{ "status": "ok", "time": "2026-11-27T13:00:57.2196742Z" }
```

> On Windows PowerShell, `curl` is an alias for a different command. Use `curl.exe`, or the sample requests in the [`http/`](http) folder.

### Temporary authentication

JWT authentication is not implemented yet (Phase 4). Until then, the current user is taken from the `X-User-Id` request header, and users have to be inserted into the database manually. **This is for development only and is not secure.**

```sql
INSERT INTO "Users" ("Email", "PasswordHash", "CreatedAt")
VALUES ('test1@example.com', 'temp', NOW());
```

## API

Sample requests for the VS Code [REST Client](https://marketplace.visualstudio.com/items?itemName=humao.rest-client) extension are in the [`http/`](http) folder.

### Categories

| Method | Endpoint | Description | Success | Errors |
|---|---|---|---|---|
| GET | `/api/categories` | List the current user's categories | 200 | 401 |
| GET | `/api/categories/{id}` | Get one category | 200 | 401, 404 |
| POST | `/api/categories` | Create a category | 201 | 400, 401, 409 |
| PUT | `/api/categories/{id}` | Rename a category | 204 | 400, 401, 404, 409 |
| DELETE | `/api/categories/{id}` | Delete a category without expenses | 204 | 401, 404, 409 |

### Expenses

| Method | Endpoint | Description | Success | Errors |
|---|---|---|---|---|
| GET | `/api/expenses` | List the current user's expenses, newest first | 200 | 401 |
| GET | `/api/expenses/{id}` | Get one expense | 200 | 401, 404 |
| POST | `/api/expenses` | Create an expense | 201 | 400, 401 |
| PUT | `/api/expenses/{id}` | Update an expense | 204 | 400, 401, 404 |
| DELETE | `/api/expenses/{id}` | Delete an expense | 204 | 401, 404 |

Rules: `amount` must be greater than 0 with at most 2 decimal places, `date` is required (`yyyy-MM-dd`), and `categoryId` must refer to one of the current user's categories (otherwise `400`).

### Examples

Create a category:

```bash
curl -X POST http://localhost:5009/api/categories \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 1" \
  -d '{"name": "Food"}'
```

```json
{ "id": 1, "name": "Food" }
```

Create an expense:

```bash
curl -X POST http://localhost:5009/api/expenses \
  -H "Content-Type: application/json" \
  -H "X-User-Id: 1" \
  -d '{"amount": 12.50, "description": "Lunch", "date": "2026-12-05", "categoryId": 1}'
```

```json
{
  "id": 1,
  "amount": 12.50,
  "description": "Lunch",
  "date": "2026-12-05",
  "categoryId": 1,
  "categoryName": "Food"
}
```

### Error format

Errors use the `ProblemDetails` format (RFC 7807):

```json
{ "title": "Resource not found", "status": 404, "detail": "Category 1 was not found." }
```

| Status | Meaning |
|---|---|
| 400 | Invalid input or a reference to a resource that does not belong to the user |
| 401 | Missing or invalid user identity |
| 404 | Resource not found (or owned by another user) |
| 409 | Conflict, e.g. duplicate category name or deleting a category that has expenses |
| 500 | Unexpected error (details are logged, not returned) |

## Project Structure

```
expense-tracker/
├── src/
│   ├── ExpenseTracker.Domain/
│   ├── ExpenseTracker.Application/
│   ├── ExpenseTracker.Infrastructure/
│   └── ExpenseTracker.Api/
├── http/                    # sample HTTP requests
├── docker-compose.yml
├── ExpenseTracker.sln
└── README.md
```

## Roadmap

- [x] **Phase 1:** solution structure with Clean Architecture layers, health endpoint
- [x] **Phase 2:** PostgreSQL via Docker Compose, EF Core model and migrations
- [x] **Phase 3A:** CRUD for categories, global error handling
- [x] **Phase 3B:** CRUD for expenses
- [ ] **Phase 4:** JWT authentication, refresh tokens and data ownership
- [ ] **Phase 5:** filtering, pagination and monthly report
- [ ] **Phase 6:** validation improvements, logging, Swagger
- [ ] **Phase 7:** unit and integration tests
- [ ] **Phase 8:** CI/CD with GitHub Actions and Docker image
- [ ] **Phase 9:** deployment to Azure

## Git Workflow

- `main` is always in a working state.
- Each phase is developed on a `feature/*` branch and merged through a Pull Request.
- Commits follow [Conventional Commits](https://www.conventionalcommits.org/) (`feat:`, `fix:`, `docs:`, `test:`, `refactor:`, `chore:`, `ci:`, `build:`).

## License

This project is for learning and portfolio purposes.