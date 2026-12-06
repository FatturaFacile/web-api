# AGENTS.md — FatturaFacile ERP Backend (`web-api`)

## Stack & Architecture
- **Repo**: `FatturaFacile/web-api` (Enterprise ERP REST API).
- **Stack**: **.NET** (C#, nullable reference types enabled, `TreatWarningsAsErrors=true`), **Clean Architecture**, **CQRS** with **MediatR**, **AutoMapper**, **FluentValidation**, **Entity Framework Core** + **Repository Pattern**, **Serilog**, **ProblemDetails** (RFC 7807), **HealthChecks**, **API Versioning**, and **ASP.NET Core Identity API Endpoints**.
- **Layering** (to be enforced once the `.slnx`/`.sln` projects are scaffolded):
  - `Domain`: Entities, value objects, domain events, repository interfaces (zero infrastructure/framework dependencies).
  - `Application`: MediatR Commands/Queries & handlers, pipeline behaviors, AutoMapper profiles, FluentValidation validators, DTOs.
  - `Infrastructure`: EF Core `DbContext`, migrations, repository implementations, ASP.NET Core Identity, Serilog, backend seeders.
  - `Api`: Thin HTTP endpoints/controllers, API Versioning, ProblemDetails middleware/handlers, HealthChecks, OpenAPI.

## Coding, Auth & Security
- **Compiler & Style**: Enable `<Nullable>enable</Nullable>` and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>`. Follow [CODING_STANDARDS.md](CODING_STANDARDS.md) and format with `dotnet format`.
- **Thin API Layer**: Endpoints/controllers must only dispatch MediatR commands/queries and return typed responses or RFC 7807 `ProblemDetails`; never put `DbContext` queries or business logic in `Api`.
- **Authentication**: Use **ASP.NET Core Identity API Endpoints** supporting:
  - `HttpOnly` Cookie + CSRF/antiforgery for the **Angular SPA** (`web-frontend`).
  - **Bearer Token** authentication for the **WPF desktop client** (`desktop`).
- **Logging & Errors**: Use **Serilog** structured logging; never log secrets, tokens, or PII. Return RFC 7807 `ProblemDetails` on errors.

## Localization (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`)
- Maintain strict 5-locale parity (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`) in backend database seeders for all localized reference data and translation catalogs.

## Database & Testing Policy
- **Local Dev & Tests (SQLite)**: Use **SQLite** for local development and automated tests; never require PostgreSQL or SQL Server locally.
- **Multi-Database Portability**: Production targets **PostgreSQL** or **SQL Server**. All EF Core configurations, migrations, and LINQ queries must remain provider-agnostic across SQLite, PostgreSQL, and SQL Server.
- **Test & Coverage Gate**: Run `dotnet test -c Release --collect:"XPlat Code Coverage"` (Coverlet). Maintain **90%–100% code coverage** (minimum **90%** threshold).

## Git Workflow (`dev` Only — ZERO PRs, ZERO Leftovers)
- **Direct `dev` Merge**: Integrate work into `dev` via local merge from the primary repo root (`git checkout dev && git pull --rebase origin dev && git merge --no-ff <branch>`).
- **FORBIDDEN**: Never commit, merge, or push to `main`. Never create Pull Requests (`gh pr create`). Never run `git push` unless explicitly instructed.
- **Cleanup**: Delete merged local/remote feature branches, remove temporary worktrees, and leave `git status` clean.

## Quality Gates (Mandatory Before Finalizing)
- `dotnet format --verify-no-changes`
- `dotnet build -c Release -p:TreatWarningsAsErrors=true`
- `dotnet test -c Release --collect:"XPlat Code Coverage"` (Coverlet >= 90%)
- `dotnet list package --vulnerable` (no unresolved known vulnerabilities)
