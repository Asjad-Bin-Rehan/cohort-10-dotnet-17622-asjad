# cohort-10-dotnet-17622-asjad
Cohort 10 — .NET Fullstack (.NET+ReactJS) assignment for Asjad Bin Rehan

**Task Management Tool**: an ASP.NET Core 9 Web API (clean architecture, EF Core + SQL Server, JWT auth with roles,
Serilog, global exception handling, xUnit tests) with a React frontend.

## Backend: getting started

Prerequisites: .NET 9 SDK, SQL Server LocalDB (or any SQL Server), `dotnet-ef` tool (`dotnet tool install -g dotnet-ef`).

1. Create the machine-local settings file (git-ignored) from the template:

   ```bash
   cd backend/src/TaskManager.Api
   cp appsettings.Local.example.json appsettings.Local.json
   ```

   Then set in `appsettings.Local.json`:
   - `Jwt:Key`: a random secret of at least 32 characters.
   - `Seed:AdminEmail` / `Seed:AdminPassword`: the initial admin account, created on first start.
   - `ConnectionStrings:DefaultConnection` (optional): the default is LocalDB (see `appsettings.json`). To keep the
     database file in a specific folder, add an override with `AttachDbFilename`. The folder must already exist:

     ```json
     "ConnectionStrings": {
       "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TaskManagerDb;AttachDbFilename=C:\\data\\TaskManagerDb.mdf;Trusted_Connection=True;TrustServerCertificate=True"
     }
     ```

   Every setting can also be supplied as an environment variable (e.g. `Jwt__Key`).

2. Run the API (from `backend/`). In Development, migrations are applied automatically on start:

   ```bash
   dotnet run --project src/TaskManager.Api --launch-profile http
   ```

   The API listens on http://localhost:5145, and the OpenAPI document is at `/openapi/v1.json`.
   Try requests from [TaskManager.Api.http](backend/src/TaskManager.Api/TaskManager.Api.http).

3. Run the tests:

   ```bash
   dotnet test
   ```

Logs are written to the console and to `backend/src/TaskManager.Api/logs/taskmanager-<date>.log`.
