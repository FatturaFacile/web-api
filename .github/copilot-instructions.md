# GitHub Copilot Instructions
- Follow [AGENTS.md](../AGENTS.md) as the single source of truth for all .NET Clean Architecture, CQRS/MediatR, coding, i18n (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`), DB, git, and quality-gate rules.
- **Workspace paths**:
  - Active .NET 11 API repository: `C:\dev\fattura-facile\web-api` (`FatturaFacile.Api.slnx`, `src/`, `tests/`)
  - Legacy PHP/Laravel reference (read-only): `C:\dev\fattura-facile\_web-api_laravel`
  - Angular 22 frontend: `C:\dev\fattura-facile\web-frontend`
- Enforce nullable reference types, `TreatWarningsAsErrors=true`, thin API endpoints (MediatR + FluentValidation + AutoMapper + ProblemDetails), and EF Core Repository Pattern.
- Keep EF Core migrations and queries portable across SQLite (dev/test) and PostgreSQL/SQL Server (production).
- Verify with `dotnet format --verify-no-changes`, `dotnet build FatturaFacile.Api.slnx -c Release -p:TreatWarningsAsErrors=true`, and `dotnet test -c Release --collect:"XPlat Code Coverage"` (>= 90%).
