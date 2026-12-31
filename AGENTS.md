# AGENTS.md — FatturaFacile API (.NET Latest / Clean Architecture / EF Core)

Single source of truth for AI coding agents working on the **FatturaFacile** backend (`web-api`).

## 1. Workspace Layout
- **Backend API (`web-api`)**: `FatturaFacile.Api.slnx` (`src/`, `tests/`, `docs/`, `.github/`, `Directory.Build.props`, `Directory.Packages.props`).
- **Frontend SPA (`web-frontend`)**: Angular latest with NG-ZORRO-AntD & Signals (`pnpm`, deployed on GitHub Pages).

## 2. Stack & Clean Architecture (.NET Latest)
- **SDK & Build**: `.NET latest` (exact SDK/TFM pinned only in `global.json` and `Directory.Build.props`; `LangVersion=latest`, `Nullable=enable`, `TreatWarningsAsErrors=true`, `AnalysisMode=All`).
- **Strict Inward Dependencies (`Domain <- Application <- Infrastructure / Api`)**:
  - `src/FatturaFacile.Domain`: zero external framework packages; POCO entities, enums, `Money` / `LocaleCode` records, `IBaseEntity`, `ITenantScopedEntity`, `IOptionalTenantEntity`.
  - `src/FatturaFacile.Application`: depends **only** on `Domain`; MediatR CQRS (`ValidationBehavior`, `AuthorizationBehavior`), FluentValidation, AutoMapper (`MappingProfile`), country strategies, port interfaces; zero SQL/EF/ASP.NET references.
  - `src/FatturaFacile.Infrastructure`: EF Core (`ApplicationDbContext` for SQLite & PostgreSQL, `TenantSaveChangesInterceptor`), `Repository<T>`/`IUnitOfWork`, Identity stores, idempotency store, database seeders.
  - `src/FatturaFacile.Infrastructure.Desktop`: legacy Windows-only desktop services (isolated from Web API runtime).
  - `src/FatturaFacile.Api`: thin ASP.NET Core host (cookie + bearer auth, CSRF, CORS, tenant middleware, module authorization, Serilog, RFC `ProblemDetails`, `HealthChecks`, API Versioning, OpenAPI).
  - `tests/FatturaFacile.UnitTests`: xUnit, Moq, Coverlet.
  - `tests/FatturaFacile.IntegrationTests`: xUnit, `WebApplicationFactory`, in-memory SQLite, Coverlet.

## 3. ZERO Tactical DDD Mandate
- **FORBIDDEN**: `AggregateRoot`, `Entity<TId>`, domain event collections on entities, reflection `ValueObject` base classes, private setters/constructors on entities, or DDD boilerplate. Domain events and the outbox exist only as the event platform below.
- **ALLOWED since `#721`**: the transactional outbox and the versioned domain-event catalog. Events are plain records implementing `IDomainEvent`, raised by handlers through `IDomainEventCollector` and written to `outbox_messages` in the same transaction; their contracts are versioned in [schemas/events](schemas/events/README.md). Do not add a second outbox, relay or event dispatcher.
- **REQUIRED**: plain POCO entities with public parameterless constructors and `{ get; set; }` properties; immutable value structures as lightweight `sealed record` types (e.g., `Money`); business rules and orchestration strictly in MediatR handlers and strategies.

## 4. Language, Coding Standards & Analyzers (Zero Warnings)
- **100% English**: All source code, identifiers, XML documentation comments (`/// <summary>`), inline comments, technical documentation, branch names, and commit messages must be in **English**.
- `Directory.Build.props` + `.editorconfig` enforce `TreatWarningsAsErrors=true` across `NetAnalyzers`, `StyleCop`, `SonarAnalyzer`, `Meziantou`, `Roslynator`, `SecurityCodeScan`, `AsyncFixer`, `IDisposableAnalyzers`, `Microsoft.Extensions.StaticAnalysis`, and **Qodana Community**.
- **Copyright Header (`SA1633`)**: Required at the top of every `.cs` file (`assets/stylecop.json`, company `Fattura Facile`):
  - `// <copyright file="<ExactFileName>.cs" company="Fattura Facile">`
  - `// Copyright (c) Fattura Facile. All rights reserved.`
  - `// </copyright>`
- **One Type Per File (`SA1402`)**: Separate `*Command.cs`, `*CommandHandler.cs`, `*CommandValidator.cs`, `*Query.cs`, `*Dto.cs`.
- **XML Documentation (`CS1591`/`SA1600`)**: English XML docs (`<summary>`, `<param>`, `<returns>`) required on all public types and members.
- **Syntax & Naming (`.editorconfig`)**: file-scoped namespaces, `using` outside namespace, `var`, primary constructors, collection expressions (`[...]`), explicit accessibility, `sealed` internal classes (`CA1852`), forward `CancellationToken` (`CA2016`), CRLF/UTF-8/4-space; `_camelCase` private fields, `s_camelCase` static readonly, `ALL_UPPER` consts, `IPascalCase` interfaces.
- **AutoMapper**: Update `src/FatturaFacile.Application/Common/Mappings/MappingProfile.cs` deterministically for new DTOs/entities and ensure coverage in `AutoMapperConfigurationTests`.

## 5. Backend-Driven Localization (5 Locales) & Country Strategies (CH, IT)
- **Strict i18n Rule**: Zero static frontend `i18n` JSON files exist in `web-frontend`. All UI and domain strings originate exclusively from **backend API database seeders** across the **5 supported locales** (`LocaleCode`): `it-CH` (default), `de-CH`, `fr-CH`, `en`, `it-IT`.
- **Translation Seeders & Export**:
  - Domain/slice translations live under `src/FatturaFacile.Infrastructure/Persistence/Seeding/Data/translations/*.json` and base frontend catalog entries under `Data/frontend/{it,en,de,fr}.json` (`FrontendTranslationCatalog` + `EfTranslator`, serving `it-CH`/`it-IT`, `de-CH`, `fr-CH`, and `en`).
  - A Release build of `FatturaFacile.Api` exports deterministic dictionary snapshots (`FatturaFacile.Api.dll --export-i18n <dir>`, `SeededDictionaryExporter`) to `docs/i18n/{it,en,de,fr}.json` for CI drift verification (`git diff --exit-code -- docs/i18n`) and frontend spec validation. Commit regenerated `docs/i18n/*.json` whenever seeded keys change.
- **Country Strategies (`ICountryStrategyFactory`)**: Keep regional fiscal rules inside strategies (never `if (isSwiss)` branches in entities):
  - `CH`: `CHF`, 0.05 cash rounding (`Math.Round(x * 20m) / 20m`), QR-bill SPC 0200 (`SwissQrBillPayloadBuilder`, structured addresses, QRR with QR-IBAN or SCOR), Swiss payroll preview (check [COMPLIANCE.md](COMPLIANCE.md)).
  - `IT`: `EUR`, 0.01 `AwayFromZero` rounding, FatturaPA v1.2 XML (`FatturaPaXmlBuilder`, FPR12/FPA12, split payment, reverse charge, ritenuta, bollo > EUR 77.47), Italian payroll preview.

## 6. Database Strategy, Multi-Tenancy & Security
- **Database Providers**: **SQLite** for local offline development and automated tests (`fattura-facile.sqlite`, WAL, FK on); **PostgreSQL** for CI, Docker, and production. Keep all EF Core queries, schemas, seeders, and migrations 100% provider-agnostic.
- **EF Core Migrations**: one set per provider, because column types are written into a migration. SQLite migrations live in `src/FatturaFacile.Infrastructure/Persistence/Migrations`, PostgreSQL migrations in `src/FatturaFacile.Migrations.PostgreSql/Migrations`. Every model change needs both:
  - `./tools/add-migration.ps1 <Name>`
- **Multi-Tenancy**: Tenant-private entities implement `ITenantScopedEntity` (`Guid TenantId`); shared defaults implement `IOptionalTenantEntity` (`Guid? TenantId`, `null` = global read-only); timestamps implement `IBaseEntity`. Never bypass `TenantSaveChangesInterceptor`.
- **Security**: Cookie-based SPA auth (`HttpOnly`, `Secure`, `SameSite`) + Bearer support, AES-256-GCM (`AesGcmFieldEncryptor`) for PII, PBKDF2 password hashing, zero weak crypto/randomness (`CA5350`–`CA5403`).

## 7. Quality Gates & CI-Only Test Execution
- **Local Compile & Static Analysis Verification (Mandatory before merge)**:
  - `dotnet build FatturaFacile.Api.slnx --configuration Release` (compiles `src/` and `tests/` with zero warnings/errors)
  - `dotnet format FatturaFacile.Api.slnx --verify-no-changes`
  - **Qodana Community** static analysis compliance (zero warnings).
- **Code Coverage Target**: **>= 90% (targeting 100%)** across unit and integration tests covering happy paths, edge cases, validation, and error branches.
- **NEVER Execute Tests Locally**: Write complete unit and integration test suites and verify they compile cleanly via `dotnet build`, but **never run `dotnet test` locally**. All test execution is delegated exclusively to **GitHub Actions CI**.

## 8. Git, Worktrees & Parallel Execution Protocol
- **Isolated Worktrees Only**: Always branch an isolated `git worktree` from `dev` (e.g., `git worktree add ../wt-<slice> -b feat/<slice> dev`). Never work or commit directly on `main` or `dev`.
- **Local Merge, Zero PRs**: Never create Pull Requests (`gh pr create` is forbidden). Once `dotnet build -c Release` and `dotnet format --verify-no-changes` pass with zero warnings in the worktree, merge locally into `dev` from the primary repo root (`git checkout dev` -> `git merge --no-ff <branch>`), then remove the worktree (`git worktree remove ../wt-<slice>`) and delete the local feature branch (`git branch -d <branch>`).
- **NEVER Run `git push`**: Stop after merging into local `dev`. The developer reviews and pushes manually.
- **Issue Hygiene**: Close completed GitHub issues via `gh issue close <number>` with a concise English summary.
- **Parallel Multi-Agent Safety (Claude Code & Gemini CLI)**:
  - Each agent operates in its own dedicated `git worktree` and modifies only its assigned vertical slice/module.
  - Follow existing reference implementations rather than inventing new patterns or folder structures (`docs/migration-specs/PROGRESS.md` and `docs/migration-specs/modules/` provide module spec context when applicable).
  - Keep changes minimal and strictly scoped to the assigned task.
  - Update `.claude/session-state.md` or `AI_HANDOFF.md` **only if explicitly asked**, recording ready API contracts, DTOs, and seeded translation keys.
- Reference docs: [ARCHITECTURE.md](ARCHITECTURE.md) | [CONTRIBUTING.md](CONTRIBUTING.md) | [COMPLIANCE.md](COMPLIANCE.md).
