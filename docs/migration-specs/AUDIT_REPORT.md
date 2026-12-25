# Migration audit report

Audited commit: `6e8f93094` (`dev`), 2026-12-24. Reference: `_web-api_laravel` and `docs/migration-specs/modules/`. No source file was changed, nothing was pushed and no test was run.

## 1. Executive summary

| Measure | Result |
|---|---|
| Ticked items in `PROGRESS.md` | 338 checkboxes: 337 backend items audited, plus frontend `D1` (not audited) |
| Debug build of `FatturaFacile.Api` | Succeeded, 0 warnings, 0 errors, **with analyzers and warnings-as-errors off** |
| Module rows in the gap table | 95 |
| Rows rated Critical / High / Medium / Low | 7 / 13 / 24 / 50 |
| Modules verified 100% complete | **None can be certified.** Business rules and FormRequests were not compared line by line |

The port is broad: almost every claimed route exists. The problems are in what sits behind the routes. Some ticked slices are not wired at all, several answer success while doing nothing, and many gaps have no follow-up slice in `PROGRESS.md`.

> **Update:** bugs 1 and 2 (B1, B2) are fixed on local `dev` by merge `8ad01cf01`, not pushed. The findings, counts and severities below describe the audited commit `6e8f93094`.

**Critical runtime and DI bugs**

1. Currencies handlers and validators are not registered, so FX revaluation, exposure, sync and currency settings endpoints return 500 (confirmed at runtime).
2. Eight WMS AutoMapper profiles are not registered, so mapping 19 types fails as soon as there is data (confirmed against the real `AddApplication()`).
3. Product references are not validated: any non-empty GUID is accepted, including another tenant's.
4. Customer portal sign-in links take their host from the request `Host` header.
5. The web payroll run applies Swiss rules to Italian companies and never pays a 13th salary.
6. A fake Aruba gateway is registered in every environment, so invoices show as sent but are never transmitted.

### How this was checked, and what was not

| Check | Method | Limit |
|---|---|---|
| Route parity | OpenAPI of the running API against `php artisan route:list` and the module specs | Path and verb only. Query/body contracts and status codes not compared per endpoint |
| Runtime probe | 4411 operations on a throwaway SQLite database, 166 skipped, POST/PUT bodies `{}`, random ids | Empty database: paths that need data were not exercised. 11 responses were 500, 3 were 503, 41 were 415 (upload routes not exercised) |
| DI and mapping | Console harness calling `AddApplication()` | `Infrastructure.Desktop` was not built; its registrations are **not verified** |
| Database | `EnsureCreated` plus all seeders on SQLite | PostgreSQL, migrations and LINQ translation with data **not verified** |
| Seeders | Key comparison over 150 translation files: no file misses a locale | Unseeded codes found by pattern search; list may be incomplete. Translation quality not checked |
| Tests | Presence, by file name, route and status assertions | Nothing run, no coverage measured |
| Business rules | Sampled in code (payroll, Aruba, portal, treasury, billing, sales orders, procurement, inventory stubs) | All other modules: route, registration, README and test presence only |
| Architecture | No `TODO`/`FIXME`/`HACK` and no `NotImplementedException` in `src`; no EF/ASP.NET usings in Application; no `System.Windows` in Infrastructure | English and XML doc rules depend on analyzers, which were off. UUIDv7 use not verified (`Guid.NewGuid()` still appears in Application and Domain) |
| Tenancy | Marker interfaces on domain entities | 11 entities with a `TenantId` carry no marker (`CustomsTaricCode`, `FreeTradeAgreement`, `PaymentTermInstallment`, `PriceListItem`, `UserTenantRole`, `SecurityAuditEntry`, `UserSession`, `IdempotencyRecord`, `TenantAccessRequest`, `TenantMembership`, `GrIrAccountMapping`). Mostly identity or child rows; isolation **not verified** |
| Idempotency | A global `IdempotencyMiddleware` handles `Idempotency-Key` (`Api/Hosting/ApiPipeline.cs:63`) | Per-endpoint concurrency not verified except the races listed below |
| Not checked | GitHub Actions status, `dotnet format`, Qodana, FIX1-3 individually | |

Status of evidence below: **[run]** reproduced at runtime or in the harness, **[code]** read in source, not reproduced.

## 2. Critical blockers (fix immediately)

Paths are relative to `src/`.

### B1. Currencies handlers and validators are not registered (FIXED) [run] (T1-80, T1-81, B3f)
- `FatturaFacile.Application/ApplicationLayerRegistration.cs:156` lists only `FatturaFacile.Application.Currencies.Rates`.
- Missing: `Currencies.Exposure` (1 handler), `Currencies.Revaluations` (5), `Currencies.Settings` (2), `Currencies.Sync` (2), and their validators.
- 500 on `GET|POST accounting/fx-revaluations`, `GET accounting/fx-revaluations/{id}`, `POST .../{id}/post`, `.../reverse`, `GET currencies/exposure`, `GET currencies/sync-runs`, `POST currencies/rates/sync`, `GET|PUT settings/currencies`.

### B2. Eight AutoMapper profiles are never added (FIXED) [run] (T1-39..T1-44)
- `ApplicationLayerRegistration.cs` (`AddProfile` calls, lines 281-356) omits `WmsCrossDock`, `WmsManifest`, `WmsPacking`, `WmsPallet`, `WmsPickingTask`, `WmsPickingWave`, `WmsScanEvent` and `WmsShipment` `MappingProfile` (folder `Mapping/`).
- 19 maps throw `AutoMapperMappingException: Missing type map`: shipments, packing sessions, pallet builds, picking tasks and waves, scan logs and events, cross-dock and manifests.
- List endpoints answer 200 on an empty database, which hides the fault.

### B3. Product references are not validated [code]
- `FatturaFacile.Infrastructure/InfrastructureLayerRegistration.cs:196` registers `DeferredProductLookup`; `ExistsAsync` returns `productId != Guid.Empty`.
- Used by invoices, credit and debit notes, orders, quotes, purchase orders, price lists, special prices, rebates, recurring contracts and blanket agreements. Laravel validates `exists:products,id`. The product tables now exist.

### B4. Portal magic links can be poisoned through the Host header [code] (T2-1)
- `FatturaFacile.Api/Controllers/PortalAuthController.cs:84-86` builds the base URL from `Request.Host`; `FatturaFacile.Application/Portal/Auth/RequestPortalLinkCommandHandler.cs:77-86` uses it when the portal has no custom domain. `appsettings.json:22` has `AllowedHosts: "*"`.
- The endpoint is anonymous, so a forged header puts a valid sign-in token in a link to another host. Laravel uses `config('app.frontend_url')`.
- Today the mailer discards mail (see section 3), so this goes live with the first real transport. A reverse proxy that enforces Host would block it (deployment not checked).

### B5. Payroll computes wrong payslips [code]
- **Italian companies get Swiss payroll.** `PayrollRunsController.cs` `POST payroll/runs/calculate` never looks at the company country. Laravel selects the engine by country (`PayrollRunController.php:105`).
- **Swiss cases are wrong** (`PayrollManagement/PayrollMonthCalculator.cs`): salary is divided by 12-14 instalments but no 13th/14th line is paid (150-171); wage-type subject flags are ignored (55-70); BVG gets `dateOfBirth: null` (73) and is divided by instalments although there are 12 runs (74). The full `SwissPayrollEngine` exists and is not used by the web run.
- Neither the Italian case nor the 13th salary is in README "Known gaps".

### B6. Aruba invoices are reported sent but never transmitted [code] (aruba)
- `FatturaFacile.Infrastructure/Aruba/ArubaInfrastructureRegistration.cs` registers `InProcessArubaGateway` and the simulator in every environment and decorates `ISdiGateway`; uploads return `Sent` with a `SIM-SDI-...` id.
- The simulator endpoints (fake SDI notifications and received invoices) need only invoicing write; the probe got 201 from `aruba/simulator/received-invoice` in Development. Laravel allows the simulator only for the demo environment.

## 3. Other High and Medium findings

### Missing endpoints under ticked items
- **app-v1-settings (A4): 24 of 27 routes missing** (access options/audit/limits/matrix/roles/teams, invitations, user add/import/update/remove/suspend/reactivate/unlock). No code creates a `TenantInvitation`: an owner cannot invite, change or remove a member.
- **Inventory is marked complete, 9 routes missing:** 5 under `invoicing/product-charges`, 4 public `portal/...` stock routes. Nothing creates a `PortalMovementRequest`, so the approval flow has no input. Untracked.
- **app-v1-core:** README lists 142 unported endpoints. `PROGRESS.md` says Phase C specs cover them; for most (appointments, attachments, audit logs, translations, preferences, branding, VIES, documents PDF, foreign trade, SDI webhooks, POS, field service and others) no spec or slice does.
- **Auth (A5/A5c):** 7 routes missing (push 2FA pending/decision/challenge/status, WebAuthn challenge options, SSO redirect and exchange). The runtime list also shows per-factor 2FA paths that the API serves through generic `{method}` routes; those are not gaps. SAML answers 503.
- `sales-orders` CRUD/cancel/confirm (7) missing; the API has `sales/orders`. `PATCH treasury/bank-accounts/{id}` missing.

### Success answers that do nothing
- Sales order ATP and availability always report full stock (`CheckSalesOrderAtpQueryHandler.cs:30-45`); reserve answers "stock reserved" without reserving (`ReserveSalesOrderCommandHandler.cs:40-62`); delivery note dispatch moves no stock; returns do not restock.
- `DeferredEcommerceCatalog` and `DeferredLowStockReader`: catalog sync does nothing, the low-stock widget is always empty.
- `LoggingAuthMailer`, `LoggingSmsSender`, `LoggingPortalMailer`, `LoggingSignatureNotifier`, `LoggingQuoteOtpSender`: password reset, verification, 2FA, portal sign-in and signature codes cannot be delivered. Reports "send now" answers `Queued: true` with no transport.
- The audit ledger records no business events and creates no checkpoints (T1-4).
- Payroll finalize/reopen posts and reverses nothing in the general ledger.

### Security and integrity
- `procurement_period_closing` and `procurement_confirmation_review` are not enforced: any procurement writer can close GR/IR periods and approve over-tolerance confirmations.
- `GET settings/users` is open to any tenant member; Laravel requires module `system`.
- Employees lose access to their own payslips and salary certificates, while any `payroll.read` holder sees all.
- Payroll reopen lacks the "latest run only" guard.
- Concurrent subscription billing can issue duplicate invoices: the index on `InvoiceScheduleConfiguration.cs:39` is not unique and there is no lock. Same race on down-payment installment emission. [code]
- Bank, cash and payment-line balances can lose updates (no concurrency token).
- A refused subscription billing still saves partial work and consumes an invoice number.
- Sensitive-read audit is not ported (payroll, HR, treasury).
- Preservation seal of journal book and payslips needs only read level; the conservator is a local fake in all environments.
- `AiGovernance` policy and Italian annual VAT finalize answer 409 under concurrent first calls (unique constraint race). [run]

### Other defects
- `POST payroll/hiring-simulations` returns 500 without `year` (`HiringSimulator.cs:23`); should be 422. [run]
- Quality area10 dashboard returns null inspection and 8D indicators although the data exists.
- Stand-ins left after the real module arrived: `NoOpenProductionOrders`, `NoSupplierNcrSource`, `PendingContractDocumentLibrary`, `NoBudgetConfiguredGateway`, `NoProductCategoryLookup`.
- Supplier eligibility is checked at order creation but not on update or send.
- Scheduled jobs are mostly not ported (reorder rules, valuation, cycle counts, period close, lot expiry, ecommerce sync, AI scoring are recorded nowhere).
- Exports answer 503: payables aging, ROPA, pain.001 (stale, treasury has it), customer statements, Italian VAT print/CU/summary.
- Unseeded codes: agent A's pattern search found about 92 `problems.*` codes and 14 message keys (may include a few non-codes); others include `portal_*`, `gelato_rule_violation`, `logo_type_unsupported`, `ocr_job_confirm_forbidden`, `barcode_generation_failed`, `safety_sheet_mail_unavailable`, `tenant_required`. Clients get English text.

### Test gaps
Unit and HTTP test files exist for nearly all modules, but 409 cases are rare or absent in billing, quality, credit, debt, rebate, lease and sales tests, and no test targets the races above. No test caught B1 or B2, so add a test that resolves every handler and every map from the real `AddApplication()`.

## 4. Module-by-module gap table

Route columns are Laravel / .NET counts. "OK" or "none" means nothing was found in the checks listed in section 1, not that parity is proven.

| Slice / Module | Laravel Routes | .NET Routes | Missing / Partial Endpoints | Stubbed Ports / Fake Defaults | Test Gaps | 5-Locale Seeder Status | Severity |
|---|---|---|---|---|---|---|---|
| A1 CRM, A4 alerts | part of app-v1-core | complete for the claimed groups | none found | none found | none obvious (403/404/409 present) | OK apart from shared codes | Low |
| A2 sales, B1d, invoicing (B1a-B1d) | 115 | 108 | 7 `/api/v1/sales-orders` CRUD/cancel/confirm; atp, availability, reserve, replenishment stubs | DeferredProductLookup; unavailable statement exporter/mailer | no 409 assertion in quote/order/DDT tests | invoice, DDT, return, quote codes missing | High |
| A3 purchases | complete | complete | pain.001 export 503 | UnavailableSupplierPaymentFileExporter; DeferredProductLookup | passive invoices: no 401/403/404 in the passive-invoice test file found by route | missing codes (fatturapa, qr bill, export) | Medium |
| A4 settings (claims app-v1-settings) | 27 spec | 3 | 24: access roles/teams/matrix/limits/audit, invitations, user add/update/remove/suspend/import | none | cannot test what is absent | n/a | High |
| A4 rest of app-v1-core | 352 spec | 147 spec routes unmatched by the static spec comparison (README lists 142 unported) | most have no follow-up slice | several | n/a | n/a | High |
| A4b privacy | 25/25 | 25/25 | ROPA export 503 | UnavailableRopaRegistryExporter, EmptyPiiFieldReader | 401/403 thin (2/3 assertions) | 6 dsar codes missing | Medium |
| A5 auth and security | 89 spec | about 9 real misses | push 2FA (6), WebAuthn challenge options, SSO exchange, SSO redirect | SAML, push gateway unavailable; logging mailer and SMS sender; NullBreachedPasswordChecker | adequate (401/403/404 present) | largest gap: 2FA, SSO, SCIM, reset/verification codes and 2FA messages | High |
| B1e sales-bounded-context | 47 | 47 | none | none found | handler tests thin (self-declared) | 6 codes missing | Low |
| B2a-c accounts-payable | 43 | 43 | aging xlsx/pdf 503 | UnavailablePayablesAgingExporter | adequate | export code OK at runtime (Italian) | Medium |
| B2d-m procurement, app-v1-procurement | 133 + 33 | all | routes complete | NoSupplierNcrSource, NoBudgetConfiguredGateway, LoggingRfqNotifier | adequate (107 Forbidden, only 4 Conflict) | 6 requisition codes missing | High (authorization) |
| B3 general-ledger | 221 + 3 | all | none; FX revaluation routes return 500 (B1) | none left of the journal stand-ins | good (815 facts) | 7 message keys missing | Critical |
| B4 banking | 17/17 | 17/17 | none | none found | no 409 assertion | `invalid_camt_file` missing | Low |
| B5a-b swiss-vat | 26 | 26 | none | none found | adequate, thin 401/403 | OK (not sampled) | Low |
| B5c-f italian-vat, app-v1-tax | 48 + 4 | all | PDFs/CU/annual summary 503; daily takings read-only | 3 Unavailable renderers | adequate | `record_failed` missing | Medium |
| B6a-b sdi, swiss-fiscal | 22 + 4 | all | channel poll, quarantine retry and aruba webhook stubs | as left | no 409 assertion | OK (not sampled) | Medium |
| B6c-d swiss-ebill | 26 | 26 | none | none found | adequate | OK (not sampled) | Low |
| B6e-f fiscal-engine, invoice leftovers | 11 | 11 | resolveTax/RFC3161 not ported (per README); reminders only `queued` | reminders not sent | thin but present | 2-3 fiscal keys unseeded (may not be error codes) | Medium |
| FIX1-3 | n/a | n/a | not re-verified (FIX1 is covered by the DI/EF audit) | n/a | n/a | n/a | unverified |
| inventory (T1-17..31d) | 217 (spec) | 208 | 9 (section 3); portal-requests approve/reject unreachable | DeferredCarrierGateway (502), UnavailableSafetySheetMailer (503) | present | missing `safety_sheet_mail_unavailable` | High |
| app-v1-ecommerce (T1-7) | 8 | 8 | routes ok; catalog operations are no-ops | DeferredEcommerceCatalog | present, thin 401/403/tenant | ok | High |
| app-v1-dashboard (T1-7) | 5 | 5 | low-stock widget always empty | DeferredLowStockReader | no 404 case | ok | High |
| pricing (T1-54/55) | 25 | 25 | ok | DeferredProductLookup | present | missing 2 codes | Critical |
| agent-commissions (C1e-g) | 35 | 35 | ok; no auto accrual | NoProductCategoryLookup, UnavailableCommissionStatementMailer | present | ok | Medium |
| app-v1-audit (T1-4) | 10 | 10 | routes ok; ledger records no business events | checkpoints never created | present | ok | High |
| app-v1-recurring-contracts (T1-11/12) | 18 | 18 | no scheduled billing | - | present | ok | Medium |
| app-v1-reports (T1-13) | 14 | 14 | routes ok; nothing is mailed, summary sections empty | no IDailySummarySection registered, no transport | present | ok | Medium |
| app-v1-inventory (T1-8) | 9 | 9 | ok | - | present | missing `barcode_generation_failed` | Low |
| wms (T1-32..45) | 203 | 203 | ok; preview POSTs allow read-only | 8 AutoMapper profiles not registered (B2); LoggingVlmGateway (accepts, sends nothing), NullAdrLoadAssessor (both in README) | present | ok | Critical |
| goods-receiving (T1-46/47) | 24 | 24 | ok | NCR does not reach supplier rating (NoSupplierNcrSource, README) | present | ok | Low |
| returns (T1-48..51b) | 57 | 57 | ok | overdue scan is manual only (README) | present | ok | Low |
| rma-engine (T1-52/53) | 18 | 18 | ok | loyalty clawback always 0 (README) | present, no 409/401 found | ok | Low |
| quoting (T1-56/57) | 21 | 21 | ok; signature e-mail/SMS codes never delivered | LoggingQuoteOtpSender, LoggingSmsSender | present | ok | Medium |
| app-v1-cpq (T1-5/6) | 22 | 22 | ok | no mail transport | present | ok | Low |
| ai-cognitive (C1h/i) | 16 | 16 | routes ok; model features refuse by design | UnavailableAiProviderGateway, UnavailableGovernedQueryExecutor, NoPredictiveSignals | present | ok | Medium |
| ai-orchestrator (C2a) | 9 | 9 | ok; no vendor driver | UnavailableAiProviderDriver/Probe | present | ok | Medium |
| ai-governance (T1-1/2) | 27 | 27 | ok | UnavailableRoutingProbe | present | ok | Low |
| app-v1-mobile (T1-9/10) | 29 | 29 | approvals inbox empty, decision always 404 | UnavailableMobileApprovalGateway (README) | present | missing `tenant_required` | Medium |
| app-v1-admin (T1-3) | 11 | 11 | ok (README lists unported roles/SoD) | - | no unit tests found by name | ok | Low |
| app-v1-system (T1-16) | 9 | 9 | ok; no scheduled backup (README) | - | present | ok | Low |
| app-v1-scim (T1-14/15) | 16 | 16 | ok (pre-existing code) | - | not re-checked | ok | Low |
| academy (C1a, FU1) | 11 | 11 | ok | - | present, few (about 12 HTTP facts) | ok | Low |
| adventure-parks (C1b-d) | 43 | 43 | ok | - | present | ok | Low |
| T1-58..63 contracts | 81 | 81 | `contract-register/.../documents` (3) partial: empty list, 422, 404. Customer contracts 404 | `PendingContractDocumentLibrary` | 409 thinly covered | OK | Medium |
| T1-64..66 subscription-billing | 41 | 41 | Portal route unreachable (nothing creates links) | portal token minimal | No 409 and no concurrency tests | OK | High |
| T1-67 down-payments | 15 | 15 | none | none seen | 1 HTTP file; no 403 and no tenant isolation case found | OK | High |
| T1-68..70 rebates (L2) | 32 | 32 | none | none seen | No 409 HTTP test despite optimistic-lock design | OK | Low |
| T1-71..81 treasury | 166 | 165 | `PATCH treasury/bank-accounts/{id}`; currencies and FX revaluation routes return 500 (B1); collections routes work on a table nothing fills | `UnavailableSddPreNotificationMailer`; SNB/ESTV feeds fail | Few 409 tests | OK | Critical |
| T1-82..84 bills-portfolio (L2) | 40 | 40 | none | none seen | No 409, 422 or tenant cases found in HTTP tests | OK | Medium |
| T1-85..86 collection-remittances (L2) | 29 | 29 | none | none seen | Thin: 10 HTTP facts, no 409 | OK | Low |
| T1-87..90 credit-management (L2) | 56 | 56 | none | none seen | No 409; few 422 | OK | Low |
| T1-91..93 debt-collection (L2) | 45 | 45 | none | Logging dunning transport and enforcement channel (documented) | No 409 | OK | Medium |
| T1-94..95 liquidity (L2) | 19 | 19 | none | `LoggingLiquidityAlertNotifier` | No 409 | OK | Low |
| T1-96..99 fx-hedging (L2) | 52 | 52 | none | none seen | not quantified | OK | Low |
| T1-100..103 asset-management (L2) | 59 | 59 | none | none seen | not quantified (unit and HTTP files exist) | OK | Low |
| T1-104 lease | 14 | 14 | none | none | Only 3 HTTP facts, no 409; 1 unit file | OK | Low |
| T1-105..107 analytical (L2) | 38 | 38 | none | none seen | no 409 | OK | Low |
| T1-108..110 controlling (L2) | 42 | 42 | none | `bi_sales_margin_facts` written by nothing (PROGRESS line 221) | no 409 | OK | Medium |
| T1-111..114 budgeting (L2) | 57 | 57 | none | Requisition budget preview still on `NoBudgetConfiguredGateway` | 15 HTTP facts for 57 routes | OK | Low |
| T1-115..116 industrial-cost (L2) | 28 | 28 | none | driver sync fed by warehouse movements only | thin | OK | Low |
| T1-117..118 mfg-costing (L2) | 24 | 24 | none | none (port replaced) | thin | OK | Low |
| T1-119..127 manufacturing (L2) | 131 | 131 | none | see README gaps | 21 HTTP facts for 131 routes, no tenant case found | OK | Medium (coverage) |
| T1-128 mrp (L2) | 9 | 9 | none | none seen | 2 HTTP facts, no 403 | OK | Low |
| T1-129 mps (L2) | 14 | 14 | none | none seen | 2 HTTP facts | OK | Low |
| T1-130..132 plm (L2) | 40 | 40 (one differs only in parameter name) | none | `NoOpenProductionOrders` | no 409 | OK | Medium |
| T1-133..141 quality, inspection | 117 | 117 | `area10/dashboard` inspection and 8D indicators always null | Procurement still uses `NoSupplierNcrSource` | about 1 to 4 HTTP facts per file; 409 almost absent | OK | High |
| T1-142..146 quality-maintenance (L2) | 65 | 65 | none | none seen | 14 HTTP facts for 65 routes, no 409 | OK | Low |
| T1-147..150 cmms (L2) | 49 | 49 | none | `LoggingCmmsReorderNotifier` | 10 HTTP facts for 49 routes | OK | Low |
| T1-151..160 projects (L2) | 149 | 149 | none | `LoggingProjectEvmAlertNotifier` | adequate presence | OK | Low |
| T1-161..162 portfolio (L2) | 17 | 17 | none | none seen | 4 HTTP facts, no 403 | OK | Low |
| T1-163..164 resource-planning (L2) | 26 | 26 | none | leave, CRM and certificates not fed (PROGRESS line 278) | 10 HTTP facts | OK | Low |
| human-resources | 252 | 252 | `hr/recruiting/*` requires `hr` where Laravel has no module middleware (stricter) | Sensitive-read audit absent for some reads | Shifts, goals, talent thin (about 4 HTTP tests each) | OK | Low |
| attendance | 41 | 41 | none seen | none seen | none seen | OK | Low |
| leave-management | 33 | 33 | Self-approval block not seen (unverified against Laravel) | none seen | none seen | OK | Low |
| shift-planning | 20 | 20 | none seen | none seen | No cross-tenant case seen (lexical check) | OK | Low |
| travel | 35 | 35 | none seen | `ITravelExpenseSource` is Unavailable (README 557) | No 409 case seen | OK | Medium |
| expense | 33 | 33 | none seen | none seen | none seen | OK | Low |
| payroll | 117 | 117 | payroll defects (B5, section 3); one 500 without `year` | Sends no payslip mail (README 549); hiring-simulation employer pension = employee pension | No Italian-company run test seen | OK | Critical |
| italian-payroll | 16 | 16 | The generic `payroll/runs/calculate` bypasses it (B5) | none seen | none seen | OK | Low (see B5) |
| documents | 66 | 66 | none at route level | none seen | none seen | OK | Low |
| document-trust | 31 | 31 | Journal-book and payslip preservation seal require ledger/payroll read, not write | none seen | none seen | OK | Medium |
| digital-preservation | 23 | 23 | none seen | Deterministic local conservator registered in every environment | none seen | OK | Medium |
| electronic-signature | 32 | 32 | No signable-document sources; no external providers | `LoggingSignatureNotifier` discards mail and SMS OTP | none seen | OK | High |
| print-designer | 18 | 18 | preview is read level | none seen | none seen | `logo_type_unsupported` unseeded | Low |
| ocr | 12 | 12 | No `IOcrConfirmationTarget` registered | as left | No 409 beyond one case | `ocr_job_confirm_forbidden` unseeded | Medium |
| aruba | 44 | 44 | Real client absent | In-process fake gateway and simulator in all environments | Tests cover the fake only | OK | Critical |
| pagopa-ebill-hub | 43 | 43 | none seen | Sandbox guarded in production | Concurrent duplicate webhook not verified | OK | Low |
| esterometro | 19 | 19 | classify-preview is read level | none seen | none seen | OK | Low |
| intrastat | 19 | 19 | none seen | none seen | No 409 case seen | OK | Low |
| customs 1-2 | 28 | 28 | 3-6 unticked | none seen | No 409 case seen | OK | Low |
| tax-engine | 19 | 19 | none seen | none seen | none seen | OK | Low |
| tax-payments 1 | 15 | 15 | 2-3 unticked | none seen | One HTTP file (6 tests), no 403 seen | OK | Low |
| app-portal T2-1..3 | all claimed | no misses | Magic-link host poisoning; local fake payment link (README 3636) | `LoggingPortalMailer` discards magic links and OTP | No 409 case | `portal_*` problem codes unseeded | Critical |
| gelato | 26 | 26 | none seen | none seen | Little cross-tenant coverage | `gelato_rule_violation` unseeded | Low |
| assistant | 7 | 7 | ask/feedback/delete are read level where Laravel needs write | none seen | none seen | OK | Low |
| associations 1 | 14 | 14 | rest unticked | Local fake payment link (T2-8) | One HTTP file, 3 tests, no 403 or 422 | OK | Medium |

## 5. Follow-up slice plan

In priority order. Each slice stays within 10-15 endpoints and reuses the existing tables and handlers. Add each id to `PROGRESS.md` so the gap is tracked.

### P0: blockers
| Id | Scope | Done when |
|---|---|---|
| ~~FIX4~~ (done) | Register the 4 Currencies namespaces and 8 WMS profiles (B1, B2) | A test resolves every handler, validator and map from `AddApplication()` |
| FIX5 | Real tenant-scoped `IProductLookup` and `NoProductCategoryLookup` replacement over `CatalogProduct` (B3) | Unknown and foreign-tenant ids give 422 |
| FIX6 | Portal link base URL from configuration only (B4) | Forged `Host` does not change the link |
| FIX7 | Aruba: simulator and in-process gateway only in development/demo (B6) | Production start fails or refuses uploads without a real client |
| FIX8a | Payroll: route by company country to the existing Italian engine (B5) | Italian run produces no AHV/ALV/BVG lines |
| FIX8b | Payroll: use `SwissPayrollEngine` in the web run (13th salary, flags, BVG); reopen guard; `year` validation | Parity cases against Laravel pass in CI |
| FIX9 | Unique index or locking for subscription billing and installment emission; roll back refused billing | Second concurrent call gives 409 |
| FIX10 | GR/IR, confirmation-review and `settings/users` permissions | 403 tests for each |

### P1: missing features under ticked items
| Id | Scope | Endpoints |
|---|---|---|
| A4c | Settings access: options, audit, limits, matrix, roles, teams | about 13 |
| A4d | Settings invitations and user management | about 11 |
| T1-31e | Invoicing product charges | 5 |
| T1-31f | Public portal stock and movement requests | 4 |
| A5d | Push 2FA, WebAuthn challenge options, SSO redirect and exchange | 7 |
| FIX11 | Mail and SMS transport behind the `Logging*` ports | 0 |
| FIX12 | Sales reserve, ATP, availability over real stock; delivery note and return stock movements | about 8 |
| FIX13 | Replace obsolete stand-ins (ecommerce catalog, low stock, NCR, production orders, contract documents, budget, area10 KPIs) | 0 |
| FIX14 | Payroll GL posting and reversal; employee self-service payslips and certificates | about 6 |
| T1-4b | Write business events and checkpoints to the audit ledger; sensitive-read audit | 0 |
| FIX15 | Concurrency tokens on bank, cash and payment-line balances | 0 |

### P2: completion and hygiene
| Id | Scope |
|---|---|
| CORE-n | Inventory the 142 unported app-v1-core endpoints, drop those owned by other specs, then slice by area (at most 15 each) |
| JOBS-n | Port scheduled jobs: inventory first, then ecommerce, billing, expiry, backups |
| SEED1 | Seed the missing codes in 5 locales and add a test that every code used has a key |
| EXP1 | Exports that answer 503, one slice per module |
| MISC1 | `PATCH` bank account, supplier eligibility on update/send, decide on `sales-orders` aliases, level differences on preview POSTs |
| TEST1 | 409, tenant isolation and positive-path tests for thin modules |
| DOC1 | Update stale README and `PROGRESS.md` notes; add follow-up ids for every known gap |
| VERIFY1 | Line-by-line FormRequest and service parity for modules checked only at route level; PostgreSQL run; `Infrastructure.Desktop` build and DI check |
