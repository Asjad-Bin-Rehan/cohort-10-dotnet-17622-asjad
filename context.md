# Project context

Read this first. It records what this project is, how work gets submitted, and where it currently stands.
**Update the "Status" and "Next steps" sections whenever a meaningful chunk of work lands.**

## What this is

- 10Pearls Shine **Cohort 10** assignment, domain **.NET Fullstack (.NET + ReactJS)**, owner Asjad Bin Rehan.
- App: **TaskManager**, a .NET 9 Web API backend (layered / clean architecture) with a React frontend (not created yet).
- **Deadline: Jan 11, 2027 at 11:59 PM.**
- The full assignment brief is below under "Assignment requirements". Treat it as the source of truth for scope.

## Assignment requirements (from the official brief)

**Task Management Tool**: a web-based task management system that lets users organize and track their tasks.
It must support user authentication and authorization, CRUD operations for tasks, application logging and exception handling.
It must also include unit tests and use a SQL database.

### Required technology stack

ASP.NET Core · React.js · Entity Framework · SQL Server · Serilog · xUnit · SonarQube · Git

### Key features (required)

1. **User authentication and authorization**
   - User registration and login.
   - Roles (e.g. admin, regular user), with access restricted by role.
2. **Task management**
   - Create, read, update and delete tasks.
   - Assign tasks to users and set task priorities.
   - Categorize tasks and add due dates.
3. **Application logging with Serilog**
   - Logging throughout the application.
   - Log important events, errors and user activities.
4. **Entity Framework and SQL database**
   - Entity Framework for data access.
   - A SQL Server schema for user information, tasks and related data.
5. **Exception handling**
   - Global exception handling that handles errors gracefully and gives users meaningful error messages.
   - Exceptions logged with Serilog.
6. **Unit testing with xUnit**
   - Unit tests covering the critical parts of the application.
   - Test controllers, services and the data access layer.
7. **SonarQube integration**
   - SonarQube analysis of code quality and potential issues.
   - Rules configured for the C# and JavaScript code.
8. **React.js frontend**
   - An interactive, responsive UI.
   - A dashboard showing tasks, the user profile and other relevant information.
9. **Git version control**
   - Git for version control, with branching and merging strategies.

### Optional features

- Real-time updates of task status with **SignalR**.
- **Export/import** of tasks to and from a file.
- **Search and filter** for tasks.

### Application screens

| Screen | Components | Operations |
|---|---|---|
| **Sign Up / Log In** | Signup form, Login form | User registration and authentication. Redirect to the dashboard on successful login. |
| **Dashboard** | Completed task count, In Progress task count, Pending task count | Get the user's own task counts by status. An **admin / super user sees the counts for all tasks**. |
| **Task List** | Task list with filters and a link to each task's detail page; link/button to create a new task | Fetch the user's task list from the backend and display it. The New Task button navigates to the New Task screen. |
| **Task Detail** | Task detail | Fetch a task by id from the backend and display it. |
| **New Task** | New task form with the required controls | Take the input data and post it to the backend to create or update a task. |
| **User Profile** | User detail, Logout button | Get the user's info from the backend and display it. Log the user out. |

Data implied by the brief: **Users** (with roles), **Tasks** (title/details, status Pending/InProgress/Completed, priority, category, due date, assigned user) and **Categories**.

## Repos and submission workflow

| Remote     | URL                                                                 | Role                        |
|------------|---------------------------------------------------------------------|-----------------------------|
| `origin`   | https://github.com/Asjad-Bin-Rehan/cohort-10-dotnet-17622-asjad     | Personal fork, push here    |
| `upstream` | https://github.com/10pshine-cohort-10/cohort-10-dotnet-17622-asjad  | Cohort org repo, PR target  |

1. Work on a feature branch in the fork (never commit directly to `main`).
2. Push the branch to `origin`.
3. Open a PR **from the fork's branch to `upstream/main`**.
4. **CodeRabbit** reviews the PR automatically within minutes. **All HIGH and CRITICAL issues must be fixed** before requesting mentor review. MEDIUM issues are optional but encouraged.
5. When the review is clean, assign the PR to the mentor for final review.

### CodeRabbit rules (from `.coderabbit.yaml`): write code that passes them

- Missing null checks are flagged **HIGH**. Validate arguments and handle nullable results (nullable reference types are enabled).
- Synchronous I/O in async contexts is flagged **HIGH**. Use `async`/`await` end to end. Never use `.Result`, `.Wait()` or sync EF/file APIs in async paths.
- Dependency injection must be used properly. Depend on interfaces, register services in DI, and never `new` up services.
- Auto-review runs on PRs targeting `main` and `develop`.

## Repo layout

```
.coderabbit.yaml          CodeRabbit review config
backend/
  TaskManager.sln
  src/
    TaskManager.Api/            ASP.NET Core Web API (controllers, Program.cs, DI wiring)
    TaskManager.Application/    Use cases, services, DTOs, interfaces  -> refs Domain
    TaskManager.Domain/         Entities, enums, domain logic (no deps)
    TaskManager.Infrastructure/ Persistence / external services        -> refs Application
  tests/
    TaskManager.Tests/          xUnit + Moq (+ coverlet), refs Api/Application/Infrastructure
frontend/                 (planned) React app, not created yet
```

Dependency direction: **Api → Application/Infrastructure → Domain**. Domain must not reference other layers.

## Tech stack

- .NET SDK 9.0.304, all projects target `net9.0`, `Nullable` and `ImplicitUsings` enabled.
- Api packages: `Microsoft.AspNetCore.OpenApi` 9.0.8, `Microsoft.AspNetCore.Authentication.JwtBearer` 9.0.8, `Serilog.AspNetCore` **9.0.0** (11.x pulls .NET 11 libraries that don't support net9.0, so don't upgrade it).
- Infrastructure: EF Core SqlServer 9.0.8, `Microsoft.Extensions.Identity.Core` (password hashing), `Microsoft.IdentityModel.JsonWebTokens`.
- Tests: xUnit 2.9.2, Moq 4.21.0, EF Core Sqlite 9.0.8 (in-memory DB for data-access tests), coverlet.collector 6.0.2, Microsoft.NET.Test.Sdk 17.12.0.

## Commands (run from `backend/`)

```bash
dotnet build                                # build the solution
dotnet test                                 # run tests
dotnet run --project src/TaskManager.Api    # run the API (OpenAPI doc mapped in Development)
```

## Status (last updated 2027-01-01)

The user asked to finish the whole assignment in **3 stacked PRs**, each branched from the previous one:

| PR | Branch | Scope | State |
|---|---|---|---|
| 1 | `feature/backend-foundation-auth` | Cleanup, Domain entities, EF Core + SQL Server schema/migration, JWT auth + roles, Serilog, global exception handling, tests | Committed |
| 2 | `feature/task-management-api` | Tasks CRUD, assignment, categories, dashboard counts, search/filter, admin user management, tests | Not started |
| 3 | `feature/frontend-sonarqube` | React frontend (all 6 screens), SonarQube config for C# + JS | Not started |

Because the PRs are stacked, PR 2 also shows PR 1's commits until PR 1 is merged into `upstream/main` (same for PR 3).

### What PR 1 contains
- **Domain**: `User`, `TaskItem`, `Category`; enums `UserRole` (User/Admin), `TaskItemStatus` (Pending/InProgress/Completed), `TaskPriority` (Low/Medium/High/Critical).
- **Database**: `AppDbContext`, Fluent configurations, migration `InitialCreate` (Users, Tasks, Categories with 4 seeded categories). Enums are stored as strings, and all `DateTime` values are UTC (`UtcDateTimeConverter`).
- **Auth**: `POST /api/auth/register` (always role User), `POST /api/auth/login` → JWT (`sub`, `email`, `name`, `role` claims). Passwords are hashed with ASP.NET Identity's PBKDF2 hasher. Every endpoint requires auth by default (fallback policy). Admin-only endpoints use the `AdminOnly` policy. The initial admin is seeded from `Seed:*` config.
- **Profile**: `GET /api/users/me`.
- **Errors**: `GlobalExceptionHandler` maps `AppException` subtypes (NotFound 404, Conflict 409, Forbidden 403, Unauthorized 401, Validation 400) to ProblemDetails. Unexpected errors return 500 with a generic message and are logged.
- **Logging**: Serilog to the console and to `logs/taskmanager-.log` (daily). Request logging and `UserId` are added to every log event.
- **Tests**: 28 xUnit tests (services with Moq, repositories on in-memory SQLite, controllers, exception handler, JWT, hasher).

### Local machine setup (important)
- **Disk: use only the D: drive (C: is nearly full).** `NUGET_PACKAGES=D:\dev-cache\nuget\packages`, `NUGET_HTTP_CACHE_PATH=D:\dev-cache\nuget\http-cache` (user env var), and the npm cache is `D:\dev-cache\npm-cache` (via `~/.npmrc`). Don't run Docker images (SonarQube) or install global tools that write to C: without asking.
- Secrets live in the **git-ignored** `backend/src/TaskManager.Api/appsettings.Local.json` (JWT key, admin seed, connection string). The template is `appsettings.Local.example.json`.
- The database is LocalDB `TaskManagerDb` with its file at `D:\dev-cache\localdb\TaskManagerDb.mdf` (via `AttachDbFilename`).
- Local dev admin credentials: see `Seed:*` in the git-ignored `appsettings.Local.json` (never write them in committed files).
- After adding a migration, **rebuild before `dotnet run --no-build`**. Otherwise the new migration isn't in the binaries and the database is created empty.

## Next steps

1. PR 2: task management API (see the table above).
2. PR 3: React frontend + SonarQube.
3. Push each branch to `origin` and open the PRs against `upstream/main`. Fix CodeRabbit HIGH/CRITICAL findings, then assign the mentor.
4. Optional, if time allows: export/import, SignalR real-time updates.

## Conventions

- Branch names: `feature/<name>`, `fix/<name>`.
- Small, focused PRs, one feature each, so CodeRabbit reviews stay manageable.
- Keep this file current. It is the handoff document between sessions and agents.
