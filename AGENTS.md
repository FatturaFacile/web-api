# AGENTS.md — FatturaFacile API (.NET 11 / Clean Architecture / EF Core)

## Workspace Paths
- **Active .NET 11 API repository**: `C:\dev\fattura-facile\web-api` (solution `FatturaFacile.Api.slnx`, organized with `src/`, `tests/`, `docs/`, `.github/`, `Directory.Build.props`, `Directory.Packages.props`).
- **Angular 22 frontend**: `C:\dev\fattura-facile\web-frontend`

## Stack & Clean Architecture
- Solution: `FatturaFacile.Api.slnx` | SDK: .NET 11 (`global.json`, `LangVersion=latest`, `Nullable=enable`, `TreatWarningsAsErrors=true`, `AnalysisMode=All`).
- Strict inward dependencies (`Domain <- Application <- Infrastructure / Api`):
  - `src/FatturaFacile.Domain` (`net11.0`): zero external packages; POCO entities, enums, `Money` record, `IBaseEntity`, `ITenantScopedEntity`, `IOptionalTenantEntity`.
  - `src/FatturaFacile.Application` (`net11.0`): depends ONLY on `Domain`; MediatR CQRS (`ValidationBehavior`, `AuthorizationBehavior`), FluentValidation, AutoMapper (`MappingProfile`), country strategies, port interfaces; zero SQL/EF/ASP.NET refs.
  - `src/FatturaFacile.Infrastructure` (`net11.0`): EF Core (`ApplicationDbContext` for SQLite / PostgreSQL, `TenantSaveChangesInterceptor`), `Repository<T>`/`IUnitOfWork`, Identity stores, idempotency store, seeders.
  - `src/FatturaFacile.Infrastructure.Desktop` (`net11.0-windows10.0.19041.0`): Windows-only legacy desktop services (WPF, Syncfusion, DPAPI, Windows Hello, QRCoder).
  - `src/FatturaFacile.Api` (`net11.0`): thin ASP.NET Core host (cookie + bearer auth, CSRF, CORS, tenant middleware, module authorization, ProblemDetails, OpenAPI).
  - `tests/FatturaFacile.UnitTests` (`net11.0`): xUnit, Moq, Coverlet.
  - `tests/FatturaFacile.IntegrationTests` (`net11.0`): xUnit, `WebApplicationFactory`, in-memory SQLite, Coverlet.

## ZERO Tactical DDD Mandate
- FORBIDDEN: `AggregateRoot`, `Entity<TId>`, domain events/dispatchers, outbox tables/workers, reflection `ValueObject` classes, private setters/constructors on entities.
- REQUIRED: plain POCO entities with public parameterless constructor and `{ get; set; }` properties; composite values as `sealed record` (e.g., `Money`); business rules/orchestration strictly in MediatR handlers and strategies.

## Coding Standards & Analyzers (Zero Warnings)
- `Directory.Build.props` + `.editorconfig` enforce `TreatWarningsAsErrors=true` across `NetAnalyzers`, `StyleCop`, `SonarAnalyzer`, `Meziantou`, `Roslynator`, `SecurityCodeScan`, `AsyncFixer`, `IDisposableAnalyzers`, `Microsoft.Extensions.StaticAnalysis`.
- Copyright header (`SA1633`, `assets/stylecop.json` company `Fattura Facile`) required at top of every `.cs` file:
  - `// <copyright file="<ExactFileName>.cs" company="Fattura Facile">` / `// Copyright (c) Fattura Facile. All rights reserved.` / `// </copyright>`
- One top-level type per `.cs` file (`SA1402`): separate `*Command.cs`, `*CommandHandler.cs`, `*CommandValidator.cs`, `*Query.cs`, `*Dto.cs`.
- English XML docs (`CS1591`/`SA1600`) required on all public types and members (`<summary>`, `<param>`, `<returns>`).
- Syntax/naming (`.editorconfig`): file-scoped namespaces, `using` outside namespace, `var`, primary constructors, collection expressions (`[...]`), explicit accessibility, `sealed` internal classes (`CA1852`), forward `CancellationToken` (`CA2016`), CRLF/UTF-8/4-space; `_camelCase` private fields, `s_camelCase` static readonly, `ALL_UPPER` consts, `IPascalCase` interfaces.
- Update `src/FatturaFacile.Application/Common/Mappings/MappingProfile.cs` deterministically for new DTOs/entities and verify with `AutoMapperConfigurationTests`.

## Pure MVVM & WPF
- Zero code-behind: `*.xaml.cs` contains ONLY `InitializeComponent()` (only `App.xaml.cs` bootstraps host/auth and `MainWindow.xaml.cs` binds DataContext). Never add UI event handlers in code-behind.
- ViewModels inherit `ObservableObject`, use `[ObservableProperty]` on private `_fields` (not partial properties; `MVVMTK0042=none`), `[RelayCommand]` for actions, and `ISender` for MediatR.
- Apply `sfSkinManager:SfSkinManager.VisualStyle="FluentDark"`; use XAML bindings and `Microsoft.Xaml.Behaviors.Wpf`.

## Localization (it, de, fr, en) & Country Strategies (CH, IT)
- Supported cultures (`LocalizationService`): `it-IT` (default fallback), `en-US`, `de-CH`, `fr-CH`.
- Update ALL 4 resource files together in `src/FatturaFacile.Wpf/Localization/`: `Strings.resx` (`it`), `Strings.de.resx` (`de`), `Strings.fr.resx` (`fr`), `Strings.en.resx` (`en`). Never hardcode user-facing text (`CA1303`); verify with `LocalizationTests`.
- Regional rules live in `ICountryStrategyFactory` (never `if (isSwiss)` checks in entities/views):
  - `CH`: `CHF`, 0.05 cash rounding (`Math.Round(x * 20m) / 20m`), QR-bill SPC 0200 (`SwissQrBillPayloadBuilder`, structured addresses, QRR w/ QR-IBAN or SCOR), Swiss payroll preview (not Swissdec-certified; no ELM).
  - `IT`: `EUR`, 0.01 `AwayFromZero` rounding, FatturaPA v1.2 XML (`FatturaPaXmlBuilder`, FPR12/FPA12, split payment, reverse charge, ritenuta, bollo > €77.47), Italian payroll preview.
- Never overstate regulatory certification; check [COMPLIANCE.md](COMPLIANCE.md).

## Frontend i18n dictionaries (source of truth)
- The Angular UI strings (it, en, de, fr; ~74k keys each) live in `src/FatturaFacile.Infrastructure/Persistence/Seeding/Data/frontend/{it,en,de,fr}.json` (embedded, flat `GROUP.KEY` -> text, identical keys and placeholders across languages) and are read by `FrontendTranslationCatalog`; `EfTranslator` serves them below the rows of the `translations` table (it-CH/it-IT <- it, de-CH <- de with ss, fr-CH <- fr).
- A Release build of `FatturaFacile.Api` exports the served dictionaries (catalog + core/slice seeds) to `docs/i18n/{it,en,de,fr}.json` (`FatturaFacile.Api.dll --export-i18n <dir>`, `SeededDictionaryExporter`); commit them. CI (`git diff --exit-code -- docs/i18n`) and `CommittedExport_IsUpToDate` fail when stale. The Angular specs read these files.

## Multi-Tenancy, SQLite & Security
- Tenant-private entities: `ITenantScopedEntity` (`Guid TenantId`); shared defaults: `IOptionalTenantEntity` (`Guid? TenantId`, `null` = global read-only); timestamps: `IBaseEntity`.
- Never bypass `TenantSaveChangesInterceptor` (blocks modifying/deleting `TenantId == null` with `InvalidOperationException`, auto-sets `TenantId`, stamps UTC `CreatedAt`/`UpdatedAt`). Verify with `MultiTenantSecurityTests`.
- SQLite offline-first (`fattura-facile.sqlite`, WAL, FK on). New EF migration:
  - `dotnet tool restore && dotnet ef migrations add <Name> --project src/FatturaFacile.Infrastructure --startup-project src/FatturaFacile.Api --output-dir Persistence/Migrations`
- Security: Windows Hello (`UserConsentVerifier`) fail-closed in Release (Debug fallback only); AES-256-GCM (`AesGcmFieldEncryptor`) + DPAPI for PII; PBKDF2 password hashing; no weak crypto/randomness (`CA5350`–`CA5403`).

## Quality Gates
- Mandatory before any commit/push (zero warnings, zero errors):
  - `dotnet build --configuration Release`
  - `dotnet test --configuration Release --no-build`
- Format check/fix: `dotnet format` / `dotnet format --verify-no-changes`.
- NEVER push to `origin dev` unless all quality gates pass with zero warnings/errors.

## Strict Git Workflow (dev Only, ZERO PRs, ZERO Leftovers)
- Integrate directly into `dev` via local merge from primary repo root:
  - `git checkout dev && git pull --rebase origin dev && git merge --no-ff <branch>`
- FORBIDDEN: NEVER commit, merge, or push to `main`. NEVER create Pull Requests (`gh pr create` / `gh pr`).
- Conflict resolution: resolve all merge conflicts autonomously preserving Clean Architecture, strict types, `TreatWarningsAsErrors`, and all 4 locales (`it`, `de`, `fr`, `en`).
- Mandatory end-of-task cleanup after pushing `origin dev`:
  - Delete merged local/remote feature branches: `git branch -D <branch>` and `git push origin --delete <branch>`.
  - Remove any linked worktree: `git worktree remove --force <path> && git worktree prune`.
  - Delete all temporary/debug files so `git status` is completely clean.
- Reference docs: [ARCHITECTURE.md](ARCHITECTURE.md) | [CONTRIBUTING.md](CONTRIBUTING.md) | [COMPLIANCE.md](COMPLIANCE.md).
