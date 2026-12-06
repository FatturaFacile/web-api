# FatturaFacile Enterprise ERP — Engineering & Coding Standards (.NET)

## 1. Language & Compiler Discipline

- Enable `<Nullable>enable</Nullable>`, `<ImplicitUsings>enable</ImplicitUsings>`, and `<TreatWarningsAsErrors>true</TreatWarningsAsErrors>` across all projects (`Directory.Build.props` or `.csproj`).
- Prefer file-scoped namespaces, `sealed` classes by default (unless designed for inheritance), primary constructors where appropriate, and `readonly` structs/records for value objects and DTOs.
- Keep `async`/`await` consistent end-to-end (`CancellationToken` propagated through controllers/endpoints, MediatR handlers, and EF Core repository calls). Never block on async code (`.Result`, `.Wait()`).

---

## 2. Clean Architecture & Layer Boundaries

- **Domain**: Zero dependencies on EF Core, ASP.NET Core, MediatR infrastructure, or external SDKs. Contains entities, value objects, domain events, and repository abstractions.
- **Application**: Depends only on `Domain`. Contains CQRS Commands/Queries (`MediatR`), `AutoMapper` profiles, `FluentValidation` validators, and application interfaces.
- **Infrastructure**: Implements `Application`/`Domain` interfaces using EF Core (`DbContext`, entity configurations, migrations, repositories), ASP.NET Core Identity, Serilog, and database seeders.
- **Api**: Thin HTTP layer exposing versioned endpoints, ASP.NET Core Identity API endpoints, `ProblemDetails` (RFC 7807) exception handling, HealthChecks, and OpenAPI metadata. Contains no business logic or direct `DbContext` queries.

---

## 3. CQRS, Validation & Mapping

- **MediatR**: Every use case is modeled as an explicit Command or Query with a dedicated handler.
- **FluentValidation**: Every Command/Query that accepts input must have a corresponding `AbstractValidator<T>` executed via a MediatR validation pipeline behavior.
- **AutoMapper**: Use explicit mapping profiles in `Application` and validate configurations in unit tests (`AssertConfigurationIsValid()`). Never expose domain entities directly from API endpoints.

---

## 4. Data Access, Transactions & Multi-Database Portability

- Use the **Repository Pattern** backed by **EF Core**.
- Keep all EF Core queries, configurations, and migrations portable across **SQLite** (development/testing), **PostgreSQL**, and **SQL Server** (production): avoid provider-specific SQL or raw column type assumptions unless explicitly abstracted.
- Wrap multi-entity writes in explicit transactions (`DbContext.Database.BeginTransactionAsync` / `UnitOfWork`) and keep external I/O (HTTP calls, file uploads) outside database transactions.
- Maintain multilingual seeders for `it-CH`, `de-CH`, `fr-CH`, `en`, and `it-IT`.

---

## 5. Authentication, Errors & Logging

- **Authentication**: Support ASP.NET Core Identity API Endpoints with `HttpOnly` Cookie + CSRF for the Angular SPA and Bearer Token authentication for the WPF desktop client.
- **Error Handling**: Return RFC 7807 `ProblemDetails` for all 4xx/5xx responses; never leak stack traces or internal database details in production.
- **Logging**: Use **Serilog** structured logging (`ILogger<T>`); never log secrets, tokens, passwords, or PII.

---

## 6. Formatting, Testing & Coverage

- Format all code with `dotnet format` before committing; CI enforces `dotnet format --verify-no-changes`.
- Write unit, architecture, and integration tests using `dotnet test` with **Coverlet**, maintaining **90%–100% code coverage** (minimum 90% threshold).
