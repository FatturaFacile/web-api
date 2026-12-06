# FatturaFacile Enterprise ERP — Backend API (.NET)

[![.NET](https://img.shields.io/badge/.NET-Clean%20Architecture-512BD4?logo=dotnet)](https://dotnet.microsoft.com)
[![Architecture](https://img.shields.io/badge/Architecture-Clean%20Architecture%20%2F%20CQRS-blue)]()
[![CI](https://github.com/FatturaFacile/web-api/actions/workflows/erp-ci.yml/badge.svg)](https://github.com/FatturaFacile/web-api/actions/workflows/erp-ci.yml)
[![License](https://img.shields.io/badge/License-MIT-green.svg)](LICENSE)

**FatturaFacile Enterprise ERP (`web-api`)** is the backend REST API for the FatturaFacile Enterprise ERP platform, migrated to **.NET** using **Clean Architecture** and **CQRS**.

> [!NOTE]
> **Migration in Progress:** The legacy PHP/Laravel codebase has been removed. The new .NET solution (`.slnx`/`.sln` and `.csproj` projects) is currently being scaffolded. Exact project names, solution paths, and endpoint catalogs in this document will be finalized once the solution structure is committed.

---

## 1. Architecture & Stack

The backend is designed around **Clean Architecture**, **CQRS**, and a modular separation of concerns:

| Concern | Technology / Pattern |
|---|---|
| **Architecture** | Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`) |
| **CQRS & Messaging** | **MediatR** (Commands, Queries, Pipeline Behaviors) |
| **Mapping** | **AutoMapper** |
| **Validation** | **FluentValidation** |
| **Data Access** | **Entity Framework Core** + **Repository Pattern** |
| **Database Support** | **SQLite** (local development & automated tests), **PostgreSQL / SQL Server** (production) |
| **Authentication** | **ASP.NET Core Identity API Endpoints** (dual mode: `HttpOnly` Cookie + CSRF for Angular SPA; Bearer Token for WPF desktop client) |
| **Logging** | **Serilog** |
| **Error Handling** | **ProblemDetails** (RFC 7807) |
| **Observability** | **ASP.NET Core HealthChecks** |
| **API Versioning** | **ASP.NET Core API Versioning** |
| **Testing & Coverage** | `dotnet test` with **Coverlet** (90%–100% coverage target, minimum 90% gate) |

### Planned Solution Layout

Once scaffolded, the repository follows standard .NET Clean Architecture layering:

```text
├── src/
│   ├── Domain/           # Enterprise entities, value objects, domain events, repository interfaces
│   ├── Application/      # CQRS commands/queries (MediatR), DTOs, AutoMapper profiles, FluentValidation
│   ├── Infrastructure/   # EF Core DbContext, migrations, repositories, Identity, seeders, Serilog
│   └── Api/              # Minimal/Controller endpoints, API Versioning, ProblemDetails, HealthChecks
└── tests/                # Unit, Architecture, and Integration test projects (Coverlet >= 90%)
```

---

## 2. Authentication (Dual Mode)

Authentication is built on **ASP.NET Core Identity API Endpoints** to serve both browser-based and desktop clients cleanly:

- **Angular SPA (`web-frontend`)**: Uses **Cookie Authentication** (`HttpOnly`, `Secure`, `SameSite` cookies) paired with CSRF/antiforgery protection.
- **WPF Desktop Client (`desktop`)**: Uses **Bearer Token Authentication** (`Authorization: Bearer <token>`) issued by the Identity token endpoints.

---

## 3. Multi-Database & Localization

### Database Strategy

- **Local Development & Automated Tests**: Uses **SQLite** by default (no external database server required).
- **Production**: Supports **PostgreSQL** and **SQL Server** via EF Core providers.
- All EF Core configurations, migrations, and LINQ queries must remain provider-agnostic across SQLite, PostgreSQL, and SQL Server.

### Localization

Multilingual reference data and backend translation catalogs are managed through backend database seeders supporting the following locales:

- `it-CH` (Italian — Switzerland)
- `de-CH` (German — Switzerland)
- `fr-CH` (French — Switzerland)
- `en` (English)
- `it-IT` (Italian — Italy)

---

## 4. Prerequisites

- **.NET SDK** (LTS / current target SDK defined in `global.json` / `.csproj` once scaffolded)
- **EF Core CLI tools** (`dotnet tool install --global dotnet-ef`) for managing database migrations
- **Docker** (optional, for containerized builds and PostgreSQL/SQL Server in staging/production)

---

## 5. Build, Test, Run & Packaging

> Run all commands from the repository root once the `.slnx`/`.sln` file is present.

### Restore & Build

```bash
dotnet restore
dotnet build -c Release -p:TreatWarningsAsErrors=true
```

### Run Locally

```bash
dotnet run --project <ApiProjectPath>
```

Configuration is managed via `appsettings.json`, `appsettings.Development.json`, environment variables, and `.NET User Secrets` (`dotnet user-secrets`) for sensitive local values.

### Database Migrations (EF Core)

```bash
dotnet ef migrations add <MigrationName> --project <InfrastructureProjectPath> --startup-project <ApiProjectPath>
dotnet ef database update --project <InfrastructureProjectPath> --startup-project <ApiProjectPath>
```

### Testing & Code Coverage (90%–100%)

The quality gate requires **at least 90% code coverage** (targeting 90%–100%) enforced via Coverlet:

```bash
dotnet test -c Release --collect:"XPlat Code Coverage"
```

### NuGet Packaging

For any reusable class libraries or shared contracts packaged as NuGet artifacts:

```bash
dotnet pack -c Release -o ./artifacts
```

---

## 6. CI/CD & Branching

- **`dev`**: Default integration branch.
- **`main`**: Production branch (accepts pull requests from `dev` only, enforced by `main-source.yml`).
- **GitHub Actions**:
  - `erp-ci.yml`: Restores, builds with `TreatWarningsAsErrors=true`, and runs `dotnet test` with Coverlet coverage enforcement (>= 90%).
  - `ci-quality.yml`: Runs `dotnet format --verify-no-changes`, static analysis, coverage checks, and `dotnet list package --vulnerable`.
  - `deploy-dev.yml` / `deploy.yml` / `erp-release.yml`: Container image build, GHCR push, and deployment workflows.

---

## 7. Related Repositories

| Repository | Relation |
|---|---|
| [`web-frontend`](https://github.com/FatturaFacile/web-frontend) | Main web client (Angular SPA, Cookie Auth) |
| [`desktop`](https://github.com/FatturaFacile/desktop) | Windows desktop client (WPF, Bearer Token Auth) |
| [`mobile`](https://github.com/FatturaFacile/mobile) | Mobile client |
| [`FatturaFacile`](https://github.com/FatturaFacile/FatturaFacile) | Organization overview |

---

## 8. License

This project is open-source software licensed under the **[MIT License](LICENSE)**.

```text
Copyright (c) 2026 FatturaFacile
```
