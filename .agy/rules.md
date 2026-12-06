# Antigravity Rules
@AGENTS.md
- Follow [AGENTS.md](../AGENTS.md) as the single source of truth for all .NET Clean Architecture, CQRS/MediatR, coding, i18n (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`), DB, git, and quality-gate rules.
- Use SQLite for all local runs and automated tests, while keeping EF Core configurations and queries portable across SQLite, PostgreSQL, and SQL Server.
- Run `dotnet format --verify-no-changes`, `dotnet build -c Release -p:TreatWarningsAsErrors=true`, and `dotnet test` (Coverlet >= 90%) with zero errors before finalizing.
