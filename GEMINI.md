# GEMINI.md
@AGENTS.md
- Follow [AGENTS.md](AGENTS.md) as the single source of truth for all .NET Clean Architecture, CQRS/MediatR, coding, i18n (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`), DB, git, and quality-gate rules.
- Run all local development and automated tests against SQLite; keep EF Core migrations and queries portable across SQLite, PostgreSQL, and SQL Server.
- Never finalize until `dotnet format --verify-no-changes`, `dotnet build -c Release -p:TreatWarningsAsErrors=true`, and `dotnet test` (Coverlet >= 90%) pass with zero warnings/errors.
