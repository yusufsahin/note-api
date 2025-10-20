Note API (.NET 9) with Nginx, SQL Server, EF Core
=================================================

What’s included
- .NET 9 minimal Web API (`src/NoteApi`) with CRUD for notes
- Entity Framework Core 9 with SQL Server provider and migrations
- Dockerfile for API, Nginx reverse proxy, and SQL Server via `docker-compose.yml`

Quick start (Docker)
1) From repo root, optionally set a strong SA password:
   - Windows PowerShell: `$env:SA_PASSWORD = 'Your_password123!'`
   - Bash: `export SA_PASSWORD='Your_password123!'`
2) Build and run:
   - `docker compose up --build`
3) API endpoint: `http://localhost:8080/api/notes`

Local development (without Docker)
1) Restore and build:
   - `dotnet restore`
   - `dotnet build -c Debug`
2) Ensure a SQL Server is available on `localhost:1433` and update `src/NoteApi/appsettings.json` if needed.
3) Create database and schema (optional — the app runs migrations at startup):
   - `dotnet tool restore`
   - `dotnet ef database update --project src/NoteApi --startup-project src/NoteApi`
4) Run the API:
   - `dotnet run --project src/NoteApi`
   - Browse: `https://localhost:7083` (dev cert) or as shown by the console output.

Environment variables
- `ConnectionStrings__DefaultConnection` controls the EF connection string (used in Docker).
- `ASPNETCORE_URLS` is set to `http://+:8080` in the container.

Compose services
- `db` — SQL Server 2022 (Developer); data persisted in the `sql-data` volume.
- `api` — Note API; connects to `db` and applies EF migrations at startup.
- `nginx` — Reverse proxy on host port `8080` -> API `api:8080`.

Project layout
- `src/NoteApi/Program.cs` — Minimal API endpoints and EF wiring
- `src/NoteApi/Models/Note.cs` — Note entity and DTOs
- `src/NoteApi/Data/NotesDbContext.cs` — EF Core DbContext
- `src/NoteApi/Migrations/` — Initial EF migration and snapshot
- `src/NoteApi/Dockerfile` — Multi-stage build for API
- `nginx/nginx.conf` — Nginx reverse proxy config
- `docker-compose.yml` — Orchestration for API, Nginx, and SQL Server

Notes
- OpenAPI is enabled only in Development; for containerized runs you can toggle `ASPNETCORE_ENVIRONMENT=Development` if you want `/openapi`.
- The API sets `db.Database.Migrate()` on startup so schema is applied automatically in Docker.

