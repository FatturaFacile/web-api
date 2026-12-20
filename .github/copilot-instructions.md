# GitHub Copilot Instructions

- Follow [AGENTS.md](../AGENTS.md) as the single source of truth for `.NET latest` Clean Architecture (no DDD), CQRS/MediatR, coding standards, backend-seeded i18n (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`), database portability, and git worktree rules.
- Enforce 100% English identifiers/comments/XML docs, nullable reference types, `TreatWarningsAsErrors=true`, thin API endpoints (MediatR + FluentValidation + AutoMapper + Serilog + RFC `ProblemDetails` + `HealthChecks` + API Versioning), and EF Core Repository Pattern.
- Keep EF Core migrations and queries portable across **SQLite** (local offline dev/tests) and **PostgreSQL** (CI, Docker, production).
- Write unit and integration tests targeting **>= 90% (up to 100%) coverage** and verify compilation/formatting locally via `dotnet build FatturaFacile.Api.slnx -c Release` and `dotnet format --verify-no-changes`. **Never run `dotnet test` locally** (delegated to GitHub Actions CI) and **never run `git push`**.
