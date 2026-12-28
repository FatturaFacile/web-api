# Fattura Facile API

.NET 11 REST API of Fattura Facile (`C:\dev\fattura-facile\web-api`, organized with `src/` and `tests/`). It serves two clients:

- the **Angular SPA** (`C:\dev\fattura-facile\web-frontend`), authenticated with an HttpOnly session cookie plus double-submit CSRF protection;
- the **WPF desktop client**, authenticated with bearer access/refresh tokens.

The Domain, Application and Infrastructure layers ship as NuGet packages, so the WPF client reuses the same entities,
CQRS handlers, access rules and EF Core persistence.

## Tech Stack

- **Runtime & Framework**: Latest .NET & ASP.NET Core (Clean Architecture, Minimal Hosting, OpenAPI)
- **Persistence**: Entity Framework Core with **SQLite** (local development & integration tests) and **PostgreSQL** (`Npgsql.EntityFrameworkCore.PostgreSQL`, production/staging)
- **CQRS & Mapping**: MediatR, FluentValidation, AutoMapper
- **Authentication & Security**: ASP.NET Core Identity (cookie + bearer tokens, 2FA/TOTP, WebAuthn passkeys via Fido2NetLib, OIDC/SAML SSO, SCIM 2.0, CSRF antiforgery, Data Protection)
- **Observability**: Serilog structured logging with `X-Correlation-Id` propagation, health checks (`/health/live`, `/health/ready`)
- **Testing & Quality**: xUnit, Moq, Coverlet, `TreatWarningsAsErrors` with full analyzer suite

## Solution layout

| Project | Package | Role |
| --- | --- | --- |
| `src/FatturaFacile.Domain` | yes | Entities (`BaseEnterpriseEntity`, UUIDv7 keys), tenancy/audit/soft-delete contracts, value objects (`LocaleCode`, `EmailAddress`), domain exceptions, `IRepository<T>` / `IUnitOfWork`. No dependencies. |
| `src/FatturaFacile.Application` | yes | MediatR CQRS (behaviors: logging → validation → idempotency → unit of work), FluentValidation, AutoMapper, `ApiResponse<T>`, the grid protocol (`GridRequest`, `GridQuery`), tenant/company/branch resolution and the hybrid RBAC module gate. No ASP.NET Core dependency. |
| `src/FatturaFacile.Infrastructure` | yes | EF Core `ApplicationDbContext` (SQLite / PostgreSQL), named global query filters (tenant, company, soft delete), UUIDv7 / tenant stamping / audit interceptors, repositories, ASP.NET Core Identity stores, idempotency store, database translator, seeders (system roles, 239 module rules, translations in it-CH, de-CH, fr-CH, en, it-IT). |
| `src/FatturaFacile.Infrastructure.Desktop` | yes | Legacy desktop-only services (WPF, Syncfusion, QR codes) moved out of the cross-platform layer. |
| `src/FatturaFacile.Api` | no | Thin ASP.NET Core host: Identity API endpoints, cookie + bearer authentication, CSRF, CORS, tenant context middleware, module authorization, RFC 9457 problem details, API versioning, health checks, rate limiting, OpenAPI. |
| `tests/FatturaFacile.UnitTests` | no | Domain and Application unit tests (xUnit, Moq). |
| `tests/FatturaFacile.IntegrationTests` | no | Infrastructure tests on in-memory SQLite and end-to-end HTTP tests through `WebApplicationFactory`. |

The multi-tenancy, key, naming and deletion rules of the schema are in [docs/data-model.md](docs/data-model.md).

## HTTP contract

All business routes are versioned: `/api/v1/...` (URL segment versioning, `api-supported-versions` response header).

### Authentication

| Endpoint | Purpose |
| --- | --- |
| `GET /api/v1/auth/csrf-cookie` | Issues the antiforgery cookies (`XSRF-TOKEN` readable by JavaScript). Call before login and again after login/logout: the token is bound to the user. |
| `POST /api/v1/auth/login?useCookies=true` | SPA login: sets the `__Host-fatturafacile_session` cookie (HttpOnly, Secure, SameSite=Lax). Requires `X-XSRF-TOKEN`. |
| `POST /api/v1/auth/login` | WPF login: returns `{ tokenType, accessToken, expiresIn, refreshToken }`. |
| `POST /api/v1/auth/refresh` | Exchanges a refresh token for new tokens. |
| `GET /api/v1/auth/profile` | Profile, active tenant and memberships of the current user. |
| `POST /api/v1/auth/switch-tenant` | `{ "tenant_id": "..." }` sets the preferred tenant (`null` clears it). |
| `POST /api/v1/auth/logout` | Revokes the server-side session of the request (the cookie and the bearer token stop working at once, 401 `session_revoked`) and clears the SPA cookies. |
| `POST /api/v1/auth/forgot-password`, `POST /auth/resend-reset-password-email` | Anonymous. Always answers 200 (no account enumeration); sends a one-hour reset token (stored hashed) through `IAuthMailer`. |
| `GET /api/v1/auth/validate-reset-token`, `POST /auth/reset-password` | Anonymous. 400 `reset_token_invalid`, 410 `reset_token_expired`; the new password must satisfy the tenant policy and history. |
| `PUT /api/v1/auth/password` | Changes the password (current password and, when enrolled, a TOTP or recovery code). |
| `GET /api/v1/auth/password-policy`, `POST /auth/password-policy/check`, `GET /auth/password-policy/rules` | Effective password rules and a strength check. |
| `POST /api/v1/auth/resend-verification-email`, `GET /auth/verify-email?token=` | E-mail verification (24 h token). |
| `GET /api/v1/auth/two-factor`, `POST /auth/two-factor/enable` (`/2fa/totp`), `POST /auth/two-factor/confirm` (`/2fa/totp/confirm`), `POST /auth/two-factor/disable` (`DELETE /2fa/totp`), `POST /auth/two-factor/recovery-codes` | TOTP enrolment through ASP.NET Core Identity (authenticator key protected with Data Protection, recovery codes stored as SHA-256 hashes). Identity `/login` accepts `twoFactorCode` / `twoFactorRecoveryCode`. |
| `GET/DELETE /api/v1/auth/two-factor/trusted-devices`, `DELETE .../{id}` | Trusted devices. |
| `GET /api/v1/auth/sessions` (`/profile/sessions`), `POST /auth/sessions/revoke-others`, `DELETE /auth/sessions/{kind}/{id}` (`/profile/sessions/{id}`) | Server-side sessions: a revoked or expired session answers 401 `session_revoked` / `session_expired` for cookies and bearer tokens. |
| `GET/PUT /api/v1/settings/security/policy`, `GET/PUT /settings/security/two-factor`, `GET /settings/security/mfa-report`, `POST /settings/users/{id}/two-factor/reset` | Tenant security policy (password, lockout, session, second factor, IP/country allow-lists, SSO only), module `system`. |
| `GET /api/v1/settings/security/posture` (`/security/posture`), `GET /settings/security/audit`, `GET /settings/security/audit/event-types` | Posture score (A to E) and the hash-chained security audit trail, module `audit_trail`. |
| `GET/POST /api/v1/settings/access/delegations`, `DELETE .../{id}` | Access delegations: `ModuleAccessGate` lends the delegator access to the delegate for an active, unrevoked period. |
| `POST /api/v1/auth/login` (challenge) | When the password is right and the account has a second factor (TOTP, e-mail or SMS) and no valid trusted device (`X-Trusted-Device-Token` header), answers 200 `{ two_factor_required, challenge_token, methods, expires_in, token_mode }` instead of signing in. Only a hash of the 64-hex challenge token is stored. |
| `POST /api/v1/auth/two-factor-challenge` (`/auth/2fa/challenge`) | Anonymous. Completes the handshake with `code`, `recovery_code`, `email_code`, `sms_code` or `push.request_id` (+ `remember_device`, `device_name`): 422 for a bad or expired challenge/code, 403 `two_factor_challenge_exhausted` after 5 wrong answers, then signs in (cookie with `?useCookies=true`, bearer otherwise). A remembered device token is returned in the `X-Trusted-Device-Token` response header. |
| `POST /auth/two-factor/challenge/{email,sms}`, `POST/DELETE /auth/two-factor/{email,sms}/...` | Sends the code of a pending challenge; enrolment of the e-mail and SMS factors (enable needs the current password, then confirm; removal is refused with 403 `two_factor_required` when the policy makes a factor mandatory). Transports are `IAuthMailer` and `ISmsSender` (see Known gaps). |
| `GET/POST /api/v1/auth/passkeys`, `POST /auth/passkeys/options`, `PATCH/DELETE /auth/passkeys/{id}`, `POST /auth/passkeys/login/options`, `POST /auth/passkeys/login` | WebAuthn passkeys through Fido2NetLib (`IPasskeyService`). Registration returns recovery codes with the first passkey; login (anonymous, `?useCookies=true` supported) counts as a strong factor and answers 403 `sso_required` when the tenant is SSO only. |
| `GET/PUT/DELETE /api/v1/settings/security/sso`, `POST .../sso/discovery`, `GET/PUT/DELETE .../saml`, `POST .../saml/metadata` | SSO (OIDC) and SAML provider settings, module `system`; secrets are protected at rest and never returned. |
| `POST /api/v1/auth/sso/{discover,start,callback}`, `GET/POST /auth/sso/oidc/callback`, `POST /auth/saml/start`, `POST /auth/saml/{tenantId}/acs`, `GET /auth/saml/{tenantId}/{metadata,slo}` | OIDC sign-in (discovery, PKCE, state/nonce, ID token validation with `Microsoft.IdentityModel.JsonWebTokens`, JIT provisioning, role mapping, allowed domains, SSO only) and the SAML service provider endpoints. |
| `GET /api/v1/settings/security/scim`, `POST/DELETE .../scim/token`, `GET/PUT .../scim/group-mappings`, `DELETE .../scim/group-mappings/{id}`, `GET .../scim/logs` | SCIM settings (module `system`): the bearer token is shown once at rotation and stored hashed. |
| `/api/v1/scim/v2/{Users,Groups,ServiceProviderConfig,ResourceTypes,Schemas}` | SCIM 2.0 provisioning (`application/scim+json`, bearer SCIM token resolves the tenant). Users map to accounts and tenant memberships, groups to roles through the group mappings. |
| `GET /api/v1/auth/invitations/{token}`, `POST .../{token}/accept` | Anonymous invitation preview (404 for unknown, revoked, accepted or expired) and acceptance: a new invitee sends `name` and `password` (tenant password policy), an invitee who already has an account must be signed in with it (403 `invitation_sign_in_required`). |
| `POST /api/v1/auth/register` | Self-service registration of a company (tenant, owner account, e-mail verification message), 202; 404 unless `Auth:AllowRegistration`. It shadows the Identity `/register` (lower route order). |
| `POST /api/v1/security/pii/unmask` | Discloses a masked field with a mandatory justification (audited without the value), module `audit_trail`; backed by `IPiiFieldReader`. |

The other ASP.NET Core Identity API endpoints (`/manage/info`, `/forgotPassword`, ...) are mapped under the same prefix.
`/register` returns 404 unless `Auth:AllowRegistration` is `true`. Only active, non-deleted accounts can sign in.

Every unsafe request authenticated by the session cookie must carry `X-XSRF-TOKEN`; a missing or stale token is a
`419` problem (`csrf_token_mismatch`). Bearer clients send no cookie and are not affected.

### Tenant context

Tenant-scoped endpoints read the context from headers (or the equivalent query parameters):
`X-Tenant-Id` / `tenant_id`, `X-User-Id` / `user_id`, `X-Company-Id` / `company_id`, `X-Branch-Id` / `branch_id`.
With `Tenancy:RequireRequestContext=true` (production default) the tenant and user are mandatory. Failures keep the
legacy codes: `missing_request_context` (400), `user_mismatch` (403), `tenant_not_found` (404),
`tenant_access_denied` / `tenant_suspended` / `read_only_access` / `company_access_revoked` (403),
`tenant_maintenance` (503 with `Retry-After`), `module_access_denied` (403).

### Responses and errors

Successful responses use the envelope `{ "success": true, "message": "...", "data": ..., "meta": ... }`
(grid pages carry `current_page`, `from`, `last_page`, `per_page`, `to`, `total` in `meta`).

Errors are RFC 9457 `application/problem+json` documents with the extensions `code` (stable, machine-readable),
`message`, `success: false`, `traceId` and, for 422, `errors` (snake_case field names). `title` and `detail` are
localized from the translations table using `X-Language-Code`, the user's locale, or `Accept-Language`.

### Grid protocol

List endpoints accept `page`, `per_page` (1..200, default 25), `sort_by`, `sort_dir`, column filters, `grid_values`
(distinct values of a column, capped at 1,000) and `grid_scope=filtered`, like the legacy `GridRequest`.

### Idempotency

Send `Idempotency-Key` on any unsafe request to make retries safe: the first response (status < 500, up to 1 MiB) is
stored for 24 hours and replayed with `Idempotent-Replayed: true`. Reusing a key for a different request is a 422
(`idempotency_key_reused`); a concurrent duplicate is a 409 (`idempotency_in_progress`).

Stored response bodies are encrypted at rest with ASP.NET Core Data Protection, because some answers carry secrets
shown only once (eBill webhook secrets, SCIM tokens, two-factor setup keys, recovery codes, also those returned by a
passkey registration). Replays are unchanged. The Data Protection key ring must therefore be persisted and shared by
every instance, or stored replies of another instance cannot be read.

### Realtime (SignalR)

One hub, `RealtimeHub`, at `/api/v1/realtime` (WebSockets, Server-Sent Events, long polling). The server pushes; clients never invoke hub methods.

- **Auth**: the Identity session cookie (or bearer) of the request that opens the connection (`[Authorize]`). The tenant is resolved by `TenantContextMiddleware` from that same request, so pass `?tenant_id=<id>` in the hub URL (the WebSocket upgrade cannot carry the `X-Tenant-Id` header). A connection without a resolved tenant is aborted.
- **CSRF**: the negotiate `POST` is checked like any unsafe request: the client sends `X-XSRF-TOKEN` through the SignalR `headers` option. The WebSocket upgrade is a `GET`, which the CSRF middleware never validates and a browser cannot add headers to, so `RealtimeOriginMiddleware` rejects (403) any hub request whose `Origin` is neither the API's own nor in `Cors:AllowedOrigins` (protection against cross-site WebSocket hijacking). `X-SignalR-User-Agent` is a CORS-allowed header.
- **Groups** (joined on connect): `tenant:{tenantId}` and `user:{userId}` (GUID, `D` format). Events never cross tenants.
- **Events** (JSON payloads in camelCase): `NotificationsChanged` (group `user:`) `{ unreadCount, notification: { id, type, data, readAt, createdAt } | null }`; `TranslationsUpdated` (group `tenant:`) `{ localeCodes, updatedKeys, truncated, newETag, versionHash, etags, versionHashes }`; `SalesPipelineChanged` (group `tenant:`) `{ opportunityId, change: created|moved|reordered|won|lost|noted, pipelineId, stageId, actorUserId }`; `OcrInboxChanged` (group `tenant:`) `{ jobId, status, documentCategory, confidence }`.
- **Publishing**: handlers depend on the `IRealtimePublisher` port (Application); `SignalRRealtimePublisher` (Api) implements it over `IHubContext<RealtimeHub>`.
- **Scale-out**: with several instances chain a backplane (for example `AddStackExchangeRedis`) on `AddSignalR()` in `ApiHostRegistration.AddRealtime`; none is configured today.

### OpenAPI document

`dotnet build -c Release` of `FatturaFacile.Api` regenerates `docs/api/openapi.json` (Microsoft.Extensions.ApiDescription.Server). The file is committed, the Angular client reads it, and the `erp-ci` workflow fails when it is stale.

### Operations

- `GET /health/live`: process liveness. `GET /health/ready`: database connectivity.
- `GET /openapi/v1.json`: OpenAPI document (Development environment only).
- `GET /docs`: OpenAPI document; `GET /api/documentation` and `/docs/api`: script-free HTML reference of it. Open outside Production; in Production only platform administrators and `ApiDocumentation:AllowedEmails` (401/403). `GET /` redirects to `Website:PublicUrl`.
- Serilog request logging with the `X-Correlation-Id` header propagated to logs and responses.
- Rate limiting: per user/IP global window and a stricter window on the authentication endpoints (429 problem).
- Security headers (CSP, `X-Frame-Options: DENY`, `nosniff`, `Referrer-Policy`), HSTS outside Development.

## Configuration

| Section | Keys |
| --- | --- |
| `Persistence` | `Provider` (`Sqlite` / `PostgreSql`), `ConnectionString`, `Initialization` (`None` / `EnsureCreated` / `Migrate`), `SeedDevelopmentData`, `DevelopmentAdmin:{Email,Password,Name}` |
| `Tenancy` | `RequireRequestContext`, `ReadOnlyRoles`, `ReadOnlySafeRoutes` (endpoint names), `MaintenanceRetryAfterSeconds` |
| `Auth` | `SessionLifetimeMinutes`, `AccessTokenLifetimeMinutes`, `RefreshTokenLifetimeDays`, `AllowRegistration` |
| `Passkeys` | `RelyingPartyId` (default `localhost`), `RelyingPartyName`, `Origins` (default `https://localhost`), `CeremonyLifetimeSeconds` (300): set the real SPA domain and exact origins in production |
| `Sso:Http` | `AllowPrivateNetworks` (default false): outbound calls to identity providers refuse loopback and private addresses unless enabled for local development |
| `Sdi` | `DefaultChannel` (channel of a tenant that chose none: `manual` or `local`), `AllowPrivateMailHosts` (default false: the certified mailbox test only reaches public addresses) |
| `Backup` | `Directory` of the tenant backup archives (default `App_Data/backups`; must be persistent), `Retention` (7), `SafetyRetention` (3), `RpoHours` (24), `RtoMinutes` (240), `EncryptionEnabled` (true) |
| `Bootstrap` | `Secret`: expected in the `X-Bootstrap-Secret` header of `GET /system/bootstrap-support`; empty keeps the route closed |
| `SdiStorage` | `Directory` of the FatturaPA files and receipts (default `App_Data/sdi`; must be persistent and backed up in production) |
| `SignatureStorage` | `Directory` of the originals and signed copies of the electronic signature envelopes (default `App_Data/electronic-signature`; must be persistent and backed up in production) |
| `SignatureTrustLists` | `EuUrl` (default the European list of trusted lists), `ChUrl` (the Swiss trusted list: no default, a synchronisation of `ch` fails with a clear message until the operator sets the HTTPS address), `MaxDocuments` (60 linked lists per source), `MaxBytes` (40 MiB), `TimeoutSeconds` (60) |
| `SwissEbill` | `LookupCacheHours` (default 24), `AllowSandboxSimulator` (unset: the Web API allows the simulator outside the Production environment, other hosts refuse it), `AllowPrivateGatewayHosts` (default false: eBill gateways are only reached on public addresses); `MaxPayloadBytes` (default 5000000), `WebhookToleranceSeconds` (default 300), `TrustMtlsProxyHeaders` (default false: set it only when a reverse proxy terminates mutual TLS and overwrites the two headers on every request), `MtlsVerifyHeader` (`X-SSL-Client-Verify`), `MtlsFingerprintHeader` (`X-SSL-Client-Fingerprint`); the webhook rate limit is `RateLimiting:EbillWebhookPermitsPerMinute` (default 300) |
| `ApiDocumentation` | `Enabled` (default true), `RequireAuthentication` (unset: Production only), `AllowedEmails` |
| `Website` | `PublicUrl` (target of `GET /`) |
| `Cors` | `AllowedOrigins` (explicit list; credentials are allowed) |
| `RateLimiting` | `PermitsPerMinute`, `AuthPermitsPerMinute`, `SdiWebhookPermitsPerMinute` (default 120, SDI gateway webhook) |
| `ForwardedHeaders` | `KnownProxies` (TLS-terminating reverse proxies) |
| `Application` | `MediatRLicenseKey`, `AutoMapperLicenseKey` |
| `Serilog` | Standard Serilog configuration |

Development (`appsettings.Development.json`) uses a local SQLite file, seeds a demo tenant and a platform administrator
(credentials in that file, development only) and relaxes the tenant headers requirement.

## Database Providers, Startup Migrations & Seeding

`ApplicationDbContext` supports both **SQLite** (local development and integration tests) and **PostgreSQL** (production and staging) without provider-specific model assumptions.

### Switching Between SQLite and PostgreSQL

Configure the `Persistence` section in `appsettings.json`, `appsettings.Development.json`, or via environment variables (`Persistence__*`):

```json
{
  "Persistence": {
    "Provider": "Sqlite",
    "ConnectionString": "Data Source=fatturafacile.dev.db",
    "Initialization": "EnsureCreated",
    "SeedDevelopmentData": true
  }
}
```

For **PostgreSQL** (for example via environment variables in production/containers):

```bash
Persistence__Provider=PostgreSql
Persistence__ConnectionString="Host=localhost;Port=5432;Database=fatturafacile;Username=postgres;Password=your-password"
Persistence__Initialization=Migrate
Persistence__SeedDevelopmentData=false
```

- `Persistence:Provider`: `Sqlite` or `PostgreSql`.
- `Persistence:ConnectionString`: Provider-specific connection string.
- `Persistence:Initialization`:
  - `Migrate`: Automatically checks `GetPendingMigrationsAsync()` on startup and applies pending EF Core migrations safely via `Database.MigrateAsync()`.
  - `EnsureCreated`: Creates the schema directly from the EF Core model when no migrations are present (used in local development and tests).
  - `None`: Leaves schema management to an external process; only seeders run.

### Automatic Startup Initialization & Idempotent Seeding

On startup, `Program.cs` invokes `await app.Services.InitializeDatabaseAsync()`, which creates a dedicated `IServiceScope` (`CreateAsyncScope()`), resolves `IDatabaseInitializer`, and executes:

1. **Schema preparation** (`EnsureCreatedAsync`, `GetPendingMigrationsAsync` + `MigrateAsync`, or `None`) with structured Serilog logging and fail-fast error logging if initialization fails.
2. **Idempotent seeders** in deterministic order inside a global tenant scope, inserting only missing records without duplicating existing data:
   - `SystemRoleSeeder` & `ModulePermissionSeeder`: global system roles and RBAC module access rules.
   - `TranslationSeeder`: core and slice localization entries for all supported locales (`it-CH`, `de-CH`, `fr-CH`, `en`, `it-IT`).
   - Domain reference seeders: `ChartAccountTemplateSeeder`, `AccountingTemplateSeeder`, `FiscalRuleSeeder`, `AcademyContentSeeder`, `AdventureParksWorkshopSeeder`, `AdventureParksWaiverSeeder`, `FiscalParameterSeeder`.
   - `DevelopmentDataSeeder`: optional demo tenant, company, branch, and platform admin user (only when `Persistence:SeedDevelopmentData` is `true` and `Persistence:DevelopmentAdmin` credentials are provided).

## Local Development & Authentication Setup

1. **Prerequisites**: Install the latest .NET SDK.
2. **Run the API locally (SQLite)**:
   ```powershell
   dotnet run --project src/FatturaFacile.Api
   ```
   The `Development` profile (`appsettings.Development.json`) automatically creates `fatturafacile.dev.db`, seeds all reference/translation data, and creates the development administrator (`admin@fatturafacile.test`).
3. **Authentication**:
   - **SPA (cookie + CSRF)**: Call `GET /api/v1/auth/csrf-cookie`, then `POST /api/v1/auth/login?useCookies=true` with the `X-XSRF-TOKEN` header.
   - **Desktop / API clients (bearer)**: Call `POST /api/v1/auth/login` to receive `accessToken` and `refreshToken`, and send `Authorization: Bearer <token>`.
   - **OpenAPI**: Available in `Development` at `GET /openapi/v1.json`.

## Build, test, pack

```powershell
dotnet build FatturaFacile.Api.slnx
```

The build treats warnings as errors with the full analyzer suite (NetAnalyzers, StyleCop, Roslynator, Sonar,
Meziantou, IDisposableAnalyzers, AsyncFixer, SecurityCodeScan). Tests run in CI (`.github/workflows/erp-ci.yml` and `.github/workflows/ci-quality.yml`) with a
coverlet gate of 90% line and branch coverage per test project. The workflow also packs the NuGet packages and runs
an API smoke test against PostgreSQL.

```powershell
dotnet pack src/FatturaFacile.Infrastructure/FatturaFacile.Infrastructure.csproj -c Release -o artifacts/packages
```

## Known gaps

- Beekeeping (T2-27 to T2-30: all 49 routes; no EF migration). The PDF documents are plain text tables and vector labels, not the Laravel HTML layout: characters outside Latin-1 print as `?`, wide register rows wrap, and the company address comes from the `company` preferences (the tenant has no address field). Jarring deducts jars, caps and labels of tracked products through the inventory stock ledger (quarantine and transit bins excluded); the Laravel `JarringRunRecorded` event had no listeners and is not published. The Laravel `ColonyAlertRaised` and `VarroaTreatmentRegistered` events had no listeners and are not published. Tests compile but have not been run (CI only).
- Fiscal printers (T1-323 and T1-324, all 24 routes: `/api/v1/fiscal-printers` `options`, `devices` CRUD, `test-connection`, `status`, `z-closure`, `receipts`, `closures` index/show/xml/retry-transmission, `payment-terminal-transactions` store/show/cancel, and the anonymous `POST /api/v1/fiscal-printer-callbacks/payment-terminal-transactions/{id}`; no EF migration).
  - Differences from Laravel: `receipts` store, void and return require an `Idempotency-Key` header (8 to 100 characters) that is stored on the receipt; a document whose delivery is unknown (timeout after sending, unreadable answer) stays `Pending` and is never sent again (Laravel marked it `Failed`), to be resolved with `confirm`; printer and terminal targets refuse loopback, link-local, multicast and metadata addresses (LAN stays allowed) and the AdE cloud URL must be public.
  - A receipt with `pos_order_id` needs a paid or invoiced order and prints its stored lines (lines in the request are ignored; the discount is folded into the unit price).
  - The terminal callback is signed: `X-Timestamp` (unix seconds, 300 s tolerance) and `X-Signature`, the hex HMAC-SHA256 under the device `webhook_secret` of `{timestamp}.{transaction id}.{raw body}` (Laravel signed the body only). A completed payment never changes. Rate limit 120 per minute per client.
  - Settings under `FiscalPrinters`: `Transport` and `TerminalTransport` (`simulated` or `network`), `TerminalTimeoutSeconds`, `CallbackToleranceSeconds`, `SumUpUrl`, `StripeUrl`. Cloud terminals need the driver setting `terminal_api_key`. No real printer, terminal or provider was called.
  - A Z closure is recorded even when the transmission or the ledger posting fails; `retry-transmission` completes a Pending or Rejected Italian closure. A closure with no AdE channel has nothing to retry, so a missing journal entry then stays. Corrispettivi rows already written by the commercial documents for the same day, rate and nature are not changed.
  - Known gaps: refunded retail `pos_sales` are not migrated, so a receipt does not know about a refund of its order. Unit and HTTP tests compile but have not been run (CI only).
- Collaboration workspace (T1-302, 10 routes under `/api/v1/collaboration`: `status`, `oauth/{platform}/authorize-url` and `callback`, `identity/link`, `identity/unlink/{platform}`, `integrations/{id}` PATCH and DELETE, `integrations/{id}/channels` and `health-check`, `deliveries`):
  - T1-303 added the calendar bindings, the synchronisation and the Teams and Slack callbacks (now under `/api/v1/webhooks/collaboration`, not `/api/webhooks/collaboration`: the platform apps must be configured with the new addresses). Extra settings: `CollaborationWorkspace:Slack:SigningSecret`, `CardTtlHours`, `Worker:Enabled`; without the secret (Slack) or the client id (Teams) every callback is answered 401. No real provider was called.
  - Calendars publish approved absences (dates only) and tax deadlines (F24, Swiss installments). CRM meetings and field service visits are not held by this platform: their two switches are stored but publish nothing, so no calendar change is ever applied to the ERP (`pulled` is always 0).
  - Approval cards are sent and closed by a background service that runs every minute (calendars every 15), not on the workflow event: up to a minute of delay, at most 100 waiting steps per company and run, and no leader election between instances. The card shows document, amount and requester (no cost centre or PDF link).
  - Chat questions are answered by the read-only assistant and link previews cover purchase orders, requisitions, quotes, expense reports, supplier invoices, documents and projects. Callbacks are processed inside the request (no queue).
  - Deployment settings: section `CollaborationWorkspace` (`RedirectUri`, `Slack`, `Teams` and `Google` with `ClientId` and `ClientSecret`). A platform without client id is answered 409. No real provider was called.
  - Pending OAuth states are kept in memory: a restart or a second instance makes the consent fail with 422 and it must be started again.
  - Unlink and disconnect are soft deletes with the tokens erased. New tables `collaboration_workspace_integrations`, `collaboration_user_identities`, `interactive_approval_card_deliveries`, `calendar_sync_bindings`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).

- Collaboration (T1-300, 8 routes under `/api/v1/collaboration`: `search`, `record-types`, `mentionable-users`, `records/{type}/{recordId}/comments` GET and POST, `comments/{id}` PUT and DELETE, `records/{type}/{recordId}/activity`; table `collab_comments`, no EF migration):
  - A mention is e-mailed through the company's `email` channel of the communication module, inside the request, and appears in the delivery log. With the default `mail` driver nothing is sent ("simulated"), and nothing at all when the channel is disabled. A failure is only logged and never retried. The in-app (database) notification of Laravel is not ported: the platform has no notification inbox.
  - The activity timeline reads the audit ledger by entity name (`Contact`, `Invoice`, `Quote`, `Product`/`CatalogProduct`, `Project`/`PrjProject`, `Supplier`, `Employee`). Most modules do not write entries for these records yet, so it is usually empty.
  - Search matches case-insensitively for ASCII only on SQLite, and reads no sensitive access log for employees. Product hits are limited to the company's own products (no global ones).
  - Tags (T1-301: `tags` GET and POST, `tags/{id}` PUT and DELETE, `tags/{id}/records`, `records/{type}/{recordId}/tags` GET and POST, `records/{type}/{recordId}/tags/{tagId}` DELETE; tables `collab_tags`, `collab_taggables`, no EF migration): deleting a tag or a link is a soft delete (Laravel removes links for good); tag names are unique case-sensitively, while attach-by-name matches any case (ASCII only on SQLite); `tags/{id}/records` returns at most 200 records, unpaginated. Unit and HTTP tests compile but have not been run (CI only).

- Omnichannel dispatch and webhooks (T1-296: `POST omnichannel/messages/dispatch`, `GET omnichannel/entities/{entityType}/{entityId}/context`, `GET omnichannel/analytics`, `GET /api/v1/webhooks/omnichannel/media/{id}`, `GET /api/v1/webhooks/omnichannel/whatsapp/{accountId}`, `POST /api/v1/webhooks/omnichannel/{whatsapp|telegram|sms}/{accountId}`):
  - Sends and webhook work run inside the request (no queue, no retries). A button action or immediate SMS fallback that fails after the callback was stored is not run again, because the repeated callback is ignored as a duplicate. The delayed SMS fallback runs every minute (`Omnichannel:FallbackWorker:Enabled`) for messages sent in the last 48 hours.
  - An identical callback body is applied once, for good (table `omni_webhook_receipts`, never purged; no EF migration). Swisscom and Skebby callbacks must carry `X-Webhook-Token`, or `X-Signature` with optional `X-Timestamp`.
  - No PDF for sales orders (no print renderer), no inbound attachments, no realtime events. System lines of webhook actions use the default language. Payment links need a configured payment provider.
  - Deliberate differences from Laravel: Telegram message identifiers include the chat, and callbacks are protected against replay.
  - Unit and HTTP tests compile but have not been run (CI only). Not covered by HTTP tests: Telegram and SMS webhooks, button actions, the fallback worker and payment links.
- Communication (T1-297, 15 routes under `/api/v1/communication`: `messages/send`, `deliveries`, `deliveries/{id}`, `templates` (GET, POST), `templates/{id}` (GET, PUT, DELETE), `templates/{id}/preview`, `templates/placeholders`, `templates/live-preview`, `templates/letter-pdf`, `channels`, `channels/{channel}`, `channels/{channel}/test`):
  - `assignees`, the conversations and the webhook are in T1-299 below. The `public/templates` routes of the integrations module are not ported.
  - The default `mail` driver of e-mail sends nothing and logs "simulated": the platform has no installation mailer yet. The `smtp` driver requires STARTTLS; implicit TLS (port 465) and unencrypted SMTP are not supported. The public host check is repeated at send time, but the client resolves the name again (DNS rebinding).
  - A message is sent inside the request (no queue, no retry): a provider failure is logged and answered with 502. The letter PDF is plain text without letterhead or branding, Latin-1 only. New deployment settings: `Communication:TwilioBaseUrl`, `Communication:TelegramBaseUrl`.
  - New tables `communication_templates`, `communication_channels`, `delivery_logs`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- Communication (T1-298, 13 routes under `/api/v1/communication`: `documents/send`, `contacts/{id}/preferences` (GET, PUT), `campaigns` (GET, POST), `campaigns/{id}` (GET, PUT, DELETE), `campaigns/{id}/preview|recipients|schedule|send|cancel`):
  - CRM segments have a table (`crm_segments`) but no routes yet: they exist only when seeded or imported, so a campaign can be drafted but not scheduled or sent until the CRM segment routes are ported. Leads are the contacts of type `lead`; `lead_id` of the send log is always empty, and the lead-only filters (status, rating, score...) are refused.
  - Marketing consent is read from the privacy consent ledger with the purpose codes `MARKETING_EMAIL`, `MARKETING_SMS`, `NEWSLETTER_EMAIL` and `NEWSLETTER_SMS` (subject `customer_contact`, `supplier_contact` or `lead`, subject id = contact id; WhatsApp and Telegram follow SMS). Entries that identify the person only by e-mail hash, or use other purpose codes, do not count.
  - An omnichannel opt-out (for example a STOP reply) does not yet suppress a campaign recipient; only the preference of this module and the consent ledger do.
  - A campaign is sent inside the request (or the minute worker, `Communication:CampaignWorker:Enabled`), one message at a time, with no batching or retry; a process stopped while sending leaves the campaign in `sending`. The segment is evaluated in memory over the contacts of the company.
  - The installation mailer still only simulates; a PDF is attached by the `smtp` driver only. `documents/send` does not look at opt-outs (it is transactional, as in the legacy backend).
  - New tables `comm_campaigns`, `comm_campaign_recipients`, `comm_contact_preferences`, `crm_segments`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- Communication (T1-299, 9 routes: `/api/v1/communication/assignees`, `conversations` (GET), `conversations/inbound`, `conversations/{id}` (GET), `conversations/{id}/assign|read|reply|status`, and the public `/api/v1/webhooks/communication/email/{channel}`):
  - This inbox is separate from the omnichannel inbox: nothing feeds `conversations` from the messaging providers, only the inbound e-mail webhook and `conversations/inbound`. There is no mailbox poller, attachment, HTML body or realtime event.
  - A reply is sent inside the request (no queue, no retry) and answers 201 even when the provider failed (`delivery_status` "failed"). Opt-outs are not applied to replies.
  - The webhook takes JSON only. A replayed signed call is refused with 409 by a claim kept in memory, so a replay reaching another instance within the 5 minutes is recorded twice.
  - Two messages of a new sender arriving at the same moment can open two conversations.
  - Unlike Laravel, only active (not suspended) members can be assigned.
  - A scheduled campaign whose segment is missing or unsupported when due is marked `failed` (it can only be deleted).
  - New tables `comm_conversations`, `comm_conversation_messages`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- Omnichannel inbox (T1-295, 12 routes under `/api/v1/omnichannel`: `threads`, `threads/{id}`, `threads/{id}/messages`, `threads/{id}/reply`, `threads/{id}/assign`, `threads/{id}/status`, `threads/{id}/read`, `threads/{id}/compliance`, `assignees`, `consents` (GET, POST), `consents/{id}/opt-out`):
  - A reply is sent inside the request (no queue): it returns `delivery_status` "sent", "delivered" (Telegram), "failed" or "fallback_triggered" (repeated as SMS). Sends are never retried, there is no realtime event and no configurable WhatsApp window (fixed at 24 hours). A request cut off while the provider is called can leave a message "queued".
  - Unlike Laravel, only active (not suspended) members can be assigned. New deployment settings: `Omnichannel:SwisscomUrl`, `Omnichannel:CertifiedNumericSender`, `Omnichannel:CreditsPerSegment`.
  - New tables `omni_conversation_threads`, `omni_message_delivery_logs`, `omni_contact_consents`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- Omnichannel messaging (T1-294, 12 routes under `/api/v1/omnichannel`: `accounts` (GET, POST), `accounts/{id}` (GET, PUT, DELETE), `accounts/{id}/test-connection`, `templates` (GET, POST), `templates/preview`, `templates/{id}` (GET, PUT, DELETE)):
  - Besides sending, only the connection test and the Telegram webhook registration call a provider, without the retries of Laravel. Set `Omnichannel:PublicBaseUrl` in deployments: without it callback, document and payment addresses come from the request host, and the background SMS fallback leaves out document links and delivery reports.
  - The provider secret generated for an account is never shown; WhatsApp needs `webhook_secret` set by the user. New tables `omni_messaging_accounts`, `omni_message_templates`; no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- OpenAPI.com Invoice (T1-289, 15 routes under `/api/v1/openapi-invoice`: `meta`, `settings` (GET, PUT), `settings/test-connection`, `settings/rotate-webhook-secret`, `configurations` (GET, POST), `configurations/sync`, `configurations/{id}` (GET, PATCH, DELETE), `configurations/{id}/refresh`, `configurations/{id}/callbacks`, `api-logs`, `api-logs/{id}`):
  - New tables `oai_settings`, `oai_company_configurations`, `oai_api_logs`; no EF migration. The call log has no retention purge.
  - Set `OpenApiInvoice:PublicBaseUrl` in deployments: without it the callback address comes from the request host.
  - Stored call summaries also hide names, addresses, e-mails and fiscal identifiers, and mask the identifier in the path (Laravel keeps them). A POST is retried only on HTTP 429.
  - No call was made to OpenAPI.com; the tests use a fake provider and are compiled, not run (CI only).
- OpenAPI.com Invoice (T1-290, 14 routes: `configurations/{id}/stores/{storeId}` and `.../cash-registers/{cashRegisterId}` (PATCH), `configurations/{id}/annuaire` (GET, PATCH, DELETE), `cashiers` (GET, POST), `cashiers/sync`, `cashiers/{id}` (GET, DELETE), `cashiers/{id}/refresh`, `webhook-events`, `webhook-events/{id}` and the public `POST /api/v1/webhooks/openapi-invoice/{slug}`):
  - The callback is authenticated by the static `X-Webhook-Secret` header (or bearer); the provider signs no body and sends no timestamp, so replay protection is the fingerprint of slug owner, event and canonical body. A rotated secret has no grace period: callbacks must be registered again.
  - Stored callbacks have no retention purge and keep personal data (credentials removed, texts cut at 400 characters). The rate limit is 300 calls per minute and client address.
  - New tables `oai_cashiers` and `oai_webhook_events`; no EF migration. No call was made to OpenAPI.com; the tests use a fake provider and are compiled, not run (CI only).
- OpenAPI.com Invoice (T1-291, 12 routes: `stores/{storeId}` (DELETE), `stores/{storeId}/activate` (PATCH), `stores/{storeId}/actions/{action}` (POST), `store-events`, `store-events/sync`, `store-events/{id}`, `ereports` (GET, POST), `ereports/sync`, `ereports/{id}`, `ereports/{id}/refresh` and `payment-notifications`):
  - As in Laravel, `store-events/{id}` answers the local journal row and does not read the event again, a synchronised row without a remote identifier is added again by every synchronisation, and a report needs neither a transaction nor a payment part (OpenAPI.com decides).
  - A discard or activation is merged into the stores of the Italian configurations that already list the store; an unknown store changes nothing locally. Synchronisations read at most `OpenApiInvoice:SyncMaxPages` (20) pages of 100 rows.
  - The journal keeps what was sent and answered, and the report rows keep the answer of the service, without retention purge; only the stored report request is redacted.
  - New tables `oai_store_events` and `oai_ereports`; no EF migration. No call was made to OpenAPI.com; the tests use a fake provider and are compiled, not run (CI only).
- OpenAPI.com Invoice (T1-292, 15 routes: `receipts/{kind}` (GET, POST), `receipts/{kind}/sync`, `receipts/{kind}/{id}` (GET, DELETE), `.../refresh`, `.../return` (PATCH), `.../returnable-items`, `invoices` (GET), `invoices/{id}`, `invoices/{id}/timeline`, `invoices/sync`, `invoices/validate`, `invoices/italian` and `invoices/{FR|DE|BE|WW}/send`):
  - Queued invoices are sent by a worker every 10 seconds (`OpenApiInvoice:Worker:Enabled`, default on). Unlike Laravel, only HTTP 429 is tried again (after 30 s, 2, 10 and 30 minutes): after any other failure the service may already hold the document, so the invoice becomes `FAILED`. A claim older than 10 minutes becomes `FAILED` (`transmission_interrupted`) and is not sent again.
  - A receipt asked under the other kind answers 404 (Laravel shows it).
  - Invoices keep the XML, the request and the parties without a retention purge. Signature credentials are never stored.
  - New tables `oai_receipts`, `oai_invoices`, `oai_invoice_events`; no EF migration. No call was made to OpenAPI.com; the tests use a fake provider and are compiled, not run (CI only).
- OpenAPI.com Invoice (T1-293, 9 routes: `invoices/import`, `invoices/simulate-supplier`, `invoices/{id}/refresh`, `retry`, `response`, `download/{xml|pdf}`, `attachments/{index}`, `dashboard`, `webhook-events/{id}/reprocess`; the stored invoice and receipt callbacks are applied by the worker). The module's 65 routes are served:
  - `retry` queues a `FAILED` invoice that has no remote identifier. Unlike Laravel, after a failure that may have delivered the document (timeout, server error, conflict, interruption) it needs `{"confirm_not_delivered": true}`, and it is refused when the service already holds an outgoing invoice with the same number and date. Signature credentials are not stored, so a retried invoice is sent unsigned.
  - Callbacks are applied by the same worker as the transmissions (`OpenApiInvoice:Worker:Enabled`), retried after 30 s, 2, 10 and 30 minutes. A callback about an outgoing document that is not stored yet waits `OpenApiInvoice:CallbackGraceSeconds` (60), so it does not race the call that creates it.
  - Attachments are fetched inside the `refresh` or download request (not by a job), from https hosts in `OpenApiInvoice:AttachmentHostSuffixes`, and kept in `OpenApiInvoice:AttachmentDirectory` (default `App_Data/openapi-invoice`; must be persistent and backed up in production). There is no retention purge.
  - The periodic synchronisation of Laravel (`openapi-invoice:sync`, setting `auto_sync_invoices`) is not ported: changes arrive by callback or by the `sync` routes.
  - No call was made to OpenAPI.com; the tests use fakes and are compiled, not run (CI only).
- Data migration (T1-285, 13 routes under `/api/v1/data-migration`):
  - Upload, dry run, import and rollback run inside the request: files are limited to 10 MB and 10,000 rows, and an import is one transaction. New tables `data_migration_jobs`, `data_migration_staging_rows`, `data_migration_validation_errors` and `data_migration_mapping_templates`; no EF migration.
  - The source file is not stored (`source_file_path` is not returned); the parsed rows are kept in the staging table with no retention limit or purge.
  - Imported employees get no user account. Invoices are drafts (purchases unpaid) and the opening balances one draft journal; nothing is posted or sent. Rollback is refused once a record was posted, settled or is referenced.
  - A spreadsheet or CSV file holds one entity (the first target); several entities come only from FatturaPA XML. Signed `.p7m` invoices are not read.
- Bulk operations (T1-282 and T1-283, 20 routes under `/api/v1/bulk-operations`):
  - Imports, dry-runs, rollbacks, exports, bulk updates and merges run inside the request, not on a queue: uploads are limited to 10 MB and 20,000 rows, a bulk update to 20,000 records. Exports and audits load the records in memory. New table `bulk_data_quality_rules`; no EF migration.
  - Employees, assets, invoices and journal entries are export and audit only. The .NET catalog has no HS code, country of origin or weights. Exporting employees (salaries included) needs only the `bulk_operations` module, as in the previous implementation.
  - A merge cannot be rolled back. It moves references found by property name (for example `*ContactId`, `*ProductId`), in every company of the tenant, directly in the database: posted documents are repointed, row versions are not raised, and generic links (`EntityId`, `SourceId`, `ReferenceId`, custom field values) stay on the removed record. Ledger accounts and VAT codes merge only while unused.
  - `dry_run` on `data-quality/merge` is an addition to the previous contract.
  - A rollback soft-deletes created records where the entity supports it, and is refused while other records point at them.

- Integrations 1/3 (T1-286, 10 routes under `/api/v1/integrations` and `/api/v1/public`; keys are managed by owners and admins):
  - `public/templates` is not available: there are no communication templates yet (the `templates:read` scope can already be assigned). Payment links, the payment gateway and the public OpenAPI files come with T1-288.
  - API keys are tenant wide (no company). The request limits are counted in memory, per instance. The public API has no `Idempotency-Key`: a retried draft creates a second draft. A retried key creation or rotation with the same `Idempotency-Key` does not repeat the token.
- Integrations 2/3 (T1-287, 13 routes under `/api/v1/integrations`: `webhook-events`, `webhook-endpoints` (with `rotate-secret`, `enable`, `disable`, `test`) and `webhook-deliveries` (with `redeliver`); tables `webhook_endpoints`, `webhook_deliveries`, `webhook_delivery_attempts`; a worker sends every 15 seconds unless `Integrations:Webhooks:Worker:Enabled` is false):
  - Only three events are raised: `invoicing.invoice.posted`, `sales.order.approved` and `procurement.purchase_order.approved`, carrying identifiers only. The other ten Laravel events (quote accepted, collection, supplier payment, stock thresholds, ticket, lead, contact, opportunity, invoice paid) are not published by the application yet. There is no transactional outbox: an event is turned into deliveries in process, and a failure there is only logged.
  - Not ported: the data residency (cross-border) block, the notification of owners and admins when an endpoint is disabled automatically, and Laravel's repeat window for outbox events. The limit of 300 deliveries a minute per tenant is a batch of 75 per worker pass; deliveries are sent one after the other, so a slow receiver delays the others. Retention soft deletes the rows and wipes their payload.
  - URLs must be https on port 443 or from 1024, and every resolved address must be public, checked when saved and again on the very address connected to; there is no switch for private networks, so local receivers cannot be used in development.
  - Public drafts hold only description, quantity, price, tax rate and discount per line. A standard draft has a provisional `DRAFT-` number until it is posted. New table `api_keys`; no EF migration.
- Integrations 3/3 (T1-288, 9 routes: `GET|PUT /api/v1/integrations/payment-gateway`; `/api/v1/payment-links` list, create, `{id}`, `{id}/cancel` (module `payment_links`); the anonymous signed `POST /api/v1/webhooks/payment-links/{tenant}`; `GET /api/v1/openapi.json|yaml`; tables `payment_gateway_settings`, `payment_webhook_events`, columns `payment_id` and `review_reason` on `payment_links`):
  - The `local` provider exists only in the Development and Testing environments; elsewhere a tenant must configure Stripe (`secret_key`, `webhook_secret`, stored protected). `checkout.session.async_payment_succeeded` is also accepted (Laravel only reads `checkout.session.completed`, so it never booked SEPA debits). `POST payment-links` also takes an optional `payment_method`.
  - Known gaps: the customer portal checkout still creates its own `local` link and does not call the configured provider, so it cannot be paid where the local provider is off (and such an open link blocks a new one until it is cancelled); switching the payment method in the portal replaces only a `local` link, never one opened at a real provider; no `/payment-link/completed` page is served (Stripe's success address); a link left `pending` by an interrupted provider call is not cleaned up; a receipt is booked without a ledger entry (no bank account); links in `review` are only listed, there is no action to resolve them; the specification is rendered on first request and kept until restart; no real Stripe call was made. Tests compile but have not been run.

- Data export (T1-284, 15 routes under `/api/v1/exports`, `/api/v1/export-downloads/{job}` and `/api/v1/reporting/feed/{dataset}`; module `exports`):
  - The reporting feed accepts API keys with the `reporting.read` scope (see the integrations below).
  - Invoices, purchases, payments and contacts are exported for the whole tenant (they have no company); export jobs and schedules belong to a company.
  - Stored export files are not encrypted at rest (`DataExport:Storage:Directory`, removed after 7 days). One export holds at most 200000 rows, one archive 20000 documents.
  - The worker (`DataExport:Worker:Enabled`, every 15 seconds) is not distributed: run it on one instance only.

- Print templates and document PDFs (T1-277, 16 routes: `print-templates` (10) and `documents/{invoice|quote|delivery_note}/{id}/{pdf,template}` (6)):
  - The PDF is written by the print designer renderer: monochrome Helvetica, Latin-1 only. `palette`, font families, `custom_css` and block `style` apply to the HTML preview only; free HTML prints as plain text. Google fonts are never fetched.
  - User HTML is rebuilt from an allow list and CSS is filtered; only `data:` images are kept, so templates cannot load remote or local resources.
  - A document without an assigned or matching template prints with the system template (there is no legacy layout). The existing invoice and quote PDF routes do not use these templates.
  - Documents have no brand or product line, so only the language takes part in the template choice. Invoices have no pension fund or withholding amounts (printed as zero), and the footer has no brand text.
  - The Swiss QR-bill is left out when the invoice cannot carry one (currency, amount, account or address).
- Custom field values (T1-276, 15 routes: `GET|PUT records/{entity}/{id}` and `GET export/{entity}`):
  - Values live in the new `custom_field_values` table (one row per record and key), not in a JSON column of the owning tables.
  - The create and update routes of customers, products, quotes, invoices and delivery notes ignore `custom_fields`, and their list and detail responses carry neither `custom_fields` nor `custom_fields_display`: the frontend has to use the record routes until the owning modules add them. Default values are therefore never applied.
  - `cf_filter`/`cf_sort` work on the contact, quote, invoice and delivery note lists and on every export. There is no catalog product list endpoint, so products are filtered on export only.
  - A posted invoice refuses the save (409 `custom_field_record_locked`); a global product only accepts it from a platform administrator.
  - Rows of a deleted record are kept (records are soft deleted).
- Custom fields 1/3 (T1-275, 13 routes under `/api/v1/custom-fields`: definitions, dictionary, forms, layouts, formula preview and references; module `custom_fields`):
  - No EF migration for the two new tables.
  - The unit and HTTP tests are written but have not been run (CI only).


- KPI dashboards (T1-272, 8 routes under `/api/v1/kpi-dashboards`: cockpit, drill-down, catalog, layout, cube refresh, alerts and acknowledgement; modules `kpi_dashboards` and `kpi_dashboards_admin`):
  - Figures are computed live from the documents on every request. There is no payload cache or automatic cube invalidation: `POST cubes/refresh` only raises a per-process data version.
  - Push and e-mail alert channels are recorded and logged, not delivered. Rules are evaluated when a cockpit is computed, not in the background.
  - The CRM opportunities module is not ported: weighted pipeline and win rate use the sales opportunity forecasts (expected close date as win date, no stage identifiers).
  - Sales and supplier invoices carry no legal entity or cost center, so those filters narrow the ledger, budget and HR figures only.
  - On time in full takes the last update of the order as its delivery date.
  - As in the previous backend, the headcount widget of the HR cockpit follows the CEO cockpit access, so an HR manager does not see it.
  - No EF migration for the four new tables.

- Statutory financial statements 1/2 (T1-263, 13 routes under `/api/v1/statutory-financials`: lookups, dossiers, status changes, threshold check, balance sheet, income statement, cash flow and notes; module `statutory_financials`):
  - Preview, ratios, XBRL and the deposit documents are described under 2/2 below.
  - The line catalogue, the account rules, the dimensional thresholds and the texts are statutory data ported from Laravel: check them against the law in force before a deposit. They are shipped with the build, not editable per tenant.
  - The amounts come from the statutory book of the company of the fiscal year. The registers behind the notes (assets, leases, employees, open items) follow the company of the request, and the open items are the ones open now, not at the balance sheet date.
  - The statements are stored as snapshots: later postings show only after `generate`. Off-balance commitments and related parties are entered by hand; deferred taxes are reported as zero.

- Statutory financial statements 2/2 (T1-264, 9 routes under `/api/v1/statutory-financials/dossiers/{id}`: preview, indicators and simulation, package, XBRL export, documents, verification and download):
  - **No PDF/A is produced.** `POST pdfa` (the name of the frontend contract, as are the `pdfa_*` kinds) writes ordinary PDF 1.4 files that say so on their first page: `pdfa_conformance` is always null. Real PDF/A needs a licensed embeddable font, an ICC output profile, XMP metadata and validation with a tool such as veraPDF. The documents use the standard Helvetica font, so characters outside Latin-1 are written as `?`, and they are not signed.
  - `POST artifacts/{artifactId}/verify` checks integrity only (SHA-256, size, PDF framing or XML well-formedness), not a conformance profile.
  - The XBRL instance is checked for structure and reconciliation only, not against the official taxonomy: element names come from the ported line catalogue and the Swiss namespace (`urn:fatturafacile:xbrl:ch-co:2024`) is our own. Check it with the filing tool (TEBENI) before a deposit; a valid report sets the dossier `validated`.
  - Files are kept on the local disk (`StatutoryFinancials:Storage:Directory`, default `App_Data/statutory-financials`); a multi-node or container deployment needs a shared, persistent volume, and backups must include it. Deleting a dossier leaves its files.

- Group consolidation 3/3 (T1-256, 14 routes: inventory eliminations, goodwill and write-downs, matrix and cell, reconciliation, statements, XLSX and XBRL exports; finalize and reopen also need module `group_consolidation_approval`: owner, admin, accountant or grant `group_consolidation.finalize`):
  - The XBRL instance uses an extension namespace (`urn:fatturafacile:consolidation:1`) and references no filing taxonomy.
  - Import of the intragroup sales takes their amounts as they are: the currency of a sale is not translated. Unlike Laravel, an import that finds nothing new leaves the run valid.
  - A write-down is limited by the next run to what is left of the goodwill in that year; one recorded for an entity without goodwill is dropped by the run.
  - Runs stored before this change hold no group account per row: the worksheet shows their source accounts until the consolidation is executed again.
  - `POST goodwill/{nodeId}/impairments` answers the recorded row, while the frontend types it as the whole goodwill (it reloads it anyway). The frontend orders the matrix by account class (`assets`, `liabilities`, ...), while the API (as Laravel) answers statement sections (`cash`, `receivables`, ...).
- Corporate group 2/2 (T1-258, 7 routes: `intercompany/transactions` (list, record, show, cancel) and `consolidation/runs` (list, run, show)):
  - These operations and runs are between the companies of one tenant and are separate from the intercompany module (`/api/v1/intercompany`) and the ledger consolidation groups, which work between tenants; neither sees the other's records.
  - The four intercompany documents are records of this module only: they are not sales or purchase documents of the other modules, open no subledger item and are not sent or paid. Cross-currency operations are refused, and `lines` are not checked against `net_amount`.
  - Account codes are unique per tenant, so companies meet on the same consolidated line only through shared accounts. Companies with their own fiscal periods use them; the others use the shared ones.
  - A consolidation adds the period movements (not the opening balances) of the posted statutory journals of the chosen companies; minority interests, unrealised margins and translation differences are not computed, so rates applied per line can leave a converted balance sheet unbalanced.
  - Differences from Laravel: reversed journals net their reversals and the year-end closing entry is left out (Laravel counted the reversal alone); an operation cancelled after the period end is still eliminated; an empty `company_ids` means every company and is checked for permission; lines in another currency than the company's are converted from the accounting currency of the tenant (a rate for it is then required); dates must be `Y-m-d`; both lists are grids of 25 rows.
  - The screens show the two lists as read-only reports and have no form for them; they show the columns as sent, with company identifiers rather than names.
  - No EF migration for the new tables, and the new tests are compiled but not run locally.
- Platform 6/6 (T1-317, 9 routes: notification webhooks (5) and recycle bin (4); webhook channel; custom-role restrictions). The platform module is complete:
  - Custom roles only narrow access. Their permissions do not grant module access: `[ModuleAccess]` grants are coarse (read or write of a whole module) while catalogue keys name one resource and action, so granting `crm.contacts.view` through them would open every CRM route. Granting stays with the membership.
  - ABAC rules are applied to the CRM contact routes, the sales invoice routes (list, show, write, payments, SDI send), ledger journals (list, show, post, reverse) and HR employees (`[RoleRule]`). Other routes, exports, reports, the mobile and public APIs are not covered. Owners are never refused. The attributes `contact.*` and `document.total` are not known at request level: a deny rule using them does not apply and an allow rule using them refuses.
  - Field policies are applied only to `hr/employees` responses (resource `hr.employee`, the only one the legacy platform masked); a request naming a restricted field in its query is answered 403. Payroll, reports and exports that carry the same data are not masked.
  - Webhooks receive the notifications of their owner only (no preferences, quiet hours or digests), over public https addresses, signed with HMAC-SHA256 (`X-FatturaFacile-Signature` over the body and the timestamped `X-FF-Webhook-Signature`). The wait is at most 10 seconds whatever `timeout_seconds` says, the post happens inside the request and failed deliveries wait for the manual retry. Unlike Laravel: the secret is returned once at creation, http addresses are refused and changing the address makes the editor the owner.
  - The recycle bin refuses with 422 to destroy a record that others reference (foreign keys and `ContactId`/`CustomerId`/`SupplierId`/`ProductId`/`QuoteId` columns); references held elsewhere (JSON, other column names) are not detected.
  - No EF migration for the new table and column; the new tests are compiled but not run locally.
- Platform 1/6 (T1-312, 15 routes: permission catalogue, profile permissions, roles with ABAC rules and field policies, role assignment, access review, session revocation):
  - Module access (`[ModuleAccess]`) still follows the membership; ABAC rules and field policies are applied to selected routes only, see platform 6/6.
  - The permission catalogue holds only the keys the legacy platform declared; there is no `permissions:sync`, the defaults of built-in roles come from code.
  - Differences from Laravel: nobody can grant a permission they do not hold; a stale `If-Match` answers 412 (version derived from the last change); request validation answers 422.
  - No EF migration for the new tables, and the new tests are compiled but not run locally.
- Platform 5/6 (T1-316, 15 routes: push devices, delivery register, e-mail templates and branding, alert rules; dispatcher and worker):
  - The only producers that reach the dispatcher are the comment mention and the alert rules. No event catalogue exists: and there are no mandatory categories or priorities.
  - Nothing is retried automatically: a failed delivery waits for the manual retry. Sends happen inside the request or in the per-minute worker (`PlatformNotifications:Worker:Enabled`), which assumes a single API instance.
  - Telegram needs `PlatformNotifications:Telegram:BotToken`; push uses the logging `IMobilePushGateway`, so no device receives anything until a real gateway is configured. E-mail and WhatsApp use the channels of the company.
  - The e-mail language is that of the request (English or Italian default in the worker), not a per-user preference. The sender name and address of the branding are stored and returned by the preview but not used as `From`.
  - Unlike Laravel: a changed default template always becomes a company copy, branding colours must be hexadecimal, reading the branding writes nothing, and the delivery register and alert rules are per company.
  - No EF migration for the new tables and column; the new tests are compiled but not run locally.
- Platform 4/6 (T1-315, 15 routes: notification inbox, preferences, quiet-hours settings, live channel, Telegram link and webhook):
  - The only producer of inbox entries is the comment mention (T1-302). The platform declares no mandatory category.
  - Unlike Laravel the inbox is per company and user, archived entries leave the list, and `realtime` describes the SignalR hub (`NotificationsChanged` on the user group; the counter is that of the company where the change happened).
  - Telegram settings: `PlatformNotifications:Telegram:BotUsername` and `WebhookSecret` (the bot webhook must point at `/api/v1/platform/telegram/webhook/{secret}`); without the user name linking is answered 409. Link tokens are stored hashed and expire after 15 minutes. No real bot was called.
- Platform 3/6 (T1-314, 14 routes under `/api/v1/i18n`: bundles, dictionary, live channel and terminology customizer):
  - Company texts are tenant rows of the `translations` table (shared with `settings/translations`), not a separate override table; a preset writes such rows and its rollback removes the ones still equal to the preset text.
  - The locale is `en` (the legacy `en-US` is accepted as input). Live changes use the SignalR hub (`TranslationsUpdated`); `settings/translations` does not push them. Presets are built into the code and are not applied automatically when a module is activated.
  - Fiscal protection is decided from the key and the lock of the system row; print and XML generators are not restricted to the system text for keys changed after acknowledgement.
- Platform 2/6 (T1-313, 14 routes: impersonation, locale settings, translation editor, document and record languages):
  - An impersonation is a bearer access token of 30 minutes at most without refresh token, limited to the company it was opened in: no changes outside a company context and nothing on the sign-in routes or changes to the person's own `profile/` preferences. It never carries platform administration. Audit ledger entries record the owner as impersonator.
  - The frozen language of delivery notes, payment reminders and purchase orders is only stored: their printing does not read it, and it is not frozen automatically at creation.
  - Translations of master data cover products, product categories, payment terms and units of measure; shipping reasons and standard texts do not exist here. Nothing reads them yet when printing or listing.
  - Only locked system texts are protected (403). The legacy fiscal-label acknowledgement has no data here, and the localization settings are not yet read by printing or number formatting.
- Corporate group 1/2 (T1-257, 13 routes under `/api/v1/corporate-group/companies`: companies, accounting settings, members, sites; module `platform_scale`, narrowed by the company permissions):
  - The older `POST /api/v1/companies` still lets every member with `platform_scale` write access create a company, so the administrator rule of the corporate group route does not cover it.
  - Creating and deleting companies and reading, adding and removing members are reserved to the tenant owner and admins; Laravel also lets a `company_admin` member delete the company and manage its members.
  - A company membership (`company_user`) gates the corporate group routes only: it does not narrow the data of other modules (the role assignments still do). Access delegations are not considered by the company permissions.
  - Deleting a company keeps its sites, members, settings and the parent links of its subsidiaries, as in Laravel. Sites do not check their cost and profit center identifiers.
  - The screens send `name` (read as `legal_name`, and answered next to it); their edit form also sends `country` and `currency`, which an update ignores. Lists are paged by 25 while the screens do not page.
  - New tables `company_user`, `company_sites`, `company_accounting_settings` and new `companies` columns (`consolidation_method`, `ownership_percentage`, `shares_master_data`) without an EF migration; the new tests are compiled but not run locally.
- Group consolidation 2/3 (T1-255, 15 routes: reporting packages, account mappings, pre-run checks, translation, execute/finalize/reopen, journals):
  - The frontend translates `CONS.ERR.*` without parameters, so the texts of codes with `{row}`, `{value}`, `{line}`, `{variances}` and the like show their braces; the `problem` detail of the API is filled.
  - Spreadsheets are read from the first sheet as XLSX only (no XLS); extraction needs ledger read access in the company of the entity.
- Group consolidation 1/3 (T1-254, 15 routes under `/api/v1/group-consolidation`: lookups, perimeters and audit trail, ownership tree, exchange rates; module `group_consolidation`):
  - Separate from the general ledger consolidation groups and from intercompany: a perimeter has its own tree (which may hold external entities) and its own rates; the intercompany period rates are not copied into it.
  - The defaults the specification does not give are our own: holding = active company, tolerances 1.0000, method `full_100` above 50% direct ownership and `equity_method` otherwise, goodwill `impairment_only` under IFRS 10 and `amortize` over 5 years otherwise. A change of the tree, rates or figures of a perimeter sends it back to `draft`.
  - The group chart of accounts of `coa-presets` is the same for the three standards, built from the `CONS.ACC.*` keys; it was not compared with the Laravel presets.
  - Field errors answer 422 with code `validation_failed`, which the frontend shows as `CONS.ERR.VALIDATION_FAILED` (since T1-255 a text without placeholders that covers both field errors and failed pre-run checks).
  - Rows of the new tables are not created by an EF migration, and the new tests are compiled but not run locally.
- Guided consolidation (T1-252, `intercompany 3/4`):
  - Manual adjustments appear in the elimination journal and in the intercompany statements (T1-253); the consolidated statements of the general ledger do not include them.
  - A fixed average rate or closing rate applies to the period end of the run; a fixed historical rate applies to equity accounts only.
  - Rows of the new tables are not created by an EF migration, and the new tests are compiled but not run locally.
- Intercompany consolidated reporting (T1-253, `intercompany 4/4`, 8 routes: `runs/{runId}/nci-schedule`, `shareholdings`, `statements`, `cash-flow`, `GET|POST runs/{runId}/packages`, `packages/{id}` and `packages/{id}/download`):
  - The statements, the schedules, the cash flow and the packages include the active manual adjustments; the general ledger statements and the run totals do not.
  - Non-controlling amounts are the lines of the minority interest accounts that name the entity. The consolidation engine books them only for a relation with an investment/equity mapping and uses the directly held share, so an entity below 100% without such a mapping shows zero, and a manual line on a minority account without an entity is in the statements but not in the schedule.
  - The voting share is the capital held directly (the group stores no voting rights). The reciprocal reconciliation of a package is computed from the ledgers and configuration at generation time, not from the run snapshot.
  - The cash flow takes the reporting class of each account from the chart of its entity (no default class); goodwill and other consolidation accounts count as unclassified. Without an earlier run the opening balances are nil (`opening_available` false).
  - Differences from Laravel: a section `total` is the consolidated amount (the frontend model), with `total_standalone` and `total_eliminations` beside it; `is_balanced` is the text `true` or `false`; the package list returns the section names.
  - The new table `ic_consolidation_packages` has no EF migration, and the new tests are compiled but not run locally.
- Intercompany mirror postings (T1-250, `intercompany 1/4`, 15 routes under `/api/v1/intercompany`):
  - Automatic mirroring and payment synchronisation were added by T1-251 (next entry).
  - A mirror is a supplier document without lines, so its cost goes to the default cost account. Split payment and withholding are not carried over.
  - The consolidation translation uses the fixed period rates since T1-252.
  - Differences from Laravel: a party link contact must belong to the books of its entity; links whose entities left the group are not scanned or changed (`entity_not_in_group`); a removed party link is not restored, a new one is made.
  - The unit and HTTP tests are written but have not been run (CI only).
- Intercompany settlement (T1-251, `intercompany 2/4`, 15 routes: `transactions/{id}/sync-payment`, netting and reciprocal reconciliation):
  - The automatic hook runs after a command handled by the application pipeline: an invoice posted or paid by any other path (a job or a direct database write) is picked up only by `transactions/scan` and `sync-payment`. A failure is logged and never undoes the posting. Payments are carried only when the issued invoice becomes `paid`, as in Laravel; partial payments need `sync-payment`.
  - Payment synchronisation and netting update the paid amount of the mirror supplier document but post no payment in the ledger of the mirror entity. Netting does not mark the issued invoice as paid (as in Laravel).
  - Netting converts with the published exchange rates of the group owner, not with the fixed period rates.
  - Differences from Laravel: a payment sync counts the amounts already netted, so it does not undo a netting; confirming a netting whose documents changed since the proposal answers 409 `stale_version`; matching an item with no issued document answers 422 `item_without_source`; netting and batch lists are not paged.
- Multi-country tax engine (T1-240, `multi-country-tax-engine`, 9 routes under `/api/v1/tax-engine`: `jurisdictions`, `rate-versions`, `rules-matrix` (list and create), `resolve`, `validate-vat`, `peppol-xml`, `periodic-summary`, `vida-drr`):
  - `validate-vat` checks the format only; VIES and the UID register are not called, and no trader name or consultation number is returned (Laravel invented placeholders).
  - `peppol-xml` builds the header, tax and totals only (no parties, no lines), so it is not a sendable Peppol invoice although `en16931_compliant` stays `true` for contract parity.
  - `vida-drr` records the submission with status `SUBMITTED`; nothing is transmitted to a tax authority.
  - Differences from Laravel: a matrix rule with a sales threshold applies only once the threshold is reached; no exemption reason is written for the standard category; the two lists are grids (200 rows per page by default).
  - As in Laravel, only Italian and Swiss sellers have matrix rules (an Italian business sale to Switzerland resolves as domestic), totals of the periodic summary add amounts of different currencies, and tenant rates or rules cannot be changed or deleted.
  - The seeded rates are the Laravel reference values and must be verified against the national gazettes.
- Customs 2/6 (T1-233: declaration `submit`, `cancel`, `message`, `pdf` and the 9 trade compliance routes): the `passar` and `aida` channels are sandboxes and `local` never leaves the application; `edec` answers 502 because the live SOAP transport with a client certificate is not built; no import-accepted event is raised; the PDFs are plain tabular documents (Latin-1 only). Tests are written but have not been run (CI only).
- Customs dossiers: dossier files cannot be downloaded.
- Customs 4/6 (T1-235: assessment decisions, ledger, customer portal): no live e-dec retrieval (`retrieve` uses a sandbox source: `local` lists nothing, `edec` answers that the channel is unavailable; decisions arrive by upload); no WS-Security signature verification, so a decision is `not_signed` or `unsupported`, never `verified`; no import-accepted event and no daily retrieval job; the archive is append-only by application code, not by database constraints; the PDF copy is a plain table and no official sample was validated. Tests are written but have not been run (CI only).
- Customs 5/6 (T1-236: tariff grids, service discounts, import bills): an import bill cannot be changed, deleted or reversed, is posted in the accounting currency only and is not reported to the esterometro. Tests are written but have not been run (CI only).
- Customs 6/6 (T1-237: origin certificates, quotes, consolidations): a certificate prints as a plain tabular PDF (Latin-1), not on the official EUR.1, EUR-MED or A.TR form, and carries no signature or customs endorsement; the gross mass of a certificate line comes only from the request because the product has no weight, and the tariff code and unit come from the request or the invoice line (the product catalogue has no tariff code); a quote has no PDF, is not sent by e-mail and does not become an invoice; a consolidation cannot be changed or deleted and a dossier can only be moved to another open one, not taken off. Tests are written but have not been run (CI only).
- Tax payment compliance (T1-241, `tax-payment-compliance 1/3`, 15 routes under `/api/v1/tax-payments`, module `tax_payments`: credits, tax codes, legal interest rates, taxpayer profile, F24 delegations):
  - New `tpc_*` tables have no EF migration (an existing development database must be recreated).
  - Deviations: concurrent credit use and F24 numbering are guarded by optimistic concurrency instead of row locks; an F24 credit that does not exist answers 404.
  - The unit and HTTP tests are written but have not been run (CI only).
- Tax payment compliance (T1-242, `tax-payment-compliance 2/3`, 15 routes: F24 compile, export, download, quietanza and ravvedimento, `ravvedimento`, Swiss late payment cost, schedules, QR-bills, pain.001 and payments):
  - The `recipients` compile source was added by T1-244.
  - Deleting or editing a compiled draft leaves its accrual journal entry, and a reconciled F24 does not mark the VAT or withholding settlements as paid (both as in Laravel), so check them before paying through another route.
  - The F24 PDF is a plain table, not the ministerial layout; a binary PDF receipt is not read, so send `protocol_number` and `paid_on`.
  - The seeded ravvedimento bands, legal interest rates and Swiss rates and due dates are ported from Laravel and must be reviewed by a tax advisor.
  - The unit and HTTP tests are written but have not been run (CI only).
- Tax payment compliance (T1-243, `tax-payment-compliance 3/3`, 12 routes under `/api/v1/tax-payments/swiss/verrechnungssteuer`: preview, deadlines, declarations and refund claims):
  - Nothing is transmitted to the ESTV: `declare` and `file` only record the state, and no form 102, 103 or 25 document is produced.
  - No ledger entry is written for the tax, its payment or the refund (as in Laravel); the refunded amount is not checked against the claim.
  - The deadlines list is not paged, and no reminder is sent.
  - The unit and HTTP tests are written but have not been run (CI only).

- Withholding recipients (T1-244, `withholding-recipients 1/2`, 15 routes under `/api/v1/withholding-recipients`: lookups, recipients, thresholds, certificates, simulator, settlements and batch):
  - The Laravel `settle` permission (owner, admin, accountant; no HR) is not ported: posting needs write access on module `withholding_recipients`.
  - No EF migration, as for the previous slices. Deleting a compiled F24 draft frees its settlements for a new compilation.
  - The rates, thresholds, brackets and Swiss source-tax figures are ported from Laravel and must be reviewed by a tax advisor. Nothing is transmitted to INPS, INL or a bank.
  - Document numbers are a per-year count; two concurrent postings for different recipients can get the same number.
  - The unit and HTTP tests are written but have not been run (CI only).

- Transfer pricing 1/4 (T1-259, 15 routes under `/api/v1/transfer-pricing`: agreements, benchmark studies and lookups; module `transfer_pricing`):
  - The provider of an agreement is always the active entity. The recipient must be a member of a consolidation group of the tenant or an entity the user can reach (Laravel accepts any tenant).
  - The recipient company is stored without verification, and the shared cost center ids are not checked against the analytical cost centers.
  - The seeded reference corridors (2025 to 2027) are indicative values, not a benchmark study.
  - Signed contracts are kept on the file system (`TransferPricing:Storage:Directory`, default `App_Data/transfer-pricing`); a replaced or deleted file is not removed.
  - The unit and HTTP tests are written but have not been run (CI only).
- Transfer pricing 2/4 (T1-260, 9 routes under `/api/v1/transfer-pricing/runs`; approve and reverse also need module `transfer_pricing_approval`: owner, admin or grant `tp_runs.approve`):
  - Approval needs an intercompany customer party link for the recipient contact of the agreement and access to the recipient and to the group owner; the whole approval is one transaction.
  - Approval also refuses `cost_already_charged` when another approved run recharged a cost after this one was simulated (no Laravel counterpart).
  - A run that raised a true-down credit note cannot be reversed (`run_not_editable`): it would need a debit note. True-down crediting is reached through the year-end adjustment runs of T1-261.
  - Run codes are numbered by counting the runs of the year; a concurrent creation fails on the unique index instead of retrying.
  - An agreement is in use once a run has lines for it; a run that collected no cost does not block the delete.
  - No EF migration: an existing database needs the tables `tp_allocation_runs`, `tp_allocation_run_lines` and `tp_run_invoices` added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).
- Transfer pricing 3/4 (T1-261, 11 routes: dossiers, corridor monitor, year-end adjustments; export needs module `transfer_pricing_export`: owner, admin, accountant or grant `tp_country_file.export`):
  - ROCE takes its capital from the responsibility centers linked to the shared cost centers of the agreement (T1-262); it is listed when the method tests it or such a capital exists, and is `NO_DATA` without one. The whole capital of a linked center counts, without apportionment by driver.
  - Companies of other entities are not readable, so the entity structure of the dossier takes name, country, currency and VAT number of the recipient from its tenant.
  - The invoice schedule of the dossier locked at approval is empty, as in Laravel: the invoices are raised after it. The fiscal year dossier lists them.
  - The PDF export is the plain text layout of `SimpleTabularPdfRenderer` (Latin-1 only); XLSX has one sheet per table, without the title row.
  - A year-end adjustment can be stored for any agreement, active or not, as in Laravel. Two concurrent requests are not serialised.
  - No EF migration: an existing database needs the table `tp_country_file_dossiers` added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).
- Transfer pricing 4/4 (T1-262, 12 routes under `/api/v1/responsibility-centers`: centers, dictionary, tree, internal transfers, profit and loss; module `responsibility_centers`):
  - The module spec does not define the profit and loss figures. Revenue and costs are the controlling ledger entries of the linked cost center (`direct_material` and `direct_labor` are direct; overheads and `opex` indirect), transfers credit the supplier and charge the receiver, and a center includes its descendants. Transfers inside a subtree are not eliminated (they net to zero in the EBIT).
  - ROCE and ROI are the same figure (the frontend calls the EBIT "operating profit"); both are null for cost and revenue centers and without capital.
  - No currency conversion: centers of different currencies are added at face value, and a transfer is in the currency of the supplying center.
  - A cost center can be linked to one responsibility center only; `manager_user_id` is stored but not checked against a user.
  - No EF migration: an existing database needs the tables `rc_responsibility_centers` and `rc_internal_transfers` added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).
- Multi-branch 1/3 (T1-247, 14 routes under `/api/v1/multi-branch`: context, branch assignments, branches, separate VAT activities; module `multi_branch`):
  - `logo_media_id` is stored but not checked against a media.
  - A branch that breaks several registry rules reports only the first one.
  - Only purchase orders, Italian VAT register entries, invoices, journal entries, sequences that issued numbers and internal transfers block the deletion of a branch; other documents carry no branch yet.
  - No EF migration: `EnsureCreated` builds new databases, but an existing database needs the new table and the new `company_branch_locations` columns added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).

- Multi-branch 2/3 (T1-248, 10 routes: sectional sequences, internal transfers and settlement of the separate VAT activities):
  - Invoices, delivery notes and receipts do not take their numbers from these sequences; numbers are allocated through `sequences/allocate` and by internal transfers only.
  - An internal transfer is booked in the Italian VAT registers only: no XML document (TD27) is built or sent and no journal entry is posted.
  - `it-vat` register entries still refuse `branch_id` and `separate_vat_activity_art36_id`, so the settlement only sees lines booked by internal transfers (or written by another flow).
  - The settlement recomputes every period of the year from the registers: nothing is stored or closed, and the F24 figures are not passed to the F24 module.
  - No EF migration: `EnsureCreated` builds new databases, but an existing database needs the two new tables added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).

- Multi-branch 3/3 (T1-249, 8 routes: geographic price lists, price simulator and branch profit and loss):
  - Sales documents do not use the geographic price lists: prices are resolved by `geo-price-lists/resolve-price` only, and nothing writes `invoices.transport_surcharge_amount`.
  - Invoices and journal entries take the active branch when they are created (a reversal takes the branch of the original entry, a credit note the active one); sales orders, delivery notes and stock movements carry no branch, and lists of documents are not narrowed by branch.
  - A base price list is read without its parent lists or price adjustment, and the weight of a line comes from the stock item of the product (zero without one).
  - The report takes revenues from approved and posted invoices (proforma excluded) and costs from the `cogs` and `expense` accounts.
  - No EF migration: `EnsureCreated` builds new databases, but an existing database needs the two new tables and the columns `invoices.branch_id`, `invoices.transport_surcharge_amount` and `journal_entries.branch_id` added by hand.
  - The unit and HTTP tests are written but have not been run (CI only).

- Withholding recipients (T1-245, `withholding-recipients 2/2`, 12 routes: dashboard, annual returns, F24 and UniEmens flows, INL communications):
  - The INL communication is only prepared and recorded: nothing is sent to the labour inspectorate, and `mark-sent` trusts the given `sent_at` (as in Laravel), which decides the payment gate.
  - The CU records are totals and a CSV, not the telematic CU or 770 files; the UniEmens XML is the simplified Laravel layout, not validated against the INPS schema.
  - The INL PDF is plain text in Helvetica: characters outside Latin-1 are written as question marks.
  - The Laravel `settle` permission is not ported: the flows, generation and exports need write access on module `withholding_recipients`, so HR write access includes them.
  - The dashboard is not paged (at most 1000 recipients) and reads the certificates and communications of the whole company.
  - The unit and HTTP tests are written but have not been run (CI only).

- Health expenses (T1-246, `health-expenses`, 8 routes under `/api/v1/tessera-sanitaria`, module `health_expenses`: settings, flagged expenses, summary, export):
  - The export is a data layer (`format_status` = `unverified_data_layer`), not the Sistema TS file: the XSD was not verified, fiscal codes are not encrypted for the Sistema TS and nothing is transmitted, so `transmission_status` is only `pending` or `opposed`. As in Laravel.
  - Fiscal codes are stored protected by ASP.NET Core Data Protection (the key ring must be persisted) and are only returned by the export, which needs read access on the module. Deleting a flag soft deletes the row and erases the patient fiscal code. No EF migration.
  - The web application also reads `format=csv` as JSON, so its CSV preview fails: the CSV is a file download, as in Laravel. It does not show fiscal codes, which the API never returns.
  - The unit and HTTP tests are written but have not been run (CI only).

- Customs 1/6 (T1-232, `customs`, 15 routes of 87, module `customs`: settings, code tables and declaration drafting with `validate`): no official BAZG master data is seeded or imported, so empty code tables only give warnings; `dossier_id` is refused until the dossiers are ported; `from-delivery-note` takes the tariff number from the CN8 code of the INTRASTAT profile (the product master has no HS code); the schema errors are worded by .NET, not by libxml; `workflow_stage` never reaches `archived_evv` until the assessment decisions are ported; the number of a deleted declaration cannot be reused. Tests are written but have not been run (CI only). The planned split of the other routes is on the T1-232 line of `docs/migration-specs/PROGRESS.md`.
- International tax engine (T1-238, `international-tax-engine 1/2`, 10 routes under `/api/v1/tax-engine`, module `tax_engine`):
  - T1-239 (`international-tax-engine 2/2`, the remaining 9 routes: pro-rata, rules, settings, transactions, VAT rates and intervals): VAT codes store no description, so the list has none; the rule and rate lists are plain arrays, not grids; the error of an overlapping interval does not name the conflicting dates; a company copy of a shared VAT code no longer receives later seeder updates.
  - Exchange rates live in their own table (`tax_engine_exchange_rates`), not in the settings exchange rates; amounts are decimals, not minor units. No EF migration (tables come from `EnsureCreated`).
  - The unit and HTTP tests are written but have not been run (CI only).
- Associations (T2-7, `associations 1/20`, 14 routes under `/api/v1/association-access` and `/api/v1/association-area`):
  - `GET /association-area/members/{id}/card/pdf` renders a plain-text PDF via `SimplePdfWriter` (with the signed QR payload text) rather than an HTML/image QR-embedded template.
  - `POST /association-area/instalments/{id}/pay` supports the local payment link provider only; there is no external gateway adapter.
- Associations (T2-8, `associations 2/20`, 15 routes):
  - Fee payments confirmed online record the payment and the receipt but post no ledger invoice or payment; that bridge comes with the staff fee payments part.
  - `POST /association-payments/callback` refuses every call until `Associations:PaymentWebhookSecret` is configured; `Associations:CredentialSecret` must be set outside development.
  - The area link goes through `IPortalMailer` and the "application received" notice through `IAssociationMailer`; both default implementations only log.
  - Public submissions are limited to 5 per minute and address (no hourly limit); the member tax code is stored unencrypted next to its blind index; registry types are per company only.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Associations (T2-9, `associations 3/20`, 15 routes):
  - A board application is put on the agenda of the next board meeting and decided there, but the routes that prepare, convene and hold meetings come in a later part, so no meeting can reach `held` through the API yet. Applications submitted before this part have no agenda point.
  - Meetings, participants, ballots, resources, minutes, protocol entries, volunteers and reimbursements have no write routes yet.
  - No database triggers keep votes and access logs append-only.
  - Two concurrent bookings of a resource are serialised by its `LockVersion` (the second gets 409); PostgreSQL has no exclusion constraint. The books are built in memory without paging.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Associations (T2-10, `associations 4/20`, 14 routes: printable books, campaign costs and account, the 27 catalogs, certificates, contact area links):
  - The remaining 228 routes are scheduled for `T2-11..T2-26`.
  - Secret ballots: voter and vote rows have random identifiers, no times and no author, and the vote request is never kept by the idempotency store. The two rows are still written in one transaction, so the physical order of the database (PostgreSQL `xmin`/`ctid`, SQLite `rowid`) can still relate them to someone with raw database access, as in the legacy system; rows written before this part keep their ordered identifiers and times.
  - Catalog validation messages are in English. Donations, reimbursements and documents of sponsor and sport contracts have no write routes yet; campaign costs are posted to cash (1000) or to the default bank account.
  - The printable book is a plain-text PDF (`SimplePdfWriter`), not the landscape table of the legacy system.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Associations (T2-11, `associations 5/20`, 15 routes: courses, calendar, participants, attendance, lesson booking, ticket check-in):
  - The remaining 213 routes are scheduled for `T2-12..T2-26`.
  - Instructors, schedules, suspensions, ticket types and event registrations can be removed or checked in but not yet created through the API.
  - Attendance, enrolments and fee charges have no database locks: concurrent enrolments are serialised by the course `LockVersion` (the second gets 409). Booking lessons is limited to one year per request.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Associations (T2-12, `associations 6/20`, 15 routes: course instructors, schedules, suspensions, ticket types, registrations list, credential revocation, donations and receipts, enrolment application review):
  - The remaining 198 routes are scheduled for `T2-13..T2-26`; event registrations are still created only by a later part (`POST /ticket-types/{id}/registrations`).
  - Donations take no `fund_project_id` (fund projects are not migrated) and there is no route yet to set the jurisdiction, the donation revenue account or the receipt prefix.
  - The donation receipt is a plain-text PDF in English (`SimplePdfWriter`). The application list leaves out the submitted data, which only the single application returns.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Associations (T2-13, `associations 7/20`, 15 routes: enrolment forms and their documents, upload download, event registration cancellation, fee assignments, payment reversal, 5x1000):
  - The remaining 183 routes are scheduled for `T2-14..T2-26`.
  - Payment reversal cancels the receipt and reopens the instalment only: fee payments still post nothing to the ledger, so no collection is reversed and no credit note is issued (`reversed_on` is validated but unused). Both come with the ledger bridge of the staff fee payments part.
  - No route sets the 5x1000 revenue account (nor the jurisdiction, donation revenue account or receipt prefix): without it an allocation is recorded and not posted. Expenses, report and CSV of an allocation are in the next part.
  - Uploaded form documents are checked by extension and size, not by content; files of removed documents and deleted forms stay in the store.
  - The schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.

- Assistant (T2-6, `assistant`, 7 routes under `/api/v1/assistant`):
  - The `expiring_contracts` catalogue query currently reads `SupplierContract` (`supplier_contracts`) only; customer `ServiceContract` rows will be included once `service-management` (`T2-212..224`) is migrated.
  - `ModelIntentResolver` delegates external model calls to `IAiProviderGateway` (whose default `UnavailableAiProviderGateway` refuses external calls until a provider adapter is registered) and falls back to `KeywordIntentResolver` when tenant AI consent is disabled.

- Human resources leave (T1-170, `human-resources 6/17`, 15 routes under `/api/v1/hr`):
  - Requests are approved by an HR user with write access; the `HR_LEAVE_APPROVAL` workflow is not started (no generic workflow engine exists in the Web API yet): `is_locked` is returned and respected but nothing sets it. Nobody is stopped from approving their own request.
  - Leave events (requested, approved, liability for the accrual) are not published, and no monthly job runs the accrual: `POST hr/leave-balances/accrue` has to be called (once per month; the journal makes a repeated call a no-op). Carry-over to the next year is not performed (`carryover_hours` stays 0; the carry-over limits are only stored).
  - a balance is opened with the whole yearly entitlement as accrued hours, so the accrual never adds more than the yearly entitlement; a request for an inactive leave type is refused with 422; the reason and the certificate reference are encrypted at rest, the certificate reference is never returned, and the audit ledger records neither; the request number uses a cryptographic random suffix.
  - Concurrency uses an optimistic version on the balance (409 `concurrent_update` when two changes collide) instead of row locks; the balance of a year is opened on the first request, and a request that crosses a year boundary draws from the balance of its first day.
  - The new tests have not been run (CI only); the routes were checked with smoke requests against a temporary SQLite database, which must be recreated to get the new tables.
- Human resources self-service leave, clock and time events (T1-171, `human-resources 7/17`, 15 routes under `/api/v1`: `hr/me/leave-types|leave-balances|leave-requests` (+ `POST`, `POST .../{id}/cancel`), `hr/me/training`, `POST hr/me/clock`, `GET hr/me/clock-settings`, `GET hr/me/time/events`, `GET|POST hr/time/events`, `PATCH|DELETE hr/time/events/{id}`, `PUT hr/time/daily-records`, `GET hr/time/holidays`):
  - The routes need no access to the `hr` module: the own routes answer 403 `hr_no_own_employee` without an employee linked to the user; the working time records belong to the user (`employee_id` is a user id), everybody reaches the own ones and the owners and administrators of the company all of them (403 `hr_time_forbidden` otherwise, 404 for a user that is not a member). Fine-grained time permissions (`TimeRead`, `TimeManage` of the desktop model) are not used.
  - New tables `hr_time_clock_events`, `hr_time_daily_records`, `hr_time_audit_entries`, `hr_time_profiles`, `hr_time_public_holidays`, `hr_time_period_closings`, `hr_training_courses`, `hr_training_records`, `hr_certifications`. The legacy desktop entities (`TimeClockEvent`, `TimeDailyRecord`, `TimeAuditEntry`, `PublicHoliday`) are untouched. The profile, the closing and the three training tables have no write route yet: profiles (T1-172), closings (T1-173), training and certifications (T1-177); a test can only fill them directly. The profile keeps only the columns this slice reads (canton, geolocation consent, weekly limits); the agreement, salary and time bank columns come with its routes.
  - Records are append-only: a correction voids the original ("amended") and links the replacement, a deletion voids the event with who and why (`deleted_at`, `deleted_by`, `deletion_reason`); the base soft delete columns stay unused, so a voided event is read with `include_deleted`. `PATCH` answers with the replacement (its own identifier). Every insertion, correction and deletion appends a SHA-256 chained entry to `hr_time_audit_entries` in the same unit of work; the hash is computed over a canonical JSON of this port (keys in ordinal order, whole seconds), so it does not match the hashes of the previous implementation data; `GET hr/time/verify-integrity` is T1-172. Two concurrent writes of the same company can fork the chain.
  - A month with a closing in status `closed` refuses new, corrected and deleted records with 409 `hr_time_period_closed`; nothing in this slice closes a month. Instants are stored in UTC and shown in Europe/Zurich (also for Italian companies); a date without offset is taken as local time. The clock does not lock the user row: two simultaneous clicks can both pass the state check.
  - A position is stored only when the time profile allows geolocation and the privacy notice was acknowledged, and never for remote work or smart working. `POST hr/time/events` ignores GPS fields; `hr/me/clock` ignores `employee_id`, `occurred_at` and `reason`.
  - `hr/me/leave-types` does not return `translations` (the leave type has none yet); a leave request of the own routes is the same booking as `POST hr/leave-requests` (same overlap, balance and approval rules, no `HR_LEAVE_APPROVAL` workflow); the own cancel answers 404 for a request of another employee.
  - Holidays: the built-in Swiss calendar of the legacy engine plus the rows of `hr_time_public_holidays` (a row of the company beats a shared one, a row of the canton beats one for every canton); the canton defaults to the profile, else Ticino. `IAttendanceHoursSource` of the project timesheets still reports no attendance: the clock is on the server model now but nobody reads it yet.
  - The new tests have not been run (CI only); the routes, the tables, OpenAPI and the audit chain were checked with a smoke session against a temporary SQLite database, which must be recreated to get the new tables.
- Attendance tracking (T1-182, `attendance-tracking 1/3`, 15 routes under `/api/v1/attendance`: `GET status`, `GET sites`, `GET|PUT settings`, `POST clock|clock-in|clock-out|break-start|break-end`, `POST gps-consent`, `POST simplified-daily`, `GET|POST geofence-sites`, `GET|PUT geofence-sites/{id}`):
  - The time clock sits on the working time of human resources (T1-171) and does not keep a second event log: a punch is a `hr_time_clock_events` row written by the same recorder (state machine, closed month check, audit chain, position kept only with the privacy consent and never for remote work). What attendance adds lives in `att_clock_details` (one row per clock event: work mode, channel, geofence result, accuracy, badge or device payload, address, device and the digest that recognises a repeat), `att_geofence_sites` and `att_settings`. The employee is the user, as in the working time (`employee_id` of the status route is a user id).
  - Clock routes use the module `attendance_self`, the settings update and the sites the module `attendance` (owners, administrators and HR). A user without an employee gets 403 `hr_no_own_employee`; a punch answers 201, a repeat of the same punch in the same minute (same kind, channel and device) answers 200 with `duplicate: true` and the first event.
  - The consent route (`gps-consent`) sets `geolocation_enabled` and the acknowledged privacy notice on the working time profile, creating the profile when there is none. In Italy a position is read (and verified against the sites) only after that consent; Switzerland needs none. The check runs only when the geofence mode is not `disabled`, for any work mode but remote work; `strict_block` refuses (422 `att_outside_geofence_blocked`, 422 `att_gps_consent_required`) an on-site punch of any kind that is outside every active site and has no matching Wi-Fi network, when at least one site exists.
  - The recording mode of the working time profile (`Detailed`, `Simplified`, `Waived`) replaces the SECO regime: punches are refused for the last two (422 `att_punches_not_allowed`) and `simplified-daily` for `Detailed` (422 `att_daily_entry_not_allowed`); a daily entry is a `hr_time_daily_records` row (a second entry for the same day changes it).
  - `IAttendanceHoursSource` now reads the real clock data (punches added up by the day of the clock in, plus the daily records of days without punches), so the reconciliation of the project hours (T1-155) sees attendance; the `NoAttendanceHoursSource` placeholder is gone.
  - Closed by T1-183: the evaluation of the day against the labour law, the time bank, the meal vouchers and the telework quota of the status response (`timesheet`, `time_bank`, `meal_vouchers_month`, `telework` are now returned), the per-employee profile fields (SECO regime, waiver, `allow_remote_smart_working`, `auto_deduct_mandatory_break`, weekly minutes, meal voucher and telework settings) and the correction requests and manual entry. The kiosk token routes, the delete of a site and the audit log and export routes were closed by T1-184.
  - New tables `att_geofence_sites`, `att_settings`, `att_clock_details`; the unit and HTTP tests are written but have not been run (CI only); the routes, the tables, the translations and OpenAPI were checked with smoke requests against a temporary SQLite database, which must be recreated to get the new tables.

- Human resources time reports, profiles, timesheets, meals and punch import (T1-172, `human-resources 8/17`, 15 routes under `/api/v1`: `GET hr/time/audit|compliance-alerts|export|verify-integrity|report|presence|payroll-view`, `GET|PUT hr/time/profiles/{userId}`, `GET|POST hr/time/meal-bookings`, `POST hr/time/punches/import`, `GET|POST hr/timesheets`, `POST hr/timesheets/{id}/approve`). Tests written, not run.
  - New tables `hr_timesheets`, `hr_time_meal_bookings`, `hr_time_punch_imports`, `hr_time_badges` (no write route until T1-173) and new columns on `hr_time_profiles`; the salary of the profile is stored encrypted and never returned.
  - `hr/time/payroll-view` reports the recorded minutes as payroll minutes: no schedule group rules, shifts or night compensation (allowances 0, mode `none`) until T1-173 to T1-175. Timesheet overtime premium is 0 (no overtime rules yet) and approving does not dispatch `LaborCostReady`.
  - The report runs on the legacy Swiss engine through an in-memory adapter: issue messages are Italian and there are no planned shift fields. `TimeHolidayCalendar` duplicates the logic of the holidays handler. Not ported from the profile: `income_threshold_confirmed`, `waiver_signed_date`, `reference_period_months`, `ordinary_weekly_hours`, time bank fields.
  - the profile save takes a `jurisdiction` (IT or CH), compliance alerts validate it, CSV exports escape formula injection, and an individual agreement basis is refused for companies with 50 or more employees.
- Human resources overtime, monthly closing, badges and schedule groups (T1-173, `human-resources 9/17`, 15 routes under `/api/v1`: `GET hr/time/overtime`, `GET hr/time/night-work-balances`, `GET|POST hr/overtime-rules`, `PUT|DELETE hr/overtime-rules/{id}`, `GET|POST hr/time-closings`, `POST hr/time-closings/{id}/reopen`, `POST hr/time-closings/{year}/{month}/transfer-to-payroll`, `POST hr/time-badges`, `GET|POST hr/schedule-groups`, `POST hr/schedule-groups/{id}/rules|members`). Tests written, not run.
  - New tables `hr_overtime_rules`, `hr_night_compensation_balances`, `hr_schedule_groups`, `hr_schedule_group_rules`, `hr_schedule_group_members` and `hr_payroll_time_inputs`; the unit and HTTP tests have not been run (CI only). The routes, the new tables (EnsureCreated on SQLite), the translations, DI validation and OpenAPI (11 paths) were checked with smoke requests against a temporary SQLite database, which must be recreated to get the new tables.
  - Overtime rules are company data (none shipped): daily rules count the minutes of a day above each threshold, weekly rules the minutes of an ISO week not counted by the daily rules; the weekly rules of a week are the ones in force on its first day inside the period. Closing a month blocks the clock events, daily records and entries of that month through the existing `TimePeriods` guard; closing and reopening are written to the working time history.
  - `hr/time/night-work-balances` writes the balance row when `user_id` is sent. without `user_id` the list is for owners and administrators only, an employee reaches only the own balance, a duplicate badge code or schedule group name is a 422, and the transfer validates the month.
  - The transfer to payroll writes `hr_payroll_time_inputs`, not the previous implementation `payroll_inputs` (the payroll module is not migrated, T1-196): it must be merged into the payroll inputs then. The hourly rate comes from the contract, the employee or the annual salary (no payroll employee profile), the payroll minutes equal the recorded ones and the Sunday and holiday supplement counts the worked minutes of Sundays and public holiday absences.
  - Schedule group rules (tolerance, rounding, allowances) are stored and versioned but not yet applied to `hr/time/payroll-view`, and nothing reads the group members yet; shifts and the night work time bank credit are for T1-174 and T1-175. The badge route does not list or delete badges.
- Human resources time bank, payroll reconciliation, HCM dashboard, own shifts and onboarding (T1-174, `human-resources 10/17`, 15 routes under `/api/v1`: `GET hr/time-bank/balance|ledger`, `POST hr/time-bank/adjustments|opening-balance|conversions|time-off`, `PUT hr/time-bank/settings/{employeeId}`, `GET hr/payroll-reconciliation/{year}/{month}`, `POST .../lock`, `GET .../export`, `GET hr/hcm-dashboard`, `GET hr/time/my-shifts`, `POST hr/onboarding-templates`, `GET hr/onboarding-checklists`, `POST hr/onboarding-tasks/{id}/complete`). Tests written, not run.
  - New tables `hr_time_bank_entries`, `hr_payroll_reconciliations`, `hr_onboarding_templates`, `hr_onboarding_checklists`, `hr_onboarding_tasks`, `hr_shift_types`, `hr_shifts` and the columns `time_bank_cap_minutes` and `time_bank_expiry_months` on `hr_time_profiles`; no EF migration was added (as in T1-173). The unit and HTTP tests have not been run (CI only).
  - The time bank is an append-only ledger keyed by the user id (the working time identity). The balance replays the credits in lots: a credit past its expiry is counted as expired and booked as an `expiry` line the next time something is written. The overtime conversion credits the minutes of the rules flagged for the time bank (with their credit percent), once per month and rule, within the cap of the employee. Writes are for managers, reads for the employee or a manager, and a write into a closed month is a 409.
  - The reconciliation takes the worked, overtime and leave minutes from the existing working time engine (T1-171 to T1-173), so schedule group rounding and allowances are not in the payable hours. `scheduled_without_record` uses the target minutes of the day instead of the planned shift minutes, and the Italian daily rest is computed from the first clock in and the last clock out of each day. The default jurisdiction is the country of the tenant (IT, otherwise CH). Locking closes the month through the existing closing command, supersedes the previous snapshot and writes an audit entry; the legacy row lock is replaced by the command transaction. Hours are decimals, not strings.
  - The `swissdec_elm` export is a simplified XML structure and is not Swissdec certified (the response carries `X-Swissdec-Certified: false`); the CSV export reuses the daily record LUL builder.
  - The HCM dashboard has no leave management balance source and no PPE or medical visit lists (the HSE module is not migrated, both lists are empty); the work permit list also contains permits that already expired.
  - `hr_shift_types` and `hr_shifts` are minimal stand-ins so that `hr/time/my-shifts` works: nothing writes them yet, shift planning and publication come with T1-175, which extends them. The route returns the standard response envelope, the previous implementation returned a bare `{data}`.
  - Onboarding checklists and tasks have no creation route here (they come from the hire flow); offboarding shares the tables through `kind`. The checklist list only returns onboarding checklists, and completing a task twice keeps the first completion time.
- Human resources shift planning (T1-175, `human-resources 11/17`, 15 routes under `/api/v1`: `GET|POST hr/shift-types`, `PUT hr/shift-types/{id}`, `GET|POST hr/shift-sequences`, `POST hr/shift-sequences/assignments`, `POST hr/shift-exceptions`, `POST hr/staffing-needs`, `GET hr/shifts/board`, `POST hr/shifts/generate`, `POST hr/shifts/publish`, `POST hr/shifts`, `PUT|DELETE hr/shifts/{id}`, `GET hr/absence-plan`). Tests written, not run.
  - New tables `hr_shift_sequences`, `hr_shift_sequence_assignments`, `hr_shift_exceptions`, `hr_staffing_needs`, `hr_shift_publications`; `hr_shift_types` and `hr_shifts` (stand-ins of T1-174) now carry their full columns. No EF migration was added (as in T1-173 and T1-174); the unit and HTTP tests have not been run (CI only).
  - Generation replaces only the drafts of an earlier generation (source `sequence` or `exception`) of the planned employees; manual and published shifts stay, and so do the days of approved leave. An exception beats the sequence (employee, then department, then company); a holiday leaves the day free when the sequence skips holidays. A manual shift of the same type on the same day is a 422 (Laravel failed on the unique index).
  - The working time rules are checked with the existing `SwissWorkingTimeEngine`: the planned shifts are fed as clock events (the break sits in the middle of the shift). Findings against the rest, the break, the daily span and the legal weekly maximum block the publication unless `acknowledgement_reason` is sent; the reason and the findings are kept on the publication. The findings are worded by the engine (Italian), as in Laravel. A night shift whose break falls after midnight is reported as a short rest by the engine, as in Laravel.
  - Not ported: the e-mail to each employee on publication (`ShiftPlanPublishedMail`; there is no mail queue for the module yet), and soft-deleted employees in the absence plan (Laravel read them with `withTrashed`). Shared shift types (no tenant) are listed with `is_shared` and refuse changes with 403; the type code must be unique among the types of the company (Laravel did not check). Responses use the standard envelope, Laravel returned a bare `{data}` for some routes.
- Human resources goals and OKR (T1-176, `human-resources 12/17`, 15 routes under `/api/v1`: `GET|POST hr/goal-cycles`, `PUT hr/goal-cycles/{id}`, `POST hr/goal-cycles/{id}/close`, `GET|POST hr/goals`, `GET|PUT|DELETE hr/goals/{id}`, `POST hr/goals/{id}/key-results`, `GET|POST hr/goals/{id}/check-ins`, `PUT|DELETE hr/goal-key-results/{id}`, `GET hr/employees/{id}/goal-progress`). Tests written, not run.
  - New tables `hr_goal_cycles`, `hr_goals`, `hr_goal_key_results`, `hr_goal_check_ins`; no EF migration was added (as in T1-175); the unit and HTTP tests have not been run (CI only).
  - Progress comes from the key results (average), else from the child goals (weighted average of draft, active and completed ones), else from the last check-in, and rolls up to the parents. Deleting the last key result keeps the last progress, as in Laravel. Updating a goal accepts only title, description, weight, due date, status and parent; cycle, level, employee, team and key results sent on a change are a 422 ("prohibited"). The level and parent rules (same cycle, higher level, no loop) answer 422 on `parent_goal_id`; a closed cycle answers 409.
  - Responses use the standard envelope; a key result update sent with a null start, target or current value keeps the stored value (Laravel failed on the not-null column). Goal creation without a status is `active`, as in Laravel. The check-in user is the signed-in user.
- Human resources performance, training, certifications, teams and offboarding templates (T1-177, `human-resources 13/17`, 15 routes under `/api/v1`: `GET hr/teams`, `GET|POST hr/performance-reviews`, `POST hr/performance-reviews/{id}/complete`, `GET|POST hr/training-courses`, `GET|POST hr/training-records`, `POST hr/training-records/{id}/complete`, `GET hr/certifications`, `POST hr/certifications/scan-expiring`, `GET|POST hr/offboarding-templates`, `PUT|DELETE hr/offboarding-templates/{id}`). Tests written, not run.
  - New table `hr_performance_reviews`; no EF migration was added (as in T1-176); the offboarding templates reuse `hr_onboarding_templates` (kind offboarding) and the template task JSON gained an optional `code`; the unit and HTTP tests have not been run (CI only).
  - Not ported: the approval workflow lock of reviews and of trainings costing 1000 or more, the audit ledger records, the domain events and the e-mail/in-app notifications of the expiring certifications scan (the scan only updates the status and `renewal_alert_sent_at`). Completing a review or a training twice answers 409 (Laravel repeated the update), assigning needs an active course, the course code is unique (422 on `course_code`) and the review, training and certificate numbers use a random suffix from a fixed alphabet. Certificates are issued by `Internal Academy`.
- Human resources offboarding, exit interviews, workforce analytics and recruiting e-mail templates (T1-178, `human-resources 14/17`, 15 routes under `/api/v1`: `GET|POST hr/offboarding-checklists`, `GET hr/offboarding-checklists/{id}`, `POST hr/offboarding-tasks/{id}/complete`, `GET hr/exit-reason-codes`, `GET|POST hr/exit-interviews`, `GET hr/analytics/{headcount,turnover,tenure,absenteeism,positions,upcoming-expiries}`, `GET hr/recruiting/email-templates`, `PUT hr/recruiting/email-templates/{stage}/{locale}`). Tests written, not run.
  - New tables `hr_exit_interviews` and `rec_email_templates`; `hr_onboarding_tasks` gained `code`; no EF migration was added (as in T1-177). The exit interview feedback is stored protected with `ISecretProtector` (Laravel used an encrypted cast) and shown in the clear. The unit and HTTP tests have not been run (CI only).
  - Not ported: the `LogSensitiveDataReadAccess:hr_exit_interviews` audit of the reads, the audit ledger records and the legacy `Employee.equipment_assigned` column (the web API has none: the asset return tasks are built from `metadata.equipment_assigned`, a list of names or objects with `name`, `description`, `type` or `asset_tag`; an employee without it gets no asset return task). `hr/analytics/positions` reported 0 open job postings and the recruiting e-mail list showed every stage as enabled until T1-179 (closed there). Failures of the offboarding rules (employee not terminated, offboarding already open, task of another kind) answer 422 on `employee_id` or `id` like the Laravel `HumanResourcesException`; an unknown stage or locale of an e-mail template answers 404 after the body is validated. The analytics read every employee of the tenant in memory (as Laravel did) and refuse ranges of more than 240 periods with 422 on `from`.
- Human resources job postings, job applications and the careers page (T1-179, `human-resources 15/17`, 15 routes under `/api/v1`: `GET|POST hr/job-postings`, `POST hr/job-postings/{id}/close`, `GET hr/pipeline-stages`, `PUT hr/recruiting-settings`, `GET|POST hr/job-applications`, `GET|DELETE hr/job-applications/{id}`, `POST hr/job-applications/{id}/{move,notes,reject,consent,hire}`, `GET public/careers/{careersSlug}`). Tests written, not run.
  - New tables `hr_job_postings`, `hr_pipeline_stages`, `hr_job_applications`, `hr_application_stage_events`, `hr_interview_notes`, `hr_recruiting_settings` and `rec_settings`; no EF migration was added (as in T1-177). The personal data of a candidate (name, e-mail, phone, cover note, interview notes) are stored protected with `ISecretProtector` (Laravel used an encrypted cast). The careers page is public: the careers slug selects the company (a cross-tenant read of `rec_settings` of an enabled page, then the request runs in that company) and the route has its own rate limit (`RateLimiting:CareersPermitsPerMinute`, 60).
  - Not ported: the audit ledger entries and the domain events of the candidate stages, the candidate e-mails sent on a stage change, the row lock of concurrent decisions, the careers jobs, job detail, apply and feed routes, the writing of `rec_settings` and the `available_locales` of the careers page (all closed by T1-180: the page now names the languages of the published openings, the intro only when there are none). A hire sends the ordinary `HireEmployeeCommand`, so its validation failures answer on the employee fields; erasing an application overwrites the personal data and soft deletes it with its history and notes. The retention dates count UTC days (Laravel used Europe/Zurich).
- Human resources job openings, careers jobs and recruiting settings (T1-180, `human-resources 16/17`, 15 routes under `/api/v1`: `GET|POST hr/recruiting/job-openings`, `GET|PUT hr/recruiting/job-openings/{id}`, `POST hr/recruiting/job-openings/{id}/{publish,close}`, `GET hr/recruiting/job-openings/{id}/board`, `GET|PUT hr/recruiting/settings`, `POST hr/recruiting/offers/{id}/mark-signed`, `GET public/careers/{careersSlug}/{jobs,jobs/{id},feed.json,feed.rss}`, `POST public/careers/{careersSlug}/jobs/{id}/apply`). Tests written, not run.
  - New tables `rec_job_openings`, `rec_candidate_applications` and `rec_job_offers` (no EF migration, as in T1-177). An opening keeps its languages and its texts by language as JSON; publishing and closing follow the Laravel rules (409 `hr_job_opening_not_publishable`, `hr_recruiting_no_vacancy`, `hr_job_opening_not_open`) and the vacant headcount is the position budget less the employees who have not terminated and the seats other open openings reserve. `PUT hr/recruiting/settings` is the one writer of `rec_settings` (slug unique across companies, retention 6 or 12 months, stage switches and labels; the careers page can only be switched on with a slug), so the `available_locales` and the recruiting e-mail stage switches that T1-178 and T1-179 read are now fed by real rows. The public routes resolve the company from the careers slug (`CareersTenantResolver`), show only `published` openings whose closing day has not passed, never an internal one, and share the careers rate limit. The apply route (multipart) takes a pdf, doc or docx CV up to 5 MB (checked against its first bytes), the honeypot `website` and the consent text version of the page, stores the CV through `IHrDocumentFileStore` and the personal data protected with `ISecretProtector`, and refuses a second open application with the same e-mail (409).
  - Not ported: the domain events, the audit entries and the e-mails of the candidate stages (the application received e-mail), the CV text parsing (an application keeps `cv_parse_status` pending; the skills stay empty until T1-181 adds the parser seam and `reparse-cv`), the stage history rows of the new applications, the row locks of concurrent decisions and the scorecard average of the board cards (null until T1-181). `rec_candidate_applications` and `rec_job_offers` are created here for the board, the apply route and the signature; T1-181 adds the routes that write the offers and move, anonymize or hire the applications. Job feed links use `Reports:FrontendUrl` (Laravel used `recruiting.public_careers_base_url`). The board labels follow the language of the request.
- Human resources candidate applications and offers (T1-181, `human-resources 17/17`, 15 routes under `/api/v1`: `GET|POST hr/recruiting/applications`, `GET|PATCH hr/recruiting/applications/{id}`, `GET hr/recruiting/applications/{id}/cv`, `POST hr/recruiting/applications/{id}/{reparse-cv,move,extend-consent,anonymize,hire}`, `GET|POST hr/recruiting/applications/{id}/scorecards`, `GET|POST hr/recruiting/applications/{id}/offer`, `POST hr/recruiting/offers/{id}/decline`). Tests written, not run.
  - New tables `rec_candidate_stage_events` (the stage history, which the apply route of T1-180 now starts too) and `rec_interview_scorecards` (one per interviewer and interview stage, the overall score is the mean of the criteria), and the columns `notes`, `rejection_reason_code`, `rejection_note`, `consent_extended_at` and `hired_employee_id` of `rec_candidate_applications` (no EF migration, as in T1-177). The list matches `search` (name, e-mail, reference) after reading the protected data, so it filters in memory before paging. A move follows the Laravel rules (hiring only through `hire`, a rejected application only reopens to `applied`, a stage switched off in `rec_settings.pipeline` is refused, rejecting needs a reason code, `board_position` renumbers the column); `extend-consent` takes 6 or 12 months and refuses a consent that ran out; `anonymize` keeps the row, replaces the names, removes the contact data, notes, CV file, scorecard comments and history notes and refuses a hired candidate. An offer is one active offer per application (draft, sent or signed), moves the application to `offer_extended` when the company uses that stage, and sending records a manual signature (no e-signature provider). `hire` needs a signed offer, an open opening and a vacant seat, creates the employee through the ordinary employee hire with the terms of the offer, counts the hire on the opening (closing it as filled when all seats are taken) and starts the oldest onboarding template unless `start_onboarding` is false. The board cards of T1-180 now show the scorecard count and average.
  - Not ported: the audit ledger entries, the domain events and the candidate e-mails (`send_email` of `move` is accepted and ignored, the offer letter is not mailed), the CV text parsing (`reparse-cv` only puts the application back to `pending`; the skills stay empty), the e-signature provider of the offers (manual only), the row locks of concurrent decisions and the `emails` and `extracted_profile` fields of the application detail.

- Attendance timesheets, time bank and corrections (T1-183, `attendance-tracking 2/3`, 12 routes under `/api/v1/attendance`: `GET timesheets/monthly`, `GET timesheets/daily/{workDate}`, `POST timesheets/monthly-close`, `POST timesheets/{id}/validate`, `GET time-bank/{employeeId}`, `GET time-bank/{employeeId}/ledger`, `POST time-bank/{employeeId}/adjustments`, `GET|POST corrections`, `POST corrections/{id}/approve|reject`, `POST manual-entry`):
  - Same model as T1-182: no parallel clock log. New sidecar tables `att_profiles` (per-employee extras: SECO regime, waiver, telework and meal voucher settings, break deduction, badge), `att_timesheets` (one row per employee and day), `att_corrections`, `att_time_bank_ledgers`, `att_time_bank_transactions` (immutable postings with the balance after) and `att_month_closures`; `att_clock_details` gained `is_manual_correction`, `correction_request_id` and `anomaly_reason`. The employee is the user in every route (`employee_id`, `me` accepted for the time bank).
  - Modules: reads and own corrections use `attendance_self`; validate, monthly close, adjustments, approve, reject and manual entry use `attendance` (write). Nobody approves, rejects or enters punches about their own time (403 `att_self_review_forbidden`).
  - The day is evaluated after every punch, daily entry, manual entry, approved correction and at the monthly close, together with the later days of the same week (their overtime depends on the week total). The Swiss rules (daily and weekly maximum, break by length of day, night work, Sunday and holiday work, 11-hour rest, flextime and statutory overtime buckets with the annual cap) and the Italian rules (daily maximum and rest, weekly rest in the 7-day window, weekly 48 hours, overtime limits, night work) were; the findings are stored as `compliance_anomalies` with a code, a severity and parameters. A closed day is never touched.
  - The time bank posts only the difference between the evaluated day and what was already posted, so a re-evaluation never doubles a posting. As in the previous implementation, a working day without a punch gets a timesheet with the scheduled minutes missing (negative flextime) when the month is closed or evaluated; the public holidays are the stored ones plus the national or cantonal calendar, and approved leave days are not scheduled.
  - Monthly close (200 even when blocked, the blocked employees are listed with a code: `month_not_finished`, `month_already_closed`, `month_has_anomalies`, `month_has_pending_corrections`, `approved_exceeds_overtime`, `employee_not_found`): closes every day of the month for payroll, posts the payout or the transfer to the time bank, and keeps the payroll payload in `att_month_closures`.
  - Corrections: a request is for a day that is not in the future and its timestamp falls on that day or the next one, and the same request cannot wait twice (409); approving writes a manual punch (or a daily entry for `simplified_daily_entry`) through the recorder, marked as manual correction, and a decided request answers 409.
  - Not done: the `attendance.month_closed` event for payroll is not dispatched (the payload is stored), overtime approval outside the monthly close allocations, the SECO annual statements, the audit log and export routes (T1-184). The Swiss and Italian thresholds are the ones of the previous implementation and have not been checked against the current law. A default weekly contract of 42 hours (settings) applies when the employee has no working time profile; the weekly hours of the employee record are not used.
  - The unit and HTTP tests are written but have not been run (CI only). Checked with smoke requests against a temporary SQLite database (tables created by `EnsureCreated`, the 12 routes, a full day entered by the office, validation, corrections approved and rejected, month closed and blocked, time bank adjustments, OpenAPI generated); the Italian branch, the night and holiday minutes and the payout path of the close were not exercised over HTTP.
- Attendance kiosk tokens, profiles, presence, approvals, audit log, exports and terminals (T1-184, `attendance-tracking 3/3`, 14 routes under `/api/v1/attendance`: `DELETE geofence-sites/{id}`, `POST|DELETE geofence-sites/{id}/kiosk-token`, `GET profiles`, `GET|PUT profiles/{employeeId}`, `GET presence`, `GET approvals`, `GET audit-logs`, `GET audit-export`, `GET exports/lul|seco`, `POST terminals/events`, `POST kiosk/clock`):
  - Kiosk tokens are `<site id>.<secret>`; only the SHA-256 digest is stored on the site (`kiosk_token_hash`) and it is compared in constant time. The token is shown once, on issue or rotation. The terminal routes are anonymous (`X-Terminal-Token`, rate limited by the `attendance-terminal` policy); the site fixes the tenant and the channel (`hardware_terminal_api` for `terminals/events`, `kiosk_badge_nfc_qr` for `kiosk/clock`). A wrong, revoked or malformed token, or a deleted or inactive site, is a 401.
  - No separate audit table: the audit log and its export read the HR hash-chain history (`hr_time_audit_entries`). Its actions are mapped to created, rectified, approved and rejected; the IP address and the user agent are not stored, so they are not returned. Employees see only their own entries.
  - `PUT profiles/{employeeId}` writes the HR working time profile (the source of truth for the regime, with its history) and the `att_profiles` extras. The agreement details of the simplified and waiver regimes (basis, autonomy, validity) stay in `hr/time/profiles`. The waiver needs a signed agreement and a salary above the HR threshold. The daily contractual minutes are derived from the weekly minutes and `WorkDaysPerWeek`. The profile list is based on the saved HR profiles. Badge uniqueness is checked by the writer; there is no unique database index.
  - Terminal swipes are written to the HR history as the employee (actor name `terminal:<site code>`). A swipe is rejected per item with an `att_` code (unknown badge, out of order, invalid state); duplicates are detected by a digest of tenant, employee, kind, second and external id. A non-domain exception is not swallowed per swipe (500). The `remote_not_allowed` guard is not ported; the position of a swipe is the site itself.
  - Exports (csv, xlsx, pdf, json) are written without a library; the PDF is a compact print view with truncated cells. A period is at most 366 days. Still not done: the `attendance.month_closed` event and the SECO annual statements (T1-183 gaps).
  - The unit and HTTP tests are written but have not been run (CI only).
- Leave management approvals and calendars (T1-185, `leave-management 1/3`, 11 routes under `/api/v1/leave-management`, module `leave_management`: `GET|POST approval-chains`, `PUT|DELETE approval-chains/{id}`, `GET|POST approval-delegations`, `DELETE approval-delegations/{id}`, `GET approvals/pending`, `GET comporto-curtailment`, `GET department-calendar`, `GET holiday-calendars`):
  - New tables `lm_leave_approval_chains`, `lm_leave_approval_chain_steps`, `lm_leave_approval_delegations`, `lm_leave_request_approval_steps`, `lm_holiday_calendars` and `lm_department_staffing_thresholds`; the last two are written by T1-186/T1-187 routes. Laravel `lm_leave_requests`, `lm_leave_entitlement_policies` and `lm_employee_leave_accrual_ledgers` do not exist in the Web API yet.
  - The unit and HTTP tests are written but have not been run (CI only).
- Travel expense rates and trip requests (T1-190, `travel-expense 1/3`, 12 routes under `/api/v1/travel`, module `travel`: `POST rates/defaults`, `GET|POST rates/mileage`, `PUT|DELETE rates/mileage/{id}`, `GET|POST rates/per-diem`, `PUT|DELETE rates/per-diem/{id}`, `GET|POST trips`, `GET trips/{id}`):
  - New tables `travel_per_diem_rates`, `travel_mileage_rates` and `travel_trips`; the itinerary legs, per-diem days, mileage claims and linked expenses arrive with T1-191 and T1-192, so `GET trips/{id}` returned the `legs`, `per_diem_days` and `mileage_claims` lists empty until T1-191 and T1-192 filled them.
  - Known gaps: the audit-ledger domain events of Laravel (`TRAVEL_TRIP_CREATED`, rate created) are not written; the trip number is not unique in the database (the next number is taken from the live trips of the company in the create transaction, so a soft-deleted trip keeps its number and two concurrent requests could read the same one). On a rate update, a missing optional field keeps its value except `country`, `tax_free_daily_amount` and `notes`, which are cleared.
  - The unit and HTTP tests are written but have not been run (CI only).
- Leave management policies, ledgers and holiday catalog (T1-186, `leave-management 2/3`, 11 routes under `/api/v1/leave-management`, module `leave_management`: `POST holiday-calendars`, `PUT|DELETE holiday-calendars/{id}`, `GET holidays/catalog`, `GET integrations/payroll-summary`, `GET ledgers`, `POST ledgers/calculate-monthly`, `GET|POST policies`, `PUT|DELETE policies/{id}`):
  - New tables `lm_leave_entitlement_policies` and `lm_employee_leave_accrual_ledgers`; the comporto window, ceiling, grace months, vacation entitlement and deadline alerts now come from them, and `apply_curtailment` writes the reduction to the vacation ledger (without a ledger it stays `applied_to_ledger: false`).
  - Known gaps: the employee has no date of birth in the Web API, so the Swiss entitlements under 20 and over 50 are stored but never applied; the active contract is not read for the full-time share (only `FteRatio`); leave taken, planned and waiting are written to the ledger by the requests of T1-187, but no `LeaveAccrualLedgerUpdated` event is published; the Laravel `Gate` of the policy is replaced by `LmActors` (owner, administrators, HR, payroll, department managers or a leave management grant); deletes answer 204 instead of 200 with a message; a policy or holiday calendar code that already exists answers 409 (Laravel fails with a database error); on `PUT` the optional limits of a policy are replaced by what is sent.
  - The unit and HTTP tests are written but have not been run (CI only); the monthly accrual and the catalog were checked by hand against the Laravel services, not against a Laravel run.
- Leave management requests and staffing (T1-187, `leave-management 3/3`, 11 routes under `/api/v1/leave-management`, module `leave_management`: `GET|POST requests`, `POST requests/sick-inps`, `GET requests/{id}`, `GET requests/{id}/approval-steps`, `POST requests/{id}/approve|cancel|decisions|reject`, `GET staffing-thresholds`, `PUT staffing-thresholds/{departmentId}`):
  - New table `lm_leave_requests`; the department calendar, comporto and payroll summary now read it instead of `hr_leave_requests`, the payroll summary returns the INPS PUC, SUVA and INAIL references, and the pending approvals filter requests still pending, not locked by a workflow and not the own request. The INPS protocol, SUVA and INAIL claim numbers, Legge 104 reference and rejection reason are stored protected.
  - Known gaps: no generic workflow engine (`is_locked` is respected but nothing sets it), no leave events are published, and the leave requests of human resources (`hr_leave_requests`) and of leave management are two separate books.
  - The unit and HTTP tests are written but have not been run (CI only); the routes were checked with an authenticated smoke run on SQLite.
  - The HTTP 500 on every request (including `/health/live` and `/openapi/v1.json`) was a code defect, not environmental: `MapHub` creates several endpoints and the shared endpoint name `realtime.hub` made routing throw a duplicate endpoint name. It is fixed on `dev` (not in this slice).
- Travel expense trip changes, itinerary, mileage and expenses (T1-191, `travel-expense 2/3`, 12 routes under `/api/v1/travel/trips`, module `travel`: `PUT|DELETE {id}`, `POST {id}/advance-paid|approve|complete`, `GET|POST {id}/expenses`, `DELETE {id}/expenses/{itemId}`, `POST {id}/legs`, `PUT|DELETE {id}/legs/{itemId}`, `POST {id}/mileage-claims`):
  - New tables `travel_legs`, `travel_mileage_claims` and `travel_trip_expenses` (soft delete, tenant and company scoped); `GET trips/{id}` now returns the real `legs` (by sequence) and `mileage_claims` (by date) lists (the `per_diem_days` list is filled by T1-192). A trip is changed and deleted only as a draft (deleting also removes its legs, claims and expense links); legs, claims and expense links are worked on while the trip is a draft, approved or completed. Approving needs an owner, administrator, HR, accountant or `travel.approve`/`travel.*` and never applies to the own trip (except for the owner); the advance payment needs an owner, administrator, accountant or `travel.reconcile`/`travel.*`. A mileage claim snapshots the rate of the latest year not after the journey.
  - Known gaps: the expenses feature is not migrated, so there is no `expenses` table to read: `ITravelExpenseSource` (default `UnavailableTravelExpenseSource`, to be replaced by the expenses module) finds no expense, hence `POST trips/{id}/expenses` answers 422 on `expense_id` and `GET trips/{id}/expenses` lists nothing in production until then (the HTTP tests plug in a stand-in); the link rules (own, reimbursable, not rejected, same currency, from 14 days before to 60 days after the trip, not linked elsewhere) are implemented against that port. The audit-ledger domain events of Laravel are not written. `PUT trips/{id}` replaces the request: the unsent `currency`, `rate_jurisdiction`, `estimated_budget` and `advance_amount` keep their value, the unsent times are cleared (Laravel kept them).
  - Fix of T1-190: `FatturaFacile.Application.Travel` was missing from `RegisteredNamespaces`, so no handler or validator of the module was registered (every request failed with 500); it is registered now.
- Electronic signature envelopes and signing links (T1-216, `electronic-signature 1/3`, 15 routes: `/api/v1/public/sign/{token}` (show, `challenge`, `decline`, `document`, `sign`), `POST /api/v1/public/signatures/verify` and, module `electronic_signature`, `signatures/dashboard`, `signatures/envelopes` (list, create), `envelopes/{id}` (show), `audit`, `download/{kind}`, `recipients/{recipientId}/graphometric`, `remind`, `send`):
  - Only the built-in `native` provider exists: it issues simple and advanced signatures. The qualified tier (FEQ) is refused with 422 `signature_level_not_supported`; the provider configurations, templates, the `void` route and the lookups came with T1-217 and the trust lists come with T1-218.
  - The signed copy is the original file: no PAdES, CAdES or XAdES signature and no visible stamp is applied, so `signed_sha256` equals `original_sha256` and the evidence lives in the hash chained audit trail and the PDF certificate of completion. There is no trusted time stamp (the digital preservation module T1-211 is not migrated): the trail records `timestamp_unavailable` and the verification never reports a timestamp.
  - Business documents (quote, purchase order, contract...) are read through `ISignableDocumentSource`; no module registers one yet, so only `signable_type=upload` works in production (the other types answer 422 `signature_source_unavailable`). The tiers required by the policy are applied to the amount of the document (the HTTP tests plug in a source of purchase orders).
  - The messages go through `ISignatureNotifier`, whose default `LoggingSignatureNotifier` only logs (the secret of the link is never logged); a message that cannot be sent never undoes a signature. SMS codes go through the existing `ISmsSender`. No scheduled job expires envelopes or sends the automatic reminders (`reminder_days` is stored): an envelope expires when its link is used, and `POST envelopes/{id}/remind` is the only reminder.
  - The files are stored unencrypted on the local disk (`SignatureStorage:Directory`) without antivirus; the handwritten strokes are sealed with the data protection key ring and never returned by the API. The image of a handwritten signature is taken from the request (no PNG is drawn from the strokes) and the identity data of a recipient is stored protected.
  - A one-time code lives 10 minutes, is locked after 5 wrong tries (429 `signature_otp_locked`) and a new challenge resets it. Public routes are rate limited per client address (`RateLimiting:ElectronicSignaturePortalPermitsPerMinute`, 30 by default, and `ElectronicSignatureChallengePermitsPerMinute`, 5, on challenge and sign). The audit-ledger domain events of Laravel are not written. Tests written, not run (CI only).
- Electronic signature provider configurations, templates, void, lookups, policy and preview (T1-217, `electronic-signature 2/3`, 13 routes under `/api/v1/signatures`, module `electronic_signature`: `POST envelopes/{id}/void`, `GET lookups`, `GET policy`, `GET preview`, `GET|POST providers`, `PUT|DELETE providers/{id}`, `POST providers/{id}/test`, `GET|POST templates`, `PUT|DELETE templates/{id}`):
  - New tables `signature_provider_configs` and `signature_templates` (soft delete, tenant and company scoped; no EF migration, the schema is created by `EnsureCreated` or by the migration step of the deployment).
  - The credentials of a provider are one JSON object sealed with `ISecretProtector` and never returned (`configured_credentials` lists the names that are set); a blank or missing credential keeps its stored value, so a stored secret can only be replaced, not cleared (delete and recreate the configuration). The PKCS#12 `certificate` (multipart, 512 KB, `.p12` or `.pfx`, password required) is opened with its password and must hold a private key before it is stored on the signature storage; its password lives in the sealed credentials. The certificate file is removed when the configuration is deleted, before the transaction commits.
  - Only the built-in `native` provider has an adapter: the other providers (Swisscom, InfoCert, Namirial, Skribble, DeepSign, Aruba) can be configured and listed (`available: false` in the lookups), `POST providers/{id}/test` only checks their settings and never calls the remote service (status `failed`), and an envelope that names one answers 422 `signature_provider_not_supported`. The test of the native provider always passes.
  - An envelope picks its provider from `provider_config_id`, then from the template, then from the default configuration of the company (native, active and covering the legal framework); the `sandbox` flag of the envelope follows the configuration. A configuration covers a framework as follows: `EU` eIDAS, `CH` ZertES, `BOTH` all three (a `DUAL` envelope needs `BOTH`).
  - A template can tighten the statutory floor of `SignaturePolicy` (employment contract FEQ, purchase order FEA from 5000 and FEQ from 25000) but never relax it; the highest `min_amount` reached wins, the currencies are compared at par and the policy is now enforced by the create route even when no `template_id` is sent. Creating from a template takes its routing, expiry, reminders and provider when the request leaves them out and refuses a template of another kind of document (422 `signature_template_type_mismatch`) or a switched off one (422 `signature_template_inactive`). `GET policy` returns the template as data (null when none applies) and the lowest tier as the `minimum_level` meta.
  - Void: a draft or open envelope becomes `cancelled` (a closed one answers 409 `signature_envelope_closed`), the recipients who were asked receive a `voided` mail carrying the reason (the default `LoggingSignatureNotifier` only logs it; the mail template of `voided` has to be added to the real transport), and the document can be sent again. Preview renders a business document through `ISignableDocumentSource` and, like in Laravel, needs the right to send (a read-only user gets 403); no source is registered yet, so it answers 422 `signature_source_unavailable` in production.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite with the new tables, DI validation, `/health/live`, OpenAPI generation, authenticated requests of the routes) was done against a temporary SQLite database, which must be recreated to get the new tables.
- Electronic signature trusted lists, validator and provider callback (T1-218, `electronic-signature 3/3`, the last 4 routes: `GET signatures/trust-lists`, `POST signatures/trust-lists/sync`, `POST signatures/validator` (module `electronic_signature`) and the public `POST /api/v1/webhooks/signatures/{provider}`). The electronic-signature module is complete (32 of 32 routes):
  - New tables `signature_trust_lists` (the state of each list: last synchronisation, outcome, anchor count) and `signature_trust_anchors` (the certificates of the qualified trust services, base 64 DER and SHA-256 thumbprint). Both are scoped to the company, not shared across companies: every company synchronises its own copy (the interceptor forbids writing global rows from a request). No EF migration (`EnsureCreated` or the migration step of the deployment).
  - `sync` downloads the list through `ITrustListFetcher` (`HttpTrustListFetcher`) and keeps the certificates of the services of type qualified CA (`/CA/QC`) and qualified time stamping (`/TSA/QTST`) whose status is granted or recognised. The European address is the list of lists, which is followed to the lists of the member states (HTTPS and public hosts only, 60 lists at most, a list that fails is skipped). A list that fails keeps its previous anchors and records the failure; 502 `signature_trust_list_sync_failed` is returned only when no list asked for could be read. The Swiss list has no default address (`SignatureTrustLists:ChUrl`): until it is set the `ch` source fails with a clear message. The sync needs the write right (`signatures.configure` of Laravel), the state and the validator need the read right.
  - `validator` reads a PDF (PAdES), p7m/p7s/p7 (CAdES, DER or base 64) or XML (XAdES) up to 15 MiB and answers per signature: integrity (`valid`, `invalid`, `unverifiable` for a detached p7s or a reference outside the document), the signer certificate, the signing time, whether the chain ends at an anchor of the company (`trusted`, `trusted_by`) and whether the certificate was valid when the signature was made; the verdict is `valid`, `indeterminate`, `invalid`, `no_signature` or `unreadable`. It does not check revocation (CRL/OCSP), the qualified status or the signature policy, does not validate the time stamp tokens and does not follow nested signatures, so a `valid` verdict is not an eIDAS qualified validation report. XSLT transforms and external references of an XML signature are never evaluated. It needs the package `System.Security.Cryptography.Xml`.
  - The callback `POST /api/v1/webhooks/signatures/{provider}` is public (no session or CSRF; 120 requests a minute per address, `RateLimiting:ElectronicSignatureWebhookPermitsPerMinute`, 1 MiB). The credential is the hexadecimal HMAC-SHA256 of the raw body in the `X-Webhook-Signature` (or `X-Signature`) header, made with the `webhook_secret` credential of the provider configuration of the envelope (the Laravel code relied on the provider adapters, which are not ported). The envelope is found by `provider` and `external_id`; an unknown envelope is acknowledged (200) and ignored, `native` and unknown providers answer 404 `signature_webhook_provider_unknown`, a bad or missing signature 401 `signature_webhook_unauthorized` and a body that is not a JSON object naming the envelope (`envelope_id`, `envelopeId`, `external_id` or `id`) 422. The events `completed`/`signed`, `declined`/`rejected`, `expired` and `cancelled`/`voided` move an open envelope (the others, and a callback for a closed envelope, are only audited as `provider_callback`). Since no adapter can create an envelope at an external provider yet, only envelopes that carry an `external_id` (set by a future adapter) can be reached.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite with the new tables, DI validation, `/health/live`, OpenAPI generation, authenticated requests of the routes) was done against a temporary SQLite database, which must be recreated to get the new tables.
- Print designer preview, default and versions (T1-220, `print-designer 2/2`, the last 5 routes, module `print_designer`: `POST print-templates/{id}/preview`, `POST print-templates/{id}/set-default`, `GET print-templates/{id}/versions`, `GET print-templates/{id}/versions/{versionNumber}`, `POST print-templates/{id}/versions/{versionNumber}/rollback`). The module has 18 of 18 routes:
  - `preview` renders a template (also a system template, read access) from the saved layout or from the unsaved `draft` of the designer (layout, stylesheet, sheet, protected zones; a draft is checked like a save and answers 422 `layout_not_compliant`), with the sample document or the stored invoice / delivery note `document_id` (404 `print_document_not_found`), in `language` it, de, fr or en (the language of the customer by default) and `format` pdf, zpl or escpos. The answer is `format`, `mime_type`, `filename`, `language`, `encoding` (`base64` for pdf and escpos, `text` for zpl), `content`, `page_count`, `xml_embedded` and `formats`. Nothing is stored.
  - The render engine resolves the layout once (placeholders and `{{Caption.*}}` in the language of the document, `visible_if` for the common comparisons, tables flowing over pages with the header repeated, footer region and `page_number` repeated on every page, room kept for the protected zones) and three writers draw the result: a dependency-free PDF 1.4 (Helvetica, rules, frames, Code 128 / EAN-13 / QR drawn as rectangles), ZPL II at 203 dpi and ESC/POS on 48 columns with the barcode commands and a cut per page.
  - `set-default` makes a template of the company the default of its document type (403 for a system template). `versions` lists the versions, latest first, with the element diff; `versions/{n}` adds the stored layout, stylesheet, zones and sheet (404 `print_template_version_not_found`); `rollback` restores a version as a new version (the history is never rewritten, the summary defaults to "Rollback to version n", the restored layout is checked again, 403 for a system template).
  - New translations in 5 locales: the 40 captions and the two new errors. No new table, no EF migration.
  - Known gaps (T1-220b, T1-220c delivered the rest; see T1-220d): the 8 system templates are seeded and every one previews; `xml_embedded` is true only for a stored invoice that has SDI XML; `visible_if` expressions with parentheses, lists or functions are treated as visible; the PDF uses the standard Helvetica font, so characters outside Latin-1 (the euro sign is mapped) print as `?`; the ESC/POS output has no bold.
  - Print designer leftovers (T1-220c, no new table, no EF migration; routes 18 + 4 additions below):
    - Tables that continue on another page carry the running total of the `Line.Total` column: the last row of a page is "carried forward", the first row of the next one "brought forward" (`table.carry_forward: false` switches it off; texts translated in 5 locales).
    - The perforation lines of the Swiss payment part have scissors (a glyph of lines and circles, so it works in the Latin-1 PDF and in ZPL).
    - Logos may be PNG (every depth, colour type and interlacing), JPEG (also progressive, 12-bit and CMYK), GIF or SVG (rasterised by a built-in renderer without external resources). **Addition to the spec** (the Laravel contract has no upload): `GET|POST print-templates/letterhead-profiles/logos` (multipart `file`, png/jpg/jpeg/gif/svg up to 2048 KB, checked by content, at most 50 per company) and `GET|DELETE print-templates/letterhead-profiles/logos/{name}`, module `print_designer`. A logo is stored as `logos/<guid>.<ext>` under `PrintAssetStorage:Directory/<tenantId>/`; the answer's `path` goes into `logo_asset_path` or `secondary_logo_path` of a letterhead profile; a logo that a profile uses is not deleted (409 `logo_in_use`); the download is served with `nosniff` and a sandboxing CSP.
    - The ZPL output prints pictures (PNG, GIF, SVG, JPEG) and QR codes as 1-bit graphic fields at the size of their box (so the QR-bill keeps its 46 mm code), white boxes and the scissors.
    - `flow: after_table` places a block of elements under the last row of the table (page of the end of the table, or a new page when it does not fit; the block keeps its internal layout and the declared `y` only orders it). The Italian courtesy invoice, the Swiss invoice and the quote use it; `repeat: last` with `table.reserve_bottom_mm` still works.
    - The unit and HTTP tests are written but have not been run (CI only).
  - Print designer pictures and receipts (T1-220d, no new route, table, translation or package):
    - Progressive, 12-bit, CMYK and YCCK JPEG logos are decoded by the built-in decoder (CMYK is converted to RGB without a colour profile, so colours differ from colour-managed viewers; arithmetic-coded and lossless JPEG are not read).
    - The SVG renderer draws gradients with all their stops, dashes, clip paths, masks, `style` sheets (type, class, id, descendant and child selectors) and `text`/`tspan`. Text uses a built-in single-stroke Latin font, not the requested typeface (other characters are blank). `image`, `use`, markers, filters and patterns are still not drawn.
    - The ESC/POS output prints pictures and QR codes as raster images at their real size (at most the 72 mm of 80 mm paper). The Swiss payment part is listed in one column with its 46 mm QR code and Swiss cross: a payment aid on a receipt, **not** a slip in the SIX layout. Nothing was tried on a physical printer, and the text is Latin-1 without selecting a printer code page.
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and the 5 routes) was done.
- Document extraction (T1-221, `ocr-extraction`, all 12 routes, modules `ocr_inbox`, `ocr_capture` and `ocr_settings`: `GET ocr-inbox`, `POST ocr-inbox/documents`, `GET ocr-inbox/{id}`, `POST ocr-inbox/{id}/confirm`, `PUT ocr-inbox/{id}/draft`, `POST ocr-inbox/{id}/reject`, `POST ocr-inbox/{id}/rerun`, `POST ocr-inbox/capture`, `GET|PUT ocr-inbox/configuration`, `GET ocr-inbox-downloads/{job}` and `POST webhooks/inbound-email`):
  - New tables `ocr_extraction_jobs` (one reading of one document of the document manager: state, channel, category, engine, confidence, supplier, what was read, draft and confirmed review) and `ocr_configurations` (one row per company). No EF migration (`EnsureCreated` or the migration step of the deployment).
  - States (decision of this port, the spec does not list them): `queued`, `processing`, `ready_for_review`, `confirmed`, `rejected`, `failed`; the inbox shows `queued`, `processing`, `ready_for_review` and `failed`; `confirmed` and `rejected` are final. Categories: `supplier_invoice` (default), `credit_note`, `expense_receipt`, `delivery_note`, `other`. Engines: `native`, `tesseract`, `azure_document_intelligence`, `google_document_ai`, `aws_textract`.
  - The engines sit behind `IOcrProvider`. The built-in `native` engine runs in the request: it reads text files, XML and the text layer of PDF files (`IDmsOcrEngine`) and finds invoice number, date, total, currency, VAT number and IBAN with the extraction rules of the document manager; the confidence is the one of the engine scaled by how many of the four key fields were found, and the supplier is the contact whose VAT number matches. The company chooses a primary and a fallback engine; an engine that is not registered, throws `OcrProviderException` or fails passes to the next, and when none reads the file the job is `failed` with its reason (`file_missing`, `provider_unavailable`, `no_text`, ...). A failed job can still be completed by hand (draft and confirm are open to `ready_for_review` and `failed`).
  - Jobs run inline (no queue worker): `documents`, `capture`, `rerun` and the webhook answer with the job already read. `documents` of a document that already has an open job returns that job. `capture` takes `file` (jpg, jpeg, png, webp, pdf) or up to 20 `pages[]` (jpg, jpeg, png of 8 bits per channel, not interlaced; joined into one PDF without decoding them) up to 15 MiB each, files the document in the document manager (a content that is already stored is a 409) and a repeated `client_reference` returns the job that exists. Capture has its own rate limit (`RateLimiting:OcrCapturePermitsPerMinute`, 60, per address instead of per user).
  - `confirm` and `draft` share the rules of the review (header with `issue_date` and a 3 letter `currency`, 1 to 500 lines, optional matches; `vendor_id` must be a contact of the company); `confirm` also checks that net and VAT add up to the gross within 0.05 and is final. `reject` needs a reason; `rerun` of a confirmed or rejected job is 422 `ocr_job_closed`. The show answer wraps the job (`job`) with `extracted`, `draft`, `reviewed`, the file and a signed `source_url` valid `OcrExtraction:DownloadLinkMinutes` (15) minutes, served by the public `ocr-inbox-downloads/{job}` (signature of `ReportLinkSigner`, 403 when invalid, inline with `nosniff` and a sandbox CSP).
  - The configuration (`ocr_settings`) is created on the first read with the inbound address `ocr-{token}@{OcrExtraction:InboundEmailDomain}`; API keys are protected with `ISecretProtector` and never returned (`api_key_set`), an absent `api_key` keeps the stored one and a blank one removes it, and `provider_settings` replaces the stored list.
  - The webhook is public (120 requests a minute per address, 40 MiB): the credential is the hexadecimal HMAC-SHA256 of the raw body in `X-Signature` (optionally `sha256=`-prefixed; with `X-Timestamp` the signed text is `timestamp.body`, 300 seconds of tolerance), made with `OcrExtraction:InboundWebhookSecret`; a blank secret refuses every call (401). The company is found by the token of the recipient; each attachment (pdf, xml, png, jpeg, webp up to `InboundMaxAttachmentBytes`, 15 MiB) is filed and read on its own, a message is stored once (`message_id` + position) and the answer is 202 with `accepted`, `job_ids` and `skipped` (`invalid_base64`, `too_large`, `unsupported_type`, `duplicate`, `storage_failed`). The Laravel signature middleware, its header names and the address shape were not in the spec and are decisions of this port.
  - Known gaps: only the `native` engine is implemented, so a scanned image or a PDF without a text layer gives a `failed` job until an external engine (tesseract, Azure, Google, Textract) is registered behind `IOcrProvider`; the auto-confirmation settings are stored but nothing confirms a job without a review yet; confirmed documents create no record because no module registers an `IOcrConfirmationTarget` (supplier invoice, expense, delivery note: `resulting_entity_type` and `resulting_entity_id` stay empty); `PUT` of the endpoint of a provider only checks that it is an http(s) address (it is not called yet); the review inbox is the grid list of the jobs, without the workbench counters of the Laravel query.
  - Translations in 5 locales for the messages and the new errors. The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and authenticated requests of the routes) was done.
- Aruba e-invoicing 1/3 (T1-222, `aruba-einvoicing`, 15 routes of 44, module `invoicing`: `GET|POST aruba/downloads`, `GET aruba/downloads/{id}`, `GET aruba/downloads/{id}/file`, `GET aruba/esiti`, `GET aruba/esiti/{id}`, `POST aruba/esiti/{id}/refresh`, `GET|POST aruba/financial-communications`, `GET aruba/financial-communications/{id}`, `GET aruba/financial-communications/{id}/pdd`, `POST aruba/financial-communications/{id}/refresh`, `POST aruba/invoices-in/{id}/esito`, `POST aruba/invoices-in/{id}/import`, `GET aruba/invoices-{direction}`):
  - New tables `aruba_transmissions`, `aruba_notifications`, `aruba_esiti_committente`, `aruba_downloads` and `aruba_financial_communications` (columns of the schema spec; `import_error` is a column of its own instead of a key of `payload`, `signed` is `is_signed` in the entity but stays `signed` in JSON). No EF migration (`EnsureCreated` or the migration step of the deployment).
  - Aruba sits behind the port `IArubaGateway` and its files behind `IArubaFileStore` (file system, `ArubaEInvoicing:Storage:Directory`, default `App_Data/aruba`). The only gateway is the in-process `InProcessArubaGateway` (deterministic, offline: counters for the identifiers, a download job is ready at its first read, a message is accepted, a financial communication completes with a proof); its hooks (`Publish`, `SetEsitoState`, `SetFinancialState`, `SetFinancialProof`, `Outage`) are what the HTTP tests and the simulator of T1-224 use. The HTTP client of Aruba (OAuth, demo and production) comes with the configuration of T1-224.
  - Behaviour decided by this port (the spec lists no rules for these routes): `POST aruba/downloads` takes `direction` (`in`/`out`), 1 to 100 `ids` of transmissions of the company with that direction and a known Aruba id, and `types` among `xml`, `zip`, `pdd`, `preview` (the list `ArubaDocumentService::DownloadTypes` is not in the spec); the archive is stored when a `GET aruba/downloads/{id}` finds the job done (there is no polling job yet) and `.../file` is 404 `aruba_file_not_found` before that. The answer of the buyer (`esito` `EC01` or `EC02`, a description is required for `EC02`) needs a received invoice with an SDI identifier (422 `aruba_esito_not_sendable`), is answered once unless the first answer ended in error (409 `aruba_esito_already_sent`) and answers 201; `refresh` of a settled answer or communication does not call Aruba. Financial communication types are `DTE`, `DTR`, `ANN` (the list is not in the spec); the file is limited by `ArubaEInvoicing:MaxFileBytes` (5 MiB) and the proof of preservation is fetched once and kept. An invoice is final (`is_final`) unless it is `processing`, `sent` or `delivered`.
  - `POST aruba/invoices-in/{id}/import` reads the XML (stored copy first, then Aruba, which is kept), opens it with `IP7mReader` and registers it with `PassiveInvoiceReceiver` of the SDI module (the supplier invoice, its ledger entry and envelope); an invoice already imported is returned as it is; a file that cannot be imported keeps the reason in `import_error` and answers 200. The import answer carries `notifications` and `esiti`; lists omit them.
  - Known gaps: the downloads and the communications are not polled in the background; no audit-ledger event is written. See the entry of Aruba e-invoicing 3/3 for the rest.
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and the 13 paths, success paths of downloads, esito, communications and import) was done.
- Aruba e-invoicing 2/3 (T1-223, `aruba-einvoicing`, 15 more routes of 44, module `invoicing`: `GET aruba/invoices-{direction}/remote`, `GET aruba/invoices-{direction}/{id}`, `GET aruba/invoices-{direction}/{id}/notifications`, `POST aruba/invoices-{direction}/{id}/notifications/sync`, `GET aruba/invoices-{direction}/{id}/pdd`, `GET aruba/invoices-{direction}/{id}/preview`, `POST aruba/invoices-{direction}/{id}/refresh`, `GET aruba/invoices-{direction}/{id}/xml`, `GET aruba/invoices-{direction}/{id}/zip`, `POST aruba/invoices/{invoice}/send`, `GET aruba/notifications`, `GET aruba/notifications/{id}`, `GET aruba/notifications/{id}/remote`, `POST aruba/simulator/notification`, `POST aruba/simulator/received-invoice`):
  - No new tables. `IArubaGateway` gained `FindInvoicesAsync` (remote search), `GetInvoiceStateAsync`, `ListNotificationsAsync`, `GetNotificationAsync` and `UploadInvoiceAsync`; `InProcessArubaGateway` also implements `IArubaSimulator` (`PublishReceivedInvoice`, `PublishNotification`, plus the concrete `SetInvoiceState`). `Infrastructure.Desktop` does not use these interfaces and is unchanged.
  - Sending: `ArubaSdiGateway` decorates the default `ISdiGateway` so a tenant whose SDI channel is `aruba` uploads through `IArubaGateway` (a gateway registered by the host is left alone). `POST aruba/invoices/{invoice}/send` loads the invoice, answers 422 `aruba_channel_not_selected` when the company does not use the Aruba channel, sends it with the `SdiInvoiceTransmitter` of the SDI module (same checks, envelope and logs as `sales/invoices/{id}/send-sdi`) and keeps an issued `aruba_transmissions` row (`source` `upload`, state `processing`, `aruba_id` = the SDI identifier of the metadata). There is no job runner: `queue` is validated as a boolean and ignored, the invoice is always sent at once and the answer is 201. Retries are covered by the `Idempotency-Key` header; a second send of a transmitted invoice answers 422.
  - Reading: `{id}`, `refresh` and `notifications/sync` answer with the notifications (oldest first) and the answers of the buyer; the XML of a notification is only present with `with_xml` (`1`, `true`, `on`, `yes`). `xml`, `zip` and `pdd` serve the stored copy or fetch it from Aruba once and keep it (404 `aruba_document_unavailable`, `aruba_pdd_not_available`); `preview` renders the XML (plain or signed) with the FatturaPA renderer of the SDI module and answers `{html}`. `refresh` copies the state of Aruba and never replaces a final state with one that is not final; `sync` stores only the notifications that are new (by file name) and moves the state of an issued invoice (`NS` rejected, `RC` delivered, `MC` not delivered, `AT` undeliverable address, `DT` deadline expired, `NE` with `EC01`/`EC02` accepted/refused). `remote` searches what Aruba keeps (`creation_start_date` and `creation_end_date` are required; the country filters are validated but the in-process Aruba does not apply them); `notifications/{id}/remote` keeps the XML Aruba returns when the notification has none.
  - Simulator: `POST aruba/simulator/notification` (`transmission_id`, `notification_type` among `NS`, `RC`, `MC`, `NE`, `DT`, `AT`; `NE` is always an acceptance) publishes the notification at the in-process Aruba and stores it as the webhook would; `POST aruba/simulator/received-invoice` publishes a FatturaPA (one line of 100 plus 22% VAT, supplier `09876543210`) addressed to the company, or to the VAT number / fiscal code given, and copies it to the company (`source` `simulator`), ready for `invoices-in/{id}/import`. Both answer 201 with the invoice and work wherever the in-process Aruba is the registered gateway.
  - `invoices-in/{id}/import` (T1-222) now also keeps the reason when the supplier invoice importer refuses the file with a validation error (file addressed to another VAT number), as the T1-222 test expects; since T1-224 the import is atomic (the changes of a refused import are discarded, so no passive invoice is left behind) and the reason is kept on the transmission.
  - Known gaps: the real Aruba HTTP client does not exist, so `send` and `remote` only work against the in-process Aruba (see the entry of Aruba e-invoicing 3/3).
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` with the 15 new paths, authenticated requests of every route including send, refresh, notification sync, simulator and the import success path) was done.
- Artisanal gelato 1/2 (T2-4, `artisanal-gelato`, 13 routes of 26, module `artisanal_gelato`: `POST gelato/ganache/calculate`, `GET|POST gelato/ingredients`, `PUT gelato/ingredients/{id}`, `GET|POST gelato/lots`, `POST gelato/lots/{id}/complete`, `GET gelato/lots/{id}/genealogy`, `POST gelato/lots/{id}/haccp-readings`, `GET|POST gelato/orders`, `PATCH gelato/orders/{id}/status`, `GET gelato/recipes`)
  - New tables `gelato_technical_ingredients` (`IGlobalRecordEntity`), `gelato_balanced_recipes`, `gelato_recipe_lines`, `gelato_pasteurization_churn_lots`, `gelato_lot_material_consumptions` and `gelato_assorted_box_and_cake_orders`.
  - Known gaps (T2-5): the remaining 13 routes (`POST gelato/recipes`, `POST gelato/recipes/balance`, `GET|PUT gelato/recipes/{id}`, `POST gelato/recipes/{id}/clone`, `PUT gelato/recipes/{id}/ganache-spec`, `POST gelato/recipes/{id}/scale`, `GET gelato/reference`, `POST gelato/scale-readings`, `GET gelato/showcase/{locationKey}`, `GET gelato/showcase/{locationKey}/book`, `POST gelato/showcase/{locationKey}/publish`, `GET public/gelato/{tenantId}/showcase/{locationKey}/book`), the remaining 4 tables (`gelato_chocolate_ganache_specs`, `gelato_showcase_active_flavors`, `gelato_showcase_ingredient_books`, `gelato_scale_readings`), and the global `GelatoReferenceSeeder` (200+ reference ingredients) are deferred to T2-5; unit and HTTP tests are written but not run locally (CI only).
- INTRASTAT declarations 2/2 (T1-231, `intrastat`, the last 9 routes of 19: `POST intrastat/declarations/{id}/validate|submit|transmit`, `GET intrastat/declarations/{id}/transmissions`, `POST intrastat/exports`, `GET intrastat/periodicity`, `GET intrastat/product-profiles`, `PUT|DELETE intrastat/product-profiles/{productId}`; new tables `intrastat_transmissions` and `intrastat_product_profiles`)
  - Ported from the Laravel module: the code lists and VAT code lengths, the checks of `validate` (a failing declaration goes back to draft), the fixed-position telematic file (Allegato XII, ASCII, CR LF), the export of validated or submitted declarations only, the transmission of validated declarations through `sandbox` (default, protocol `SBX...`, marks the declaration `submitted`) or `adm` (https POST configured in `Intrastat:Adm`; a failure is recorded and answered 502) and the periodicity advice measured on the invoices of the four quarters before. This also corrects T1-230: delivery terms are stored as the groups E, F, C, D, the code values follow Tabella A/B, periods start from 2022, Greece is `EL`, `generate` takes `includes_statistical_data` and `has_annual_flows_above_20_million`, leaves the columns a list does not carry empty, reports amounts under 0.50 euro as 1, and the obliged VAT number defaults to the company's when it is Italian.
  - Known gaps: the file is not signed and the ADM authentication and answer format are unconfirmed (no SFTP channel, no client certificate, no outbound address guard since the URL is deployment configuration); the periodicity advice counts only the rows that have a product profile or a CN8 code, the others are returned as `unclassified_totals`; the generation still has no statistical value and no triangular or processing natures, and purchases get a CN8 code only from the product profile.
  - The unit and HTTP tests are written but have not been run (CI only).
- INTRASTAT declarations 1/2 (T1-230, `intrastat`, 10 routes of 19, module `intrastat`: `GET intrastat/codes`, `GET|POST intrastat/declarations`, `POST intrastat/declarations/generate`, `GET|PUT|DELETE intrastat/declarations/{id}`, `POST intrastat/declarations/{id}/lines`, `PUT|DELETE intrastat/declarations/{id}/lines/{lineId}`)
  - New tables `intrastat_declarations` and `intrastat_declaration_lines` (tenant scoped, soft delete; there is no EF migration, the schema comes from `EnsureCreated`). A declaration is an INTRA-1 (sales) or INTRA-2 (purchases) of a month (`M`, 1-12) or quarter (`T`, 1-4); the list takes `flow`, `year` and `status` besides the grid protocol, and the lines and the count and total of each section are returned by show, create, update and generate only (the total of section 2 subtracts the lines with sign `-`).
  - Behaviour decided by this port (the spec lists the rules of the form requests but not the handlers): `reference_number` is unique per company and the next free one is used when it is not sent; `flow` cannot be changed; a period above the periodicity is a 422 on `period`; a submitted declaration cannot be changed or deleted (422 `intrastat_declaration_locked`) and a validated one goes back to draft when it or its lines change; lines are numbered per section, `section` is required to add a line and cannot change, the amounts and quantities are whole numbers; `DELETE` answers 204 and soft-deletes the declaration with its lines. The values of `IntrastatCodes` (content and special case codes, natures, Incoterms, transport, supply and payment codes) are written by this port, and the labels of `GET intrastat/codes` are English, not translated.
  - `generate`: the spec lists only `unclassified_as` and `defaults`, so the body also takes `flow`, `year`, `periodicity` and `period`. It reads the posted sales invoices (not proforma) or the received invoices dated in the period whose partner (customer or supplier) is in another member state of the European Union, one row per invoice row; the CN8 code is the first 8 digits of the TARIC code of the row, the amounts are rounded to the euro (away from zero) and converted with the exchange rate of the invoice. Goods go to section 1 and services to section 3; a row without a CN8 code is declared as `unclassified_as` or skipped; credit notes go to the corrections (sections 2 and 4, sign `-`, with the month or quarter of the invoice they credit); the rows of the same line are added up and `source_documents` lists the invoices. `generation_report` keeps the period, the documents and rows read, the lines made, the skipped rows (`unclassified`, `zero_amount`) and the warnings (`net_mass_missing`, `goods_without_cn8`, `services_without_service_code`).
  - Known gaps of this half were closed by T1-231, see the entry above.
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and authenticated requests of the 10 routes) was done.
- eBill hub 1/3 (T1-225, `pago-pa-ebill-hub`, 14 routes of 43, module `pagopa_ebill`: `GET|POST fiscal/ebill/billers`, `GET|PUT|DELETE fiscal/ebill/billers/{id}`, `POST fiscal/ebill/billers/{id}/test-connection`, `GET fiscal/ebill/dictionary`, `GET fiscal/ebill/recipients`, `GET fiscal/ebill/recipients/by-customer/{customerId}`, `POST fiscal/ebill/recipients/lookup`, `GET fiscal/ebill/transmissions`, `GET fiscal/ebill/transmissions/by-invoice/{invoiceId}`, `POST fiscal/ebill/transmissions/dispatch`, `POST fiscal/ebill/transmissions/sync`)
- Esterometro 1/2 (T1-228, `esterometro`, 10 routes of 19, module `esterometro`: `POST esterometro/classify-preview`, `GET esterometro/dashboard`, `GET|POST esterometro/rules`, `PUT|DELETE esterometro/rules/{id}`, `GET|POST esterometro/self-invoices`, `POST esterometro/self-invoices/batch-send`, `POST esterometro/self-invoices/from-passive/{passiveInvoiceId}`): no digital signature is applied to the file (`signature_format` is stored only, `signed_storage_path` stays empty); a passive invoice has no `has_customs_import_bill` or `is_goods`, so the classification of a supplier invoice never reports a customs bill; the SDI progressive and file name are allocated from the shared SDI sequence at each dispatch; the neutral journal is skipped when no accounting period is open; the other 9 routes were built by T1-229 (below).
- Esterometro 2/2 (T1-229, `esterometro`, the last 9 routes of 19: self-invoice show, update, validate, reconcile-vat, send-sdi, sdi-notification, xml and the settings): the statuses that allow an edit, a validation, a posting or a receipt, and are an interpretation because the spec does not list them (receipts follow the Laravel reference: RC and DT deliver, NS rejects, the others are only recorded); a type or a country cannot change once the VAT registers were posted; the dispatch to SDI is still not signed; the numbering of a year is serialized by the lock of the company row, so a concurrent request waits instead of reading the same number (the filtered unique index is the backstop and turns a race into a conflict).
  - New tables `ebill_biller_profiles` (secrets `client_secret`, `private_key_pem` and `webhook_secret` and the certificate are protected with `ISecretProtector` and never returned: the answer has `has_certificate`, `has_private_key`, `certificate_expires_at` read from the PEM, and `webhook_path`) and `ebill_recipient_subscriptions`; the table `ebill_transmissions` of Swiss eBill gets `biller_profile_id`, `fallback_method`, `fallback_executed_at`, `fallback_reference` and `viewed_at`, and a hub transmission is a Swiss eBill transmission with a biller profile (same lifecycle, trail and `invoices` summary). No new port: the networks are reached through `IEbillGateway` of Swiss eBill (provider of the profile; the sandbox simulator is the deterministic fake), the payload through `EbillPayloadBuilder` (an issuer built from the profile, never stored).
  - Behaviour decided by this port (the spec lists no rules): on `PUT` a field that is not sent keeps its value and a secret sent as `null` is erased; `biller_id` and `biller_name` are required on `POST`; a new profile gets a random webhook slug and, without `webhook_secret`, a generated secret. `DELETE` soft-deletes the profile and the subscriptions of its customers. `lookup` asks the network (account, then UID, then e-mail; for a customer, what is known of it in that order), keeps the answer as the subscription of the customer and writes it to the eBill directory of the customer (`ebill_status`, `ebill_recipient_id`), which the payload builder reads; a verified answer younger than `PagoPaEbillHub:LookupCacheHours` (24) is returned unless `force_refresh`; without a customer the answer is returned with a null `id` and not stored (the column `customer_id` is required). Participant statuses map to `active`, `pending_consent`, `blocked` and `not_subscribed`. `dispatch` needs an issued, non-pro-forma invoice and a valid Biller ID (Luhn); it sends through the network when the customer has an active subscription with an account, otherwise or with `force_fallback` it records the fallback channel of the profile (`fallback_method`, `fallback_reference` `FB-...`, event `fallback_triggered`); one active transmission per invoice (409 `already_transmitted`). `sync` reads the open transmissions (accepted, delivered, approved) from the gateway and applies the notifications through the lifecycle, answering `checked`, `updated` and `failed`. The hub status is derived (`HubTransmissionStatuses.Of`): `fallback_triggered` first, then `paid`, `rejected`, `approved_for_payment`, `viewed` / `delivered_to_ebanking`, `submitted`, and `queued` for the rest (draft, queued, failed, cancelled).
  - Known gaps (T1-227): the remaining 14 routes (debt position cancel, notice and App IO notification, the dictionary, flows, receipts, reconciliation and the two webhooks) are not built (the other 15 are the PagoPA 2/3 entry below); the fallback e-mail and postal letter are not produced (nothing is sent: the hub only records the channel, the reference and the event, and `fallback_delay_hours` is stored but not waited for); `viewed_at` is never set until the webhook of T1-227; the invoice summary (`ebill_status`) of Swiss eBill is updated by dispatch and sync; with no job queue one delivery attempt is made inside the request (a failure leaves the transmission `failed_technical` and shows as `queued`).
  - Translations in 5 locales for the messages and the new errors. The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and requests against the main routes; the eBill webhook was only checked on its unknown-address rejection) was done.
- Aruba e-invoicing 3/3 (T1-224, `aruba-einvoicing`, the last 14 routes of 44: `GET aruba/simulator/types`, `GET aruba/summary`, `POST aruba/sync`, `POST aruba/uploads/{kind}`, `POST aruba/uploads/{kind}/preflight` (module `invoicing`), `GET|PUT settings/aruba`, `GET settings/aruba/multicedenti`, `POST settings/aruba/multicedenti/report`, `POST settings/aruba/multicedenti/sync`, `GET settings/aruba/multicedenti/{id}`, `POST settings/aruba/test-connection`, `POST settings/aruba/webhook-secret/rotate` (module `system`) and the public `POST webhooks/aruba/{endpoint}`)
  - New tables `aruba_configurations` (one per company: environment, username, password, tokens and webhook secret encrypted with `ISecretProtector`, SHA-256 hash of the secret for lookup, sender VAT, `codice_destinatario` default `KRRH6B9`, auto sign, enabled, tier and limits, last sync and error), `aruba_multicedenti` and `aruba_webhook_logs`. Secrets are never returned; the webhook secret is shown once, when the configuration is created and when it is rotated.
  - Settings: writes, `test-connection`, `webhook-secret/rotate` and the multicedenti `sync` and `report` need an owner or administrator of the company. In `PUT` an absent `username`/`password` keeps the stored value, and `sender_vat_code` sent empty clears it. `test-connection` signs in through `IArubaGateway`; the multicedenti `report` answers 202 while the usage is pending.
  - Webhook: `POST api/v1/webhooks/aruba/{endpoint}` (`createInvoice`, `createNotification`, `updateInvoiceStatus`, `updateUsage`) is anonymous and rate limited (`ArubaWebhookPolicy`, 240 per minute); the secret comes from the header `X-Aruba-Webhook-Secret`, a Bearer token or `?token=`, and only its hash is looked up. A wrong secret, a disabled connection or another username gives 401, an unknown endpoint 404, bad fields 422. Every call is logged; a call applied before is acknowledged as `duplicate`. The route is versioned like the other webhooks (the spec has `/api/webhooks/aruba/{endpoint}`).
  - `aruba/sync` runs inline and answers 202 with the counts: it refreshes the issued invoices and notifications that are not final and copies the received invoices of the company (found by its VAT number or fiscal code, pages of 100, known ids skipped); it does not import them. `aruba/uploads/{kind}` (`signed`, `unsigned`) checks the file name, the size, the envelope, the XML and the sender VAT, then sends it and keeps an issued transmission (201); `preflight` and `dry_run` only check it (200). An unknown kind is 404.
  - Known gaps: the real Aruba HTTP client (OAuth, demo and production) is not built, so the credentials are stored but only the in-process Aruba is called; the tiers (60/10 000, 120/50 000 and 300/250 000 per hour and year are an assumption) and the hourly and annual limits are stored but not enforced; `queue` is accepted and ignored; no IP allow-list for the webhook; no audit-ledger event.
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` with the Aruba paths, authenticated requests of every new route including configuration, test connection, multicedenti, sync, upload, preflight and the webhook with its secret, duplicate and refusals) was done.
- PagoPA 2/3 (T1-226, `pago-pa-ebill-hub`, 15 routes of 43, module `pagopa_ebill`: `GET fiscal/ebill/transmissions/{id}`, `POST fiscal/ebill/transmissions/{id}/fallback`, `POST fiscal/ebill/transmissions/{id}/redispatch`, `GET|POST fiscal/pagopa/configs`, `GET|PUT|DELETE fiscal/pagopa/configs/{id}`, `POST fiscal/pagopa/configs/{id}/test-connection`, `GET|POST fiscal/pagopa/debt-positions`, `GET fiscal/pagopa/debt-positions/by-invoice/{invoiceId}`, `GET fiscal/pagopa/debt-positions/export`, `POST fiscal/pagopa/debt-positions/publish-batch`, `GET fiscal/pagopa/debt-positions/{id}`)
  - New tables `pagopa_intermediary_configs` (secrets `api_key`, `mtls_certificate_pem`, `mtls_private_key_pem`, `app_io_api_key` and `webhook_secret` protected with `ISecretProtector` and never returned: `has_credentials`, `has_app_io_key`, `webhook_path`), `pagopa_debt_positions`, `pagopa_installments` and `pagopa_iuv_sequences`. The services are reached through the new port `IPagoPaGateway` (`PublishAsync` to GPD, `NotifyAppIoAsync`, `TestConnectionAsync`), picked by `IPagoPaGatewayResolver` from the `provider` of the configuration: `sandbox` is a deterministic in-process fake (a debtor name with "reject" is refused by GPD, a fiscal code ending in `X` by the App IO; refused where `PagoPa:AllowSandbox` is off, default: everywhere but production) and `http` is `HttpPagoPaGateway` (REST, `Ocp-Apim-Subscription-Key`, no private addresses unless `PagoPa:AllowPrivateGatewayHosts`; the App IO is `PagoPa:AppIoBaseUrl`).
  - Behaviour decided by this port (the spec lists no rules): `station_id` is unique per creditor fiscal code; an aux digit 3 needs `segregation_code` (also on `PUT`, on the merged values); on `PUT` a field that is not sent keeps its value and a secret sent as `null` is erased; `DELETE` soft-deletes the configuration and keeps its positions. The IUV and the notice number come from the progressive number of the configuration (`pagopa_iuv_sequences`): aux digits 0 and 3 build `aux + code + 13 digit progressive + check (code and progressive modulo 93)`, aux digits 1 and 2 `aux + 17 digit progressive`. `POST debt-positions` creates a draft; with `invoice_id` the debtor, the amount (total minus what was paid), the due date and the reason (`Invoice <number>`) are read from the invoice and its customer unless sent, and the invoice has to be in EUR; `installments` (2 to 60, adding up to the amount) get their own notice numbers; the split rules (`splits`, else those of the configuration) must add up to the amount (percentages, fixed `amount_cents`, one rule may take the rest), each installment gets its proportional share (largest remainder), and without rules the payment goes to `default_iban`. `publish-batch` checks and prepares every position before it sends the first (a position without an IBAN, a configuration that is inactive or an id of another configuration stops the batch with 422); an invoice without a position under the configuration gets one; GPD accepting = `published` (`aca_external_id` holds the identifier GPD acknowledged), GPD refusing or unreachable = `pending_publish`, tried again by the next call; with `notify_app_io` the debtor is told once on the App IO (service and key of the configuration and a 16 character fiscal code needed; a refusal is logged and ignored). `export` is a semicolon separated CSV. `GET transmissions/{id}` is the hub's (a Swiss eBill transmission answers 404), `fallback` records the fallback channel (reason `requested`, idempotent, 409 once the debtor approved or paid) and `redispatch` sends a rejected, failed or cancelled transmission again as a new one through the same biller profile (409 otherwise).
  - Known gaps: the ACA services and the SOAP transport are stored (`aca_base_url`, `fdr_base_url`, `transport`) but not used, the mutual TLS certificate is stored and not presented by the HTTP gateway (the key goes in the subscription header), and the PDF of the notice and the `pagopa_iuv_counters` table of the spec are not built; with no job queue one publication attempt is made inside the request; the creation of a position does not check the invoice status (only that it exists, is in EUR and has something left to pay); the progressive numbers are not locked across concurrent requests (a collision is stopped by the unique index of `config_id` and `iuv`).
  - Translations in 5 locales for the messages and the new errors. The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run (EnsureCreated, DI validation, `/health/live`, `/openapi/v1.json` and authenticated requests of the 15 routes: config CRUD and test-connection, debt position store, list, show, export and a publish-batch refused for a missing IBAN, 404 on unknown transmissions) was done; the publish success path and the transmission fallback and redispatch success paths are covered by the HTTP tests only.
- PagoPA 3/3 (T1-227, `pago-pa-ebill-hub`, the last 14 routes of 43: `POST fiscal/pagopa/debt-positions/{id}/cancel`, `GET .../{id}/notice`, `POST .../{id}/notify-app-io`, `GET fiscal/pagopa/dictionary`, `GET fiscal/pagopa/fdr-flows`, `POST fiscal/pagopa/fdr-flows/import`, `GET fiscal/pagopa/fdr-flows/{id}`, `POST fiscal/pagopa/fdr-flows/{id}/reconcile`, `GET fiscal/pagopa/reconciliation/board`, `POST fiscal/pagopa/reconciliation/manual`, `GET|POST fiscal/pagopa/rt-receipts`, `POST webhooks/ebill-hub/{slug}`, `POST webhooks/pagopa/{slug}`)
  - New tables `pagopa_rt_receipts`, `pagopa_fdr_flows` and `pagopa_fdr_flow_items` (`EnsureCreated`, no migration). A receipt is stored once (IUV and CCP), applied to its debt position or installment and, when the position has an invoice, booked on it (invoice payment with method `pagopa` and ledger entry); an amount that does not fit, or a settled or cancelled position, is kept as `discrepancy`. A flow (FdR) is stored once and reconciled at import: lines are matched (`matched`, `amount_mismatch`, `revoked`, `unmatched`), a matched payment without receipt is collected from the flow, and the bank credit is the one chosen or the one carrying the IUR; a clean flow becomes `reconciled_ledger` and closes the credit, receipts and positions (`reconciled_fdr`). The webhooks are anonymous, rate limited and HMAC-SHA256 signed with the secret of the configuration or biller.
  - Known gaps: the payment notice is a text-only PDF rendered on request (no QR image, GS1-128 barcode or stored file, only the QR payload as text); no job queue (nothing expires overdue positions or polls flows from the node); reconciliation is not serialised by a row lock. Unit and HTTP tests are written but have not been run (CI only).
- Print designer templates and letterhead profiles (T1-219, `print-designer 1/2`, 13 of the 18 routes of the spec, module `print_designer`: `GET|POST print-templates`, `GET print-templates/binding-fields`, `GET print-templates/documents/lookup`, `GET|POST letterhead-profiles`, `PUT|DELETE letterhead-profiles/{id}`, `POST print-templates/validate`, `GET|PUT|DELETE print-templates/{id}`, `POST print-templates/{id}/duplicate`):
  - New tables `print_document_templates`, `print_document_template_versions`, `protected_regulatory_zones`, `template_data_binding_fields` and `tenant_letterhead_profiles`; there is no EF migration (the schema is created at deploy). The binding fields are seeded from the in-code catalog as global rows (`PrintBindingFieldSeeder`); templates, versions and zones are tenant rows or global (system) rows, which are read-only for tenants (403 `system_template_read_only`, duplicate to customise).
  - Every save writes a version snapshot with the element diff; the default template of a type is reset among the own-tenant rows only; a layout is checked against the schema, the binding whitelist, the expression parser and the Swiss QR-bill / Italian courtesy footer rules, and a violation answers 422 `layout_not_compliant` with the `violations` list. Deleting a letterhead profile clears it from the own templates; IBANs are normalised.
  - T1-220 added `preview`, `set-default`, the version routes and the render engine (next entry); the system templates were seeded by T1-220b.
  - The unit and HTTP tests are written but have not been run (CI only); a throwaway SQLite smoke run covered all 13 routes, `/health/live` and `/openapi/v1.json`.
- Expense management lines, workflow and payout files (T1-195, `expense-management 3/3`, 11 routes under `/api/v1/expense-management/reports/{id}`, module `expense_management`: `POST lines`, `PUT|DELETE lines/{lineId}`, `POST mileage-claims`, `DELETE mileage-claims/{claimId}`, `GET payouts/{payoutId}/file`, `POST per-diems`, `DELETE per-diems/{perDiemId}`, `POST reject|start-review|submit`):
  - New table `exm_mileage_claims` (journey, rate and amount behind a mileage line); a mileage claim adds an `exm_lines` row of the `mileage` category and `mileage` is part of the line payload now. Lines, claims and allowances are changed only on draft or rejected reports (409 otherwise) by the owner or a manager; every change recalculates the totals and writes the history. A line in another currency needs `exchange_rate` (422 otherwise); the VAT amount is derived from `vat_rate` when it is not sent. A line with `corporate_card_transaction_id` is paid with the card (not reimbursable) and the statement line is matched or freed again from the lines that point to it. `DELETE lines/{lineId}` answers the new `report_totals` in `meta`.
  - Workflow: `submit` (owner or manager, draft or rejected, needs a line or an allowance and no blocking violation), `start-review` and `reject` (managers, `reason` required). `export-payout` now writes its JSON payload to the receipt store and `GET payouts/{payoutId}/file` serves it to finance (404 when the payout has no file).
  - Fix of the T1-194 gaps: cancelling a report or deleting a draft report frees the card statement lines matched to it, and `mileage` is in the line payload.
  - Known gaps: the payout file is the JSON payload, not a pain.001 or payroll file; a line is converted with the exchange rate the client sends (no rate service); the approved amount sent to `reject` is ignored (the Laravel request validated it); concurrent changes of one report are not serialised by a row lock; the audit-ledger domain events of Laravel are not written.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite with the new table, DI validation, `/health/live`, OpenAPI with the 11 routes, 401 without a session) was done.
- Expense management reports and receipts (T1-194, `expense-management 2/3`, 11 routes under `/api/v1/expense-management`, module `expense_management`: `POST receipts/scan`, `GET receipts/{id}/file`, `GET|POST reports`, `GET|PUT|DELETE reports/{id}`, `POST reports/{id}/approve|cancel|confirm-reimbursement|export-payout`):
  - New table `exm_payouts` (soft delete, tenant scoped; payment of an approved report). Reports are numbered `ER-YYYY-NNNN` per year of the period start; members see and edit their own reports, managers (owner, admin, hr, accountant or `expense_management.manage`) see every one and open reports for an employee; approve is for managers, `export-payout` and `confirm-reimbursement` are finance (owner, admin, accountant or `expense_management.settle`). Only draft or rejected reports are edited and only drafts are deleted; the workflow follows `ExpenseReportStatuses` (approve needs submitted or under_review, cancel stops anything before posted, a payout posts an approved report, the reimbursement may skip the payout). Responses carry the lines, per-diem allowances, history and payouts of the report, the `abilities` of the caller and the policy violation counts.
  - Receipts: the scan stores the file once per company (SHA-256), reads the merchant, tax number, day, total, currency and VAT from the OCR text sent by the client or from a `.txt` file with a heuristic parser (`ExpenseReceiptParser`: Italian, Swiss, German and French labels), and names the lines that already use the same file; files are kept by the `IExpenseReceiptStore` of the projects module (jpg, png, webp, heic, pdf, txt up to 10 MB, type checked on the first bytes). Download is for managers, who stored the receipt and the owners of the reports that use it.
  - Known gaps: there is no OCR engine, so a scan of an image or a pdf without `ocr_text` returns no fields; `export-payout` records the payout (amounts, channel, `EXP-` message id, a JSON payload) but does not generate a pain.001 file or a payroll line; the lines and the mileage claims of a report (`reports/{id}/lines`, slice 3) are not editable yet, so the reports hold only the lines and allowances written by the other slices and `mileage` is not part of the line payload; submit and reject are in slice 3 as well, so a report reaches `submitted` only through them; cancelling a report does not release the card statement lines matched to it.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation, OpenAPI generation, authenticated list, create and receipt scan) was done.
- Expense management reference and card feeds (T1-193, `expense-management 1/3`, 11 routes under `/api/v1/expense-management`, module `expense_management`: `GET aci-rates|balance|card-accounts|card-transactions|lookups|policies|policy-violations`, `POST card-transactions/import`, `POST card-transactions/{id}/reconcile`, `POST mileage-claims/quote`, `POST per-diems/preview`):
- Document manager approvals and AI settings (T1-206, `documents 1/5`, 11 routes under `/api/v1/dms`, module `documents`: `GET|PUT ai-settings`, `GET approval-requests`, `GET approval-requests/{id}`, `POST approval-requests/{id}/approve|reject|cancel`, `GET|POST approval-templates`, `PUT|DELETE approval-templates/{id}`; the other 55 routes of the module are T1-207..T1-210):
  - New tables `dms_documents`, `dms_folders`, `dms_approval_templates`, `dms_approval_template_steps`, `dms_approval_requests`, `dms_approval_decisions`. The document and folder tables are only read here (they carry the visibility rules: owners and administrators see everything, other roles see the documents whose role list is empty or names their role, outside the folders (and sub-folders) their role is kept out of, and confidential documents only with the accountant, hr or hr_manager role). Without document routes yet, rows exist only when written by later slices or directly.
  - The AI settings reuse `tenant_ai_settings` and the audit ledger (`TENANT_AI_EXTERNAL_PROVIDERS_CHANGED`); only owners and administrators read or write them. Templates are written by owners and administrators only; the approver of a user step must be an active member, the role of a role step must have write access to the `documents` module (roles of `module-permissions` without `*`), a template with a pending request cannot change its steps or be deleted (409), and a deleted template keeps its finished requests (they keep `template_name`).
  - Decisions: only the approver of the current step decides, never the requester (403 `dms_not_approver`); a rejection needs a comment; the last approval completes the request; cancel is for the requester and for owners and administrators. The list leaves out the requests of documents the role cannot see; `decisions` is `null` in the list and a list in the single request.
  - Not ported: the bridge to the unified workflow engine (`workflow_instance_id` stays empty, no SLA or delegation of approvals), and the creation of a request (`POST documents/{id}/approval-requests`, T1-207). The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation in Development, OpenAPI with the 8 paths, authenticated requests) was done against a temporary SQLite database, which must be recreated to get the new tables.
- Document manager documents and the encrypted vault (T1-207, `documents 2/5`, 13 routes under `/api/v1/dms/documents`, module `documents`: `GET|POST documents`, `POST documents/capture`, `GET documents/duplicates`, `POST documents/import-attachment`, `GET|PUT|DELETE documents/{id}`, `POST documents/{id}/approval-requests`, `GET documents/{id}/audit-trail`, `POST documents/{id}/check-in`, `POST|DELETE documents/{id}/check-out`; the other 42 routes of the module are T1-208..T1-210):
  - New tables `dms_blobs` (the vault files), `dms_document_versions` and `dms_storage_settings` (the quota of a company). Files are stored by `IDmsVault` (`FileSystemDmsVault`, cross-platform): AES-256-GCM, one key per company derived with HKDF-SHA256 from a master key (`DocumentVault:MasterKey`, 32 bytes in base64; without it a random `vault.key` is created in `DocumentVault:Directory`, default `App_Data/dms-vault`; keep the master key outside the vault in production), the company is part of the authenticated data. There is no key rotation yet (`key_version` is always 1); the download route arrived with T1-208. Deleting a document soft-deletes its versions but keeps the encrypted files on disk (no purge job yet).
  - Uploads accept pdf, jpg, tif, png, gif, doc(x), xls(x), csv, txt, xml, zip, eml and msg up to 25 MB, checked against the first bytes of the file; a capture accepts jpg, png, webp and tif up to 20 MB and stores the corrections of the device (`capture_metadata`). A file with the same hash as the current file of a visible document is refused with 409 `dms_duplicate_document` unless `allow_duplicate` is sent. The quota is 5 GiB unless a `dms_storage_settings` row says otherwise (422 `dms_quota_exceeded` on `file`); the routes to read and change it are T1-210.
  - Only roles that see confidential documents (owners, administrators, accountant, hr, hr_manager) may send `is_confidential` (403 `dms_cannot_classify`). The check-out lock lasts 8 hours by default (5 minutes to a week); another user cannot take it until it expires (422), the holder and managers release it, a check-in with a file adds the next version (409 when the file is the current one, 422 under a legal hold). A delete is refused under a legal hold or before `retention_until` (422). The audit trail (ledger entries `DMS_DOCUMENT_*` of resource type `DmsDocument`) is for managers and the author. A request for approval uses the current version, needs an active template with steps, and only one can be pending per document (409).
  - `import-attachment` reads the attachments that exist as files in this port: RFQ attachments and portfolio effect scans (there is no generic attachments table). `capture` validates `tag_ids` but does not store them until tags exist (T1-210); `linkable_type`/`linkable_id` are stored since T1-208. The `tags` of a document are an empty list and `signature` and `snippet` stay empty. The `tag` and `linkable_*` list filters are not supported yet. The unit and HTTP tests are written but have not been run (CI only).
- Document manager versions, links, OCR and legal hold (T1-208, `documents 3/5`, 14 routes under `/api/v1/dms/documents/{id}`, module `documents`: `GET|POST versions`, `GET versions/compare?from=&to=`, `GET versions/{versionId}/download|preview`, `POST|GET ocr`, `POST|GET extractions`, `POST|DELETE legal-hold`, `GET|POST links`, `DELETE links/{linkId}`; the other 28 routes of the module are T1-209 and T1-210):
  - New tables `dms_document_links`, `dms_ocr_jobs` and `dms_extractions`; deleting a document removes its links, OCR jobs and extractions. `POST versions` is multipart like `check-in` (same file rules; 409 `dms_duplicate_document` for the current file, 422 under a legal hold or when another user holds the lock; managers may add a version while they hold the lock). `GET versions/compare` returns both versions, `same_content`, `same_name`, `same_type` and `size_delta` (422 without `from` and `to`, 404 for an unknown number).
  - `download` returns the decrypted file as an attachment; `preview` answers inline only for PDF files, pictures and plain text (422 `dms_preview_unavailable` otherwise) with `X-Content-Type-Options: nosniff` and `Content-Security-Policy: default-src 'none'; sandbox`. Both are written to the audit ledger (`DMS_VERSION_DOWNLOADED`, `DMS_VERSION_PREVIEWED`); a version whose vault file is gone answers 404 `dms_file_not_found`.
  - The legal hold (`POST` needs a `reason` up to 500 characters) is for owners and administrators; placing it again replaces the reason, releasing a document that is not held changes nothing. Links go through the registry of `IDmsLinkTarget` types (`document`, `contact`, `invoice`, `rfq`); the type and the record are checked (422 on `linkable_type` or `linkable_id`), a link is stored once, `GET links` names the records and `capture` stores its `linkable_type`/`linkable_id`.
  - Known gaps: the OCR runs inside the request (no queue) with `IDmsOcrEngine`; the built-in engine reads plain text, XML, e-mail files and the uncompressed text layer of PDF files, every other file (scans, pictures, office files, compressed PDF streams) gives a failed job (`no_ocr_engine`, `no_text_layer` or `file_missing`) until a scanning engine is registered. The extraction driver is local (`rules`: invoice number, date, total, currency, VAT number, IBAN); no external AI provider is called, so the `ExternalAiNotAllowedException` branch of the Laravel route does not exist, and `confirm`/`reject` of extractions arrive with T1-209. `restore` and `verify` of versions are T1-209. The link types are the ones of this port (the Laravel registry is not part of the spec); visibility of the linked record is not checked. The unit and HTTP tests are written but have not been run (CI only).
- Document manager dossiers, folders, extraction decisions and version checks (T1-209, `documents 4/5`, 14 routes under `/api/v1/dms`, module `documents`: `POST documents/{id}/versions/{versionId}/restore`, `GET documents/{id}/versions/{versionId}/verify`, `GET dossiers`, `GET|POST dossiers/{type}/{id}/documents`, `GET dossiers/{type}/{id}/summary`, `POST extractions/{id}/confirm|reject`, `GET|POST folders`, `PUT|DELETE folders/{id}`, `GET ocr-jobs/{id}`, `POST ocr-jobs/{id}/retry`; the other 14 routes of the module are T1-210):
  - `restore` reads the old file from the vault and stores it as the next version (source `restore`, `restored_from_version` set, 201); the history is kept. The current version is 409 `dms_version_is_current`; a legal hold and another user's lock are 422 like a new version; the quota applies. `verify` returns `recorded_sha256`, `current_sha256` and `is_intact`; a file that is gone or cannot be decrypted gives `current_sha256: null` and `is_intact: false` instead of an error.
  - A dossier is the set of documents linked to one record, so the types are the `IDmsLinkTarget` types (`GET dossiers` returns `type` and the translation key `label_key`, `dms.dossier_type.<type>`). An unknown type or record is 404 `dms_dossier_not_found`. The dossier list is a grid like the document list (`q`, `folder_id`, `document_type`, `source`, `confidential`, `date_from`, `date_to`) and shows only what the caller may see. `POST dossiers/{type}/{id}/documents` takes up to 20 files in the multipart field `files` (same file rules as an upload) and answers 201 with one result per file: `created` with the document, or `duplicate` (content already stored, unless `allow_duplicate`). All files are checked first, the storage quota is checked for the whole request, and a rejection other than a duplicate (classification 403, folder 422) stops the request and rolls it back. `summary` counts documents, confidential documents, the size of the current files, the latest filing and the documents by type, for the visible documents only.
  - `confirm` takes `fields` (names up to 100 characters, values up to 255, null allowed) and stores them as `confirmed_fields`; `reject` only marks the extraction; both record who decided and when, are written to the audit ledger (`DMS_EXTRACTION_CONFIRMED|REJECTED`) and are 422 `dms_extraction_not_pending` unless the extraction is still `proposed` (a failed one cannot be decided). The confirmed fields are kept on the extraction only; nothing is copied to the document metadata.
  - Folders: the list shows owners and administrators every folder and the other roles the folders their role is not kept out of, by name. Creating, renaming, moving and deleting folders (and the roles allowed in a folder) is for owners and administrators (403 otherwise). A name must be free among the siblings (case-insensitive, 422 `dms_folder_name_taken`), the parent must exist and may not be the folder itself or a folder below it (422 `dms_folder_parent_invalid`), and a folder that still holds folders or documents cannot be deleted (422 `dms_folder_not_empty`). `PUT` needs the name; `parent_id` and `access_roles` change only when they are sent.
  - `GET ocr-jobs/{id}` (`include_text=true|1` adds the text) and `POST ocr-jobs/{id}/retry` work on the job of any version; a retry runs the built-in engine again and counts as an attempt, and a job of a document the caller cannot see is 404 `dms_ocr_job_not_found`.
  - Known gaps: `tag_ids` of the dossier upload are read since T1-210; the folder changes are not written to the audit ledger (it records documents only); a dossier upload buffers its files in memory (at most 20 x 25 MB) like the other uploads. The unit and HTTP tests are written but have not been run (CI only).
- Document manager tags, retention, storage, search and preservation chain (T1-210, `documents 5/5`, 14 routes under `/api/v1/dms`, module `documents`: `GET preservation-chain`, `POST preservation-chain/anchor`, `GET preservation-chain/status|verify`, `GET|POST retention-policies`, `PUT|DELETE retention-policies/{id}`, `GET search`, `GET|PUT storage`, `GET|POST tags`, `DELETE tags/{id}`; with this slice the 66 routes of the module are complete):
  - New tables `dms_tags`, `dms_document_tag`, `dms_retention_policies` and `dms_preservation_chain_links`. A tag name is unique per company (case-insensitive, 422 `dms_tag_name_taken`); any role with write access to the module creates and deletes tags, and deleting a tag takes it off every document. `tag_ids` of `POST documents/capture` and of the dossier upload are now stored: each id must be a tag of the company (422 `dms_tag_invalid` on `tag_ids.N`), and the document views list the tags by name. `POST documents` and `PUT documents/{id}` have no tag field in the spec.
  - Retention policies: `name`, `document_type`, `retention_months` (1 to 1200), `action` (`archive` or `delete`) and `is_active`; written by owners and administrators only, read by every role with module access, and a deleted policy is taken off its documents. They are stored only: nothing applies them to `retention_until` or archives or deletes documents yet.
  - `storage` returns `quota_bytes` (5 GiB when none is set), `used_bytes` (current and past versions held in the vault), `available_bytes`, `used_percent` and `is_default_quota`; `PUT` (owners and administrators) needs `quota_bytes` to be sent, whole and not negative, and `null` goes back to the default. The shape of the response is a decision of this port (the spec only names `quota->usage()`).
  - `search` is the document grid (newest first, `per_page` 5 to 100) over what the caller may see: `q` looks in the title, file names, description and the OCR text and fills `snippet`; `linkable_type`/`linkable_id`, `document_type`, `folder_id`, `tags[]` (every name, case-insensitive), `date_from`, `date_to`, `source`, `confidential` narrow it. `source` accepts the sources of this port (`web`, `capture`, `attachment`, `restore`), not the Laravel list.
  - The preservation chain anchors the closed packages of the preservation modules (`IDmsPreservationPackageSource`; since T1-211 the `document-trust` archive registers `PreservationPackageSource`, which reports every package of the company that was closed and sealed, a disposed one included; `digital-preservation`, T1-214 and T1-215, adds its own). Each link holds `sequence`, `package_id`, `package_hash`, `previous_link_hash` (64 zeros for the first) and `link_hash` = SHA-256 of `sequence|package_id|package_hash|previous_link_hash`; `anchor` (owners and administrators) appends the packages that are not in the chain, oldest first, and returns the new links, so a second call returns none. `status` returns the length, the head, the packages waiting and `is_intact`; `verify` returns `valid`, `links_checked`, `broken_at_sequence` and `reason` (`sequence_gap`, `previous_hash_mismatch`, `link_hash_mismatch`, `package_changed`). Anchoring is written to the audit ledger (`DMS_PRESERVATION_ANCHORED`); the response shapes of `status` and `verify` are decisions of this port.
  - Known gaps: `signature_status` is accepted (`none`, `pending`, `complete`, `declined`) but no document carries signature data yet, so only `none` matches and `signature` of the views stays empty; the search is a substring match over the stored text, not a ranked full-text search; retention policies are not enforced; tag changes and the quota are not written to the audit ledger. The unit and HTTP tests are written but have not been run (CI only).
- Document trust preserved documents and disposal (T1-211, `document-trust 1/3`, 11 of the 31 routes of the spec, in spec order, under `/api/v1/document-trust`, module `document_trust`: `POST preservation`, `GET preservation`, `GET preservation-access-logs`, `GET preservation-items`, `GET preservation-disposal-candidates`, `GET|POST preservation-disposal-proposals`, `POST preservation-disposal-proposals/{id}/approve|execute|reject`, `GET preservation-disposals`; the split is 11/10/10 over T1-211..T1-213):
  - New tables `preservation_packages`, `preservation_items`, `preservation_package_holds`, `preservation_records`, `preservation_access_logs`, `preservation_disposal_proposals` and `preservation_disposals`. This slice only reads the packages, items and holds (the routes that create, close, export and verify packages and place holds are T1-212); `PreservationPackageSource` implements `IDmsPreservationPackageSource` for the preservation chain of the document manager, so a closed package (`package_hash` and `closed_at` set) is anchored by `POST dms/preservation-chain/anchor`; a disposed package stays in the chain.
  - `POST preservation` (write access) hands a document of the document manager to the archive: the document must be visible to the caller and have a current file; the file is read from the vault, hashed with SHA-256 and a record (`provider` `internal`, `status` `preserved`, `reference` `v<version>`) is kept. The same content again returns the same record (200); a new version gets a new one. The spec has no validation or body for this route: `document_id` (required) and `document_type` (only `dms_document`) are a decision of this port. `GET preservation?document_id=` (required) lists the records newest first as a grid.
  - `preservation-items` searches the preserved documents (`document_class`, `package_id`, `number`, `counterpart` and `vat_number` as case-insensitive contains, `date_from`, `date_to`, `sha256`, `per_page` 1 to 100) with the state of the package, and writes the search in the access log (action `search`, the filters and the total as details, the caller and the address). `preservation-access-logs` lists the log newest first, narrowed by `package_id` and `action`. The classes of document (`sales_invoice`, `purchase_invoice`, `journal_book`, `payslip`, `vat_register`, `dms_document`, `other`) are a decision of this port: the spec names `PreservationDocumentClass` without listing it.
  - Disposal: a closed package with `retention_until` is a candidate; it is eligible when the retention day has come, no legal hold is in force and no proposal for it is pending or approved; otherwise `blocked_reason` is `legal_hold`, `proposal_open` or `retention_running`, and the same reason is a 422 (`preservation_disposal_legal_hold`, `preservation_disposal_proposal_open`, `preservation_disposal_retention_running`, `preservation_disposal_not_closed`) when proposing or executing. The spec shows only the beginning of the candidate fields; the rest of the shape and `expiry_date` (the retention day, since the spec has no other source) are a decision of this port. Any role with write access proposes (201); only owners and administrators approve, reject and execute (403 `preservation_forbidden`), the person who proposed cannot approve it (403 `preservation_disposal_same_user`, a decision of this port; reject has no such limit) and a decided proposal answers 409 (`preservation_proposal_not_pending`, `preservation_proposal_not_approved`).
  - Executing an approved proposal assesses the package again, keeps a disposal record (manifest from the package or built from its items, its SHA-256 and the list of files with their hashes), removes the items, sets the package to `disposed`, marks the proposal `executed` and then destroys the files of the items in the vault (`storage_path`, the copy owned by the item). Every decision is written in the audit ledger (module `DOCUMENT_TRUST`).
  - Known gaps: the time stamps have no route yet (T1-213); retention is not derived from the settings of the module (`retention_years` per class, T1-213) but only from `retention_until`; the items keep their own vault copy (`storage_path`) instead of the `storage_disk` of the spec; the disposal list omits `manifest_json` (the hash and the files are shown); the access log recorded only the search of items until T1-212 (see below) and `POST preservation` supports no source other than the document manager (invoices, journal book and payslips are sealed by `preservation-seal`, T1-213). The unit and HTTP tests are written but have not been run (CI only); an API smoke check on a throwaway SQLite database covered the routes.
- Document trust preservation packages (T1-212, `document-trust 2/3`, 11 routes under `/api/v1/document-trust`, module `document_trust`: `GET|POST preservation-packages`, `GET|DELETE preservation-packages/{id}`, `POST preservation-packages/{id}/close`, `GET preservation-packages/{id}/export`, `POST preservation-packages/{id}/items`, `DELETE preservation-packages/{id}/items/{itemId}`, `POST|DELETE preservation-packages/{id}/legal-hold`, `POST preservation-packages/{id}/verify`). The spec lists 11 routes for `preservation-packages` (PROGRESS announced a 11/10/10 split), so the split is 11/11/9: T1-213 keeps the seals, the two settings and the signatures (9 routes).
  - New table `preservation_verifications` (an integrity check: `result` passed or failed, `trigger` manual or export, `manifest_ok`, `checked_items`, `failed_items`, `failures`). `preservation_packages.name` is now 200 characters (the spec max).
  - A package is opened empty (`document_class` from the classes of T1-211 and `name` required, `period_from`, `period_to` optional and in order; 201). Documents are added with `POST items` (`source_id` required, `document_date`, `document_number`, `counterpart_name`, `counterpart_vat_number` optional; 201): the current file of a document the caller may see in the document manager is hashed with SHA-256 and copied into the vault, so the package keeps its own copy (`storage_path`), the item takes the next sequence and the package totals follow. Only packages of the class `dms_document` take documents through this route (422 `preservation_source_unsupported`: the invoices, the journal book and the payslips are sealed by `preservation-seal`, T1-213), a document is in a package once (409 `preservation_item_duplicate`), and only an open package changes (409 `preservation_package_not_open`). Removing an item and deleting an open package (not under legal hold, 409 `preservation_package_held`) destroy the vault copies after the change is saved.
  - `close` writes the manifest (document class, name, period and every item with sequence, file name, MIME type, size, SHA-256, document fields and source), stores it with its SHA-256 as `package_hash`, sets `items_count`, `total_bytes`, `closed_at`, `closed_by` and starts the retention: a closed package keeps the years of the settings of its class (`retention_source` `settings`, see `preservation-settings`) or the default 10 years (`retention_source` `default`), counted from `period_to`, or from the day of the closing without a period (`retention_until`). An empty package is a 422 (`preservation_package_empty`), a package that is not open a 409. When the company saved a time stamp authority, the package hash is stamped (`timestamp_*`); see T1-213.
  - `verify` (write access) reads every item copy from the vault and compares it with its sealed SHA-256, and compares the manifest with `package_hash` and with the current items; the result (`passed` or `failed`, `manifest_ok`, `checked_items`, `failed_items` and `failures` with `sequence`, `file_name` and `reason` `manifest_mismatch`, `missing` or `hash_mismatch`) is kept and is the `last_verification` of the package; a failed check is a 200. Only a closed package is verified (409 `preservation_package_not_closed`). `export` runs the same check first (trigger `export`; a package that is not intact is a 409 `preservation_package_integrity`) and downloads a ZIP archive (`application/zip`) with `manifest.json`, `package.sha256` and `files/<sequence>-<file name>`; the archive format is a decision of this port, the spec has no body for the route.
  - `GET preservation-packages` is a grid (`document_class`, `status` open or closed, `per_page` 1 to 100) newest first, `GET preservation-packages/{id}` adds the items and both write the access log (actions `list` and `view`, with the filters or the item count as details); `export` and `verify` are written too (actions `export` and `verify`). Every view carries `last_verification`, `disposed_at` (from the disposal record) and `on_legal_hold`. The spec shows the item, the verification and the package resources for `show`: the port answers the package with an `items` array.
  - Legal hold (owners and administrators only, a decision of this port: the spec has no role rule): `POST legal-hold` needs a `reason` of at most 500 characters and answers 201 with the hold; a package that is already held is a 409 (`preservation_hold_active`), a disposed one a 409 (`preservation_package_disposed`); `DELETE legal-hold` releases every open hold and answers `released` true, or false when the package was not held (the spec returns the result of the service as is). A hold blocks the disposal proposals of T1-211. Closing, verifying, adding and removing items are open to every role with write access (the spec names no stricter rule). Every change is written in the audit ledger (module `DOCUMENT_TRUST`: package created, deleted, closed, verified, item added, item removed, legal hold placed and released).
  - Known gaps: the packages of sales and purchase invoices and of VAT registers get no items (only the journal book and the payslips have a seal, T1-213), the export archive is not signed. The unit and HTTP tests are written but have not been run (CI only); an API smoke check on a throwaway SQLite database covered the routes.
- Document trust, seals, settings and signatures (T1-213, `document-trust 3/3`, the last 9 routes of the 31 under `/api/v1/document-trust`: `POST preservation-seal/journal-book|payslips`, `GET|PUT preservation-settings`, `GET|PUT settings`, `GET|POST signatures`, `POST signatures/{id}/verify`). Tables `preservation_settings`, `document_signing_settings` and `document_signatures`; the module is complete (31 routes).
  - `preservation-settings` (module `document_trust`; `PUT` for owners and administrators with write access, a decision of this port): `retention_years` is a map class (`sales_invoice`, `purchase_invoice`, `journal_book`, `payslip`, `vat_register`, `dms_document`, `other`) to 1..100 years, an unknown class is a 422 `retention_years.<class>`; the field replaces the whole map (null clears it) and a package closed afterwards takes the years of its class (`retention_source` `settings`) or 10 (`default`); `confirmed_by_accountant` records who and when, `notes` (1000) and `timestamp` (`tsa_url` public https address, `tsa_username`, `tsa_password`, `tsa_provider_name`, `tsa_declared_qualified`). A field that is absent stays as it is. The credentials are stored protected (`ISecretProtector`) and never returned (`has_username`, `has_password`). `GET` answers the effective years of every class, the configured ones and the default.
  - Time stamp: `close` (and a seal) asks the authority of the company for an RFC 3161 time stamp (SHA-256 of the package hash, `application/timestamp-query`, basic authentication when credentials are saved, no redirects, non-public addresses refused at connect time) and keeps the token in `timestamp_token`, with `timestamp_provider`, `timestamp_qualified` (what the company declared: the token is not validated against a trusted list) and `timestamped_at`. When the authority fails the package is still sealed, without time stamp, and a warning is logged (decision of this port).
  - `preservation-seal/journal-book` (modules `document_trust` and `ledger`) and `preservation-seal/payslips` (modules `document_trust` and `payroll`) keep the CSV of the journal book of `fiscal_year_id` (`from`, `to`) or the PDF of every payslip of `year`/`month` as items of a package of the class `journal_book` or `payslip` (hash, vault copy, source type `journal_book` or `payroll_payslip`). Without `package_id` a package is opened, filled and closed at once (`sealed` true); with `package_id` the files join that open package of the same class, which stays open (a 409 when it is closed or the file is in it already, a 422 `preservation_seal_class_mismatch` for another class). `folder_id` also files each file as a document of the document manager (source `preservation`). A month without payslips is a 422 `preservation_seal_nothing`. The spec has no body for the response: the port answers `package`, `items`, `document_ids` and `sealed`.
  - `settings` (module `integrations`): `driver` `local` (the hash of the content, the company and the document is protected with the keys of the platform, format `local-seal`) or `cades` (a detached CMS signature, SHA-256, format `cms-detached`, made with `certificate` and `private_key` as PEM and the optional `passphrase`). The certificate is checked against its key and must not have expired; certificate, key and passphrase are stored protected and never returned (`has_certificate`, `certificate_expires_at`, `certificate_expired`); the local driver forgets the certificate (decision of this port).
  - `signatures`: `POST` signs the current file of a visible document of the document manager (`document_id`, optional `document_type` `dms_document`) with the driver of the company; `GET` lists the signatures of `document_id` (grid, newest first); `POST {id}/verify` checks the signature and whether the current file is the signed one (`valid`, `signature_valid`, `content_matches`, hashes, `signer`), and is written in the audit ledger. Every change is audited (module `DOCUMENT_TRUST`).
  - Known gaps: the CMS signature has no ESS signing-certificate attribute or time stamp, so it is not a CAdES-B-B signature, and a check proves the certificate that signed, not that it is trusted (no chain validation); the time stamp token is not validated against a trusted list; the signatures cover documents of the document manager only. The unit and HTTP tests are written but have not been run (CI only); an API smoke check on a throwaway SQLite database covered the routes.
- Digital preservation batches (T1-214, `digital-preservation 1/2`, 12 of the 23 routes of the spec, in spec order, under `/api/v1/preservation`, module `digital_preservation`: `GET audit-logs`, `GET|POST batches`, `GET batches/{id}`, `POST batches/{id}/dispatch`, `GET batches/{id}/export-pdd`, `GET batches/{id}/gebuev-manifest`, `GET batches/{id}/integrity-audit-report`, `GET|POST batches/{id}/periodic-checks`, `POST batches/{id}/seal`, `POST batches/{id}/verify`). Tables `preservation_batches` and `preservation_periodic_checks`; the other 11 routes are delivered by T1-215 (below).
  - A batch reuses the preservation package of the document trust module for its files, manifest, vault copies, retention, time stamp, integrity check, ZIP export and access log, and adds the number (`PB-yyyy-nnnnn`), the regime (`it` or `ch`; the country of the company when omitted), the PDV (hash of the sealed manifest), the Merkle root of the file hashes, the PDA (SHA-256 of PDV, root and the PDA of the previous sealed batch, the chain) and the conservator reference and receipt. `POST batches` (`document_category` `dms_document`, `period_from`, `period_to`, optional `jurisdiction`) copies the active documents of the document manager created in the period that the caller may see into a new open package (draft batch); no documents is a 422 `preservation_batch_nothing`.
  - `seal` and `dispatch` (and `POST periodic-checks`) are for owners and administrators (a decision of this port, the spec says `manage`); a batch is sealed once (409 `preservation_batch_not_draft`) and handed to the conservator once (409 `preservation_batch_already_dispatched`), a draft cannot be dispatched, verified, exported, reported on or checked (409 `preservation_batch_not_sealed`). `verify` is a check that needs write access, as the package check of T1-212 (the spec says `view`); a failed check is a 200 with `result` `failed`. `periodic-checks` re-runs the integrity check (manifest, files, Merkle root) and keeps it (201, `passed` may be false). `export-pdd` is the ZIP of the package, named after the batch.
  - `gebuev-manifest` lists the documents, hashes, retention, time stamp and checks of a sealed Swiss batch (422 `preservation_batch_not_swiss` for the Italian regime, a decision of this port); `integrity-audit-report` compares the sealed hashes, the chain and the recorded checks without reading the files. Readings are written in the access log (`view`, `batch_manifest`, `batch_audit_report`); `audit-logs` is that log narrowed by `action` and `batch_id` (50 per page by default).
  - The conservator is the port `IPreservationConservator`; the default adapter is deterministic and local (`LOCAL-` reference and receipt), with no external call, whatever provider the configuration names (T1-215 stores the choice but ports no real provider). A refusal leaves the batch sealed (409 `preservation_conservator_failed`).
  - Known gaps: only documents of the document manager can fill a batch (other classes are a 422 `preservation_batch_category_unsupported`), no real conservator provider, no PDV/PDA XML packaging (the PDD is the ZIP of T1-212). The unit and HTTP tests are written but have not been run (CI only); an API smoke check on a throwaway SQLite database covered the 12 routes.
- Digital preservation configuration, dossiers and documents (T1-215, `digital-preservation 2/2`, the last 11 routes of the 23 of the spec under `/api/v1/preservation`, module `digital_preservation`: `GET|PUT configuration`, `POST configuration/test-connection`, `GET dashboard`, `GET|POST gebuev/dossiers`, `POST gebuev/dossiers/{id}/approve`, `GET items`, `GET items/{id}/export-pdd`, `GET items/{id}/merkle-proof`, `POST items/{id}/verify`). The module is complete. New tables `preservation_configurations` (one row per company) and `preservation_procedure_dossiers`; a "batch item" is a `preservation_items` row of the package of a batch (nothing is duplicated).
  - `configuration`: `jurisdiction` (`it`, `ch`, `both`), `provider` (`local`, `aruba`, `infocert`, `namirial`, `swisscom`), `auto_seal_frequency` (`manual`, `daily`, `weekly`, `monthly`), `default_retention_years` (10-50), `is_active`, officer name and tax code, `tsa_url` (public https only) and the `credentials` and `tsa_credentials` objects, which are protected (`ISecretProtector`) and never returned (`has_credentials`, `has_tsa_credentials`). A company that never saved it reads the defaults (`it`, `local`, `manual`, 10 years, inactive). On `PUT`, credentials left out or null are kept, an object replaces them and an empty object clears them. `PUT` is for owners and administrators (a decision of this port; the spec has no policy), every change is audited without secrets. `test-connection` asks the port (`IPreservationConservator.TestConnectionAsync`) and answers `{ok, message, provider}`: `ok` is false for a conservator that fails or is not supported (only `local` answers true).
  - `gebuev/dossiers` are versioned drafts (`version` is the next of the company, `content_sha256` hashes the texts and `valid_from`); `approve` (owners and administrators, the spec says `manage`) puts a draft in force and supersedes the one in force (409 `preservation_dossier_not_draft` otherwise).
  - `items` lists the documents of the batches (`batch_id`, `search` in file name, number and counterpart, 25 per page, the search is written in the access log). `merkle-proof` returns the leaf index, the sibling hashes with their side and `valid` (the sealed hash folds into the sealed root); `verify` re-reads the file from the vault and re-folds the proof (a failed check is a 200 with `result` `failed`, needs write access like the batch check); `export-pdd` is a ZIP of `item.json` (with the proof), `item.sha256` and the file, after the file was read back (409 `preservation_package_integrity`). The three need a sealed batch (409 `preservation_batch_not_sealed`); a document that is not kept in a batch is a 404 `preservation_item_not_found`. `dashboard` counts batches by state, documents, bytes, periodic checks, the configuration and the dossier in force.
  - Known gaps: `auto_seal_frequency` and `default_retention_years` are stored but nothing seals on a schedule and batches still take the retention of the package rules; no real conservator provider (`aruba`, `infocert`, `namirial` and `swisscom` are accepted as a choice, the connection test says not ok and dispatch still uses the local adapter); the credentials are stored but no adapter reads them. The list of dossiers is not paged. The unit and HTTP tests are written but have not been run (CI only); an API smoke check on a throwaway SQLite database covered the 11 routes.
- Payroll frontier cross-border workers (T1-196, `payroll 1/8`, 15 routes under `/api/v1`, module `payroll`: frontier profile, border municipalities, municipal compensation and CSV export, Art. 165 simulation and statement, telework dashboard, attendance attestation and salary certificate with PDFs, payslip breakdown). Uses the statutory frontier rules without legal-parameter overrides, tabular PDFs, new `payroll_*` tables; telework notices and attendance import arrive with T1-197. Tests written, not run (CI only).
- Payroll frontier telework and employee payroll data (T1-197, `payroll 2/8`, 15 routes: `GET /api/v1/frontier-workers/{employeeId}/tax-statement-art165/pdf`, `GET|PUT .../telework-logs`, `POST .../telework-logs/import-attendance`, `POST .../telework-notices`, `POST .../telework-requests/validate`, `GET|POST /api/v1/payroll/absences`, `PUT|DELETE .../absences/{id}`, `GET|POST .../children`, `PUT|DELETE .../children/{id}`, `GET .../annual-parameters`, `PUT .../annual-parameters/{country}/{year}`). New tables `payroll_absences`, `payroll_employee_children`, `payroll_annual_parameters` and `payroll_frontier_notices`. Tests written, not run (CI only).
  - A telework notice is recorded in `payroll_frontier_notices` for a worker at the warning level or above; no e-mail or in-app notification is sent yet. The import of attendance reads the daily time records of the user of the employee and the remote work days of human resources (days typed in by a user are never overwritten; 6 hours or more is a day, 3 hours a half day, less a quarter).
  - The names of the children are stored as plain text (the previous implementation encrypted them). No annual parameter is shipped: the company enters its own figures, and a company row does not replace a shared row in the list. The child allowance overview (`GET payroll/children/allowances`) moves with the family allowance rates to T1-198.
- Payroll collective agreements, compliance and construction (T1-198, `payroll 3/8`, 15 routes under `/api/v1/payroll`: `GET children/allowances`, `GET|POST collective-agreements`, `GET|PUT|DELETE collective-agreements/{id}`, `POST collective-agreements/{id}/levels`, `PUT|DELETE collective-agreements/{id}/levels/{levelId}`, `GET compliance/permit-alerts`, `POST compliance/salary-declaration/validate`, `GET compliance/salary-declaration/xml`, `PUT construction/calendar`, `GET construction/hours`, `GET construction/joint-commission-report`). New tables `payroll_collective_agreements`, `payroll_collective_agreement_levels`, `payroll_family_allowance_rates`, `payroll_construction_parameters`, `payroll_work_calendars`. Tests written, not run (CI only).
  - Known gaps: the salary declaration XML and its check follow an own layout (employees with months, gross salary and withholding tax basis from the final runs), they are not the certified Swissdec schema and no XSD validation runs. The child allowance overview prices the children with `payroll_family_allowance_rates` (canton of work from the payroll profile), but no rate is shipped and the routes writing rates and the construction parameters arrive with T1-199 (without parameters the hours balance uses 2112 annual hours and an accounting year from January). The hourly wage lives in `payroll_employee_profiles.hourly_wage` and the employee profile routes arrive with T1-199. The hours balance counts the clock-in records of the user of the employee; absences and holidays are not credited. Shared agreements (no company) are read only and are not seeded.
- Payroll employee profiles, exports, family allowance rates and construction parameters (T1-199, `payroll 4/8`, 15 routes under `/api/v1/payroll`: `POST construction/parameters`, `GET employee-profiles`, `GET|PUT employee-profiles/{employeeId}`, `GET exports/cu|f24|frontier-exchange|joint-commission-report|salary-declaration|uniemens|withholding-statement`, `GET|POST family-allowance-rates`, `PUT|DELETE family-allowance-rates/{id}`). `payroll_employee_profiles` gets the columns of the previous implementation (address, IBAN, pay type, contract, insurance rates, tax data). Tests written, not run (CI only).
  - Known gaps: the IBAN and the social security number of the profile are stored as plain text (the previous implementation encrypted them) and the profile is not yet read by the payroll calculation. `GET employee-profiles/{employeeId}` answers 404 when the employee has no profile; `PUT` creates it. The exports are built from the payslips of the final runs (gross salary, withholding tax basis, withholding tax line `9050` and the mandatory contributions): `cu`, `f24` and `uniemens` return the data as JSON (the F24 has a single line, code 1001, for the withholding tax), `frontier-exchange`, `joint-commission-report` and `withholding-statement` are CSV files with own column names, `salary-declaration` is the own-layout XML of T1-198; none of them is a certified Swissdec, INPS or Agenzia delle Entrate layout and no INPS contribution or IRPEF is computed. The statement of a canton keeps the employees whose payroll profile has that canton of work. Shared family allowance rates (no company) are read only and none is shipped; the construction parameters are saved for the company and the hours balance picks the latest valid from the end of the accounting year.
- Payroll workforce data (T1-200, `payroll 5/8`, 12 routes under `/api/v1/payroll`: `GET frontier-workers`, `PUT frontier-workers/{employeeId}/nights`, `POST hiring-simulations`, `GET|POST inputs`, `PUT|DELETE inputs/{id}`, `GET legal-parameters`, `PUT legal-parameters/{topic}/{year}`, `GET payslips`, `GET payslips/{id}`, `GET payslips/{id}/pdf`). New table `payroll_legal_parameters`; `payroll_payslips`, `payroll_payslip_lines` and `payroll_runs` get the columns of the payslip resource. Tests written, not run (CI only).
  - Known gaps: the payslip routes are open to everyone with the "payroll" module (the legacy limited an employee to the own payslips and wrote a sensitive access audit row on every read and PDF); the new payslip columns stay at their defaults until the run routes (calculate, finalize) arrive, so a payslip shows the employee name of the employee record and zero bases. The hiring simulation is an estimate with the default Swiss rates (5.3 % AHV, 1.1 % ALV up to 148,200, BVG from the age credit shared 50/50, withholding tax as a flat rate on the gross); it ignores the legal parameters saved by the company and the canton tariffs. The legal parameter topics are a fixed list and their figures are not read by the calculation yet; no shared rows are shipped. The overview lists the workers whose payroll profile has the residence country IT with the effective regime of T1-196 and the gross salary of the final runs. A new input for the same employee, wage type and month changes the existing one instead of answering 422; inputs are the `hr_payroll_time_inputs` rows (year and month default to the current month).
- Payroll runs and reports (T1-201, `payroll 6/8`, 14 routes under `/api/v1/payroll`: `GET reports/labour-cost`, `GET reports/year-end`, `GET runs`, `POST runs/calculate|preview|simulate`, `GET runs/{id}`, `POST runs/{id}/approve`, `GET runs/{id}/cost-allocation`, `POST runs/{id}/deliver-payslips`, `POST runs/{id}/finalize`, `GET runs/{id}/labour-book`, `POST runs/{id}/payment-batches`, `POST runs/{id}/reopen`). `payroll_runs` gets country, payment date and the approval, closing and reopening stamps; new table `payroll_run_events`. Tests written, not run (CI only).
  - Known gaps: the calculation (`PayrollMonthCalculator`) is a first estimate, not the previous engine: base salary of the employee (or the hourly wage of the profile with the holiday compensation), the inputs of the month, AHV, ALV, accident, daily sickness, pension fund and the withholding tax rate of the profile, with the default rates of `SwissPayrollSettings` (the saved company settings, the legal parameters, the canton tariffs, child allowances, absences, the frontier regimes and the date of birth are not read). The year and month of `calculate` are optional body fields (default the current month) because the legacy request only carried the payment date. A run is Draft, Calculated, Approved or Final; `calculate` replaces the payslips of a run that is not approved yet; `reopen` goes back to Calculated and clears the approval and the closing. `preview` answers one simulated payslip, `simulate` a list. The reports and the exports read the Final runs only; `labour-cost` groups the "site" by the work canton of the payroll profile (the employee has no site). `deliver-payslips` only records the delivery on the trail (the status `recorded` or `no_email`): no e-mail is sent. `payment-batches` creates draft `swiss_qr_pain001` batches (format pain.001, version 09) with the IBAN of the payroll profile or of the employee; employees without an IBAN or with a zero payout are skipped, and the first allocation that matches an employee pays it. The role checks of the legacy policies (calculate, approve, finalize, reopen, export) are not ported: the module access level (read or write) decides, and the actor of a step is the current user (name = e-mail).
- Payroll certificates, settings and short-time work (T1-202, `payroll 7/8`, 15 routes under `/api/v1/payroll`: `GET salary-certificates`, `POST salary-certificates/generate`, `GET salary-certificates/{id}` and `/pdf`, `GET|PUT settings/italian`, `GET|PUT settings/swiss`, `POST setup`, `GET|POST short-time/cases`, `POST short-time/cases/{id}/claims`, `GET short-time/claims/{id}`, `POST short-time/claims/{id}/apply`, `GET short-time/claims/{id}/export`). New tables `payroll_salary_certificates`, `payroll_swiss_settings`, `payroll_italian_settings`, `payroll_short_time_cases`, `payroll_short_time_claims`, `payroll_short_time_claim_lines`. Tests written, not run (CI only); the 15 routes were checked with an authenticated smoke run on a temporary SQLite database (`EnsureCreated`, DI validation, `/health/live`, OpenAPI).
- Italian payroll settings, periods and payslips (T1-204, `italian-payroll 1/2`, 8 of the 16 routes under `/api/v1/italian-payroll`: `PUT causal-mappings`, `PUT gl-accounts`, `GET my-payslips`, `POST my-payslips/{distributionId}/open`, `GET|POST periods`, `GET periods/{id}`, `POST periods/{id}/accounting-import`; T1-205 takes the other 8). New tables `ipp_causal_mappings`, `ipp_gl_account_settings`, `ipp_payroll_periods`, `ipp_accounting_imports`, `ipp_documents`, `ipp_payslip_distributions`, `ipp_download_audits` (names and columns of the Laravel schema). Known gaps: the enums are the Laravel ones (formats `zucchetti`, `teamsystem`, `inaz`, `gis`, `generic_csv`; 14 causal codes; 8 ledger roles; period statuses `attendance_open` to `paid`). `PUT causal-mappings` and `PUT gl-accounts` upsert the rows sent and answer every row saved (by causal code or by role); `gl-accounts` also refuses an account that is not in the chart of accounts (422, not in the Laravel rules). Opening a month that exists answers 200 with the existing period instead of 201. `accounting-import` is refused (422 `net_payable`) when the gross wages differ from the net payable plus the employee INPS, IRPEF and surtaxes; it posts one balanced entry on the last day of the month (source `italian_payroll_period`, so the fiscal period must exist and be open): debit gross wages, employer INPS (plus INAIL) and TFR accrual, credit net payable, INPS (employee, employer and INAIL), IRPEF, surtaxes and TFR fund; a role with an amount and no ledger account answers 422 `gl_accounts`, all-zero figures are stored without an entry, a second import of the month answers 409, `company_id` is accepted and ignored and `tfr_fondo_tesoreria_or_previdenza` is stored but not posted. `employee_nets` sets the net salary of the distribution of each employee (creating a distribution without documents when there is none). `my-payslips` needs an employee record linked to the user (else 403) and lists the distributions with a payslip or a certification; `open` answers the PDF read from the encrypted document vault (`IDmsVault`), writes a download audit and stamps the first view, and `biometric_confirmed` is only recorded (a missing file or kind answers 404). The distributions and documents are filled by the cedolini import of T1-205. Tests written, not run (CI only); the routes were checked with an authenticated smoke run on a temporary SQLite database (`EnsureCreated`, DI validation, `/health/live`, OpenAPI), the `open` route only for its error branches.
- Italian payroll workflow (T1-205, `italian-payroll 2/2`, the other 8 routes under `/api/v1/italian-payroll`: `POST periods/{id}/validate`, `POST periods/{id}/export`, `POST periods/{id}/cedolini`, `GET periods/{id}/download-audit`, `GET periods/{id}/f24`, `POST periods/{id}/mark-paid`, `POST periods/{id}/sepa`, `GET tfr-ledger`; the module is complete with 16 routes). No new tables: the routes use the `ipp_*` tables of T1-204. Known gaps: the month moves `attendance_open` -> `validated` -> `exported_to_cdl` -> `cedolini_imported` -> `paid`, and a route called in another state answers 409 (`italian_payroll_period_status_invalid`; the spec lists no 409). `validate` reads the employees of the legal entity of the period (the whole company when it has none) employed in the month: an employee without a tax code and a time entry that was started and never closed are errors, an employee with no linked user and one with no worked time and no approved leave are warnings; the report (snake_case JSON, with the fringe benefits sent, which are only totalled and kept in the report) is stored on the period and answered with status 200, and the month becomes `validated` only when there are no errors (the attendance is read from the daily time records of the HR module, not from the clock events, so the Laravel LUL rules are not ported). `export` answers a CSV file (`AZIENDA;MATRICOLA;COGNOME_NOME;DATA;CAUSALE;ORE`, one line per worked day with causal ORD and per weekday of approved vacation, sickness, accident or maternity leave) with the code of the saved causal mapping of the format, or the internal code when it is not mapped; the layout is the same for the five formats and the consultant formats of the previous system are not reproduced; the file is not stored, only its SHA-256 on the period, and a month already exported can be exported again. `cedolini` takes the multipart field `bundle_pdf` (PDF, up to 50 MB, at most 2000 pages), matches the pages to the employees by tax code or employee number (the HR payslip matcher, `PdfPig`), keeps one PDF per employee in the encrypted vault (`ipp_documents`, `ipp_payslip_distributions`) and so fills `my-payslips`; a second import replaces the payslip of the employees it matches and keeps the old files and rows, the pages that match nobody are answered in `unmatched`, and the month becomes `cedolini_imported` only when at least one employee matched (the cumulative CU is not imported). `download-audit` lists who opened the payslips of the month (not paged, latest first, `employee_id` filter, with the name of the employee). `f24` is calculated from the accounting figures of the month (404 `italian_payroll_accounting_not_found` before they are imported): IRPEF 1001, surtaxes as one line `3802/3848` because the figures carry one amount, INPS `DM10` (employee plus employer) and INAIL, lines of zero left out, due on the 16th of the following month; it is a summary, not an F24 form. `mark-paid` needs the month in `cedolini_imported` (or already `paid`, which is answered as it is) and the accounting figures (422 `period` otherwise; the Laravel route's accounting-import branch is not reproduced). `sepa` writes a pain.001.001.03 file (Italian scheme, euro) with one transfer for each distribution of the month with a net salary above zero, from the IBAN of the employee dossier (an employee without a valid IBAN stops the file with 422 `period`); it needs the month in `cedolini_imported` or `paid`, the BIC is validated but not written (the shared builder has no BIC field), and nothing is stored. `tfr-ledger` adds up, month by month of the year, the TFR accrued and the part paid to a fund from the accounting figures; with `foi_percent` it estimates the revaluation of the retained part up to 31 December (1.5 percent plus 75 percent of the index, never below 1.5, pro rata the months left, 17 percent substitute tax); the opening balance and the revaluation of previous years are not known to the system. Tests written, not run (CI only); the routes were checked with an authenticated smoke run on a temporary SQLite database (`EnsureCreated`, DI validation, `/health/live`, OpenAPI), including the whole month from validation to payment with a real PDF bundle.
- Payroll compliance, wage types and payslip portal (T1-203, `payroll 8/8`, 15 routes: `POST payroll/short-time/claims/{id}/submit` and `/reimbursement`, `GET payroll/swissdec/declaration|readiness|status`, `POST payroll/swissdec/transmissions`, `GET|POST payroll/wage-types`, `PUT|DELETE payroll/wage-types/{id}`, `GET|POST payroll/withholding-statements`, `GET payroll/withholding-tax-tariffs`, `POST payroll/withholding-tax-tariffs/import`, anonymous `POST portal/payslips/{token}`). New tables `payroll_wage_types`, `payroll_withholding_tax_tariffs`, `payroll_withholding_statements`, `payroll_swissdec_transmissions`, `payroll_payslip_links`. Known gaps: the payroll is not Swissdec certified, the transmission route only builds the declaration and records a receipt (`SD-<year>-<id>`, status `recorded`) and nothing is sent; the readiness checks cover final payslips, AHV numbers and the structure check of the own XML layout. The withholding tax statement of a closed period is a snapshot of the totals, the lines are rebuilt from the final payslips on every read; a closed statement cannot be reopened. The wage-type catalog table is new and separate from the legacy desktop one, the calculation does not read it yet (the codes are still the fixed Swiss ones); the tariff rows are stored but not used by the calculation (withholding tax stays a flat rate) and an import replaces the rows of the same canton and date of the company, up to 100 MiB read in memory. The saved Swiss settings are now used by `PayrollMonthCalculator` (the Italian settings are still not). The payslip link token is returned by `deliver-payslips` (no e-mail is sent) and the employee opens it with the birth date saved in the new profile field `birth_date`, which is the only proof; wrong, expired and locked links all answer 404. Short-time claims: apply stays possible after the submission, a submitted or reimbursed claim cannot be recalculated, and the reimbursement needs a submitted claim. Not ported: the own-employee restriction and the sensitive access audit of the Swissdec and statement routes. Tests written, not run (CI only); the 15 routes were checked with an authenticated smoke run on a temporary SQLite database (`EnsureCreated`, DI validation, `/health/live`, OpenAPI).
  - Known gaps: the legacy certificates were stored per employee from the old payslip tables; `generate` now adds up the lines of the Final runs of the year (replacing the certificates of the year; a year without a Final run generates 0 and keeps the existing ones) with the wage-type certificate boxes of `SwissWageTypeCatalog` (a line without a known box goes to box 7, boxes 5 to 7 count as "other", box 13 is the expenses, the contributions of boxes 9, 10 and 12 are read from the lines `9000`, `9010`, `9020`, `9040` and `9050`). The `month` filter of the list is only validated (a certificate covers a year) and the own-employee restriction and the sensitive access audit of the legacy routes are not ported. The PDF is a tabular PDF of the boxes. The saved Swiss and Italian settings are not read by the payroll calculation yet (`PayrollMonthCalculator` still uses the default rates). `GET settings/*` answers the defaults (`id` null, `is_generic` true) while the company has stored nothing; `PUT` is a partial update and creates the row. `POST setup` only creates the Swiss settings (the wage-type catalog and the family allowance rates come with the wage-type routes of T1-203 and the shared rates of T1-199). Short-time work: the legacy request had no period, so `claims` takes optional `year` and `month` (default the current month) and replaces the claim of that month until it is applied; the kinds of a case (`economic`, `weather`, `authority`, `other`) and the claim statuses (`calculated`, `applied`) are own values. The compensation is an estimate: 80 percent of the hourly wage (monthly salary of the employee plus the regular allowances, capped to 12 350 CHF, over the target hours) for the hours lost (target minus worked, absence and overtime hours), zero when `consented` is false or missing; the waiting period and the maximum hours of the authorities are not applied. `apply` writes one payroll input (wage type `2030`) per employee with a compensation, once; a payroll run that is already approved or closed is not recalculated by it. `reimbursement` and `submit` of the claims stay with T1-203, and the claim has no submission or payment columns yet. `export` is a CSV file with own columns.
  - New tables `exm_aci_vehicle_rates`, `exm_card_accounts`, `exm_card_transactions`, `exm_categories`, `exm_policies`, `exm_policy_rules`, `exm_reports`, `exm_lines`, `exm_per_diems`, `exm_audit_logs`, `exm_receipts` (soft delete; reports, lines and cards are tenant and company scoped; categories, policies and ACI rates are global rows seeded by `ExpenseManagementReferenceSeeder`). Fiscal rules live in `IExpenseFiscalStrategy` (Italian ACI-table and Swiss TCS strategies) and the policy evaluator; decimal sums and comparisons run in memory because SQLite cannot aggregate decimals.
  - Managers (owner, admin, hr, accountant or `expense_management.manage`) see cards and card transactions; import and reconcile are finance only (owner, admin, accountant or `expense_management.settle`). Reconcile actions are `match`, `unmatch`, `ignore` and `dispute`.
  - Known gaps: `ITravelExpenseSource` still has no real implementation (default `UnavailableTravelExpenseSource`): the travel module expects the app-v1 `expenses` entity (number, user, gross amount, status, reimbursable flag), which is not migrated, and `exm_lines` are expense report lines with different semantics, so the data model does not allow it. The audit-ledger domain events of Laravel are not written (only the card matched/unmatched rows of `exm_audit_logs`); reconcile does not lock the transaction row (the legacy took `lockForUpdate`); the seeded ACI and TCS rates are a sample, not the official yearly tables; the routes writing reports, lines, mileage claims, per diems, receipts and payouts arrive with T1-194 and T1-195, so those tables are read-only for now.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation in Development, OpenAPI generation, authenticated requests of the routes) was done.
- Travel expense settlement (T1-192, `travel-expense 3/3`, 11 routes under `/api/v1/travel/trips/{id}`, module `travel`: `PUT|DELETE mileage-claims/{itemId}`, `GET|PUT per-diem`, `POST reconcile|reject|reopen|submit|withdraw`, `GET reconciliation|report`):
  - New table `travel_per_diem_days` (soft delete, tenant and company scoped); `GET trips/{id}` now fills `per_diem_days`. `PUT per-diem` replaces the days of the trip: hours away per calendar day (first day from the departure time, last day to the return time), full or half day by the thresholds of the rate, rate of the latest year not after the day with the destination country over the generic row, domestic when the destination is the country of the jurisdiction, deductions for the meals and lodging provided (kept per day unless sent), tax-free threshold reduced with the same proportion. `GET per-diem` answers the days in `data` and the totals in `meta.totals` (Laravel sent `totals` next to `data`). Updating a draft trip clears its calculated days when the dates, times, destination country, jurisdiction or currency change, and deleting the trip removes them.
  - Submitting needs a draft without an overlap with another submitted, approved, completed or reconciled trip of the employee; reject needs an approver (never the own trip, except for the owner) and a reason; reconciling is finance only: it calculates the per-diem days when the trip has none and a rate exists, refuses while linked expenses are draft or submitted and freezes totals, advance paid, balance and direction on the trip. The live `reconciliation` and the `report` (plan against actual, with the frozen figures once reconciled) are visible to the employee and the managers.
  - Known gaps: the audit-ledger domain events of Laravel (`TRAVEL_TRIP_SUBMITTED`, ...) are not written; the status changes do not lock the row (the legacy took `lockForUpdate`), so two concurrent decisions on the same trip are not serialised; the old per-diem rows of a recalculation stay soft deleted (the legacy hard deleted them); the expenses of the reconciliation come through `ITravelExpenseSource`, which finds none until the expenses feature is migrated.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation in Development, OpenAPI generation, authenticated requests of the routes) was done.
- Shift planning assignments and self-service (T1-188, `shift-planning 1/2`, 10 routes under `/api/v1/shift-planning`: `POST assignments`, `PATCH assignments/{id}` (module `shift_planning`), `GET my/open-shifts`, `POST my/open-shifts/{id}/claim`, `GET my/shifts`, `GET my/shifts/{id}/eligible-peers`, `GET|POST my/swaps`, `POST my/swaps/{id}/respond`, `GET my/team-shifts` (module `shift_planning_self`)):
  - Shift planning is a separate module of Laravel (tables `roster_*`) next to the HR shift planning of T1-175 (`/api/v1/hr/shift-types`, `shifts/*`, tables `hr_*`). Both stay: the HR routes and entities are not touched and not duplicated; the roster reads the HR employees, employment contracts, positions, mandatory certifications and the leave of HR and of leave management. New tables `roster_shift_templates`, `roster_schedule_periods`, `roster_shift_assignments` and `roster_shift_swap_requests`; their routes are in T1-189 (below).
  - Known gaps: no employee notifications (shift assigned, swap requested/answered), no hand-over of a claimed or swapped shift to time tracking and payroll, and the HSE clearance of the Laravel adapter is not checked (only the mandatory certifications of human resources); the skills of an employee are only the position (there is no employee skill table); the Italian supplements are the defaults (night 25, Sunday 30, holiday 50 percent) and cannot be configured; the leave of human resources and of leave management are two books, so a request kept in both is counted twice (as findings, never as cost); concurrent claims are not serialised by a row lock (the last write wins); only the national public holidays of Switzerland and Italy count, not the cantonal ones.
  - An employee never sees the cost of a shift in the lists (`my/shifts`, `my/swaps`, `my/team-shifts`); `my/open-shifts` and the claim answer show the cost of the shift for the caller, as in Laravel. A caller without an employee record linked to the user gets 403 `roster_no_employee` on every `my` route.
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation in Development, OpenAPI generation, authenticated requests) was done.
- Shift planning periods, manager swaps and templates (T1-189, `shift-planning 2/2`, 10 routes under `/api/v1/shift-planning`, module `shift_planning`: `GET periods`, `POST periods/generate`, `POST periods/{id}/lock`, `GET periods/{id}/matrix`, `POST periods/{id}/publish`, `GET swaps`, `POST swaps/{id}/decision`, `GET|POST templates`, `PUT templates/{id}`):
  - `periods/generate` creates a draft week or month (company country as default jurisdiction, CH when it is neither CH nor IT) from a 5x2 or 6x6 pattern (`RosterRotationPlanner`, `employee_ids`, `shift_template_ids`, `open_slots` as template id to open shifts per day) or as a copy of `source_period_id` (shifts move by the same number of days). Every shift is saved before the next one is checked and keeps its findings, blocking ones included; the answer counts `created`, `open`, `blocking` and `warnings`. A period of the same location and line that overlaps the dates answers 422 `roster_period_overlap`, a month that does not start on the 1st 422 `roster_period_malformed`.
  - `periods/{id}/publish` checks every assigned shift again, stores the baseline findings, supplements and cost, and answers 422 `roster_compliance_violation` (findings located with `assignment_id`, `employee_id`, `shift_date`) without changing anything when one is blocking; only a draft can be published (422 `roster_period_not_draft`) and only a published roster can be locked (422 `roster_period_not_published`). `periods/{id}/matrix` returns the rows by employee (scheduled against contractual minutes, utilisation, cost) or by role (`group_by`), the open shifts, the coverage per template and day (`ok`, `low`, `critical`) and the totals.
  - `swaps` is the manager inbox (grid request, `status` filter): the shifts carry their cost and a swap waiting for the manager carries `compliance_impact` (each shift before and after the exchange, `can_approve`). `swaps/{id}/decision` approves (both employees are re-validated on the published roster with both shifts left out of their plan; a blocking finding answers 422 and the swap stays pending, a shift that changed hands answers 409 `roster_swap_changed_hands`, a deleted one 404) and exchanges the shifts with their new cost and findings, or rejects with a required `rejection_reason`; a swap that is not waiting for the manager answers 409 `roster_swap_not_awaiting_manager`.
  - `templates` are listed by start time and code (inactive ones too); the code is unique in the company (422 on `code`); `PUT` replaces the template, omitted options go back to their defaults.
  - Known gaps: as in T1-188, no notifications to the employees (roster published, swap decided) and no hand-over of the published roster or of an exchanged shift to time tracking and payroll; the rows by employee name the employee even without an active contract (contract minutes 0); publishing and the decision are not serialised by a row lock (the last write wins).
  - The unit and HTTP tests are written but have not been run (CI only); an API smoke run (EnsureCreated on SQLite, DI validation in Development, OpenAPI generation, authenticated requests) was done.
- Human resources payslips and self-service (T1-169, `human-resources 5/17`, 15 routes under `/api/v1/hcm` and `/api/v1/hr/me`):
  - Splitting uses PdfPig 0.1.16 (new dependency). It has only been tried on simple generated PDFs, not on exports of payroll software; scanned pages have no text and stay unmatched (no OCR), and it is not verified that resources shared between pages of a real export never carry over into another employee's file.
  - a page naming two employees is left unmatched; employee numbers are recognised when at least five characters with a letter; assigning a page takes `page` (not a client-chosen `file_path`) and extracts it from the kept source PDF.
  - Payslip batches, change requests and other people's documents need sensitive access; `view` and `download` are open to the employee without the module, and only their own access counts as proof of receipt.
  - A change request may only propose name, nationality, marital status, children, tax residency, domicile and bank data; the decision has to be sent; nobody is stopped from reviewing their own request.
  - The source PDF and the split files are stored unencrypted on the local disk and never purged; publishing sends no notification.
  - The new tests have not been run.
- Human resources digital dossier (T1-168, `human-resources 4/17`, 14 routes under `/api/v1/hcm`):
  - `hr_border_municipalities` has no seed: the official list has to be loaded, otherwise the 20 km flag is only set when sent explicitly.
  - No blind index is kept for AHV number, tax code or IBAN, so matching a payroll PDF decrypts every employee of the company.
  - Sensitive access comes from the owner or admin role, or the permissions `hcm.dossier.view_sensitive`, `hcm.dossier.manage`, `hcm.*`, `*`.
  - hidden salaries are null (not the mask), history snapshots are shown only with access to personal data and never hold medical or disciplinary notes, writing those notes needs sensitive access, an amendment carries over the values not sent, remote work is capped at one day per date and counted only for the current year, deletion answers 204.
  - The yearly remote work counter is not reset at the turn of the year.
  - The new tests have not been run.
- Human resources personnel file (T1-167, `human-resources 3/17`, 14 routes):
  - Files are stored unencrypted on the local disk (`HrDocumentStorage:Directory`); there is no antivirus scan, no retention purge job (`retention_until` is only recorded and validated) and deleting a record keeps its file.
  - The statutory period (contracts and payslips, ten years from the end of the year of issue) is a cautious default pending legal confirmation.
  - contact and permit removal answers 204, the content type is decided from extension and first bytes, a permit change is checked for date order only on the sent dates, and reads of contacts and permits are not access-logged.
  - The new tests have not been run.
- Human resources lifecycle and contracts (T1-166, `human-resources 2/17`, 14 routes):
  - Termination does not start an offboarding checklist (`start_offboarding` only selects the event type) and `offboarding_template_id` is always refused; approval workflows and employee cost events are not raised.
  - `collective_agreement_id` and `collective_agreement_level_id` are refused: the agreement tables exist only in the desktop database. Salary components do not feed any payroll run yet (PROGRESS.md T1-181b).
  - Stricter than the previous implementation: rehire needs a terminated employee, departed employees get no new contract, and promotion and transfer check that the referenced records exist.
  - The new tests have not been run.
- Human resources (T1-165, `human-resources 1/17`: employee master data and organisation structure, 15 routes; split of the other parts in PROGRESS.md):
  - Closed by T1-181b: payroll, time tracking, reports and the desktop client now use `hr_employees` with the contracts, salary components and payroll profiles; the legacy tables are copied and dropped by the desktop migration `ConsolidateEmployeeModels`. The copy was verified on SQLite only (the upgrade path is unverified on PostgreSQL: the generated SQL was inspected, never executed). The server has no migration for the 6 new `payroll_employee_profiles` columns (`department_name`, `work_schedule_code`, `time_recording_mode`, `legal_max_weekly_hours`, `work_days_per_week`, `time_recording_agreement_date`): existing server databases created with `EnsureCreated` do not receive them and need them added by hand. The desktop demo seeder already failed under the tenant interceptors on the chart of accounts of the second company (not changed here).
  - The employee answer omits `emergency_contacts`, `residence_permits` (separate routes, T1-167), `swiss_permit` (T1-168) and `equipment_assigned` (no asset assignment writes it).
  - No onboarding approval workflow is started, and no hiring cost, cost forecast, payroll forecast or accrual events are published: hiring only notifies the Academy missions.
  - `payroll-forecast` adds salaries of different currencies. Field-level masking policies (`hr.employee`) are not applied: access is limited to the module roles.
  - unknown references answer 422 instead of failing in the database, a probation period is confirmed only for working employees, a changed name updates `full_name`, and telephone and private e-mail are encrypted and never returned.
  - Unit and HTTP tests are written but not run (CI only); the routes were checked with smoke requests against a temporary SQLite database, which must be recreated to get the new tables.
- Quality inspection (T1-139 to T1-141, all 37 routes): the 8D routes of `/quality` share the reports of `/qmc/eight-d` and follow its rules, which differ from the previous implementation: a task needs its discipline to be reached, D2 needs "what" and "how many", D4 needs a five whys chain and an escape point (the root cause summary stands in), a failed verification returns to D5, every task must be completed before closure, and reaching D8 and verifying need the `quality_maintenance.approve` right (owners and administrators have it). Closing a major or critical NCR needs a root cause and a verified corrective action, so an 8D with several such NCRs closes only when each has its own. Automatic inspections are opened inside the transaction of the receipt or production booking; the goods receipt and final-output hooks are not covered by the smoke run; a production order completed with nothing received into stock opens no final inspection. A lot is released only when an inspection quarantined it; numbers are taken as last plus one, so concurrent triggers can conflict on the unique index; the sampling plans are reference values to verify against ISO 2859-1. NCRs: goods are moved to quarantine only when the lot and the bin are given; a rework needs a manufactured item with a released bill of materials, a return needs an NCR of a goods receipt inspection, and a write-off above the approval threshold waits for approval like any inventory adjustment; costs are summed without currency conversion. Certificates are plain-text PDFs; a given delivery note is recorded but the file is not attached to it.
- `manufacturing` part 1 of 9 (slice T1-119, 15 endpoints, module `manufacturing`): items, work centers and bills of materials under `/api/v1/manufacturing`; the
  route split of the other eight parts is in `docs/migration-specs/PROGRESS.md`. Gaps against the previous implementation:
  - Items accept no `product_id` (there is no server product table; it is copied from the linked stock item), and work centers accept no `working_calendar_id`
    until T1-123 adds the calendars.
  - No domain events are published (`BOMCreated`, `BOMRevised`, `WorkCenterCreated`).
  - The desktop (WPF) `Mfg*` entities are separate and unchanged.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get the new tables.
- `manufacturing` part 2 of 9 (slice T1-120, 15 endpoints): routings, work center calendar, capacity, hierarchy and deletion, item cost rollup,
  where-used and implosion. Gaps against the previous implementation:
  - Routing deletion does not check production versions (not migrated).
  - Operations reject `quality_plan_id`, `linked_quality_control_point_id` and `work_instruction_doc_id` until those records exist (quality T1-125).
  - No domain events are published (`ProductionRoutingDefined`, `WorkCenterUpdated`, `StandardCostChanged`).
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get the new tables.
- `manufacturing` part 3 of 9 (slice T1-121, 15 endpoints): production orders, component issues, operation confirmations, output
  receipts, GS1-128 label, transactions and cost report, on the inventory ledger and the general ledger. Gaps against the previous implementation:
  - `project_id` must be a project of the company (T1-160b) and `planned_order_id` does not exist until the MRP of T1-124.
  - A subcontracted operation cannot be confirmed by hand.
  - No domain events are published, and there is no order lock flag (`is_locked`).
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with an in-process smoke run
    on a temporary SQLite database. An existing development SQLite database must be recreated to get the new tables.
- `manufacturing` part 4 of 9 (slice T1-122, 15 endpoints): BOM drafts and revisions with engineering change, mass replacement, import, multi-level
  explosion, diff, co/by-products, cost allocation, EUR.1 origin test and engineering changes. New tables `mfg_bom_co_products` and
  `mfg_engineering_change_orders` (`EnsureCreated`, so an existing database must be recreated). Gaps against the previous implementation:
  - Engineering changes are not registered in the approval workflow engine (no `approval_workflow_id`); they are approved or rejected on their own
    endpoints by a manufacturing manager other than the requester. No domain events are published (`BomEcoSubmitted`, `EngineeringChangeImplemented`,
    `BomComponentReplaced`).
  - A change whose component value is sent as null keeps the current value (an operation link cannot be cleared through a change).
  - Production orders do not record component scrap per line, so costing settlement reports no material scrap variance per line.
  - Co-products and by-products of serial-tracked stock items cannot be received by costing postings or settlement (serial numbers are required).
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with an in-process smoke run on a temporary SQLite database.
- `manufacturing` part 5 of 9 (slice T1-123, 15 endpoints): working calendars with day preview, machines with telemetry ping, the accounts of the
  manufacturing postings and the production KPIs. Work centers gain `working_calendar_id`, routing operations `machine_center_id`; both drive the lead
  time. New tables `mfg_working_calendars`, `mfg_working_calendar_shifts`, `mfg_working_calendar_closures`, `mfg_machine_centers`, `mfg_oee_logs`
  and `mfg_accounting_settings` (an existing database must be recreated). Gaps against the previous implementation:
  - `inherit_holiday_calendar_id` is rejected (no HR holiday calendar table), and company holiday overrides are not applied to the computed
    Swiss and Italian holidays.
  - A telemetry ping with a period writes `mfg_oee_logs`; reading them (OEE) is T1-125, and the edge gateway machine state is T1-127.
  - The telemetry endpoint key is stored as a SHA-256 hash.
  - No domain or MES events are published (machine, shift calendar).
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with in-process smoke requests on a temporary database.
- `manufacturing` part 7 of 9 (slice T1-125, 15 endpoints): subcontracting (send, list, show, receive, cancel), manufacturing inspection plans, inspections
  and non-conformances under `/manufacturing/quality`, and OEE summary, time series and execution logs. New tables `mfg_subcontract_orders`,
  `mfg_subcontract_order_lines`, `mfg_quality_plans`, `mfg_quality_characteristics`, `mfg_quality_inspections`, `mfg_quality_non_conformances`.
  An order with quantity still at a subcontractor can no longer be completed or cancelled. Differences and gaps:
  - No domain events (`SubcontractOrderReceived`, `QualityInspectionCompleted`, `NonConformanceDetected`); these non-conformances are not linked to the QMS `quality` module.
  - Serialized components are moved to and from a subcontractor without their serial numbers.
  - Routing `quality_plan_id` and `linked_quality_control_point_id` are still not wired to the inspection plans.
  - OEE uses the working calendar of the work center only (no HR or company holiday overrides) and does not read the edge gateway states.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with in-process smoke requests on a temporary database.
- `manufacturing` part 8 of 9 (slice T1-126, 14 endpoints): the MES operator board under `/manufacturing/mes` (take-over, setup, run, suspension,
  declarations, lot consumption, close, traceability) and the job cards under `/manufacturing/shop-floor/executions`. New tables `mfg_mes_phases`,
  `mfg_mes_time_logs`, `mfg_mes_production_declarations`, `mfg_mes_material_consumptions`, `mfg_mes_command_receipts`, `mfg_shop_floor_executions`.
  Differences from the previous implementation: a job card cannot be started on an operation with an open MES phase; a partial backflush offsets only the quantity it needs
  from the registered lots. Gaps:
  - No HSE clearance check of the operator (the HSE module has no dispatch guard yet), no labour time log per job card, no MES events.
  - The production genealogy still lists operation confirmations, not job cards or machine data.
  - Unit and HTTP tests are written but have not been run with `dotnet test` (CI only); the HTTP scenarios were exercised by an in-process smoke run.
- `manufacturing` part 9 of 9 (slice T1-127, 12 endpoints): edge gateways (`GET|POST edge/gateways`), signed gateway calls
  (`POST edge/telemetry|gateway-messages`), signal mappings (`machine-signal-maps`) and the MES Core routes
  (`GET mes-sync/{resource}[/manifest]`, `POST mes-feedback/events`, `POST mes-events`). New tables `mfg_edge_gateways`,
  `mfg_machine_signal_maps`, `mfg_machine_state_events`, `mfg_machine_readings`, `mfg_mes_sync_entries`, `mfg_mes_inbox`,
  `mfg_mes_oee_snapshots`. The MES keys are configured in `Manufacturing:Mes:Keys:{kid}` (`Secret`, `Tenants`); the shifts in
  `Manufacturing:Mes` (`ShiftTimeZone`, `ShiftStartTime`, `ShiftHorizonDays`, `Breaks`). Differences from the previous implementation: the change feed is
  brought up to date when a resource is pulled (`updated_since` and tombstones refer to the detection time; nothing is pruned).
  Gaps:
  - No push of reference events to the MES Core; no planned maintenance holes in shifts; reason codes are the fixed suspension and
    defect reasons without classification or translated labels.
  - The MES snapshots and counts are stored but post no machine time to work in progress (`machine_time_source = mes` has no effect)
    and propose no quantities on the operator board; alarms are only acknowledged.
  - Edge states are stored but are not the machine state of the cockpit and OEE screens (only the last-seen time is updated).
  - Unit and HTTP tests are written but `dotnet test` has not been run (CI only); the two HTTP scenarios were run once in-process.
- EF Core migrations are not generated yet: use `Initialization=EnsureCreated` until the first migration is added.
- `manufacturing-costing` part 1 of 2 (slice T1-117, 13 endpoints, module `manufacturing_costing`): standard cost rollup versions and co-product rules under
  `/api/v1/manufacturing/costing`. New tables `standard_cost_rollup_versions`, `standard_cost_item_breakdowns`, `standard_cost_rollup_nodes`,
  `co_product_cost_allocation_rules` (`EnsureCreated`, so an existing database must be recreated). Order cost ledgers, settlement and reports are in T1-118.
  Limits and deviations:
  - `IProductionStructureSource` reads the manufacturing items, BOMs, co-products and routings; no standard-cost-changed event is published when a
    version is frozen.
  - Item code and name are stored on each item summary at calculation time; deletes answer 204; the currency of a version defaults to the accounting currency.
- `mrp-planning` (slice T1-128, 9 endpoints under `/api/v1/mrp`): runs, proposals, pegging, Gantt, levelling, block moves and firm/release/dismiss. It is kept
  apart from `manufacturing/mrp` (T1-124), but reads demand, stock and BOMs through the same code, so forecasts are demand too. New tables
  `mrp_run_executions`, `mrp_action_proposals`, `mrp_schedule_blocks`, `mrp_work_center_capacity_buckets`, `mrp_item_parameters`, `mrp_shutdown_periods`
  (`EnsureCreated`, so an existing database must be recreated). Limits and deviations:
  - `mrp_item_parameters` (lot rule, EOQ, scrap, supplier, supplier country, customs days) and `mrp_shutdown_periods` have no endpoint, and are not seeded.
  - Up to the last receipt released by the master production schedule, its receipts replace the sales order and forecast demand of the item, and only the safety
    stock is netted against them.
  - Alternative work centres are those of the work centre master data (no separate table); subcontracted operations take no capacity; maximum lot size does not split a proposal.
  - Open sales orders are those `confirmed` or `in_production`, as in T1-124; a BOM cycle fails the run, any other error saves no run; no run or release events.
  - Runs are synchronous with no lock against a concurrent run.
  - Unit and HTTP tests are written but have not been run (CI only).
- `master-production-schedule` (slice T1-129, 14 endpoints under `/api/v1/mps`): horizons, item schedules, demand import, matrix edits, rough-cut capacity and
  release to MRP. New tables `mps_planning_horizons`, `mps_item_schedules`, `mps_time_buckets`, `mps_override_logs`, `mps_rccp_loads`, `mps_lines`
  (`EnsureCreated`, so an existing database must be recreated). Limits and deviations:
  - The statistical forecast is `mfg_demand_forecasts` (the SKU forecasts of the `forecasting` module are separate and not used here), one date per row and without a warehouse.
  - Sales quotas are the sales targets; representative targets win over team targets and the currency is not converted.
  - No recalculated, released or frozen-override events; errors answer with `code` problem details.
  - Release is all or nothing over the chosen schedules; runs are synchronous with no lock against concurrent edits.
  - Unit and HTTP tests are written but have not been run (CI only).
- `manufacturing` part 6 of 9 (slice T1-124, 15 endpoints): `mrp/runs`, `mrp/runs/{id}`, `mrp/planned-orders` (`.../convert|reschedule|procurement-link`),
  `mrp/purchase-suggestions`, `mrp/shortages`, `mrp/forecasts` (`/{id}`), `cockpit`, `machines/stream` and `production-orders/{id}/genealogy`. New tables `mfg_mrp_runs`,
  `mfg_mrp_planned_orders`, `mfg_mrp_peggings`, `mfg_mrp_shortages`, `mfg_demand_forecasts` (`EnsureCreated`, so an existing database must be recreated).
  Limits and deviations:
  - The run is synchronous in one transaction with no lock against a concurrent run, loads its data in memory, and publishes no run-completed or forecast events.
  - Open purchase orders are those `sent`, `confirmed` or `partially_received`; purchase suggestions are only linked, Procurement does not convert them by itself.
  - Machine states derive from the machine status and last telemetry (`SETUP` is never reported) until the edge signals are ported (T1-127).
  - Cockpit strategy is MTO for orders with a sales order, MTS otherwise (orders carry no `production_strategy`, so `ATO` is always 0).
  - Genealogy lists operation confirmations instead of shop floor executions and has no machine or machine events (T1-127).
  - Unit and HTTP tests are written but have not been run (CI only).
- `manufacturing-costing` part 2 of 2 (slice T1-118, 11 endpoints): `orders`, `orders/{orderId}`, `.../entries`, `.../variances`, `.../ledger`,
  `.../settlement/preview`, `.../settle` and `reports/variance-analysis|wip-valuation|export`. New tables `production_order_cost_ledgers`,
  `production_cost_ledger_entries`, `production_cost_variance_breakdowns` (`EnsureCreated`, so an existing database must be recreated).
  Limits and deviations:
  - `IProductionOrderSource` is implemented over the manufacturing production orders (T1-122); the order close events are not published.
  - The automatic postings of material issues, operation confirmations and subcontract receipts into the cost ledger are
    not ported; settlement aligns the actual figures with the order.
  - The ledger stores the order number and item code/name at opening; exports use the built-in PDF writer (plain lines, not a table);
    the 8% excluded non-production rate and the statutory valuation rules are assumptions to confirm with the controller.
- `controlling` part 1 of 3 (slice T1-108, 15 endpoints, module `controlling`, write level for the mutating routes): `GET|POST /api/v1/controlling/cost-centers` (`view=tree` with `fiscal_year`, `from_month`, `to_month`),
  `GET|PUT|DELETE cost-centers/{id}`, `GET|POST jobs`, `GET|PUT|DELETE jobs/{id}`, `GET jobs/{id}/pnl`, `GET|POST analytical-ledger`, `GET /api/v1/analytics/financial-kpis` and `POST .../snapshots`. New tables
  `analytical_cost_centers`, `analytical_jobs`, `analytical_ledger_entries`, `bi_financial_snapshots`, `bi_sales_margin_facts` (`EnsureCreated`, so an existing database must be recreated). Left for T1-109 and T1-110:
  allocation rules and runs, margins, variance and budgets; the previous implementation (rebuild facts, verify integrity) are not ported. Deviations and limits:
  - Nothing writes `bi_sales_margin_facts` or posts invoices into the analytical ledger yet, so the computed cost of goods sold is zero and the ledger holds manual postings only.
  - A cost center move under its own descendant is refused (422 `controlling_cost_center_cycle`); the previous implementation did not check it. `responsible_user_id` and `sales_order_id` are not verified against other tables.
  - The computed snapshot converts documents with their stored exchange rate and adds the current bank balances without currency conversion; it loads the rows in memory.
  - Unit and HTTP tests are written but have not been run (CI only).
- `controlling` part 2 of 3 (slice T1-109, 13 endpoints): `GET|POST /api/v1/controlling/allocation-rules`, `PUT|DELETE allocation-rules/{id}`, `GET allocations`,
  `POST allocations/preview|execute`, `POST allocations/{runId}/reverse` and `GET /api/v1/analytics/margins/summary|explore|matrix|pareto|export`. New tables `cost_allocation_rules` and
  `cost_allocation_runs` (`EnsureCreated`, so an existing database must be recreated). Execute and reverse need the owner, administrator or accountant role or the grant
  `controlling.allocations.run`. Deviations and limits:
  - Nothing writes `bi_sales_margin_facts` yet: the margin reports answer on whatever rows the table holds. A run does
    spread its overheads over the existing facts of the month.
  - The `active_budget` and `rolling_forecast` comparisons use the active plan of the year (T1-110); without one the baseline is all zero.
  - Stricter than the previous implementation: a recipient must exist (cost center or job of the tenant) and cannot be the source center itself; drill values and filters must be well formed.
  - The margin export is semicolon separated CSV with a byte order mark or XLSX; the headers are in English.
  - The reports aggregate the facts of the period in memory, a comparison reads a second period. A concurrent second posting of the same month is stopped by a unique index and
    a concurrent second reversal by a concurrency token; the loser gets a server error rather than a 422.
  - Unit and HTTP tests are written but have not been run (CI only).
- `controlling` part 3 of 3 (slice T1-110, 14 endpoints): `GET /api/v1/analytics/variance|variance/waterfall`, `GET|POST /api/v1/budgets`, `POST budgets/seed-from-prior-year`,
  `GET|PUT|DELETE budgets/{id}`, `POST budgets/{id}/clone|submit|approve|lock|generate-rolling-forecast`, `PUT budgets/{id}/lines/bulk`. New tables `controlling_budget_plans` and
  `controlling_budget_lines` (`EnsureCreated`, so an existing database must be recreated). Approve and lock need the owner or administrator role or the grant `budgeting.approve`.
  Deviations and limits:
  - Seeding takes each line from the postings of its own nature and dimensions; the rolling forecast gives each posting to the most detailed matching line. the previous implementation let a line
    without a dimension count the postings of the detailed lines again.
  - Budget baselines of the margin reports filter a cost center with its subtree, as the facts do; `product` and `province` grouping have no baseline, and only the months
    of the first year of the period are read.
  - Country, region and department budget lines cannot be matched to the ledger (it does not hold them): their forecast actuals go to the first line with the same other
    dimensions. The variance by geography takes the country of the customer contact.
  - Plans keep the previous implementation default currency EUR; no conversion is applied. The approver may be the author. A concurrent duplicate code is stopped by a unique index and gives a server error.
  - Reports and seeding aggregate the year in memory. Unit and HTTP tests are written but have not been run (CI only).
- Contracts (T1-58 to T1-63): customer contracts (service management) answer 404; the document library of `contract-register/{kind}/{id}/documents` is `PendingContractDocumentLibrary` (empty list, attach 422, detach 404); no job raises alerts, reminders or expiry; renewal and transition take no row lock. See the T1-63 section.
- Subscription billing (T1-64, 1 of 3): usage metrics and products are not ported, so a plan takes no "product_id" and a subscription line takes no "metric_id" (both answer 422 when sent) and no usage line is created from the metered features of a plan; a subscription is created active or in trial and only a pending or draft one can be activated (nothing creates those yet, they wait for the approval workflow); no job bills, renews, indexes or runs the dunning; the dunning policy is stored and shown only (T1-65 and T1-66 added the billing, the runs and the dunning run, see their sections). Subscription billing (T1-66, 3 of 3): usage metrics and products are still not ported; dunning reminders are recorded but not mailed; the indexation notice is not mailed; the portal token entity is minimal (nothing creates links, no OTP, no activity log, 404 for a used link); no row locks; invoices are not credited to the deferred revenue account per line (a reclass entry does it); see the T1-66 section.
- Down payments (T1-67): the advance invoices and deposit receipts are built on the T1-66 invoice issuer and post the ledger entries `down_payment_*`; no job emits the installments when their trigger (order confirmation, delivery, SAL, commissioning) happens, every installment is emitted by hand; the deposit receipts are numbered on the series `deposit_receipt` and carry no revenue-stamp (bollo) amount other than the flag; the Swiss security-deposit rules are those of the chain jurisdiction only (no Swiss rental-deposit blocked account); the PDF of the receipts is not generated; tests written, not run
- Rebates (T1-68, 1 of 3, T1-69, 2 of 3): the three gaps of T1-68 that belonged to T1-69 are closed (`open_rebate` is the sum of the open accruals, deleting a draft refuses an agreement that accrued, a contribution moves `planned` to `accrued` to `settled` and back to `planned` when its accrual run is reversed; nothing sets a contribution to `cancelled`, there is no route for it); the accrual and income accounts, the supplier contract and the contact are checked to exist in the company, which the previous implementation form request does not do for the accounts; agreements and contributions are company-scoped; changes take no row lock, the `version` field is the only guard against concurrent edits
- Rebates (T1-69, 2 of 3): the settlement keeps only the columns the direct settlement needs (the proposal columns are T1-70); the credit note is issued, not left as a draft, because the invoice issuer posts it at once; the previous implementation `lockForUpdate` is an optimistic lock here, see T1-70; the ledger posting of a supplier accrual sets only the two accounts of the agreement (no VAT, cost centre or dimensions); the supplier volume counts every supplier invoice of the period whatever its approval status
- Rebates (T1-70, 3 of 3): the previous implementation `lockForUpdate` is an optimistic lock: the agreement carries a `lock_version` that every accrual, run, reversal, settlement and proposal step raises and the settlement a `version` that every step of its workflow raises, so of two simultaneous steps the second gets a 409 `concurrent_update` and must be repeated, instead of waiting for the first; the transitions of a proposal check the `version` the caller sent (422 under `version`) exactly; a set-off adds the amount to `total_paid` of the supplier invoice without a payment record, minus what was paid); the ledger entry of a set-off is booked only when the execution sends the payables account (and the VAT account when there is VAT) and the agreement has its accrual account, and has no cost centre or dimensions; the product of a promotion is checked in the catalogue of the company, which also holds the shared catalogue, where the previous implementation form request checks only the company products; the percentage cap of 100 is also enforced on a change that sends only the value of a percentage promotion; a settled proposal of a supplier agreement counts in the dashboard settled total of the purchase direction
- WMS (T1-32, 1 of 14): deleting or changing the direction of a dock door looks for live dock appointments since T1-36, and deleting a door also for open cross-dock orders since T1-39; deleting a carrier service does not look for shipments yet; the carrier, the warehouse and the unique codes are checked in the active company; the carton `max_weight_kg > tare_weight_kg` rule is checked on the values the row will have after the change and answers 422 under `max_weight_kg`; the rate card of a carrier service is stored as one JSON column of up to 500 lines (zone, max weight, price) and replaced as a whole; the previous implementation policy `WmsPolicy` (member of the tenant) is replaced by the `wms` module access (read for every member, write for the write roles); tests written, not run
- WMS (T1-33, 2 of 14): deleting a packing station is refused with 422 `wms_packing_station_in_use` while it has an open or weighing packing session since T1-44; a picking cart only becomes `in_use` through the wave workflow (T1-37 and later), so `current_wave_order_id` of a compartment stays empty until then; the item profile `{id}` is the stock item id and a stock item of another company answers 404; the unique code and barcode of a cart, and the code of a station, are checked in the active company; a `network_tcp` scale is read through `IPackingScaleClient` (TCP, 2 s timeout, first 128 bytes) and the server refuses loopback and link-local addresses; `PUT` of a cart that sends `barcode: null` falls back to the code, and any sent `code` or `barcode` counts as relabelling for the in-use guard; tests written, not run
- WMS (T1-34, 3 of 14): the offline conflict policy is stored and exposed but nothing applies it until the sync engine lands (T1-41 and T1-42); the heartbeat staleness (5 minutes), the scanning app package and the intent action are constants (`WmsScanningDefaults`), not configuration; `assigned_user_id` is not checked against the users of the company; a device deleted and registered again gets a new record; the provisioning checksum hashes the .NET JSON text, so it; a list in a profile `config` replaces the default list as a whole
- Treasury (T1-71, 1 of 11): the bank accounts and the treasury movements are tenant scoped only; no `bank_transactions` row is written for a transfer or a charge (the .NET bank lines are the statement lines), the balance of the bank account moves and the movement and its journal entry are the record; a bank fee posts on the `bank_charges_account_code` of the banking preferences and falls back to the default bank charges account 6800 when none is set, interest needs `interest_income_account_code` or `interest_expense_account_code` (422 under `movement_type`); the previous implementation `lockForUpdate` on the accounts is not reproduced (two simultaneous transfers on one account can both read the same balance; the unique client key still prevents a double posting of one request, and a lost race on the key is now a 409 `treasury_idempotency_in_progress` (T1-72) whose retry returns the first movement); `bank-accounts/{id}/signatories` and the open banking balance snapshots are not ported (the `bank_account_balances` rows are only read, nothing writes them yet, T1-76); `GET /treasury/balances` books the ledger balance from the statutory ledger lines in the currency of the account; the account `is_default` flag is not exclusive; the IBAN check follows the previous implementation country length table (no QR-IBAN or BESR validation of the checksum)
- Treasury (T1-72, 2 of 11): the cash registers, their movements and closings and the payment proposals are tenant scoped only (no `company_id`); the previous implementation `lockForUpdate` on a register is not reproduced (two simultaneous payments can both read the same cash, the unique client key still prevents a double posting of one request and a lost race is a 409); approving a payment proposal does not create a payment batch (the batches are T1-74): the proposal becomes `converted` with a null `payment_batch_id`, and its invoices stay reserved; the early payment discount adjustment on payment execution (`PaymentProposalDiscountListener`) and the `PaymentProposalApproved` and `CashRegisterClosed` events are not ported; `GET /positions/intraday` and `/buffer` answer in the `ApiResponse` envelope, the `company_id` filter of the intraday position is echoed back (the bank accounts have no company), the bank guarantees are not ported so the buffer blocks no cash (`blocked_cash` is 0), the buffer adds the accounts of every currency without conversion, and the intraday base totals are those of the euro accounts; the cash register has no endpoint to deactivate it; the payment-batch compliance of a payment proposal runs on the default `ISupplierComplianceGate`, which lets every payment through until the supplier qualification module is wired
- Treasury (T1-73, 3 of 11): the pagoPA notices, the forecast scenarios, the recurring items and the stored cash forecasts are tenant scoped only (no `company_id`); the previous implementation `TransactionLock` on the IUV counter is not reproduced: the counter row and the unique index on (tenant, IUV) are the guard, so two simultaneous notices of a tenant can take the same progressive number and the later one answers 409 `treasury_pagopa_iuv_conflict` and is retried; a notice is never moved to `expired`; the liquidity forecast and the KPIs leave drafts out of the receivables, report `dio_days` as null and `includes_inventory` as false, and the amounts of the answers are numbers instead of strings; `POST /cash-forecasts/generate` builds its lines from the open customer invoices (inflows, `ar_invoices`) and supplier invoices (outflows, `ap_procurement`) due in the horizon, in the accounting currency, because the scheduled receivable collections and the payment batches the previous implementation reads do not exist here yet (the batches arrive with T1-74, the collections with T1-80); the lines of a cash forecast are not driven by the scenario, the minimum liquidity is the fixed 50,000 of the previous implementation, the opening cash counts the bank accounts only (not the cash registers), and the `TreasuryAlert`, the `CashForecastGeneratedEvent` and the `LiquidityAlertEvent` the previous implementation raises are not ported (the deficit is on the forecast: `deficit_detected`, `deficit_date`); `GET /cash-forecasts/{id}/evaluate-deficits` stores the recomputed totals on the forecast, so repeating it changes nothing; the show of a forecast also returns its lines and the cash forecast endpoints answer in the `ApiResponse` envelope; tests written, not run
- WMS (T1-35, 4 of 14): the dashboard, the overview and the map report what the existing tables allow; the WMS tasks, waves, cross-dock orders, slotting recommendations, load units and WMS shipments are later slices, so `throughput`, `open_tasks`, `pick_short_rate_percent`, `pending_recommendations`, `open_waves`, `open_cross_docks`, the `awaiting_pick`, `awaiting_pack` and `awaiting_ship` totals, the load unit and shipment counts, `staged_units`, the open shipments of a carrier cutoff and the dispatch trend are zero, and the supplier ASN list of the inbound queue is empty (no ASN table in the .NET model); the previous implementation `awaiting_wave` also leaves out the orders of an active wave, which do not exist yet; the map has no zone temperature class (zones carry none, so `temperature_control` is always `ambient`), no stored level or full path code on a bin (the level is `coord_z`, the path is built as zone-aisle-rack-bin) and no load unit count; the cutoff seconds are computed in UTC, not in the application time zone; a wave rule or slotting rule is not checked against waves or recommendations when deleted (those tables do not exist yet); `target_zone_id` of a slotting rule is checked against the zones of the company, not against the zones of the rule's warehouse; `GET /picking/lookups` returns the carriers and categories only (no permission difference from the other WMS reads).
- WMS (T1-36, 5 of 14): the wave rule preview reports walk distances and task counts as zero (no wave or task tables yet) and ignores the staging, assigned, planned and auto release fields of a rule; booking a dock appointment relies on the transaction (no row lock on the door), so two concurrent bookings of one slot can both pass; `cross_dock_order_id` of an appointment is stored without an existence check (cross-dock orders arrive with T1-39); the dock bays of the dashboard use `current.since` and `next.starts_at` instead of the occupant fields of T1-35; the picking wave rule preview is a POST that needs read access only; tests written, not run.
- Treasury (T1-74, 4 of 11): the payment batches, their payments, approvals and executions and the CSV profiles are tenant scoped only (no `company_id`); the pain.001 builder does not write the structured creditor reference, the category purpose, the charge bearer or the CBI CUC, and the XSD validation of the file is skipped; a payment without an invoice (payroll, free payment) moves the bank balance but posts no ledger entry, and an invoice without a ledger entry is marked paid without a journal; the audit ledger and the payment events are not written; the `category_purpose` and `charge_bearer` columns are not kept; Ri.Ba. batches are refused by the credit-transfer routes (T1-75 owns them); `POST /banking/iso20022/upload` still refuses `payment_batch_id` (the pain.002 is applied through `POST /treasury/payment-batches/{id}/pain002`); the cash forecast leaves the invoices of an open batch out of the AP lines.
- WMS (T1-37, 6 of 14): concurrency is guarded without engine-specific locks: WMS tasks, waves and slotting recommendations carry a `LockVersion` concurrency token and wave numbers are unique per company (also for rows without company), so the loser of a concurrent wave plan or slotting accept is rolled back and answers 409 (the client retries, the server does not renumber); load units have list, create, show, delete, tree, label and putaway suggestions only (pack, unpack, nest, move, split, merge, seal, reopen and damage come with later slices), so through the API a unit stays empty and in `created`; tests written, not run.
- `bills-portfolio` part 1 of 3 (slice T1-82, 13 endpoints under `/api/v1/bills-portfolio`, module `bills_portfolio`, write level for mutating routes):
  `GET dictionary`, `eligible-installments`, `supplier-open-items`, `effects`, `effects/{id}`, `stamp-rules`, `account-defaults`; `POST stamp-duty/calculate`,
  `effects`, `stamp-rules`; `PUT effects/{id}`, `stamp-rules/{id}`, `account-defaults/{role}`. New tables `portfolio_effects`,
  `portfolio_effect_allocations`, `effect_lifecycle_events`, `portfolio_stamp_rules`, `portfolio_account_defaults` (EF model, `EnsureCreated`; no migration).
  Registering an effect posts its ledger entry; a payable bill offsets the supplier open items. Deviations and unported behaviour:
  - Installments held by a pending or presented collection remittance are excluded since T1-85; Ri.Ba. receipts do not look
    at the portfolio coverage (as in the legacy backend).
  - A supplier open item in another currency than the bill is refused (`bills_portfolio_open_item_currency_mismatch`; the legacy backend does not compare).
  - There are no seeded global account defaults (the built-in codes apply until a company saves its own) and the receivables and payables control
    accounts are those of the ledger defaults, not the legacy codes 1200 and 2100.
- `bills-portfolio` part 2 of 3 (slice T1-83, 13 endpoints): `POST effects/{id}/scans` (multipart `side` and `scan`; pdf, png, jpg up to 10 MB),
  `GET effects/{id}/scans/{scanId}`, `GET effects/{id}/form`, `POST effects/{id}/endorse`, `settle`, `renewal-preview`, `renew`, `return-preview`,
  `return`, `GET dossiers`, `GET dossiers/{id}`, `PUT dossiers/{id}`, `POST dossiers/{id}/recharge`. New tables `portfolio_effect_attachments`,
  `protest_dossiers`, `collection_reopened_installments`, `collection_penalty_debit_notes` (the last two belong to collection remittances, whose routes
  for them come with T1-86). Scans are kept on the file system (`PortfolioScanStorage:Directory`). Deviations and unported behaviour:
  - The form is a plain text PDF (no HTML layout) and the amount in words is produced by the application (the legacy backend uses the ICU spell-out).
  - An unpaid or protested effect puts the customer credit profile on hold; the collection rating of the customer is not lowered (the module is not ported).
  - The reopened receivables are stored but nothing outside the portfolio reads them yet.
  - Endorsements always record the contingent liability (the legacy setting `endorsement_contingent_liability` is not configurable).
- `bills-portfolio` part 3 of 3 (slice T1-84, 14 endpoints, which completes the 40 routes of the module): `GET dashboard`, `GET castelletto`,
  `PUT castelletto/{bankAccountId}`, `GET lists`, `POST lists`, `POST lists/quote`, `GET lists/{id}`, `DELETE lists/{id}`, `POST lists/{id}/present`,
  `credit`, `settle`, `GET lists/{id}/pdf`, `export`, `POST check-deposits`. New tables `bill_discount_lists`, `bill_discount_list_items`, new columns
  `bank_accounts.CastellettoCeiling` and `effect_lifecycle_events.BillDiscountListId` (`EnsureCreated`, so an existing database must be recreated).
  Deviations and unported behaviour:
  - Concurrent requests are not locked: two drafts created at the same moment can both reserve one effect
    (the second presentation is then refused) and two presentations can together pass the castelletto.
  - A deleted draft is kept with a discarded flag, so that its number is not used again.
  - Each partial maturity of a list posts its own entry (the legacy backend keys it by list and day, so a second maturity of one day reuses the first).
  - The presentation list PDF is plain text (no HTML layout or table); `lists/quote` and the other POSTs need write access.
  - The dashboard and the castelletto add the amounts of the bank accounts without currency conversion (as the legacy backend).
  - Tests written, not run.
- `credit-management` part 1 of 4 (slice T1-87, 13 endpoints under `/api/v1/credit-management`, module `credit-management`, write level for mutating
  routes): `GET|POST scorecard/factors`, `PUT|DELETE scorecard/factors/{id}`, `GET|POST scorecard/bands`, `PUT|DELETE scorecard/bands/{id}`,
  `POST scorecard/defaults`, `GET|POST scores`, `GET scores/{id}`, `GET customers/{customerId}/limit-proposal`. New tables `credit_scorecard_factors`,
  `credit_rating_bands`, `credit_scores` (`EnsureCreated`, so an existing database must be recreated). Deviations and unported behaviour:
  - The scoring reads the exposure, the credit limit in force and the issued invoices through the sales credit check of the receivables module
    (`CreditExposureCalculator`, `CreditLimitCatalog`), not through the previous implementation `ReceivablesLookupInterface`: the exposure also holds the unbilled
    delivery notes and the unreconciled payments, and the limit is the dated credit limit, not the credit profile column. Invoice amounts are added
    without currency conversion.
  - The factor and band lists are paged by the grid like the other lists, money and weights are answered as numbers
   , and the breakdown of a score keeps its two-decimal strings. Deleting a factor or a band answers 204 and keeps the row
    as a soft delete, so its code can be used again.
  - The score `contribution` of a factor is the weight times the sub-score.
  - The scorecard has no approve permission: every role with write access to the module can change it. The grant `credit-management.approve` of
    the legacy policy is used by the limit requests (T1-88) and comes with the write-offs (T1-89 and after).
  - Scoring a customer synchronises its receivable open items first (as the sales credit status does), and a band covers a score only when
    `min_score <= score <= max_score`, so ranges with a gap (84.99 to 85) leave scores between them without a band (the scoring is then refused).
  - Tests written, not run.
- `credit-management` part 2 of 4 (slice T1-88, 11 endpoints under `/api/v1/credit-management`, module `credit-management`, write level for mutating
  routes): `GET dashboard`, `GET worklist`, `GET customers/{customerId}/exposure`, `GET exposures`, `GET aging`, `GET|POST limit-requests`,
  `GET limit-requests/{id}`, `POST limit-requests/{id}/approve|reject|cancel`. New table `credit_limit_requests` (`EnsureCreated`, so an existing
  database must be recreated). Deviations and unported behaviour:
  - Since T1-90 the worklist and the `cases`, `promises` and `disputes` blocks of the dashboard read the real cases (`CollectionActivityReader`).
    of the covers of the active policies (T1-89 reads the covers).
  - The exposure is the one of the sales credit check (`CreditExposureCalculator`): open receivables plus unbilled delivery notes plus confirmed
    orders minus unreconciled payments, with the extra fields `unbilled_delivery_notes` and `unreconciled_payments` (the previous implementation counts the open
    invoices and the committed orders only). The ageing buckets use the open items and their due date, and amounts of different currencies are
    added without conversion. The exposure and ageing lists are not paged; amounts are numbers, not strings.
  - `GET customers/{id}/exposure` answers 404 `credit_management_customer_not_found` for an unknown customer; the other routes of the
    module answer 422 with the same code.
  - Approving a limit request creates a dated credit limit that starts today, ends on `valid_until` and closes the one it replaces (or updates the
    one that started today), keeping its insurance terms, instead of writing the credit profile column; the credit profile follows. Approving
    and rejecting need the owner or admin role or the permission `credit-management.approve` (or `credit-management.*`, `*`) of the membership,
    and an approver other than the requester; cancelling needs write access only. There is no row lock, so two
    simultaneous decisions on one request are not serialised.
  - The currency of a request defaults to the default currency of the company; the list is paged by the grid
    like the other lists.
  - Tests written, not run.
- `credit-management` part 3 of 4 (slice T1-89, 14 endpoints under `/api/v1/credit-management`, module `credit-management`, write level for mutating
  routes): `GET|POST insurance-policies`, `GET|PUT|DELETE insurance-policies/{id}`, `POST insurance-policies/{id}/covers`, `GET insurance-covers`,
  `PUT|DELETE insurance-covers/{id}`, `GET|POST dunning-strategies`, `GET|PUT|DELETE dunning-strategies/{id}`. New tables `credit_insurance_policies`,
  `credit_insurance_covers`, `credit_dunning_strategies`, `credit_dunning_steps` (`EnsureCreated`, so an existing database must be recreated). Deviations
  and unported behaviour:
  - Since T1-90 a strategy in use by an open case refuses delete and step replace (`DunningStrategyUsageReader`).
  - The insured limit of an exposure is the sum of the granted, unexpired covers under the policies in force; a customer with no such cover keeps the
    insured limit of its dated credit limit. The insurance block of the dashboard counts the
    policies in force and the covers granted under them.
  - A policy and a cover are changed with the "sometimes" rules of the previous implementation: only the fields that are sent change, and an explicit null clears
    `max_total_cover`, `notes`, `granted_on` and `expires_on`. "Today" is the day of the company calendar. A cover with a null `status` on change keeps
    its status. Cancelling a policy keeps its covers; a cover under a cancelled policy can only be moved to refused or withdrawn.
  - The policy and cover lists and the strategy list are paged by the grid like the other lists (the previous implementation paginates the policies and covers with its own
    parameters and returns the strategies whole); money is answered as numbers. The strategy list is ordered with the default
    first, then by name. Deleting a policy, a cover, a strategy or its steps answers 204 and keeps the rows as soft deletes.
  - The currency of a policy is stored in upper case. The steps of a strategy are written again (new ids) each time steps are sent; there is no row
    lock, so two simultaneous changes of the default strategy are not serialised.
- `analytical-accounting` part 1 of 3 (slice T1-105, 15 of the 38 endpoints under `/api/v1/analytical`, module `analytical_accounting`, write level for
  mutating routes): the center tree (`GET|POST centers`, `GET centers/tree`, `GET centers/flat`, `GET|PUT|DELETE centers/{id}`,
  `POST centers/{id}/deactivate`, `GET centers/{id}/ancestors|descendants`) and the derivation rules (`GET|POST derivation-rules`,
  `GET|PUT|DELETE derivation-rules/{id}`). New tables `analytical_centers` and `analytical_derivation_rules` (`EnsureCreated`, so an existing database
  must be recreated). Left for T1-106: `POST derivation-rules/test`, entries (4) and drivers (6); for T1-107: schedules (5), runs (5) and the two
  reports. Deviations and unported behaviour:
  - The flat cost-center dimensions of the general ledger are a different table; the analytical tree has its own `analytical_centers`.
  - A center is refused on delete when it has children (422 `analytical_center_has_children`) or when a registered `ICenterUsageSource` reports it as
    used (422 `analytical_center_in_use`). No source is registered yet: the postings, the apportionment runs and the schedules arrive with T1-106
    and T1-107, which add theirs, so until then only the children check applies.
  - Tree rule violations (cycle, depth above 10 levels below the root, profit center under a cost center, validity outside the parent's) answer 422
    with the code in `code` and the field `request`. A change does not check the
    validity of the children against a shortened validity of the parent. The materialized `path` and `depth` of every center of the
    tenant are recomputed after each create or change (no row lock: two simultaneous moves can race).
  - `PUT centers/{id}` changes only the fields that were sent; `PUT derivation-rules/{id}` needs `name` and `priority` and
    leaves the other fields it does not mention as they are. `is_active` is accepted as a boolean only, `valid_*` dates as `yyyy-MM-dd` only.
  - `GET centers` and `GET derivation-rules` use the grid protocol (page, `per_page`, sort) instead of the previous implementation paginator; `tree`, `flat`,
    `ancestors` and `descendants` return plain arrays ordered by code. `root_id` that is
    not a known center gives an empty tree. `with_descendants` is read from the query string or from the JSON body.
  - Soft deleted codes can be reused (the unique index is filtered on live rows); the previous implementation keeps a plain unique index.
  - `manager_user_id`, the project, product line, product, account and counterparty references of centers and rules are stored as identifiers
    without a check that the rows exist; only the center references are checked.
  - The `analyticalApi.*` texts and the center and rule error codes are seeded in `analytical-accounting.json` (five locales); the messages of the
    later slices are seeded with them.
  - Tests written, not run.
- `analytical-accounting` part 2 of 3 (slice T1-106, 11 more endpoints under `/api/v1/analytical`, module `analytical_accounting`, write level for the mutating routes and
  for the derivation preview): `POST derivation-rules/test`, the entries (`GET|POST entries`, `GET entries/{id}`, `POST entries/{id}/reverse`) and the allocation drivers
  (`GET|POST drivers`, `PUT|DELETE drivers/{id}`, `GET|PUT drivers/{id}/values`). New tables `analytical_allocation_drivers`, `analytical_driver_values`, `analytical_entries` and
  `analytical_entry_lines` (`EnsureCreated`, so an existing database must be recreated). Left for T1-107: schedules (5), runs (5) and the two reports. Deviations and unported behaviour:
  - A center that has analytical entry lines is refused on delete (422 `analytical_center_in_use`) through the real `ICenterUsageSource` over the lines; the apportionment runs
    and schedules arrive with T1-107, which adds its own source. The same goes for the consolidated period guard: the previous implementation refuses manual adjustments in a month with a
    consolidated apportionment run; here the port `IConsolidatedPeriodSource` has no source yet, so the guard (422 `analytical_period_consolidated`) only starts to apply with T1-107.
  - The derivation preview is `POST derivation-rules/test`; it answers the
    standard `ApiResponse` envelope with `dimensions`, `provenance`, `source` and `rule_ids`. Criteria are compared as typed values (UUIDs without case), not as strings.
  - `POST entries` always writes a `MANUAL_ADJUSTMENT` with source `manual`. Lines with `vectors` become one ledger line per vector (percentages by the Largest Remainder method on
    cents, or exact amounts); a dimension sent on a vector (even as null) replaces the one of the line. Business refusals (no target, no valid cost element type, vector sums, center
    missing or not active on the date, period consolidated) answer 422 on the field `request` with a code; the dimension
    centers sent in the form are checked for existence in the tenant (field `lines.N.cost_center_id`), the ones derived by a rule only when posting. Amounts are stored with
    4 decimals and rounded to cents. `posting_date` is read as `yyyy-MM-dd` only; the project, product line, account, cause, product and category references are not checked.
  - `POST entries/{id}/reverse` takes an optional `reason` (body optional) and answers 201 with the compensating entry (`REVERSAL`, amounts negated, `split_percentage` not copied);
    the original is flagged reversed. Reversing a reversal, a reversed entry or a step-down apportionment entry is refused (422). There is no row lock: two simultaneous reversals of the
    same entry can both succeed.
  - `GET entries` uses the grid protocol (page, `per_page`, `sort_by`, `filter[...]`) instead of the previous implementation paginator, ordered by posting date and creation time (newest first), with
    the lines of each entry; the exact filters of the previous implementation (`entry_type`, `period_key`, `source_type`, `source_id`, `apportionment_run_id`, `gl_journal_entry_id`, `invoice_id` and the
    `cost_center_id`, `profit_center_id`, `project_id`, `product_line_id` drill-down on the lines) are kept; an identifier that is not a UUID matches nothing.
  - `GET drivers` creates the five system drivers (AREA_SQM, HEADCOUNT_FTE, MACHINE_HOURS, REVENUE_VOLUME, FIXED_PERCENTAGE) of the tenant that are missing, so a read
    writes; two simultaneous first calls can race on the unique code. `PUT drivers/{id}` needs `code`, `name` and `driver_type`, and ignores the code and the type of a system
    driver; a system driver cannot be deleted (422 `analytical_driver_system_delete`). `PUT drivers/{id}/values` answers the saved rows (a center repeated in the request is saved once,
    the last value wins and the row appears twice in the answer), values are rounded to 4 decimals and `GET drivers/{id}/values` uses the grid protocol.
  - The `analyticalApi.*` texts and the error codes of entries and drivers are seeded in `analytical-accounting.json` (five locales). Tests written, not run.
- `analytical-accounting` part 3 of 3 (slice T1-107, the last 12 endpoints under `/api/v1/analytical`, module `analytical_accounting`, write level for the mutating routes; the module is
  complete with 38 routes): schedules (5: `GET|POST schedules`, `GET|PUT|DELETE schedules/{id}`), runs (5: `GET runs`, `POST runs/preview` 201, `GET runs/{id}`,
  `POST runs/{id}/consolidate` 200, `POST runs/{id}/reverse` 200) and the reports `GET reports/contribution-margin` and `GET reports/direct-vs-apportioned` (JSON or `format=csv`).
  New tables `apportionment_schedules`, `apportionment_schedule_steps`, `apportionment_runs`, `apportionment_run_steps` and `apportionment_run_allocations` (`EnsureCreated`, so an existing
  database must be recreated). Deviations and unported behaviour:
  - The engine (`StepDownEngine`) is a pure port of the previous implementation step-down cascade (Largest Remainder on cents, closed senders, filters, fixed percentages, `include_descendants`); its business
    errors are 422 with codes `analytical_run_*`. The order of receivers with equal remainders follows the center identifier (UUIDv7, creation order) where the previous implementation used insertion order.
  - `IConsolidatedPeriodSource` is now implemented over the consolidated runs (`ConsolidatedRunPeriods`), so a manual adjustment in a consolidated period is refused (422
    `analytical_period_consolidated`); `ICenterUsageSource` also covers the schedule steps and the run allocations (422 `analytical_center_in_use` on a center delete).
  - Deleting is a soft delete: a new preview or a consolidation soft-deletes the old trace rows of the run instead of the previous implementation force delete, so there is no unique index on the step order.
  - Money is exposed as JSON numbers and the percentages use two decimals half away from zero; the `fixed_weights_json` keys must be center UUIDs.
  - The consolidation lines carry `derivation_source` `APPORTIONMENT` and are written by the same line builder as manual adjustments.
  - `consolidated_by` and `reversed_by` store the user of the request; the EF migration for the five tables is not generated (the model is created with `EnsureCreated`).
  - Checked with a throwaway host (EnsureCreated on SQLite, Development scope validation, OpenAPI listing and authenticated smoke of schedule, preview, consolidate, reverse and both reports in
    JSON and CSV). Tests written, not run.
- `liquidity-planning` part 2 of 2 (slice T1-95, 5 endpoints under `/api/v1/liquidity-planning`; the module is complete with 19 routes): `GET overview`, `GET report`,
  `GET report/pdf`, `GET export/xlsx` (query `as_of`, `locale` it|de|fr|en, `scenario_id`, `levers[name]`) and `POST alerts/evaluate` (write level). Known gaps:
  - Debt service is empty because loan agreements and interest schedules are not migrated, so DSCR is `not_applicable`; covenant alerts are not raised.
  - Payroll outflows come only from the `PayrollMonthlyOverride` setting (payroll runs and payslips are not migrated); lease payments and F24 payments are not read.
  - Sales order delivery uses `RequestedDeliveryDate` or the order date (no confirmed delivery date exists).
  - The PDF is plain text written by `SimplePdfWriter`; the xlsx has 5 sheets.
  - Alert notifications go through `ILiquidityAlertNotifier`, implemented by a logging notifier only (no mail transport or notification centre); the `lpApi.mail.footer` text is seeded but no mail is sent.
  - The orders, capex, Swiss VAT and F24 delegation sources are covered only by the HTTP integration tests, not by dedicated unit tests; tests written, not run.
- `liquidity-planning` part 1 of 2 (slice T1-94, 14 endpoints under `/api/v1/liquidity-planning`, module `liquidity_planning`, write level for
  mutating routes): `GET|PUT settings`, `GET|POST manual-items`, `PUT|DELETE manual-items/{id}`, `GET scenarios/presets`, `GET|POST scenarios`,
  `PUT|DELETE scenarios/{id}`, `GET alerts`, `POST alerts/{id}/acknowledge|resolve`. New tables `lp_settings`, `lp_manual_items`, `lp_scenarios`,
  `lp_alerts` (`EnsureCreated`, so an existing database must be recreated). The remaining 5 routes (slice T1-95) complete the module at 19 routes: `GET overview`, `GET report`,
  `GET report/pdf`, `GET export/xlsx` and `POST alerts/evaluate`; their gaps are listed in the part 2 entry below. Deviations and unported behaviour of part 1:
  - Nothing raises an alert yet: `alerts` lists, acknowledges and resolves rows that only `alerts/evaluate` (T1-95) creates, so the list is empty
    until then. The `lpApi.alert.*`, `lpApi.eba.*`, `lpApi.report.*`, `lpApi.export.*` and `lpApi.mail.*` texts are seeded with that slice; this one
    seeds the messages, severities, statuses, tiers, categories and presets (`liquidity-planning.json`, five locales; `de-CH` uses the German texts of
    the previous implementation, `it-IT` the Italian ones).
  - `GET settings` answers the defaults of the country of the company (CH for Switzerland, IT otherwise) without storing them; the first `PUT`
    creates the row and the later ones replace it (fields left out become null). Money and thresholds are decimal strings with two
    decimals; the e-mail addresses are stored as a JSON array without duplicates.
  - The levers of a scenario are stored as the JSON object the previous implementation stores (snake case keys, decimals as strings) and every value is clamped to its
    range on save (`Levers::fromArray`); at least one lever must be sent. The presets are built in, not stored.
  - Dates are read as `yyyy-MM-dd` only. The lists of items, scenarios and alerts are not paged (alerts:
    newest first, at most 200, optional `status`). Deleting an item or a scenario answers 204 without a body (the previous implementation answers 200 with
    a message). Acknowledging an alert that is not open, or resolving a resolved one, returns it unchanged. `acknowledged_by` stores the user id.
  - `ForecastManualItem::occurrencesBetween` (the expansion of an item over a period) is not ported yet: it belongs to the projection of T1-95.
  - Tests written, not run.
- `asset-management` part 1 of 4 (slice T1-100, 15 endpoints under `/api/v1/eam`, module `assets`, read `*`, write owner/admin/accountant): the catalogues
  and the registration of assets from purchases: `GET|POST categories`, `GET|PUT categories/{id}`, `GET|POST classes`, `GET|POST locations`,
  `PUT locations/{id}`, `GET fiscal-rates`, `POST assets/acquire`, `GET assets/pending-invoice-lines`, `GET assets/tags`, `PATCH assets/{id}`,
  `GET assets/{id}/tag`. New tables `eam_asset_categories`, `eam_asset_classes`, `eam_asset_locations`, `eam_fiscal_depreciation_rates` (global rows,
  seeded) and `eam_fixed_assets` (`EnsureCreated`, so an existing database must be recreated). The remaining routes follow in T1-101 (lifecycle:
  capitalize, commission, transfer, improve, valuate, dispose, history, books and depreciation schedules), T1-102 (components, custodians,
  assignments, project allocations, meter readings, depreciation runs) and T1-103 (alerts, maintenance plans and work orders). Deviations and
  unported behaviour:
  - `POST assets/acquire` registers the asset (status `registered`, number `AST-yyyy-00001`) and, with `capitalize=true`, capitalizes it in the same
    request (T1-101). The audit-ledger entries and the domain events
    of the previous implementation (registered, acquisition, forecast and cash impact) are not written.
  - `custodian_user_id` only fills the column of the asset; the `eam_asset_custodians` history row belongs to T1-102. The asset number is unique
    per tenant, also against soft-deleted rows (no delete route exists in the 58-route contract). The asset index, show, store and destroy routes
    of the previous implementation are not part of that contract and are not ported.
  - The fiscal rates (`fiscal-depreciation-rates.json`, 21 CH/IT rows) are
    (super/iper ammortamento, transition 4.0 and 5.0) are statutory defaults: both are reference values to verify against the current law.
    The translations of categories and classes are returned but cannot be set through the API.
  - Tests are written (unit and HTTP integration) and were not run locally; CI runs them.
- `asset-management` part 2 of 4 (slice T1-101, 14 endpoints under `/api/v1/eam`, module `assets`, write level for mutating routes): the lifecycle and
  the books of an asset: `POST assets/{id}/capitalize`, `commission`, `transfer`, `improve`, `valuate`, `reverse-impairment`, `dispose`,
  `dispose/preview`, `GET assets/{id}/history`, `GET assets/{id}/books`, `PUT assets/{id}/books/{ledgerType}`, `GET assets/{id}/parallel-schedules`,
  `GET assets/{id}/depreciation-schedules`, `GET assets/{id}/depreciation-preview`; `POST assets/acquire` now honours `capitalize=true`. New tables
  `eam_asset_books`, `eam_depreciation_schedules`, `eam_asset_transfers`, `eam_asset_valuations`, `eam_asset_improvements`, `eam_asset_disposals`
  (`EnsureCreated`). Capitalization, improvements, impairments and revaluations, and disposals book their journal entries through the general ledger
  (sources `eam_fixed_asset`, `eam_asset_improvement`, `eam_asset_valuation`, `eam_asset_disposal`; accounts 1600/1650/7500 and the others are created in the
  chart on first use); the fiscal period of the date must be open, otherwise the call answers 422. The statutory (civil) and tax books are opened on
  capitalization; Italian OIC 16 / DM 1988 and Swiss FER 18 / AFC rates only enter through the category, the fiscal rate and the book parameters.
  The remaining routes follow in T1-102 and T1-103. Deviations and unported behaviour:
  - The approval workflow of the previous implementation (pending approval, `403` for locked assets) is not ported: an asset locked by another process answers 422
    `asset_management_asset_locked`, and disposals and transfers complete at once.
  - The domain events, the outbox and the audit-ledger entries of the lifecycle are not written.
  - `transfer` changes the custodian column of the asset; the custodian history and assignment rows belong to T1-102. `to_project_id` must be a project of
    the company since T1-160b.
  - `depreciation-schedules` stays empty until the depreciation runs of T1-102 write the rows (`eam_depreciation_schedules.run_id` has no foreign key
    yet); `depreciation-preview` and `parallel-schedules` are projections computed on the fly.
  - `dispose/preview` tolerates an unknown sales invoice, `dispose` answers 422 for it.
  - Tests are written (unit and HTTP integration) and were not run locally; CI runs them. A throwaway host run covered the 14 routes.
- `asset-management` part 3 of 4 (slice T1-102, 15 endpoints under `/api/v1/eam`, module `assets`, write level for mutating routes): components,
  custodians, assignments, project allocations, meter readings, the maintenance summary and the depreciation runs (list, execute, show, post to the
  general ledger, simulate, year-end batch). New tables `eam_asset_components`, `eam_asset_custodians`, `eam_asset_assignments`,
  `eam_project_asset_allocations`, `eam_asset_meter_readings`, `eam_depreciation_runs` (`EnsureCreated`, so an existing database must be recreated).
  Deviations and unported behaviour:
  - Depreciation runs are executed synchronously in the request (no job queue); the domain events, outbox, audit-ledger entries, notifications and
    cash forecasts of the previous implementation are not written.
  - `project_id`, `assignee_id` and `department_id` are only checked as UUIDs (the projects and HR modules are not linked).
  - Tests are written (unit and HTTP integration) and were not run locally; CI runs them. A throwaway SQLite host run covered the 15 routes.
- `asset-management` part 4 of 4 (slice T1-103, 15 endpoints under `/api/v1/eam`, module `assets`, write level for mutating routes): expiring
  warranty and insurance alerts, the asset register (json, csv, pdf), preventive maintenance plans and work orders. New tables `eam_maintenance_plans`,
  `eam_maintenance_work_orders`, `eam_work_order_parts`, `eam_maintenance_activities` (`EnsureCreated`, so an existing database must be recreated). The
  module is now complete. Deviations and unported behaviour:
  - The `LARGE_MAINTENANCE_APPROVAL` workflow is not started (no order is ever locked), and the domain events and audit-ledger entries are not written.
    The background job that e-mails the expiring coverages (once per expiry date) is not ported: only the `GET alerts/expiring` list exists.
  - Issued parts are taken from the bins of the warehouse (quarantine and transit excluded) and refused when the stock is not enough; a product without
    inventory tracking, or a company without a warehouse, records the part without a movement.
  - a work order cannot reference the plan of another asset; an asset without capitalization date cannot take an upgrade even while it is
    under maintenance; the register counts capitalized work orders as improvements of their year instead of opening cost.
  - The PDF register is the plain tabular rendering of the cross-platform renderer; the register is computed
    in memory for all assets of the ledger before paging.
  - Fixed on the way: the bin listing of a warehouse (`WarehouseLocations.ListAsync`, also used to find the receiving bin) could not be translated by
    EF and failed on a real database.
  - Work order completion, plan and part issues take no row locks: two concurrent requests on one order are only protected by the request transaction.
  - Tests are written (unit and HTTP integration) and were not run locally; CI runs them. A throwaway SQLite host run covered the 15 routes and OpenAPI.
- `fx-hedging-treasury` part 1 of 4 (slice T1-96, 14 of the 52 endpoints under `/api/v1/fx-hedging`, module `treasury`, write level for mutating
  routes): `GET options`, `GET|POST market-rates`, `POST market-rates/import`, `DELETE market-rates/{id}`, `GET|PUT account-mappings`,
  `GET|POST contracts`, `GET|PUT contracts/{id}`, `POST contracts/{id}/activate`, `POST contracts/{id}/cancel`, `POST contracts/{id}/expire`. New tables
  `fxh_market_rates`, `fxh_account_templates` (global baseline rows without tenant), `fxh_derivative_contracts`, `fxh_contract_allocations`,
  `fxh_account_mappings` (`EnsureCreated`, so an existing database must be recreated). The other 38 routes follow: T1-97 (allocations, mark-to-market,
  valuations, settlement, accounting entries, exposure, sensitivity, compliance, safe harbour rates), T1-98 (securities, cash pool lifecycle) and T1-99
  (cash pool tree, scalar statement, participants, sweeps, liquidations). Deviations and unported behaviour:
  - The reference values of the former configuration file (money market rates, hedge ratio policy, dollar-offset corridor, sensitivity presets) are constants in
    `FxHedgingDefaults`, not configuration. `GET options` lists only the enumerations of this slice (instruments, purposes, statuses, commercial item types,
    allocation statuses, rate sources, entry events and statuses, account roles, currencies); the securities, cash pool and safe harbour enumerations are
    added by the slices that bring those routes. The baseline spot rates, forward curve and account templates are the previous implementation values
    (`FxHedgingReferenceSeeder`, 2 January 2026, indicative only): check them against the market feed and the chart of accounts.
  - Only the spot lookup of `MarketRateService` is ported (`FxRateBook`: direct, inverted or crossed through EUR, CHF, USD); the forward interpolation and the
    interest rate parity were added with the valuation in T1-97. Without a spot a forward point is stored with zero swap points.
  - Contracts are tenant and company scoped (`ICompanyEntity`); the contract code is unique per tenant, so with several companies a code taken by a company
    the user cannot see ends in a database error instead of the 409. The next code is `FXH-<year>-<count + 1>`, skipping codes that exist.
  - Only the Italian and Swiss jurisdictions (the country of the tenant) can create contracts; another country answers 422 `fx_hedging_unsupported_jurisdiction`.
    The strategy classes of the previous implementation (`ComplianceStrategyResolver`) were ported by T1-97 (`FxAccountingStrategies`).
  - `PUT contracts/{id}` merges the sent fields over the stored ones, so the contract rate is kept unless it is sent again (null derives it).
    A baseline market rate cannot be deleted; `DELETE` answers 204 and keeps a soft delete.
  - Amounts and rates are numbers, not strings; `allocated_percentage` and `remaining_notional` are numbers too. The mapping of a role is validated against the
    ledger accounts (`LedgerAccount`) of the company only.
  - Tests written, not run.
- `fx-hedging-treasury` part 2 of 4 (slice T1-97, 14 more endpoints under `/api/v1/fx-hedging`, module `treasury`): allocations, `POST contracts/{id}/mtm`,
  `GET contracts/{id}/valuations`, `POST contracts/{id}/settle`, accounting entries (list, post), `GET exposure`, `GET sensitivity`, `GET compliance/findings`,
  `GET compliance/report`, `GET|POST safe-harbour-rates`. New tables `fxh_valuations`, `fxh_accounting_entries`, `fxh_compliance_findings`,
  `fxh_estv_safe_harbour_rates` (`EnsureCreated`, recreate existing databases). Deviations and unported behaviour:
  - Valuation currency: the reporting currency comes from the contract (`ReportingCurrency`), not from the tenant profile. Amounts are JSON
    numbers, not strings; the report `year` is validated (2000 to 2100) and invalid query strings (as_of, horizon 1 to 36, up to 12 currencies, shocks -90 to
    300) answer 422.
  - Sales orders have no `invoiced_percentage` or `confirmed_delivery_date` in this codebase: the invoiced share is derived from `QuantityInvoiced / Quantity`
    weighted by the line total and the due date is `RequestedDeliveryDate ?? DueDate ?? Date`. A customer invoice is open for `TotalGross - TotalPaid`.
  - No `lockForUpdate`: concurrency relies on the transaction of the unit of work. Cancelling an allocation keeps the previous implementation quirk (an expired contract with
    nothing left allocated becomes active again).
  - The safe harbour check and record, `validateIntercompanyRate` and the withholding functions are not ported (they belong to the cash pool slices T1-98 and
    T1-99): the findings table is only read here. The seeded 2025 and 2026 ESTV rates are indicative: check them against the ESTV circulars.
  - The unit and HTTP tests of this slice were written but not run locally (CI only).
- `fx-hedging-treasury` part 3 of 4 (slice T1-98, 15 more endpoints under `/api/v1/fx-hedging`, module `treasury`): the securities portfolio
  (`GET|POST securities/holdings`, `GET|PUT securities/holdings/{id}`, `GET|POST securities/holdings/{id}/transactions`, `GET securities/overview`,
  `POST securities/revalue`) and the cash pool lifecycle (`GET|POST cash-pools`, `GET|PUT cash-pools/{id}`, `POST cash-pools/{id}/activate|suspend|close`).
  New tables `fxh_securities_holdings`, `fxh_securities_transactions`, `fxh_cash_pools`, `fxh_cash_pool_participants`, `fxh_cash_pool_scalar_entries`
  (`EnsureCreated`, recreate existing databases). The last 9 routes follow in T1-99. Deviations and unported behaviour:
  - The withholding rates on securities income (12.5% on Italian government bonds, 26% on other securities, 35% Verrechnungssteuer in Switzerland) and the
    zero ESTV tolerance are constants of `FxHedgingDefaults`: confirm them with the tax advisor. The ESTV safe harbour check
    only judges the Swiss strategy; Italy answers `not_applicable`.
  - Participants and the scalar ledger are written by T1-99 (participants, sweeps, liquidations). A pool cannot be activated without an active participant.
  - No `lockForUpdate` on the ledgers: concurrency relies on the transaction of the unit of work (activation is deliberately not transactional so the
    findings of a blocked activation persist).
  - `POST securities/revalue` takes the prices by holding id (`prices` map); the year-end valuation and the accrued interest use the clock of the host,
    and amounts are JSON numbers, not strings.
  - The unit and HTTP tests of this slice were written but not run locally (CI only).
- `fx-hedging-treasury` part 4 of 4 (slice T1-99, the last 9 endpoints under `/api/v1/fx-hedging/cash-pools/{id}`, module `treasury`, write level for
  mutating routes): `GET tree`, `GET scalar-statement`, `POST participants`, `PUT|DELETE participants/{participantId}`, `GET|POST sweeps`,
  `GET|POST liquidations`. The module is complete (52 of 52 routes). New tables `fxh_cash_pool_sweeps`, `fxh_cash_pool_liquidations`,
  `fxh_cash_pool_liquidation_lines` (`EnsureCreated`, recreate existing databases). Deviations and unported behaviour:
  - Sweeps and liquidations are deliberately not transactional, so the safe harbour findings persist when the operation is then refused.
  - The handlers pass `associatedCompany = true` to the withholding function, so the 26% Italian withholding on non-resident, non-associated
    payees is only reachable from unit tests. A liquidation with an empty journal (nothing to book) skips the journal instead of failing.
  - Interest is capitalised as a scalar entry dated the day after the quarter ends. Amounts and rates are JSON numbers, not strings.
  - The ESTV rates and the Hamburg day-count conventions are indicative: check them against the ESTV circulars. The `participants` unique index ignores
    soft-deleted rows so a removed participant can be added again.
  - The positive-path unit tests of the FxHedging validators, the exposure matrix builder and `FxQueryValues`, and the HTTP tests of participants and
    the pool lifecycle (activation, suspension, closing) were added, closing the gap left by T1-97 and T1-98. All tests were written, not run (CI only).
  - A throwaway host check (SQLite `EnsureCreated`, service validation in `Development`, OpenAPI with the 9 operations, authenticated smoke run of participants,
    activation, sweep, statement, tree and a simulated liquidation) was run and removed. A real liquidation needs the intercompany interest roles mapped.
- `debt-collection` part 1 of 3 (slice T1-91, 15 endpoints under `/api/v1/debt-collection`, module `debt_collection`, write level for mutating
  routes): `GET lookups`, `POST calculate`, `GET|POST policies`, `GET|PUT|DELETE policies/{id}`, `GET|POST interest-rates`,
  `PUT|DELETE interest-rates/{id}`, `GET|POST enforcement-offices`, `PUT|DELETE enforcement-offices/{id}`. New tables `dc_policies`,
  `dc_policy_levels`, `dc_interest_rates`, `dc_enforcement_offices` (`EnsureCreated`, so an existing database must be recreated). The remaining
  30 routes follow in T1-92 (templates, proposals, notices, batches) and T1-93 (dashboard, customer history, dossiers, messa in mora, exclusions,
  payment plans). Deviations and unported behaviour:
  - `calculate` subtracts the interest already charged through notices from the interest due: notices do not exist
    yet, so `IPostedInterestSource` answers zero (`NoPostedInterest`) and `already_posted` is always 0 until T1-92 replaces it.
  - The seeded global interest rates are the Swiss 5% (Art. 104 CO) and the ECB reference rates plus 8 points of D.Lgs. 231/2002 from 2013 to the
    first semester of 2026, ported from the legacy seeder; the last period is open and the rate of the current semester must be confirmed against
    the notice of the Ministry of Economy and Finance every January and July. A company that adds a rate of a kind replaces all the statutory
    rows of that kind, so it must enter the whole history it needs. The seeded notice texts (templates) come with T1-92.
  - A company without any policy gets the Swiss and the Italian standard ones the first time it lists the policies or calculates;
    the figures are a starting point. The levels of a policy are replaced on every change, the channels are stored as a comma-separated list and
    the lists (policies, rates, offices) are not paged. Deleting answers 204 without a body;
    amounts and percentages are numbers, not strings.
  - The days overdue of the levels must not go down from one level to the next (422 `debt_collection_levels_not_ascending`). The
    legacy write permission check (`Gate manage`) is replaced by the write level of the module; the grants `debt_collection.escalate` and the
    like are not used by these routes.
  - The jurisdiction of a customer is Swiss for CH and LI, Italian for IT, SM and VA, and follows the country of the company otherwise. The interest
    arithmetic uses `decimal` with ten decimals per period and one rounding to the cent, half away from zero, instead of `bcmath` strings.
  - Tests written, not run.
- `credit-management` part 4 of 4 (slice T1-90, 18 endpoints under `/api/v1/credit-management`, module `credit-management`, write level for mutating
  routes; the module is complete, 56 of 56 routes): `GET|POST cases`, `GET|PUT cases/{id}`, `POST cases/{id}/assign|advance|actions|close|refresh`,
  `GET|POST promises`, `POST promises/mark-broken`, `POST promises/{id}/resolve`, `GET|POST disputes`, `GET disputes/{id}`,
  `POST disputes/{id}/review|resolve`. New tables `credit_collection_cases`, `credit_case_invoices`, `credit_collection_actions`,
  `credit_promises_to_pay`, `credit_disputes` (`EnsureCreated`, so an existing database must be recreated). Deviations and unported behaviour:
  - The open invoices of a customer come from the receivable open items grouped by invoice (outstanding = sum of the open installments, due date = the
    earliest one), not from the previous implementation receivables lookup.
  - The case number (`CC-{year}-{0000}`) is the tenant maximum plus one without a row lock: two simultaneous openings can collide on the unique index.
  - The case list answers null nested collections where the previous implementation omits the keys (`whenLoaded`); the detail carries invoices, strategy steps, actions,
    promises and disputes.
  - An unknown collector, strategy or case in a body answers a business 422 (`collector_unknown`, `strategy_unknown`, `case_unknown`) after the lookup,
    not a request-level validation error. Closing a case as written off requires the approver role or permission (403 otherwise).
  - Replaces the stand-ins `EmptyCreditCollectionActivity` and `NoDunningStrategyUsage`. No migration was created.
- `debt-collection` part 2 of 3 (slice T1-92, 15 endpoints under `/api/v1/debt-collection`, module `debt_collection`, write level for mutating
  routes): `GET templates`, `PUT templates/{id}`, `GET proposals`, `POST proposals/generate`, `GET notices`, `GET notices/{id}`,
  `GET notices/{id}/pdf`, `GET notices/{id}/export`, `POST notices/{id}/send`, `POST notices/{id}/cancel`, `POST notices/{id}/pec-receipts`,
  `GET|POST batches`, `GET batches/{id}`, `POST batches/{id}/retry`. New tables `dc_templates` (texts seeded in it, en, de, fr by
  `DunningTemplateSeeder`), `dc_batches`, `dc_notices`, `dc_notice_lines`, `dc_pec_receipts`, `dc_cases`, `dc_events` (`EnsureCreated`, so an
  existing database must be recreated). `NoPostedInterest` is gone: `NoticeInterestLedger` reads the notice lines, so `already_posted` of
  `calculate` is real. Deviations and unported behaviour:
  - There is no queue or worker: a batch (and `dispatch` of `proposals/generate`) delivers its notices inside the request.
  - No real transport is connected. The default `IDunningNoticeTransport` (`LoggingDunningNoticeTransport`) logs and answers a failure, so a
    notice sent by email, SMS, WhatsApp or PEC ends as `failed` with an error until a transport is registered. `registered_mail` renders the print
    package and marks the notice sent; the user posts it.
  - PEC receipts are recorded through `POST notices/{id}/pec-receipts`; the legacy polling of the PEC mailbox (`ReceiptService.ingest`) is not
    ported. The `betreibung` captions came with T1-93.
  - Exclusions and payment plans came with T1-93: `RegisteredDunningHolds` replaced `NoDunningHolds`, so proposals report the held items.
  - The legacy `Gate manage` is replaced by the write level of the module; amounts are numbers, not strings; `has_pdf` is always true.
  - The legal side (dashboard, customer history, dossiers, messa in mora, exclusions, payment plans) is T1-93, below.
  - Tests written, not run.
- `debt-collection` part 3 of 3 (slice T1-93, 15 endpoints under `/api/v1/debt-collection`, module `debt_collection`, write level for mutating
  routes; with T1-91 and T1-92 the module is complete at 45 routes, the count of the previous implementation `78_DebtCollection` and of the spec):
  `GET dashboard`, `GET customers/{customerId}/history`, `GET|POST dossiers`, `GET dossiers/{id}`, `GET dossiers/{id}/pdf`,
  `GET dossiers/{id}/bundle`, `POST dossiers/{id}/submit`, `POST messa-in-mora`, `GET|POST exclusions`, `POST exclusions/{id}/release`,
  `GET|POST payment-plans`, `POST payment-plans/{id}/{complete|default|cancel}`. New tables `dc_dossiers`, `dc_exclusions`,
  `dc_payment_plans` (`EnsureCreated`, so an existing database must be recreated); the `betreibung` captions of the request PDF are seeded in
  it, en, de and fr. `IDunningHoldSource` is now `RegisteredDunningHolds` (active exclusions and active payment plans; a plan with no items
  covers the whole customer), so the proposal and every notice generated from it honour the holds. Deviations and unported behaviour:
  - The module namespace was missing from `ApplicationLayerRegistration.RegisteredNamespaces`, so no handler or validator of T1-91 and T1-92
    was registered either; it is added here. The same smoke run also found `DebtCollectionMappingProfile` and `ProposalDataLoader` never registered; both are now (found by the throwaway smoke run of this slice).
  - The legacy stores the request PDF and the ZIP bundle on the local disk; here both are rendered on demand from the frozen `snapshot` of the
    dossier (`has_bundle` is always true). The bundle holds the request, the notices and a manifest, but not the invoice PDFs and their QR-bill
    slips (no invoice or QR-bill renderer exists outside the Windows desktop host): the manifest marks them `not_available`.
  - There is no electronic filing with the enforcement offices (eSchKG, certified mailbox) or with a court. `IEnforcementSubmissionChannel` is the
    port; the default `LoggingEnforcementSubmissionChannel` only logs and accepts, so `submit` records the dossier as submitted exactly as the
    legacy action did, and transmits nothing. A refusal of a real channel answers 422 `debt_collection_dossier_submission_failed`.
  - The messa in mora is sent through the same `IDunningNoticeTransport` as the other notices (default: logs and fails); the polling of the PEC
    mailbox for receipts is still not ported (receipts are recorded with `POST notices/{id}/pec-receipts`).
  - The creditor of a dossier is the legal name and UID of the company and the address of its "company" preferences; the IBAN of the creditor is
    not put in the snapshot. Only the first default address of the debtor is used to find the office.
  - The legacy history event of a released exclusion is named `exclusion_already_released` (a bug); it is `exclusion_released` here.
  - Dossiers and messa in mora do not refuse items under an exclusion or a plan (as in the legacy); only the proposal does.
  - Exclusions and payment plans lists are plain arrays (as in the legacy); dossiers are paged. Amounts are numbers, not strings.
  - Tests written, not run.
- `collection-remittances` part 2 of 2 (slice T1-86, 14 endpoints: remittances, their files, recall, maturity settlement, unpaid returns and
  penalty notes). Deviations and unported behaviour:
  - The CBI Ri.Ba., LSV+/BDD, Assifact, FatturaPA cession notice and Swiss schedule files are ports of the legacy writers and have not been
    validated with a bank or factor; the cession notice is not a FatturaPA invoice accepted by the SdI. pain.008 has no creditor postal
    address and is not validated against the XSD.
  - Maturity is settled only on request (`settle-matured`); the legacy scheduled console command is not ported.
  - A collected receivable does not register a payment on its invoice, so it stays selectable for another remittance (as in the legacy
    backend); reopened receivables and debit notes are records only (the note posts no entry and no PDF, and nothing sends it).
  - The customer collection rating is kept but does not block new remittances nor change the credit profile.
  - Batch and debit note numbers are `max + 1` and credit lines are drawn without a row lock: concurrent requests can collide on the unique
    index (the later one fails and is retried) or overdraw a line.
  - The CBI return date is the due date of the receipt, and only camt.054 and pain.002 rejections are read from the ISO 20022 files.
  - `unpaids/dashboard` returns the returns and their paging inside `data`; money is answered as numbers. Journal descriptions are English and
    the accounts of codes 1250-1280, 2250, 2260 and 6510-6540 are created by code when missing.
  - Tests written, not run.
- `collection-remittances` part 1 of 2 (slice T1-85, 15 endpoints under `/api/v1/collection-remittances`, module `collection_remittances`, write
  level for mutating routes): `GET dictionary`, `eligible-installments`, `credit-lines`, `credit-lines/dashboard`, `mandates`, `mandates/{id}`,
  `mandates/{id}/pdf`; `POST credit-lines`, `mandates`, `mandates/{id}/document`, `activate`, `suspend`, `revoke`; `PUT credit-lines/{id}`,
  `mandates/{id}`. New tables `direct_debit_mandates`, `bank_credit_lines`, `collection_remittance_batches`, `collection_remittance_items`
  (`EnsureCreated`, so an existing database must be recreated). Deviations and unported behaviour:
  - These mandates are a register of their own (LSV+ and BDD, draft states); they are not shared with the treasury SDD mandates
    (`/treasury/sdd/mandates`), as in the legacy backend.
  - The records are tenant scoped only (no `company_id`), and concurrent mandate creations can generate the same reference (the unique index
    refuses the second one).
  - Money is answered as numbers (the legacy backend sends strings). The return reasons of the dictionary are a fixed catalogue, not the
    `collection_return_reason_codes` table.
  - The printable mandate is a plain text PDF. The signed document is checked by extension and size only and kept by the treasury file store
    (`Treasury:Storage:Directory`).
  - Tests written, not run.
  - Found while smoke testing, older than this slice and not fixed: in `Development` the API does not start, because the service validation of the
    host cannot resolve `ITabularPdfRenderer` (`GetF24SummaryPdfQueryHandler`) and the legacy `IUnitOfWork` (`F24PrefillService`), both registered
    only by the desktop infrastructure. The OpenAPI document (served in `Development` only) was therefore not checked.
- WMS (T1-37, 6 of 14): planning a wave and accepting a slotting recommendation rely on the transaction only, and the wave number carries no unique index, so concurrent requests can pick the same tasks or number; tasks have no routes of their own until T1-38, so only accepting a slotting recommendation creates one and the dashboard `throughput` and `pick_short_rate_percent` stay empty; load units have list, create, show and delete only (tree, label, putaway suggestions, pack, unpack, nest, move, split, merge, seal, reopen and damage come with later slices), so through the API a unit stays empty and in `created`; tests written, not run.
- WMS (T1-38, 7 of 14): since T1-39 two claims of one operator cannot both start a task (every claim writes a versioned `wms_operator_claims` row, read before the queue, so the loser retries and gets the task in progress, or answers 409) and task stock postings are safe without engine-specific locks (stock quants carry a `LockVersion` token, so a concurrent change answers 409) and refuse a restricted lot outside quarantine and scrap areas; since T1-40 every transfer through the stock transfer executor (WMS task, load unit and dispatch postings included) is refused in a bin frozen by a count or in a closed inventory period (the expired lot sweep leaves such a lot for a later run); the PDF pallet label has the captions and a plain Code 128 barcode drawn by a small writer (no HTML layout) and the ZPL carries the GS1-128 one; putaway suggestions take distance and capacity from the inventory engine, so their numbers can differ from the previous implementation; tests written, not run.
- WMS (T1-39, 8 of 14): the ADR check of a cross-dock order runs through the `IAdrLoadAssessor` port, whose only implementation reports no dangerous goods until the dangerous goods module (T2-72, T2-73) is ported; the check refuses a blocked load, the `warn` and `off` modes are not configurable yet; cross-dock orders do not post stock; packing and unit moves compare free stock and bin limits without locking the other units of the bin, a move posts one transfer per item and lot; `stock_quants`, `wms_load_units` and `wms_cross_dock_orders` carry a `LockVersion` column and the schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.
- WMS (T1-40, 9 of 14): pallet builds read closed parcels of packing sessions, which the packing workbench (T1-44) now creates; two concurrent builds could take the same parcel; pallet limits are the previous implementation defaults (800 kg, 180 cm, 85 percent) and are not configurable; shipment and tracking numbers are counted from the existing shipments, so a concurrent request fails on the unique index; the PDF shipping label has a plain Code 128 barcode drawn by a small writer (no HTML layout); adjustments, receipts, issues and transfer orders that do not go through the stock transfer executor still ignore count freezes and closed periods; merging a unit that holds nested units into a non carrier is refused; shipment cancel and manifests come with T1-41; the schema comes from `EnsureCreated`, so an existing database must be recreated; tests written, not run.
- WMS (T1-41, 10 of 14): the sync log, conflict list and manual resolve routes (T1-42) and the inventory count scan burst (T1-43) are not part of this slice; a pushed event only supports the `commit` operation; GS1 element labels are not translated; scanning a purchase order creates and posts a goods receipt as one intact package (it may stay pending on a tolerance or quality rule); sealing from the packing flow does not write the gross weight to the notes; a transfer move stays inside one warehouse and a transfer shipment ships the whole order; the PDF manifest is plain text lines (the table exists only in the HTML format); the pull snapshot caps transfer orders at 50 and filters items in memory, and the scanning overview is computed in memory; the manifest number is counted per company, so concurrent closes can conflict; a refused online commit is recorded as a scan event but not in the sync ledger.
- WMS (T1-42, 11 of 14): the picking task execution routes (start, scan, confirm, short, skip) are T1-43; the wave pick list is computed on read; unit and HTTP integration tests are written but have not been run (CI only).
- WMS (T1-44, 13 of 14): the previous implementation `TransactionLock` around scan, close and parcel changes is not reproduced, so two operators scanning or closing the same order at once could both succeed (the second close is refused once the first has finished); a `format` other than the documented ones is a 422; the label sender is the constant "Fattura Facile" until the company profile carries a ship-from address; an order packed without a wave is issued from the bins the allocation planner offers after its holds are released, a wave order from the staging bin of the wave; the ZPL label is a simple 4x6 layout and the PDF label and packing list come from the small PDF writers (no HTML layout, no carrier API: the tracking number is only stored when a carrier sets it); the number of a deleted parcel can be reused; the model change (new columns of `wms_packing_sessions`, `shipment_parcels` and `shipment_parcel_items`) has no migration, like the neighbouring slices; unit and HTTP integration tests are written but have not been run (CI only); the VLM bridge is T1-45
- WMS (T1-45, 14 of 14): the transport to the real vertical lifts is not ported: `LoggingVlmGateway` only logs, accepts a request when the lift has a gateway endpoint (no endpoint behaves like an unreachable gateway) and knows nothing the callback does not tell it, so a request stays `dispatched` until the callback or an operator closes it, and `poll` returns the state it already has; the per-lift `settings` (paths, operation and status words) are validated and stored but nothing reads them; the callback URL is the path `/api/v1/wms/vlm/callbacks/{id}` (there is no public base URL setting); starting a pick task sends its lift stops inside the transaction of the start (the command is transactional), so a real transport must not block; there is no `TransactionLock` or row lock around the status changes of a request, so two simultaneous callbacks could both apply; `last_error` and `error_message` kept by the bridge are English; the model change (tables `wms_vlm_devices` and `wms_vlm_requests`) has no migration, like the neighbouring slices; unit and HTTP integration tests are written but have not been run (CI only). With this slice the module has its 203 routes, none left unported.
- Treasury (T1-75, 5 of 11): Ri.Ba. batches, reconciliations, cash pools and intercompany fundings are tenant scoped only (no `company_id`); the CBI flat file follows the public ING addendum to CBI-RIB-001 and has not been tested with a bank; a customer without an IBAN gets the placeholder `-` on its payment line; the unpaid fee is posted only when the bank account is linked to the ledger; auto-reconcile ports pass 1 (payment lines) only, pass 2 (open receivable collections) belongs to the collections slice (T1-80); `statement_number` is accepted by the statement import but not stored; unmatching a line does not reset a cleared payment line; the audit ledger and events are not written; working capital does not derive inventory (zero) and cash pools have no CRUD route yet.
- Treasury (T1-76, 6 of 11): the open banking consents, payments and sync runs, the FX positions and the bank FX revaluations are tenant scoped only (no `company_id` except the one echoed on a position); the real providers (PSD2, blink, Fabrick) are not ported, only the `refused` default and the `local` and `sandbox` simulators (`OpenBanking:Driver`, never usable in production), so a sandbox or demo tenant is not forced onto the simulator either; `open-banking/payments` needs no payment approval beyond refusing a blocked supplier invoice; the scheduled statement pull (`SyncOpenBankingCommand`) is not ported; the flow messages of the payment rules are English only; the CBI file is the pain.001.001.03 with the CUC as initiator id, not the full CBI envelope; the scadenzario lists the F24 deadlines of the calendar but not the F24 delegations (T1-77), and reads the receivable and payable open items; the FX revaluation posts no `FXAdjustmentCalculatedEvent`; unit and HTTP tests written, not run.
- Treasury (T1-77, 7 of 11): the F24 delegations, lines and credit register are tenant scoped only; the tax codes are a fixed catalogue in the domain, not the `f24_tax_codes` table; the legal interest of the ravvedimento is the one sent or 2.50 (the `f24.legal_interest_percent` company preference is not ported); the CBI file follows the previous implementation fixed width layout, which is not certified by CBI or the Agenzia delle Entrate, and the PDF is a tabular working paper, not the official form; the Entratel export, submission, quietanza (and its receipt), rejection, reopening, settlement postings and the credit register writes are T1-78, so no delegation reaches `submitted`, `settled` or `rejected` yet and `used_amount` is never increased. Differences from the previous implementation: the prefill picks the VAT settlement by the end of its period (so the December and fourth quarter ones are proposed in January) and its due date is the 16th of the requested month; generate returns any non editable delegation unchanged.
- Treasury (T1-78, 8 of 11): the Entratel flow follows the previous implementation fixed width layout (supplier code `FATTFACILE`), not certified by the Agenzia delle Entrate; the F24 ledger accounts are the banking preferences `ledger_defaults.f24_*_account_code` and have no default, so the quietanza is refused until they are set; a line linked to a VAT or withholding settlement pays the whole settlement whatever the amount of the line, and a settlement already paid is skipped; the quietanza and the signed mandate are stored on the local file system (`Treasury:Storage:Directory`) without content sniffing or antivirus; the status changes take no row lock, only the `Idempotency-Key` and the per source posting protect retries; SDD mandates are tenant scoped only, the customer and the creditor account are not checked to exist, and the consent log is append only by convention (no database trigger); returns are not ported yet (T1-81), and nothing marks a mandate as final, nor runs the expiry on a schedule; unit and HTTP tests written, not run.
- Treasury (T1-79, 9 of 11): no mail transport is configured (`UnavailableSddPreNotificationMailer`), so an e-mail advance notice is recorded as `failed` and only the `document` channel yields a valid notice; the SEDA pain.009/010/011 files follow the previous implementation element layout and are not validated against a schema, nothing transmits them, and pain.012 answers are imported by hand; the SDD batches, notices and SEDA messages are tenant scoped only; the settlement books the receivable and the bank ledger but records no payment on the invoice itself, needs the ledger default `sdd_receivables_account_code` and takes no row lock (only the `Idempotency-Key` and the per debit ledger source protect retries); the preparation and the export are not locked against concurrent batches on the same receivable; a one-off mandate already used is no longer collectable, but two receivables of it can still enter one batch; a cancelled export restores the mandate counters and the pending amendment; T1-79 also fixes two T1-77 DI failures that stopped the Web API from starting in Development: the host now renders tabular PDFs as plain text lines (`SimpleTabularPdfRenderer`, the Syncfusion renderer stays on desktop), and the F24 prefill proposes no payroll lines on the Web API, which has no payroll store; unit and HTTP tests written, not run.
- Treasury (T1-80, 10 of 11): nothing creates `receivable_collections`, so the collection routes work on rows only a later integration will write; a receipt of a collection without an invoice books nothing (no customer ledger entry and no collection event); the smart reconciliation does not match the SCOR reference of the invoice QR data (only the QR reference of the invoice and, for suppliers, the references of the batch payments), takes the tolerances from the tenant preferences and not from the bank account, and a posting the ledger refuses fails a whole auto-apply run instead of leaving that line open; the exchange difference is posted in the currency of the bank account and needs `ledger_defaults.fx_realised_gain_account_code` / `..._loss_...`; manual exchange rates are tenant scoped only (global rates with no tenant are not visible), the rate list and export have no rate alerts, and `rates/sync`, `sync-runs`, `exposure`, the currency settings and the FX revaluations are left to T1-81.
- Treasury (T1-81, 11 of 11): the SNB and ESTV rate feeds are not connected (their runs fail with an error) and the ECB run is executed inside the request, not queued; the SDD return and fee ledger labels use the locale of the request, the SDD returns book in euro only and the pain.002 import needs the debit end-to-end id; the unrealised exposure and the revaluation read the open items, the bank accounts and the cash registers with a ledger account and use the mid rate when no closing rate exists; the revaluation journal labels are in English; no audit ledger or event is written for a revaluation, a return or a settings change; the settings and the rate runs are tenant scoped only; unit and HTTP tests written, not run.
- `app-v1-auth-and-security` (slices A5, A5b, A5c) is ported except for the items below. Where an external transport is
  missing the code uses an abstraction with a documented default:
  - Second factor: the push endpoints (`two-factor/challenge/push`, `.../push/status`, `push/enable`, `push/pending`,
    `push/{id}/decision`, `DELETE push`) are not ported (only `IPushChallengeGateway`, default "never approves", and the
    verifier exist); `two-factor/challenge/webauthn/options` and the `webauthn` answer are not ported (passkeys sign in
    directly instead of acting as a second factor); `GET /auth/two-factor` still lists only `totp` in `methods`; the
    account-level lockout counter on failed second-factor answers is not ported (only the per-challenge exhaustion).
  - Single-node defaults: `ITwoFactorChallengeStore`, the one-time code store, `ISsoStateStore` and
    `IPasskeyCeremonyStore` keep their state in `IMemoryCache` (lost on restart, not shared between nodes: register
    distributed implementations for a cluster). `LoggingAuthMailer` and the default `ISmsSender` discard the messages
    (never logging a token or code) until a transport is registered.
  - SAML: sign-in is switched off: `ISamlResponseValidator` defaults to `UnavailableSamlResponseValidator` (503
    `saml_validation_unavailable`); XML signature validation, signed AuthnRequests (the stored SP private key is unused)
    and a real single logout (`slo` only acknowledges with 204) are not implemented.
  - SSO (OIDC): `auth/sso/exchange` (the one-time code hand-off), `auth/sso/{provider}/redirect` and the IdP logout URL
    in the logout answer are not ported (logout stays 204 instead of the legacy 200 with `idp_logout_url`);
    `callback` signs in directly, there is no second-factor step after SSO.
  - SCIM: the 300 requests/minute limit is not applied (only the global limiter); PATCH supports `add`, `replace` and
    `active` but not `remove` on user attributes, the enterprise extension, `sort`, `bulk` or filters other than `eq`;
    only create conflicts write failure rows to the provisioning log; a user can belong to one group role at a time
    (groups are role mappings, there is no membership table); renaming a group by PUT is ignored.
  - Passkeys: the `webauthn_credentials` table is used without its `tenant_id`; the Identity `user_passkeys` table stays
    unused; no lockout or IP/country restriction is applied at passkey login; the real `Fido2PasskeyService` is only
    exercised through a fake in the HTTP tests.
  - Registration: only the countries whose tax identifier is verified (IT, CH) can register; the terms and privacy
    acceptance timestamps are not stored; Identity `/register` is unreachable (shadowed by the legacy route).
  - Invitations: only preview and accept exist (the creation, resend and revoke endpoints belong to settings users);
    the legacy segregation-of-duties check is not applied and the invited modules are stored but not turned into
    permissions.
  - `security/pii/unmask`: no module masks fields yet, so the default `EmptyPiiFieldReader` exposes no entity type
    (every request is a 422, like an empty `field_encryption.models`); the granular `privacy.pii.unmask` and
    `audit.view` permissions are not enforced (module `audit_trail` only).
  - `EfRepository.ListAsync` and `Query()` are `AsNoTracking`: a handler that changes an entity it read with them must
    call `repository.Update(entity)` (done in every Iam handler; keep it in mind for new ones).
  - The IAM tests (unit, HTTP and infrastructure) were written without being run locally: execution is delegated to CI.
- Mail is sent through `IAuthMailer`; the default `LoggingAuthMailer` only logs (never the token) until a transport is
  registered. `IBreachedPasswordChecker` defaults to `NullBreachedPasswordChecker` (no breached-password lookup).
- The remaining business modules are not migrated yet (this foundation covers identity,
  tenancy, companies/branches, RBAC and translations). Module `app-v1-core` is ported slice by slice: `alerts`,
  `settings/document-templates`, `settings/tenant` (GET and PUT), `settings/preferences` (GET and PUT per group),
  `settings/users`, `settings/document-quota`, `settings/exchange-rates/sync`, `catalog` (brands, categories,
  customs TARIC codes, free trade agreements, payment terms, price lists, units of measure) and `crm` (contacts,
  clients, suppliers, addresses, persons, fiscal verification and lookup, hierarchy, overview, statement, statistics,
  portal settings), `settings/branches` (warehouses, see below) and the two `privacy` suites (`/settings/privacy/*` and
  `/privacy/*`, see below) are done (slice A4). The remaining `app-v1-core` endpoints belong to later phases, see
  "Unported `app-v1-core` endpoints" at the end of this list.
- `settings/branches` (slice A4) lists the `warehouses` of the tenant (legacy `SettingsController::branches`, not the company
  branches of `GET /branches`): grid protocol ordered by name, up to 200 rows per page (the legacy backend allowed 1000), message
  "Branches and operational locations", no module guard. `Warehouse` is the master data only (code, name, JSON address,
  primary and active flags, type, picking strategy, owner contact, city, postal code, country, legal owner); there is no write
  endpoint and no stock level or movement. The tenant-owned warehouse check (legacy `tenantOwns('warehouses')`, 422 on
  `warehouse_id`) now replaces the former refuse-everything stubs on `GET sales/orders/{id}/availability` (echoed in the
  answer), `POST sales/orders/{id}/reserve`, `POST sales/returns` (stored on the return), `POST sales/returns/{id}/receive`
  (stored on the return), `POST sales/orders/{id}/delivery-notes` and `POST sales/quotes/{id}/delivery-note` (stored on the
  note). Stock effects stay deferred: availability still reports every line as not stock relevant; `reserve` resolves the
  named or the first active warehouse (422 on `warehouse_id` when the tenant has none) and then returns the order with
  nothing reserved, as the legacy backend does for lines without inventory tracking; receiving a return and shipping a note move no
  stock.
- `settings/preferences` validates with an in-code schema (`PreferenceSchemas`): error messages are English, not
  the legacy backend's localized validation messages. `invoice.default_payment_term_id` must reference an existing payment term (422 otherwise). The `preferences` and `security` keys of `Tenant.settings` are owned by the
  preferences endpoints and ignored by `PUT /settings/tenant`.
- `GET /settings/document-quota` counts usage through `IDocumentUsageCounter`; `EfDocumentUsageCounter` counts the
  invoices dated in the year (proformas excluded) and the `commercial_documents` of the fiscal year, defined exactly as in
  legacy `DocumentQuotaService::usedPoints`: the point-of-sale fiscal documents (`commercial_documents`, a minimal mapped
  entity) of the tenant with `fiscal_year` equal to the year and `document_type = 'sale'`, soft-deleted rows included (the
  quotes, orders and delivery notes do not count). The POS slice that writes those rows is not ported. `settings/users` always reports
  `custom_role_id: null` and `team_ids: []` (custom roles and teams are not ported). `max_users` and `max_custom_roles`
  are mapped on `Tenant` but not enforced yet.
- `POST /settings/exchange-rates/sync` reads the ECB daily feed (`ExchangeRates:Ecb` options: `Url`, `TimeoutSeconds`,
  `BackoffMilliseconds`), retries with backoff and answers 502 `exchange_rate_feed_unavailable` when it stays down.
- `PUT /settings/tenant` locks the country once the tenant has posted accounting data: `EfPostedAccountingChecker` (slice B3e,
  replaces `NoPostedAccountingChecker`) looks for any invoice, passive invoice or journal entry of the tenant.
- The `Tenant` entity maps the editable billing profile (bank details, QR-bill options, SDI code, PEC, customs numbers,
  EORI, `settings`) and the SDI channel, mailbox, gateway secret and Ade columns (slice B6b); `sdi_pec_last_uid` is not
  mapped yet (nothing reads the certified mailbox).
- A null on a mandatory tenant column (`name`, `legal_name`, `default_currency`, `default_reference_type`,
  `qr_bill_perforation`) leaves the value unchanged, where the legacy backend would fail with a database error. The tax regime
  (`regime_fiscale`) and the ENASARCO agent type live inside the free-form `settings`, as in the legacy backend.
- Alert targets: `contact`, `quote`, `sales_order`, `delivery_note` and `invoice` targets are all checked against the
  rows of the tenant (404 when missing) by `EfAlertTargetLookup`; nothing is deferred any more.
- `sales/quotes` (sub-slice A2a) is done: list (GridQuery plus `status`), create, show, update (PUT and PATCH),
  delete, expire, revise and signature. The shared building blocks (`DocumentTotalsCalculator`, `DocumentStatusMachine`,
  `IDocumentSequence`, `IDocumentEventRecorder`, `ITenantCalendar`) are reusable by orders, delivery notes and
  invoices. Conversions (`convert-to-order`, `delivery-note`, `invoice`) validate the quote and then call
  `IQuoteConversionGateway`; `DefaultQuoteConversionGateway` (registered with `TryAdd`) creates a real sales order for
  `convert-to-order`, a real issued delivery note for `delivery-note` and creates a real issued invoice for `invoice`. Quotes have no `company_id`; custom fields, the approval
  workflow, signature requests and `warehouse_id` validation are not ported. `quotes.position` (line order) is an extra
  column, `subtotal` and `discount_amount` are stored, "today" comes from the `company.timezone` preference (UTC when
  absent), document numbers come from an atomic counter update without explicit row locking and validation messages
  are English.
- `sales/orders` (sub-slice A2b) is done: list (GridQuery plus `status`, with `items_count`), create, show, update (PUT
  and PATCH), delete, `confirm`, `cancel` and the cross-order `sales/order-lines` list (`contact_id`, `product_id`,
  `open`). Numbers come from the gapless `sales_order` series; the state machine, line locking (delivered, invoiced,
  reserved or closed orders) and the delete guard (delivered or invoiced quantities) follow the legacy backend. Converting a quote
  creates the order dated today on the company calendar, due in 30 days, priced from every quote line and confirmed;
  the quote ends accepted with `converted_to_order_id` (422 on the field `quote` when it was already converted). Not
  ported yet: the credit check, declaration of intent and blanket agreement hooks of the
  confirmation (an order is confirmed with `credit_status` `not_checked`; `credit_hold_id` is null and `holds` empty),
  stock reservations (`availability` and `reserve` exist as documented stubs, see sub-slice A2e; cancelling only marks
  `inventory_status` as `released`), the credit, ATP, blanket-agreement and branch columns of `sales_orders`,
  custom fields and the audit log table of orders (events go to `document_events`). `sales_order_items.position`
  (line order) is an extra column and `quantity_delivered`, `quantity_reserved` and `quantity_invoiced` are written by
  the delivery, stock and invoice slices (`SalesOrderItem.SetFulfillment`). Deleting an order keeps its lines stored
  (soft delete of the header only, as in the legacy backend) and the lines list hides them. Validation messages are English.
- `sales/delivery-notes` (sub-slice A2c) is done: list (GridQuery plus `billable`, newest document date first), show
  (the unit price and tax rate of the lines are left out when `show_prices` is false) and delete of a draft (the
  quantities go back to the order lines, `fulfillment_status` follows; an issued note answers 422 on `status`, an
  invoiced one 403, a shipped or closed order 422). Notes are created by `POST /sales/orders/{id}/delivery-notes`
  (`lines` maps an order line id to the quantity, every open quantity when omitted; each quantity must fit the open
  quantity of its line, else 422 on `lines`; a line of another order is 422 on `items.{n}.sales_order_item_id`; an
  order that is a draft, on hold or closed is 422 on `sales_order_id`) and by `POST /sales/quotes/{id}/delivery-note`
  (every quote line, the quote ends accepted, the transport `notes` win over the quote notes). Both create the note
  numbered on the gapless `delivery_note` series, dated today on the company calendar, and issue it at once (status
  `issued`, shipping status `dispatched`, `shipped_at` now, `departure_time` of the request else the local time of the
  tenant); a note of an order grows `quantity_delivered` of its lines and moves the order to `in_fulfillment`
  (`partial`) or `shipped` (`fulfilled`) and the open rest stays as the backorder; the timeline records
  `delivery_note_created` on the order and `converted_to_delivery_note` on the quote. Deferred: stock movements and
  reservations of the inventory module (the goods never leave a warehouse here, `warehouse_id` is only checked to be a
  warehouse of the tenant and stored), the credit check before issuing, the batch and serial compliance
  checks and the dispatch domain events, the order progress refresh of the fulfillment service, the PDF, e-mail and print template of notes, the granular
  `delivery_notes.*` permissions (access follows the `invoicing` module like orders), the logistics columns of
  `delivery_notes` (carrier master data, transfers, incoterms, signatures, SDI fields, custom fields) and the batch,
  serial and bin columns of the lines. `delivery_note_items.position` (line order) is an extra column; quantities are
  checked without row locking, so two concurrent shipments of the same order can race. Validation messages are English.
- `sales/invoices` (sub-slice A2d) is done: list (GridQuery plus `payment_status`, `jurisdiction` and a `search` over
  number and contact), create, show, update (PUT and PATCH: notes, locale, due date), delete (proformas and unpaid
  drafts only), `convert-proforma`, `GET` and `POST` `payments`, `POST /sales/quotes/{id}/invoice`, `POST
  /sales/orders/{id}/invoice`, `POST /sales/orders/{id}/deposit-invoice` and `POST /sales/delivery-notes/{id}/invoice`.
  Invoices are issued at once (`posted`), numbered on the gapless `invoice`, `credit_note` or `proforma` series; a
  proforma stays a draft; a credit note is settled as paid and cannot credit more than the related invoice. Payments
  never exceed the outstanding amount (split payment closes at the net amount); order billing status and
  `quantity_invoiced` follow the invoices, a deposit invoice is split by VAT rate and deducted on the final invoice.
  Not ported: withholding, cassa and the SDI/PA fields (read-only columns; stamp duty and ENASARCO are computed since
  B6e), ledger posting, exchange-rate freezing beyond the stored rate, the application of a credit note to its
  original invoice, e-mail and PDF. `invoices.position` style extras: `invoice_items.position` is an extra column.
  The SDI, QR-bill, customs, readiness and reminder routes of the invoices are ported in B6f (see below).
  `Sales.DeliveryNotes`
  was missing from the registered MediatR namespaces and is now listed with `Sales.Invoices`; the A2e namespaces
  (`Sales.Kpis`, `Sales.PaymentImports`, `Sales.Pricing`, `Sales.Returns`) are listed too.
- `sales` leftovers (sub-slice A2e) are done: `discount-policies` (index, store, show, update, destroy; writes need the
  owner, admin or sales_manager role, else 403), `GET sales/pricing/price`, `GET sales/kpis`, `GET sales/backorders`,
  `sales/returns` (index, store, show, `approve`, `reject`, `cancel`, `receive`, `credit`; approve and reject are
  manager-only, credit issues one credit note on the original invoice) and `sales/payment-imports` (index, show,
  `POST` upload of a camt.053 or camt.054 file, manual `match` of a line). Documented stubs and gaps: products and customer groups are
  not migrated, so `GET sales/orders/{id}/availability` reports every line as not stock relevant and fully available,
  `POST sales/orders/{id}/reserve` validates the order and the warehouse and reserves nothing (the stock is not ported), a
  discount rule `customer_group_id` is refused (422), and a product that no price list prices gets list price 0 with
  source `none` (the product sale price, the margin guardrail and the pricing trace are not ported). Returns do not
  move stock when received. Payment imports match an open invoice only when its number appears in the remittance text or
  the reference of the credit (the QR-bill reference is stored on the invoice since B6f but the matcher does not use it
  yet, and the eBill resolvers are not ported); a credit in another currency or above the outstanding amount stays unmatched with a note; the fee the bank
  withheld is booked as a separate `bank_fee` payment; receipts are booked in the ledger since B3p1.
- `purchases` (sub-slice A3) is done: `purchases/orders` (index, store, show, update, `confirm`, `receive`),
  `purchases/goods-receipts` (index, show), `purchases/requests` (index), `purchases/cost-rules` (index, store, destroy),
  `purchases/supplier-invoices` (index with `supplier_id`, `document_type` and `payment_status`, show, `lines`,
  `cost-account`, `lines/{id}/competence`, `mark-paid`), `purchases/passive-invoices` (index, `receive-xml`, `import-sdi`
  with the `X-Deprecated` and `Link` headers, `scan-qr-bill`, `{id}/self-invoice`) and `purchases/export-pain001`: 24
  endpoints, gated by the `procurement` module plus `ledger` (cost rules, cost account, competence) or `treasury` (export,
  mark-paid) as in the legacy backend. Orders and receipts are numbered on the gapless `purchase_order` and `goods_receipt` series;
  receiving fills every open quantity when `lines` is omitted. `receive-xml` reads FatturaPA (DTD prohibited), matches or
  creates the supplier by VAT number, returns documents already received (hash over supplier, type, number, date and total,
  soft-deleted rows included) as duplicates and stores TD04 as credit notes; the self-invoice is a regular issued invoice on
  the `self_invoice` series (`invoices` gained `document_type`, `source_passive_invoice_id` and `vat_nature`; the receivable is
  0; `InvoiceIssuer.IssueAsync` gained an optional `series`). Deviations: the three legacy lists (orders, requests,
  passive-invoices) use the standard grid envelope where the legacy backend nests the paginator in `data`; dates are plain dates
  (the legacy backend emits ISO datetimes); `per_page` follows the grid (1 to 200, default 25) instead of 5 to 100 and 15; a purchase
  order answers a supplier summary (`id`, `name`) instead of the full contact, requests have no `user` relation and order lines
  have no discount; cost rules are soft-deleted (the legacy backend hard-deletes) and listed as a plain array. Stand-ins and gaps:
  the cost account must exist in the chart of accounts (since B3p3); `export-pain001` validates the request and then answers 503 `payment_file_export_unavailable`
  (`UnavailableSupplierPaymentFileExporter`, the treasury module is not ported; its response shape is inferred); not ported:
  the ledger postings (passive invoice posting, cost reclassification journal entry, payment ledger; booked in later slices, the payment ledger since B3p1), the SDI envelope
  record, the three-way match and the approval, compliance and eligibility gates (every document is `not_required`, so the
  payment-blocked branch is unreachable through the API), the stock movement of a receipt, the full `user` and supplier
  relations of orders and the `AuditSensitiveAccess` audit on the passive-invoices list. `Application.Purchases` is listed in
  the registered MediatR namespaces. Validation messages are English.
- `catalog`: customs TARIC codes and free trade agreements are shared reference data and, as in the legacy backend, writable by
  any authenticated tenant user (no module guard); restrict them to a platform role if that is not intended. Units and
  payment terms are global (null tenant) or tenant-owned; global rows are read-only for tenant users (403). Deletes are
  soft deletes with filtered unique indexes, where the legacy backend hard-deletes. Translation tables of categories, units and
  payment terms are not ported, and null entries of locale maps are dropped. Validation messages are English.
- `catalog` stubs: `PriceListItem.product_id` is not checked for existence (`DeferredProductLookup`, registered until
  products are migrated). `contact_id` of `GET /price-lists/resolve-price` is validated against the contacts and the
  price list assigned to the contact is used first (`ContactPricingLookup`).
  `GET /payment-terms/{id}/schedule` and `GET /price-lists/resolve-price` follow the contract inferred from the legacy
  spec (due = base date + days, optionally moved to month end, last entry absorbs rounding; discount cascade
  MULTIPLICATIVE/ADDITIVE, rounding NONE/SWISS_005/HALF_UP_001).
- `crm`: the legacy spec of `SaveContact`, `ContactAddress::TYPES`, `ContactPerson::ROLES` and the contact grid columns
  is not in the migration documents, so they are inferred from the model (address types billing/shipping/registered/other,
  person roles owner/accounting/purchasing/sales/technical/legal/other, the first address of a type and the first
  person become default/primary, deleting the default/primary promotes the oldest remaining one). Besides the fields
  of the form requests, contacts also accept `vat_number`, `fiscal_code`, `uid_number`, `eori_number` (normalized: no
  spaces, dots or dashes, upper case), `sdi_code`, `pec`, `default_incoterm`, the public sector flags,
  `ebill_opt_in_preferred`, `price_list_id`, `payment_term_id`, `parent_id` (loop-checked) and `hierarchy_type`.
  `iban`/`qr_iban` are stored and returned in clear text: the field policy masking (`maskedFor`), encryption at rest and
  the blind indexes are not ported, nor are custom fields, GDPR restriction/anonymization, duplicate-detection columns,
  the IPA/NSO and e-bill verification flows (the columns are mapped read-only). Deletes are soft deletes.
- `crm` external services: `POST /crm/fiscal/lookup` and `POST /crm/contacts/{id}/fiscal/verify` only normalize the
  identifier and check its format and check digit (Italian VAT, Swiss UID) through `IFiscalRegistryLookup`
  (`FormatFiscalRegistryLookup`, source `format_check`); register a VIES/Zefix-backed implementation to query a registry.
  `crm.fiscal.lookup` is a read-only-safe route (`Tenancy:ReadOnlySafeRoutes`). The statement, statistics and overview
  read their figures from `IContactLedger` (`EfContactLedger`: issued invoices, credit notes and payments of the tenant)
  and `POST /crm/contacts/{id}/statement/email` sends through `IStatementMailer`, whose default
  (`UnavailableStatementMailer`) answers 503 `statement_mail_unavailable` because the platform has no mail transport yet.
- Privacy compliance (`/api/v1/settings/privacy/*`, 34 endpoints, module `system`, slice A4): breaches (list, report,
  show, `contain`, `notify-authority`, `notification-not-required`, `notify-subjects`, `close`), data subject requests
  (list, register, show, `verify-identity`, `start`, `complete`, `reject`, `extend`, `export`, `execute-erasure`),
  portability dossier, data map, privacy settings (`dsr_deadline_days`, stored in `Tenant.Settings["privacy"]`, a key reserved
  from `PUT /settings/tenant`), sensitive access logs, processing activities, retention policies, suggestions and runs, and
  sub-processors. Data subject requests, erasure and exports cover only contacts, contact addresses and persons plus their
  linked quotes, orders, delivery notes, invoices and returns, because those are the only personal-data entities in this API.
  Erasure anonymises rows under statutory retention (recent invoices) and reports them as legal holds.
- Privacy governance (`/api/v1/privacy/*`, 25 endpoints, module `system`, slice A4): breaches (index, store, active-countdown,
  update, notification-dossier), consents (hash-chained ledger: index, store), DSAR (index, store, show, `download-package`,
  `execute-erasure` with `dry_run`, `extend`, `generate-package`, `verify-identity`), retention rules (index, `run-now`,
  `runs`, update) and the ROPA register (index, store, `export`, `seed-defaults`, update, destroy). DSAR erasure, export and
  fiscal-lock checks cover contacts and invoices only; employees, candidates, leads and the other subject modules are not
  ported yet and return empty results. `GET /privacy/ropa/export` answers 503 until a PDF/XLSX renderer implements
  `IRopaRegistryExporter`; DSAR packages are zip files under `Privacy:Governance:ArtifactDirectory` and consent identifiers
  are HMAC-hashed with `Privacy:Governance:IdentifierHashKey` (falls back to the tenant id). The retention purge applies the
  rule catalogue to the ported entities only. The two privacy suites are separate in the legacy backend (different tables and models)
  and are kept separate here.
- `invoicing` and `sales-bounded-context` (slice B1, first pass; the sales documents were already ported under
  `app-v1-core`). Ported, all under `/api/v1/invoicing/*` (module `invoicing`, numbering series `invoicing_settings`):
  `numbering-series` (index with grid and `document_type`/`fiscal_year` filters, `document-types`, store, update),
  `declarations-of-intent` (index with `contact_id`/`direction`/`year`, store, show, `summary?year=`, update, destroy; the
  ceiling cannot be lowered below the consumed amount, a consumed declaration cannot be deleted, protocol
  `^\d{17}[-/]\d{6}$` unique per direction), `credit-notes` (store on a posted invoice, `{id}/apply` to an open invoice of
  the same customer and currency) and `debit-notes` (store). Assumptions where the legacy specs are silent: the prefix of a
  series matches `^[A-Za-z0-9._/-]{1,20}$`; a series that already handed out a number (`in_use`, that is `last_number > 0`)
  refuses a new prefix or padding and a lower next number (422 `numbering_series_in_use`), moving the next number forward
  stays possible; `summary` answers `{year, received, issued}` with `count`, `plafond_amount`, `consumed_amount` and
  `residual_amount`; a debit note is a posted `standard` invoice linked through `related_invoice_id`, on the invoice series,
  due 30 days after its date unless `due_date` is sent; a credit note and a debit note copy currency, exchange rate,
  jurisdiction, split payment and reverse charge from the original; a credit applied to an invoice is stored in
  `invoice_credit_applications` (column `original_invoice_id` holds the target) and counts as collected, so the payment
  handler now adds it to the payments (`RecordInvoicePaymentCommandHandler`).
  Slice B1b adds, under `/api/v1/blanket-agreements` and `/api/v1/invoicing/*`: `blanket-agreements` (9: index with grid,
  `contact_id`, `status` and `expiring_within_days`, store as a draft, show, update of a draft, `activate`, `suspend`,
  `close`, `renew` (a new draft linked to the old one) and `call-off`, which creates a draft call-off sales order whose
  lines are linked to the agreement lines and which consumes the agreement at once (`called_off_*`, the agreement becomes
  `exhausted` when nothing is left) while cancelling the order gives the quantity back; amounts truncate to four decimals like legacy bcmath), `billing-plans` (6: index with grid,
  `sales_order_id` and `status`, store, show, `cancel`, `items/{itemId}/invoice` and `run`; items are shares of the net total
  of the order split over its VAT rates, the plan is refused once part of the order is invoiced and an order with an active
  plan cannot be invoiced by quantities), `invoices/from-order/{orderId}` (optional partial `lines`, down payments deducted
  only when the invoice closes the order), `invoices/from-delivery/{id}`, `orders/{orderId}/down-payment-invoices`
  (`percentage` XOR `amount`), `invoices/deferred` (one to 200 delivery notes of one customer and currency),
  `invoices/deferred-run` (one invoice per customer and currency, refused groups are returned in `errors`), `invoices/{id}/approve`,
  `invoices/{id}/post` and `invoices/{id}/installments`. All of them accept the legacy billing overrides (`date`, `due_date`,
  `notes`, `payment_method`, `payment_terms`, `bank_name`, `bank_iban`) where the spec has them. Issuing an invoice now
  freezes its exchange rate (stated rate, otherwise the latest rate within five days, direct, inverse or crossed through EUR;
  422 `exchange_rate_missing` when none exists and the currency is not the tenant default currency), consumes the ceiling of
  the declaration of intent named by `declaration_of_intent_id` (422 when it is not the customer's, revoked, not covering the
  date or too small; a credit note gives the net back) and fixes the payment schedule of the payment term in
  `invoice_installments`. Stubs and gaps of B1b: nothing posts to the general ledger (slice B3), so `post` only runs the
  emission; the TD24 document type of deferred invoices of an Italian company is not stored; `call-off` prices every line
  at the contract price even in the `spot_price_with_discount` mode (the pricing engine is not wired into it); the deferred
  delivery notes sent on approval cannot be told apart (no transport reason code), so the on-approval refusal does not
  exist; the credit-note reduction of the installments, the declaration coverage check on order confirmation, the automatic
  choice of the declaration from the customer and the date (VAT engine) and the nightly `expireOverdue` of blanket
  agreements are not ported; deleting a call-off order does not give the quantity back (only cancelling does); `renew` does
  not check the status of the source agreement; a call-off line that states both quantity and amount uses the quantity;
  updating the total of a value-based agreement without sending lines is ignored, as in the legacy backend. Stubs elsewhere: nothing
  posts to the general ledger (slice B3), the credit note application writes no journal entry. NOT ported yet (to do, in
  this order):
  the credit management group (`customer-credit/*`, `customer-ledger/*`, `receivables/*`: aging, allocations and their
  reverse, credit-check, credit-limits, overrides, risk, statement incl. pdf/xlsx/send, unreconciled-payments, dashboard,
  dso, items, dispute, provision incl. post and rates, 28 endpoints; the calculators already live in `Domain/Receivables`
  for the desktop client), the commissions group (`commission-settings`, `commission-statements` incl. approve, paid and
  post, `commissions/accrue`, `sales-targets`, `sales-targets/attainment`, `sales-teams`; they need the not yet migrated
  `sales_representatives`), `reports/receivables-aging`, `reports/sales-register`, the invoicing module's own document routes that the
  `sales/*` endpoints do not cover (`invoicing/quotes` with `submit-for-approval`, `approve`, `accept`, `reject`, `convert`;
  `invoicing/orders` with `approve`, `cancel`, `reserve`; `invoicing/delivery-notes` with `confirm`
  and `dispatch`; `invoicing/invoices` index, store, show; and `/api/v1/sales-orders` incl. `atp-check`, `backorders`,
  `create-ddt`, `credit-release`, `generate-replenishment`, `reevaluate-atp`) and the whole `sales-bounded-context` module
  (about 45 endpoints: commissions,
  cpq-configurations, ddt-invoices, dossiers, franchising-affiliates, gdo-rebates, leads, marketing-campaigns, opportunities,
  orders, portal-transactions, pricing-guardrails, quotes, reverse-returns, subscriptions, surveys, tenders, van-routes,
  welfare-conventions). Invoice reminders are ported in B6f.
- Unported `app-v1-core` endpoints (142, all belong to later phases or to modules that are not migrated; none was started in
  slice A4). Stock and inventory (later phase): `GET|POST inventory/products`, `GET|PUT|DELETE inventory/products/{id}`,
  `GET inventory/stock-levels`, `POST inventory/stock-adjustments`, `GET inventory/delivery-notes` and the point of sale
  (`retail/pos/terminals`, `retail/pos/sessions` incl. `close` and `report`, `retail/pos/sales`, 7 endpoints, stock-moving).
  Other modules, per module and count: `service-reports` (11), `subscriptions` (10), `appointments` (10), `field-service`
  (9), `expenses` (9), `loyalty-cards` (7), `audit-logs` and `audit/offline-batches` (8), `automotive` (6), `time-attendance`
  (5), `professionals` (5), `treasury` (4), `rent` (4), `construction` (4), `attachments` (4), `accounting` (4: chart of
  accounts, ledger entries, VAT settlements), `swiss-qr-bill` (3), `sdi` and `webhooks/sdi` (5), `documents/{type}/{id}`
  email, emails and pdf (3), `dashboard` (3), `user/preferences` (2), `tenant/branding` (2), `hr` (2), `foreign-trade` (2),
  `fiscal/vies` (2), `lookups` (1), `health/ready` (1) and `admin/tenants/{id}/document-quota` (1). The sales invoice
  endpoints of phase B6 listed above are unported as well.
- Credit management and receivables (slice B1c) are ported: `invoicing/customer-credit/*` (3), `invoicing/customer-ledger/*` (2),
  `invoicing/receivables/*` (items, allocations, credit limits, overrides, risk, credit check, ledger, statement, aging, DSO,
  dashboard, provision) and `invoicing/reports/{receivables-aging,sales-register}`. Order confirmation runs the credit check
  (`sales.credit_check_mode` block, warn or off; a refused order goes on hold with a `credit_limit` `sales_order_holds` row).
  Receivable items and the customer ledger are synchronized lazily from the invoices when they are read (the legacy backend writes them
  when an invoice is posted). Documented stubs: statement `pdf` and `xlsx` answer 503 `statement_export_unavailable`
  (`ICustomerStatementExporter`), `statement/send` only stores a queued `customer_statement_dispatches` row (no mail
  transport), the provision posting is booked in the ledger since B3p1, and the VAT
  lines of `sales-register` come from the posted journal since B3p3.
  Aging bounds are the defaults 30, 60, 90 and 120 days (there is no `receivables` preference group). Credit write
  endpoints require a credit manager (owner, admin, accountant or sales_manager membership). Validation messages of a few
  credit rules are English only. The legacy `Features/Receivables` commands (used by the CRM insights controller) were left
  untouched and share type names with the new `Sales.Receivables.Credit` namespace.
- The OpenAPI document is not split per API version: `Asp.Versioning.OpenApi` still requires Microsoft.OpenApi 2.x.
- Invoicing slice B1d is done. Commissions (`/api/v1/invoicing` `commission-settings`, `commission-statements` with `approve`,
  `paid` and `post`, `commissions/accrue`, `sales-targets` with `attainment`, `sales-teams`): the ledger accrual is real since B3p1
  and account validation still uses the deferred
  `IChartAccountLookup`. Sales representatives have no create or update endpoint (as in the legacy backend); `invoices.sales_rep_id` is
  read-only; `sales_commissions` has a composite unique index `(invoice_id, sales_representative_id)` (idempotent per representative, multi-agent invoices allowed); a concurrent double accrual rolls back the batch instead of skipping the invoice. Document routes
  (`invoicing/{quotes,orders,delivery-notes,invoices}`): the quote approval workflow engine is not ported (approval is always
  manual: `approval_mode` "manual", `workflow_instance_id` null) and the margin guardrail is enforced on accept only (T1-56), not on approve. Dispatching or confirming a delivery note records the transition only (stock movement, lot/serial traceability and
  the credit block are deferred, as are the granular `delivery_notes.*` permissions). `document_kind` of the invoice list is not
  ported and status, contact and type filters work as grid column filters only. `/api/v1/sales-orders` workspace routes
  `atp-check`, `reevaluate-atp` and `generate-replenishment` are documented stubs (every line is promisable, nothing is stored,
  `replenishment_requests` is not ported); `create-ddt` validates `residual_mode` but always keeps the residual open;
  `credit-release` does not store `credit_approved_*` or an audit trail and does not allocate stock. Still unported from the
  invoicing route list: `sales-orders` index, store, show, update, delete, confirm and cancel (use `sales/orders`).
- Sales bounded context slice B1e is done (`/api/v1/sales-bounded-context`, module `sales_bounded_context`): 19 resources with a
  grid list and a store each (`dossiers`, `leads`, `opportunities`, `cpq-configurations`, `quotes`, `orders`,
  `pricing-guardrails`, `subscriptions`, `ddt-invoices`, `commissions`, `portal-transactions`, `marketing-campaigns`, `tenders`,
  `gdo-rebates`, `reverse-returns`, `van-routes`, `franchising-affiliates`, `surveys`, `welfare-conventions`), the actions
  `quotes/{id}/sign`, `quotes/{id}/convert-to-order`, `pricing-guardrails/{id}/approve-override`,
  `subscriptions/{id}/transition`, `tenders/{id}/convert-contract` and `gdo-rebates/{id}/settle-credit-note`, plus
  `dossiers/{id}/summary`, `config` and `overview` (47 endpoints). Deviations: legacy events and listeners are not ported;
  cross references (`dossier_id`, `sales_order_id`, `related_document_id`) are stored as given without an existence check or
  a foreign key, as in the legacy backend; lists answer with the shared `ApiResponse` grid envelope instead of the raw resource
  collection with the 100-per-page cap; dates are plain dates; the audit trail of a signature uses the fixed address
  127.0.0.1 and the override approver is the fixed name "Sales Director"; `approve-override` accepts a `reason` of at most 500
  characters and needs a commission manager (owner, admin, accountant or sales_manager); converting a signed quote to an
  order can be repeated and creates a new order each time (as in the legacy backend); the QR-IBAN is validated for structure only
  (country, length and the IID range, no mod-97 check beyond the shape); validation messages of the module are English only;
  the texts of `config` come from the translations `sales_bounded_context.{ui,statuses,presets}.*`; the totals of `overview`
  and the pipeline of the dossier summary are summed in memory because SQLite cannot aggregate decimals. The legacy routes
  `quotes/{id}/revise` and `convert-to-invoice` are not registered in the legacy route file and so are not ported. The
  `sbc_*` audit columns (`created_by`, `updated_by`) are not exposed in the response records.
- `app-v1-procurement` (slice B2/W5) requisitions are ported: the v1 routes (`procurement/purchase-requisitions`: index,
  store, show, update (PUT and PATCH), destroy, `budget-preview`, `submit`, `approve`, `reject`, `pending-approvals`,
  `POST convert`, anonymous `one-click-action`) and the legacy routes (`procurement/requisitions`: index, store, show, update,
  destroy, `submit-approval`, `approve`, `reject`, `cancel`). Decisions: approvals follow the tenant approval matrices
  (ordinary by priority, then default, then fallback approver) and fall back to the default delegation tiers (manager from
  0, director from 1000, CFO from 10000.01, mapped onto tenant roles) only when no requisition matrix exists; tier amounts are
  compared without currency conversion; delegations and the line-manager lookup are not ported; four-eyes applies to approve
  and reject. `POST convert` takes `items` (requisition line and quantity) and creates a draft PO (`target_type=po`, one
  supplier) or a draft RFQ (`rfq`), books the converted quantity, links each line (`po_mod_046` / `rfq_mod_045`) and moves
  the requisition to `partially_converted` or `converted`; as in the legacy backend only RFQ lines that stand for one requisition line
  lock their quantity, and a date-only `submission_deadline` (midnight UTC) is moved to the end of that day. The old
  `{id}/convert` and GET one-click routes were removed (not the legacy backend routes). One-click tokens are not issued (no mail
  transport or workflow token store), so every token answers 422 on `token`. The budget gateway is `NoBudgetConfiguredGateway`
  (nothing is ever over budget); no approver mail or push is sent; pending-approvals, approve and reject are guarded by
  `procurement` only (the legacy backend also requires `workflow`). One unified column set replaces the legacy backend's dual legacy/new
  requisition columns (the legacy routes expose `requestor_user_id` and `required_by_date`). The RFQ endpoints
  and the public supplier portal came with slice B2i (below). Gapless numbers use
  `purchase_requisition` (`PR-`), `rfq` (`RFQ-`) and `purchase_order` (`PO-`). Unit and HTTP tests were written but, per the
  project rules, not run locally, so the coverage target is unverified.
- `accounts-payable` (slice B2a) is ported for the **`accounting/payables` routes only** (16 endpoints, modules `ledger` and
  `accounts_payable`, plus `accounts_payable_approval` for approve and reject): `aging`, `aging/export/{xlsx|pdf}`, `batches`
  (list, create, `preview`, show, `submit`, `approve`, `reject`, `execute`, `cancel`) and `items` (list, `summary`, show,
  `block`, `release`). **Ported later (B2b/B2c):** the supplier terms CRUD, the skonto parser and the open-item routes of the `accounts-payable`
  prefix; the treasury views stay out of scope. Business
  logic follows the legacy services: open items are synchronized lazily from the received invoices on every read, the
  planner offsets credit notes oldest-due first and groups transfers by supplier, IBAN and currency, the run goes draft,
  `pending_approval`, `approved`, `executed` (or rejected or cancelled) and the approver must differ from who prepared or
  submitted the run (403 `segregation_of_duties`). Executing records `payment`, `cash_discount`, `credit_offset` and
  `credit_used` supplier payments and closes the items. Deviations and gaps: responses use the `ApiResponse` envelope (the
  `data` payload is as in the legacy backend; paged lists carry the legacy `meta` keys); the aging export answers 503
  `payables_aging_export_unavailable` until an `IPayablesAgingExporter` is registered (the default is a stub, as for the
  customer statement); `ISupplierComplianceGate` lets every supplier through (the qualification module is not ported); the
  treasury busy check (payment proposals and batches) is not ported; the payments are booked in the ledger since B3p1;
  no pessimistic row locks (the request transaction of the unit of work is used instead);
  `bank_account_id` supplies the ledger IBAN since B3p1; the item and batch grids sort and filter on a fixed column set (`status` and
  `document_type` are plain filters because the client names differ from the stored ones: `in_proposal` is `in_batch`,
  `pending_cfo_approval` is `pending_approval`, `authorized` is `approved` for runs); the default currency is the tenant
  one, so a tenant in CHF must pass `currency=EUR` to see euro invoices; AutoMapper is not used (explicit presenters, as in
  the receivables slice). Unit and HTTP tests were written but, per the project rules, not run locally, so the coverage
  target is unverified.
- `accounts-payable` (slice B2b) adds the **`accounts-payable/aging` and `accounts-payable/open-items` routes** (11
  endpoints, module `accounts_payable` only, read for GET and write for POST/PUT): `aging` and `aging/export/{pdf|xlsx}`,
  `open-items` (list, create, show, `block`, `dispute`, `history`, `release`, PUT `skonto-terms`). The payment runs, the supplier
  terms and the `parse` route of the same prefix came with B2c. The two prefixes share the legacy services,
  so they share the domain and the application services: only the contracts differ (`OpenItemDto`, `LedgerAgingDto`, in the
  legacy `OpenItemResource` names, amounts as two-decimal texts, `hold` object, `payment_block`, `skonto_*` figures). The
  aging export reuses `ExportPayablesAgingQuery` and the `IPayablesAgingExporter` stub of B2a (503 until a renderer is
  registered). Decisions: `detail` of `aging` defaults to true; the
  hold and release rules were extracted into `PayableItemHolds`, which the B2a handlers now use too; the conflicts (item
  already held, settled, not held) answer 409 and a missing or foreign item 404, as the B2a items routes; `as_of` of the list
  and of the detail only moves the cash discount date, while `days_past_due` counts from today; the manual item
  uses the percentage rounded to the cent while the terms override cuts it to two decimals; the `skonto_eligible`
  filter pages in memory; history entries are `created`, `proposed`, `disputed`, `blocked`, `released`,
  `skonto_terms_changed` and the settlement events, with the JSON `context` of the event. Unit and HTTP tests were written
  but, per the project rules, not run locally, so the coverage target is unverified.
- `accounts-payable` (slice B2c) completes the module (43 endpoints) with the **`accounts-payable/payment-runs` routes** (11:
  list, `preview`, create, show, `submit`, `recall`, `approve`, `reject`, `execute`, `cancel`, DELETE `items/{itemId}`) and the
  **`accounts-payable/supplier-terms` routes** (5: list, create, update, delete, `parse`). Same runs table and services as the
  `accounting/payables/batches` routes of B2a (`PaymentRunLifecycle`, `PaymentRunExecutor`, `PaymentRunWriter`), with the
  legacy `PaymentRunResource` contract (raw statuses `pending_cfo_approval` and `authorized`, amounts as two-decimal texts,
  `items`, `transfers` and `offsets` only outside the list). Decisions: approve and reject need `accounts_payable_approval`
  (write) only, as the spec lists, `preview` and `parse` need read access; the criteria honour `bank_account_id`, `net_credit_notes`,
  `notes` and the execution date (B2a fixed them), and `bank_account_id` is only checked as a UUID because the treasury bank
  accounts are not ported (since B3p1 the executor reads its IBAN to find the bank ledger account); removing an
  invoice releases every item, flushes, then plans the remaining invoices again with the credit notes of the same suppliers
  (the rows are soft-deleted, not force-deleted), a run left without invoices is cancelled and a held item is reported in
  `excluded`; cancel appends the reason to the notes and to the item history (`removed_from_run` is the new item event); the
  supplier-term update changes only the keys that were sent (an explicit null clears clause, reference, dates and notes), the
  percentage is truncated to two decimals, and the clause parser (`SkontoClauseParser`, it, de, fr, en and
  the `2/10 net 30` shorthand) keeps the legacy rules. `GET supplier-terms` is not paged, as in the legacy backend. Unit and HTTP
  tests were written but, per the project rules, not run locally, so the coverage target is unverified.
- `procurement` (slice B2d) is ported for the **`procurement/suppliers` and `procurement/settings` routes only** (15 endpoints, module
  `procurement`: read for GET, write otherwise): supplier list (search, `avl_only`, `category_id`, legacy `sort`, grid), create, show,
  update (PUT and PATCH), delete, `documents` (list, add), `qualification`, `evaluations`, `evaluations/compute`, `performance`,
  `scorecard`, `srm-scorecard`, and the tenant `settings` (show, update). The other procurement prefixes (catalogs, contracts,
  approval matrices, purchase orders, requisitions, RFQs, dropshipments, landed costs, GR/IR, returns, goods receipts, invoice and
  three-way matching, supplier invoices) belong to later slices; the shared pieces (`Domain/Procurement`, `Application/Procurement/Common`,
  `ProcurementHarness`, `ProcurementTestSupport`) are built to be reused by them. Decisions: `suppliers.id` equals the contact id (a
  contact of type supplier is created when `contact_id` is absent); a supplier created through the API is always `active`, and an
  approved vendor gets the status and the flag at once (the effect of the legacy queued listeners is applied inline); the
  supplier events and the audit ledger are not ported (so the qualification `notes` are not stored); code uniqueness on create
  includes deleted suppliers and update does not check it; update checks that the category and the contact exist (the previous implementation only
  checks the format); an explicit null on a non-nullable column resets it (rating `B`, credit limit 0, metadata `{}`); a locked
  supplier answers 403 on update and delete; suspending or blocking cancels the draft and pending purchase orders (the order lock
  flag is not modeled); `attachment_id` is only checked as a UUID; GET `scorecard` and GET `settings` write their row.
  Performance, SRM and the evaluation are computed from the goods receipts, purchase orders and RFQ invitations that exist: every
  received quantity counts as kept (quality 100 when anything was received), and price competitiveness and order lines have no
  data. Invoice accuracy and the NCR penalty are read through `ISupplierInvoiceMatchSource` and `ISupplierNcrSource`, whose
  null implementations stay registered until invoice matching and quality are ported (invoice matching is wired in slice B2k; `ISupplierNcrSource` stays null until quality is ported). SQLite cannot order decimals, so the grid
  and sort cast the credit limit to double. Unit and HTTP tests were written but, per the project rules, not run locally, so the
  coverage target is unverified.
- `procurement` (slice B2e) adds the **`procurement/catalogs`, `procurement/contracts`, `procurement/approval-matrices` and
  `invoice-approvals/matrices` routes** (21 endpoints; module `procurement` for the first three, `ledger` for the invoice matrices;
  read for GET, write otherwise): catalogue index/store/show/update, `price` (best tier for `quantity` and `date`) and `prices`
  store; agreement index/store/show/update (PUT and PATCH)/destroy, `balance`, `lines` index/store and `call-offs` store; matrix
  index/store/destroy for procurement and for invoices. Decisions: matrices are stored with the legacy class names
  (`Modules\Procurement\Models\PurchaseOrder`, `...PurchaseRequisition`, `App\Models\PassiveInvoice`) and read per tenant. The
  procurement matrix DELETE returns 204 and soft-deletes, the invoice one returns 200 and only deactivates. The cost center of a
  matrix and the project of a call-off are only validated as UUIDs (no cost center entity yet). Fixing a the previous implementation bug, the catalogue part
  number is also unique per supplier on update. Dates must be strict `Y-m-d`; a one-sided period change on update is checked
  against the stored dates. The supplier of a new agreement must exist (the legacy backend did not check). An explicit null on a column with a
  default resets it; quantities, prices and thresholds are 4-decimal strings, agreement amounts JSON numbers. The balance reads
  call-off orders through `IContractOrderSource` and the call-off route creates a draft blanket-release purchase order through
  `ICallOffOrderWriter` (both wired to the real purchase orders in slice B2f). The
  legacy `offers` route is not ported. Unit and HTTP tests were written but, per the project rules, not run locally, so the
  coverage target is unverified.
- `procurement` (slice B2f) adds **`procurement/purchase-orders`, part 1: 12 endpoints** (module `procurement`: read for GET, write
  otherwise): index (filters, legacy sort, grid), store, show, update (PUT and PATCH), destroy, `submit-approval`, `approve`,
  `reject`, `cancel`, `send`, `overdue` and `pricing-preview`. The 13 fulfilment endpoints came with slice B2g (below). Decisions: procurement orders share the `purchase_orders` table with
  the purchases module (A3); the entity gained the procurement columns and the company scope, A3 lines stay in
  `purchase_order_items` and procurement lines live in the new `purchase_order_lines`. There is no workflow engine: submit
  consults the approval matrices (a matching tier gives `pending_approval` and locks the order, otherwise the submitter approves
  it at once) and `approve` and `reject` decide pending orders by hand; four-eyes (the creator cannot approve) is kept. The matrix
  evaluation is simplified (gross amount, cost-center rules only, tier currency ignored). Policy refusals answer 403, rule
  violations 422. Deleting an order releases the agreement consumption; the call-off writer ignores the supplier
  default discount; cancel and currency are upper-cased; `delivery_due_date` and `expected_delivery_date` stay in sync; `receipts`
  is populated since B2g and relations are always embedded; project, cost center, department and branch are only validated as UUIDs;
  spend control, budget encumbrance events and event-bus publishing are not ported; the previous implementation supplier status `inactive` does not
  exist. Fixing a B2e bug, the call-off handler now saves the released agreement line. The supplier-suspension rule and the
  performance sources already read the real purchase orders. Unit and HTTP tests were written but, per the project rules, not
  run locally, so the coverage target is unverified.
- `procurement` (slice B2g) adds **`procurement/purchase-orders`, part 2: 13 endpoints**: `reminders/run`, `close`, `reopen`, `confirmations` (POST, GET), `confirmations/{id}/approve|reject`, `dispatch`, `dispatches`, `goods-receipt`, `reminders` (POST, GET) and `returns`. The goods-receipt and returns routes create real `purchase_receipts(_lines)` and `purchase_returns(_lines)` rows through `PurchaseReceiptProcessor` and `PurchaseReturnProcessor` (reusable by slice B2j, which owns the `procurement/goods-receipts` and `procurement/returns` routes); the order resource embeds the receipts without lines. B2f review notes: `send` on a draft is allowed, delete does not soft-delete lines and update does not re-check the supplier, update does not double count the agreement consumption (tracked instance), the stale 503 annotation was removed. Not ported: stock booking, GR/IR and ledger posting, the supplier-return journal entry, event-bus publishing, the buyer notification on confirmation rejection, propagation of the confirmed date to the sales order, and `close_line`. Superseded confirmation reasons are stored in English; responses keep the ApiResponse envelope; receipt `warehouse_id` and return receipt lines are only checked as existing rows. Unit tests cover the domain, the 13 handlers, the 6 validators and the support services; HTTP tests cover all 13 endpoints and the payload readers. Known oddities: the HTTP payload never reads the receipt over-tolerance approval (it is only reachable from the application layer), and the unit price of a return line is validated but the order line price is used.
- `procurement` (slice B2i) adds **`procurement/rfqs`: 17 endpoints** (index, store, `from-requisitions`, show, update, `publish`, `issue`, `extend-deadline`, `comparison-matrix`, `comparison`, `quotes`, `award`, `cancel`, and attachments store, patch, delete and download) and the anonymous **`public/rfq-portal/{token}`: 4 endpoints** (show, attachment download, `bid`, `decline`). The legacy (buyer records the quote) and the new (supplier bids through the portal) flows share the same tables. The portal token is 64 hex characters stored as a SHA-256 hash; an unknown token is 401 `rfq_invitation_token_invalid`, a cancelled RFQ is 410 `rfq_cancelled`, an expired link is 410 `rfq_invitation_expired`. The portal is anonymous (no cookie, no CSRF), rate limited to 30 requests per minute per IP (`RateLimiting:RfqPortalPermitsPerMinute`) and verifies the token before it parses the body. Award creates one draft purchase order per winning supplier through the purchase-order writers, links the RFQ and bid lines to the order lines, locks and releases the requisition quantities (`QuantityQuoted`) and keeps the supplier performance data consistent. Decisions: notices (invitation, deadline extension, cancellation, outcome) go through `IRfqNotifier`, whose default implementation only logs (never the token) because the host has no mail transport, and they are sent after the save, not after the commit; files are stored on the file system under `RfqStorage:Directory` (default `App_Data/rfq`) behind `IRfqFileStore` and are validated by extension and size (10 MB), not by content sniffing; there is no cost-center entity, so `cost_center_id` is only checked as a UUID; the award response keeps the ApiResponse envelope (the legacy request shape `supplier_quote_id` without `award_mode` returns the first order alone); legacy quotes store `SetTotals(total, total, 0, total)`; comparison-matrix decimals are strings with fixed scales (2 for scores, 4 for amounts, 6 for the exchange rate); create keeps the previous implementation quirk of not counting `payment_terms_weight` in the weight sum, update counts it. Tests: unit tests cover the scoring calculators, evaluation weights, the 12 validators, the create, publish, cancel, extend, issue, get, list, attachment and decline handlers, the portal access, the token, deadline, file storage, award planner and bid rules; HTTP tests cover all 21 endpoints (200, 201, 204, 401, 403, 404, 410, 419, 422, 429, Idempotency-Key, grid filters, tenant isolation, read-only role, invalid, expired, cancelled and declined tokens) and the payload readers. **Not covered by a dedicated unit test class yet:** the matrix and legacy comparison builders, the bid writer, scoring, rating, requisition sourcing, line writer, invitation sync, purchase-order creator, notice factory and sender, recipient resolver, portal viewer, award outcome and snapshot loader, the update, award, quote, submit-bid and portal-view handlers, `FileSystemRfqFileStore` and `LoggingRfqNotifier`; they run only through the HTTP tests. None of the tests were run locally (CI only).
- `procurement` (slice B2j) adds **17 endpoints**: `procurement/dropshipments` (index, store, show, `ddt`, `deliveries`, `vat-scheme` PUT, `vat-scheme/recompute`), `procurement/landed-costs` (index, store, show, `post`, `cancel`) and `procurement/grir-closings` (index, `preview`, run, show, `reverse`). The six `goods-receipts` and `returns` routes are slice B2j2 (below). Responses keep the ApiResponse envelope. Decisions: stock bookings, inventory capitalisation, general-ledger posting and the event bus are not ported, so `journal_entry_id`, `reversal_journal_entry_id` and `stock_item_id` stay null; landed-cost `post` only adds the shares to the receipt lines and receipts; a GR/IR reversal is a state change only ("no accrual" is read from `reversal_status = not_required`). GR/IR invoiced quantity is read from the invoice matching runs since slice B2k (`IGrIrInvoicedQuantityReader`; before it the `TryAdd` default returned 0); the GR/IR account mapping falls back to built-in constants (CH/LI `swiss_or`, others `oic`) because nothing seeds or writes `grir_account_mappings`; accounting currency is the tenant default currency. A concurrent GR/IR run that hits the unique index is handled in slice B2j2 (below). Landed costs: the previous implementation has no policy on these routes, the `tenantOwns` rules are in the validator. Tests were written, not run (CI only); `LandedCostRegistration` got its dedicated test in slice B2j2.
- `procurement` (slice B2j2) adds **6 endpoints**: `procurement/goods-receipts` (index, show, `{id}/inspection`) and `procurement/returns` (index, show, `{id}/credit-note`). They reuse the B2g receipt and return entities and presenter (`FulfilmentPresenter`); the receipts and returns are still created through the purchase order routes. Index routes follow the grid protocol (receipts also filter by `purchase_order_id`, an invalid id matches nothing) and, embed the lines; they answer with the ApiResponse paged envelope instead of the raw legacy paginator. Show and the actions answer with the ApiResponse envelope and the lines. Decisions: the returns routes have no policy in the previous implementation, receipts `viewAny`/`view` only compare the tenant, so both are module access plus tenant isolation (404 across tenants); `inspection` follows `QualityInspectionService` (receipt must require inspection, each line once, released quantity between 0 and accepted less returned, line status passed/partial/failed, receipt status pending/passed/failed/conditional, `inspected_at` stays null while a line waits) and does not move stock out of quarantine or write the audit ledger (inventory and ledger are not ported); `credit-note` follows `recordReturnCreditNote` (needs a document or a reference, the return must be `credit_requested`, a document must be a TD04 of the supplier of the return, the reference defaults to the invoice number) and validates only `passive_invoice_id` and `credit_note_reference` of the shared the previous implementation request (`reason`, `suggestion_ids` and `cost_center_id` are ignored by that route). B2g oddities re-checked against the previous implementation: `over_tolerance_approved` is not read from the request by the previous implementation either (the controller never passes it; only internal callers set it), so the payload keeps ignoring it; the previous implementation also accepts `lines.*.unit_price` on a return but prices the line with the order line price (`unit_price` of the order line), so the C# behaviour is the same and now has an explicit test. GR/IR run race: the unit of work translates a unique index or primary key violation (SQLite 2067/1555, PostgreSQL 23505) into `UniqueConstraintViolationException` (409 through `ProblemMapper`, after clearing the change tracker); `RunGrIrClosingCommandHandler` catches it and answers with the closing the winner stored (`Created = false`, so HTTP 200), or 422 `period` when none can be read; the command is no longer transactional because a lost race would poison the PostgreSQL transaction. the previous implementation locks the receipt, line and return rows (`lockForUpdate`) while inspecting or crediting; the .NET handlers do not, so two concurrent requests on the same record are not serialized (the second sees the first one's state only after its save). The `DropshipmentRegistration` duplicate service registrations were removed. Tests were written, not run (CI only): unit tests for the domain methods, the reader, inspector, validators and the six handlers, `LandedCostRegistration` and the dropshipment classes that lacked a standalone test, the GR/IR race handler, plus HTTP tests for the six endpoints and the unit of work translation.
- `procurement` (slice B2k) adds **20 endpoints**: `procurement/invoice-matching` (`runs`, `runs/{id}`, `run` 201, `batch-run`, `summary`, `invoices/{id}/history`, `runs/{id}/gr-ir`, `runs/{id}/request-credit-note|rematch|partial-resolution|override`, `tolerance-rules` index/store 201/update/destroy), `procurement/three-way-match` (index, `execute` 201, `{id}/approve-variance`) and `procurement/supplier-invoices/{id}/approval` and `submit-approval`. Module `procurement` (read for GET, write otherwise); `override` also needs write on `accounts_payable_approval` (two `[ModuleAccess]` attributes). Every route answers with the ApiResponse envelope (`runs` and `three-way-match` with the paged one and the grid protocol); writes honour `Idempotency-Key`. The engine ports `InvoiceMatchingEngine` (3-way and 2-way, header-only matching, currency mismatch, line alignment by code, description, `similar_text` >= 70% and unique price), `InvoiceMatchingService`, `InvoiceMatchResolutionService`, the tolerance resolver (scope specificity, then priority, then created_at), `PurchaseOrderResolver` with `ReferenceExtractor` (FatturaPA `DatiOrdineAcquisto`, eBill tags, OCR text) and `ThreeWayMatchingService`; amounts are `decimal` rounded half away from zero (`MatchAmounts`), percentages clamped to +-999.99. Reasons, snapshots and discrepancy details are stored as JSON text and emitted as raw JSON. Decisions: the audit ledger and the event bus are not ported; the general ledger is not ported, so `runs/{id}/gr-ir` returns zero amounts and empty lists; there is no workflow engine, so `submit-approval` plans the steps from the invoice approval matrices (steps have a null id, there are no decision endpoints) and `cost_center_id` is only checked as a UUID; `rematch` and the batch save per invoice; the invoice hold is applied through `IInvoiceHoldGateway` (default `NoInvoiceHoldGateway`, replaced by `PayablesInvoiceHoldGateway` when the payables bridge is registered). `AddInvoiceMatching()` runs first in `AddProcurement()` so its `IGrIrInvoicedQuantityReader` (GR/IR invoiced quantities from the current non-blocked runs, credit notes excluded) and `ISupplierInvoiceMatchSource` (invoice accuracy of the supplier rating) win over the `TryAdd` defaults. Pre-existing defect fixed: the procurement namespaces were missing from `RegisteredNamespaces` (the single prefix `FatturaFacile.Application.Procurement` is now registered). Still a stub: `ISupplierNcrSource` (no Quality module, no `qi_ncrs`). Tests were written, not run (CI only): unit tests for the engine, tolerance book, amounts, similarity, extractor, evaluator, handlers, validators, gateways and registration, plus HTTP tests for the 20 endpoints (200/201/404/422, Idempotency-Key, grid, tenant isolation) and one access class (401, 403, read-only role, 419); the reader, loader, runner, writer, presenter, aligner and summarizer classes got standalone tests in slice B2k3, and the unit tests assert behaviour read from the previous implementation port without having been executed, so some assertions may need adjusting after the first CI run.
- `procurement` (slice B2k2) adds **16 endpoints**, the leftovers of the spec: `procurement/analytics/spend` (dimension supplier, category or cost_center), `analytics/open-orders`, `analytics/price-variance`, `document-flow/{type}/{id}` (entry types requisition, rfq, purchase_order, goods_receipt, supplier_invoice, purchase_return), `evaluations` (grid), `offers` (`sku` required, optional `quantity`), `price-checks` POST (200, write access), `purchase-suggestions` (grid, `status` filter) with `generate` (200), `convert` (201, one order per supplier) and `{id}/dismiss` (200), `srm/dashboard`, `srm/scorecards` (paged), `supplier-documents/expiring` (`days`, default 30, max 365), `DELETE supplier-documents/{id}` (204) and `supplier-qualifications/expire` (200). Module `procurement` (read for GET, write otherwise); every route answers with the ApiResponse envelope and writes honour `Idempotency-Key`. New table `procurement_purchase_suggestions` (entity `PurchaseSuggestion`, statuses open, converted, dismissed). Decisions: open orders count the statuses approved, sent and partially_received and the value is the open quantity times the unit price; the spend uses the net amount (the header total net when zero) times the exchange rate of the committed orders; `price-checks` answers with the ApiResponse envelope where the previous implementation returned raw JSON, truncates prices to four decimals like `bcadd` and matches order lines by catalogue code, internal SKU and then description; `evaluations` reuses the existing evaluation resource (no nested supplier or evaluator); `srm/scorecards` reuses the paged meta of the grid; the supplier document DELETE answers 204; the qualification expiry does not write the audit ledger (not ported) and expires the suppliers that still may order and own a lapsed mandatory document. Known gap: suggestion generation reads the reorder rules and the MRP planned orders of the inventory module, which is not ported, so `IPurchaseDemandSource` defaults to `NoPurchaseDemandSource` (generate creates nothing until an inventory source is registered; convert, dismiss and the listing work on rows already stored). `ISupplierNcrSource` stays a stub. Tests were written, not run (CI only): one standalone unit test class per new class (reader, builder, resolver, handlers, validators, domain entity) and HTTP tests for the 16 endpoints (200/201/204/404/422, Idempotency-Key, grid, tenant isolation) plus one access class (401, 403, read-only role, 419); the assertions were not executed, so some may need adjusting after the first CI run.
- `general-ledger` (slice B3a) is ported for **16 endpoints** under `/api/v1/general-ledger` (module `ledger`, read level for GET, write level for the rest): `accounts` (index with the grid protocol, `per_page` default 50, store 201, `export`, show, update on PUT and PATCH, destroy, `{id}/move`), `accounts-tree`, `account-templates` (index, `{template}/import`) and `account-mappings` (index, store 201, `seed-defaults`, PUT, PATCH, destroy). Shared building blocks for the next B3 slices are `Domain/Ledger` (`LedgerAccount`, `AccountHierarchy`, `LedgerAccountMapping`, `ChartAccountTemplate`, the type, balance, reporting class, mapping type and template key constants) and `Application/Ledger` (`LedgerAccountPresenter`, `LedgerErrors`, `LedgerUiCopy`, `IAccountPostingChecker`, `ILedgerReferenceLookup`, `DefaultMappingWriter`, the hand-written `XlsxWorkbookWriter`). Decisions and gaps:
  - Account update follows the legacy backend: PUT and PATCH both require `account_code`, `account_type` and `normal_balance` (and `name` or `account_name`); every other field changes only when sent, and a JSON `null` on a non-null boolean column takes the column default. Delete answers 200 with an envelope (the legacy backend), not 204.
  - `IAccountPostingChecker` (postings, default posting accounts) is real since B3e: `EfAccountPostingChecker` reads the journal lines, so the 409 locks on type, balance, code and delete also fire for accounts that carry postings. `ILedgerReferenceLookup` (`vat_code_id`, `default_cost_center_id`) is also a stand-in (`DeferredLedgerReferenceLookup`: any non-empty id is accepted, no code is resolved, so `vat_code` and `default_cost_center_code` stay null). `IChartAccountLookup` reads the chart of accounts since B3p3. The VAT hint of a template node is not imported (the legacy data never sets it).
  - The chart templates (Swiss SME, Italian, French PCG, Spanish PGC, German SKR03 and SKR04) are embedded as `chart-templates.json`, exported from the legacy seeder, and written to the global table `gl_coa_templates` by `ChartAccountTemplateSeeder` at start-up (existing rows are refreshed). The legacy backend falls back to static definitions when the table is empty; here an import of a key that is missing or inactive in the table answers 422 and an unknown key 404. The UI copy of the templates and tree endpoints comes from the translations group `general_ledger_ui` (5 locales).
  - The legacy `code` and `type` columns of `chart_of_accounts` are not kept; the unique index is `(tenant, account_code)` over live rows, so a soft-deleted code is free again and the import does not see it. The legacy `paginate` of the index is replaced by the grid protocol (page size 1..200). The mapping handlers apply the company filter (the legacy backend used `withoutGlobalScopes`).
  - Export follows the legacy backend, including its quirk: when no account matches the filters, every mapping is exported. The XLSX workbook is written without a third-party library (`XlsxWorkbookWriter`), CSV cells starting with a formula character are neutralised with a leading apostrophe, and the XML export is the audit document of the legacy backend.
  - Tests: unit tests for every new class (`tests/FatturaFacile.UnitTests/Domain/Ledger`, `.../Application/Ledger`, harness `LedgerHarness`), payload, stand-in and seeder tests, and HTTP tests for the 16 endpoints (200/201/404/409/422, 401/403/419, Idempotency-Key, grid, tenant isolation, read-only role; support `LedgerTestSupport`). They are written to run in CI, not run locally.
- `general-ledger` (slice B3b) adds **13 endpoints** on top of B3a: `accounting-templates` (index, store 201, show, update, destroy, `{id}/preview`, `{id}/post`), `settings` (show, update), `tax-settings` (show, update) and `subledgers/customers` and `subledgers/suppliers` (read-only, grid protocol, `per_page` default 50). The eight legacy system templates are seeded as global rows (`AccountingTemplateSeeder`, order 45, `SystemAccountingTemplates`); the ledger settings, the default posting accounts (20 roles), the VAT settings and the two subledger tables are new EF entities. Decisions and gaps:
  - `{id}/post` validates, fills the template, balance-checks the lines (422) and posts the journal through `AccountingTemplateJournalPoster` (slice B3e: 201 with the journal, replaces the 503 stand-in). Preview and post need the write module level (legacy POST semantics).
  - Resolved B3a stand-in: `IAccountPostingChecker.IsDefaultPostingAccountAsync` is real (`EfAccountPostingChecker`, replaces `NoAccountPostingChecker`), so an account bound to a posting role answers 409 on delete. `HasPostings` reads the journal lines since B3e. `ILedgerReferenceLookup` (VAT code, cost centre, fiscal period) and `IChartAccountLookup` stay deferred because the entities do not exist yet.
  - Settings: the account of each posting role comes from the chosen default, then from the tenant accounting preferences (`source` is `settings` or `preferences`). A tenant in country CH defaults to enforcing the imparity principle with the `provision` treatment, otherwise `recognise`. The `posting_accounts` array rule is reported under the key `posting_accounts`.
  - Tax settings are gated in the handler by the tenant role (owner, admin, accountant) or the grants `*`, `gl.*`, `gl.journals.post` (403 `ledger_accounting_role_required`, also for GET). An explicit null on a non-null column (regime, mwst_basis, carry_over, lipe_*) resets it to the default, where the legacy backend would raise a database error. A null category, journal type, ledger type or is_active on a template update is ignored.
  - Subledgers use the standard paged envelope instead of legacy `{data: paginator}`. The tables are not linked by a foreign key to journal entries and are filled by the journal posting (B3e); there is no write endpoint.
  - Validation messages are English and hard-coded, as in B3a. No EF migrations are added (tables come from `EnsureCreated`).
  - Tests: unit tests for every new class and HTTP integration tests for every endpoint (200, 201, 403, 404, 401, 419, 422, 503, Idempotency-Key replay, grid, tenant isolation, read-only role), plus payload, seeder and stand-in tests. They were written but not run locally; CI runs them.
- `general-ledger` (slice B3c) adds **11 endpoints** on top of B3b (module `ledger`): `cost-centers` and `profit-centers` (index, store 201, update; one shared `LedgerDimensionsController`, `SaveDimension*`/`ListDimensions*` handlers keyed by `DimensionKind`), `statement-schemes` (index, store 201, destroy) and `payroll-settings` (show, update). New EF entities `CostCenter`, `ProfitCenter` (`cost_centers`, `profit_centers`, company-scoped), `StatementScheme` + `StatementSchemeRow` (`gl_statement_schemes`, `gl_statement_scheme_rows`) and `PayrollLedgerSetting` (`payroll_ledger_settings`). Decisions and gaps:
  - Dimensions: the list is a standard paged envelope (`per_page` default and cap 200 instead of legacy default 1000, `active` filter as a flag, ordered by `code`, grid columns `id`, `code`, `name`, `is_active`, `activity_state`). Code uniqueness (per kind, per tenant, live rows) is request validation only, as in the legacy backend: there is no unique index, so two companies of one tenant cannot create the same code (the check sees the active company and the shared rows). There is no delete (the legacy backend has none). `department_id` and `site_id` of `cost_centers` are not mapped yet (no endpoint writes them).
  - Resolved B3a/B3b stand-in: `ILedgerReferenceLookup` cost centers are real (`LedgerReferenceLookup` replaces `DeferredLedgerReferenceLookup`): `default_cost_center_id` of an account and `cost_center_id` of an accounting template run must now exist in the tenant (422 otherwise) and `default_cost_center_code` is resolved. VAT codes and fiscal periods stay stand-ins (any non-empty id). The procurement and buying places that only validate `cost_center_id` as a UUID (approval matrices, call-offs, requisitions, purchase orders, invoice matrices) are NOT wired to the entity: it needs a new repository dependency in several validators of other slices and in their tests, so it is left for the slice that touches them.
  - Statement schemes: `rows` are stored as separate rows (`sort_order` = position), `account_prefixes` and `formula` as JSON text. The list is not paged (`{data: [...]}` envelope, ordered by name). Validation mirrors `StoreStatementSchemeRequest` including `required_if` (an empty array counts as missing), `distinct` row codes (every repeating row is flagged) and the "A subtotal can only use rows above it." after-check (key `rows.N.formula`, once per bad operand). A formula operand that was sent without a `sign` is returned with `sign: null`. Deleting a scheme soft-deletes its rows too (the legacy backend left them orphaned). `is_active` cannot be set by the API (always true), as in the legacy backend.
  - Payroll settings: gated by `LedgerAccountingAccess` for GET and PUT (the legacy backend policy `manageSettings`: owner, admin, accountant or the grants `*`, `gl.*`, `gl.journals.post`; read-only accountants get 403 even on GET). The response uses the usual `{success, message, data}` envelope instead of the bare `{data}` of the legacy backend; before the first save GET answers an empty settings object with `id: null` (the legacy backend returned a fresh unsaved uuid). Only the sent fields change, a null account clears it. `wage_type_accounts` must be a JSON object (wage type code to account); a JSON array (also an empty one) is a 422 here, the legacy backend accepted a list. The settings are not yet read by a payroll posting service (B3f).
  - Validation messages are English and hard-coded, as in B3a/B3b; the new `general_ledger.messages.*` and `problems.ledger_*_not_found` keys are seeded in the five locales (`general-ledger-dimensions-schemes.json`). No EF migrations are added.
  - Tests: unit tests for every new class and HTTP integration tests for every endpoint (200, 201, 401, 403, 404, 419, 422, Idempotency-Key replay, grid paging/values, tenant isolation, read-only and module-denied roles), plus payload and reference-lookup tests; the existing template preview test now creates a real cost center. They were written but not executed locally (CI only).
- `general-ledger` (slice B3d) adds **17 endpoints** (module `ledger`): `fiscal-years` (index grid default 200, store 201, show, close, reopen, approve-agm, carry-forward, closing-workflow status, closing-workflow stage run) in `LedgerFiscalYearsController` and `fiscal-periods` (index by `fiscal_year_id`, store 201, show, close, reopen, close-checklist, close-tasks 201, close-tasks status) in `LedgerFiscalPeriodsController`. New entities `FiscalYear`, `FiscalPeriod`, `PeriodLock`, `PeriodCloseTask`, `FinancialClosingRun`, `YearEndClosingStage`; services `PeriodClosingService`, `PeriodCloseChecklistService`, `YearEndClosingWorkflow`, `FiscalYearOpener`. Decisions and gaps:
  - The B3b fiscal-period stand-in is resolved: `LedgerReferenceLookup.FiscalPeriodExistsAsync` now checks the real period (tenant filtered). Journal posting arrived with B3e, so `accounting-templates/{id}/post` now posts.
  - Journals seam (resolved in B3e): `IPeriodCloseLedgerReader` and `IYearEndJournalGateway` are implemented by `JournalPeriodCloseReader` and `JournalYearEndGateway` (the `NoJournals*` stand-ins are deleted), so the close checklist counts real drafts, approvals, due recurring runs and reversals, unbalanced entries and control-account differences, and close year, reopen and the year-end stages post and reverse real closing and opening entries.
  - legacy ordering is kept: FormRequest endpoints answer 422 before 404; reopen and approve-agm answer 404 for an unknown year before validating the body. Stage numbers outside 1..4 answer 404; a stage run out of order answers 409; re-running a completed stage answers 200 with `already_completed: true`. `ledger` accepts `01|02|03` or `statutory|tax|ifrs` from the body or the query.
  - `retained_earnings_journal_id` of the closing run is stored since B3e (the closing journal, when the year has a result) and returned by the DTO. Task `created_by` is the audit `CreatedBy`. Year create does not generate periods (as in the legacy backend); `FiscalYearOpener` is used by carry-forward only.
  - Validation messages are English and hard-coded, as before; the new `general_ledger.messages.*` and `problems.ledger_*` keys are seeded in 5 locales (`general-ledger-fiscal-calendar.json`).
  - Tests: unit tests for every new class, payload tests, stand-in tests and HTTP tests for every endpoint (200, 201, 401, 403, 404, 409, 419, 422, Idempotency-Key replay, grid, tenant isolation, read-only and module-denied roles). Written and compiled, not executed locally (CI only).
- `general-ledger` (slice B3e) adds **16 endpoints** under `/api/v1/general-ledger` (module `ledger`, read level for GET, write level for the rest): `journals` (index grid default 25 latest first with `status`, `fiscal_period_id`, `fiscal_year_id`, `fiduciary_verified`; store 201; `validate-balance`; show; `{id}/submit`, `approve`, `post`, `reject`, `reverse`), `recurring-journals` (index grid default 1000, store 201, show, `{id}/status`, `{id}/run`), `scheduled-journals/run` and `journal-book/export` (CSV). New entities `JournalEntry`, `JournalLine`, `JournalNumberSequence`, `RecurringJournal`, `RecurringJournalRun` (tables `journal_entries`, `journal_lines`, `journal_number_sequences`, `recurring_journals`, `recurring_journal_runs`); the legacy `GeneralLedgerEntry` is untouched. Decisions and gaps:
  - `JournalPostingService` is the one way into the journal (port of the legacy `DoubleEntryPostingService`): lines are converted into the accounting currency of the tenant (rate 1, the stated rate, or the exchange-rate service of the posting date), a residual of at most 0.01 goes to a line on the `rounding` posting account, the posting date must lie in the period, the General Ledger lock is checked (the year-end closing entry bypasses it), a progressive libro giornale number per fiscal year is assigned when the journal is posted, customer and supplier partner lines open and settle subledger items, and a reversal is a storno entry with swapped amounts. Everything is prepared before the first row is added, so a refused journal leaves nothing behind (the recurring and scheduled loops report the failure and go on).
  - `ManualJournalService` adds the account rules of manual postings (active, postable, manual posting allowed, allowed currencies, mandatory cost centre, default cost centre) and the four-eyes approval: when the ledger setting requires it (optionally above a threshold) a posted manual journal waits as `pending_approval`; the approver must differ from the author and the submitter (403 `ledger_journal_four_eyes`). `post_to_ledgers` writes the sibling books (`-L<code>` entry numbers) all or none.
  - Recurring templates advance from the start date (`AddMonths`, no month-end drift), end after their end date, run once per due date and post as `recurring` journals; `scheduled-journals/run` also reverses the journals whose `auto_reverse_on` has come. `as_of` defaults to today in the tenant time zone.
  - Replaced stand-ins: `NoPostedAccountingChecker` (now `EfPostedAccountingChecker`), `EfAccountPostingChecker` (journal lines), `NoJournalsPeriodCloseLedgerReader`, `NoJournalsYearEndJournalGateway` and `DeferredAccountingTemplateJournalPoster` (deleted; the translation key `ledger_accounting_template_posting_unavailable` is gone).
  - Response and error shapes: the journal endpoints use the usual `{success, message, data}` envelope (the legacy backend returned bare `{message, data}`); `validate-balance` answers the bare `{is_balanced}` and is lenient (non-numeric amounts count as zero). `reversal_date` is required (as in the legacy backend). The index returns `open_notes_count: 0` because the fiduciary notes are not ported. Validation messages are English and hard-coded; the new `general_ledger.messages.*` and `problems.ledger_journal_*` keys are seeded in 5 locales (`general-ledger-journals.json`). No EF migrations are added.
  - Still open (not wired, each one still uses its stand-in): `ICommissionJournalPoster` (`UnpostedCommissionJournalPoster`, `journal_entry_id` stays null), `IProvisionJournalPoster` (`UnpostedProvisionJournalPoster`), the supplier payables batches and payment runs, the procurement GR/IR closings, landed costs and purchase-return credit notes (they report no journal), the invoicing and passive-invoice posting, receivables and VAT settlement postings, FX revaluation, accruals and deferrals, the fiduciary notes, journal lettering and the Italian VAT registers. `IChartAccountLookup` stays the `DeferredChartAccountLookup` of the purchases slice and the VAT code lookup stays a stand-in. The parallel book codes accepted by `post_to_ledgers` are the ones of the closing slice (`01|02|03|statutory|tax|ifrs`).
  - Tests: unit tests for the domain entities, the posting, manual, recurring, scheduled and year-end services, the readers, the handlers, validators, DTOs and the journal-book export (harness `JournalHarness`), payload tests, and HTTP tests for the 16 endpoints (200, 201, 401, 403, 404, 409, 419, 422, Idempotency-Key replay, grid, tenant isolation, read-only and module-denied roles, four-eyes with two users, the year-end closing producing real entries). Not covered by dedicated unit tests: the list handlers (`ListJournalsQueryHandler`, `ListRecurringJournalsQueryHandler`, covered through HTTP), the EF configurations and `EfAccountPostingChecker`/`EfPostedAccountingChecker` (covered through HTTP and the stand-in registration test). Written and compiled, not executed locally (CI only).
- swiss-vat (slice B5b): Returns, reverse charge (Bezugsteuer) and XML exports aligned with the legacy backend and covered by unit and HTTP tests (compiled, run by CI only). Open points:
  - Invoice lines carry no tax code, so `swiss_vat_tax_codes` does not drive the AFC box or the exemption of ledger turnover (untaxed lines go to box 220).
  - Deliberate differences: pro-forma and self-invoices are left out and supplier credit notes are negative; a manual reverse-charge entry in a foreign currency needs `exchange_rate` (the legacy backend assumed 1); detection creates one entry per journal entry and skips credit notes; the stored `afc_boxes` is `{form, boxes[]}`.
  - As in the legacy backend, the list endpoints answer full filtered arrays (no `GridQuery` paging); the SuisseTax preflight is the XSD and business check only.
  - Unused and left in place: `Application/Features/SwissVat` (dead duplicate), `SwissVatErrors.cs` (live codes are in `Setup/SwissVatRefusals.cs`) and `SwissVatConfigDto.cs`.
  - Repository defect: the `data/` rule of `.gitignore` also ignores `Infrastructure/Persistence/Seeding/Data/`, so the seed JSON files are untracked and a clean checkout lacks them (`translations/swiss-vat-b5b.json` was force-added).
- italian-vat (slice B5c): 12 endpoints under `/api/v1/italian-vat` (`sections`, `register-entries`, `registers`, `register-prints`, `register-bridge/corrispettivi`; module `italian_vat`), with unit and HTTP tests (compiled, run by CI only). Shared types for the next slices live in `Domain/ItalianVat` and `Application/ItalianVat` (`ItalianVatSectionProvider`, `ItalianVatNumbering`, `ItalianVatRegisterRecorder`, `ItalianVatProRataProvider`, `ItalianVatRefusals`). Open points:
  - The definitive-print PDF goes through `IItalianVatPrintRenderer`; the default `UnavailableItalianVatPrintRenderer` answers 503 (`italian_vat_pdf_unavailable`). The content hash is byte-compatible with the legacy one.
  - Issued sales invoices and supplier invoices are not brought to the registers automatically (legacy `RecordDocumentInVatRegistersListener`): nothing publishes the posting events here.
  - `daily_corrispettivi` is mapped for reading (`Domain/FiscalRetail`); the module that closes the days is not ported, so rows come only from migrated data.
  - The Mod 185 tables are not ported: a non-null `branch_id` or `separate_vat_activity_art36_id` is refused with 422. The legacy tables have no company column, so scoping is by tenant only.
  - As in the legacy backend, the lists answer full filtered arrays (no `GridQuery` paging), `GET sections` creates the nine standard sectionals on first use, a line can be reversed more than once, and deleting an unprinted line leaves a protocol gap that blocks later definitive prints of that year.
  - Deliberate differences: dates must be `Y-m-d`; amounts above 9999999999999.99 are 422; a sectional code taken by a default sectional created in the same call is 422 (the legacy backend failed with 500); problem codes are the legacy codes prefixed `italian_vat_` (bridge `skipped[].code` keeps the bare code).
  - Unused and left in place: the desktop VAT register code (`Domain/Entities/VatRegisterEntry`, `VatRegisterPrintRun`, `Application/VatCompliance`, `Application/Features/VatCompliance`, `Application/Taxation`). The `general-ledger/vat-registers` route is a different, document-based view and is unchanged.
- host-startup (fixed, formerly invisible to a clean build):
  - Broken: 16 entities (`Buying` requisitions and RFQs, `Supplier`, `SupplierEvaluation`, `LandedCost`, `ApprovalMatrixRule`, `InvoiceMatchToleranceRule`, `LedgerAccountMapping`) could not be materialized, so the EF model did not build; six get-only properties were not mapped; `ExportPain001CommandHandler` needed the desktop-only `ICurrentTenantService`; `GET /openapi/v1.json` overflowed the stack and killed the process.
  - Verified with a throwaway harness (not the test suites): model, SQLite `EnsureCreated`, PostgreSQL create script, DI validation, seeders run twice, no duplicate routes or conflicting translation keys, save and reload of the 16 entities, and no 500 on the 255 parameterless `GET` endpoints as development administrator.
  - Not verified: a real PostgreSQL server, endpoints with route parameters, write endpoints and the test suites (CI only). OpenAPI now carries the XML comments of the API assembly only, not those of the referenced projects.
- italian-vat (slice B5d): 15 endpoints under `/api/v1/italian-vat` (`lipe` and its actions, `annual-vat/{year}` with `calculate`, `export`, `finalize`, and `pro-rata/{year}`), with unit and HTTP tests (compiled, run by CI only). Reusable types: `ItalianVatErarioAccount`, `ItalianVatLipeXmlBuilder`/`ItalianVatLipeSchema`, `ItalianVatProRataCalculator`, `IItalianVatSignatureVerifier`, `ItalianTaxCodes`, `ItalianVatExportFile`. Open points:
  - General ledger defect found here, not fixed: `JournalNumberAssigner` reads its sequence untracked (`ListAsync` is no-tracking) and never saves the increment, so the second journal posted in a fiscal year (VAT settlements included) fails with 409 `unique_constraint_violation`. The HTTP tests of this slice therefore seed settlements and journals directly.
  - General ledger divergence: the legacy backend books the quarterly 1% interest on the Erario account when a settlement is posted, the .NET posting books it only at payment, so for quarterly taxpayers LIPE and annual reconciliation report a difference equal to the interest until the posting is aligned.
  - The LIPE structural profile and builder are the legacy ones, new in `Application/ItalianVat/Lipe`; the older `Application/Taxation` builder (still used by `general-ledger/tax-settlements/{id}/export/lipe`) differs (`NumeroModulo`, one module, other file name, no `DebitoPrecedente`) and is unchanged. Neither file is checked against the official schema.
  - The signature check covers the certificate validity period and the signature itself (RSA or ECDSA, SHA-256), not the chain of trust or revocation.
  - `annual-vat/{year}/export?format=pdf` goes through `IItalianVatAnnualSummaryRenderer`; the default answers 503 (`italian_vat_annual_pdf_unavailable`). XML and JSON are complete.
  - Kept as in the legacy backend: the LIPE list is not paged; `ready` does not check the current status (a transmitted or rejected file with a valid signature can become ready again, and then be regenerated); `ready`, `signature` and `finalize` keep the refreshed data when they answer 422; VP boxes 9 to 11 and 13 are never filled from the settlements.
  - Deliberate differences: the annual summary leaves out soft-deleted register lines (the legacy backend included them); `year` in the annual and pro-rata routes is 1 to 9999; pro-rata amounts above 9999999999999.99 are 422; problem codes are the legacy codes prefixed `italian_vat_`; a missing company VAT number is `italian_vat_lipe_vat_number_missing`.
- journal numbering and lost updates (FIX2): journal numbers, subledger settlements, several settings screens, contact billing addresses, document templates and same-day exchange rate syncs are saved again, and the quarterly VAT interest is booked when the settlement is posted (account `7500` is created when none is configured). Open points:
  - `EfRepository.ListAsync` and `Query()` stay `AsNoTracking`: attach (`Update`) or reload with `GetByIdAsync` before changing a record. The audit covered mutations, not reads made before a pending change is saved.
  - Journal numbers have no concurrency token or row lock (the legacy backend locks the sequence): two simultaneous postings can end in a 409 that the caller must retry.
  - A settlement posted before this change and not yet paid has no interest entry: book it by hand.
- italian-vat (slice B5e): 11 endpoints under `/api/v1/italian-vat` (`plafond/check`, `plafond/exporter`, `plafond/exporter/evaluate`, `plafond/monitor`, `plafond/declarations/{id}/revoke`, `receipts/by-rate`, `receipts/ventilation` and `/preview`, `goods-movements`, `goods-balances`), with unit and HTTP tests (compiled, run by CI only). Reusable types: `ItalianVatPlafondGuard`, `ItalianVatExporterPlafondService`, `ItalianVatVentilationCalculator`, `ItalianVatGoodsStock`, `ItalianVatSectionProvider.ResolveAsync`, `ItalianVatPlafondExceededNotification`. Open points:
  - The TD21 self-invoice draft of the splafonamento (the legacy backend module "Esterometro") is not ported: that module must handle `ItalianVatPlafondExceededNotification`, once per mode and period key.
  - There is no notification dispatcher: the splafonamento alert is an operations alert (severity critical, in the locale of the request that raised it), raised once per mode and period; the key is stored in brackets at the end of the message.
  - The plafond guard answers `plafond/check` only; orders and invoices do not call it yet (invoice issue keeps its own consumption rules).
  - Kept as in the legacy backend: lists are not paged; the goods balance check ignores sectional and date (a back-dated exit can use later receipts); balances show quantities with two decimals; takings by rate accept any nature at a positive rate and drop it.
  - Deliberate differences: dates must be `yyyy-MM-dd`; `as_of` of the exporter plafond is limited to years 2 to 9998; amounts above the column precision are 422; `purchase_basis` entries are returned with an explicit `nature` (null when not sent).
- italian-vat-b5f (CU, F24 and `/api/v1/tax`; completes B5: every route of `italian-vat.md` (48), `swiss-vat.md` (26) and `app-v1-tax.md` (4) is declared by a controller):
  - The CU PDF needs a host renderer (`IItalianVatCuRenderer`); the default answers 503. The CU file offsets are those of the legacy module and must be checked with the Agenzia delle Entrate control software.
  - As in the legacy backend: building the CU never removes a certification whose register lines disappeared, `POST /tax/preview` needs the write level of `invoicing`, and the preview ignores `enabled` inside `fund` and `withholding`.
  - Deliberate differences: `/{year}` must be 1 to 9999 (404 otherwise); F24 amounts above 9999999999999.99 are 422; CU reason codes longer than two characters are stored and flagged instead of failing; ENASARCO parameters are tenant rows only (no shared rows, the reference figures cover them).
- sdi-b6a (`fpa-documents`, `sdi/*`, `italy/sdi-pec/test-connection`; SDI settings, `sdi-channel` and the webhook are B6b, the sales invoice SDI endpoints are B6f):
  - Channels: only `manual` (the identifier is the file name) and `local` (development stand-in) send; `pec` and every intermediary are refused with 502 `sdi_provider_error` and recorded as failed. No signing of outbound files.
  - Since B6b the mailbox columns and `sdi_configurations` are written by `settings/sdi-channel` and `settings/sdi`. The file counter lives on the tenant; a configuration row is only created by the first `PUT settings/sdi`.
  - Not ported: the public administration module rules (IPA lookup, CIG/CUP obligations, split payment, NSO), withholding tax, pension fund, `sdi_extra`, vehicle data, the simplified (FSM10) builder, linked document number and project references, per line nature and `sdi_data`, attachments, `sdi_excluded`; the SDI uuid links, rejection events, PA deadline expiry and receipt polling.
  - The file is checked against the XSD before every send; it does not go through the fiscal-engine preflight pipeline.
  - The file: the ENASARCO block uses the stored rate (amount/base for older rows) with reason `Q` for a single mandate, else `R`; the street number is emitted as `NumeroCivico`; quantities keep up to 8 decimals and unit prices 4 to 8.
  - Rendering: the `assosoftware` stylesheet is not bundled (a built-in plain page answers); an envelope without a stored file is 404; both HTML endpoints send a sandbox content security policy.
  - Passive import: `preview_only` also accepts `true`/`false`. Every reception (`receive-xml`, `import-sdi`, `sdi/passive/import`) now records an inbound envelope and stores its file. Signatures are verified against the embedded certificate only, never its chain.
  - `resubmit-and-send` refuses a transmission still in flight (claim younger than 15 minutes); as in the legacy backend a rejected envelope can be resubmitted more than once inside its 5 day window.
  - The connection test accepts SMTP ports 465/587/25 and IMAP 993/143 (STARTTLS on the non implicit ones); it has not been tried against a real certified mail provider.
  - Master data, schema and connection messages are English only; the detail of a channel refusal is in `sdi/transmissions`, not in the 502 body. `document_number` of an envelope is kept to 50 characters.

- sdi-b6b (`settings/sdi-channel`, `settings/sdi`, `webhooks/sdi/gateways/{tenant}`, `swiss-fiscal`; 12 endpoints, tests compiled and run by CI only):
  - No queue and no inbound reader: `settings/sdi-channel/poll` runs inline and only records `sdi_last_poll_at` for the `manual` and `local` channels; the certified mailbox, the intermediaries and the inbound processor are not ported, so a poll and a verified webhook (202) read no document.
  - Quarantine: the list is ported, nothing writes quarantine rows, and retry is a stub (422 for a quarantined message of the tenant, 404 otherwise).
  - Webhook: `openapi` (query token), `acube` (bearer) and `invoicetronic` (HMAC signature, 5 minute window) are verified; `aruba` is not ported and always answers 401. The legacy sandbox tenant guard is not applied. `webhooks/sdi`, `webhooks/sdi/incoming-invoice` and `sdi/webhook` are not part of this slice and stay unported.
  - Channels `pec` and the intermediaries can be chosen and configured, but sending through them is still refused (502).
  - `GET settings/sdi` creates no row (the legacy backend uses `firstOrCreate`); the progressive shown is the larger of the configuration and tenant counters.
  - Secrets are protected with ASP.NET Data Protection, so values encrypted by the legacy backend cannot be read after a data migration. The certificate is stored but outbound signing is not ported; `encrypted_credentials` of `sdi_configurations` is never written; `sdi_pec_first_sent_at` is never written.
  - The mailbox host check honours `Sdi:AllowPrivateMailHosts`.
  - QR-bill: the PDF comes from a minimal own writer (Helvetica; characters outside Latin-1 become `?`), is not byte compatible with the legacy dompdf output and was not validated with the SIX tools. The QR encoder duplicates the desktop one, which Infrastructure.Desktop keeps to itself.
  - `swiss-fiscal/fiscal-documents` only builds the Italian document, with the limitations of the B6a writer. `camt054` refuses documents with a DTD.
  - Fiscal rule violations are 422 `swiss_fiscal_rule_violation` with an English reason inside the translated detail; field validation messages are English only.
- swiss-ebill B6c (`swiss-ebill/settings` 4, `swiss-ebill/issuers` 8, `swiss-ebill/participants/lookup` 1; module `swiss_ebill`, GET needs read, everything else write, the lookup included as in the legacy backend):
  - The sandbox / demo tenant sink-hole (Mod 105) is not ported: those tenants do not exist here. The production refusal of the simulator is driven by `SwissEbill:AllowSandboxSimulator`.
  - The HTTP gateway is written from the legacy client and was only exercised against stubs, never against SIX Paynet or PostFinance. It differs on purpose: only public https addresses are reached and redirects are not followed, transport error texts are not repeated to the client, and the token cache key also covers the address and the secret.
  - The certificate and private key are stored encrypted (ASP.NET Data Protection, so legacy ciphertexts cannot be read); the private key signs submissions of the HTTP gateway (`X-Payload-Signature`), the certificate is not used.
  - Lookup errors are 502 `gateway_unavailable` / `gateway_error` as in the legacy backend. A failed connection test is a 200 with the outcome. `customer_id` of the lookup is only checked for its format, as in the legacy backend it is not used.
  - The webhook secret returned by the two rotate endpoints is part of the response stored for replay when the client sends an `Idempotency-Key`; that stored body is encrypted at rest (see "Idempotency") and is never replayed after its 24 hour lifetime (there is no purge job, so the encrypted row stays until the key is used again). The request fingerprint of the same table is still an unsalted SHA-256 of the request, bodies carrying passwords included.
  - Field validation messages are English only.
- swiss-ebill B6d (`swiss-ebill/customers` 3, `dashboard` 1, `invoices` 2, `transmissions` 6, the anonymous webhook `webhooks/swiss-ebill/{slug}` 1; GET needs read of `swiss_ebill`, the rest write):
  - There is no job queue. Send, revise and retry deliver within the request after the transmission is saved as `queued`; a gateway failure, transient ones included, gives `failed_technical` after one attempt (no backoff, `next_retry_at` is never set) and is retried by hand with the same gateway idempotency key. The answer is still 202. Bulk verification also runs within the request (202, one lookup per customer, so a large "all customers" run is slow) and its message no longer says it runs in the background.
  - Not ported: the listeners (automatic send of posted invoices, rejection notification to the user, reconciliation on payment), the domain events, the automatic transmission job, the status poller command (the gateway status call is ported but nothing calls it, so status changes arrive only through the webhook), the camt.054 settlement (`settled_amount` stays 0 and `paid_reconciled` only comes from a gateway notification), the demo tenant sink-hole and the metrics.
  - The courtesy PDF is not rendered, even when `attach_courtesy_pdf` is on (`pdf_sha256` is null).
  - The payment slip of the payload is resolved from the tenant IBAN / QR-IBAN and the company preferences only: stored QR references of the invoice are ignored (the reference derives from the invoice number), project retention is not subtracted, debtor and character set are not validated, and the creditor keeps its structured address and real country (the legacy backend re-parses address lines and defaults to CH).
  - The SOAP recall and status calls send the transaction id, which the legacy client omitted. The HTTP gateway (submit, recall, status) was only exercised against stubs, never against SIX Paynet or PostFinance. The sandbox simulator keeps its transactions in memory, so after a restart they cannot be recalled.
  - Webhook: JSON only; the signature is checked before the body is parsed; 1 to 200 events per call, each saved on its own; event ids are at most 120 characters. The mutual TLS headers are ignored (401) unless `SwissEbill:TrustMtlsProxyHeaders` is on.
  - No row locks or concurrency token (legacy `lockForUpdate`): a webhook racing a recall, or two simultaneous sends of one invoice, are not serialised. Clients should send an `Idempotency-Key`.
  - Dashboard `from` / `to` must be `yyyy-MM-dd`; empty amounts are `{}`; the list follows the grid protocol (`per_page` at most 100) and its `search` matches transaction id, recipient id and invoice number.
  - A 422 `payload_invalid` carries the `violations` member of the problem details.
- fiscal-engine and fiscal charges of sales invoices (B6e):
  - Stamp duty and ENASARCO are derived by `InvoiceFiscalApplier` (legacy `InvoiceFiscalService`) on every issue path (all go through `InvoiceIssuer`) and when a stored draft is posted. As in the legacy backend, updating a document never recomputes them, and the tenant `preferences.fiscal` defaults only feed the preview.
  - Not ported from the same the legacy backend service: pension fund and withholding tax on creation, the flat-rate (RF19) regime refusals, the declaration of intent effects on the lines (VAT zeroing, nature N3.5, automatic resolution; a linked declaration only triggers the stamp duty), CHF cash rounding and per line nature. Only the nature next to a VAT rate, N3.5 without a declaration and the credit note adjustment are refused. A document without lines keeps its stored totals.
  - ENASARCO figures at issue: the parameters of the company for exactly that year and mandate type, else the reference figures of 2024-2027, else 422. The nested `enasarco.rate` is ignored (as in the legacy backend). The annual minimum is topped up on the first document of the year even when it exceeds the document, so the amount due can be negative (as in the legacy backend).
  - The annual ceiling is serialised by the number series while a document is issued, not when two stored drafts of one principal are posted at once (the legacy backend takes an advisory lock).
  - Applying a credit note and the receivable reconciliation use the amount due of the credit note. Credit exposure figures still use the gross total. The legacy `Domain.Entities.Invoice` stack (`Features/Invoicing`, report builder, bank reconciler) is untouched.
  - The accounts `2240`, `6810` and `6470` are created on first use when the chart lacks them.
  - fiscal-engine: the tax resolution of a supply (`resolveTax`) and the RFC 3161 timestamp bridge are not ported. The Swiss VAT features do not read `fiscal_rules`,. Since B6f a non public administration SDI send goes through the preflight pipeline (FPA12 keeps the direct XSD check). The pagoPA and XBRL schemas are structural profiles, not official schemas. XSD messages are the .NET ones, not the libxml ones.
  - fiscal-engine rules: an update compares `valid_to` with the stored `valid_from` and runs the overlap check with the resulting `is_active` (the legacy backend looked at the payload only). The overlap check takes no lock. The preflight switch is the `FiscalEngine` configuration section (`PreflightEnabled`, `DisabledSchemas`).
- Tenant isolation and cross-tenant reads (FIX3):
  - `ITenantProvider.BeginGlobalScope()` only concerns writes (legacy `runAsGlobal`); it never lifts the tenant query filter. Code that must find or read another tenant's rows injects `ICrossTenantReader<T>` (legacy `withoutGlobalScopes`), which lifts the tenant filter only: soft-deleted rows stay hidden, also where the legacy backend would have read them (invitations, RFQs). Its predicate is the only isolation, and `CrossTenantReaderUsageTests` lists the reviewed callers.
  - Security audit events raised while no tenant is active (the account routes under `auth/` do not resolve a tenant context) are stored without a tenant, so no tenant sees them in its audit list. Which tenant the legacy backend records for them was not checked.
  - A SCIM token of a suspended or archived organization gets 403, as in the legacy backend. Invitation, RFQ portal and eBill webhook calls do not check the organization status.
- sales invoice leftovers (B6f; 11 endpoints under `sales/invoices`: `send-sdi-bulk`, `{id}/generate-sdi-xml`, `{id}/send-sdi`, `{id}/sdi-logs`, `{id}/qr-bill`, `{id}/generate-qr-bill`, `{id}/download-qr-bill`, `{id}/evaluate-customs-origin`, `{id}/cross-border-readiness`, `{id}/reminders` GET and POST; tests compiled and run by CI only):
  - Still unported sales invoice routes of the legacy backend, outside this slice: `sales/invoices/{id}/italian-translation-print` (platform localization) and `documents/{type}/{id}/pdf|email|emails|locale` for invoices.
  - No audit ledger: `SDI_SENT` and the `audit.access` entries (EXPORTED) are not recorded; the document events `sent_to_sdi`, `sdi_send_failed` and `reminder_queued` are.
  - SDI: the channel limits of B6a apply (only `manual` and `local` send). The send rules are shared with `fpa-documents/{id}/resubmit-and-send`. Not ported: public administration rules and SDI uuid links. Per invoice bulk errors are English only. An invoice of another tenant is reported as not found (the legacy backend has a separate "forbidden" outcome). The bulk request runs inline, one invoice after the other.
  - `generate-sdi-xml`.
  - QR-bill: `invoice_qr_bill_data` (per invoice QR-IBAN and SCOR reference) and the project retention are not migrated, so the amount is total minus paid. `invoices.qr_reference` is stored on first use, also by a GET (as the legacy backend). Validation violations are the Italian messages of the existing payload builder. The SVG and PNG are drawn by own code (not byte compatible with sprain/swiss-qr-bill) and were not validated with the SIX tools. The three routes return no PDF, as in the legacy backend.
  - Customs origin: the product master is not migrated, so the preferred agreement of the products is ignored.
  - Cross-border readiness: without the product master a line is a goods line when it names a product or a TARIC code, the product tariff code and origin are not used as fallback, and every goods line reports `net_weight_missing`: a cross-border document with goods is never `ready`.
  - Reminders are only stored as `queued`: there is no mail transport and no queue, so nothing is sent, the PDF attachment is not built, and the daily `invoices:send-reminders` run is not ported. The legacy fallback creditor address (a fabricated Zurich address when the company has none) is not reproduced: such a reminder has `qr_bill_attached = false`. Validation messages of the reminders are English only.
- journal posting of money movements and accruals (B3p1: commissions, bad debt provisions, customer receipts, supplier payments including payables batches and payment runs):
  - As in the legacy backend, each payment of a run books its own entry (`supplier_payment`, source = the payment). A receipt or payment of a document that is not in the ledger books nothing; receipts that waited are booked when the invoice is issued. Supplier documents are only booked at reception here, so there is no later catch-up for supplier payments (legacy `postWaitingSupplierPayments`, due when a later posting path is ported).
  - Roles without a configured account fall back to the standard accounts (1000, 1020, 1100, 2000, 4090, 6800, 6960), created on first use. Unlike the legacy backend, a configured receivables or payables account is not re-flagged as a reconciliation account.
  - `bank_account_id` of `sales/invoices/{id}/payments` stays a ledger account (existing contract of this API, the legacy backend has no such field); bank matching passes the ledger account of the statement bank, which the legacy backend leaves to the resolver.
  - The bad debt provision of a foreign currency is converted at the reference date. The legacy backend books the foreign figure as accounting currency; converting was kept on purpose, so a later release at another rate can leave an exchange residue on the provision account.
  - Entry descriptions are English only (the legacy backend translates the provision description). The `PaymentAllocated` event for the currency engine, the customer ledger event of a receipt and the Treasury payment batches and collections (`treasury_payment_line`, `treasury_collection`) are not ported.
  - No row locks: a concurrent double posting is stopped by the unique libro giornale number (the second request fails and rolls back), not by a lock.
  - Account validation (`IChartAccountLookup`) reads the chart of accounts since B3p3.
  - Test support fixed on the way: `SeedBankingLedgerAsync` no longer seeds a ledger twice. Bank statement auto reconciliation failed with an entity tracking conflict and now works on the tracked line.
- journal posting of the supplier side and of the tax settlements (B3p2):
  - These notes replace the earlier ones that say the procurement, passive invoice, GR/IR or VAT settlement postings are stand-ins or post other accounts. The rest was done in B3p3 (below).
  - Accounts follow the legacy backend and are created on first use (1200, 2010, 2015, 2200, 2210, 2230, 2235, 3805, 6000, 6575, 6810, 7500, 1400, 2000 and the GR/IR accrued account). The accounts are matched by code, so a chart that uses one of these codes for something else receives the postings there.
  - Goods receipts are dated the day the goods were received (the legacy backend: the day of the request) and a receipt whose accepted goods have no value books nothing (the legacy backend refuses it). Receipts, returns and landed costs now need an open fiscal period. An inspection after the receipt does not adjust the accrual, as in the legacy backend. Stock bookings of these routes are described in the inventory entry on goods-receiving movements.
  - A return books the goods at the received cost; the supplier credit note of a return books the credit when it is received, so recording its reference books nothing. A landed cost is booked in its own currency (the legacy backend books the figure as accounting currency).
  - Supplier documents: a foreign currency without exchange rate is refused, so a FatturaPA file in a currency other than the accounting one cannot be imported (as in the legacy backend; only the QR-bill scan accepts a rate). Totals that are not net plus VAT (plus a charged stamp duty) are refused as unbalanced. Discount lines are netted on their account (the legacy backend adds their absolute value).
  - The GR/IR clearing of a supplier invoice applies only when a matching run exists at posting time; documents are posted when received, so in practice they are booked as a cost, as in the legacy backend. There is no "post pending documents" command, so no supplier payment can be waiting for a posting.
  - A GR/IR closing is saved with its accrual and then reversed when due; a reversal the ledger refuses stays pending. The scheduled "reverse all due" command is not ported. The legacy backend's concurrency locks are not ported.
  - VAT settlements: the flat-rate adjustment now has the legacy sign (ledger VAT minus flat-rate VAT) and a ledger that changed after the calculation gives 409 `ledger_tax_settlement_ledger_changed`. Not ported: acquisition tax calculation, protocol numbers and the covering or later settlement checks.
  - Fixed on the way: the first goods receipt of a tenant without procurement settings added the settings row twice and answered 409.
- sales posting and the last stand-ins (B3p3):
  - These notes replace the earlier ones about the `DeferredChartAccountLookup`, a missing posting role refusing an invoice, and item-derived `sales-register` VAT lines.
  - Invoices, debit notes, credit notes and self-invoices are booked as the legacy listeners do. Accounts are the configured roles, else the standard codes, created on first use (1100, 4000, 2200, 1400, 2160, 2205, 2240, 6810, 6470, 6975, 4090, 6960), so a missing role no longer refuses the issue. Configured receivables and payables accounts are flagged as reconciliation accounts. Code 4090 is shared by the sales returns and the cash discounts received, as in the legacy backend. Revenue lines keep their competence period.
  - Not ported because the .NET documents have no such data: line revenue, tax and cost centre accounts (`items.*.revenue_account_id`, `tax_account_id`, `cost_center_id`), withholding suffered, pension fund contributions and the CHF cash rounding of the document total (`rounding_amount` stays 0; the ledger rounding line of at most 0.05 exists). Accounting audit rows are not written.
  - A credit note of a split payment invoice is marked split payment. A self-invoice has no amount due (`AmountDue` is 0). A credit note's VAT reversal goes to 2205 under split payment in every country, while an invoice uses 2205 only for Italian tenants (as in the legacy backend).
  - `sales-register`: amounts keep the sign of the journal line (the legacy backend takes the absolute value, which adds the deducted VAT of a down payment instead of taking it off) and only the output side of a self-invoice is counted (the legacy backend counts both sides). Zero-rate lines have no VAT line in the ledger, so they are not listed, as in the legacy backend.
  - Purchase orders: approval books 6990 / 3990 in the management ledger in the order currency (the legacy backend books the figure as accounting currency). A refused commitment (no open period, no rate) is logged and does not block the approval (the legacy backend books it from a queued listener). Cancelling reverses only a commitment that was booked (the legacy backend also books a release for orders that never had one).
  - VAT accounts: settings plus the new `vat_codes.gl_sales_tax_account_id` / `gl_purchase_tax_account_id` columns (no endpoint writes them, as in the legacy backend), else the standard codes of the country. This applies to settlement calculation and posting, VAT registers, the annual reconciliation and the national VAT returns. Paying a settlement with nothing to pay or below the minimum answers 422.
  - Done in this repository (tracker B3p4): the legacy desktop handlers (purchase invoice, depreciation, VAT return, bank reconciliation) book through `Accounting/LedgerEntryWriter` into the module journal (`LedgerSourcePoster`), and the manual prima nota commands (`CreateJournalEntry`, `CreateGeneralLedgerEntry`, `PostJournalEntry`, `ReverseJournalEntry`, accounting templates), the trial balance, the account ledger, the chart of accounts query and the Erario c/IVA reader (`ErarioLedgerReader`, used by the two VAT reconciliations) read and write the module chart and journal through `Accounting/DesktopJournal`. `Infrastructure.Desktop` maps the module ledger tables (it reuses the `Infrastructure` entity configurations for the chart, fiscal calendar, journal, subledgers, posting accounts, ledger settings and exchange rates, and cuts off the platform tenant, cost center and profit center tables), has `DesktopLedgerRepository<>`, `DesktopLedgerUnitOfWork`, `DesktopTenantProvider`/`DesktopCurrentUser` adapters and `DesktopTenantRepository` (the platform tenant built read-only from the legacy tenant row), and the legacy `ChartOfAccount` is mapped to `legacy_chart_of_accounts` (migration `AddModuleLedger` renames the table, data kept, and creates the module `chart_of_accounts`). The fiscal year of a posting date is opened on the desktop when none exists (`DesktopFiscalCalendar`, calendar year, twelve periods). `LegacyLedgerMigrator` moves the legacy `chart_of_accounts` / `general_ledger_*` rows of a tenant into the module chart and journal (idempotent: source `legacy_general_ledger` with the legacy entry id; accounts matched by code; reversal links restored; entries it cannot move, such as unbalanced ones, a closed period or an unknown account, are reported and retried at the next run), and `LegacyLedgerUpgradeHostedService` runs it for every tenant when the desktop host starts. The legacy rows stay in place as the archive. Deviations and gaps:
    - The original source kind and reference of a legacy entry (`source_document_type`, `reference_id`) is not carried: the migrated entry keeps the number, dates, description and lines, its source is the legacy entry. A legacy entry in a period closed or locked in the module is not migrated.
    - The desktop host must call `AddInfrastructureServices` (it now registers the module ledger) and `AddApplicationServices` (it registers the journal posting chain with `AddDesktopLedger`); a tenant created after the host started gets its module chart from the next start, or by calling `LegacyLedgerUpgrade.RunAsync` after creating it. Nothing of this could be run on a desktop host from this repository: the WPF client lives in `C:\dev\fattura-facile\desktop` and its prima nota, trial balance and account ledger screens, which still show `ChartOfAccount` / `GeneralLedgerEntry` rows through the generic record handlers (`AddRecordHandlers<ChartOfAccount>`, `<GeneralLedgerEntry>`, `<GeneralLedgerLine>`, kept), have to be pointed at the commands and queries above. The legacy `JournalRules` posting helpers, `JournalNumbering` and the sync mapper of the legacy rows (`LedgerApiMapper.BuildJournalBody`) are kept for the legacy rows only.
    - The Windows-only `Infrastructure.Desktop` code (mapping, repositories, adapters, upgrade service) has no unit tests in `FatturaFacile.UnitTests` (it targets `net11.0-windows10.0.19041.0`); the Application services it drives are covered there, the mapping, the `AddModuleLedger` migration over a database with legacy rows and the upgrade were checked with a throwaway program, not with a test project.
- `academy` (slice C1a): the 11 endpoints are ported. Deviations and unported behaviour:
  - **ERP events (FU1):** the business flows offer their events to the Academy through `IAcademyErpEventPublisher` (a
    MediatR `AcademyErpEventNotification` published after the save of the handler; tenant and user aware, failures
    logged and swallowed, no-op without a tenant, and the completion ignores non-sandbox tenants). Wired:
    `invoicing.invoice.drafted|posted`, `sales.order.created|approved`, `procurement.purchase_order.approved`,
    `procurement.goods_received`, `general_ledger.journal.posted`, `general_ledger.period.closed`,
    `treasury.bank_reconciliation.completed`, `hr.employee.hired`, `accounting.payroll.run_finalized`. Still missing:
    `hr.leave.approved`, `inventory.movement_created` and `mfg.mrp.completed` (their modules are not ported, so the
    three missions `hr-approve-leave`, `wh-stock-movement` and `wh-run-mrp` cannot complete and their tracks issue no
    certificate). A handler inside a transactional request publishes before the commit; the sales CreateInvoice emits
    the invoice as posted, so it publishes both invoice events.
  - The Academy domain events (`academy.mission.started|completed`, `academy.track.completed`, `academy.certificate.issued`)
    are not raised.
  - Contextual help: a tenant article wins only when its pattern matches the route (the legacy backend adds the tenant bonus to
    non-matching ones too, so any tenant article would win).
  - Classroom cohort: `track_ids` must be visible to the tenant (the legacy backend accepts a track of another tenant); `due_date` is
    `Y-m-d`; an unknown join code is 404 (the spec lists 422).
  - Certificate PDF: written without a PDF library (A4 landscape, Helvetica, vector QR code), so the layout differs from the
    DomPDF one and characters outside Latin-1 print as `?`. The verification address uses the scheme and host of the request.
  - The per-route throttle of the authenticated routes (60 per minute) is covered by the global limiter only; the public
    verification keeps 30 per minute (`RateLimiting:AcademyVerificationPermitsPerMinute`).
  - `locale` of the mission endpoints is read from the query string only.
- `adventure-parks` ppe, daily opening check and workshops (slice C1b): the 15 endpoints are ported. Deviations and unported behaviour:
  - Role semantics: the previous implementation "manage" (owner, admin, accountant, manager, or the grants `adventure_parks.write` / `adventure_parks.*`) versus
    "operate" (also operator) is modelled by the `adventure_parks_manage` pseudo module (seeded in `module-permissions.json`), checked
    declaratively before validation. Inspections and daily checks need only the `adventure_parks` module.
  - PPE delete: refusal while the status is IN_USE is ported; the check for an item out on a ticket is `PpeAssignmentUsageChecker`
    (an assignment without a return, slice C1c). A workshop that a school booking holds cannot be
    deleted (`SchoolBookingUsageChecker`, `IWorkshopUsageChecker`, slice C1d).
  - Serial codes are unique per tenant among live rows (filtered unique index on `deleted_at IS NULL`); batch numbering also
    skips the serials of deleted items (`IPpeSerialRegistry`). Spec and the previous implementation disagree on batch body fields: only prefix, count and
    the shared fields are read. Serial taken and an inverted height or weight range are 422 field errors.
  - PPE list: category, size and status filter in the database; the case-insensitive search and the serial ordering are in memory.
  - Workshops: a standard (global) workshop cannot be deleted; updating one creates (once) or reuses the company copy of the same code,
    which then replaces the standard row in the list. Price is rounded to 2 decimals. Four standard workshops are seeded (it, en, de, fr).
  - The waiver templates, the school bookings, the public routes and the dashboard came with slice C1d.
  - Translations (5 locales) for messages, problems and the frontend dictionary are in `adventure-parks.json`.
- `adventure-parks` tickets, slots and lookups (slice C1c): the 15 endpoints are ported (`slots` 5 including `slots/availability`,
  `tickets` 9, `lookups` 1). Deviations and unported behaviour:
  - Slot writes need the manage grant; booking and the dressing desk (assign-ppe, return-ppe, briefing, start-course, no-show) need
    only write access to the `adventure_parks` module, so an operator can run the desk.
  - Booking is not race-safe: the previous implementation `lockForUpdate` on the harness stock has no equivalent, so two simultaneous bookings can
    both pass the stock check. Idempotency-Key still protects a retried request.
  - A slot whose end is not after its start is a 422 `slot_invalid`. On update
    only the sent time is replaced and compared with the stored one. A null `wristband_color` on update is ignored. A missing colour on
    create takes the first palette colour not used by another slot (then wraps). Colours are checked against the default palette,
    not the park palette.
  - Problem codes `adventure_parks_invalid_transition` and `adventure_parks_participant_not_found` carry the module prefix because the
    unprefixed keys already belong to the eBill module. An unknown ticket id is 404 `ticket_not_found`; an unknown slot of a booking is
    the 422 field error `adventure_parks_slot_invalid` on `slot_id`.
  - Ticket lines are listed by size order and participants by signer then name; the booking code is unique per tenant (collision check
    filtered by tenant, retried until free; that retry loop has no test because a collision cannot be forced).
  - `assign-ppe` is not wrapped in the pipeline transaction, on purpose: an item found past its life is blocked and that status change
    must survive the refusal.
  - The park configuration (`ParkConfig`) is read only: the previous implementation has no route that writes it (so none of the 43 routes of the module
    is a ParkConfig write) and the defaults apply until a row is seeded by other means.
  - Signing the waiver, the public waiver page, participant registration, the dashboard and school bookings came with slice C1d; the
    desk tests now register their visitors through the public sign route (see below).
- `adventure-parks` school bookings, public waiver and dashboard (slice C1d): the last 13 endpoints are ported, so all 43 routes of the
  module exist (`school-bookings` 9, `public/*` 3, `dashboard` 1, plus the 30 of C1b and C1c). Deviations and unported behaviour:
  - School bookings: reads need the `adventure_parks` module; writes also need the manage grant (`adventure_parks_manage`). Generating
    the invoice needs write access to the new pseudo module `adventure_parks_invoice` (owner, admin, accountant, or the grants
    `adventure_parks.invoice` / `adventure_parks.*`): a manager can run the bookings but not invoice them.
  - The body is read with `JsonFieldReader` (absent, null and value are different; type errors are reported together with the rule
    errors). `workshop_ids` of the quote is read as `workshop_ids`, `workshop_ids[]` or `workshop_ids[n]`. The quote takes its numbers as
    text, so `x` is a 422 `must be an integer` like in the legacy backend. Money is computed in cents; the VAT rate of a booking is 10.
  - The picnic capacity check (sum of the seats of the other bookings of the day against the park capacity) is not locked: two
    simultaneous requests can both pass it, like the booking of C1c.
  - `generate-fattura-pa` creates the invoice through the standard invoice issuer, so it is **posted at once** (the previous implementation left a draft
    for the user to review). It needs an accounting currency rate and an open fiscal period like any other invoice. The customer contact
    is the one of the booking or a found-or-created customer whose SDI code is the IPA office code; the invoice carries the CIG, the CUP
    and the order reference (block `order`, the mechanographic code, the visit date), the split payment flag and one line per workshop
    for the paying students plus the charged teachers, then a free-of-charge line for the free teachers. The texts come from the
    translator (`adventure_parks.invoice.*`) with an English fallback. The booking is locked once invoiced (update 422
    `already_invoiced`, delete 422 `booking_locked`). A completed visit can still be invoiced.
  - Public routes are anonymous, outside CSRF, and throttled to 30 requests a minute per client address (`park-waiver` policy,
    `RateLimiting:ParkWaiverPermitsPerMinute`). The sign route validates before it looks up the token, as a legacy form request does, so
    an unknown token with a bad body is a 422 and with a good body a 404 `ticket_not_found`. The token resolves the company across tenants
    (`ICrossTenantReader`, then `SetTenant`), like the RFQ portal.
  - Signing: the number of people (signer plus minors) must equal the headcount of the ticket (422 `headcount_mismatch`); a second
    signature is 422 `waiver_already_signed`. Each person gets the harness size of the booked lines that fits the measures best (exact
    size first, then the closest). The minors are stored as participants flagged minor; the IP address and the user agent (cut at 500
    characters) are kept with the waiver. The size recommendation follows the size table (first range that holds both measures, XL as the
    fallback).
  - The waiver texts (it, en, de, fr, version v1) are seeded as global rows (`AdventureParksWaiverSeeder`, idempotent, restores edits);
    a company text of the same version and locale wins; a missing locale falls back to English, then Italian, then any text.
  - Dashboard: the day defaults to today; the alerts count items blocked, with an overdue inspection and expiring within the alert window;
    `PpeAlertScanner` is shared with `ppe/alerts`.
  - Tests: the unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The behaviour was
    exercised through a throwaway harness over the integration host (EF model, DI, the anonymous flow, every school booking route,
    roles, tenant isolation, the invoice and its PA fields, OpenAPI).
- `agent-commissions` agents, zones and rules (slice C1e, 1/3): 15 endpoints under `/api/v1/agent-commissions` are ported: `agents` (5: list,
  create, show, update, delete), `representatives/available` (1), `zones` (4), `rules` (5, including `rules/resolve`). The ledger, the
  fiscal parameters, ENASARCO overview, exports (C1f) and the statements (C1g) are not ported. Deviations and unported behaviour:
  - Relation with the B1d routes (`/api/v1/invoicing/{commission-settings,commission-statements,commissions/accrue,sales-targets,sales-teams}`):
    they are two route families over one table only. The the previous implementation module "agent-commissions" (Mod 041) reads `sales_representatives` and nothing
    else of the invoicing commissions (`sales_commissions`, `sales_commission_statements` are not touched), so `agc_agent_profiles.sales_representative_id`
    points at the representative that B1d already maps (`SalesRepresentative`), and the module keeps its own tables (`agc_zones`,
    `agc_agent_profiles`, `agc_commission_rules`, `agc_commission_rule_tiers` now; `agc_entries`, `agc_entry_movements`,
    `agc_agent_year_balances`, `agc_fiscal_parameters`, `agc_statements`, `agc_statement_lines` with C1f and C1g). No representative is
    created, changed or deleted by these routes (`representatives/available` only lists the ones without a profile); the B1d journal poster
    (`ICommissionJournalPoster`) is not involved. The ENASARCO code of B3l (`Application/Ledger/Enasarco`) is the one C1f reuses.
  - Authorization: the whole family needs the `agent_commissions` module (already seeded, read for owner, admin, accountant,
    accountant_readonly and sales_manager, write for the same without accountant_readonly). The the previous implementation policy method `manage` is the module
    write level here and `viewAny` its read level. The pseudo module for the `settle` policy (approval and payment of statements, fiscal
    parameters, exports) is added with C1f and C1g. The module write grants include `agent_commissions.settle` (as the former configuration file
    does), which the previous implementation policy `manage` did not list: C1f tightens it (see the C1f entry).
  - Bodies are read with `JsonFieldReader` (absent, null and value differ; JSON type errors come together with the rule errors). `exists`
    and `unique` rules of the form requests are checked by the handler after the format rules pass (field error `errors.<field>` with a
    stable code: `agent_commissions_representative_invalid`, `agent_commissions_representative_taken`, `agent_commissions_parent_invalid`,
    `agent_commissions_rule_agent_invalid`, `agent_commissions_category_invalid`, `agent_commissions_customer_invalid`,
    `agent_commissions_zone_invalid`, `agent_commissions_zone_code_taken`), so a request that breaks both kinds shows the format errors first.
    The business refusals keep the previous implementation (422 `invalid_parent`, `invalid_tiers`, `rate_required`); a missing record is a 404 with
    `agent_commissions_{agent,zone,rule}_not_found`. Dates are `Y-m-d` only (legacy `date` accepts more formats).
  - Payloads: decimals are text with the legacy scale (`"5.5000"` rates, `"10.56"` amounts, `"7.50"` representative rate). The key
    `zone` of a rule and the keys `representative` and `parent_name` of an agent are always present (null when empty); the previous implementation omitted
    `zone` after create, update and in `rules/resolve` (relation not loaded). `rules/resolve` returns `{rule, fallback_rate, zone_ids}`;
    the fallback is the profile default rate (4 decimals), else the representative default rate (2 decimals), else `"0"`.
  - Lists are not paginated, rules by priority, name, id, zones by code (ordinal comparison; the previous implementation used
    the database collation), available representatives by name. `is_active` filters like `FILTER_VALIDATE_BOOLEAN` (1, true, on, yes are
    true, any other text false); a blank filter is ignored; `rules?agent_profile_id=` with a value that is not a UUID matches nothing.
  - Rules: tiers are sent as `tiers[{threshold_from, threshold_to, rate}]`, sorted by start, rounded (2 and 4 decimals) and replaced as a
    whole (null or empty removes them). A fixed rule stores rate 0 when the request sends `rate: null` (the previous implementation insert would hit the
    NOT NULL column). On update the rate check uses the values the rule will have (stored values for the fields not sent).
    Deleting a rule or a zone soft-deletes its tiers or detaches and deactivates its rules; deleting an agent profile leaves its
    rules and sub-agents as they are.
  - Uniqueness: one live profile per sales representative and one live zone code per company are enforced with filtered unique indexes
    (`deleted_at IS NULL`); the previous implementation index also counted deleted rows, so recreating a deleted profile or zone code failed with a 500.
  - Resolution (`RuleResolver`, `ZoneResolver`, reusable by the accrual of C1f): matching rule = active, agent's or general, every set
    dimension equal, inside the inclusive validity window; winner = lowest priority, highest specificity (customer 4, category 2, zone 1),
    agent over general, lowest UUID text. The zones of a customer come from the default (else billing first) address and the contact
    country; they are not memoised (the previous implementation kept a per-request memo and a `flush()` that C1f may need). `TieredRateCalculator` is ported in full
    for C1f; C1e uses only `IsContiguous`.
  - Translations (5 locales) for the messages (`saved`, `deleted`, `loaded`) and the problems are in `agent-commissions.json`; the keys of
    the statements, exports and mail come with C1f and C1g.
  - Tests: the unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The behaviour was
    exercised through a throwaway harness over the integration host (EF model and `EnsureCreated`, DI with validation, every route, roles,
    tenant isolation, Idempotency-Key, soft delete and recreate, OpenAPI).
- `agent-commissions` ledger, sync, fiscal parameters, lookups, ENASARCO overview and exports (slice C1f, 2/3): 10 endpoints under
  `/api/v1/agent-commissions` are ported: `ledger` (2: list, show), `sync` (1), `fiscal-parameters` (3: list, save, delete), `lookups` (1),
  `enasarco/overview` (1) and `exports/{cu,enasarco}` (2, CSV). The statements (C1g) are not ported. The accrual and eligibility maths
  follow the previous implementation (`CommissionAccrualService`, `CommissionEligibilityService`) with `decimal` (same rounding, half away from
  zero); the numbers below were driven through a throwaway harness over the integration host. Deviations and unported behaviour:
  - Invoice, payment and bank line observers are not ported: the previous implementation accrued commissions from model events (invoice issued, credit note
    issued, payment recorded, bank line reconciled or un-reconciled). Here `POST /sync` does the same work on demand: with `from` and `to` it
    accrues the invoices issued in the period (and re-evaluates their credit notes, collections and reconciliations) and always refreshes
    the open invoices (those whose commission is not fully released); without a period only the open invoices are refreshed. A reconciliation
    undone on an invoice that is no longer open shows only when a period that contains it is synchronised. Nothing runs on its own.
  - Product category rules never match: the `products` table is not modelled yet, so `IProductCategoryLookup` is a stub
    (`NoProductCategoryLookup`) that returns no category, so a rule that names a product category never matches. Replace the registration
    (it uses `TryAddScoped`) when products are ported.
  - Money rules checked with examples (CHF): 5.5 percent fallback rate on lines 1000.00 and 333.33 gives 55.00 and 18.33; a credit note of
    half the gross credits 27.50 and 9.17 (payable 27.50 and 9.16, `credit_note` movements -27.50 and -9.17); the tiered rule 0-1000 at 3 percent
    and 1000+ at 5 percent on lines 800 and 700 gives 24.00 and 31.00 (effective rate 4.4286, the base is cumulative over the year); a fixed
    10.00 over lines 100, 200 and 300 gives 1.67, 3.33 and 5.00 (the last line takes the remainder); a parent with `share_of_commission`
    20 on a 1000 line at 10 percent gives 80.00 and 20.00 (rate 20.0000), with `additional_rate` 2.5 it earns 2.5 percent of the base on top;
    on the collected basis the commission is released in proportion to the reconciled payments (`partially_eligible`, `release`, `reversal`
    when a reconciliation is undone). A `credit_note`, `release` or `reversal` movement is dated with the day of the synchronisation.
  - The fixed amount of a rule spread over lines whose bases add up to zero (a sale and a return of the same value) would divide by zero in
    the previous implementation and fail the whole synchronisation; here every line but the last gets nothing and the last gets the whole amount.
  - The statement entity and the `agc_statements` table exist only because the exports and the overview read them; they are filled by
    C1g. `agc_entries`, `agc_entry_movements`, `agc_agent_year_balances` and `agc_fiscal_parameters` are new. The year balances are also
    written by C1g (statement approval), so the overview shows zeros until then.
  - Authorization: the pseudo modules `agent_commissions_view`, `agent_commissions_manage` and `agent_commissions_settle` (seeded in
    `module-permissions.json`, as `adventure_parks_manage` before them) express the three the previous implementation policy methods, and a route needs both
    `agent_commissions` and the pseudo module. Reads (ledger, lookups, overview, fiscal parameters list) are `viewAny`; `sync` and the C1e
    agent, zone and rule routes are `manage`; saving or deleting a fiscal parameter and the two exports are `settle`. This tightens C1e: a
    member who only holds the grant `agent_commissions.settle` (and no role that reads the module) can no longer read or change agents, zones
    and rules; the settle-only member can still save fiscal parameters and download the
    exports. `agent_commissions.write` keeps reading and changing everything except the `settle` routes.
  - Messages follow the previous implementation defaults, so they differ between routes: the ledger list and the overview answer "OK", the single entry, the
    lookups and the fiscal list "Operation successful", saving and deleting the usual "saved" and "deleted", the sync a dedicated message
    (`agent_commissions.messages.synced`). The ledger is paged in memory after the filters are applied, and `meta.totals` is computed over the whole
    selection, not over the page. The fiscal list puts rows without a year last (PostgreSQL order).
  - Query strings: dates are `Y-m-d` only, `per_page` is 1 to 200, and the ledger `search` is a literal "contains" over the invoice number (the
    the previous implementation `LIKE` did not escape `%` and `_`). A bank statement line that was soft-deleted is not counted as reconciled.
  - Exports: UTF-8 CSV with byte order mark, `;` delimiter and the legacy `fputcsv` quoting (a field is enclosed when it holds `;`, a quote,
    a backslash, a line break, a tab or a space); every cell is neutralised against spreadsheet formulas. The header language is the
    requested `locale` (it, en, de, fr; any other value falls back to Italian) or, when absent, the language of the request. The CU file lists
    the statements paid in the year (one row per agent, causal `Q` for a single mandate and `R` for a multi mandate); the ENASARCO file lists the
    statements of the year by quarter.
  - Translations (5 locales) for the new message, problems and CSV headers are in `agent-commissions.json`. The statutory defaults of the
    fiscal parameters (2024) are seeded by `FiscalParameterSeeder` (order 77); a company override is a row with its tenant and is never
    refreshed by the seeder.
  - Tests: the unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The behaviour was
    exercised through a throwaway harness over the integration host (EF model and `EnsureCreated`, DI with validation, every endpoint, the
    examples above, roles, tenant isolation, OpenAPI); the build has 0 errors and 0 warnings.
- `agent-commissions` statements (slice C1g, 3/3): 10 endpoints under `/api/v1/agent-commissions/statements` are ported: `GET /` (list, paged
  with `current_page`, `last_page`, `per_page`, `total` in `meta`), `POST /preview` (the summary of a period, nothing is saved), `POST /`
  (draw up a statement, 201), `GET /{id}` (with its lines), `POST /{id}/approve`, `POST /{id}/self-billing`, `POST /{id}/pay`,
  `POST /{id}/send`, `POST /{id}/void` and `GET /{id}/pdf`. This completes the module and supersedes the "statements are not ported" notes of
  the C1e and C1f entries above. The statement engine (`StatementComputer`, `AgentFiscalEngine`, `StatementLifecycle`, `StatementNumbering`)
  follows the previous implementation `StatementService` and `FiscalEngine` with `decimal`. Deviations and
  unported behaviour:
  - Lifecycle: draft, approved, invoiced, paid, or void while draft or approved. A transition in the wrong status is a 409 problem whose code is
    the previous implementation one (`only_draft_can_be_approved`, `cannot_void`, `only_approved_can_be_invoiced`, `only_approved_can_be_paid`); the other
    refusals are 422 (`nothing_to_settle`, `invalid_period`, `period_spans_years`, `period_overlap`, `payout_blocked`, `settled_on_salary`,
    `no_recipient`) and an unknown statement is a 404 (`agent_commissions_statement_not_found`). The approval and the payment re-check that
    no collection of the statement is un-reconciled since it was drawn (`payout_blocked`, with the invoice numbers in the problem
    parameters). Voiding gives the lines back to the ledger entries and restores the yearly Enasarco/FIRR balance from the snapshot frozen in
    `fiscal_snapshot.balance_before`.
  - Concurrency: the previous implementation locked the statement, the entries and the balance with `SELECT ... FOR UPDATE`; here each command saves in one unit of
    work without a row lock, so two simultaneous approvals of one statement are not serialised (the second one reads the
    committed status or fails on the save). Statement numbers (`EC-year-00001`, `AF-year-00001` for the commission invoice) are the next of the
    highest used, and the unique index on `(tenant_id, number)` refuses a race.
  - Domain events: `StatementGeneratedEvent`, `StatementApprovedEvent` and `StatementPaidEvent` are not dispatched. Nothing listened to them in
    the previous implementation base (their only subscribers were the module itself), so there is no behaviour to port.
  - PDF: `GET /{id}/pdf` and the attachment of `POST /{id}/send` are a plain text PDF 1.4 in Helvetica (`SimplePdfWriter`, the writer of the
    ledger exports; characters outside Latin-1 are written as `?`) with the same content, agent, period, one row
    per line, the summary and the ceiling note), not the styled table. Labels come from `agent_commissions.statement.*` in the language of the
    request (for `send`, the `locale` field: it, en, de, fr), falling back to English when no locale of the chain holds a key.
  - Mail: the platform has no mail transport, so `ICommissionStatementMailer` is registered with `TryAdd` as `UnavailableCommissionStatementMailer`:
    `POST /{id}/send` validates the request, renders the PDF and then fails with a 503 problem (`agent_commissions_statement_mail_unavailable`) without
    noting a dispatch. Register a real implementation to enable it (the integration tests do, with a capturing one).
  - Commission invoice (`self-billing`):, `self_billing_date`,
    `self_billing_payload` with the lines and the VAT, withholding and net figures); no fiscal document is created or transmitted. The date
    defaults to today (UTC). An agent paid on salary has no invoice.
  - Authorization follows the previous implementation policy through the pseudo modules: reading (list, show, pdf) is `viewAny`; drawing up and previewing a statement
    is `manage`; approve, self-billing, pay, send and void
    are `settle` (owners, administrators, accountants, or the grants `agent_commissions.settle` and `agent_commissions.*`).
  - The answers always carry the agent name, e-mail and settlement channel (the previous implementation added them only where the relation was loaded: not after
    `approve`, `void`, `self-billing`, `pay` or `send`'s `refresh()`, nor for the create), and the lines on every single-statement answer; the list
    leaves the lines out. A statement whose agent was removed shows no agent name.
  - The listing is paged in memory after the filters (`agent_profile_id`, `status`, `year` of the end of the period, `per_page` 1 to 200 default
    25, `page`) like the ledger of C1f, and does not use `GridQuery`: the previous implementation list is a plain paginator with these four filters and no search or sort.
  - Persistence: `agc_statement_lines` is new (entity `StatementLine`, tenant FK, indexes on `(tenant_id, statement_id)` and
    `(tenant_id, entry_id)`); `agc_statements` and `agc_agent_year_balances` existed. `FiscalParameterResolver` gained `RequireValueAsync` (the previous implementation
    `value()`, which throws "refused" when a parameter is not configured) and `BracketsAsync` (the FIRR scale).
  - Translations (5 locales) of the six messages, the fourteen problems and the 33 PDF/mail labels are in `agent-commissions.json`.
  - Tests: the unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The throwaway harness over the
    integration host checked the EF model and `EnsureCreated` (`agc_statement_lines`), the resolution of every new handler, validator and service from
    the container, and the OpenAPI document with the ten routes; the build has 0 errors and 0 warnings.
- `ai-cognitive` settings, suggestions and usage audit (slice C1h, 1/2): 9 endpoints under `/api/v1/ai` are ported: `GET /settings`,
  `PUT /settings/providers/{provider}`, `PUT /settings/rules/{workflow}` (module `ai_admin`, owner and admin); `GET /suggestions` (GridQuery plus `status`,
  `kind`, `priority`, meta `open_by_kind`), `GET /suggestions/{id}`, `POST /suggestions/extract` (201), `POST /suggestions/{id}/approve`,
  `POST /suggestions/{id}/reject` (module `ai_review`, writes need the write level); `GET /usage-audit` (`ai_admin`, `from`, `to`, `event_type`,
  `verify_chain`). `Application/AiCopilot` and `Copilot` stay desktop-only and are untouched. Deviations and unported behaviour:
  - No model adapter is shipped. The model sits behind `IAiProviderGateway`; the default `UnavailableAiProviderGateway` answers 409 `ai_no_provider`
    when the company has no enabled provider and 503 `ai_gateway_unavailable` otherwise. The gateway features of the previous implementation (circuit breaker, quota and 429,
    PII masking, usage logging, response cache, per-tenant prompt templates in `ai_prompt_templates`, embeddings table) are not ported; the built-in
    prompts are used. The `expireStale` job is not ported (suggestions carry `expires_at` only).
  - Provider credentials are encrypted with the platform `ISecretProtector` (Data Protection), not in the legacy format, and are never returned
    (`has_api_key` only). The extra credential keys are limited to `deployment`, `embedding_deployment` and `api_version`.
  - Approval executes per kind: acknowledge (alerts and predictions), bank reconciliation (`BankStatementLine.MatchDocument`), contact
    (`SaveContactCommand`, country required), sales quote (`SaveQuoteCommand`) and purchase order (`CreateProcurementOrderCommand`, expected delivery
    +14 days, default currency EUR). `support_ticket` approval is refused with 422 `ai_support_tickets_unavailable` because no helpdesk ticket API
    exists yet. `edited_payload` must be a JSON object. Auto approval falls back to a pending suggestion with a note when the executor refuses.
  - The audit hash chain (SHA-256 of the JSON array, empty object written as `[]`, timestamp to the second) is ported; the formatting of whole floats
    in the JSON may differ from the previous implementation, so chains written by the legacy app are not guaranteed to verify. The sequence race is resolved by a unique
    index (the loser retries the request). `tenant_ai_settings` (owned by the Documents module in the legacy backend) is defined here read-only.
  - VAT matching of contacts is done in memory over the tenant's contacts. `locale` is accepted by `extract` but not used. There is no per-route
    throttle (the global rate limiter applies).
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The throwaway harness over the
    integration host checked the EF model and `EnsureCreated` (six `ai_*` and `tenant_ai_settings` tables), the resolution of every handler, validator
    and service, and the OpenAPI document with the nine routes.
- `inventory` part 2 of 15 (slice T1-18, 15 endpoints under `/api/v1/inventory`, module `inventory`): `GET book`, `GET|POST book/exports`, `GET book/exports/{id}/download`, `GET carrier-drivers`, `GET|POST carriers`, `PUT carriers/{id}`, `POST carriers/{id}/rates`, `POST carriers/{id}/test-connection`, `GET|PUT count-policy`, `GET|POST counts`, `GET counts/assigned`. Responses use the usual `data` envelope (the legacy returned raw JSON for some of them).
  - Inventory book: built from the quants rolled back by the movements executed after the date (`as_of`, default the end of the year), grouped per item and valued at the moving average cost; FIFO and weighted-average items are valued at that same average because cost layers are not ported. It is reconciled with the general ledger inventory account (posted and reversed entries up to the date); the per-category inventory account overrides of the legacy are not ported (only the policy account code). `require_closed=true` answers 409 when the fiscal year or period is not closed. Exports are stored with a SHA-256 checksum (`X-Content-Checksum` on download, CSV with `;`) and need `inventory.book.export` (owner/admin and module wildcards pass).
  - Carriers: the nine drivers (`local`, `dpd_ch`, `swiss_post`, `dhl`, `ups`, `fedex`, `brt`, `gls`, `sda`) are described with their credential fields; credentials are stored encrypted through `ISecretProtector`, never returned (only `configured_keys`), and merged on update (empty values keep the stored ones). The real carrier HTTP calls (rates for DHL/UPS/FedEx and the connection test of every driver) are NOT ported: `ICarrierGateway` is registered as `DeferredCarrierGateway`, which answers 502 `inventory_carrier_unreachable`; the preparation (active carrier, driver capabilities, credentials, sender, contract) is complete and answers 422 before that. `stock_packing_list_id` of the rates request is accepted but unused (packing lists do not exist yet).
  - Count policy: `inventory_count_policies` now holds the cadence per ABC class, the blind/recount rules, the approval mode (workflow or multi-level) with its thresholds and the account codes, which closes the T1-17 count-policy gap. Counts: `POST counts` numbers the session from the `CNT-` series, snapshots the quants of the warehouse (or zone or bins) as lines, supports blind sessions and a retroactive `effective_at`, and writes a `session_opened` event. The stock freeze is only stored (`freezes_stock`, `freeze_scope`, `frozen_at`), it is not enforced on movements yet.
  - Closed in T1-19: the adjustment decision fields (`reason`, `notes`, `delegate_to_user_id`) are now stored and returned (see the T1-19 entry). The count entries and approvals tables were added in T1-19.
  - Tests: unit and HTTP integration tests were written (book, exports, carriers with a scripted gateway and with the deferred one, policy, counts) but, by the rules of this migration, not run locally.
- `inventory` part 3 of 15 (slice T1-19, 16 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST): `GET counts/{id}`, `POST counts/{id}/approvals/{level}/approve|reject`, `POST counts/{id}/assign`, `POST counts/{id}/cancel`, `GET counts/{id}/events`, `POST counts/{id}/freeze`, `POST counts/{id}/reconcile`, `POST counts/{id}/record-count`, `POST counts/{id}/record-counts`, `POST counts/{id}/recount`, `GET counts/{id}/sheet`, `POST counts/{id}/unfreeze`, `GET counts/{id}/variance`, `GET|POST cycle-count-plans`. Responses use the usual `data` envelope: where the legacy returned several top-level keys (`sheet` returned `session` and `data`, `variance` returned `session`, `summary`, `lines`, `approvals` and `adjustment`) they are keys inside `data` (the sheet lines are `data.lines`); `record-count` and `record-counts` answer `data.recount_required`/`data.recount_round` and the list of outcomes, with the legacy message as the envelope message.
  - Authorization is the legacy `InventoryCountSessionPolicy`: counters (any user with module access) record counts only while the session is in progress and not locked; owner/admin submit (`reconcile`), freeze, unfreeze, assign and cancel; level 1 of an approval is owner/admin, level 2 is owner/accountant; `events` and `variance` are for owner/admin/accountant. A refused action answers 403 `inventory_count_action_denied`; rule violations (`StockRuleViolation` in the legacy) answer 422 with their own code (`inventory_count_*`). A batch of counts reports a violating entry as `rejected` with its message and keeps the others.
  - New tables: `inventory_count_entries` (every round of every count, with the `client_entry_id` that makes an offline resend idempotent), `inventory_count_approvals` (the levels of a multi-level approval) and `cycle_count_plans`. `inventory_adjustments` gets `decision_reason`, `decision_notes` and `delegated_to_user_id`.
  - Closes the T1-17 gap: `POST adjustments/{id}/approve|reject` now store `reason`, `notes` and `delegate_to_user_id` and return them as `decision_reason`, `decision_notes`, `delegated_to_user_id` (the legacy only validated them and discarded them). The same endpoints now refuse (422 `inventory_adjustment_managed_by_count`) an adjustment whose differences are decided through the approval levels of a count, as the legacy actions do, and approving or rejecting the adjustment of a single-threshold ("workflow") count reconciles that count or puts it back in progress.
  - Approval: `reconcile` builds one adjustment line per counted line that differs, valued at the snapshot cost. In `workflow` mode the net value is compared with the adjustment threshold (500 by default): within it the adjustment is approved and posted at once and the count is reconciled, above it the count waits (`pending_approval`) for the adjustment endpoints, which replace the legacy workflow engine (`INVENTORY_WRITE_OFF_APPROVAL`, not ported, like in T1-17). In `multi_level` mode the policy thresholds decide 0, 1 or 2 levels, with the segregation of duties of the legacy (the submitter cannot approve, each level needs another person); the last approval posts the movements. `unfreeze` and a level rejection need a reason.
  - Not ported or different: the stock freeze is stored and can be released but still is not enforced on movements (no `InventoryFreezeGuard`); the posted movements carry the adjustment as origin, not the count session, and ignore `effective_at` of a retroactive count; no General Ledger entry is posted for the cost impact (`journal_entry_id` stays empty, as for T1-17), no `InventoryCountCompletedEvent` is published and `approved_by` of a count is the last approver. `assigned_to` on the approval and rejection bodies is validated but unused (as in the legacy). `sheet` does not eager load the item and bin (the line object has no item data in the legacy either).
  - Cycle count plans: the list (by name, optional `warehouse_id`) and the creation (owner/admin; the first run is due today unless `next_run_on` is given) were done in T1-19; `generate`, `run-due`, `PUT`, `DELETE` and `run` came in T1-20 (see below). `T1-18` tests that posted a count without `scheduled_date` were fixed (the field is required).
  - Tests: unit tests (variance math, domain workflow) and HTTP integration tests (show, counting, batches, recounts, both approval modes, freeze/assign/cancel, plans, decision fields) were written but, by the rules of this migration, not run locally.
- `inventory` part 4 of 15 (slice T1-20, 11 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST/PUT/PATCH/DELETE): `POST cycle-count-plans/generate`, `POST cycle-count-plans/run-due`, `PUT|DELETE cycle-count-plans/{id}`, `POST cycle-count-plans/{id}/run`, `GET|POST items`, `GET|PUT|PATCH|DELETE items/{id}` (PUT and PATCH are one route) and `POST labels/barcode`. Responses use the usual `ApiResponse` envelope; deletes answer 200 with an empty envelope (like the variants), not the legacy 204.
  - Cycle count plans: `generate` (owner/admin) creates or updates one plan per ABC class for a warehouse (optionally a zone) with the cadence of the counting policy (A 30, B 90, C 180 days by default; an existing plan keeps its next run date unless its interval changed, then it is last run + interval); `PUT` changes only the fields sent (owner/admin); `DELETE` (owner/admin) keeps the sessions the plan opened. `run` opens a `cycle_count_abc` count session linked to the plan (`cycle_count_plan_id`) for the active items of the plan's class that have a quant in its warehouse (the zone and the freeze come from the plan), and sets `last_run_at` and `next_run_on` (= today + `interval_days`, UTC day). It is a 422 when the plan is inactive, its previous session is still open (`in_progress` or `pending_approval`) or no item is in scope. `run-due` runs the active plans whose `next_run_on` is today or earlier (or empty), skips the ones that cannot run and returns `{opened}`. The legacy runs scheduled plans on behalf of `created_by`; here the plan has no `created_by` and the caller opens the sessions. `POST counts` still has no item filter in its body: the filter is internal to the plan runner.
  - Stock items: `StockItem` now stores the packaging and shelf-life master data of the legacy resource (`shelf_life_days`, `default_min_residual_percent`, `alert_lead_days`, `net_weight_kg`, `units_per_carton`, `cartons_per_pallet`, `carton_tare_kg`, `pallet_tare_kg`; new columns of `stock_items`). The list follows the grid protocol, is ordered by SKU and filters on `category_id`, `tracking_type` and `search` (SKU, name or EAN-13, case-insensitive); every row carries `total_on_hand` and `total_available`; `show` also lists the `quants` and the `category`. A SKU another item of the tenant uses is a 422 (the legacy had no rule and relied on the database). `DELETE` is refused (422 `inventory_item_in_use`) when the item has quants, movements or count lines (the legacy let the foreign keys fail); the delete is a soft delete. The `reorder_rules` and `lots` relations of the legacy resource are not returned (reorder rules are not ported yet), `company_id` is not set on creation and no `InventoryItemCreatedEvent` is published.
  - Barcode label: `POST labels/barcode` renders the EAN-13 or Code 39 of an `item` (EAN-13: `barcode_ean13`; Code 39: `barcode_custom`, else the SKU), `lot`, `serial` or `bin` as SVG or base64 PNG. The `package` target is accepted but always 404 because stock packages are not ported. A record without a code is a 422 (`inventory_no_code_to_print`), a value the symbology cannot encode a 422 on `barcode`.
  - Not done (T1-21 starts at `GET /api/v1/inventory/in-transit`): `in-transit` (needs the warehouse transfers), `kpis` (needs the valuation report), `labels/locations` (needs the location label sheets) and the `landed-costs` routes follow in spec order.
  - Tests: unit tests (domain, validators, applier, DTO, errors) and HTTP integration tests (plans generate/update/delete/run/run-due, items CRUD, barcode labels) were written but, by the rules of this migration, not run locally.
- `inventory` part 5 of 15 (slice T1-21, 10 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST/PATCH): `GET|POST lots`, `GET lots/stock`, `GET|PATCH lots/{id}`, `POST lots/{id}/block`, `POST lots/{id}/quarantine`, `POST lots/{id}/release`, `POST lots/{id}/components` and `GET movements`. Responses use the usual `ApiResponse` envelope.
  - Lots: the list follows the grid protocol, is ordered by expiration date (lots without one last) and filters on `stock_item_id`, `supplier_id`, `lot_level`, `is_quarantined`, `compliance_status` (`expired` also finds the released lots past their expiry), `expiring_within_days` and `search` (lot number, supplier lot number, CoA reference, item SKU or name). Every lot carries its item (`sku`, `item_name`), supplier name, `on_hand_quantity`, `available_quantity` and the `quants` per bin (with bin code/barcode and warehouse); `show` also lists the `serial_numbers` (compliance status and warranty dates). `compliance_status` is the effective one (a released lot past its expiry reads `expired`). Creating a lot defaults like the legacy API: company and product from the item, level `raw_material`, `received_at` today, the expiration date from the item `shelf_life_days` (manufacturing, production or reception date + days) and the removal alert date from `alert_lead_days` (governing date = best-before when the item `expiry_basis` says so). `manufacturing_date` and `production_date` fill each other. A status decides the quarantine flag and a flag alone decides the status (`quarantine` or `released`). The lot number must be unique per item (422 `inventory_lot_number_taken`; the legacy let the database fail); the item of a lot never changes on `PATCH`. `stock` groups the quants that have stock by lot and warehouse (filters `stock_item_id`, `warehouse_id`, `certification_reference`).
  - Block, quarantine and release need the `inventory.lots.block` permission (owners and admins, a member whose permission list is empty, or one that grants it directly, as `inventory.lots.*` or as `*`); otherwise 403 `inventory_lot_block_denied`. They set `block_reason`, `blocked_at`, `blocked_by`, restrict (or release) the serial numbers of the lot that are in stock/reserved, and with `cascade_downstream` do the same to every lot made from it (the cascaded lots get `[Cascade from <lot>]` in their reason). `block` needs a reason of 3 to 1000 characters and defaults to `blocked`; `quarantine` defaults to `quarantine`; `release` appends `[Released] <reason>` to the notes. The `move_stock` flag of `quarantine` is accepted but the stock is not moved to a quarantine bin yet (no quarantine bin routing). `components` records `stock_lot_links` rows (quantity consumed, notes, an unchecked `production_order_id` since manufacturing is not ported) and refuses a link that would make a lot its own ancestor (422 `inventory_lot_cycle_detected`); the legacy also copied the link into `stock_traceability_links`, which is not ported.
  - Movements: `GET movements` lists the stock movements newest first (filters `stock_item_id`, `warehouse_id`, `movement_type`), with `signed_quantity`, the item and the source/destination bins in short (`id`, `code`, `barcode`, `bin_type`; the legacy returned the full item and bin resources). `stock_serial_number_id` is always null (serial moves are not ported) and `created_by` is the executing user.
  - Not done (T1-22 starts at `GET /api/v1/inventory/lots/{id}/coa` if a file store is added, otherwise at `POST /api/v1/inventory/movements/transfer`): `in-transit` (needs the warehouse transfers), `kpis` (needs the valuation report), `labels/locations` (needs the location label sheets), the six `landed-costs` routes (the legacy allocates over inventory cost layers and posts a revaluation and a journal entry: there are no cost layers yet), `lots/{id}/coa` upload and download (needs an inventory file store), `lots/{id}/traceability`, `lots/{id}/graph`, `lots/{id}/recall` and `recall/export` (they walk `stock_traceability_links`, deliveries and customers), and `movements/transfer` (it needs the freeze, period-closing and costing guards).
  - Tests: unit tests (the lot and serial domain rules, the link) and HTTP integration tests (lots CRUD, defaults, filters, stock by batch, block/quarantine/release with permissions and cascade, components and loop detection, movements) were written but, by the rules of this migration, not run locally.
- `inventory` part 6 of 15 (slice T1-22, 8 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST): `POST movements/transfer`, `GET lots/{id}/traceability`, `GET lots/{id}/graph`, `GET lots/{id}/recall`, `POST lots/{id}/recall`, `GET lots/{id}/recall/export`, `POST packing/calculate` and `POST labels/locations`. Responses use the usual `ApiResponse` envelope (the two exports return the file itself).
  - Transfer: `POST movements/transfer` moves `quantity` (at least 0.0001) of a `stock_item_id` between `source_bin_id` and `destination_bin_id`, both of the given `warehouse_id` (otherwise 422 `inventory_transfer_bins_outside_warehouse`: use a transfer order between warehouses). The source quant (the one without a lot first, or the given `stock_lot_id`) must have the quantity available (on hand minus reserved), else 422 `insufficient_stock` on `quantity`; the destination quant of the same item and lot is created when missing and one `transfer` movement with `movement_type` `INTERNAL_TRANSFER` is recorded (valued at `unit_cost`, else the moving average, else the standard cost). When no lot is given the movement carries the lot of the quant it took the stock from. A quarantined, blocked, expired or recalled lot, and a blocked or scrapped serial number, are refused (422 `inventory_lot_restricted` / `inventory_serial_restricted`) unless the destination bin is in a `quarantine` or `scrap_expired` zone or bin type. `stock_serial_number_id` is only checked, serial moves are not recorded (as in `GET movements`). `reference_id` must be a UUID (the legacy column is a UUID too). Not enforced yet: the physical-count freeze, the inventory period closing, the valuation layers and the audit entry.
  - Traceability: `GET lots/{id}/traceability` returns the tree of `stock_lot_links`: backward (default) to the lots the lot was made from, `?direction=forward` to the lots made from it (depth capped at 25, loops cut), each node with item, supplier, dates, effective compliance status, the quantity consumed and production order of the link, and the serial numbers. `deliveries` is always empty and `has_coa` always false: the delivery note lines carry no batch number and the CoA file store is not ported. `GET lots/{id}/graph` (`direction` `backward`, `forward` or `both`, the default) returns `root`, `nodes`, `edges` and `summary`: supplier, production order (`mo:`), component and derived lot, stock per bin and serial nodes, with levels (negative upstream), merged duplicates and the counts of the legacy summary (customers, delivery notes and invoices stay 0). A `packaged` lot is drawn as a finished lot, a `raw_material` one as a raw lot.
  - Recall: `GET lots/{id}/recall` builds the dossier of the lot and of every lot made from it (stock per bin with warehouse and zone type, issue movements, serial numbers, kpis, warehouse breakdown) without changing anything; `POST lots/{id}/recall` builds the same dossier and, with `quarantine` (true by default), puts the lot, and with `cascade_downstream` (true by default) every lot made from it, in `compliance_status` `quarantine` (or `blocked`) with the `reason`, restricting their serial numbers in stock as `POST lots/{id}/quarantine` does. `GET lots/{id}/recall/export` downloads the dossier as CSV; `format=pdf` is a 422 `inventory_pdf_unavailable` because the document renderer is not ported. All three need the `inventory.lots.recall` permission (owners and admins, a member whose permission list is empty or grants it; otherwise 403 `inventory_lot_recall_denied`). `customers`, `customer_deliveries` and the shipped, affected delivery note and invoice figures are empty/0 (no deliveries by batch), the received figure is the stock plus what was consumed (there is no receipt trail), and the produced and consumed figures come from `quantity_consumed` of the links.
  - Packing and labels: `POST packing/calculate` plans cartons, pallets, net, tare and gross weight and volume of `items` (`stock_item_id`, `quantity` greater than 0) from the packaging data of the items (a partly filled carton or pallet counts as one, an item without `units_per_carton` stays loose, results truncated like the legacy `bcmul`); an unknown item is a 404. `POST labels/locations` prints bin labels as ZPL (`bin_ids` 1 to 500, `format` `zpl`, `size` `100x50` or `50x25`) ordered by location path (warehouse, zone, aisle, rack, bin codes); `format=pdf` is a 422 `inventory_pdf_unavailable`.
  - Not done (T1-23 starts at `GET /api/v1/inventory/period-closings`, then `period-closings/{id}/reopen`, `pick-lists`... in spec order; `packing-lists/{id}` waits for the pick lists): `in-transit` (needs the warehouse transfers), `kpis` (needs the valuation report), the six `landed-costs` routes (no inventory cost layers, revaluation or journal entry yet), `lots/{id}/coa` upload and download (needs an inventory file store), `traceability/ddt/{deliveryNoteId}/graph` (delivery note lines carry no batch number) and the PDF outputs of the recall dossier and of the location labels.
  - Tests: unit tests (packaging calculator, CSV and ZPL writers, graph node merge, errors) and HTTP integration tests (transfer with lots, serials, quarantine areas and permissions, traceability trees, graph, recall report/recall/export with permissions, packing, location labels) were written but, by the rules of this migration, not run locally.
- `inventory` part 7 of 15 (slice T1-23, 10 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST): `GET period-closings`, `POST period-closings`, `GET period-closings/{id}`, `POST period-closings/{id}/reopen`, `GET pick-lists`, `POST pick-lists`, `GET pick-lists/{id}`, `POST pick-lists/{id}/cancel`, `POST pick-lists/{id}/lines/{lineId}/confirm` and `GET pick-lists/{id}/next-stop`. Responses use the usual `ApiResponse` envelope (the line confirmation returns the line).
  - Period closings: `POST period-closings` with `period` (`YYYY-MM`, already ended, else 422 `inventory_period_not_ended`) and an optional `warehouse_id` closes that warehouse, or every active, non virtual warehouse not closed yet (201 with the closings made, 200 with an empty list when none was left). The valuation of every item with stock in the warehouse is frozen in the closing lines at the unit cost of the valuation method of its category (the moving average cost, or the standard cost for `standard_cost`: there are no cost layers yet, as in the inventory book), at the moment of the run. A closed warehouse/period is a 422 `inventory_period_already_closed`. Once every active warehouse is closed for the period, the difference between the total of the closings and the balance of the inventory ledger account (the count policy account, default 1200) at the period end is posted as one journal of source `inventory_period_closing` dated at the period end (debit inventory and credit the gain account when the valuation is higher, the reverse on the loss account otherwise; the accounts of the count policy are created when missing) and every closing records `ledger.inventory_balance`, `ledger.adjustment` and `ledger.journal_entry_id`; a locked or missing fiscal period is a 422 `inventory_period_ledger_locked`. `POST period-closings/{id}/reopen` needs a `reason` of 5 to 1000 characters, only works on a closed period and only on the latest closed period of the warehouse (422 `inventory_period_closing_not_closed` / `inventory_period_later_closed`); closing it again keeps the row, bumps `version` and posts only the difference with the ledger. Closing needs `inventory.period.close` and reopening `inventory.period.reopen` (owners and admins, or an explicit grant; otherwise 403 `inventory_period_close_denied` / `inventory_period_reopen_denied`); reading is open to every member of the module. The list filters by `period`, `warehouse_id` and `status` (`closed`, `reopened`) with the grid protocol, newest period first; `GET period-closings/{id}` adds the valuation lines.
  - Pick lists: `POST pick-lists` takes `warehouse_id`, `items` (`stock_item_id`, `quantity` of at least 0.0001, optional `lot_id`) and an optional picker and origin document; every request takes the quants of the warehouse in the picking strategy order (FEFO, FIFO or LIFO, as the availability endpoint) and holds them (`quantity_reserved`), what cannot be covered is listed in `shortages` (`stock_item_id`, `requested`, `short`) and a request nothing can cover is a 422 `inventory_pick_nothing_to_pick`. The stops are numbered in S-shaped walking order (zone, then aisle up and down, bins with a `pick_sequence` first). The list is `draft`, or `assigned` with a picker, then `picking`, `completed` or `cancelled`. `POST .../lines/{lineId}/confirm` takes the `quantity` really picked (0 up to the quantity of the line, else 422 `inventory_pick_quantity_exceeded`) and an optional `destination_bin_id`: the hold of the line is freed and the quantity moves to the destination bin (movement `PICK`, type transfer) or leaves stock (type out); a smaller quantity marks the line `shorted`; a closed line is a 422 `inventory_pick_line_closed` and a restricted lot a 422 `inventory_pick_lot_restricted`. `POST .../cancel` frees the hold of the pending stops (a `completed`, `cancelled` or `shipped` list is a 422 `inventory_pick_list_closed`). `GET .../next-stop` returns the number of pending stops and the next one with the bin and lot codes.
  - Not done (T1-24 starts at `GET /api/v1/inventory/portal-requests`, then `portal-requests/{id}/approve|reject`, `putaway`, `putaway-rules`... in spec order): `pick-lists/{id}/packing-list` and `packing-lists/{id}` (there are no packing list or package entities), `pick-lists/{id}/ship` (needs the sales order delivery notes), picking by `reservation_id` (always refused as an unknown reference: stock reservations are not ported), the phantom kit expansion of a request, the shelf-life and FEFO-sequence override check of the confirmation (the legacy `PickShelfLifeService`), the guard that refuses stock movements and valuation changes dated inside a closed period (movements are always dated now), the audit ledger entry of a closing or reopening, the Swiss KMU and Italian OIC specific closing accounts (the count policy accounts are used for every standard, `accounting_standard` is `generic`) and the inventory revaluation record of the closing journal. The earlier gaps (`in-transit`, `kpis`, `landed-costs`, `lots/{id}/coa`, PDF outputs) still stand.
  - Tests: unit tests (period closing and pick list entities, period rules, natural order comparer, route optimizer, errors) and HTTP integration tests (closing with ledger journal and lines, closing every warehouse, empty warehouse, locked ledger, reopening and re-closing, loss journal after a pick, later period guard, permissions and tenant isolation; pick list generation with shortages and double requests, validation, listing, next stop, confirmation to a bin and out of stock, blocked lot, cancel, access) were written but, by the rules of this migration, not run locally. The endpoints were exercised once against a throwaway SQLite server (generate, next stop, confirm, close, reopen, close again).
- `inventory` part 8 of 15 (slice T1-24, 11 endpoints under `/api/v1/inventory`, module `inventory`, write level for mutating routes except the read-only `putaway/suggest`): `GET portal-requests`, `POST portal-requests/{id}/approve`, `POST portal-requests/{id}/reject`, `POST putaway`, `POST putaway/suggest`, `GET|POST putaway-rules`, `PUT|DELETE putaway-rules/{id}`, `GET quants` and `GET quants/{id}`.
  - Movement requests: list oldest first (grid, `status` filter); approve/reject take an optional `decision_note` (max 1000) and only work on a pending request (422 `inventory_portal_request_decided`). Approving a withdrawal or transfer reserves the stock (new `stock_reservations`/`stock_reservation_lines`, quants' reserved quantity, picking order FEFO/FIFO/LIFO, optional lot) or fails with 422 `inventory_reservation_insufficient_stock`; a return reserves nothing. There is no route that creates requests (the customer portal is not ported), and no route releases a reservation yet.
  - Putaway rules: list/create/update/delete are owner/admin decisions (403 `inventory_manager_required`); a created rule needs a target bin, zone or bin type. Suggest ranks the storable bins (unlocked storage/picking/bulk bins outside quarantine/transit zones) by rule, strategy, distance to the shipping (class A) or receiving (class C) dock, pick sequence and code, and falls back to bins holding the item. Zones have no temperature control yet, so they count as ambient and any other requested temperature finds nothing. Putaway moves stock as a `PUTAWAY` movement; the freeze guard of a count is not checked (as for transfers). `quants/as-of` was done in T1-25.
  - Tests: unit tests (rule, request and reservation entities, layout ranking, errors) and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `inventory` part 9 of 15 (slice T1-25, 12 endpoints under `/api/v1/inventory`, module `inventory`, write level for mutating routes): `GET quants/as-of`, `GET|POST reorder-rules`, `PUT|DELETE reorder-rules/{id}`, `GET replenishment/suggestions`, `GET|POST repair-orders`, `GET repair-orders/{id}`, `POST repair-orders/{id}/status`, `POST repair-orders/{id}/parts` and `GET warranties/lookup`. New tables `stock_reorder_rules`, `repair_orders` and `repair_order_lines`; `stock_serial_number` gains the customer, purchase date/value/currency and warranty terms.
  - Stock at a date: `GET quants/as-of?warehouse_id=&at=` (`at` required, not in the future, else 422; optional `stock_item_id`) takes today's stock records of the warehouse bins and undoes every movement executed after `at` (a movement gives back to its source bin and takes from its destination bin); an unknown warehouse is a 404. The result lists bin, item, lot and quantity.
  - Reorder rules: one rule per item and warehouse (a second one is a 422 on `stock_item_id`); minimum, reorder point and maximum must not decrease and the economic order quantity is above zero (422 on `reorder_point` / `max_stock_level`); the lead time defaults to 7 days and a requisition is triggered automatically by default; `PUT` cannot change the item and keeps every field that is not sent (`preferred_supplier_id: null` clears the supplier). A deleted rule is soft deleted, so the pair can get a new one. `GET replenishment/suggestions` (`warehouse_id`, `only_needed`) computes the available stock of each rule (on hand minus reserved, outside quarantine and transit zones, without the stock of quarantined lots): at or below the reorder point the suggested quantity is the economic order quantity, or what brings the stock back up to the maximum when more is missing.
  - Repairs: `POST repair-orders` opens a repair of a serial number (the customer is the one of the serial number unless the body names one, else 422 `inventory_repair_no_customer`), copies the purchase value and whether the warranty covers today (`is_under_warranty`) and puts the serial number `in_repair`. `POST .../status` follows received -> diagnosing -> waiting_parts/repairing -> ready -> delivered, with cancellation until the repair is ready (422 `inventory_repair_invalid_transition` otherwise), keeps the diagnosis, resolution and labour amount that are not sent and hands the serial number back (`delivered`) when the repair is delivered or cancelled. `POST .../parts` takes a spare part out of the bin as a `repair_consumption` movement and adds its cost (value of the movement) to `parts_amount`; a ready, delivered or cancelled repair takes no more parts (422 `inventory_repair_closed_for_parts`). `GET warranties/lookup?serial_number=` shows the purchase, the warranty dates and terms, the status (`none`, `not_started`, `active`, `expired`, days left) and the open repairs of the serial number.
  - Not done (T1-26 starts at `GET /api/v1/inventory/reservations`, then `reservations/{id}/release`, `safety-sheets`... in spec order): `repair-orders/{id}/invoice` (needs the sales invoice creation of the repair: labour and parts lines through the invoicing flow; `invoice_id` and `invoiced_at` stay empty), `replenishment/hand-off` (hands the suggestions to Procurement purchase suggestions), `serials/{id}/warranty` and `serials/warranty-lookup` (serial slice), the lot/serial restriction guard and the count freeze guard on spare parts, the event raised when stock falls below the minimum (`below_minimum_since` is stored but never set) and the safety stock and ABC services of the legacy replenishment service.
  - Tests: unit tests (reorder rule, repair order and serial entities, errors, level rule, warranty status) and HTTP integration tests (stock at a date with undone transfers, outbound and inbound movements; reorder rule CRUD, validation, duplicates and access; suggestions with reserved stock, quarantine and transit zones, quarantined lots and other warehouses; repair opening with warranty, customer rules, status flow, cancellation, spare parts with stock and closed states, warranty lookup, access) were written but, by the rules of this migration, not run locally.
- `inventory` part 10 of 15 (slice T1-26, 13 endpoints under `/api/v1/inventory`, module `inventory`, write level for mutating routes): `GET|POST reservations`, `POST reservations/{id}/release`, `GET sales-order-auto-reservations`, `POST sales-orders/{id}/reserve`, `POST sales-orders/{id}/release-reservations`, `GET|POST serials`, `GET|PATCH serials/{id}` and `POST serials/{id}/block|quarantine|release`. New table `sales_order_auto_reservations`; `stock_reservations` gains `expires_at`; `stock_serial_numbers` gains `current_warehouse_id`, `warranty_months`, `sales_delivery_note_id`, `invoice_id` and `notes` (EF model, `EnsureCreated`; no migration).
  - Reservations: `POST reservations` reserves a quantity of an item in a warehouse for a document (`source_type`, `source_id`), optionally from one lot (`lot_id`) or one bin (`warehouse_bin_id`) and until a future `expires_at` (else 422 `inventory_reservation_expiry_not_in_future`), through the allocator of T1-24 (picking order of the item; quarantine and transit zones, locked bins and blocked or expired lots are never taken; a quantity the available stock does not cover is a 422 `inventory_reservation_insufficient_stock`). The result lists the item, the warehouse and the stock records that hold the quantity. `POST reservations/{id}/release` gives the stock back and is idempotent (a released reservation stays released and answers 200); `GET reservations` takes the grid protocol plus `warehouse_id`, `stock_item_id` and `status`. An expired reservation keeps holding stock until it is released: there is no expiry job yet. The item and warehouse of a reservation are returned as summaries (id, SKU or code, name, unit or type), not as the full legacy resources.
  - Sales orders: `POST sales-orders/{id}/reserve` (`warehouse_id` required, optional future `expires_at`) walks the order lines in position order; a line whose product is linked to a stock item takes what the warehouse has available up to the quantity still to deliver (`QuantityReserved` of the line is updated) and a line without stocked product is reported with a null `stock_item_id` and ignored in the counts. The run is stored in `sales_order_auto_reservations` and returned with `status` (`reserved`, `partial`, `failed`), `reserved_lines`, `short_lines`, `short_quantity`, the `lines` and a `failure_reason` (the order has no stocked lines, or nothing was available). Running it again only reserves what is still missing. `POST sales-orders/{id}/release-reservations` releases every active reservation of the order and clears `QuantityReserved` of its lines (`{released: n}`). `GET sales-order-auto-reservations` lists the runs (grid protocol, `warehouse_id`, `status`); runs are only created by the reserve call: there is no queue worker or automatic reservation on order confirmation, so `attempts` counts the runs of the call.
  - Serials: `POST serials` records a serial number of an item (unique per item, else 422 on `serial_number`); a warranty that starts without an end ends after `warranty_months` (24 when not sent); `stock_lot_id` is read as `lot_id` and `current_location_id` as `current_warehouse_bin_id`; a serial created with `compliance_status` quarantine or blocked is restricted. `PATCH serials/{id}` keeps what is not sent and clears a nullable field sent as null (the lifecycle and compliance statuses cannot be null); an end before the start is a 422 on `warranty_end_date`. `GET serials` takes the grid protocol plus `stock_item_id`, `lot_id`, `status`, `compliance_status` (`released` also keeps the serial numbers that were never restricted), `warehouse_id`, `customer_id`, `warranty_active` and `search` (serial number, SKU, item name). The resource shows the names of item, lot, warehouse, bin and customer, `compliance_status` (`released` by default), `is_restricted` and the warranty (`warranty_active`, `warranty_days_remaining`, computed like the repair warranty). `block` (reason of 3 to 1000 characters, `blocked` by default or `quarantine`), `quarantine` (optional reason, `quarantine` by default) and `release` (the optional reason is appended to the notes) need the `inventory.serials.block` permission (403 `inventory_serial_block_denied` otherwise; owners, administrators and members with an empty permission list hold it); `cascade_downstream` of `block` is only type checked, a serial number has nothing downstream.
  - Not done (T1-27 starts at `GET /api/v1/inventory/safety-sheets`, then `safety-sheets` POST, `safety-sheets/{id}/versions`, `safety-sheets/deliveries/{id}`... in spec order): `safety-sheets` (all seven routes, including the PDF version upload and download, which need the file store), `serials/warranty-lookup`, `serials/{id}/graph`, `serials/{id}/recall` and `serials/{id}/warranty` (PUT and PATCH), the `ddt_number` and `invoice_number` of the serial resource (only `sales_ddt_id` and `invoice_id` are stored), the `product_id` of a serial (it is the product of its item; the body field is ignored), the previous implementation policies (`viewAny`, `create`, `release`) of the reservations beyond the module access level, and the automatic release of expired reservations.
  - Tests: unit tests (reservation expiry, serial number record and restrictions, sales order run, errors) and HTTP integration tests (reservation by lot, bin, shortage, quarantined lot, expiry, validation, filters, release and access; sales order reservation in full, partial, failed, top-up, release and run list; serial creation with aliases, warranty end, duplicates and validation, list filters, show names, partial update and clearing, block, quarantine and release with the permission rules, access) were written but, by the rules of this migration, not run locally.
- `inventory` part 11 of 15 (slice T1-27, 13 endpoints, module `inventory`, write level for mutating routes): `GET|POST /api/v1/inventory/safety-sheets`, `GET|POST safety-sheets/{id}/versions`, `GET safety-sheets/versions/{versionId}/file`, `GET serials/warranty-lookup`, `PUT|PATCH serials/{id}/warranty` and, under `/api/v1/sales`, `GET|POST shelf-life-rules`, `GET|PUT|PATCH|DELETE shelf-life-rules/{id}` (the legacy route group of the Mod 054 shelf-life agreements, module `inventory`). New tables `safety_data_sheets`, `safety_data_sheet_versions` and `customer_shelf_life_rules` (EF model, `EnsureCreated`; no migration); new file store `ISafetySheetFileStore` (`FileSystemSafetySheetFileStore`, directory `SafetySheetStorage:Directory`, `App_Data/safety-sheets` under the application directory by default).
  - Safety data sheets: one sheet per product and language (`product_id` of the tenant or of the global catalogue, `language` up to 5 characters, a second sheet for the same pair is a 422 on `language`, `title` up to 200). `POST safety-sheets/{id}/versions` takes a multipart form (`file` as a PDF of at most 20 MB, checked by its `.pdf` extension and its `%PDF-` signature, `revision_date`, `hazard_classes[]` (also `hazard_classes[0]` or a JSON array text; it must be present but can be empty, each class up to 100 characters), optional `signal_word` up to 50 and `notes` up to 2000); the revision gets the next number, becomes the sheet's `current_version` and the earlier ones stay. The file name is reduced to letters, digits, dot, underscore and hyphen; the storage path is never exposed. `GET safety-sheets` lists the sheets by title with their current revision (`product_id` filter); `GET safety-sheets/{id}/versions` lists the revisions latest first; the download answers the stored PDF with `X-Content-Type-Options: nosniff`.
  - Serial warranty: `GET serials/warranty-lookup` takes `id` (wins) or `serial_number` (else 422) and answers the serial resource; `PATCH serials/{id}/warranty` changes `warranty_months` (1 to 240), `warranty_start_date`, `warranty_end_date`, `warranty_terms` and `notes` (what is not sent stays; a start without an end ends after the months, the serial's or 24, even when the serial had an end before; an end before the start is a 422 on `warranty_end_date`); `PUT serials/{id}/warranty` records the sale (`contact_id` of the customer, `purchase_date`, `purchase_value` with at most two decimals, `purchase_currency` of three characters and required with a value, `warranty_start_date`, `warranty_end_date` not before the start, `warranty_terms`) and answers the repair warranty summary (status, days left, open repairs) of `GET warranties/lookup`; purchase fields that are not sent stay as they are.
  - Shelf-life rules: a rule names a customer or one of the sales channels GDO, PHARMA, HORECA, B2B, RETAIL (422 on `customer_id` and `sales_channel` when neither), optionally narrowed to an item or an item category, asks for `min_residual_days` (0 to 36500) and / or `min_residual_percent` (0 to 100, two decimals; 422 when neither), takes the `enforcement_mode` (`hard_block`, `warn_with_override`) and `reference_date_type` (`order_date`, `shipment_date`, `delivery_date`) and a `priority` (-1000 to 1000, 0 by default) and `is_active` (true by default). The resource adds the names of customer, item and category and `specificity_tier` (1 customer and item, 2 customer and category, 3 customer, 4 channel and item, 5 channel and category, 6 channel). `GET` takes the grid protocol (highest priority first) plus `customer_id`, `sales_channel`, `stock_item_id` and `is_active`. Create, change and delete are for the owner or an administrator of the tenant (the legacy gate `inventory.manage`; 403 `inventory_manager_required` for other members). An update keeps what is not sent and checks the resulting rule (it must keep a scope and a minimum: 422 `inventory_shelf_life_scope_required` / `inventory_shelf_life_minimum_required`), where the legacy request asked for those fields again in every PATCH. Delete answers 200 with an empty envelope (the legacy 204) and soft deletes the row. The rules are stored and listed only: nothing enforces them yet (see below).
  - Not done (T1-28 starts at `GET /api/v1/inventory/shelf-life/dashboard`, then `shelf-life/override-logs`, `shelf-life/run-quarantine-check`, `shipments`... in spec order): `safety-sheets/deliveries/{deliveryNoteId}` (list) and `.../send` (need sales delivery notes and the customer mailer; the delivery log table `safety_data_sheet_deliveries` is not created), `serials/{id}/graph` and `serials/{id}/recall` (the serial traceability graph and recall dossier need the traceability links and delivery notes), the resolution of the applicable shelf-life rule and its use by the pick confirmation, FEFO allocation and sales order reservation (`ShelfLifeRuleResolver`, `PickShelfLifeService`, override logs), the e-mail of the sheets with a delivery and the `sales_ddt`/`invoice` names of the serial resource.
  - Tests: unit tests (shelf-life rule and safety sheet entities, rule applier and errors, file naming, storage and upload rules) and HTTP integration tests (sheet creation and validation, numbered revisions through multipart with the three `hazard_classes` spellings, upload validation of type, signature, size and fields, list and download, tenant and access limits; shelf-life rule creation of customer and channel rules, validation, owner/admin gate, grid filters, partial PUT/PATCH with the scope and minimum checks, soft delete; serial warranty lookup, partial PATCH with the computed end, PUT with the sale and validation) and the file system store were written but, by the rules of this migration, not run locally.
- `inventory` part 12 of 15 (slice T1-28, 9 endpoints, module `inventory`, write level for mutating routes): `GET /api/v1/inventory/shelf-life/dashboard`, `GET shelf-life/override-logs`, `POST shelf-life/run-quarantine-check` and `POST /api/v1/inventory/shipments`, `GET shipments/{id}`, `GET shipments/{id}/label`, `POST shipments/{id}/tracking` (201), `POST shipments/{id}/refresh`, `POST shipments/{id}/cancel`. New tables `allocation_override_logs`, `shipments` and `shipment_tracking_events` (EF model, `EnsureCreated`; no migration, like the other modules).
  - Shelf-life dashboard: the stock records with stock on hand of lots that have a governing date (the best-before date for items whose `expiry_basis` is `best_before_date`, else the expiration date, each falling back to the other), as a grid of lot-in-bin rows ordered by governing date, lot number and record, with the grid protocol (`page`, `per_page`, `grid_values`). The legacy `kpis` object is in `meta.kpis` (the traffic-light buckets `green` above 90 days, `yellow` 30 to 90, `red` under 30 and `black` expired, each with `lots`, `quantity` and `value`; `expiring_soon_value` = the red value, `quarantine_value` = the value in `quarantine` and `scrap_expired` zones, `total_value`, `as_of`); they ignore the `traffic_light` filter. Filters `traffic_light`, `warehouse_id`, `stock_item_id`, `status` (lot compliance status) and `search` (lot number, item name, SKU; 100 characters) answer 422 when unknown. A row has the remaining days, the total days (from the production date, else the item shelf life), the residual percent and the traffic light computed on the server clock; the value of a row is the quantity on hand times the moving average cost, or the standard cost without one.
  - Override log: a grid of the immutable `allocation_override_logs` (latest authorisation first) with the names of the item, the picked and the recommended lot, the pick list and the users, `residual_percent_delta`, and the filters `from`/`to` (whole days, `to` not before `from`), `stock_item_id`, `override_reason_code`, `violation_type`, `authorized_by_user_id`, `sales_order_id`, `pick_list_id`. Nothing writes the log yet (see below): the table is read only through this route.
  - Quarantine sweep: owner or admin only (403 otherwise); `as_of_date` treats another day as today (the body is optional). Every lot not blocked or recalled whose governing date is before the day has the reservations holding its stock released, its pending pick stops cancelled (the reserved quantity they held is given back) and the stock of the pickable zones moved, as an `expired_auto_quarantine` transfer, to the first bin of the warehouse in a `scrap_expired` zone, else a `quarantine` zone, else a new virtual zone `SCRAP` (one aisle, rack and bin created on the spot); the lot becomes `expired` and quarantined with the bin and the reason. Stock already in a quarantine, scrap or transit zone is left where it is; a second run finds nothing to do. The answer has `lots`, `quantity_moved`, `reservations_released` and `pick_lines_released`. The nightly run of all tenants is not scheduled (no job runner yet).
  - Shipments: `POST` books with the driver of an active carrier and numbers the shipment `SHP-yyyyMMdd-XXXXXX`; the `local` driver makes its own tracking number (`CODE-XXXXXXXXXXXX`) and an HTML label, the other drivers go through the new `ICarrierGateway.BookAsync`, `TrackAsync` and `CancelAsync` (the placeholder `DeferredCarrierGateway` answers 502 for all of them until the HTTP drivers are ported; the connection settings are checked first, as for the rate quote). The first tracking event is `booked` (source `system`); `tracking` records a status by hand (source `manual`, `occurred_at` defaults to now) and `refresh` stores what the carrier tells (source `carrier`); an event already stored for the same status and moment is not stored twice, and a `delivered` or `cancelled` shipment keeps its status when later news arrive (`delivered_at` follows the delivered event). `label` returns the stored label in its format (an HTML page, a PDF or PNG file from base64, or ZPL text with a file name); the shipment resource never carries the label. `cancel` voids with the carrier when its driver can (UPS, FedEx, BRT, GLS, SDA: `carrier_notified` true, source `carrier`), otherwise only a still `booked` shipment is voided in the application (`carrier_notified` false, source `system`; 422 for a picked-up one); delivered, returned and cancelled shipments are refused. `tracking_url` fills the `{tracking_number}` of the carrier template.
  - Not done (T1-29 starts at `POST /api/v1/inventory/terminal/count`, then `terminal/pick`, `terminal/receipt`, `terminal/transfer`, `traceability/ddt/{deliveryNoteId}/graph`... in spec order): the writers of the override log and the enforcement of the shelf-life rules (`ShelfLifeRuleResolver`, `PickShelfLifeService`, FEFO allocation and reservation guards, the override authorisation on pick confirmation); the stock packing lists (`stock_packing_list_id` of a booking is stored but neither checked nor used: the packages and the weight are not taken from the packing list, and its tracking number is not set or cleared); the HTTP drivers of the real carriers (booking, tracking and cancellation); the Code 128 barcode of the local label; the scheduled nightly sweep; `serials/{id}/graph` and `serials/{id}/recall`; `safety-sheets/deliveries`.
  - Tests: unit tests (traffic-light and shelf-life arithmetic, dashboard filters, shipment, tracking event, override log and lot expiry rules, local booking, recipient JSON and errors) and HTTP integration tests (dashboard classes, indicators, best-before basis, filters, values and validation; override log fields, filters and validation; sweep of holds, scrap bins, skipped lots, as-of day and role gate; shipment booking with a local and a scripted carrier, validation, label formats, manual tracking, refresh, cancel rules, tenant and access limits and the deferred gateway) were written but, by the rules of this migration, not run locally.
- `inventory` part 13 of 15 (slice T1-29, 12 endpoints, module `inventory`, write level for mutating routes): `POST /api/v1/inventory/terminal/receipt`, `terminal/pick`, `terminal/transfer`, `terminal/count` and `GET|POST transfer-orders`, `GET transfer-orders/{id}`, `POST transfer-orders/{id}/approve`, `ship`, `receive`, `close`, `cancel`. New tables `stock_terminal_scans`, `transfer_orders`, `transfer_order_lines`, `transfer_order_line_lots` and `transfer_discrepancies` (EF model, `EnsureCreated`; no migration).
  - Terminal: every scan is idempotent on (device, client scan id); a replay answers `replayed: true` without posting. A blind count session answers a null `discrepancy_quantity`. Not done: frozen-count and period-closing guards on terminal moves, write-off movements (no destination bin).
  - Transfer orders: the source stock leaves by FEFO into a virtual TRANSIT bin of the destination warehouse; `receive` accepts optional lines and a `final` flag (an extension) and opens discrepancy rows for shortfall or damage. Not done: the discrepancy resolution routes (`transfer-discrepancies/*`), the delivery note and inter-company invoice on ship or receive (the columns stay null, `is_inter_company` is always false), the previous implementation route validator and events.
  - Still open from earlier parts: `traceability/ddt/{id}/graph`, `serials/{id}/graph|recall` and `safety-sheets/deliveries` (no delivery-note links in the .NET model yet), the override-log writers and the shelf-life rule enforcement.
- `inventory` part 14 of 15 (slice T1-30, 15 endpoints, module `inventory`, write level for mutating routes): `GET /api/v1/inventory/valuation/at-date`, `valuation/config`, `PUT valuation/categories/{id}`, `PUT valuation/items/{id}`, `POST valuation/snapshot` and `GET|POST warehouses`, `GET|PUT|PATCH|DELETE warehouses/{id}`, `GET warehouses/{id}/tree`, `capacity-summary`, `zones`, `bins`. New table `stock_valuation_snapshots`; new columns `stock_items.valuation_method` (item override) and the four ledger account ids of `stock_item_categories` (EF model, `EnsureCreated`; no migration).
  - Valuation: `at-date` values the stock as it stood at the end of the UTC day (today's quants with later movements undone) with the method of the item (own, else its category, else weighted average): moving average from the one-sided ledger movements, FIFO from the latest receipts (the rest at the average), standard cost from the item (no history is kept); `valuation_method` (`fifo`, `moving_average`, `standard_cost`) forces one method. Only the two `PUT` routes are owner or admin decisions (403 otherwise); the snapshot needs the write level. Not done: the ledger revaluation of the stock on hand (`revalue_on_change` is accepted and ignored, the response has no `revaluation`), persistent cost layers (`valuation/cost-layers`, landed cost uplift), `valuation/summary` (deprecated) and `kpis`, the company time zone of the legacy date (UTC here), the `InventoryValuationCalculatedEvent` and the daily snapshot job; the period closing and the inventory book still value with the standard or moving average cost of the item and ignore the item override.
  - Warehouses: `type` (standard, van, transit, quarantine, consignment, virtual) wins over `warehouse_type` (standard, transit, mobile_van, customer_consignment, vendor_consignment, subcontractor) and both read the same column; `code` must be unused (422, an addition); `address` is stored as a JSON string; `DELETE` answers 200 with the envelope and refuses the primary warehouse and a warehouse that still holds stock (422 `inventory_warehouse_primary` / `inventory_warehouse_holds_stock`). `GET warehouses` and `warehouses/{id}` list the zones with their bin counts, not the nested aisles, racks and bins (use `tree`). `tree` and `capacity-summary` list every zone, also an empty one. Not done: `is_locked`/workflow lock, `linked_partner_id` and `company_entity_id`, `warehouses/{id}/locations` and `locations/bulk`, `PATCH zones/{id}`.
  - Done in slice T1-31b `inventory 16/16` (18 routes): `landed-costs` (index, store, preview, show, apply, reverse), `waves` (index, store, show, cancel) and the eight `weighbridge` routes. Landed cost uplifts are stored as allocations and added to the derived cost layers; waves build pick lists without a reservation step and do not move stock to the staging bin yet; no segregation of duties on landed costs.
  - Done in slice T1-31c `inventory 17/17` (5 routes: `POST pick-lists/{id}/packing-list`, `GET packing-lists/{id}`, `POST pick-lists/{id}/ship`, `POST replenishment/hand-off`, `POST repair-orders/{id}/invoice` (`labels/locations` already existed). New tables `stock_packing_lists`, `stock_packages`, `stock_package_items` and journal source `inventory_revaluation` (EF model, `EnsureCreated`; no migration). Packing groups the picked goods by item master (boxes, or cartons plus pallets from `units_per_carton`) or as instructed, and fills the delivery note packages and weights. Ship issues the staged stock with a `SHIP` movement (the delivery note dispatcher does not move stock), creates the delivery note through the sales order shipper, fulfils the reservations and completes the wave once all its pick lists are shipped; confirming a pick now defaults to the wave staging bin. `replenishment/hand-off` feeds the reorder-rule demand into the purchase suggestion generator (`InventoryPurchaseDemandSource`; planned MRP orders are not part of the demand). A valuation method or standard cost change revalues the stock on hand into the ledger unless `revalue_on_change` is false (422 `fiscal_period` when no fiscal period is open; no `lines` JSON stored). The repair invoice answers 422 for a repair under warranty, unfinished, or with unpriced parts. No shipment release guard. Tests written, not run locally.)
  - Slice T1-31d closed the inventory module (18/18): persistent `inventory_cost_layers` with FIFO consumption, shelf-life enforcement on pick confirmation and `allocate-fefo`, and the transfer discrepancy resolution routes. Remaining gaps: moving-average cost is not updated on receipts; the customer minimum-residual rule is not applied to sales-order reservations. Goods-receiving movements are booked against the purchase receipt, so landed costs reach their cost layers, and a release from quarantine leaves the layers untouched; layers written before this fix keep the goods-receiving receipt id and are not picked up. The procurement receive routes (`purchase-orders/{id}/goods-receipt`) book stock as the legacy backend does: accepted goods of a line whose supplier catalogue SKU matches one stock item enter the receiving bin (the quarantine bin while an inspection is due, created when missing), with lot and serial checks and the moving average cost, and leave cost layers that landed costs pick up; the inspection moves released goods out of quarantine and a return takes them out again. Receipts created before this change have no booked bin, so their returns and inspections move no stock. `purchases/orders/{id}/receive` now books the received tracked products into the receiving bin of the default (oldest active) warehouse at the order unit price, as the legacy `ReceiveGoods` action does: it creates or adopts the product's stock item (category `GENERAL`), refuses inactive variants and books nothing when the tenant has no warehouse. Still different from legacy: the preferred/primary warehouse and default bin are not preferred, negative-stock shortfalls are not settled, and receipts registered before this change are not backfilled; the HTTP test is written but has not been run.
- `inventory` part 15 of 15 (slice T1-31, 14 endpoints, module `inventory`, write level for mutating routes): `GET /api/v1/inventory/valuation/cost-layers`, `valuation/summary`, `kpis`, `in-transit`, `POST warehouses/{id}/locations`, `warehouses/{id}/locations/bulk`, `PATCH zones/{id}`, `GET serials/{id}/graph`, `serials/{id}/recall`, `traceability/ddt/{id}/graph`, `safety-sheets/deliveries/{id}`, `POST safety-sheets/deliveries/{id}/send`, `POST|GET lots/{id}/coa`. New table `safety_data_sheet_deliveries`; new columns `stock_lots.coa_*` (EF model, `EnsureCreated`; no migration).
  - Cost layers and KPIs: layers are derived from the stock ledger on every call (receipts open a layer, outflows consume the oldest first per item and warehouse), `landed_cost_unit` is 0 and nothing is persisted; `kpis` needs `from`, `to` (not in the future) and `dead_stock_days` (1 to 3650).
  - Locations: the rack has no shelf level here, so `shelf_code` is stored as `shelf-bin` in the bin code; a bulk run is manager only, refuses more than 5000 bins and existing barcodes (422), and returns the count plus the first 50 bins.
  - Safety sheet deliveries: no mail transport exists, so `UnavailableSafetySheetMailer` (503 `safety_sheet_mail_unavailable`) is registered with `TryAdd`; every send is recorded as `failed` until a real `ISafetySheetMailer` replaces it. Serial and delivery-note graphs have no component links or delivery-note batch numbers to follow, so they use the lot of the serials.
- `ai-cognitive` accounting, copilot and insights (slice C1i, 2/2): 7 endpoints under `/api/v1/ai`: `POST /accounting/coding` (201) and
  `POST /accounting/reconciliation` (module `ai_review`, write level), `POST /copilot/query`, `POST /copilot/drafts` (`ai_copilot`),
  `POST /copilot/index/rebuild` (`ai_admin`, 202), `GET /insights` (`ai_review`, `horizon_days` 1-400) and `POST /insights/generate`. New table
  `ai_embeddings` (EF model, `EnsureCreated`; no migration, like the other modules). Deviations and unported behaviour:
  - Embeddings are made locally (`IAiEmbedder`, feature hashing, 256 dimensions) instead of by the model gateway, so no data leaves the installation;
    the index rebuild runs inside the request (no queue worker), answers 202 with `queued: false` and the counts, and is audited (`index_rebuilt`).
    Support tickets are not indexed (module not migrated); contacts, invoices, quotes and the fiscal rules are.
  - Analytics questions need the closed registry and governed executor of the `copilot` module, which is not migrated: `IGovernedQueryExecutor` has a
    default with an empty registry that refuses every query (422 `ai_query_refused`); in `auto` mode the question falls back to the index. Replace it
    when the copilot module lands.
  - The cash flow bands and payment behaviour models come from the `forecasting` module (T1-273); reorder candidates are not provided. Without a
    liquidity run `cash_flow` is null and without trained models `payment_risk` is empty; churn and the anomaly guard (duplicates, supplier IBAN change, non
    statutory VAT rates, missing QR-bill/SDI fields) produce findings. The line level VAT nature of the previous implementation is replaced by the invoice level nature.
  - `facts` of a draft must be a JSON object; the other filters of the shared list request are not validated on the dashboard.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `ai-orchestrator` (slice C2a of C2): all 9 endpoints under `/api/v1/ai-orchestrator`. Administration (module `ai_orchestrator`, read for GET and write
  otherwise): `GET /routing-policies` (policies in `data`; capabilities, missing capabilities, provider catalogue, residency modes and currencies in
  `meta`), `PUT /routing-policies/{capability}` (route constrained to the five capabilities, so another value is a plain 404 like legacy `whereIn`),
  `POST /routing-policies/test-connectivity`, `PUT /residency`, `PUT /budget-cap`, `GET /telemetry/consumption`, and `POST /rag/embeddings/upsert`
  (write). Invocation (module `ai_orchestrator_invoke`, read): `POST /dispatch` (prompt, vision or embedding call routed by the policy of the capability)
  and `POST /rag/search` (similarity search over the chunks the caller may read). New tables `tenant_ai_provider_routings`, `ai_invocation_telemetries` and
  `rag_vector_document_chunks` (EF model, `EnsureCreated`; no migration, like the other modules). API keys are protected by `ISecretProtector`
  (`RoutingKeyVault`), never returned (`has_api_key`, `api_key_last4` only). Residency violations are 403, an exhausted budget 402 (new
  `PaymentRequiredException`), a provider that is down 503 (`Retry-After`), a provider that refuses or answers badly 502, a missing policy 404 and the
  other domain rules 422; the codes are translated under `problems.ai_orch_*` in five locales. The orchestrator (`UnifiedAiOrchestrator`) applies the policy,
  the residency mode, the monthly budget (a spent budget degrades a hosted primary to a local model, or stops with 402), the PII guardrail
  (`AiPrivacyGuardrail`: IBAN mod 97, e-mail, AHV, UID, Partita IVA, Codice Fiscale, Swiss and Italian phones, caller entities; reversible through a per
  call `PiiRedactionVault`) before a hosted call, the failover to the fallback on a transient failure, and writes a telemetry row for every outcome,
  the stopped ones included (no prompt, no answer). `Idempotency-Key` on `dispatch` and `rag/embeddings/upsert` replays the stored answer without a second
  model call. Unported or deviating:
  - No vendor driver is installed: `IAiProviderDriver` (chat/vision and embeddings) has the default `UnavailableAiProviderDriver`, which never leaves the
    installation and fails every call as 503 `ai_orch_provider_unavailable`, so `dispatch`, `rag/embeddings/upsert` and `rag/search` answer 503 until a
    deployment registers the drivers of the vendors. The HTTP tests use a scripted driver.
  - `test-connectivity` goes through `IAiProviderProbe`; the infrastructure default `UnavailableAiProviderProbe` answers `reachable: false,
    error_code: "probe_unavailable"` (a hosted provider without a key still answers `api_key_required` without any call). A deployment replaces it too.
  - The semantic cache of deterministic answers of the previous implementation is not ported: `cache_hit` is always false and no policy change needs to flush it.
  - The RAG vectors are stored as JSON text in `rag_vector_document_chunks.embedding_json`, padded with zeros
    to 1536 dimensions; the cosine similarity of the newest 5000 candidates is computed in memory after the tenant and permission filters have run in the
    query. A record's chunks are updated in place, the surplus ones are soft deleted. The text is cut by characters (UTF-16 units)
    functions, not by tokens. The permission filter of the previous implementation `LIKE` for module wildcards is a `StartsWith` here (case sensitivity follows the database).
  - `ai_orchestrator_invoke` is read for `owner`, `admin`, `accountant`, sales and operations roles; `rag/embeddings/upsert` needs write on `ai_orchestrator`
    (owner, admin), as the other routes of the administration do. The search of an owner or administrator reads every chunk of the company, a member
    only the open ones and those of the grants of the membership (`payroll.view`, `payroll.*`, `*`); a suspended membership reads the open ones.
  - The consumption report folds the rows of the period in memory (portable SQLite needs no decimal aggregation); the previous implementation aggregates in the database. Prices
    and exchange rates are the indicative ones of the former configuration file.
  - Still to do for C2 (so C2 stays unticked in `PROGRESS.md`): `ai-governance` (C2b, 27 endpoints), `analytical-accounting` (C2c) and `analytics` (C2d);
    none of them exists in this API yet.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. A bug found while doing the slice and fixed:
    `PUT /residency` and `PUT /budget-cap` changed detached policies without tracking them, so they only saved when the policies were new.
- `app-v1-admin` (slice T1-3, 11 endpoints under `/api/v1/admin`, policy `PlatformAdmin`: 401 anonymous, 403 for a company user, no tenant context):
  `GET access-options`, `GET users` (`search`, `page`, `per_page` 1-100, default 25, pagination meta), `GET tenants` (same, default 50, items only like the
  the previous implementation), `GET users/{userId}/tenants`, `PUT`/`DELETE users/{userId}/tenants/{tenantId}` (role and `modules` as a module to level map; returns the remaining
  access of the user; 409 `last_owner` when the last active owner would be demoted or removed), `PUT tenants/{id}/plan` (`plan_code`, `max_users`,
  `max_custom_roles`, audited as `access.plan.changed` with before and after), `GET tenant-access-requests` (grid protocol, `status` defaults to pending,
  only users with a verified e-mail, oldest first) and `POST tenant-access-requests/{id}/approve|move|reject` (409 `access_request_not_decidable` when it
  was decided or the e-mail is not verified). The plan catalogue (starter, standard, professional, enterprise) is `AdminAccessCatalog`, the previous implementation
  the former configuration file. New table `tenant_access_requests` (`TenantAccessRequest`, EF model, `EnsureCreated`). Unported or deviating:
  - Custom roles (`tenant_custom_roles`) and the segregation-of-duties guard (`SodAssignmentGuard`, 409 `Segregation of Duties Conflict`) do not exist in this
    API yet: `custom_role_id` accepts only `null` (a UUID is a 422), `custom_roles` of the plan description is always 0 and no SoD review runs on `PUT
    users/{userId}/tenants/{tenantId}`. The plan `max_users` limit is described but, not enforced here (invitations do not check it yet).
  - Nothing creates a `TenantAccessRequest` yet: the self-service registration of this API still creates the tenant directly (`RegisterTenantCommandHandler`),
    so the requests are only created by data load or a later registration slice. Approving a request creates the tenant like the registration does; the first
    fiscal year and the default workflow definitions that the previous implementation seeds are not created.
  - `email_verified_at` of the requester is derived from `EmailConfirmed` (the Identity user has no verification timestamp): it shows the last update of the
    account. The decision mail goes through `IAuthMailer` with the new kinds `AccessApproved` and `AccessRejected` (the default mailer only logs it).
  - The tax identifier lookup of an approval (`TaxIdentifier`) normalizes Italian, Swiss, German, French, Spanish and US numbers
    memory over the active tenants; there is no row lock (`lockForUpdate`), two concurrent decisions on the same request are serialized by the transaction only.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `ai-governance` part 1/2 (slice T1-1): 13 of the 27 endpoints under `/api/v1/ai-governance` (module `ai_governance`, read for GET and write otherwise):
  the transparency register `GET /audit-logs` (grid protocol, newest first; filters `status`, `hitl_status`, `feature_code`, `data_sensitivity_class`,
  `provider_used`, `user_id`, `requires_hitl`, `from`, `to`, `q`), `GET /audit-logs/export` (CSV file by default, `format=json` for the rows plus the
  chain check), `GET /audit-logs/verify`, `GET /audit-logs/{id}`; the token budgets `GET|POST /budgets`, `PUT|DELETE /budgets/{id}` and
  `GET /finops/summary`; the human review `POST /hitl/{auditLogId}/approve|reject`; and `GET|PUT /policy`. Part 2 (slice T1-2, 14 endpoints) is described in the next entry.
  New tables `ai_audit_logs`, `ai_token_budgets`, `ai_token_ledgers` and `tenant_ai_policies` (EF model, `EnsureCreated`; no migration). The register is
  append only and hash chained per tenant exactly; the
  review fields are not hashed), so a record whose content changed shows `content_intact: false` and `verify` reports the first broken sequence. A review
  is decided once (409 `hitl_not_pending`), a rejection needs notes (422 `hitl_notes_required`). Unported or deviating:
  - Nothing in this API writes the register or the ledger yet: the AI gateway (`AiGatewayService`, sovereign router, LLM adapters, PII vault) belongs to
    part 2 or later. `AiAuditLogger.RecordAsync` and `AiTokenLedger.Create` are ready for it and are what the tests use to seed data; until then the register,
    the FinOps summary and the budget usage are empty in a real installation.
  - The the previous implementation policy has five abilities (`view`, `manage_budgets`, `review_hitl`, `manage_policies`, `manage_opt_outs`). The module access of this API only
    knows read and write, so any member holding one of the write grants of the module (for instance `ai_governance.manage_budgets`) can also change the policy
    or review a result, and a read grant (`ai_governance.view`) reads everything. Owners and administrators (and `ai_governance.*`) behave.
  - `GET /policy` seeds the safe defaults, since part 2, also the baseline routing rules (see the next entry).
  - The list endpoints use the grid protocol (`page`, `per_page` up to 200, `sort_by`, column filters) instead of the previous implementation `page`/`per_page` (max 100) with a
    `current_page`/`last_page` meta; a filter the register cannot read (malformed `user_id`, `requires_hitl`, `from`, `to`) is a 422 instead of being ignored.
    `to` accepts a day (inclusive) or a date and time. The CSV export is capped at 100000 rows, the JSON export at 10000.
  - Budgets: `monthly_token_limit` is read as a whole number up to 100000000000 (a `bigint`); `user_id` must be a member of the company (422 `user_id`); the
    budget scope, the alert threshold (the alert event itself is emitted by the gateway, part 2 or later) and the usage per currency follow the previous implementation; the usage
    is computed in memory from the ledger rows of the period (no decimal aggregation in portable SQLite). Exchange rate CHF per EUR is the reference 0.94 of
    the former configuration file. The FinOps summary converts the costs to the default currency of the company (CHF when it is neither CHF nor EUR).
  - Policy: `pii_entity_rules` replaces the whole rule set (a kind that is not sent goes back to enabled without patterns, like `normaliseRules`); a custom
    pattern must be a PCRE-style delimited expression (`/.../i`) that compiles as a .NET regular expression, so PCRE-only syntax is refused.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. Pre-existing and left alone:
    `ApplicationLayerRegistrationTests.RegisteredNamespaces_Are...` lists an older set of namespaces than `RegisteredNamespaces`.
- `ai-governance` part 2/2 (slice T1-2, completes the module: 27 of 27 endpoints) under `/api/v1/ai-governance`:
  the self-service objection `GET|PUT /me/opt-out` and `GET /opt-outs/status` and the choices `GET /options` (module `ai_governance_self`, open to every
  member), the objection register `GET|POST /opt-outs` and `DELETE /opt-outs/{id}`, the redaction sandbox `POST /playground/test-redaction` and the routing
  rules `GET|POST /routing-policies`, `GET|PUT|DELETE /routing-policies/{id}` and `POST /routing-policies/{id}/test` (module `ai_governance`, read for GET
  and the sandbox, write otherwise). New tables `ai_opt_outs` and `tenant_llm_routing_policies` (EF model, `EnsureCreated`; no migration); translations in
  the 5 locales of `ai-governance.json`. The PII detector and redactor, the sovereignty rule and the router are ported to Domain/Application. Unported or deviating:
  - The routing test (`POST /routing-policies/{id}/test`) goes through `IRoutingProbe`, whose only implementation is `UnavailableRoutingProbe`: every probe
    answers `ok: false` with the error `probe_unavailable` until the LLM adapters (Ollama, vLLM, Azure, Vertex, Anthropic, OpenAI) are ported.
    The gateway (`AiGatewayService`) and the redaction vault are still not wired to any request path, so nothing writes the audit register yet.
  - The baseline presets (`ensurePresets`) are created the first time a company reads its policy, the routing list or the sandbox, when it never had a rule
    (deleted rules count, so deleting all of them does not bring the presets back): one local Ollama rule per class and an inactive cloud rule for the
    public and internal classes. `POST /routing-policies` does not create them.
  - The company name dictionary of the sandbox (customers, suppliers, members) is read on every call; the previous implementation caches it encrypted for ten minutes.
  - The abilities are still read/write only (`manage_opt_outs` is a write grant of `ai_governance`). The opt-out list uses the grid protocol with the filters
    `subject_type`, `subject_id` and `active`; the routing list is a plain list (`data_sensitivity_class`, `feature_module`, `is_active`). A filter that cannot
    be read is a 422. An objection for a subject outside the company is a 422 `subject_not_found`.
  - Routing rules: the API key is stored through `ISecretProtector` and never returned (`has_api_key`). On update the provider used to check the endpoint is
    the one of the request only. Unsafe routes are 422 `unsafe_primary_route`, `unsafe_fallback_route` or
    `cloud_provider_not_local`.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-audit` (slice T1-4): all 10 endpoints of the probative audit ledger (Mod 005), none of which existed in this API. Reads (module `audit_trail`,
  owners, administrators and members holding `audit.view`): `GET /settings/audit-logs` (newest first, cursor page: `data[]` + `meta.next_cursor`/`limit`; filters
  `from`/`to` (window of at most 366 days), `actor`, `action`, `resource_type`, `company_id`, `channel`, `category`, `ip`), `GET /settings/audit-logs/integrity`,
  `GET /settings/audit-logs/archive` (list of the restores, or the archived entries of `restore_id`, with `verify=1` the verification of their chain) and
  `GET /audit/history/{resourceType}/{resourceId}` (any member who may read the module of the record type: Invoice and Payment `invoicing`, Contact `crm`,
  User `system`; another type is a 403). `POST /settings/audit-logs/integrity/verify` needs module `audit_verify` (`audit.verify`) and the three export
  endpoints (`POST /exports`, `GET /exports/{id}`, `GET /exports/{id}/download`) module `audit_export` (`audit.export`): both modules are new keys of
  `module-permissions.json`. `PUT/PATCH/POST/DELETE` on `/settings/audit-logs/{entry}` and on the history path are answered with 405 `audit_ledger_immutable`
  and `Allow: GET`. New tables `enterprise_audit_ledger`, `enterprise_audit_ledger_archive`, `audit_checkpoints`, `audit_integrity_runs` and `audit_exports`
  (EF model, `EnsureCreated`; no migration). The ledger is append only and chained per company with a keyed hash: `IAuditLedger` (`AuditLedgerWriter`) appends
  an entry to the unit of work of the caller (sequence, HMAC-SHA256 of the canonical JSON of the entry plus the previous hash, HKDF-derived per-tenant key);
  the keys come from `AuditLedger:MasterKeys:{version}` (a missing key is an error unless `AuditLedger:AllowDevelopmentFallbackKey` is true, which
  `appsettings.Development.json` and the test factory set). Export packages are zips (`entries.csv`, `entries.json`, `manifest.json`) stored under
  `AuditStorage:Directory` (default `App_Data/audit`), signed with an HMAC of their SHA-256 (`X-Audit-Package-SHA256`/`-Signature` on the download).
  - Deviations and gaps:
    - The ledger writer is not yet wired into the business flows: the only entries written today are the ones of the ledger itself (`AUDIT_INTEGRITY_VERIFIED`,
      `AUDIT_EXPORT_REQUESTED`, `AUDIT_EXPORT_DOWNLOADED`). Other slices call `IAuditLedger.AppendAsync` to record theirs (the previous implementation observers for invoices,
      contacts, payments and users have no counterpart yet), so a history is empty until they do.
    - Verification and export run inside the request (no background queue): `POST /integrity/verify` and `POST /exports` still answer 202, but the
      returned run/export is already `completed` (or `failed`, `error: export_failed`). A run that stays queued or running for 120 minutes stops blocking a new one.
    - Not migrated: the pseudonym map for the right to erasure (`audit_subject_map`: an entry with an `actor_ref` shows `[erased subject]`, the actor of the other
      entries is resolved to the user name), the per-tenant key rotation table (`audit_key_versions`; one active version from the options), the daily and period
      checkpoint jobs and the external anchoring (checkpoints are read and checked, nothing creates them yet), the alert gateway when a chain is broken, the PDF
      summary of an export, and the version 1 (plain SHA-256) hash of the oldest the previous implementation entries: only keyed version 2 entries verify, so rows imported from
      the previous implementation with `hash_version` 1 would be reported as altered.
    - `ip_address` keeps the truncated address (last IPv4 octet / last 80 bits of IPv6); `download_url` is the relative path, not an absolute URL; an export is
      refused (stored as failed) above 100000 entries; the throttles `10,1`/`20,1` of the previous implementation are not applied.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-cpq` part 1 of 2 (slice T1-5, 12 of the 22 endpoints; part 2 is slice T1-6). Done here: the approval ladder `GET/POST /api/v1/sales/quote-approval-tiers` and
  `PUT/DELETE /api/v1/sales/quote-approval-tiers/{id}` (owner and administrator write, module `invoicing`; DELETE answers 204), the signature links of the company
  `POST /sales/quotes/{id}/signature-links`, `GET /sales/quotes/{id}/signature-requests`, `POST .../signature-requests/{requestId}/revoke`,
  `GET .../signature-requests/{requestId}/verify`, and the anonymous customer pages `GET /api/v1/public/quote-signatures/{token}`, `.../pdf`, `POST .../sign` and
  `.../request-changes` (rate limited, `RateLimiting:QuoteSignaturePermitsPerMinute`, default 30 per client address). Part 2 (T1-6) holds the remaining 10:
  `quotes/{id}/approvals` (list, submit, approve, reject), `cpq`, `diff/{otherId}`, `margin`, `preview-pdf`, `revisions` and `simulate`.
  - The the previous implementation files for the quote itself (`/sales/quotes`, convert, revise, sign by the company) were already ported by earlier slices and are not touched; the
    new tables are `quote_approval_tiers`, `quote_approval_requests` (read here to decide whether a quote is cleared, written by part 2) and
    `quote_signature_requests`. `Quote.Sign` now accepts a null image: a typed signature keeps no image on the quote.
  - A link that is unknown, revoked, already used or expired answers 422 on the field `token`, not 404 as the generated spec says.
  - The front end address of the `url` returned with a new link comes from the setting `App:FrontendUrl` (empty: only the relative `path` `/quote-signature/{token}`).
  - The token is shown once and only its SHA-256 is stored; with an `Idempotency-Key` the replayed response of a creation repeats the same token.
  - The PDF is produced by the shared `SimplePdfWriter` (plain text, no layout, no logo or print template) with labels from the backend translations
    (`sales.cpq_pdf.*`, five locales); the previous implementation `DocumentPdfService` layout and the `print_template_id` are not ported. The audit certificate is appended to the
    PDF generated right after the signature and its SHA-256 is stored as `pdf_hash`.
  - Money and percentages are decimals (not bcmath strings), rounded half away from zero to two decimals: the approval thresholds reported in the triggers use the
    same two-decimal text. Locks (`lockForUpdate`) are replaced by the transaction of the command.
  - The two lists are plain lists. `QuoteApprovalEvaluator` (evaluate, is-cleared) and `MarginCalculator` are ported here because
    the signature needs them; submit, approve, reject and the margin simulator come with part 2.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-cpq` part 2 of 2 (slice T1-6, the remaining 10 of the 22 endpoints, so the module is complete). Done here, all under `/api/v1/sales/quotes/{id}` and module
  `invoicing` (write access for the POSTs): `GET approvals`, `POST approvals/submit`, `POST approvals/approve`, `POST approvals/reject`, `GET cpq`, `GET diff/{otherId}`,
  `GET margin`, `GET preview-pdf`, `GET revisions` and `POST simulate` (new `QuoteCpqController`; the signature links of the same the previous implementation controller stay in
  `QuoteSignatureLinksController`).
  - `GET cpq` is the same quote resource as `GET /sales/quotes/{id}` (lines, snapshots, optional lines; cost, labor cost and margin of the lines only for the roles
    that see costs); the previous implementation custom fields of the quote (`CustomFieldPresenter`) are not part of it. `GET margin` and `POST simulate` answer 403 to the roles that do
    not see costs (owner, admin, sales manager, accountant); `simulate` never writes anything and is a POST only because it takes a body.
  - Approval ladder: `submit` replaces the pending requests with one per active tier up to the highest level breached and moves the quote to pending approval
    (a quote within standard terms is left as it is and the list is empty; an accepted or invoiced quote answers 403, a quote that cannot go to pending approval
    answers 422 on `status`). `approve` and `reject` decide the lowest pending level: owners and administrators decide every level, a sales manager only the levels
    of the role `sales_manager` (422 on `quote` otherwise or when nothing is pending); the last approval approves the quote, a rejection closes every other pending
    level and rejects the quote. `rejection_reason` is required on reject and ignored (but validated, max 2000) on approve. The route works without the workflow
    engine of the previous implementation `Workflow` (not ported), exactly as the older `/invoicing/quotes/{id}/submit-for-approval` route does.
  - `GET approvals` leaves the cost and margin `figures` out for the roles that do not see costs; `cleared` is the same rule that blocks the signature links.
  - `GET revisions` lists the whole group of the quote (also when called on a revision), oldest first; the first revision is number 1.
    `GET diff/{otherId}` answers 422 on `quote` when the two quotes are not revisions of the same quote; cost and margin totals, `cost_price`/`labor_cost` changes and
    the cost keys of the configuration snapshots are left out for the roles that do not see costs. Numbers are decimals, not bcmath strings.
  - `GET preview-pdf?locale=it|de|fr|en&show_technical_details=true|false|1|0` renders with the same `QuotePdfRenderer` as the public page (plain text PDF, no print
    template), without the signature certificate; `locale` is required (422), the file is served inline.
  - `simulate` modes `discount_percent`, `target_margin_percent`, `target_total_price`; `value` max is 100 (percentages) or 999999999999 (price). The bcmath scale
    (6 and 8 digits, truncation) is replaced by decimal arithmetic with a final rounding to two decimals, so a result can differ from the previous implementation by one cent.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-dashboard` and `app-v1-ecommerce` (slice T1-7): 13 endpoints, none of which existed in this API. Dashboard (any authenticated user of the tenant, no module):
  `GET /dashboard/available-widgets`, `GET /dashboard/data?widgets=a,b` (an unknown widget is a 422 on `widgets`; a widget that fails answers `error` instead of `data`),
  `GET|PUT /dashboard/layout` (personal layout per user and tenant, `widgets_layout[]` of `widget_id`, `x`, `y`, `w`, `h`, `settings` on a 12 column grid; the factory
  layout until saved) and `POST /dashboard/layout/reset`. The six widgets are `revenue_kpi`, `cash_flow_trend`, `overdue_invoices`, `low_stock_alert`,
  `ecommerce_sync_status` and `top_selling_products`. E-commerce (module `integrations`, write level on every mutation): `GET|POST /ecommerce/channels` (grid; the
  webhook secret is shown once, in the creation answer), `GET|PUT|PATCH|DELETE /ecommerce/channels/{id}`, `POST .../sync` (`filters`: `orders`, `stock`, `products`;
  default orders and stock) and `POST .../test-connection`; the shop calls `POST /webhooks/ecommerce/{channel}` (anonymous, rate limit policy `ecommerce-webhook`,
  300 per minute, signature of the platform as the only credential, replay protection by body hash and delivery id). Credentials and webhook secrets are stored
  protected (`ISecretProtector`) and never returned (only `credential_keys`). Outbound calls go through a guarded client (public addresses only, no redirects;
  `Ecommerce:AllowPrivateNetworks` for local development). New tables `dashboard_layouts`, `ecommerce_channels` and `ecommerce_mappings` (EF model, `EnsureCreated`; no
  migration). `ProcessEcommerceWebhookCommandHandler` is a new reviewed reader of `ICrossTenantReader` (the channel id in the path is the tenant routing).
  - Deviations and gaps:
    - Products, variants and stock are not migrated yet: `IEcommerceCatalog` and `ILowStockReader` are placeholders (`DeferredEcommerceCatalog`,
      `DeferredLowStockReader`). So a pull imports orders with their lines described by name only (no SKU match, no stock movement), the `products` and `stock`
      filters of a sync push nothing, `low_stock_alert` is empty and `top_selling_products` has no SKU. Replace the two registrations when the catalog arrives.
    - `stock` is reported `queued`; there is no queue. Empty settings are stored and returned as `{}`.
    - The replay store is in memory (`MemoryWebhookClaimStore`): a clustered deployment needs a shared `IWebhookClaimStore`. A delivery that fails is released so the
      shop can retry it.
    - A failure of one widget is caught per widget; a failure that leaves the `DbContext` faulted would still fail the following widgets of the same request.
    - Shipping lines of an imported order are described with the translated `ecommerce.order.shipping` text, not with the previous implementation product lookup.
  - Tests: unit and HTTP integration tests (including the three drivers against a scripted HTTP handler) were written but, by the rules of this migration, not run locally.
- `app-v1-recurring-contracts` part 1 of 2 (slice T1-11): 8 of the 18 endpoints, none of which existed in this API (nothing in `billing-plans`, `sbc-subscriptions`
  or the ledger recurring journals covers them; those are different tables). Module `invoicing` (read for GET, write otherwise): `GET|POST /recurring-contracts` (grid
  with `per_page` 15 plus the legacy filters `status`, `contract_type`, `customer_id`, `due_before`, `renewing_within_days`, `search`), `GET /recurring-contracts/metrics`
  (counts, MRR and ARR per currency), `GET|PUT|DELETE /recurring-contracts/{id}`, `GET|POST /price-indices` (grid with `per_page` 24, newest month first; the POST is an
  upsert per index and month and always answers 200). A contract is written with its lines and its optional indexation clause in one transaction; a `PUT` replaces the
  lines when `lines` is sent and merges the clause into the active one. New tables `recurring_contracts`, `recurring_contract_lines`, `contract_indexation_clauses`,
  `contract_indexation_logs` and `price_index_rates` (EF model, `EnsureCreated`; no migration). Amounts are decimal strings and use truncating arithmetic.
  - Part 2 (T1-12) added the other 10 endpoints, see the next entry; the mutators of `ContractIndexationLog`, `LastAdjustedAt`, `LastBilledDate`, `CancelledAt` and
    `CancellationReason` and the billing run tables exist since then.
  - Deviations and gaps:
    - `GET /recurring-contracts/{id}` and the `PUT` answer include `indexation_logs`; the list and the `POST` answer omit it. The `billingRunItems.invoice`
      the previous implementation show loads is not part of its resource and is not returned.
    - A `PUT` ignores explicit nulls on fields that cannot be null (`status`, `next_billing_date`, `auto_renew`, `notice_period_days`); the previous implementation would fail with a database error.
      `lines` sent as an empty array on a `PUT` removes every line. `vat_rate_id` is a plain UUID with no existence check, like
      the previous implementation rule. A new contract gets the number `CTR-` plus 8 random hexadecimal characters when none is sent.
    - The list filters `customer_id`, `due_before` and `renewing_within_days` are validated (422 when malformed); the previous implementation passed them to the query as they came. The text
      search is case-insensitive over number, title and customer company name.
    - `DELETE` is a soft delete that keeps the lines, the clause and the history; the answer is 200 with a message.
- `app-v1-mobile` part 1/2 (slice T1-9) is ported except for the items below:
  - Approvals: the workflow engine (`app-v1-workflow`) is not migrated yet, so `GET /mobile/approvals` and `POST /mobile/approvals/{stepId}/decision` run on `IMobileApprovalGateway`; the default `UnavailableMobileApprovalGateway` returns an empty inbox and a 404 for every decision. Replace the adapter when the workflow slice lands.
  - Bootstrap attendance comes from `IMobileAttendanceSource`; since T1-10 the default `RepositoryMobileAttendanceSource` reads the work sites and the shifts (see part 2 below).
  - Push: `IMobilePushGateway` defaults to `LogMobilePushGateway` (log only, no FCM or APNs relay), so wipe and new-document pushes are not delivered yet.
  - PKCE: authorization codes live in `IMemoryCache` (single node; a multi-node deployment needs a shared `IPkceCodeStore`). The access token is issued at the `/token` step (not at authorize) and the device is bound to the token through the `ff:sid` session claim instead of the Sanctum `access_token_id`.
  - Mobile authorize enforces the same checks as `/auth/login` (active, e-mail confirmed, lockout, second factor challenge); SSO-only and password-expiry policies are not applied.
  - Payslip publishing requires the target user to be a member of the tenant; the revoke-all-on-termination listener is not ported.
  - Nested validation error keys use the `entities[0].entity_name` form; the admin device list uses the grid protocol (default page size 50).
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-system` (slice T1-16, 9 endpoints, none existed before): `GET|POST /system/backups`, `POST /system/backups/restore-upload`, `GET /system/backups/status`,
  `GET|DELETE /system/backups/{id}`, `GET /system/backups/{id}/download`, `POST /system/backups/{id}/restore` (module `system`, read for GET, write otherwise; `store`,
  `restore-upload`, `download` and `restore` carry the `sensitive-system` rate limit, 10 per minute and user, `RateLimiting:SensitiveSystemPermitsPerMinute`) and the anonymous
  `GET /system/bootstrap-support` (secret in the `X-Bootstrap-Secret` header compared in constant time, 5 per minute and address, `RateLimiting:SupportBootstrapPermitsPerMinute`;
  closed with 403 while `Bootstrap:Secret` is empty). New table `tenant_backups` (EF model, `EnsureCreated`; no migration), entity `TenantBackup`.
  - The archive is a ZIP with `data.json` (every row of every tenant table, exported as stored through ADO.NET with parameters), `manifest.json` (row counts per table and the
    SHA-256 of the data) and `manifest.sig` (ASP.NET Core Data Protection signature of the manifest). The tables and their insertion order come from the EF relational model
    (`TenantTablePlanner`): the tables with a `tenant_id` column plus the child tables reachable through a single column foreign key. Excluded: `tenants`, `tenant_user`,
    `roles`, `role_assignments`, `tenant_access_requests`, `tenant_backups`, `user_sessions`, `mobile_device_sessions`, `idempotency_keys`, `privacy_consent_ledger`,
    `privacy_sensitive_access_logs` and every table starting with `audit_`, `enterprise_audit`, `security_audit` or `ai_audit` (append-only evidence and identity stay
    untouched). Secret columns (`password`, `token`, `*_secret`, `*_token`, `credentials`, ...) are never exported and a table whose secret column is not nullable is left out.
  - The stored archive is encrypted with Data Protection (`FFBK1` header) unless `Backup:EncryptionEnabled` is false; the download is the plain ZIP and `restore-upload`
    accepts the plain ZIP or the stored encrypted file. Keys: the Data Protection key ring must be persistent and shared by every node, otherwise archives and signatures made
    before a key loss cannot be opened. `restore` verifies signature, tenant, checksum, tables, columns, row counts and the tenant column of every row before touching anything,
    takes a `pre-restore-safety-{timestamp}.zip` snapshot (kept by `Backup:SafetyRetention`), puts the tenant in maintenance (`IsMaintenance`, unsafe methods answer 503 for
    others) and replaces the data in one transaction, children deleted first and parents inserted first; self referencing tables are inserted parent first; SQLite defers
    the foreign keys, PostgreSQL does not, so a cycle between two tables (not a self reference) fails the restore and rolls it back.
  - Deviations and gaps:
    - There is no queue worker, so `POST /system/backups` builds the archive inside the request: the 202 answer already carries `completed` or `failed` (the previous implementation answers
      `pending` and generates it in `GenerateTenantBackupJob`). The archive is held in memory (limit 512 MB per entry, 25 MB for an upload).
    - Files stored by the tenant (attachments, signatures, SDI and payslip files) are not part of the archive (`files` is empty in the manifest and `files` in the restore summary
      is 0); there is no common file store yet. Derived figures are not recalculated (`recalculated` 0), no rows are skipped (`skipped_rows` 0), and the audit ledger is neither
      exported nor restored.
    - The scheduled daily backup, the retention command, the restore drill and the hourly RPO check of the previous implementation are not ported (no scheduler); `status` computes the same
      states (`never`, `failing`, `stale`, `ok`) from the stored backups.
    - A table with a foreign key from an excluded table that is not removed by the restore (none is known today) would make the restore fail and roll back.
    - `download_url` is the relative path `/api/v1/system/backups/{id}/download`; the list answers at most 200 rows per page (the grid
      reader caps `per_page`, the previous implementation allowed 1000).
    - The support account of the bootstrap is created through `IInvitationAccountGateway` without a tenant (a `NewAccountRequest` with an empty `TenantId`), its random
      24 character password is handed to `IAuthMailer` as an `AuthMailKind.SupportBootstrapped` message; the default mailer only logs that a message was discarded, so until a
      real mail transport is registered nobody receives the password (reset it with the password reset flow). The request runs in a transaction, so a mailer that throws
      leaves no account behind.
  - Tests: unit tests (service, handlers, validator, status states, restore service, bootstrap, password generator) and HTTP integration tests (lifecycle, retention, restore and
    restore-upload round trips, forged and altered archives for every refusal code, states, guards, rate limits, bootstrap) were written but, by the rules of this migration, not run locally.

---

Author: [Davide Nava](https://github.com/davide-nava)
- `app-v1-inventory` (T1-8, 9 endpoints) is ported on a deliberately minimal inventory model, because the `inventory` module itself is not migrated yet:
  - `CatalogProduct` (table `products`: SKU, barcode, prices, tax rate, parent/variant link, option attributes, `discontinue_on_zero_stock`, `min_stock`) and `StockMovement`
    (table `stock_movements`: signed in/out/adjustment ledger, stock = sum of signed movements, read through `ProductStockReader`). The `inventory`, `wms` and `product-catalog` slices extend
    these entities (bins, lots, serials, valuation, images, categories) instead of replacing them.
  - Variants are soft-deleted; the delete is refused with 422 `variant_has_references` when any mapped entity with a `ProductId`, `FinishedProductId` or
    `RawProductId` references the variant (`ProductReferenceChecker`). The ecommerce mappings of the previous implementation are not migrated. The `array_filter` quirk of the previous implementation (price 0, min_stock 0 and
    `is_active=false` ignored on create) is not replicated: explicit values are honoured. Variant SKUs and internal barcodes derive from SHA-256 instead of md5. A variant used as
    the parent of a new variant answers 404 (`parent_is_variant` is therefore unreachable).
  - Barcodes and label PDFs use dependency-free generators: EAN-13, EAN-8, Code 39, Code 128 (subset B only, no subset C compression) and QR through `IQrCodeEncoder`; PNG and PDF 1.4 are
    written by hand. Validation messages of the barcode, variant and label requests are English literals; domain failures are translated through the `labels.errors.*`/`problems.*` keys.
  - `POST /inventory/labels/print` is a read-only POST available at read level and returns a binary PDF; the generic idempotency middleware stores bodies as text, so
    replaying it with an `Idempotency-Key` would return a corrupted PDF: do not send the header on this endpoint.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `app-v1-recurring-contracts` part 2 of 2 (slice T1-12): the other 10 endpoints, module `invoicing` (write level for POST, read for GET), all wrapped in the usual
  `{success, message, data}` envelope: `POST /recurring-contracts/{id}/activate|suspend|cancel|renew|apply-indexation|bill-now`,
  `GET /recurring-billing/preview`, `GET|POST /recurring-billing/runs` (grid with `per_page` 15, newest first; the POST answers 201) and `GET /recurring-billing/runs/{id}`.
  New tables `recurring_billing_runs` and `recurring_billing_run_items` (EF model, `EnsureCreated`; no migration; the idempotency key is unique per company). Billing is ported
  from `PeriodicBillingBatchProcessor`: a cycle is the contract period from `next_billing_date` (in advance) or from the day after `last_billed_date` (in arrears), month ends are
  clamped like Carbon `addMonthNoOverflow`, the idempotency key is `contract:{id}:{start}:{end}`, a cycle that already has a successful item is skipped (item `skipped`, contract
  dates still advance), a contract past its end date is extended by `renewal_period_months` when it auto-renews and set to `expired` otherwise, and the run closes as
  `completed`, `partial_failure` or `failed`. Indexation, proration and cycle amounts use truncating arithmetic, `ProrationCalculator`).
  - Invoices come from the sales invoice engine (`InvoiceIssuer`): number from the gapless series, payment schedule, exchange rate frozen, ledger entry; the notes, line
    descriptions and due date (payment term days, else 30) are the previous implementation ones.
  - Deviations and gaps:
    - The invoice engine always issues the document, so a generated invoice is `posted` even when `invoice_auto_issue` is false; the flag is kept on the contract.
      The invoice total is the engine's (rounded to 2 decimals), not the 4-decimal bcmath sum of the cycle; the preview still shows the bcmath amounts. A contract in a currency that
      has no exchange rate against the accounting currency of the company fails (`exchange_rate_missing`): in a run it is a `failed` item, on `bill-now` a 422/409.
    - the previous implementation wrapped each contract of a run in its own database transaction. The unit of work has no savepoints, so a run is one transaction; the checks that can fail (lines, exchange
      rate) are made before anything is staged, so a failed contract leaves nothing behind, but an unexpected exception aborts the whole run (rolled back).
    - Like the previous implementation the lifecycle actions and `bill-now` do not look at the current status (a cancelled contract can be activated or billed). `bill-now` is refused (422, key `contract`)
      when the cycle was already billed or the contract has no lines, where the previous implementation would have failed on the unique key or built an empty invoice. `apply-indexation` answers 422 (the previous implementation
      threw a 500) when the contract has no active clause (`indexation_clause`) or the rate is of another index (`price_index_rate_id`).
    - Proration modes are ported in full, but, the batch always bills a whole cycle, so they never reduce an amount. The scheduled run (`run_type` `scheduled`) has no
      scheduler here (the artisan command is not ported); only the manual run and `bill-now` exist. `GET /recurring-billing/runs` returns the items with contract, customer and invoice
      filled in.
    - `cutoff_date` is validated as `yyyy-MM-dd` (422), `contract_ids` must be UUIDs of contracts of the company (`contract_ids.N`).
  - Tests: unit tests (billing periods, proration, indexation maths and service, lifecycle and billing handlers, validators) and HTTP integration tests (the 10 endpoints, the real
    invoice engine, idempotency, access and tenant isolation) were written but, by the rules of this migration, not run locally.
- `app-v1-mobile` part 2/2 (slice T1-10, the other 14 routes: payslips list/download/read-receipt, `receipts/parse`, shifts GET/POST/DELETE, sync entities and delta, tenants, work-sites GET/POST/PUT/DELETE; the module is complete) is ported except for the items below:
  - Clock-in records (`time_entries`) are not migrated yet: the bootstrap `attendance.open_entry` is always `null`. Replace `IMobileAttendanceSource` when the time-clock slice lands.
  - Offline delta sync: only `work_sites`, `employee_shifts`, `payslip_documents`, `contacts` and `warehouses` have records (`EfMobileSyncReader`). `products`, `work_orders`, `appointments`, `expenses` and `time_entries` are announced by `GET /mobile/sync` and the bootstrap but their modules are not migrated, so a delta for them is an empty page; the app keeps working and fills in as the modules arrive. The `contacts`, `work_orders`, `appointments` and `expenses` entities need read access to the `crm`, `workshop` and `hr` modules; the other entities are open to every member and the own-record ones (`employee_shifts`, `payslip_documents`) only show the rows of the caller.
  - The cursor of the delta sync is opaque base64 of `ticks|id`; clients must treat it as an opaque string. Deleted records come in `deleted` as identifiers, and a completed pass refreshes the manifest of the device.
  - The the previous implementation abilities `manage-work-sites`, `manage-shifts` and `view-all-attendance` became the modules `mobile_work_sites_admin`, `mobile_shifts_admin` and `mobile_attendance_admin` (owner and admin, or the grants `mobile.manage_work_sites`, `mobile.manage_shifts`, `mobile.view_all_attendance`, `mobile.*`).
  - Shifts: the employee of a new shift must be a member of the company and the work site one of the company. A `null` `shift_type` is stored as `regular`. The default listing window is Monday of the current week (UTC) up to four weeks ahead; `from` and `to` are read as UTC instants. A deleted work site stays referenced by its shifts but is no longer shown on them.
  - Work sites: a `PUT` that sends a field as `null` is a 422; the default radius is 150 m.
  - `GET /mobile/payslips` pages with `page` and `per_page` (50 by default, 200 at most) instead of the fixed the previous implementation `paginate(50)`; the meta carries `current_page`, `last_page` and `total`. Downloading serves the PDF as `<title>.pdf`; a document whose file is gone is a 404 (`document_missing`) and records no read receipt.
  - `receipts/parse` is a port of the previous implementation regular expressions: an impossible date such as 31/02 gives `date: null` (Carbon could roll it over) and amounts too large to represent are ignored.
  - `GET /mobile/tenants` reuses the admin access reader: besides `tenant_id` and `tenant_name` it returns `role`, `suspended`, `permissions` and `modules`.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The new tables (`work_sites`, `employee_shifts`) are created by `EnsureCreated`; there is no EF migration yet.
- `app-v1-reports` (slice T1-13): all 14 endpoints, none of which existed in this API. New tables `email_blacklist` (company entries plus global entries without tenant,
  read-only for the companies), `notification_preferences`, `tenant_report_settings`, `scheduled_report_deliveries` and `scheduled_report_audit_logs` (EF model, `EnsureCreated`;
  no migration). Module `system` (read for GET, write otherwise) guards `/email-blacklist` and `PUT /tenant-report-settings`; every other authenticated route of the slice needs
  only a signed-in user of the company. `GET /email-blacklist` is a grid (50 per page, newest first), `POST` is an upsert per address that always answers 201, `DELETE` answers 204
  and only removes entries of the company (404 for global and foreign ones). `GET /notification-preferences` and `GET /tenant-report-settings` answer the stored values or the
  unsaved defaults with a null `id` (time zone and language follow the country of the company); both `PUT` replace the whole record and add an audit entry. The daily summary
  routes preview the mail (HTML, text and structured summary), queue an on-demand (`send-now`, `user_id` of another member needs an owner or administrator) or test report
  (`send-test`, 5 per 5 minutes per user, then 429 with `Retry-After`) and list the deliveries (15 per page, `deliveries_page`) and audit entries (20 per page, `audit_page`;
  all of the company for owners and administrators, the own ones otherwise; the totals are in `meta`). The public routes (no sign-in, rate limit policy `report-tracking`,
  120 per minute and address) are authenticated by an HMAC-SHA256 signature of the path and the query (`ReportLinkSigner`, `Reports:SigningKey`, a random per-process key
  when it is not configured): `track/open` answers a 1x1 GIF, `track/click` records the click and redirects to `Reports:FrontendUrl` plus an allowed page (anything else falls
  back to `/dashboard`), `unsubscribe` (GET and the RFC 8058 POST) switches the preference off and puts the address on the suppression list of the company.
  - Gaps:
    - The sections of the daily summary (dashboard, billing, deadlines, CRM, calendar, inventory, support, news, insights; the previous implementation `ErpDailySummaryAggregator` and
      `ErpInsightsGenerator`, about 1000 lines over the other modules) are not ported: a feature module fills its section by registering an `IDailySummarySection`, and a section
      nobody registered is reported as `{"available": false}`. The preview, the header (company, user, time zone, currency) and the HTML/text rendering work without them.
    - There is no mail worker: `send-now` and `send-test` record a `queued` delivery with its `report_queued` audit entry (and create the user preference when missing) but nothing
      sends the mail, so `sent_at`, `message_id`, `provider_status` and the `report_sent`/`report_failed` events stay empty, and the scheduled sending (`ScheduleMatcherService`, the
      per-company hourly `rate_limit_per_hour`, `last_sent_at`/`last_period_key`) is not implemented. Nothing builds the signed open, click and unsubscribe links of a mail either.
    - The unsubscribe link and the report mail headers are not generated by the preview; the custom header and footer HTML of the company settings are inserted unescaped, as
      the previous implementation does (they are written by the administrators of the company).
    - Booleans of the preference body must be JSON booleans; the preview flags in the query string accept `1/true/on/yes`.
    - `ApplicationLayerRegistrationTests.RegisteredNamespaces_...` already lists only part of the registered namespaces (it was stale before this slice) and was not changed.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The `ListAsync` of `IRepository` is not tracked: the upsert
    of `POST /price-indices` (T1-11) modifies an untracked entity and never saves it on the update path; the handlers of this slice load the entity with `GetByIdAsync` first.
- `inventory` part 1 of 15 (slice T1-17, 15 endpoints under `/api/v1/inventory`, module `inventory`, write level for POST and PATCH): `POST abc-classification/run`, `GET|POST abc-overrides`, `GET|POST abc-runs`, `GET abc-runs/{id}`, `GET|POST adjustments`, `GET adjustments/{id}`, `POST adjustments/{id}/approve|reject`, `GET availability`, `GET barcode/lookup`, `POST barcode/scan`, `PATCH bins/{id}`. This slice builds the real inventory foundation on top of the minimal T1-8 model: new tenant tables `stock_item_categories`, `stock_items`, `stock_lots`, `stock_serial_numbers`, `warehouse_zones`, `warehouse_aisles`, `warehouse_racks`, `warehouse_bins`, `stock_quants`, `inventory_adjustments`, `inventory_adjustment_lines`, `inventory_abc_runs`, `inventory_abc_run_items`, `inventory_abc_overrides`, `inventory_count_policies`. `StockMovement` (table `stock_movements`) was extended into the double-entry ledger (`product_id` is now optional; new `stock_item_id`, source/destination bin, lot, uom, valuation, movement type, origin document and execution columns) instead of adding a second movement table, so the product stock of T1-8 keeps summing the same rows; adjustment movements carry the item's `ProductId`. `StockItem.ProductId` makes `ProductReferenceChecker` see stock items. Gaps:
  - Adjustments: the legacy workflow engine is replaced by manual approval. An adjustment whose absolute net value is above `Inventory:AdjustmentApprovalThreshold` (500 by default) waits as `pending_approval` (locked); approve and reject need the owner or admin role of the tenant (403 `inventory_manager_required`) and the creator cannot decide on their own adjustment (403 `inventory_adjustment_decision_denied`). `reason`, `notes` and `delegate_to_user_id` of the decision body are validated but not stored (no workflow history). Smaller adjustments are approved and posted at once.
  - Valuation layers and costing, the stock freeze and period-closing guards, the inventory audit entries and the general-ledger posting are not ported: `journal_entry_id` and `gl_posted_at` stay null, `StockItem.CurrentMovingAverageCost` is not updated by adjustments, and approving or rejecting an adjustment does not reconcile a count session (the counting slices will).
  - `inventory_count_policies` held only the ABC fields (shares 80/95, period 365 days, default class "C") in T1-17; T1-18 extended it with the cadence, recount, approval and account fields. `GET warehouses/{id}` does not yet embed `zones` and `bins` (the warehouse zones routes are a later slice).
  - ABC consumption is the sum of the valuation of the executed outbound movements (source bin set, no destination, movement type not an adjustment, transfer or receipt) of the period, aggregated in memory because SQLite cannot sum decimals; items with a manual override keep their class in runs and `apply` leaves locked items alone.
  - `POST barcode/scan` answers `bin`, `serial_number`, `lot`, `item`, `gs1_composite` or `unknown` in that order; the bin entity is the stored columns only. in `barcode/lookup` a code without GS1 elements gives `gs1: []`.
  - `GET availability` needs both `stock_item_id` and `warehouse_id` and plans fifo, lifo or fefo (item rule, then warehouse rule) over non-blocked zones, skipping quarantined and expired lots.
  - Translations (5 locales) of the messages and of the problems `inventory_manager_required`, `inventory_adjustment_decision_denied`, `insufficient_stock`, `bins_outside_warehouse`, `invalid_abc_shares` and `invalid_uuid` are in `app-v1-inventory-stock.json`. Invalid UUIDs in a query string are 422 `invalid_uuid`.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The new tables are created by `EnsureCreated`; there is no EF migration yet.
  Fixed in slice T1-54: the upsert of `POST /price-indices` now calls `Update` on the existing rate (regression test in `PriceIndicesTests` and `UpsertPriceIndexRateCommandHandlerTests`); the other
  handlers of the recurring contracts area (writer, lifecycle, indexation, billing) were checked and already call `Update` for every entity they load with `ListAsync`.
- `pricing` part 1 (slice T1-54): 16 of the 25 endpoints of the module, none of which existed in this API; module `pricing` guards all of them (read: owner, admin, accountant, accountant_readonly,
  external_fiduciary, sales, sales_manager, procurement_manager; write: owner, admin, accountant, sales_manager). New tables `customer_special_prices`, `margin_policies` and `price_list_histories` (EF model,
  `EnsureCreated`; no migration). Done: `GET|POST /pricing/price-lists/{listId}/items`, `POST .../items/bulk`, `PUT|DELETE .../items/{id}` (the existing `PriceListItem` entity, the list must belong to the company,
  otherwise 404; the bulk save matches by product, minimum quantity and validity start, applies the rows in order and answers `{created, updated}`), `GET /pricing/price-history`,
  `GET|POST /pricing/special-prices`, `GET|PUT|PATCH|DELETE /pricing/special-prices/{id}`, `GET|POST /pricing/margin-policies`, `GET|PUT|PATCH|DELETE /pricing/margin-policies/{id}`.
  The lists are grids (`GridRequestReader`: `page`, `per_page` 50 for the items and 25 for the rest, max 200, `grid_values`) with the legacy filters (`product_id`; `price_list_id`, `price_list_item_id`,
  `product_id`; `customer_id`, `product_id`, `currency`; `scope`, `scope_id`); the stores answer 201 and the deletes 204. Every change of a price, a discount cascade or a discount mode
  of a list item or a special price writes an immutable `price_list_histories` row (old and new price and cascade, `effective_at`, the user, the request `reason`; a deletion has the reason "deleted", a bulk
  save "bulk update" when no reason is sent; an update that changes none of the three writes nothing). The history is written by the handlers (`PriceHistoryRecorder`) in place of the previous implementation observers, also by the
  existing `POST|PUT /catalog/price-lists` when it saves items (a `created` row per item, as `createMany` did; the legacy mass delete of the old items writes none). The history list shows the newest change
  first and `changed_by_name`.
  - Decisions: a `PUT` validates only the fields it sends (as `forMethod` did) and a sent `valid_to` needs a `valid_from` in the same request; `scope_id` of a margin policy is required unless
    the scope sent in the same request is `GLOBAL`, so a `PUT` of a non-global policy must repeat `scope` and `scope_id` (the legacy rule); a decimal comma in a cascade ("10,5+5") is accepted and stored with a point;
    `max_quantity` is checked against `min_quantity` only when both are sent, otherwise the item rule (the maximum cannot be below the minimum, default 1) answers 422; the product of an item or a special price is
    checked with `IProductLookup` (the products table is not ported, so any well-formed identifier is accepted and the history and the prices keep the product id without a foreign key).
  - Left to T1-55 (done, see below): the 9 remaining endpoints, the price resolution engine and the margin guardrail.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `pricing` part 2 (slice T1-55): the 9 remaining endpoints of the module, none of which existed in this API; same `pricing` module guard (read: GET; write: POST, PUT, PATCH and DELETE, owner, admin, accountant,
  sales_manager). New tables `promotions` and `margin_override_approvals` (EF model, `EnsureCreated`; no migration). Done: `GET|POST /pricing/promotions`, `GET|PUT|PATCH|DELETE /pricing/promotions/{id}` (grid, 25 per
  page, filters `type` and `is_active`), `POST /pricing/resolve`, `GET /pricing/margin-overrides` (grid, filter `document_id`, latest approval first), `POST /pricing/margin-overrides/approve` (201) and
  `GET /pricing/margin-overrides/check/{documentType}/{documentId}` (`sales_quote` or `sales_order`, anything else or a missing document is 404).
  - Promotions: `code` (40, unique among the live promotions of the company, a promotion keeps its own code on update), `name` (160), `type` (BUY_X_GET_Y, FREE_GIFT, BUNDLE_DISCOUNT, CART_VALUE_TIER), `rules` (a JSON
    object kept exactly as sent; the keys the previous implementation request validates are checked: `rules.product_id`, `trigger_product_id`, `gift_product_id` and `product_ids.*` must be catalogue products of the company,
    `vat_treatment`, `buy_qty` integer >= 2, `pay_qty` integer >= 1 and below `buy_qty`, `discount_percent` 0-100, `tiers.*.min_amount` and `discount_percent`), `valid_from`/`valid_to` (dates, the end needs the start),
    `is_stackable` (false) and `is_active` (true). The dates are written as midnight UTC like the special prices.
  - `POST /pricing/resolve` (`PriceResolutionEngine`, `PromotionEvaluator`, `DiscountCascade`, `PricingMath`): body `customer_id`, `currency` (required, 3 letters), `channel` (DEFAULT, B2B, RETAIL, ECOMMERCE), `date`
    (today) and `lines` (1 to 200, `product_id`, `quantity` > 0, `manual_discount_cascade`). The base price is the first of: a customer special price with a fixed price, the price list of the document (an internal
    entry point for the quote and order integration, not exposed by the endpoint), the price list of the customer, the active price lists of the channel (priority), the default price lists, the catalogue sale price;
    a price list without an item for the quantity band falls back to its parent list with the percentage adjustments; then the cascade of the item or special price, the manual cascade, the rounding of the list (the
    rounding of the first list of the channel when the price did not come from a list), the promotions on the whole cart and the margin of every line. Amounts are decimal strings with four decimals (two for
    percentages), truncated at every step like the BC Math of the previous implementation engine; every line has the rule `trace`.
  - Margin guardrail (`MarginGuardrail`): the most specific policy wins (product, price list, category, global); the margin is `(net - cost) / net`, the cost the cost recorded on the line, else the last purchase
    cost of the product (`cost_price`) or, with the `AVERAGE_COST` basis, the moving average cost of the stock item with the same SKU; below the minimum is BLOCKED (`block_on_violation`) or WARNING, within five points
    above it is a WARNING. `check` answers the worst verdict, the lowest margin, every line and `has_approval`. `approve` needs a document that is BLOCKED (else 422 on `document_id`) and an owner, an
    administrator, the role of the policy (`requires_approval_role`) or the permission `pricing.approve` (else 403); it stores the lowest margin and the threshold with the user and the time.
    `MarginGuardrail.AssertDocumentAllowedAsync` (a blocked document needs an approval whose margin it still meets) is implemented and tested.
  - Decisions: the previous implementation `module.access` middleware treats every non-GET method as a write, so `POST /pricing/resolve` needs the write access of the module;
    the products of the resolution are the catalogue products (`CatalogProduct`), so unlike the items and the special prices of T1-54 an unknown product is a 422 `lines.N.product_id`; `pay_qty` without a `buy_qty`
    is refused; the unique code is checked case-sensitively.
  - Not done: (the guardrail is wired into the sales quote accept, the sales order confirm and the CPQ issue since T1-56); the `ForeignCurrencyMarginGate` contract of the multi-currency pricing module (issue 455) does not exist; `sales/pricing/price` and the quote and order lines still do not use the
    resolution engine; the promotion `rules` JSON is not validated beyond the keys above.
  - Tests: unit (cascade and math, promotions, engine, guardrail, handlers, validators, entities) and HTTP integration tests were written but, by the rules of this migration, not run locally.

### Contract lifecycle management (T1-58, `contracts 1/6`)

`ClmClauseTemplatesController`, `ClmContractsController` and `ClmLinkedRecordsController` (module `contracts`, write access for the unsafe verbs) port the first 17 routes of
the contract lifecycle management: the clause library (`GET|POST /clm/clause-templates`, `PUT|DELETE /clm/clause-templates/{id}`; the global templates with no tenant are
read-only), the register (`GET|POST /clm/contracts`, `GET /clm/contracts/{id}`, `PUT /clm/contracts/{id}`, `GET /clm/contracts/cancellation-radar`), the versions
(`POST .../versions`), the e-signature workflow (`POST .../send-signature`, `.../signatures/primary`, `.../signatures/double-art-1341`), `POST .../termination-notice`,
`POST .../renew-index` and the linked records (`POST .../links`, `DELETE .../links/{linkId}`). The contract number is `CTR-YYYY-NNNN`; the notice deadline is the end date minus
the notice days (none for perpetual contracts) and feeds the 30/60/90-day radar buckets. New tables: `clm_clause_templates`, `clm_contract_agreements`,
`clm_contract_agreement_clauses`, `clm_contract_obligations`, `clm_contract_versions`, `clm_contract_linked_records`, `clm_contract_signatures`.
  - Gaps:
    - The five `clm/obligations` routes are done in T1-59 (see below).
    - The document management bridge is not ported: no DMS document is created (`dms_document_id` stays null) and the version snapshot is only a SHA-256 sealed JSON.
    - There is no e-signature provider: `signature_envelope_id` stays null and both signatures are recorded by the API caller.
    - The the previous implementation event bus, the escalation entity (`clm_contract_escalations`) and the deadline jobs are not ported. The renewal calls the indexation propagation directly, and it
      reprices the blanket supplier contracts only; linked subscriptions are read (ARR/MRR) but not repriced.
    - The contract number has no transaction lock, the unique index rejects a collision. The latest published index percentage reads `PriceIndexRate` (`swiss_ipc`, `istat_foi`).
    - `POST .../signatures/double-art-1341` exists in the legacy routes but not in the spec table; it is implemented here.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.

### Contract obligations and contract authoring (T1-59, `contracts 2/6`)

`ClmObligationsController`, `ContractAuthoringClausesController`, `ContractAuthoringCommentsController` and `ContractAuthoringRoundsController` (module `contracts`, write access for the unsafe verbs)
port 16 more routes of the contracts group, none of which existed before: the five obligation routes (`GET /clm/obligations/compliance`, `POST /clm/contracts/{id}/obligations`,
`PUT /clm/obligations/{obligationId}`, `POST .../complete`, `POST .../waive`) and, in spec order, the clause library of the contract authoring (`GET|POST /contract-authoring/clauses`,
`GET|PUT /contract-authoring/clauses/{id}`, `POST .../{id}/versions`, `POST .../{id}/status`, `POST .../{id}/fallbacks`, `DELETE .../{id}/fallbacks/{fallbackId}`), the review comment
resolution (`POST /contract-authoring/contract-comments/{id}/resolve`) and the negotiation rounds (`GET|POST /contract-authoring/contracts/{kind}/{id}/rounds`, kind `customer` or `supplier`).
New tables: `contract_clauses`, `contract_clause_versions`, `contract_clause_fallbacks`, `contract_document_versions`, `contract_comments`, `contract_negotiation_rounds`
(`clm_contract_obligations` came with T1-58).
  - Rules ported: an update of an obligation changes only the fields that are sent and filled (a null keeps the value); completing a closed or waived obligation is 422; completing an obligation
    with an iCal rule (`FREQ=DAILY|WEEKLY|MONTHLY|QUARTERLY|YEARLY`, `INTERVAL`, `UNTIL`; `COUNT` is read and ignored like in the legacy code) creates the next pending occurrence pointing back
    through `parent_obligation_id` unless the rule has ended; waiving never spawns. The compliance rate is completed / (total - waived) in percent (100 with no obligation); the counters follow
    `contract_id` and `owner_user_id`, the list follows every filter and is a grid page (`page`, `per_page`, `sort`, `grid_values`). A clause is created with version 1 in state draft with a
    code unique in the company; the wording changes only through new versions; approving needs a version, a retired clause is final and takes no versions; a fallback takes the next free rank or
    the rank sent (1 to 50) unless another fallback holds it. A contract has one open negotiation round at a time and the numbers grow by one. An unparsable rule is a 422 on `recurrence_rule`
    (the legacy code failed with a 500).
  - Gaps:
    - Customer contracts are the legacy `service_contracts` of the service management module, which is not ported: `IServiceContractLookup` defaults to `PendingServiceContractLookup`, so the
      rounds of kind `customer` answer 404 until that module registers a real lookup (supplier contracts work). The
      `contract-comments/{id}/resolve` route works on the rows T1-60 creates.
    - The overdue state of an obligation is only stored: the legacy deadline job that flips pending obligations to `Overdue`, notifies the owner and raises the events is not ported.
    - The fallback rank and the round and version numbers have no transaction lock (the legacy `TransactionLock`): the unique indexes on the version and round numbers reject a collision, the fallback rank is
      only checked.
    - The code of a clause is not checked for uniqueness on a change, like in the legacy request (only the create is).
    - T1-60 (below) took the versions, comments and signature reads.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.
- `quoting` part 1 (slice T1-56): 11 endpoints of the interactive quote (CPQ) module, none of which existed in this API; module `cpq_quotes` (read: GET; write: POST and PUT, the roles that may write modules)
  and `cpq_quotes_admin` for `approve-and-issue`. New tables `cpq_quotes`, `cpq_quote_sections`, `cpq_quote_lines`, `cpq_audit_events`, `cpq_signature_envelopes` and `cpq_comments` (EF model, `EnsureCreated`;
  no migration). Done: `GET|POST /cpq/quotes` (grid of revisions, newest first, 25 per page, filters `status`, `contact_id`, `sales_rep_id`, `expiring_before`, `root_quote_id`, `per_page` up to 100),
  `GET|PUT /cpq/quotes/{id}`, `POST /cpq/quotes/{id}/reorder`, `POST /cpq/quotes/{id}/issue`, `POST /cpq/quotes/{id}/approve-and-issue`, `GET /cpq/quotes/{id}/compare/{otherId}`,
  `POST /cpq/quotes/{id}/convert-to-order`, `POST /cpq/quotes/{id}/convert-to-invoice` and `GET /cpq/quotes/{id}/documents/{kind}` (`proposal` or `certificate`).
  - Numbers: `OFF-YYYY-NNNNN.RR` (prefix `Quoting:NumberPrefix`, year sequence of the revision-1 quotes, revision suffix). A revision is editable only in `draft` and `pending_approval`; anything else answers
    422 `quote_revision_immutable`. Lines are `product`, `service_fixed`, `service_time_and_material`, `text_note` or `subtotal`; selection modes `mandatory`, `optional`, `alternative_group`; tier prices are kept as JSON.
    Pricing follows the previous implementation bcmath (truncate at 8 decimals, round half away from zero; CHF cash rounding at 0.05).
  - Issue: refused without lines; a margin below the quote's own minimum parks the quote in `pending_approval` (audit event `approval_requested`, no link) unless `approve-and-issue` (manager module) is used; the
    pricing margin guardrail then judges the document type `cpq_quote` (422 `margin_override_required` until a manager approves it through `POST /pricing/margin-overrides/approve`); earlier open revisions of the
    same chain become `superseded`; the revision is frozen with its canonical snapshot and SHA-256, a public link (`Quoting:PortalUrl` plus a random token, only its hash is stored) and an optional 6-digit PIN
    (`use_pin`, hashed, returned once). Every step writes a hash-chained row in `cpq_audit_events` (`QuoteAuditTrail`, verifiable).
  - Conversion: the order (`SalesOrderRegistrar`) or the invoice (`InvoiceIssuer`, with `down_payment_percent` an advance-payment invoice per VAT rate) is built from the accepted selection of the frozen
    snapshot; repeating a conversion returns the same document, the other target is refused (422 `cpq_already_converted_to_*`), and a quote that is not accepted, without a customer record or without billable line is 422.
  - Margin guardrail wiring: `MarginGuardrail.AssertDocumentAllowedAsync` is now called by the accept handler of the sales quotes (`sales_quote`), by the confirm handler of the sales orders (`sales_order`) and by
    the CPQ issue (`cpq_quote`).
  - Not done: the price resolution engine is not used by the CPQ lines; the previous implementation `ForeignCurrencyMarginGate` currency semantics (the pricing guardrail ignores the
    currency); the `QuoteIssued` e-mail to the customer; the signed proposal PDF and the audit certificate are only served (`documents/{kind}`), they are produced by the public signing flow of T1-57 (done);
    revisions, the public proposal routes and the signature envelopes endpoints are T1-57 (done, see part 2).
  - Tests: unit (pricing calculator, snapshot, differ, billable lines, audit trail, handlers, validators, entities) and HTTP integration tests were written but, by the rules of this migration, not run locally.


### Contract signatures and document versions (T1-60, `contracts 3/6`)

`ContractAuthoringSignaturesController`, `ContractAuthoringVersionsController`, `ContractAuthoringDocumentVersionsController` and `ContractAuthoringNegotiationRoundsController` (module `contracts`,
write access for the unsafe verbs) port 12 more routes, none of which existed before: `GET /contract-authoring/signature-providers`,
`GET|POST /contract-authoring/contracts/{kind}/{id}/signature-requests`, `GET /contract-authoring/signature-requests/{id}`, `GET|POST /contract-authoring/contracts/{kind}/{id}/versions`,
`POST .../versions/from-template`, `GET .../versions/compare?from=&to=`, `GET /contract-authoring/document-versions/{id}`, `GET|POST /contract-authoring/document-versions/{id}/comments` and
`POST /contract-authoring/negotiation-rounds/{id}/close`. New tables: `contract_templates`, `contract_template_clauses`, `contract_signature_requests`, `contract_signers`,
`contract_signature_events`.
  - Rules ported: a version gets the next number of its contract, a SHA-256 of its text, the open negotiation round and the current user; compare answers a line diff (equal, added, removed) of
    two version numbers; a version from a template assembles the active clauses in position order (optional ones only when included, a fallback wording when a rank is chosen) and replaces
    the `{{variable}}` placeholders (a missing required variable is 422). A signature request needs 1 to the maximum number of signers with different e-mail addresses, in sequential or
    parallel order; the signing tokens are never part of an answer. Closing a round takes an outcome and a closed round cannot be closed again.
  - Gaps:
    - The template CRUD and preview and the signature actions (`send`, `sign`, `decline`, `cancel`) arrived in T1-61 (below).
    - Customer contracts still answer 404 (service management is not ported), the version and round numbers have no transaction lock (the unique indexes reject a collision).
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. The T1-58 clause template delete answers 200 with the usual envelope, and its test now expects 200 instead of 204.

- `quoting` part 2 (slice T1-57, the remaining 10 endpoints, so the module is complete). `POST /cpq/quotes/{id}/revisions` (module `cpq_quotes`, write; 201 with the new draft) and the nine anonymous routes of the
  customer portal under `/api/v1/public` (new `PublicProposalsController`, rate limited with the `quote-signature` policy): `GET proposals/{token}`, `POST proposals/{token}/verify-pin`,
  `PUT proposals/{token}/selections`, `POST proposals/{token}/signature`, `POST proposals/{token}/signature/complete`, `POST proposals/{token}/reject`, `POST proposals/{token}/comments`,
  `GET proposals/{token}/documents/{kind}` and `POST signature-webhooks`. No new tables.
  - Revisions: only a revision that is `sent`, `viewed`, `negotiating`, `rejected` or `expired` can be revised (422 `cpq_revision_not_allowed`), and only the latest of its chain (422 `cpq_revision_not_latest`);
    the draft takes number `OFF-YYYY-NNNNN.RR+1`, the header (without `valid_until`), the sections and the lines with their lineage (`origin_id`), recalculates its totals and writes the audit event
    `revision_created`. The source keeps its public link until the new revision is issued, which supersedes it (T1-56).
  - Portal gate: the token of the link is the credential (SHA-256 stored), the company comes from it. An unknown, closed, superseded or expired link answers 404 `cpq_proposal_link_invalid` without saying why;
    only an accepted or converted quote still opens, for its documents. The first opening of a `sent` proposal makes it `viewed` (audit `viewed`). The public view carries no cost and no margin.
  - PIN: a proposal with a PIN answers 403 `cpq_proposal_pin_required` until `verify-pin` exchanges the PIN for a session token, sent back in the
    `X-Proposal-Session` header (allowed by CORS). A wrong PIN is 422 on `pin`; 5 wrong PINs lock the proposal for 15 minutes (429 with `Retry-After`); sessions last 120 minutes
    (`Quoting:PinMaxAttempts`, `PinLockoutMinutes`, `PinSessionTtlMinutes`). Attempts and sessions live in `IMemoryCache` (one node), only the SHA-256 of a session is kept.
  - Choices: `selections` is a map line id to boolean; only optional lines and alternatives can change (422 `cpq_selection_locked`); the choices are normalised (every optional line a flag, one line per group
    of alternatives), the proposal becomes `negotiating` and the totals of the quote follow the choices (audit `option_toggled`); the response is the repriced public proposal.
  - Signature: `signature` needs `signer_name` and `consent` (accepted) and opens a `cpq_signature_envelopes` row at the signature level of the quote. `ses_otp` sends a 6-digit code (PBKDF2 hashed, 10 minutes,
    5 attempts, single use, `email` default or `sms`; the attempt is saved before the code is checked) through `IQuoteOtpSender`; `aes` and `qes` go through the trust service provider (`Quoting:Tsp:Provider`,
    `WebhookSecret`, `CeremonyUrl`): the answer carries `redirect_url` and `provider_reference` and `POST /public/signature-webhooks` completes the envelope (HMAC-SHA256 of the raw body in `X-Signature`,
    constant-time compare; 403 `cpq_signature_callback_rejected` otherwise; repeating a callback is safe). A wrong or expired code is 422 on `otp`.
  - Completion (`QuoteSignatureFinalizer`): writes the signed proposal and the certificate of completion (PDFs with the SHA-256 of the audit hash chain, `IQuoteDocumentStore`), signs the envelope, accepts the
    quote with the totals of the choices, stores the hashes (audit `signed`) and, when `auto_convert` is set and the quote has a customer record, converts it into the order or the invoice (a conversion that
    fails leaves the signature and the audit event `auto_convert_failed`). Completing an envelope already signed only answers the summary.
  - Not done: the signed proposal and the certificate are plain PDFs written with `SimplePdfWriter`; no e-mail gateway exists, so the one-time code
    by e-mail is not delivered (`LoggingQuoteOtpSender` logs the fact, never the code; SMS goes through `ISmsSender`) and the `QuoteViewed`, `QuoteRejected`, `QuoteSignedAndAccepted` and `QuoteOptionsUpdated`
    notifications to the sales rep are not sent; no job expires the open quotes past `valid_until`; the second accept of two concurrent completions relies on the optimistic save, not on a row lock;
    the qualified provider is a port with the HMAC callback only (no vendor adapter); PIN attempts and sessions are not shared between nodes.
  - Tests: unit (gate, view builder, handlers, providers, finalizer, validators, entities) and HTTP integration tests (including the portal, the PIN lock and the callback) were written but, by the rules of this migration, not run locally.


### Contract signature actions and templates (T1-61, `contracts 4/6`)

`ContractAuthoringSignaturesController` and the new `ContractAuthoringTemplatesController` (module `contracts`, write access for the unsafe verbs) port 10 more routes, none of which
existed before: `POST /contract-authoring/signature-requests/{id}/send`, `.../sign`, `.../decline`, `.../cancel`, `GET|POST /contract-authoring/templates`,
`GET|PUT|DELETE /contract-authoring/templates/{id}` and `POST /contract-authoring/templates/{id}/preview`. No new tables: the entities of T1-60 now change through domain methods.
  - Rules ported: only a draft is sent; the built-in provider issues one random 48-character token per signer, the answer carries `request` and `signing_tokens` (by signer id, shown once) and only
    the SHA-256 of a token is stored. A signer signs or declines with the token; a sequential request needs the signers before to sign first, the last signature completes the request and a refusal
    ends it declined. A draft or sent request can be cancelled. A sent request past its `expires_on` is stored as `expired` (with an audit event) when someone tries to sign or decline, and the
    action is refused; sign and decline are therefore not transactional. Every step writes an audit event (`sent`, `signed`, `completed`, `declined`, `cancelled`, `expired`) with the caller's IP on a signature.
  - Templates: `variables` (key `[A-Za-z0-9_.-]`, label, required, default) and ordered `clauses` (`clause_id`, `is_optional`); a PUT changes only the fields it sends and replaces the clause list when
    `clauses` is sent; an active template only holds approved clauses (checked against the clauses sent, or the ones already placed when only the state changes: a small tightening of the legacy check);
    delete is soft; preview assembles an active template with the given variables, optional clauses and fallback ranks and stores nothing. The list is a grid with the `status` and `contract_kind` filters.
  - Gaps:
    - Only the built-in `internal` provider exists; there is no scheduled job that expires overdue requests (`ExpireSignatureRequestsJob`), expiry is
      applied when a signer acts. The public token routes arrived in T1-62 (below). Signer and request changes have no transaction lock.
    - Customer contracts still answer 404 (service management is not ported).
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally.

### Public contract signing and the contract register obligations (T1-62, `contracts 5/6`)

`PublicContractSigningController`, `ContractRegisterObligationsController` and `ContractRegisterAlertsController` (module `contracts`, write access for the unsafe verbs; the public routes are anonymous)
port 12 more routes, none of which existed before: `GET /public/contract-signing/{token}`, `POST .../{token}/sign`, `POST .../{token}/decline`, `GET /contract-register/obligations`,
`PUT|DELETE /contract-register/obligations/{obligationId}`, `POST .../obligations/{obligationId}/complete`, `POST .../obligations/{obligationId}/waive`,
`GET|POST /contract-register/{kind}/{id}/obligations`, `GET /contract-register/alerts` and `POST /contract-register/alerts/{id}/acknowledge`. New tables: `contract_obligations` and `contract_alerts`.
  - Public signing: there is no session, the secret token of the link is the credential. `ContractSigningGate` looks the SHA-256 of the (trimmed) token up across companies with
    `ICrossTenantReader`, sets the company of the request from it and answers the same 404 (`contract_authoring_signing_link_invalid`) for every failure. The page shows the text, the signers (name,
    position, state; never the e-mail), `can_sign` and `waiting_for_previous`; a sent request past its day shows as `expired`. `sign` and `decline` run the same handlers as the authenticated actions
    (so the order, expiry, audit trail and "stored as expired" rules are shared) and answer the page again; the decline reason is required (500 characters). The routes share the per-address
    `quote-signature` rate limit.
  - Register obligations: an obligation or milestone has a due day, an owner (checked to be a member of the company), a responsible party (`own` or `counterparty`), an optional amount with a
    currency (they go together, two decimals) and a reminder window (7 days by default). Only an open item can be changed (a new due day or window arms the reminder again) or deleted (soft
    delete); complete and waive close it once with an optional note, and a closed item stays on record. These conflicts answer 409. A terminated or closed contract takes no new items. The list is a
    grid, soonest due first, with the legacy filters (`contract_kind`, `contract_id`, `type`, `status`, `owner_user_id`, `due_within_days`, `overdue`, a wrong value is 422; `due_within_days=0`
    keeps everything, like the legacy "when"); `is_overdue` is derived from the calendar of the company.
  - Register alerts: the list shows the open alerts by default (`status=acknowledged` for the others), labelled with the number and title of a supplier contract; acknowledging twice keeps it acknowledged.
  - Gaps:
    - Customer contracts (service management is not ported) answer 404 on every `{kind}/{id}` route, and their alerts carry no number or title. The `contract_number` and `contract_title` of an alert are
      labels, not grid columns: they cannot be sorted or filtered.
    - Nothing creates alerts or raises the obligation reminders yet; `reminded_at` is only reset. Completing is
      not under a row lock.
    - The rest of `contract-register` (`GET|POST /contract-register`, `GET /contract-register/{kind}/{id}` and its `documents`, `history`, `notice`, `parties`, `renew`, `terms` and `transition`
      routes) arrived in T1-63 (below).
  - Fix found by the runtime check: `FatturaFacile.Application.ContractAuthoring` was missing from `ApplicationLayerRegistration.RegisteredNamespaces`, so no handler or validator of the contract
    authoring (T1-58 to T1-61) was registered; it is listed now, with `ContractRegister`.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. A throwaway host check (SQLite `EnsureCreated`, resolving every contract request handler,
    OpenAPI generation) was run for the whole contract authoring module and removed.
- T1-46 goods receiving 1/2 (`/goods-receipts`: draft create, list, show, lookups, delivery tolerance and quality control settings): the mandatory quality plans of the previous implementation are not ported, so `ncr_*` and inspection fields stay null and a line is only flagged for inspection by the item, category or supplier QC rule; the abilities of a receipt ignore the purchase order "receive" rule; posting, the stock movement, the voucher and the tolerance approval are in T1-47 (a receipt stays draft or pending tolerance approval until then); the number comes from the `GRN-` document series; writing the tolerance and QC settings needs a buyer role (a procurement writer such as the accountant can read them only); the stock item of an order line is resolved by the SKU of its supplier catalogue entry and only an exact single match counts.
  - Tests: unit (entities, tolerance evaluator, errors) and HTTP integration tests (receipts, lookups, settings) were written but, by the rules of this migration, not run locally.

### Contract register: contracts, parties and documents (T1-63, `contracts 6/6`)

`ContractRegisterContractsController`, `ContractRegisterPartiesController` and `ContractRegisterDocumentsController` (module `contracts`, write access for the unsafe verbs) port the last 14 routes
of the module, none of which existed before: `GET|POST /contract-register`, `GET /contract-register/{kind}/{id}`, `PUT .../{kind}/{id}/terms`, `POST .../renew`, `POST .../notice`,
`POST .../transition`, `GET .../history`, `GET|POST .../parties`, `DELETE .../parties/{partyId}`, `GET|POST .../documents` and `DELETE .../documents/{documentId}`. The contracts module is complete.
New tables: `contract_status_changes`, `contract_renewals` and `contract_parties`; `SupplierContract` now writes its renewal terms (`auto_renew`, `notice_period_days`, `renewal_term_months`,
`alert_days_before`, `notice_deadline`, `notice_given_at`), and accepts the lifecycle statuses `review` and `renewal` (the contract CRUD still offers its own six).
  - The register: only supplier contracts exist (a framework agreement; creating one stores the type `framework`). The list is a grid, soonest end date first, with the legacy filters `kind`,
    `status` (as stored), `search` (number or title, case-insensitive) and `expiring_within_days` (0 or not a number keeps everything). Creating validates the supplier, a number unique in the
    company, an end date (required, not before the start), the value (0 to 2 decimals), the currency (3 characters, not kept for a supplier contract) and the terms; the status defaults to
    `active` and the notice deadline is the end date minus the notice period. `PUT terms` changes what is sent (a `null` clears the notice period and the renewal term) and moves the deadline.
  - Renewal: extends by the renewal term (month overflow clamps to the end of the month) or to `new_end_date`, records a `contract_renewals` row and clears the notice given. A draft, review or
    terminated contract, a missing term and a date that is not later than the current end answer 409. A contract in renewal or expired is put back to `active` with a history entry.
  - Notice: stores the day (never in the future, 422) or now; `notice_given_late` compares it with the deadline.
  - Lifecycle: `draft -> review|active`, `review -> draft|active`, `active -> renewal|expired|terminated`, `renewal -> active|expired|terminated`, `expired -> renewal|active`, terminated is final.
    Illegal moves, a contract locked by a workflow, a status outside the lifecycle (`closed`, `suspended`) and activating after the end date answer 409. Terminating needs a reason (422) and is
    reserved to owners, administrators, accountants and the procurement manager (403). Every change is in the history, newest first.
  - Parties: a contact, supplier or user of the company (checked, 422) or an external person (name required, no identifier) with a role; the same role twice is 409. The list resolves the name
    from the record the party points at.
  - Gaps:
    - Customer contracts (service management is not ported) answer 404 on every `{kind}/{id}` route and on `POST /contract-register` (`contract_register_customer_pending`); the list holds
      supplier contracts only.
    - Documents: the document management module is not ported, so `IContractDocumentLibrary` is registered as `PendingContractDocumentLibrary`: the list is empty, attaching answers 422 and
      detaching 404. Replace the registration when the library exists (the contract then lists, links and unlinks documents).
    - The renewal and the transition are not under a row lock; `contract_value` is a number.
    - No job expires contracts, raises alerts or renews them automatically.
  - Tests: unit and HTTP integration tests were written but, by the rules of this migration, not run locally. A throwaway host check (SQLite `EnsureCreated`, resolving every new handler and
    validator, OpenAPI generation) was run and removed.
- T1-47 goods receiving 2/2 (`/goods-receipts/{id}`: update, delete, `post`, `cancel`, `approve-tolerance`, `reject-tolerance`, `lines/{lineId}/quality-resolution`, `lines/{lineId}/ncr`, `voucher`, `voucher-pdf`): posting re-evaluates the tolerance on the live order balance and holds an out-of-tolerance delivery (`pending_tolerance_approval`) for a buyer other than the receiver; otherwise it books one procurement receipt for the free stock and one for the goods in quarantine (the existing procurement receipt processor, with the GR/IR accrual) and moves the goods on the stock ledger as `GOODS_RECEIPT_IN` into the line bin (else the first bin of the receiving zone, else the first non-quarantine bin; quarantine goods go to the first bin of a quarantine zone, else the line bin; a warehouse without any bin answers 422 `no_receiving_location`), creating the lots and serial numbers; the quality resolution inspects the procurement receipt lines and moves the released quantity out of quarantine (`QUALITY_RELEASE_OUT`/`QUALITY_RELEASE_IN`, a downgrade to the chosen bin of the warehouse; a rejection moves nothing); the actions that the previous implementation refuses with a policy answer 403 (update and delete of a non-draft, cancel of a posted receipt, tolerance decisions by the receiver or a non-buyer or on a receipt that is not held, quality resolution outside the inspection, voucher of an unposted receipt), the order creator cannot post (the procurement "receive" rule); the quality module (Mod 066) is not ported, so the Non-Conformity Report is stored on the line (`ncr_*` columns, number from the `NCR-` series) and does not reach a supplier rating, and the incoming inspection is the procurement receipt inspection (no `qi_inspections` link, `quality_inspection_*` stay null); the voucher PDF is a plain text document (SimplePdfWriter, Helvetica) with the labels of the `goods_receiving.voucher` dictionary; the stock cost of a movement is the order line price per base unit times the order exchange rate (no valuation layers, period guards or audit entry); the tracking entries of a free line keep their own storage locations only in the stock ledger (the receipt tracking rows are not rewritten with the bin that was used).
  - Tests: unit (entities, helpers, validators, voucher renderer) and HTTP integration tests (posting, quarantine and resolution, NCR, update, delete, cancel, tolerance flow, voucher) were written but, by the rules of this migration, not run locally. A throwaway host check (SQLite `EnsureCreated`, dependency injection resolution, OpenAPI generation) was run and removed.

### Subscription billing: plans, dunning policy, indices and contracts (T1-64, `subscription-billing 1/3`)

`SubscriptionPlansController`, `SubscriptionDunningController`, `SubscriptionIndexationController` and `SubscriptionContractsController` (module `subscriptions`, write access for the unsafe verbs)
port the first 12 routes of the module, none of which existed before: `GET|POST /subscriptions/plans`, `GET|PUT /subscriptions/plans/{id}`, `GET|PUT /subscriptions/dunning-policy`,
`GET|POST /subscriptions/indexation/indices`, `GET|POST /sub/contracts`, `GET /sub/contracts/{id}` and `POST /sub/contracts/{id}/activate`. New tables: `sub_plans`, `sub_pricing_tiers`,
`sub_plan_features`, `sub_dunning_policies`, `sub_inflation_indices`, `sub_subscriptions`, `sub_subscription_items`, `sub_subscription_versions`; new document series `subscription` (`SUB-`).
  - Plans: a price model (flat fee, per unit, per seat stored as per unit, tiered, volume, metered, hybrid) with its interval (monthly, quarterly, semiannual, annual, 1 to 12 of them), alignment,
    currency, setup fee, base price, VAT rate, trial, commitment cycles, renewal increase and ledger accounts. Tiers are sorted and numbered on creation; a tiered or volume plan needs a ladder that
    starts at 0 without gaps or overlaps and only its last tier is open-ended; feature codes are distinct per plan. The plan code is unique in the company. `PUT` changes the name, description,
    availability, VAT rate, trial, renewal increase and the two accounts only (a field that is not sent stays, a `null` clears the nullable ones); prices and tiers never change. The list is a grid
    ordered by name with the `interval` and `is_active` filters and always carries the tiers and the features.
  - Dunning policy: the default policy of the company (the built-in 3, 10, 25 and 45 days with 3 retries every 3 days, without an `id`, until one is saved); saving needs soft reminder < formal notice <
    suspension < termination (limits 365, 365, 730, 1095) and changes the same row every time.
  - Indices: one value per index (`istat_foi`, `lik`) and month; recording a month again replaces it; the list is the latest 240 months, newest first.
  - Subscriptions: created from an available plan for a customer of the company. The trial is `trial_days` or the trial of the plan (the subscription starts `trialing`, counts no revenue and bills from the
    day after the trial), the first period follows the anniversary or calendar alignment, the committed term ends `contract_term_months` after the start, the indexation (type, ratio, cap, base month)
    schedules the next adjustment one year after the start. The plan line prices the plan for the quantity (seats); added lines are add-ons, retainers, leases, charges or usage meters (a meter is worth 0).
    MRR is the monthly share of the recurring amounts (rounded to cents), ARR is MRR times 12, and version 1 (`initial`) records the snapshot. `activate` takes a `pending` or `draft` subscription to
    `trialing` (while the trial runs) or `active`, recomputes MRR and appends an `activation` version; any other status answers 422. The list is a grid, newest first, with `search` (number, name, plan
    name, customer name), `status` and `customer_id`; it carries the plan without tiers and no lines; `show` carries the plan with its tiers and features, the lines and the versions.
  - Gaps: `product_id` (plans) and `metric_id` (lines) are refused until the products and usage metrics are ported; the metered features of a plan do not create usage lines; the document timeline records
    `created` and `activated`, but no domain event, outbox message or audit ledger entry is written; activation is not under a row lock; the customer must be a contact of the company, whatever its type.
    The remaining 29 routes of the module (T1-65 starts at `POST /sub/contracts/{id}/bill`, then pause, suspend, reactivate, cancel, upgrade, downgrade, quantity, proration preview, invoices,
    collection failures, dunning of one contract, the indexation of one contract and the usage, billing run, revenue, metrics and forecast routes, and the public portal) are not ported.
  - Tests: unit (billing calendar, pricing calculator, entities, presenters) and HTTP integration tests (plans, dunning, indices, contracts) were written but, by the rules of this migration, not run
    locally. A throwaway host check (SQLite `EnsureCreated`, a login and a call to each of the 12 routes, OpenAPI generation) was run and removed.
- T1-48 returns 1/4 (`/returns`: `settings`, `reason-codes`, `reverse-logistics/config` and the `warranties` registry with `validity` and `void`): the first read of the settings (or of the reason codes, the configuration or a reason code write) creates the company row with the previous implementation defaults (return window 30 days, warranty window 730, restocking fee 10 %, advance replacement SLA 15 days, B/C devaluation 20 % and 35 %) and the 11 default reason codes once, tracked by a new `reason_codes_seeded` flag so deleting every code never re-creates them; only `return_window_days` can be changed and the other rules are read-only until a later slice; a deleted reason code is soft-deleted, so its code can be registered again and a code is never in use yet, because `IReasonCodeUsage` has no implementation until the customer returns, RMAs and supplier returns arrive (T1-49 to T1-51): until then `DELETE /reason-codes/{id}` always answers `deleted: true`; the product must be a live product of the company and the invoice of a warranty is only checked to be an invoice of the same customer; `GET /warranties` accepts the previous implementation filters (`status`, `product_id`, `contact_id`, `search`, `expiring`, `expired`) on top of the grid parameters (`page`, `per_page`, `sort_by`, `sort_dir`, `filter[...]`); the labels of the reasons, grades and tax rules of the configuration come from the new `returns_rl.*` translations (a custom reason keeps its stored label); the events of the module are not written to the audit ledger (`returns.warranty_registered` and the like) and the policy ability `approve` of the previous implementation (owners, administrators and `returns.approve`) is not needed yet: it arrives with the customer return approval in T1-49.
- T1-49 returns 2/4 (`/returns`: `summary`, `customer-returns` list, create, show, `approve`, `receive` and `label`, `eligibility-check`, `credit-note-check` and `credit-notes`; 10 routes, new tables `returns_customer_returns` and `returns_customer_return_lines`, numbers `CRMA-yyyy-0001` per company and year): `CustomerReturnReasonUsage` implements `IReasonCodeUsage`, so a reason code used by a return or one of its lines is deactivated instead of deleted, and a deactivated code is refused on a new return (422 `reason_code`); the eligibility follows the previous implementation (windows from the settings, defects judged by the stored reason or the default defect codes, no restocking fee for defects, wrong item and wrong shipment, fee percent from the body or the settings, `override_window` only for owners, administrators and members granted `returns.approve` or `returns.*`; approval and credit notes need the same right and answer 403 otherwise), with these differences: a line naming an invoice or delivery note line that is not of the source document is refused (`lines.n.invoice_item_id`), a line without a product of the company is refused, the warehouse and the sales order of the body must exist, a line of `receive` that is not of the return is refused, the barcode check is the first six hex characters of SHA-256 so existing the previous implementation barcodes are not reproduced, and the events are written as document events (`customer_return_requested`, `_approved`, `_received`, `_credit_note_issued`) instead of the audit ledger; `receive` records the quantities and the warehouse (the primary warehouse when none is named) but books no stock movement; the grading inspection, disposition and `inspected`/`closed`/`rejected` workflow arrive with T1-50 and T1-51 (their columns exist but are not written); `credit-notes` issues the credit note through `CorrectiveNoteIssuer` (so the original invoice must be posted and the credit cannot exceed the invoice), in nature N2.2 without VAT when the fiscal check finds a commercial return more than a year after the invoice (Art. 26 DPR 633/72) or when `apply_n2_2` is true, the restocking fee reduces the totals of the check but is not a line of the credit note, the returned `document_type` is `TD04` for an Italian invoice (the credit note itself keeps no document type, as the sales credit notes of the migration), and the Swiss notice (Art. 41 LIVA) is only a warning; `summary` is computed over the customer returns: `rma_count` and `open_rma_count` are customer returns, `refund_value` sums the net refundable amount of the resolved and closed ones, and `open_warranty_claims`, `open_supplier_returns` and `supplier_credit_expected` stay 0 until T1-50 and T1-51 add the claims and the supplier returns. Tests (unit and HTTP) were written but, by the rules of this migration, not run locally.
  - Tests: unit (entities, errors, validity calculator, validators, delete and configuration handlers) and HTTP integration tests (settings, reason codes, configuration, warranties, access, tenant isolation) were written but, by the rules of this migration, not run locally. A throwaway host check (SQLite `EnsureCreated`, dependency injection resolution, OpenAPI generation with the 13 operations, and a smoke run of the endpoints with the development administrator) was run and removed.
  - Observation outside this slice: several earlier handlers (for example `ListGoodsReceiptsQueryHandler`, `PurchaseOrderFinder`) search with `ToLowerInvariant().Contains(...)`, which EF Core could not translate to SQL on SQLite when tried with the warranty search (the new code uses `ToLower()` like `ReconciliationLinePager`); they were not touched here.
- T1-50 returns 3/4 (`/returns`: `rmas` list, create, show, update, `approve`, `reject`, `receive`, `inspect`, `resolve` and `close`, and `sources`; 11 routes, new tables `returns_rmas` and `returns_rma_lines`, numbers `RMA-yyyy-0001` per company and year): a request names the customer, an invoice or a sales order (or both) and lines that each name a line of that document; a line cannot exceed what the source line sold less what other returns took back (the quantity requested while a return is requested or approved, the quantity received afterwards, plus the active sales returns of the sales module on the same invoice line), a request after the return window of the settings needs an approver who sends `override_window` (422 `requested_on` or `override_window`), and the lines are priced at the net unit price of the source line; `PUT` works only while the return is requested and replaces the lines when they are sent; `approve`, `reject` and `resolve` need the same right as the customer return approval (owners, administrators, `returns.approve` or `returns.*`; 403 otherwise); the moves follow the previous implementation transitions and every other status change answers 422 `return_status_transition`; `receive` takes the warehouse of the body, of the return or the primary one (422 `warehouse_id` when the company has none), receives the lines left out of the body in full and needs at least one line received; `inspect` needs a disposition for every received line (restock, scrap, refurbish, return_to_supplier), checks the quantity inspected against the quantity received and, for restock and return to supplier, books the goods into a bin of the warehouse through the stock ledger (`StockLedgerPoster`, with the receiving bin, else the first bin that is not a quarantine, transit or scrap_expired zone); a product that does not track the inventory or has no stock item moves nothing (`stock_movement_id` stays null), a warehouse without a bin answers 422 `return_stock_no_bin`, and lot or serial tracked items are posted without a lot; `resolve` defaults the refund to the inspected quantity at the sale price, a credit note needs its reference (422), a replacement issues the inspected quantity from the warehouse through the stock ledger (422 `insufficient_stock` when it is not there), and the credit note itself is not issued, only its reference is stored; `GET /sources` lists the latest 50 invoices (not credit notes or proformas) and the latest 50 confirmed sales orders (not draft or cancelled) of the customer with the quantity sold, returned and available per line and whether the window is open; `summary` now adds the RMAs to the customer returns (`rma_count` counts every RMA of the period and the non-rejected customer returns, `open_rma_count`, `refund_value`, the reasons, the products, the ageing and `by_status` combine both). Gaps: a return to supplier only checks and stores the supplier, the supplier return is not drafted (T1-51); `resolve` does not move the accepted warranty claims to resolved (T1-51 adds the claims); the events are written as document events (`rma_requested`, `_approved`, `_rejected`, `_received`, `_inspected`, `_resolved`, `_closed`) instead of the audit ledger; the quantities returned are not locked against concurrent requests; the stock note is English only. Tests (unit and HTTP) were written but, by the rules of this migration, not run locally; a throwaway host (SQLite `EnsureCreated`, OpenAPI with the 11 operations, the list, sources and summary routes with the development administrator, and the other handlers resolved through their 404 and 422 answers) was run and removed.
- T1-51 returns 4/4 (`/returns`: `claims` list, create, show, `accept`, `reject` and `resolve`, and `supplier-returns` list, create, show, update, `ship`, `credit`, `close` and `cancel`; 14 routes, new tables `returns_warranty_claims`, `returns_supplier_returns` and `returns_supplier_return_lines`, numbers `CLM-yyyy-0001` and `RTV-yyyy-0001` per company and year): `SupplierReturnReasonUsage` implements `IReasonCodeUsage`, so a reason code used by a return to a supplier is deactivated instead of deleted; a claim freezes the validity of its warranty on its claim day (`is_valid` and `validity_note`), `accept` and `reject` need an approver (owner, administrator or `returns.approve` / `returns.*`, 403 otherwise), a claim outside the warranty is accepted only with `override_validity`, and `resolve` of a return authorisation moves its accepted claims to resolved; the inspection of a return authorisation now drafts one supplier return per supplier named on its `return_to_supplier` lines (warehouse of the line or of the return, `rma_id` and `rma_line_id` kept, the unit cost defaults to the product cost); a supplier return changes its supplier, warehouse, credit and lines only while it is a draft (422 `status`), a line tied to a goods receipt line cannot exceed what that receipt brought in less what other uncancelled returns took back (422 `lines.n.quantity`), `ship` takes the goods out of the warehouse with one stock movement per line (a product without stock tracking books none; the primary warehouse is used when none is named; insufficient stock is 422 `lines`), `credit` records the credit received and `close` is allowed from shipped or credited, `cancel` only from draft; `GET /summary` now fills `open_warranty_claims`, `open_supplier_returns` and `supplier_credit_expected`; known gaps: the 9 advance replacement, grading inspection and refurbished item routes are migrated by T1-51b, `resolve` of a claim and `credit`, `close` and `cancel` of a supplier return are open to every member with write access, `reject` and the credit note need an approver), the supplier return does not post a credit note document to the purchase ledger (the credit is only recorded), the claim does not create the return authorisation itself, and the tests are written but not run.
- T1-51b returns 5/5 (`/returns`: `advance-replacements` list, create, `receive-defective`, `bill-overdue` and `scan-overdue`, `grading-inspections` list and create, `refurbished-items` list and `complete-work-order`; 9 routes, the module is complete with 57 routes, new tables `returns_advance_replacements`, `returns_grading_inspections` and `returns_refurbished_items`, numbers `XSHP-yyyy-0001` and `GRD-yyyy-0001` per company and year): creating an advance replacement ships the unit through the stock ledger (warehouse named or the primary one, a product without stock tracking or without a stock item books none, insufficient stock is 422 `lines`), defaults to a new unit, quantity 1, shipped today, the SLA of the returns settings (15 days) and a penalty of quantity times the sale price of the replacement product, `return_due_on` is the shipment day plus the SLA, a refurbished item shipped is no longer available, and `customer_return_id`, `rma_id` and `original_invoice_id` are stored without being checked like in the previous implementation; `receive-defective` only works on a pending replacement and moves a requested or approved customer return to received (its warehouse is not changed); `bill-overdue` needs an approver (owner, administrator or `returns.approve` / `returns.*`, 403 otherwise, checked after the 404), is refused before the due date unless `force` is true (422 `return_due_on`) and issues a standard invoice to the customer through the invoicing engine (one line for the replacement product at the penalty divided by the quantity, or the sale price when the penalty is zero, VAT rate of the product or 22, due in 15 days, currency of the replacement, so a currency without exchange rate is refused); `scan-overdue` invoices every pending replacement past its due date one by one and answers `billed_count`, and a failing invoice rolls the whole scan back, the scheduled the previous implementation command that runs the scan every day is not ported; a grading inspection needs at least one photo, validates `work_order_status` against the three work order statuses, takes the devaluation only for grades B and C (settings 20 and 35 percent, or `devaluation_percent`), sends grade A or `restock_primary` to the primary stock, grades B and C or `convert_b_stock` to the B-stock, `return_to_supplier` to a draft supplier return (reason `defective`, notes the inspection number) after receiving the unit into the warehouse, and scrap moves nothing; the B-stock conversion creates (or re-costs) the product "SKU-BSTOCK-B" or "SKU-BSTOCK-C", a refurbished item with a random 6 character suffix on that SKU, its cost (devalued cost plus `refurbishment_cost`) and a stock item copied from the original one in the outlet warehouse (the `outlet_warehouse_id` of the settings, else the warehouse with code OUTLET, else the primary one), but books no stock when the original product has no stock item; the line and the status of the customer return follow (`inspected`); `complete-work-order` defaults to the status completed and to available when the body omits them, recomputes the unit cost from the devalued cost and the reconditioning cost, and keeps the steps, price and notes that are not sent; known gaps: the `checklist` and the work order steps are stored as free JSON text, the work order is not a real manufacturing order, the reconditioning cost does not move any stock valuation, and the tests are written but not run.
- T1-52 rma-engine 1/2 (`/rma-engine`: `summary`, `sources`, `carriers`, `scan/{barcode}`, `policies` list and upsert, `rmas` list, create and show, `approve` and `label` book and print; 12 routes, new tables `rma_engine_authorizations`, `rma_engine_authorization_lines`, `rma_engine_policies`, `rma_engine_status_history` and `rma_engine_linked_documents`, numbers `RMA-yyyy-00001`): the engine is a separate aggregate from the returns of T1-50 (own tables, module code `rma_engine`) and `RmaReturnedQuantities` counts both, a POS receipt is not a source (no POS sale in .NET), the prepaid label comes from a local gateway (random tracking number, Code128 SVG) and not from a carrier API, `receive-inspect`, settlement preview and settle, photos and the return-rates analytics (6 routes) are left to T1-53, and the tests are written but not run.
- T1-53 rma-engine 2/2 (`receive-inspect`, settlement `preview` and `settle`, `photos` and `analytics/return-rates`; the module is complete with 18 routes, new table `rma_engine_inspection_logs`): a POS receipt is not a source and a POS return receipt is never issued (no POS sale in .NET), so the loyalty points clawback is always 0; the store credit and the bank refund are recorded as the linked documents `gift_card_transaction` and `refund_payment` (amount, IBAN, format, status) and move no money, because .NET has no gift card ledger and no pain.001 batch to feed; the replacement is a zero-price draft sales order; `issue_credit_note_now=false` leaves the refund pending (`credit_note_pending` in the summary) instead of drafting a credit note, and a draft original invoice cannot be credited; the quarantine, scrap and supplier bays are the `quarantine` and `scrap_expired` zones of the warehouse of the return (the primary one when none is given) and not the previous implementation warehouses `RMA-QUAR` and `RMA-SCRAP`, falling back to the default bin when the zone has none; the commission reversal is the credit note re-sync of the invoice, not a dedicated reversal entry; photos are checked by content type only; the analytics count the units sold from invoices alone (no POS sales); the tests are written but not run.

### Subscription billing: contract life, collections and indexation (T1-65, `subscription-billing 2/3`)

`SubscriptionContractLifecycleController` and `SubscriptionContractTermsController` (module `subscriptions`, write access for the unsafe verbs) port 15 more routes under
`/sub/contracts/{id}`, none of which existed before: `POST bill`, `pause`, `suspend`, `reactivate`, `cancel`, `upgrade`, `downgrade`, `quantity`, `GET proration-preview`, `GET invoices`,
`POST collection-failures`, `GET dunning`, `PUT indexation`, `GET indexation/preview` and `POST indexation/apply`. New tables: `sub_invoice_schedules`, `sub_dunning_records`,
`sub_indexation_adjustments`; `sub_subscriptions` gains the pause reason, the cancellation, last billing and last indexation moments.
  - Billing: every period due today (at most 12 per call, a trial that ended converts first, a pause that ended resumes, a term that ended renews or expires) is claimed by an invoice schedule,
    invoiced by the sales invoice engine (payment method mapped to the FatturaPA code, due after the payment terms, setup fee on the first billing, pro rata when the period is cut by a cancellation)
    and the period advances; a period already invoiced or processing is never billed twice. Billing again returns an empty list. A failure of the invoice engine is kept on a `failed` schedule,
    stops the billing and comes back in `meta.error`; the next call retries. A period with nothing to invoice is `skipped`.
  - Pause and suspension both set the status `paused` (suspend has the reason "Administrative suspension" and no resume day), recurring revenue goes to 0; `reactivate` skips the periods that ended during the pause.
  - Cancel: `end_of_term` schedules the cancellation (after one more term when the notice period of an automatically renewing term has passed); `immediate` credits the unused days of the billed period
    with a credit note on its invoice (unless `refund` is false; a draft invoice leaves the amount as `unapplied_credit` in the version snapshot) and closes the subscription, or schedules the closing when dated in the future.
  - Upgrade, downgrade and quantity: allowed in `active`, `trialing`, `past_due` and `paused`, same currency and interval, an upgrade to a cheaper plan answers 422 (use a downgrade) and vice versa. The change is prorated
    against the billed period that contains the effective day: a proration invoice for a charge, a credit note for a refund (capped to the net of the invoice), both with their own schedule row; `proration-preview` returns the figures only.
  - Collection failures: only issued, unpaid invoices of the subscription; the case retries every `retry_interval_days` up to `max_collection_retries`, then goes to level 2 (formal notice); the subscription becomes `past_due`.
  - Indexation: clause, preview and application, never below 0, capped; the price factor of every recurring line is multiplied; one adjustment per subscription, day and index, a
    repeated apply returns the first one; MRR recomputed).
  - Gaps: the usage lines (metered items, usage aggregations) are not billed; no revenue recognition schedule or release is written for invoices and credit notes (T1-66 ports the recognition); the invoice lines do not credit the
    deferred revenue account of the plan; no domain event, outbox message or audit ledger entry is written; no row lock; a failed billing may leave the numbers consumed by the invoice engine; the dunning reminders (mail, levels 1, 3 and 4,
    suspension and cancellation for non-payment, retries announced, paid cases resolved) belong to `POST /subscriptions/dunning/run` (T1-66); the indexation notice is not mailed (`notified_at` stays null); the renewal notices and
    renewal opportunities are not produced.
  - Tests: unit (entities, calendar, indexation percentages, pricing simulation) and HTTP integration tests (billing, pause, cancel, plan and quantity changes, dunning, indexation, access) were written but not run
    locally. A throwaway host check (SQLite `EnsureCreated` of the new tables, OpenAPI generation listing the 15 routes, an anonymous call answering 401) was run and removed; the routes were not called with a login, so handler DI resolution and the billing paths are only covered by the tests, which were written but not run.

### Subscription billing: usage, billing runs, dunning, indexation, metrics, revenue recognition and portal (T1-66, `subscription-billing 3/3`)

Seven controllers (module `subscriptions`, write access for the unsafe verbs) port the last 14 routes of the module, none of which existed before: `GET|POST /subscriptions/usage`,
`GET|POST /subscriptions/billing-runs`, `GET /subscriptions/billing-runs/{id}`, `POST /subscriptions/dunning/run`, `GET /subscriptions/indexation/adjustments`,
`POST /subscriptions/indexation/process`, `GET /subscriptions/metrics`, `GET /subscriptions/forecast`, `GET /subscriptions/revenue-contracts`, `GET /subscriptions/revenue-contracts/{id}`,
`POST /subscriptions/revenue-recognition/recognize` and the public `GET /portal/subscriptions/{token}`. New tables: `sub_usage_events`, `sub_usage_aggregations`, `sub_billing_runs`,
`sub_revenue_contracts`, `sub_performance_obligations`, `sub_revenue_schedules`, `sub_revenue_recognition_entries` and `portal_access_tokens`.
  - Usage: an event is recorded on a metered line (type `usage_meter` or a line with a metric) of an open subscription; the idempotency key (generated when omitted) makes a repeated call return the first event.
    At billing time the usage of the previous period is aggregated (the allowance and overage price of the plan feature, or the tiers of the plan, or the unit price of the line), marked processed and billed as a
    point-in-time line of the invoice; an aggregation already billed is never billed again.
  - Billing runs: one run bills every subscription due up to `run_date` plus `lookahead_days` (a paused one whose resume day arrived included, or one subscription when `subscription_id` is sent), with the same
    billing engine as `POST /sub/contracts/{id}/bill`; every period is linked to the run, which ends `completed`, `completed_with_errors` or `failed` with the errors kept as JSON.
  - Dunning run: resolves the cases whose invoice is paid (and gives the subscription its active status back), announces the due collection retries and escalates the overdue invoices to the level of the policy
    (1 soft reminder, 2 formal notice, 3 suspension of the subscription, 4 cancellation for non-payment). One invoice that fails does not stop the others; the failures come back in `errors`.
  - Indexation: `process` applies the clause of every active, past due or paused subscription whose next indexation day is due; a subscription whose index is missing is reported in `skipped`. `adjustments` lists them.
  - Metrics and forecast: MRR, ARR, the movements of the MRR read from the versions (new, expansion, contraction, churn, reactivation), the customer and revenue churn, ARPA, LTV, the churn reasons and the cash
    projected for the next months (amounts of different currencies are summed as they are).
  - Revenue recognition: every invoice or credit note of a subscription gets a revenue contract, one performance obligation per line and one monthly slice per month of the service period (a point-in-time line is
    one slice). `recognize` releases the slices up to `period_date` month by month (one ledger entry per month, a month that fails is reported and does not stop the others); a recognized slice is never released twice.
  - Portal: the token of the link (SHA-256 kept, never the token) opens the subscriptions and invoices of its contact without a session. An unknown, expired, revoked or used link answers 404; a link of a dedicated
    area (supplier portal, association area, ...) answers 403. The route has the rate limit of the public signing pages. The lookup is a reviewed cross-tenant read (`CrossTenantReaderUsageTests`).
  - Gaps: the usage metrics and products are not ported (no check of the metric of an event against the line); the dunning reminders are recorded on the case but not mailed, no collection retry or treasury event is
    published and the renewal notices are not produced; the indexation notice is not mailed; the portal answers 404 where the previous implementation answered 410 for a used link, does not log its activity (`PortalActivityLog` is not
    ported) and nothing creates the links yet (the token entity is minimal: no OTP, no login); the forecast publishes no event; no row lock; the invoice lines do not credit the deferred revenue account (the
    engine has no per-line revenue account), so each invoice is followed by a reclass entry from the sales revenue to the deferred revenue account and each slice by the release entry (journal sources
    `subscription_deferral` and `subscription_revenue`); a foreign-currency entry passes only the currency to the ledger. The `CrossTenantReaderUsageTests` list missed the T1-62 `ContractSigningGate` and is fixed.
  - Tests: unit (entities, usage rating, dunning levels) and HTTP integration tests (usage, billing runs, dunning run, indexation, metrics, forecast, revenue, portal, access, tenant isolation) were written but, by
    the rules of this migration, not run locally. A throwaway host check (SQLite `EnsureCreated` of the new tables, OpenAPI generation listing the 14 routes, an anonymous portal call answering 404) was run and removed.
### Down payments: chains, advances, deposits and final settlement (T1-67, `down-payments`)

`DownPaymentChainsController`, `DownPaymentDepositsController` and `DownPaymentSettlementController` (module `down_payments`, write access for the unsafe verbs) port 15 routes, none of which existed
before, under `/down-payment-chains`: `GET /`, `POST /from-source`, `GET /lookups`, `POST /preview-plan`, `GET /{id}`, `POST /{id}/cancel`, `POST /{id}/installments/{installmentId}/emit`,
`POST /{id}/deposits/{depositId}/confirm-payment`, `.../preview-resolution` and `.../resolve`, `POST /{id}/preview-final-settlement`, `POST /{id}/generate-final-settlement`,
`POST /{id}/links/{linkId}/credit-note/preview`, `POST /{id}/links/{linkId}/credit-note` and `POST /{id}/proforma/{linkId}/confirm-payment`. New tables: `down_payment_chains`, `down_payment_installments`,
`down_payment_links`, `down_payment_link_vat_lines`, `earnest_and_security_deposits`, `final_settlement_deduction_lines`; new document series `down_payment_chain`.

- A chain is opened from a sales order, a quote or a contract (stated in the body with its customer and lines) with a template (`30_40_30`, `50_50`, `caparra_balance`) or its own installments, each by percentage or fixed net/gross, over the VAT rates of the source (cents split by the largest remainder).
- An installment is emitted by its instrument: an advance invoice, a pro-forma request (converted into the advance by `proforma/{linkId}/confirm-payment`) or an earnest-money or security deposit receipt, collected by `confirm-payment`.
- A deposit is resolved by imputing it to the price (it becomes a VAT-bearing advance), forfeiting it or refunding it (also in double for earnest money, Art. 1385 c.c.).
- A credit note on an advance (full, by amount or by VAT line) reopens the order; the final settlement invoice deducts every advance at its own VAT rate and refuses to run with pro-forma requests open or earnest money held.
- Errors are the `problems.down_payments_*` codes of `app-v1-down-payments.json`, in the 5 locales.

### Rebates: agreements and contributions (T1-68, `rebates 1/3`)

`RebateAgreementsController` and `RebateContributionsController` (module `rebates`, write access for the unsafe verbs) port 11 of the 32 routes of the previous implementation `60_Rebates`, none of which existed before, under `/rebates`: `GET|POST /agreements`, `GET|PUT|DELETE /agreements/{id}`, `POST /agreements/{id}/activate`, `POST /agreements/{id}/close`, `GET|POST /agreements/{id}/contributions`, `PUT|DELETE /contributions/{id}`. New tables: `rebate_agreements`, `rebate_tiers`, `rebate_contributions` (soft deletes, tenant and company scoped).

- An agreement is a customer (`sales`: the company owes the rebate) or supplier (`purchase`) volume programme of kind `tiered_volume`, `fixed_bonus` or `marketing_contribution`, with a `retroactive` or `incremental` scale of up to 20 tiers (distinct thresholds, rate 0 to 100, optional flat amount); the scale is replaced as a whole whenever a write sends `tiers`.
- A draft is freely editable; once active only the name, the code, the notes, the end date, the accrual frequency and the two ledger accounts can change (anything structural answers 422 under `agreement`). Every change raises `version`; sending a stale `version` answers 422 under `version`.
- Activation needs a tier (tiered), the bonus target and amount (fixed bonus) or a contribution (marketing); closing needs an active agreement; only a draft can be deleted (its tiers and contributions go with it).
- A contribution (`marketing`, `co_marketing`, `listing`) can be planned on a draft or active agreement and changed or removed while it is `planned`.
- Errors are the `problems.rebates_*` codes of `app-v1-rebates.json`, in the 5 locales. The accrual, settlement, progress and dashboard routes are T1-69 (below); the settlement-proposal and promotion routes are T1-70 (below).



### Rebates: accruals, runs, settlements and dashboard (T1-69, `rebates 2/3`)

`RebateAccrualsController`, `RebateAccrualRunsController` and `RebateSettlementsController` (module `rebates`, write access for the unsafe verbs) port 9 more routes of the previous implementation `60_Rebates`, none of which existed before: `POST /rebates/agreements/{id}/calculate`, `GET /rebates/agreements/{id}/accruals`, `GET /rebates/agreements/{id}/progress`, `POST /rebates/agreements/{id}/settle`, `GET|POST /rebates/agreements/{id}/accrual-runs`, `POST /rebates/accrual-runs/{id}/reverse`, `GET /rebates/settlements` and `GET /rebates/dashboard`. New tables: `rebate_accruals`, `rebate_accrual_runs`, `rebate_accrual_lines` and `rebate_settlements` (soft deletes, tenant and company scoped).

- The volume is the net value invoiced from the start of the agreement up to the date: a customer agreement counts the issued sales invoices (posted, unpaid, partially paid or paid) minus the credit notes, without proformas and without the credit notes the rebate settlements issued; a supplier agreement counts the supplier invoices minus the credit notes (`TD04`), limited to the invoices of the orders of the supplier contract when the agreement names one.
- `calculate` (active agreement, date inside its period, `as_of` defaults to today) applies the scale (or the fixed bonus) to the volume, adds the contributions due, and accrues only what was gained since the accruals that are not reversed, so repeating it is harmless; the planned contributions due become `accrued`. The tier arithmetic (retroactive and incremental, flat amounts, progress to the next tier) is `RebateTierCalculator`, in decimal arithmetic rounded half away from zero.
- `settle` adds the open accruals: a customer agreement issues a credit note through the invoice issuer (the `tax_rate` is required, the date defaults to today) and records a `credit_note_draft` settlement, a supplier agreement records a `supplier_claim`; the accruals and the contributions they booked become `settled`. A closed agreement can still be settled.
- `accrual-runs` are for supplier agreements: the period is the month or quarter of `period_end` (or `period_start` for the `custom` frequency, never before the agreement starts); a period already covered by a posted run returns that run, a run cannot end before the latest posted run (422 under `period_end`), the qualifying invoices are attributed to the run, and when the agreement has both its accounts the accrual is booked in the ledger (source `rebate_accrual`, the accrual account against the income account, the opposite sides for a negative delta). `reverse` needs a `reason`, the latest posted run and accruals that are still open: it cancels them, plans their contributions again and reverses the ledger entry today.
- `progress` is read only: the volume, the rebate earned, accrued and settled, the tier (or the bonus target) with the distance to the next step, the contributions by status and the scale with the upper bound of every step; `as_of` is capped at the end of the agreement.
- `dashboard` totals the agreements by status, the open accrued and the settled rebate per direction, and the active agreements ending within thirty days; the promotions counters count the promotions by state today (T1-70). `settlements` lists the settlements, the latest first, with the agreement in brief (`agreement_id` filter, grid sorting and `grid_values`).
- Errors are the new `problems.rebates_*` codes of `app-v1-rebates.json`, in the 5 locales. The settlement proposals and the promotions are T1-70 (below).

### Rebates: settlement proposals and promotions (T1-70, `rebates 3/3`)

`RebateSettlementProposalsController` and `RebatePromotionsController` (module `rebates`, write access for the unsafe verbs) port the last 12 of the 32 routes of the previous implementation `60_Rebates`, none of which existed before: `GET /rebates/settlement-proposals`, `GET /rebates/settlement-proposals/{id}`, `POST /rebates/agreements/{id}/settlement-proposals`, `POST /rebates/settlement-proposals/{id}/submit`, `/approve`, `/execute` and `/cancel`, and `GET|POST /rebates/promotions`, `GET|PUT|DELETE /rebates/promotions/{id}`. New tables: `rebate_settlement_lines` and `rebate_promotions` (soft deletes, tenant and company scoped); `rebate_settlements` gets the proposal columns (`execution_mode`, `gross_amount`, `tax_rate`, `tax_amount`, `passive_invoice_id`, `set_off_amount`, `journal_entry_id`, `submitted_at`, `approved_by`, `approved_at`, `cancelled_at`, `version`).

- A proposal is for a supplier (`purchase`) agreement: the open accruals become `proposed`, the proposal is a `draft` with the net amount, the VAT (the `tax_rate` is required unless the mode is `ap_set_off`) and the gross amount, and an analytical breakdown: the contributions, the invoices and credit notes of the latest posted run with their share of the volume rebate (the last row takes the rounding remainder) and the fixed bonus. `ap_set_off` needs `passive_invoice_id`, an invoice (not a credit note) of the supplier of the agreement whose open balance covers the gross amount.
- The workflow is `draft`, `submit`, `pending_approval`, `approve` (records the user and the time), `approved`, `execute`, `settled`; `cancel` is allowed before the execution and reopens the accruals. Every step raises the `version` and may send the `version` it read (422 under `version` when it is outdated); a step the status does not allow is a 422 under `status`. `execute` (`executed_on` defaults to today): `credit_note_request` only records the request, `charge_invoice` issues an active invoice to the supplier at the proposal VAT rate, `ap_set_off` adds the gross amount to what was paid of the supplier invoice and, with `payables_account_id` (and `vat_account_id` when there is VAT, 422 otherwise) and the accrual account of the agreement, books it in the ledger (source `rebate_set_off`: the payable against the accrued rebate and the VAT). The accruals and the contributions they booked become `settled`.
- `settlement-proposals` lists the settlements that have an execution mode with their agreement in brief and their breakdown (`agreement_id` and `status` filters, grid sorting and `grid_values`); `settlements` (T1-69) lists every settlement, proposals included.
- Promotions: a percentage (up to 100) or fixed discount from `starts_on` to `ends_on`, optionally for one product, one customer and a minimum quantity; the code is unique in the company; `state` is `active`, `scheduled`, `expired` or `inactive` (switched off with `is_active`) today, and the list filters it on the day `on`. A change keeps the end date on or after the start date and a percentage up to 100 whatever fields it sends. The dashboard counts the promotions by state.
- Concurrency: the accrual, run, reversal, settlement and proposal steps take an optimistic lock on the agreement (`lock_version`) and the proposal steps one on the settlement (`version`); the loser of two simultaneous steps gets 409 `concurrent_update` (`EfUnitOfWork` turns the EF concurrency failure into it).
- T1-69 fix: the repository `ListAsync` returns untracked rows, so the status changes of the accruals and contributions the T1-69 handlers made (settle, reverse, accrue) were never saved; every handler now calls `Update`.
- Errors are the new `problems.rebates_*` codes (and `problems.concurrent_update`) of `app-v1-rebates.json`, in the 5 locales.
- `dashboard` totals the agreements by status, the open accrued and the settled rebate per direction, and the active agreements ending within thirty days; the promotions counters are `0` until T1-70 ports the promotions. `settlements` lists the settlements, the latest first, with the agreement in brief (`agreement_id` filter, grid sorting and `grid_values`).
- Errors are the new `problems.rebates_*` codes of `app-v1-rebates.json`, in the 5 locales. The settlement proposals and the promotions are T1-70.

### WMS: dock doors, carrier services and carton types (T1-32, `wms 1/14`)

`WmsDockDoorsController`, `WmsCarrierServicesController` and `WmsCartonTypesController` (module `wms`, write access for the unsafe verbs) port 15 of the 203 routes of the previous implementation `50_Wms`, none of which existed before, under `/wms`: `GET|POST /dock-doors`, `GET|PUT|DELETE /dock-doors/{id}`, `GET|POST /carrier-services`, `GET|PUT|DELETE /carrier-services/{id}`, `GET|POST /packing/carton-types`, `GET|PUT|DELETE /packing/carton-types/{id}`. New tables: `wms_dock_doors`, `wms_carrier_services`, `wms_carton_types` (soft deletes, tenant and company scoped).

- A dock door belongs to a warehouse of the company (never changes), has a code unique in the warehouse, a direction (`inbound`, `outbound`, `both`; `both` when not sent), an active flag (true when not sent) and notes. The list filters by `warehouse_id`, `direction`, `is_active` and `search` and shows the warehouse `{id, code, name}`.
- A carrier service belongs to a shipping carrier of the company, has a code unique in the company (`A-Za-z0-9._-`), a `cutoff_time` (`H:i`), a `volumetric_divisor` (1000 to 20000, required), a maximum weight, transit days (0 to 60), a tracking URL template, a 3 letter currency (required, stored in upper case) and a rate card (up to 500 lines of `zone`, `max_weight_kg`, `price`; the lines are reported as `rate_card.N.field` on validation errors). A `rate_card` that is sent replaces the old one, `null` empties it.
- A carton type has a code unique in the company, the three inner dimensions (greater than 0), the tare, an optional maximum gross weight (must exceed the tare, also on a change that sends only one of the two) and an optional unit cost; active when not sent.
- Errors are the `problems.wms_*` codes of `app-v1-wms.json`, in the 5 locales.

### WMS: item profiles, picking carts and packing stations (T1-33, `wms 2/14`)

`WmsItemProfilesController`, `WmsPickingCartsController` and `WmsPackingStationsController` (module `wms`) port 15 more routes of `50_Wms` under `/wms`: `GET /packing/item-profiles`, `PUT|DELETE /packing/item-profiles/{id}`, `GET|POST /picking/carts`, `GET|PUT|DELETE /picking/carts/{id}`, `GET|POST /packing/stations`, `GET|PUT|DELETE /packing/stations/{id}`, `GET /packing/stations/{id}/scale`, `POST /packing/stations/{id}/scale-reading`. New tables: `wms_item_logistics_profiles`, `wms_picking_carts`, `wms_picking_cart_slots`, `wms_packing_stations`.

- Item profiles list the active stock items by SKU (`search`, `missing=true` for items without complete dimensions) with `length_cm`, `width_cm`, `height_cm` (all three or none, 0 to 9999), `is_stackable` (true without profile), `has_dimensions` and `has_profile`.
- A picking cart belongs to a warehouse, has a unique code (`A-Za-z0-9._-`), a barcode (the code when empty, unique), 1 to 60 slots, a status (`available`, `in_use`, `maintenance`) and notes; every slot has a compartment `CODE-NN` with barcode `BARCODE-NN`.
- A packing station belongs to a warehouse, has a unique code, a name, a scale mode (`manual`, `serial_bridge`, `network_tcp`, `theoretical`), a `host:port` scale endpoint, printer names and an active flag.
- Errors are the new `problems.wms_*` codes of `app-v1-wms.json`, in the 5 locales.

### WMS: scanner profiles, devices and sync settings (T1-34, `wms 3/14`)

`WmsScannerProfilesController`, `WmsScannerDevicesController` and `WmsScanSyncSettingsController` (module `wms`) port 14 more routes of `50_Wms` under `/wms`: `GET|POST /scanner-profiles`, `GET|PUT|DELETE /scanner-profiles/{id}`, `GET /devices`, `POST /devices/register`, `GET|PUT|DELETE /devices/{id}`, `POST /devices/{id}/heartbeat`, `GET /devices/{id}/provisioning`, `GET|PUT /sync/settings`. New tables: `wms_scanner_profiles`, `wms_scanner_devices`, `wms_scan_sync_settings`.

- A scanner profile has a unique code, a driver, and the JSON settings `config` (intent and SDK keys such as `antenna_power_dbm`, `session`, `scan_interval_ms`), `symbologies`, `feedback_rules` (per signal: `beep`, `vibrate_ms`, `led`, `duration_ms`) and `wedge`; only one profile per driver is the default.
- `POST /devices/register` registers a terminal by `device_uid` or refreshes the known one; the heartbeat keeps the telemetry the terminal does not send; `is_online` is true for 5 minutes after the last heartbeat.
- `GET /devices/{id}/provisioning` returns the configuration the terminal loads (driver, format, profile name, file name, payload, checksum); `?download=1` sends the payload as a JSON file.
- `GET|PUT /sync/settings` is the company-wide offline conflict policy (`manual` until saved).

### WMS: wave rules, slotting rules, lookups, dashboard and command center (T1-35, `wms 4/14`)

`WmsWaveRulesController`, `WmsSlottingRulesController`, `WmsPickingLookupsController`, `WmsDashboardController` and `WmsCommandCenterController` (module `wms`) port 14 more routes of `50_Wms` under `/wms`: `GET|POST /wave-rules`, `GET|PUT|DELETE /wave-rules/{id}`, `GET|POST /slotting-rules`, `GET|PUT|DELETE /slotting-rules/{id}`, `GET /picking/lookups`, `GET /dashboard`, `GET /enterprise/overview`, `GET /warehouses/{id}/map`. New tables: `wms_wave_rules`, `wms_slotting_rules`.

- A wave rule picks up the open pick tasks of a warehouse (minimum priority, due window, reference prefix) between `min_tasks` and `max_tasks`; a slotting rule sends items of an ABC class and velocity range to a bin type and optionally a zone. The minimum cannot exceed the maximum, also against the stored value on a change.
- `GET /dashboard` reads the stock alerts (low stock against the reorder rules without quarantined stock, lots expiring within 30 days, quarantined stock), the inbound queue (goods receipts to post, transfer orders in transit), the sales orders waiting for a wave, the dock doors and the period; `warehouse_id` narrows it to one warehouse.
- `GET /enterprise/overview` gives the space use of a warehouse (the primary active one by default), the cutoffs of the carrier services and the dispatch trend; `GET /warehouses/{id}/map` gives the zones, aisles, racks, levels and bins with a bucket per bin for the metric `occupancy` (default), `abc`, `temperature` or `blocked`.

#### Split of the module in 14 slices

The 203 routes of `50_Wms` are split by resource, never more than 15 routes per slice. The warehouse structure (warehouses, zones, locations, bins, pick lists, putaway, replenishment, cycle counts) is the inventory module (`/api/v1/inventory`, T1-17 to T1-31) and is reused, not duplicated: the WMS tables point to `warehouses`, `shipping_carriers`, bins and counts. The exact route list of each slice is in the T1-32 entry of `docs/migration-specs/PROGRESS.md`; in short:

| Slice | Resources |
| --- | --- |
| T1-32 (1/14) | dock doors, carrier services, carton types (done) |
| T1-33 (2/14) | item logistics profiles, picking carts, packing stations (done) |
| T1-34 (3/14) | scanner profiles, scanner devices, sync settings (done) |
| T1-35 (4/14) | wave rules, slotting rules, picking lookups, dashboard, enterprise overview, warehouse map (done) |
| T1-36 (5/14) | picking wave rules, dock appointments (done) |
| T1-37 (6/14) | waves, slotting recommendations, load units (CRUD) |
| T1-38 (7/14) | tasks, load unit tree/label/putaway suggestions |
| T1-39 (8/14) | cross-dock orders, load unit pack/unpack/nest/unnest/move (done) |
| T1-40 (9/14) | load unit split/merge/seal/reopen/damage, pallet builds, shipments |
| T1-41 (10/14) | shipment cancel, manifests, scanning decode/resolve/workflows, sync pull/push |
| T1-42 (11/14) | picking waves, sync logs and conflicts |
| T1-43 (12/14) | picking tasks and task lines, inventory count scanning (done; cartonize moved to T1-44) |
| T1-44 (13/14) | cartonize and the packing workbench: scan, ventilation, sessions, parcels, weighing, closure, labels, packing list (done) |
| T1-45 (14/14) | VLM devices, requests and callback |

### WMS: cross-dock orders and load unit operations (T1-39, `wms 8/14`)

`WmsCrossDockOrdersController` and `WmsLoadUnitActionsController` (module `wms`, write access for the unsafe verbs, `Idempotency-Key` supported) port 15 more routes of `50_Wms` under `/wms`: `GET|POST /cross-dock-orders`, `GET|PUT|DELETE /cross-dock-orders/{id}`, `POST /cross-dock-orders/{id}/receive|allocate|adr-check|ship|cancel` and `POST /load-units/{id}/pack|unpack|nest|unnest|move`. New tables: `wms_cross_dock_orders`, `wms_cross_dock_lines`, `wms_operator_claims`. Errors are the new `problems.wms_*` codes of `app-v1-wms.json`, in the 5 locales.

### WMS: picking wave rules and dock appointments (T1-36, `wms 5/14`)

`WmsPickingWaveRulesController` and `WmsDockAppointmentsController` (module `wms`) port 15 more routes of `50_Wms` under `/wms`: `GET|POST /picking/wave-rules`, `GET|PUT|DELETE /picking/wave-rules/{id}`, `POST /picking/wave-rules/{id}/preview`, `GET|POST /dock-appointments`, `GET|PUT|DELETE /dock-appointments/{id}`, `POST /dock-appointments/{id}/check-in|complete|cancel|no-show`. New tables: `picking_wave_rules`, `wms_dock_appointments`.

- A picking wave rule describes which open sales orders of a warehouse form a wave (carriers, cutoff, shipping zone, delivery priority, countries, postal prefixes, single line only) and the caps of a wave (orders, lines, weight). The preview selects the orders by priority within the caps, checks the free stock of the non-locked, non-quarantine bins plus the reservation of the order itself and lists the shortages and the skipped orders (`max_lines`, `max_weight`, `no_stock`); it changes nothing.
- A dock appointment books an active door of the warehouse for a carrier slot: the direction must fit the door, the slot must end after it starts and may not overlap another live appointment of the door. Scheduled -> checked in -> completed; cancel before the check-in; no-show only once the slot has started. A checked-in or completed appointment cannot be edited or deleted.
- A dock door with live appointments cannot be deleted and cannot change to a direction that excludes one of them; the dashboard dock bays and utilization read the appointments.

### WMS picking waves and sync conflicts (T1-42, `wms 11/14`)

`WmsPickingWavesController` and `WmsScanSyncController` (module `wms`) port 14 more routes of `50_Wms` under `/wms`: picking waves (list, store, preview, show, update, delete, release, assign, recalculate-route, cancel, pick-list) and the sync log, conflict list and manual conflict resolve.

- A wave holds open sales orders within the caps of a wave rule, creates picking tasks with serpentine routing and stock allocations, and gives the orders back on cancel or delete.
- Resolving a conflict applies the event again through the sync engine; a refusal keeps the event open.

### WMS floor picking and count scanning (T1-43, `wms 12/14`)

`WmsPickingTasksController`, `WmsPickingTaskLinesController` and `WmsInventoryCountsController` (module `wms`, write access for the unsafe verbs) port 12 more routes of `50_Wms` under `/wms`: `GET /picking/tasks`, `GET /picking/tasks/{id}`, `POST /picking/tasks/{id}/start|confirm-batch`, `POST /picking/task-lines/{id}/scan|confirm|short/preview|short|skip`, `POST /inventory-counts/{id}/scan-burst|reconcile` and `GET /inventory-counts/{id}/summary`. No new tables.

- Confirming a stop moves the stock from its bin to the wave staging bin, frees the holds and fills the shares of the batch stops in order; a short pick needs a reason, reconciles the book stock against what was found and reports what can be reallocated; skipping keeps the stop open. The wave and its orders follow the stops.
- The scan check only tells the next step (`location`, `item`, `slot`); it never moves stock.
- Scan bursts reuse the offline sync engine of T1-41; the count summary hides the book quantity of a blind count unless a manager asks to reveal it.
- Not done: `POST /packing/sessions/{id}/cartonize` waits for the packing sessions of T1-44; tests are written but have not been run (CI only).

### WMS packing workbench (T1-44, `wms 13/14`)

`WmsPackingSessionsController` and `WmsPackingParcelsController` (module `wms`, write access for the unsafe verbs) port the 14 packing workbench routes under `/api/v1/wms/packing`: `POST scan`, `POST ventilation`, `GET sessions`, `GET sessions/{id}`, `POST sessions/{id}/parcels|cartonize|close|cancel`, `GET sessions/{id}/packing-list`, `PUT parcels/{id}`, `POST parcels/{id}/weight|close`, `DELETE parcels/{id}` and `GET parcels/{id}/label`.

- A scan resolves a cart slot, a tote, a wave number or an order number to the order to pack, opens (or resumes) its session and reports what it matched in `resolved_via`.
- `cartonize` previews or applies a best-fit-decreasing plan over the active carton types (and the built-in catalogue); closing a parcel needs content, assigns an SSCC and stores a ZPL or PDF label.
- Closing a session closes the open parcels, checks nothing is left unpacked, issues the delivery note, takes the goods out of the stock, keeps the packing list and finishes the wave order (and the wave when it was the last one).
- Deleting a packing station is refused while a session is open (closes the T1-33 `station_in_use` gap); pallet builds (T1-40) now find closed parcels.
- No new tables; 46 message, problem and print keys in `app-v1-wms.json` (5 locales); tests are written but have not been run (CI only). See Known gaps.
### WMS: vertical lift bridge (T1-45, `wms 14/14`)

`WmsVlmDevicesController`, `WmsVlmRequestsController` and `WmsVlmCallbacksController` (module `wms`, write access for the unsafe verbs; the callback is anonymous) port the 15 routes of the former route file under `/api/v1/wms/vlm`: `GET|POST /devices`, `GET|PUT|DELETE /devices/{id}`, `POST /devices/{id}/rotate-secret|ping|requests`, `GET /requests`, `GET /requests/{id}`, `POST /requests/{id}/poll|cancel|retry`, `POST /picking-tasks/{taskId}/dispatch` and `POST /callbacks/{deviceId}`.

- A lift (`wms_vlm_devices`) belongs to a warehouse, optionally serves one zone of it, and holds a gateway endpoint, a gateway token and a callback secret; the token and the secret are stored protected and never returned (`has_auth_token`, `has_callback_secret`). The secret is shown once, in `meta.callback_secret` at registration and in the answer of `rotate-secret`.
- A request (`wms_vlm_requests`: pick, put-away, inventory) is sent at once through the `IVlmGateway` port; a gateway failure or refusal is kept on the request (status `failed`, the lift in `error`) and `retry` sends it again. `poll` applies the state the gateway reports, `cancel` withdraws the request, and a request in an end state never changes again.
- `dispatch`, and starting a pick task, send the pending stops whose bin sits in a zone served by an active lift, one tray request per stop, once.
- The callback checks `X-VLM-Signature: sha256=<hex HMAC-SHA256 of the raw body>` with the callback secret of the lift (no session, cookie or CSRF token) and applies the status inside the company of the lift; the rate limit is the `WmsVlmCallbackPermitsPerMinute` setting (600).
- 23 message and problem keys in `app-v1-wms.json` (5 locales); tests are written but have not been run (CI only). The module now has all of its 203 routes. See Known gaps.

### Treasury: bank accounts, balances, transfers and charges (T1-71, `treasury 1/11`)

`TreasuryBankAccountsController` and `TreasuryMovementsController` (module `treasury`, write access for the unsafe verbs) port the first 11 of the 171 routes of the previous implementation `24_Treasury`, none of which existed before, under `/treasury`: `GET|POST /bank-accounts`, `GET|PUT|DELETE /bank-accounts/{id}`, `GET /bank-accounts/{id}/balances`, `POST /bank-accounts/{id}/charges`, `GET /balances`, `GET /movements`, `POST /transfers` and `POST /iban/check`.

- The `bank_accounts` table (entity `BankAccount`, the one the statements and the postings already use) gets the previous implementation columns; the IBAN, the currency and the opening balance are fixed when the account opens (422 `prohibited` on an update), the account opens active whatever `is_active` says and its current and available balance start at the opening balance. The IBAN is checked (country length table and mod 97) and unique in the company.
- `POST /transfers` moves money between two active accounts of the company in the same currency: one balanced journal entry (source `treasury_transfer`) between their ledger accounts and the running balances of both accounts. `POST /bank-accounts/{id}/charges` books a `bank_fee`, `interest_income` or `interest_expense` against the bank ledger account (sources `treasury_bank_fee`, `treasury_interest_income`, `treasury_interest_expense`); the counter account is the one of the banking preferences (`ledger_defaults`). Both take a required `idempotency_key` (a retry returns the movement recorded, 200 instead of 201) next to the `Idempotency-Key` header.
- `GET /balances?date=` gives, per active account, the book balance (the posted statutory lines of its ledger account in the account currency up to the day), the closing balance of the latest statement, the bank snapshot of the day and the running balance; `GET /bank-accounts/{id}/balances` the same day by day over at most one year (422 under `to_date` beyond that).
- Errors are the new `problems.treasury_*` codes of `app-v1-treasury.json`, in the 5 locales.

### Treasury: cash registers, payment proposals and positions (T1-72, `treasury 2/11`)

`TreasuryCashRegistersController`, `TreasuryPaymentProposalsController` and `TreasuryPositionsController` (module `treasury`, write access for the unsafe verbs) port 15 more routes of the previous implementation `24_Treasury` under `/treasury`.

- Cash registers: `POST /cash-registers` opens a register on an active ledger account (code unique in the company, currency three letters, opening cash). `POST /cash-registers/{id}/movements` records a receipt (`in`) or a payment (`out`, by cash or cheque) dated up to today: one balanced entry (source `treasury_cash_movement`) between the ledger account of the register and the counter account, and the cash of the register moves; a payment beyond the cash is a 422 under `amount`, a day on or before the last closed day a 422 under `movement_date`; the client key (`idempotency_key`) makes a retry return the movement already recorded (200), and a lost race on it is a 409. `POST /cash-registers/{id}/close` closes a day (in order, once): the cash counted becomes the cash of the register and the difference with the expected cash is posted (source `treasury_cash_difference`) on the account the banking preference `cash_difference_account_code` names (422 under `counted_balance` when it is not set). The lists of registers, movements (latest day first) and closings use the grid contract.
- Payment proposals: `POST /payment-proposals` selects the open supplier invoices in the currency of the bank account that fall due by `due_until`, or whose early payment discount (the payment term of the supplier) is still open on the execution day; credit notes, invoices blocked from payment and invoices of another proposal that is not rejected are left out, a supplier without an IBAN (or QR bill IBAN) is reported in `meta.excluded`. `approve` needs a person other than the author (segregation of duties), a draft proposal, the supplier compliance gate and every invoice unchanged, payable and with an IBAN; `reject` needs a reason.
- Positions: `/positions/intraday` (active bank accounts by currency, euro totals), `/positions/buffer` (cash, overdrafts) and `/positions/cash` (bank accounts and cash registers with the totals by currency).
- Errors are the new `problems.treasury_*` codes of `app-v1-treasury.json`, in the 5 locales.

### Treasury: pagoPA notices, liquidity forecast and cash forecasts (T1-73, `treasury 3/11`)

`TreasuryPagoPaNoticesController`, `TreasuryForecastsController` and `TreasuryCashForecastsController` (module `treasury`, write access for the unsafe verbs) port 17 more routes of the previous implementation `24_Treasury` under `/treasury`.

- pagoPA notices: `POST /pagopa-notices` issues a pending notice for a receivable (debtor, amount in euro, due date, causale, creditor fiscal code of 11 digits; optional invoice, reference and debtor fiscal code) with a fresh IUV (13 digits: the progressive number of the tenant on 11 digits and 2 check digits, modulo 93) and the notice code (18 digits: auxiliary digit `3`, application code `02`, the IUV and 2 check digits). `cancel` and `mark-paid` need a pending notice (422 otherwise), `GET /{id}/qr-payload` answers `PAGOPA|002|noticeCode|creditorFiscalCode|amountInCents`, the list is newest first and takes `status`.
- Liquidity forecast: `GET /liquidity/forecast` projects, day by day and without storing anything, the cash of the active bank accounts and cash registers of a currency with the open issued customer invoices (on their due date, the overdue ones on the first day), the open supplier invoices and the recurring items, under the baseline or the requested scenarios (`scenarios[]`, five at most: a code with no stored scenario is projected as the baseline): a scenario delays the collections, brings the payments forward and scales the inflows; the answer gives the totals, the lowest balance, the net by source, the first day below `minimum_balance` and the days. `GET|POST /forecast-scenarios` (code of capital letters, digits and underscores, unique in the company, delays between -365 and 365, growth factor between 0 and 5 with 4 decimals) and `GET|POST /recurring-items`, `DELETE /recurring-items/{id}` (weekly, monthly, quarterly or yearly, from `next_date` to `end_date`).
- KPIs: `GET /kpis` gives DSO, DPO, the cash conversion cycle without the inventory days, the open and overdue receivables and payables, the cash, the net liquidity and the quick ratio over `period_days` ending on `as_of_date`; a ratio over a zero denominator is null.
- Cash forecasts: `POST /cash-forecasts/generate` (scenario code, horizon of 30, 60, 90, 180 or 360 days, calculation date; the body may be empty) stores a forecast with the cash of the active bank accounts in the accounting currency and one line per open invoice due in the horizon; the forecast is in deficit when the closing cash is below the minimum liquidity, and `deficit_date` is the first day the running cash falls below it. `GET /cash-forecasts` (latest first, with the calculated `risk_state` column), `GET /cash-forecasts/{id}` (with its lines) and `GET /cash-forecasts/{id}/evaluate-deficits`.
- New tables `pagopa_payment_notices`, `pagopa_iuv_counters`, `forecast_scenarios`, `treasury_recurring_items`, `cash_forecasts` and `cash_forecast_lines`; errors are the new `problems.treasury_*` codes of `app-v1-treasury.json`, in the 5 locales.
### Treasury: payment batches and statement imports (T1-74, `treasury 4/11`)

`TreasuryPaymentBatchesController` and `TreasuryStatementsController` (module `treasury`, write access for the unsafe verbs) port 15 more routes of the previous implementation `24_Treasury` under `/treasury`.

- Payment batches: `POST /payment-batches` stores a draft with its payments (recipient name, valid IBAN, optional BIC, amount, currency, remittance reference and optional supplier invoice that must be cleared for payment); the reference is generated (`PAY-<date>-<random>`) or unique per tenant. `GET /payment-batches` filters by `status` and `bank_account_id`, `GET /payment-batches/{id}` returns the payments and `GET /payment-batches/{id}/download-xml` the pain.001 (the preview while the batch is not exported).
- Workflow: `POST /submit-approval` (draft to pending approval), `POST /approve` (a second person, 422 on the field `approver` otherwise; stores the signature hash and the IP), `POST /export` and the deprecated alias `POST /execute` (freezes the pain.001 with its message id and SHA-256 and opens an execution; optional `protocol`), `POST /confirm` (manual outcome: every pending payment is executed) and `POST /pain002` (the `xml` of a status report answering the exported message: accepted payments are executed, rejected ones closed with the ISO 20022 reason, the others stay pending). `POST /cancel` rejects a batch the bank has not executed.
- Executing a payment records the supplier payment of its invoice (and the early-payment discount once per proposal line), posts the journal when the invoice has a ledger entry and moves the bank balance.
- Payment proposals: approving one now creates, submits and approves the batch of its lines and links it in `payment_batch_id`; the cash forecasts count the open batches as `BATCH-<reference>` outflows.
- Statement imports: `POST /statement-imports` (multipart: `file`, `format` auto, camt053, camt054, cbi or csv, `auto_reconcile`, and for a CSV `csv_profile_id` or the `csv[...]` mapping) reuses the banking importer; `GET|POST /csv-profiles` and `DELETE /csv-profiles/{id}` keep the column mappings of the bank exports.
- New tables `payment_batches`, `payment_lines`, `payment_approvals`, `payment_executions` and `statement_csv_profiles`; errors are the new `problems.treasury_*` codes of `app-v1-treasury.json`, in the 5 locales.

### Treasury: SEDA alignment, pre-notifications and SDD collection batches (T1-79, `treasury 9/11`)

`TreasurySddCollectionsController`, `TreasurySedaController` and `TreasurySddMandatesController` (module `treasury`, write access for the unsafe verbs) port 17 more routes of the previous implementation `24_Treasury` under `/treasury/sdd`: `GET mandates/{id}/document`, `POST mandates/{id}/seda`, `GET seda-messages` and `seda-messages/{id}/download`, `POST seda-responses`, `GET candidates`, `GET|POST prenotifications`, `POST prenotifications/generate`, `GET|POST batches`, `GET batches/{id}` and `/download`, `POST batches/{id}/export`, `/submit`, `/cancel` and `/settle`.

- A debit needs an active mandate of the scheme and a notice (same mandate, amount and date, given at least the notice days before) unless the batch waives it; the collection date is a TARGET business day after today; the account is in euro.
- A batch goes `draft`, `exported` (pain.008.001.02 validated against the schema, the mandates move from FRST to RCUR), `submitted`, `settled` (bank against customers per debit, receivables paid, bank balance moved). The creditor identifier comes from the request or from the banking preference `sdd.creditor_identifier`.
- New tables `sdd_collection_batches`, `sdd_collection_items`, `sdd_prenotifications` and `seda_messages`; ledger source `sdd_collection_item`; errors are the new `problems.treasury_sdd_*` codes of `app-v1-treasury.json`, in the 5 locales.

### Treasury: smart reconciliation, collections and manual exchange rates (T1-80, `treasury 10/11`)

`TreasurySmartReconciliationController` and `TreasuryCollectionsController` (module `treasury`) and `CurrencyRatesController` (module `currencies`), write access for the unsafe verbs, port 15 more routes of the previous implementation `24_Treasury`.

- Smart reconciliation (`/treasury/smart-reconciliation`): `POST /run` proposes documents for the open lines of a statement (structured reference 100, exact amount with the counterparty named by tax id 95, IBAN 92 or name 85, invoice number in the text with one typo forgiven) and with `auto_apply` books the unambiguous ones; `GET /lines` and `/summary` are the workbench; `POST /proposals/{id}/apply` books the payment, the bank commission and, for a foreign currency, the exchange difference; `/reject` discards a proposal for good; `POST /lines/{id}/refresh` and `/unmatch` recompute and undo. Tuning lives in the preferences `banking.reconciliation` (`fx_tolerance_percent`, `name_similarity`, `min_confidence`, `auto_apply_confidence` besides the existing tolerances).
- Collections (`/treasury/collections`): list, `GET /aging` by days past due, `GET /dunning-readiness` (raises the level from 10, 30 and 60 days), `POST /{id}/record` (never above the expected amount; with an invoice it is also a payment of it).
- Exchange rates (`/currencies/rates`): a manual rate supersedes the previous version of the same pair, type and day; `GET /resolve` picks direct, inverse or cross through the euro within five days (contract rates whatever their age); `GET /export` writes every version as CSV or XLSX. Only middle rates in force are used by the invoices, purchases and revaluations.
- New tables `reconciliation_proposals` and `receivable_collections`; errors are the new `problems.treasury_smart_*`, `problems.treasury_collection_*` and `problems.exchange_rate_missing` codes of `app-v1-treasury.json`, in the 5 locales.

### Treasury: returned direct debits, currency settings, rate sync, exposure and FX revaluations (T1-81, `treasury 11/11`)

`TreasurySddReturnsController` (module `treasury`), `CurrencySyncController`, `CurrencyExposureController` and `CurrencySettingsController` (module `currencies`) and `AccountingFxRevaluationsController` (module `ledger`, the general ledger) port the last 13 routes of the previous implementation `24_Treasury`.

- SDD returns (`/treasury/sdd/returns`): `POST` records one returned debit, `POST /import` reads a pain.002 report and records every rejected transaction (a debit returned before is counted, an unknown end-to-end id is listed), `GET` lists the latest 500. A return reverses the collection entry and the payment allocation (the receivable is open again), books the bank fee to the bank charges and, by reason code, revokes (`MD01`, `AC04`, `MD07`) or suspends (`AC06`, `AG01`) the mandate.
- Rate sync (`POST /currencies/rates/sync`, `GET /currencies/sync-runs`): a run per provider (`ecb`, `snb`, `estv`; `ecb` and `snb` by default), 409 when one is already queued or running; only the ECB feed is connected, the other providers record a failed run with their error, and a failed run keeps no rate.
- Currency settings (`/settings/currencies`): active currencies (the functional one is always active), alert threshold, treatment of the unrealised gains (`recognise`, `provision`, `suppress`), VAT rate method (a Swiss company keeps its choice for three months) and the revaluation accounts. A currency with open items or balances cannot be deactivated (409).
- Exposure (`GET /currencies/exposure`): per foreign currency the open receivables, payables, bank and cash balances at book value, at the rate of the day (five day window) and the unrealised result; a currency without a rate is reported as `rate_missing`.
- FX revaluations (`/accounting/fx-revaluations`): `POST` simulates a draft at a month, quarter or year end, `GET` lists and shows it with its lines, `POST /{id}/post` posts it once (the `Idempotency-Key` header is required) and `POST /{id}/reverse` reverses it on a later day. The Italian reserve for the net recognised gain is computed for `IT` companies.
- New tables `currency_settings`, `exchange_rate_sync_runs`, `currency_fx_revaluations`, `currency_fx_revaluation_lines` and `sdd_return_events`; errors are the new `problems.currency_*` and `problems.treasury_sdd_*` codes, the messages and the SDD reason texts of `app-v1-treasury.json`, in the 5 locales.

Split plan of the 171 routes of the previous implementation `24_Treasury` in the 11 slices; the next slices follow it (a slice may take a route of the next one when a service is shared, and says so in its PROGRESS entry):

| Slice | Routes |
| --- | --- |
| T1-71 (1/11, done) | bank-accounts resource (5), bank-accounts/{id}/balances, bank-accounts/{id}/charges, balances, movements, transfers, iban/check (11) |
| T1-72 (2/11, done) | cash-registers (7: index, store, show, movements GET and POST, close, closings), payment-proposals (5: index, store, show, approve, reject), positions/intraday, positions/buffer, positions/cash (15) |
| T1-73 (3/11, done) | pagopa-notices (6: index, store, show, cancel, mark-paid, qr-payload), liquidity/forecast, forecast-scenarios (2), recurring-items (3), kpis, cash-forecasts (4: index, generate, show, evaluate-deficits) (17) |
| T1-74 (4/11, done) | payment-batches (13: the resource plus download-xml, submit-approval, approve, export, execute, confirm, pain002, cancel), statement-imports, csv-profiles (3) (17) |
| T1-75 (5/11, done) | riba (8: batches GET and POST, batches/{id}, export, file, portfolio, receipts paid and unpaid), reconciliations (5: index, statements/import, auto-reconcile, lines/{lineId}/match, {id}/approve), liquidity/working-capital, liquidity/pools/{poolId}/sweep, liquidity/intercompany-transfer (16) |
| T1-76 (6/11) | open-banking (8: consents POST and GET, consents/{id}/account, consents/{id}/sync, payments POST, payments/{id}, status, sync-runs), payment-flows (4: index, preview, batches, payables), scadenzario, fx/exposure, fx/revalue (15) |
| T1-77 (7/11) | f24, first half (15: deadlines, delegations/{id}/pdf, tax-codes, delegations index, store, show, update, destroy, validate, generate, download, mark-paid, prefill, ravvedimento, tax-credits GET) |
| T1-78 (8/11) | f24, second half (7: tax-credits PUT, export-entratel, submit, quietanza, quietanza/download, reject, reopen) and sdd/mandates index, store, expire, show, update, suspend, reactivate, revoke, document POST (9) (16) |
| T1-79 (9/11, done) | sdd/mandates/{id}/document GET, mandates/{id}/seda, seda-messages (2), seda-responses, candidates, prenotifications (3), batches (8: index, store, show, export, download, submit, cancel, settle) (17) |
| T1-80 (10/11, done) | smart-reconciliation (7: lines, summary, run, lines/{id}/refresh, lines/{id}/unmatch, proposals/{id}/apply, proposals/{id}/reject), collections (4: index, aging, dunning-readiness, {id}/record), currencies/rates (4: index, store, resolve, export) (15) |
| T1-81 (11/11, done) | sdd/returns (3: index, import, store), currencies/rates/sync, currencies/sync-runs, currencies/exposure, settings/currencies GET and PUT, fx-revaluations (5: index, store, show, post, reverse) (13) |

### Lease accounting (T1-104, `lease-accounting`)

The 14 routes of the previous implementation `45_LeaseAccounting` are under `/api/v1/leases` (module `leases`). Deviations and unported behaviour:

- The arithmetic uses `decimal` instead of bcmath with 16 digits; rounding per row is the same (half away from zero), the last digit of a discount factor may differ.
- The low-value threshold, the short-term limit, the longest term and the default account codes are constants (`LeaseCatalog`, `LeaseLedgerPoster`), not configuration.
- Numbers come from the document sequence (`LS-<year>-0001`, prefix configurable there) instead of the maximum of the existing numbers.
- There are no row locks: concurrent activations, remeasurements or postings of one lease are stopped only by the unique indexes (contract and version, contract and period).
- A posting run reports the periods it posted before a refused one; the previous implementation reported zero.
- Policy abilities map to the module access level, except `post`/`postAny` (activate, remeasure, post-periods, postings run), which need an owner, administrator,
  accountant or a member granted `leases.post`.
- Amounts are limited to 999,999,999,999 per field. New tables only (`EnsureCreated`, so an existing database must be recreated).
- The unit and HTTP tests are written but were not run.

### Budgeting: versions, approval and lines (T1-111, `budgeting 1/4`)

15 of the 57 routes of the previous implementation `53_Budgeting` are under `/api/v1/budgeting` (module `budgeting`). Split of the other 42: T1-112 reforecast, drivers, grid,
revision, scenario, transfer, roll forward and audit (14); T1-113 variance, decomposition, compare, actual volumes, dashboard, import template, import, imports,
executive pack and spend control settings (13); T1-114 spend control availability, check, commitments, checks, rules and overrides (15). Deviations and unported behaviour:

- The `project_id` of a budget line must be a project of the company (T1-160b).
- There are no row locks: the lock version of a budget version (raised by every change of it or of its lines) and a unique index on the approved budget of a fiscal
  year refuse concurrent changes with a 409.
- A spread never gives a period more than what is left of the amount, so a tiny amount cannot leave the last period negative.
- A null `year_start` on a change is ignored.
- `lines_count`, `drivers_count` and `total_amount` are always returned; the lists use the grid protocol.
- New tables only (`EnsureCreated`, so an existing database must be recreated).
- The unit and HTTP tests are written but were not run.

### Budgeting: drivers, grid and version family (T1-112, `budgeting 2/4`)

14 more routes (29 of 57): reforecast, drivers, grid, revision, scenario, transfer, roll forward and audit trail. Deviations and unported behaviour:

- Actuals use the functional-currency amounts of the posted and reversed journal lines when present (the previous implementation summed the transaction-currency columns).
- The grid returns the project number as `project_code` and the project name as `project_name` (T1-160b).
- Grid row keys are a truncated SHA-256 (previously MD5); the drivers and audit lists use the grid protocol.
- A reforecast never gives a period more than what is left of the annual amount, and ignores negative base amounts when weighting the open periods.
- The generated name of a revision is cut to 160 characters.
- The HTTP and unit tests are written but were not run; a smoke run on SQLite covered the routes without posted journal entries, so no actuals figure was checked.

### Industrial cost accounting: cost centers, drivers and BAB runs (T1-115, `industrial-cost-accounting 1/2`)

15 endpoints under `/api/v1/industrial-accounting`, module `industrial_costing`: `GET|POST cost-centers`, `PUT|DELETE cost-centers/{id}`, `GET|POST drivers`, `PUT drivers/{id}`, `GET|PUT driver-matrix`,
`GET allocation-runs`, `POST allocation-runs/simulate|close`, `GET allocation-runs/{id}`, `GET allocation-runs/{id}/matrix|journal`. New tables `industrial_cost_centers`, `cost_allocation_drivers`,
`cost_center_driver_matrices`, `cost_allocation_cascade_runs`, `cost_center_period_results` (`EnsureCreated`, so an existing database must be recreated).

The other 13 routes are in the next section (T1-116). Deviations and limits:

- `collect_from_erp` reads only the actual costs of the posted ledger lines (accounts starting with `gl_account_prefix`). The machine hours of `mes_machine_center_id` are not read, because the server database has no shop floor logs: send `hours` in the request.
- A closed period (tenant, year, month, standard) is protected by a unique key. A deleted cost center must have no run results, simulations included.
- Deleting a driver is not exposed; shared default drivers are read-only and none is seeded.
- Unit and HTTP tests are written but have not been run (CI only); the 15 routes were checked with smoke requests against a temporary SQLite database.

### Industrial cost accounting: cost flows, variances, activity based costing and inventory valuation (T1-116, `industrial-cost-accounting 2/2`)

13 endpoints under `/api/v1/industrial-accounting`, module `industrial_costing`: `POST driver-matrix/sync`, `GET cost-flows|variances`, `GET|POST abc/pools`, `PUT|DELETE abc/pools/{id}`,
`POST abc/calculations/compute`, `GET abc/calculations|contribution-margin`, `GET wip-valuations`, `POST wip-valuations/generate`, `GET wip-valuations/export` (csv, json, xlsx, pdf). New tables
`abc_activity_pools`, `abc_product_cost_calculations`, `wip_inventory_valuations` (`EnsureCreated`, so an existing database must be recreated). Deviations and limits:

- The driver sync counts the stock movements of the month for `WMS_MOD051` drivers. `MES_MOD061` and `PAYROLL_MOD075` pools keep their volume: there are no shop floor logs or payroll profiles here.
- The administrative overhead (8 %) and the low margin threshold (5 %) are constants (`AbcSettings`), not configuration.
- Generating a valuation replaces every previous line of the period and standard, exported ones included (soft deleted). the previous implementation kept the exported lines and added the new ones, so the schedule counted twice.
- A compute request no longer rewrites the pool rates; they are maintained when a pool is saved or synced.
- The export is marked on the lines (`exported_at`) although it is a `GET` with read access. The PDF is the plain tabular renderer.
- Deleting a pool answers 204. A malformed `run_id` of the reports answers 404.
- Unit and HTTP tests are written but have not been run (CI only); the 13 routes were checked with smoke requests against a temporary SQLite database.

### Budgeting: variance, volumes, dashboard, files and settings (T1-113, `budgeting 3/4`)

13 more routes (42 of 57): variance, volume and price decomposition, version comparison, actual volumes (list, save, delete), dashboard, import template, import,
import history, executive pack and spend control settings (read, change). The 15 spend control routes followed in T1-114. Deviations and unported behaviour:

- Since T1-160b an import row names its project by `project_number`, the project groups of the variance reports carry the project number and name, and the
  `project_id` of an actual volume must be a project of the company.
- `.xls` files are refused by the generic extension message; `.xlsx` and `.csv` are read by own readers (no OpenSpout), only the first sheet, at most 5000 rows.
- Workbooks write inline strings, which Excel never evaluates as formulas, so no formula neutralisation is applied.
- The settings are read and changed on the previous implementation `spend-control/settings` path; the lists use the grid protocol.
- New tables `budget_actual_volumes`, `budget_imports`, `budget_settings` (`EnsureCreated`, so an existing database must be recreated).
- The unit and HTTP tests are written but were not run.

### Budgeting: spend control (T1-114, `budgeting 4/4`)

The last 15 routes (57 of 57) under `/api/v1/budgeting/spend-control`: availability, check, commitments, checks, rules (list, create, update, delete) and override
requests (list, create, show, approve, reject, cancel, history). Requisitions and purchase orders are now checked at creation, submission and approval, and their
commitments follow approval, sending, goods receipt, closing, reopening and cancellation. The executive pack has the rules, commitments and overrides sheets.
Deviations and unported behaviour:

- The `project_id` of a rule or override must be a project of the company (T1-160b); the executive pack still has no project column.
- The commitment sync runs inside the purchasing handlers (no events) and there is no reconcile command: documents approved before this change have no
  commitment, and the other paths that change orders (goods receiving module posting, supplier portal amendments, supplier confirmations, requisition and
  RFQ conversions, call-offs) neither check the budget nor sync.
- A blocked spend is refused with 422 `budget_spend_blocked` on `budget` and is not logged in `checks` (only warnings and overrides are)
  transaction rolls the row back too. The requisition budget gateway of purchasing (`IRequisitionBudgetGateway`) is unchanged and still unconfigured.
- Commitments and override consumption are not serialised with row locks: concurrent approvals can both pass; the override has optimistic concurrency.
- Without an approved budget the currency is the company default; an order in another currency is converted with its own exchange rate, a requisition is not.
- New tables `budget_spend_rules`, `budget_spend_checks`, `budget_commitments`, `budget_overrides` (`EnsureCreated`, so an existing database must be recreated).
- An API smoke run was done; the unit and HTTP tests are written but were not run.

### PLM: item revisions, compliance, where-used and BOM comparison (T1-130, `plm 1/3`)

13 of the 40 routes under `/api/v1/plm`: `dictionary`, `where-used/{itemId}`, `bom-diff` and the 10 `revisions` routes (list, create, show, update, delete,
release, obsolete, compliance read and write, viewer manifest). Deviations and unported behaviour:

- Where-used reports no open production orders: `IPlmOpenProductionOrders` is empty until the production orders implement it.
- The compliance evaluation is a self assessment aid, not a CE, UKCA or OMacch certification.
- At most one revision per item can be `ReleasedForProduction` (unique index): change orders retire the predecessor before releasing the new one.
- the BOM comparison adds up an item used twice on a level and expands it under every parent; only a checklist sent by the user is stored;
  a dossier keeps its code and references when they are not sent again.
- The comparison labels `eBOM (CAD)` and `mBOM` are not translated.
- New tables `plm_item_revisions`, `plm_technical_dossiers` (`EnsureCreated`, so an existing database must be recreated).
- An API smoke run was done; the unit and HTTP tests are written but were not run.

- `quality` part 1 of 6 (slice T1-133, 11 endpoints, module `quality`): non-conformities under `/api/v1/quality/nonconformities`; the route split of the
  other five parts is in `docs/migration-specs/PROGRESS.md`. Gaps against the previous implementation:
  - `production_order_id`, `inspection_plan_id` and `mfg_non_conformance_id` are refused until manufacturing ports those records.
  - The detail returns actions, root cause analyses, evidence and timeline.
  - The report is a plain text PDF. The audit ledger records the domain events, not every created or updated row.
  - The goods receiving "NCR-" reports and the supplier rating source are not linked to these records.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get the new tables.

### PLM: technical documents and CAD imports (T1-131, `plm 2/3`)

15 routes under `/api/v1/plm`: `documents` (list, create, show, update, delete, new version, version download, submit, decide, obsolete),
`documents-compare` and `cad-imports` (list, import, show, commit). A revision with draft or in review documents can no longer be released.

- Files are kept on the file system (`PlmDocumentStorage:Directory`, default `App_Data/plm-documents`), at most 50 MB each; no antivirus scan and no
  encryption at rest. A file written by a request that later rolls back stays on disk.
- The download parameter is `{number}` (the version number); inline previews are served with a sandboxing Content-Security-Policy.
- CAD import: only XML, CSV and STEP `PRODUCT` entities are read (no STEP assembly structure), at most 500 parts and codes of 50 characters, and only the
  first level is written to the manufacturing bill.
- a released or obsolete revision is never changed by an import; an import over an active bill creates a new draft with the CAD components;
  committing twice, or with nothing to commit, is refused with 422.
- Import warnings and the `mBOM` and `eBOM (CAD)` labels are not translated.
- New tables `plm_documents`, `plm_document_versions`, `plm_cad_import_sessions` (`EnsureCreated`, so an existing database must be recreated).
- An API smoke run was done; the unit and HTTP tests are written but were not run.

- `quality` part 2 of 6 (slice T1-134, 15 endpoints): root cause analyses (`nonconformities/{id}/analyses`, `analyses/{analysisId}`) and
  corrective and preventive actions (`capa-actions`) under `/api/v1/quality`. Gaps against the previous implementation:
  - Action status changes are not guarded by a row lock or concurrency token, and numbers are counted per company and year, so concurrent
    requests can conflict (the unique number index rejects the duplicate).
  - Items of 8D lists must be complete on update too.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get `qms_rca_analyses`.

- `quality` part 3 of 6 (slice T1-135, 15 endpoints): evidence (`nonconformities/{id}/evidence`, `capa-actions/{id}/evidence`, `evidence/{evidenceId}`)
  and audits with checklist and findings (`audits`) under `/api/v1/quality`. Gaps and differences against the previous implementation:
  - Files are kept on the file system (`QualityEvidenceStorage:Directory`, default `App_Data/quality-evidence`), at most 10 MB each; no antivirus scan
    and no encryption at rest. Files of removed evidence, or of a request that rolls back, stay on disk.
  - The content type follows the extension; only images and PDF files are checked by signature, and only they can be shown inline.
  - As in the previous implementation, a caption can be changed and an evidence removed after the non-conformity is closed, and cancelling a non-conformity
    leaves its audit finding open.
  - Audit, finding and non-conformity numbers are counted per company and year, so concurrent requests can conflict; audit status changes are not
    guarded by a row lock or concurrency token.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get `qms_evidence`, `qms_audits`, `qms_audit_checklist_items` and `qms_audit_findings`.

### PLM: engineering change orders (T1-132, `plm 3/3`)

The last 12 routes under `/api/v1/plm/change-orders`: list, create, show, update, delete, submit, decide, cancel, implement, advance-stage,
department-signoff and execute-cutover. Stricter than the previous implementation:

- `advance-stage` cannot reach `EcnReleased` (only `implement` and `execute-cutover` release revisions), and reaching `EcrSubmitted` needs an
  affected item or bill.
- A departmental sign-off needs the same right as approving a document (owner, administrator, production, technician or `plm.approve`), needs an
  affected item or bill on a draft, and is also accepted on an already approved order, so that a sequentially approved order can still be cut over.
  The four departments do not approve an order while a sequential approver is pending. One user can sign for all four departments.
- `execute-cutover` refuses an existing target revision that is not a draft or has unapproved documents. Activating the draft bills applies the
  manufacturing approval right. An item can be listed only once per order.
- `approvals_matrix_json` is derived from the sign-off rows. The notice number ends with the last six characters of the order identifier.

Not ported:

- The `plm_phase_out` and `plm_rework_required` flags on the manufacturing item (the item has no custom attributes): the disposition, the stock on
  hand and the rework requirement are only in `cutover_summary_json`.
- Open production orders are not counted at an immediate cutover while `IPlmOpenProductionOrders` is empty.
- New tables `plm_change_orders`, `plm_change_approvals`, `plm_affected_items`, `plm_affected_boms` (`EnsureCreated`, so an existing database must
  be recreated).
- An API smoke run was done; the unit and HTTP tests are written but were not run.


- `quality` part 4 of 6 (slice T1-136, 11 endpoints): customer complaints (`complaints`) under `/api/v1/quality`. Gaps and differences against the previous implementation:
  - `complaints/{id}/root-cause`, `link` and `raise-nonconformity` change no status, a complaint can also be edited after it was answered.
  - recording a root cause is written on the audit ledger (`QMS_COMPLAINT_ROOT_CAUSE_RECORDED`); changing the fields of a complaint is not.
  - Complaint numbers are counted per company and year, so concurrent requests can conflict; status changes are not guarded by a row lock or concurrency token.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get `qms_complaints`.
- `quality` part 5 of 6 (slice T1-137, 13 endpoints): measuring instruments and calibrations (`instruments`, `calibrations/{id}/impact`) and SPC
  characteristics (`spc/characteristics`) under `/api/v1/quality`. Gaps and differences against the previous implementation:
  - The document management system is not ported: `certificate_document_id` is refused; the certificate is identified by `certificate_number`.
  - The day boundaries of the calibration impact are UTC.
  - Codes are checked before saving; two concurrent requests with the same code end in a unique index violation, not a field error.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
    An existing development SQLite database must be recreated to get `qms_instruments`, `qms_calibrations`, `qms_spc_characteristics` and `qms_spc_samples`.
- `quality` part 6 of 6 (slice T1-138, 15 endpoints): SPC samples and control chart, controlled procedures, KPIs and the area 10 dashboard. Gaps and
  differences against the previous implementation:
  - Procedures are decided directly: the Workflow module (`quality_procedure_approval`) is not ported.
  - `document_id` is refused (no document system); the text is the `description`, which is required to submit.
  - The dashboard returns null for first pass yield, completed inspections, inspection cost of poor quality and active 8D until `quality-inspection` is ported.
  - The chart, the KPIs and the dashboard load the rows of the company and compute in memory.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get `qms_procedures`.
- `quality-maintenance` part 5 of 5 (slice T1-146, 10 endpoints): condition rules, readings and KPIs under `/api/v1/qmc`, plus the daily
  maintenance scheduler. Gaps and differences against the previous implementation:
  - The scheduler is a hosted service of the API (04:10 UTC, `QualityMaintenance:ScheduleProcessor:Enabled`), not a command: no manual dry run or
    single tenant option, no cross-instance lock (a plan with an open work order is skipped, but two instances starting together could open two).
  - Readings have no row lock on the rule: two simultaneous critical readings could open two work orders.
  - `kpis/*` answer numbers computed in memory from the rows of the period; `QMC.ALERT.*` label keys are seeded.
- `quality-maintenance` part 4 of 5 (slice T1-145, 12 endpoints): maintenance work orders of the technicians under `/api/v1/qmc/work-orders`.
  Gaps and differences against the previous implementation:
  - No row locks: concurrent transitions of the same work order or task are not serialized.
  - A maintenance plan given to a new work order must belong to its asset (or to no asset), and technicians must be members of the company.
  - As in the asset module, only a scheduled work order starts, and work orders are locked by no approval workflow.
  - An unknown `status` or `kind` filter returns no rows instead of a validation error; the board stops at 500 work orders.
  - Unit and HTTP tests are written but have not been run (CI only); the endpoints were checked with smoke requests against a temporary SQLite database.
- `quality-maintenance` part 3 of 5 (slice T1-144, 14 endpoints): effectiveness check, sign-off and cancellation of 8D reports, plant assets and
  maintenance plans under `/api/v1/qmc`. Gaps and differences against the previous implementation:
  - Conditions rules and readings have tables and are read by the asset history and readings, but nothing writes them until T1-146.
  - Work orders are only created from plans here; their routes, technicians and the refresh of the operational status come with T1-145 and T1-146.
  - Plans are those of the asset module: its checklist of plain titles is read, this module writes `{title, required, sort}` objects.
  - A new plan without maintenance type takes its strategy; the meter code of a plan accepts upper case, dots and dashes, which the asset module rejects.
  - Disposed assets can still be profiled and metered.
  - Records are not locked for concurrent changes.
  - Tests are written but not run (CI only), coverage is not measured; smoke requests were made against a temporary SQLite database. An existing
    development database must be recreated to get the new tables.
- `quality-maintenance` part 1 of 5 (slice T1-142, 14 endpoints, module `quality_maintenance`): inspection plans, inspections and calibration status under
  `/api/v1/qmc`. Gaps and differences against the previous implementation:
  - `production_order_id` is stored but not checked against the production orders; the plans are independent of the manufacturing and
    quality-inspection plans.
  - Sampling method, AQL level and sample size are recorded only: no sample size is computed or enforced.
  - Inspections and plans are not locked for concurrent changes; the unique numbers and codes are enforced by the database.
  - the previous implementation list filters apply together with the grid parameters; the pages use the shared grid envelope.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the `qmc_` tables.
- `quality-maintenance` part 2 of 5 (slice T1-143, 15 endpoints): non-conformities with their details and 8D reports under `/api/v1/qmc`. Gaps and
  differences against the previous implementation:
  - `evidence_document_id` is stored but not checked against the document archive.
  - `product_id` must be a catalog product; on creation it is also written to the non-conformity with lot and due date, later changes stay in the details.
  - The text limits follow the quality module (title 190, long texts 4000 characters), which are stricter than some the previous implementation limits.
  - The extended status also follows the `containment`, `rca_in_progress` and `verification` statuses of the quality module, which the previous implementation does not have.
  - Reports and actions are not locked for concurrent changes.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the new tables and columns.
- `projects` part 1 of 10 (slice T1-151, 15 endpoints): project master data, lifecycle, audit trail and tasks under `/api/v1/projects`; PROGRESS.md
  lists the routes of parts 2 to 10. Gaps and differences against the previous implementation:
  - `portfolio_id` is refused: there is no server portfolio table (T1-161). `cost_center_id` must be a cost center of the company (the previous implementation only
    checks the format).
  - Single projects carry no `financial_summary` yet and none is created with the project (T1-154).
  - Time and costs cannot be booked yet, so deleting a draft project or a task and changing the recognition method are not refused for bookings
    (T1-154 and T1-156 must add the guards).
  - No domain events are published (created, started, paused, resumed) and CUP/CIG codes are not propagated to purchase orders (they have no such
    fields).
  - Projects are not locked for concurrent changes (the previous implementation locked the rows).
  - T1-160b wired the project references of the other modules to the `prj_` tables (`IProjectLookup`): `project_id` of production orders (now stored and
    returned), budget lines, actual volumes, rules and overrides, import rows (`project_number`), asset transfers, assignments and allocations, purchase
    requisitions (header and lines), purchase orders (header, lines and call-offs), analytical centers, derivation rules and entry lines, and journal
    lines. An unknown project (or one of another company) is refused with a 422. Asset maintenance and the recurring journal templates carry no project in
    the previous implementation, so nothing was wired there.
  - The offline desktop portfolio (`Domain.Entities.Project`) is separate from these tables and unchanged.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the `prj_` tables.
- `projects` part 2 of 10 (slice T1-152, 15 endpoints): task links and assignments, milestones, task Gantt, critical path, schedule baseline and
  WBS nodes. Gaps and differences against the previous implementation:
  - No domain events are published (milestone completed, WBS schedule recalculated).
  - A WBS tree rolls up only the progress of the project; planned and actual hours, cost and revenue are not stored on the project.
  - A summary node weighs its progress by planned hours, otherwise by a plain average.
  - A node without dates keeps none; deletions answer 204.
  - Task schedule: critical tasks with the same early start have no defined order.
  - Tests are written but not run (CI only); an existing development database must be recreated to get the new tables and column.

- `cmms` part 1 of 4 (slice T1-147, 11 endpoints, module `cmms`): asset registry, meters and telemetry under `/api/v1/cmms/assets` and
  `/api/v1/cmms/telemetry`. Gaps and differences:
  - There is no second asset table: the registry is the managed assets of the asset module with the plant profile of quality and maintenance plus
    `cmms_asset_details`, so capitalized assets appear too and disposed, sold, retired and closed ones are left out. Assets registered here get the
    automatically created `CMMS` asset category and are not depreciable.
  - `path` and `depth` are computed from the parent links; lists are ordered by code, not by path.
  - `operational_status` and `criticality` share the plant profile: `degraded` shows as `active`, `breakdown` as `in_maintenance`, and maintenance
    work orders may overwrite `standby`.
  - Deleting is also refused for assets with maintenance plans or condition rules and for assets in the fixed asset register.
  - Readings keep 2 decimals and share `eam_asset_meter_readings` (new columns `delta` and `external_reference`).
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the new table and columns.

- `projects` part 3 of 10 (slice T1-153, 15 endpoints): WBS links, critical path recalculation, Kanban, WBS baselines and variance, portfolio,
  templates, creation from a template and resources; the Gantt chart now carries the WBS. Gaps and differences against the previous implementation:
  - Project portfolios do not exist yet: a `portfolio_id` filter matches nothing and the rows carry no portfolio.
  - No domain events are published (baseline captured, schedule recalculated).
  - `cpm/recalculate` moves leaf dates only when the project has `auto_schedule` on.
  - Planned and actual figures of the portfolio and of baselines are summed from the top level WBS nodes.
  - The weekly capacity is a column of the resource (no separate capacity profile, calendars or allocations).
  - Template links must join leaf nodes and are checked when the template is saved; a structure error is reported on `structure` only.
  - KPI money and hours are numbers, not fixed two-decimal strings.
  - Tests are written but not run (CI only); an existing development database must be recreated to get the three new tables.

- `cmms` part 2 of 4 (slice T1-148, 14 endpoints): maintenance plans and spare parts. Gaps and differences:
  - Plans are the shared maintenance plans, so plans of the asset and quality modules appear too, and the daily quality and maintenance scheduler also
    raises work orders for CMMS plans when both modules are used. Plans are also evaluated by the daily CMMS run.
  - A completion recorded by another module advances the next date by an approximate number of days (30 per month, 365 per year).
  - Work orders are numbered `MWO-...`; `normal` and `emergency` priorities are stored as `medium` and `critical`, and an
    emergency one stops the asset. The answer of `generate` and `evaluate` is a reduced work order (read the full one on `work-orders/{id}`).
  - A cycle whose work order was cancelled is not generated again by the evaluation; `generate` still works.
  - Spare part stock is the warehouse stock of the stock items linked to the product; the `health` filter reads every part before paging.
  - Plan and spare part lists do not offer the previous implementation column sorting beyond the grid columns declared here.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the new tables.

- `cmms` part 4 of 4 (slice T1-150, 10 endpoints): reorder requests, reliability and cost reports, asset summary and the daily run. The module is
  complete. Gaps and differences:
  - Reorder notifications are only logged (no server notification store); the previous implementation notifies the managers.
  - Stock movements of other modules do not trigger the reorder check; the daily run, `reorder-requests/evaluate` and work order consumption do.
  - Requests are numbered `RR-date-random`; one pending request per product is not enforced by an index, so
    simultaneous checks could raise two.
  - The daily run evaluates only the plans that have CMMS data; `plans/evaluate` and meter readings still evaluate every maintenance plan.
  - Reports are computed in memory from the shared work orders; disposed and retired assets are left out, periods are in UTC.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the new table.

- `projects` part 4 of 10 (slice T1-154, 15 endpoints): budget with baseline, approval and rejection, job costs, expenses, change orders and
  financial summary; booked costs block project and task deletion and freeze the recognition method. Gaps and differences against the previous implementation:
  - No approval workflow routing (budget, change order and expense never become `pending_approval`) and no domain events (budget exceeded,
    expense approved).
  - Open purchase orders of the project (header `project_id`) are the commitments since T1-160b. Sales invoices carry the project since T1-159 (`project_id`, `project_milestone_id`): the invoiced revenue of the financial summary is fed by the billing engine (see the `projects` part 9 section).
  - Approvals post to the general ledger synchronously (expense 5200/2100, work in progress 1250/5900 when a recognition method is set) dated on
    the incurred date, so they are refused without an open fiscal period.
  - Concurrent decisions of the same budget, expense or change order are not locked.
  - Money is returned as numbers; only a draft budget can be approved or rejected.
  - Tests are written but not run (CI only); an existing development database must be recreated to get the eight new tables.

- `cmms` part 3 of 4 (slice T1-149, 14 endpoints): work orders under `/api/v1/cmms/work-orders`. Gaps and differences:
  - Work orders are the shared maintenance work orders, so those of the asset and quality modules are listed too, and the other modules see CMMS ones.
    Draft and open read as `scheduled` there, and `closed` reads as `verified`.
  - `technician_id` is a company member (no field service technician table); the labour rate is the hourly cost of the employee linked to that user, else
    `Cmms:DefaultHourlyLaborRate` (default 0).
  - A corrective order takes the asset out of service in the register from its creation (drafts excepted), as in the asset module; the CMMS status
    becomes `in_maintenance` while an order is in progress.
  - Consuming a part issues stock through the asset module at the current cost price of the product, not the price stored when the part was planned.
    A consumption runs the reorder check of the product.
  - `failure_mode` is limited to 60 characters, `description`, `symptom` and notes to 5000.
  - Tests are written but not run (CI only); smoke requests were made against a temporary SQLite database. An existing development database must be
    recreated to get the new table and columns.

- `projects` part 5 of 10 (slice T1-155, 15 endpoints under `/api/v1/projects/timesheets`): pickers, weekly grid (read, save, copy previous week),
  submission, line manager and project manager approvals, rejection, lock, attendance reconciliation, billing queue and approval inbox. A week approved
  on both levels books the labour cost of every entry. Gaps and differences against the previous implementation:
  - No service desk tickets yet: a row naming `ticket_id` is refused and the pickers list none.
  - Expense reports reach the approval inbox and the billing queue since T1-157.
  - Rate cards can be listed and created since T1-156 and deleted since T1-157.
  - No approval workflow routing, domain events or discrepancy notification to human resources.
  - Attendance is read from the time clock since T1-182 (`IAttendanceHoursSource` adds up the punches and the daily records of human resources). The
    working time regime and public holidays follow the company country (no canton per person).
  - Concurrent decisions on the same week are not locked.
  - Tests are written but not run (CI only); an existing development database must be recreated to get the three new tables.

- `project-portfolio` part 1 of 2 (slice T1-161, 9 endpoints under `/api/v1/project-portfolio`): portfolio overview, create, templates,
  instantiate, Gantt tree, change, delete, baseline capture and variance. The other 8 (WBS nodes, dependencies, CPM recalculation) are T1-162.
  Gaps and differences against the previous implementation:
  - Own tables (`pfl_*`), separate from the `projects` module (`prj_*`).
  - The overview is paged (100 per page, figures over the whole filtered selection in `data.kpis`); so is the template list.
  - CUP and CIG are stored but not propagated to purchase orders or invoices: they carry no project link here.
  - The end date is checked against the stored start date also on a partial change. A deleted project frees its code.
  - The Angular client still calls `/api/v1/projects` for these screens; it must move to `/api/v1/project-portfolio`.
  - Concurrent baseline captures are not serialized (the unique number index refuses the second one).
  - Tests are written but not run (CI only); an existing development database must be recreated to get the four new tables.

- `resource-planning` part 2 of 2 (slice T1-164, the other 11 routes under `/api/v1/resource-planning`, module `resource_planning`, write level for mutating routes): `GET|POST allocations`, `DELETE allocations/{id}`, `GET allocations/{id}/actuals`,
  `POST allocations/{id}/convert-to-hard`, `POST allocations/{id}/rebalance`, `POST candidates/search`, `GET capacity/heatmap`, `GET capacity/snapshots`, `POST capacity/snapshots/recalculate` and `GET reports/billable-utilization`.
  New tables `rp_resource_allocations` and `rp_resource_capacity_snapshots` (EF model, `EnsureCreated`; no migration). The capacity engine (`RpCapacityCalculator`, `RpLoadGrid`, `RpSaturation`) is pure decimal arithmetic; the
  overload flags of the allocations and the weekly snapshots are refreshed after every write. Differences against the previous implementation and limits:
  - The approved leave is not read (the HR leave requests and the leave management module are not migrated): nobody is on leave until an `IRpLeaveSource` implementation replaces `RpNoLeaveSource`. The calculator already spreads whole-day and hourly leave.
  - The CRM opportunities are not migrated: `crm_opportunity_id` is stored as sent, without checking that the opportunity exists or is open, and `crm_opportunity_name` is always null.
  - Safety certificates (HSE, HR training register) are not migrated: a skill that requires a certificate blocks a candidate with `certificate_missing` unless `require_valid_certificates` is false, and raises a `certificate_missing` warning when booked.
  - Timesheet actuals read the project time entries (`prj_timesheets`) of the user linked to the employee, matched on the project and on the node (`wbs_node_id` or `task_id`); rejected entries are excluded. An employee without a user account has no actuals. The WBS node of an allocation is a task of the project.
  - Business rule failures answer 422 with the stable code in `code` (`rp_overload`, `rp_no_working_days`, `rp_project_not_allocatable`, `rp_wbs_node_not_in_project`, `rp_already_hard_committed`, ...) translated through the problem catalogue; the warnings and blockers of a booking or a candidate keep the previous implementation (`skill_missing`, `proficiency_too_low`, `skill_expired`, `certificate_missing`, `insufficient_availability`).
  - The allocation and snapshot lists are paged (200 rows by default) and accept several `employee_id` values; the heatmap, snapshots, report and candidate search refuse a window longer than 1100 days. The billable utilization target (75 %) and tolerance (5 points) are constants, not configuration.
  - Reading the billable utilization report refreshes the snapshots of the window, although the route needs only read access. Concurrent writes on the same employee are not serialized.
  - Tests are written but not run (CI only); an existing development database must be recreated to get the two new tables.

- `project-portfolio` part 2 of 2 (slice T1-162, 8 endpoints, which completes the 17 routes of the module): `POST {id}/wbs-nodes`,
  `PUT|DELETE {id}/wbs-nodes/{nodeId}`, `POST {id}/wbs-nodes/{nodeId}/move`, `POST {id}/dependencies`, `PUT|DELETE {id}/dependencies/{dependencyId}`,
  `POST {id}/recalculate-cpm`. Differences against the previous implementation and limits:
  - A parent below the node itself, a second link between the same two nodes and an end date before the stored start date are refused with 422.
  - A move without `parent_node_id` puts the node at the top level; it rolls up but does not recalculate the critical path.
  - Summed values of a parent are overwritten by the roll-up; a node that loses its last child keeps the last sums.
  - The critical path counts day offsets from the durations (not from the dates) and takes parent nodes into account like any other node.
  - Concurrent changes of one plan are not serialized (two opposite links sent at the same time could both be stored).
  - Tests are written but not run (CI only).

- `projects` part 6 of 10 (slice T1-156, 15 endpoints): hours logged one by one (`{id}/timesheets`, `timesheets/{id}` with submit, approve, reject), the
  live timer (`timesheets/timer`) and `rate-cards` (list, create). Projects, tasks and WBS nodes with logged hours can no longer be deleted.
  Gaps and differences against the previous implementation:
  - A submitted, approved or locked week takes no new or changed hours, also through these routes and the timer.
  - An entry submitted on its own leaves the weekly sheet and is decided only by the single-entry routes (it is not in the approval inbox); an entry
    submitted with its week can only be decided in the weekly approvals. The grid cell shows the sum of both and cannot go below the separate hours.
  - A single entry rejected after its week was submitted stays blocked until the week is open again.
  - No service desk tickets yet: a timer naming `ticket_id` is refused.
  - The timer day is the UTC date of the stop; a timer running past midnight is booked on the day it is stopped.
  - As in the previous implementation, rate cards (with cost rates) and project hours are readable by every member with read access to the module.
  - No domain event on approval; concurrent starts of a timer are stopped only by the unique index.
  - Tests are written but not run (CI only); an existing development database must be recreated (new table `prj_active_timers`, new column
    `prj_timesheets.overtime_hours`).

- `resource-planning` part 1 of 2 (slice T1-163, 15 of the 26 routes under `/api/v1/resource-planning`, module `resource_planning`, write level for mutating routes): the skill taxonomy
  (`GET|POST skills`, `PUT|DELETE skills/{id}`), the skill matrix (`GET|POST employee-skill-profiles`, `PUT|DELETE employee-skill-profiles/{id}`), `GET resources`, `GET|PUT utilization-targets`,
  `GET holidays` and `GET|POST local-holidays`, `DELETE local-holidays/{id}`. The other 11 (allocations, candidate search, capacity heatmap and snapshots, billable utilization) are T1-164.
  New tables `rp_skills`, `rp_employee_skill_profiles`, `rp_local_holidays`, `rp_utilization_targets` (EF model, `EnsureCreated`; no migration). Differences against the previous implementation and limits:
  - The certificate a skill requires is not read from a register (the HSE module and the HR training register are not migrated): a profile of such a skill reports `certification_status` `missing`, any other `not_required`.
  - The Swiss holidays come from the built-in calendar and the recorded local holidays only; the `time_public_holidays` overrides of the time tracking module are not read. The Italian calendar adds the province patron and the municipal patron saints of 24 larger municipalities.
  - The working location of a resource comes from `metadata.work_location` of the employee, else the tenant country (Ticino for Switzerland); the time recording profile canton is not read. The weekdays come from `terms.work_weekdays` of the contract, else Monday to Friday.
  - `GET resources` exposes `hourly_cost` to every reader of the module.
  - Lists are paged (200 rows by default, `page` and `per_page`) instead of unbounded; deletes answer 204. A deleted skill or profile frees its unique key by soft deletion, so recreating it gives a new identifier instead of restoring the old row.
  - Local holidays of a day that does not exist in the month (30 February) are stored and ignored; the unique check of a skill name is exact (case sensitive). Concurrent writes of the same skill or target pair are not serialized (the unique index refuses the second skill).
  - Tests are written but not run (CI only); an existing development database must be recreated to get the four new tables.

- `projects` part 7 of 10 (slice T1-157, 15 endpoints): expense reports (`expenses/reports`: list, create, show, update, delete, submit, approve, reject,
  mark-paid, receipt upload and download), `DELETE rate-cards/{id}`, `GET resource-capacity`, `POST {id}/recalculate-evm` and `GET {id}/evm-snapshots`.
  Approving a report books every line as an approved `expense` cost of its project (company currency, source `project_expense_item`), posts the
  reimbursable lines to 5200 / 2100 like the single expenses of T1-154, and releases the billable lines (`billing_status` `ReadyToBill`): they appear in
  `timesheets/unbilled` (`expense_amount` per group, `totals.expenses`, entries of `type` `expense`) until the invoice of their cost entry exists, and the
  submitted reports of the people a line manager manages are in `approvals/inbox` (`line_manager.expense_reports`). Gaps and differences against the previous implementation:
  - No approval workflow routing and no domain events (`ExpenseReportApproved`, `ProjectBillableHoursReady`, `ProjectMarginCalculated`,
    `ProjectEvmSnapshotComputed`); reports are decided only through the approve and reject routes.
  - A report that is not the caller's gets 403, but an own report that is submitted, approved or paid answers 409 to update, upload and submit
   ; delete answers 409 unless the report is a draft.
  - A line in another currency than its report must state its `exchange_rate`. Approval converts the report currency to the
    company currency with the latest reference rate on or before the day of each line, direct or inverse; without one the approval is refused with 422.
  - Report totals and the billing queue add up amounts in the currency of the report without converting between reports
    does not look at the currency of the project.
  - Receipts (jpg, png, webp or pdf up to 10 MB, checked by content) are kept on the local disk (`ProjectExpenseReceiptStorage:Directory`, default
    `App_Data/project-expense-receipts`; no S3 disk) and the storage path is not returned (`receipt_name` and `receipt_url` are).
  - Deleting a project or a WBS node refuses while expense lines point at it, drafts included.
  - `resource-capacity` spreads the hours over Monday to Friday between the planned dates of open tasks (no project calendar or public holidays), orders
    people by name and is readable by every member with read access to the module.
  - `recalculate-evm` computes BAC (approved budget, else the latest baseline), PV, EV, AC, CPI, SPI, EAC, ETC and VAC, updates the financial summary and the
    health of the project and keeps one snapshot per day in the new table `prj_evm_snapshots`. The WBS breakdown, manual ETC, alerts and the financial
    snapshots of Mod 082 belong to T1-158.
  - Not covered by the smoke run: the line manager path (needs employee records), the foreign currency approval and the rights of plain members (covered
    by the HTTP tests only).
  - Tests are written but not run (CI only); an existing development database must be recreated (new tables `prj_expense_reports`, `prj_expense_items`
    and `prj_evm_snapshots`).

- `projects` part 8 of 10 (slice T1-158, 15 endpoints): profitability and earned value of Mod 082 (`GET evm/scurve`, `POST evm/overhead-allocations`,
  `POST {id}/evm/compute`, `GET {id}/evm/snapshots|wbs-breakdown|waterfall|ledger`, `PUT {id}/evm/etc`) and the control tower (`GET {id}/control-tower`,
  `GET {id}/evm/s-curve`, `POST {id}/evm/wip-valuation`, `POST {id}/po-budget-check`, `POST {id}/derogations/{derogationId}/approve|convert-change-order`,
  `PATCH {id}/wbs-lines/{lineId}/etc`). New tables `prj_cost_ledger_entries`, `prj_financial_snapshots`, `prj_etc_overrides`, `prj_evm_alert_states`,
  `prj_baseline_budgets`, `prj_baseline_wbs_cost_lines`, `prj_cost_commitments`, `prj_wip_valuations` and `prj_po_budget_derogations` (`EnsureCreated`, so an
  existing development database must be recreated). Two parallel earned value computations exist
  (`recalculate-evm`, `evm-snapshots`, health red below 0.85 and yellow below 0.95) and the Mod 082 snapshots of this slice (CPI or SPI below 0.90 raises an
  alert, traffic lights green from 1.00, amber from 0.90). Differences against the previous implementation and gaps:
  - The cost ledger is rebuilt on every `evm/compute`: every approved cost entry is one actual line on its task (source by cost category: labour is
    `TimesheetLabor`, expense `EmployeeExpense`, material `WarehouseMaterialIssue`, the rest `VendorInvoice`) and every purchase order of the project is one
    committed line holding the quantity still to receive (orders approved, sent, confirmed or partially received; zero for the others). Amounts are converted to
    the company currency with the latest reference rate on or before the posting day, direct or inverse, and 1 when none is known. There is no
    closed flag on order lines, so a line counts as open until fully received.
  - The recognized revenue of the snapshots is read from the financial summary, which the .NET code does not feed yet (no revenue recognition and no billed
    revenue), so the gross margin of a snapshot is minus the cost until those arrive; the statutory side of `reconciliation` (cumulative revenue and cost,
    `cost_difference`, `is_reconciled`) is therefore 0.0000, null and false. `standard` is OIC 23 for Italy and Swiss GAAP FER 22 for Switzerland.
  - Threshold alerts are stored (`prj_evm_alert_states`) and notified once per breach, but the notification only goes to the log
    (`LoggingProjectEvmAlertNotifier`): there is no Notification Engine, no domain event (`ProjectEvmSnapshotComputed`) and no approval workflow.
  - `evm/overhead-allocations` needs a manager of the company and a cost centre of the controlling module (`controlling/cost-centers`); `labor_hours` sums
    the approved time entries of the period, `direct_cost` the approved cost entries; without `project_ids` the projects that are neither draft, closed nor
    cancelled take part; each allocation recomputes the snapshot of its project. Candidates are ordered by project number, so the rounding difference goes to
    the last one.
  - `evm/scurve` accepts `project_ids` and `project_ids[]` (up to 200, each an existing project), `granularity` day, week (ending Sunday) or month and a
    `from` / `to` window; the budget at completion and the forecast of the latest snapshots are added up.
  - Control tower: no route creates baseline budgets, baseline WBS cost lines or cost commitments, in the previous implementation as here (they are fed by the budgeting and
    purchasing modules, not migrated), so the tower is empty until another module writes them; `wbs_node_id` of those tables is a free identifier. The
    estimate to complete of a line is its manual value, else the revised budget not yet exposed; the estimate at completion is exposure plus estimate.
  - `po-budget-check` needs write access to the module; a blocked order answers 422 with
    `success` false and the derogation stays. Deviation: only a pending derogation can be approved (409 otherwise) and a derogation converts only once (409
    otherwise), because converting twice would add the overrun twice to the budget. `convert-change-order` adds the overrun to the approved variations of the
    baseline line and stores a new change order reference, but, creates no change order (the change orders of T1-153 are not touched).
  - `PATCH wbs-lines/{lineId}/etc` refuses a line of another project and requires the `manual_etc_override` field
   ; null clears it.
  - `evm/wip-valuation` proposes the journal lines in `tax_schedule_payload` (preview, not certified: no Swissdec or tax filing) but posts nothing; the
    default is a contract longer than a year. The SPI and CPI of the valuation are 1 while their divisor is zero.
  - Smoke run done on SQLite (OpenAPI, dependency injection validation and the main flows); not covered: the foreign currency conversion of the ledger, the
    purchase order commitments (covered by the HTTP tests only) and the alerts of a node.
  - Tests are written but not run (CI only).

- `projects` part 9 of 10 (slice T1-159, 15 endpoints, module "projects"): billing engine of Mod 081 (`GET|PUT {id}/billing-contract`, `POST {id}/billing-contract/status`,
  `GET {id}/billing/unbilled-summary`, `GET|POST {id}/billing/contract/time-and-materials`, `POST {id}/billing/contract/milestones/{milestoneId}`,
  `GET|POST {id}/sal-certificates`, `POST {id}/sal-certificates/{salId}/submit|approve-and-invoice|cancel`, `GET {id}/retention`, `POST {id}/retention/release`,
  `GET {id}/billing-events`). New tables `prj_billing_contracts`, `prj_sal_certificates`, `prj_billing_events`, `prj_retention_ledger_entries` and two columns of the
  sales invoice (`ProjectId`, `ProjectMilestoneId`, set by `Invoice.LinkProject`, no foreign key to keep the sales module independent of projects; an existing
  development database must be recreated, no EF migration is generated). Gaps and differences against the previous implementation:
  - Every write needs a manager of the company or the project manager (as `authorize('manage')`). A project has at most one contract: `PUT` creates it as a draft,
    an update must send `expected_version` (409 `prj_billing_version_conflict` otherwise) and a closed contract is frozen; fields not sent keep their value, null clears
    them, except the currency, jurisdiction and value which fall back to the existing contract and then to the project. Statuses move draft -> active -> on_hold /
    completed -> closed (a completed contract can be reopened); a contract billed by progress cannot be activated without a value.
  - Invoices are issued by the sales invoice engine (`InvoiceIssuer`, as the recurring contracts and the billing plans do), so they are numbered and posted at once
    (status `posted`, dated today on the calendar of the company, due after 30 days) instead of being left as drafts; there is no delete of a draft that
    would release the hours (an invoice is cancelled with a credit note). The invoice takes the jurisdiction of the contract (no split payment, no reverse charge) and an
    Italian one with a contract reference, CIG or CUP carries them in the contract block (`DatiContratto`). Not ported: the `DatiSAL` block (`RiferimentoFase`) and the
    chunked `Causale` of the previous implementation (`sdi_extra`), so the SAL number is only in the notes and the progress line. The wording is Italian for Italian contracts (always
    it-IT) and follows the request language for Swiss ones (translation keys `prj.billing.*`, English fallback).
  - Time and materials: the sources are the hours of the billing queue of T1-155 (`BillingStatus` ReadyToBill, billable, not invoiced) and the approved billable costs other
    than labour (which include the approved lines of expense reports of T1-157), up to `up_to_date` (default today). Hours are grouped by person and rate, at the rate card of
    the contract when it has one, costs carry the markup, the cap cuts the lines in order and what it cuts is waived (the sources of a cut line count as billed). Sources
    are marked invoiced (`Billed`) and a `time_and_materials` billing event is recorded. the previous implementation counted a source as unbilled again when its invoice was deleted: here
    invoices are not deleted.
  - Prepaid retainer (bank of hours, top-ups, consumption, balance and low balance alert; routes `retainer`, not in this slice) is not ported: the models `prepaid_retainer`
    and `hybrid` are accepted and bill like time and materials, `retainer_covered_hours` is always 0.
  - Milestones: the contract must bill milestones (`fixed_milestone`, `hybrid`); the amount is the billing amount of the milestone, else its percentage of the contract value
    of the project; the invoice is in the currency of the project and the retention of the contract is withheld on its net amount. The milestone routes of
    `ProjectBillingController` without contract (`billing/milestones/{id}`, `billing/time-and-materials`) are not part of this slice.
  - SAL certificates: one is open at a time (draft, pending approval or approved), the previous figures are those of the last live certificate, so the number of a certificate
    that follows a cancelled one repeats the number of the cancelled one. `approve-and-invoice` works on a draft too. The advance is recouped in proportion and
    entirely by the final certificate (100%, which completes the contract), the retention is the stated one or 0.5 % for an Italian contract with a CIG (art. 11 c. 6 D.Lgs.
    36/2023), withheld at invoicing (`prj_retention_ledger_entries`). The retention ledger posts nothing to the general ledger and publishes no event
    (`ProjectRetentionPostingReady`, `ProjectRetentionReleased`, `ProjectBillingReady` have no consumer here): moving the amount between trade receivable and retention
    receivable is not done. Release follows the rule of the contract (`on_acceptance` needs `acceptance_confirmed`, `on_warranty_expiry` a date on or after the end of the
    warranty, `on_milestone` a completed milestone of the project named in `milestone_id`) and records a settled event, no invoice.
  - `billing/unbilled-summary`: `latest_wip_run` is the latest valuation of T1-158 (`as_of_date`, `poc_pct`, accrued asset, deferred revenue, standard, nature), because the
    WIP run table of the previous implementation (`recognized_revenue_to_date`, `billed_to_date`) does not exist here. Billed revenue is the net amount of the posted invoices of the project
    less its credit notes; `draft_billing` is the net of the invoices still in draft (none are created by this engine). Since T1-159 the rollup of the financial summary (cost
    bookings and every billing of this slice) also stores this amount as `total_invoiced_revenue`; invoices of the sales module are linked to a project only by this engine
    (no sales route sets `project_id`).
  - A project that has a billing contract cannot be deleted (409 `prj_project_has_billing`). Money is returned as numbers. There are no row locks: the contract has its version,
    the certificates, the retention and the billing queue do not (two concurrent billings of the same hours are not excluded).
  - Smoke run done on SQLite (schema creation, dependency injection validation, OpenAPI and the main flows); tests are written but not run (CI only).

- `projects` part 10 of 10 (slice T1-160, 14 endpoints, module "projects"): prepaid retainer, work in progress, revenue recognition, contract-less billing, reports and closure
  (`GET {id}/retainer`, `POST {id}/retainer/top-up|consume`, `GET|POST wip-valuations`, `POST {id}/wip-valuations`, `POST {id}/billing/milestones/{milestoneId}`,
  `POST {id}/billing/time-and-materials`, `GET|POST {id}/revenue-recognitions`, `GET {id}/forecast`, `GET {id}/profitability`, `GET {id}/closure-checks`,
  `POST {id}/close`). New tables `prj_retainer_ledger_entries`, `prj_revenue_recognitions`, `prj_wip_valuation_runs`; new columns
  `prj_billing_contracts.low_balance_alerted_at` and `prj_projects.closed_by`. There is no EF migration: recreate the development database. Gaps and deviations:
  - Retainer: top-up and consume need a `prepaid_retainer` or `hybrid` contract (409 `prj_billing_not_a_retainer_contract`); `GET retainer` answers for any contract.
    Consumption burns the queued hours that are not consumed yet (idempotent per time entry); the hours it burns leave the unbilled value, the time and
    materials preview and the closure check. T&M drafting on a retainer contract burns the bank first. The low balance alert is only recorded on the contract
    (`low_balance_alerted_at`): no notification event or consumer exists. Consumption does not check that the project is open.
  - Contract-less billing (`billing/milestones/{id}`, `billing/time-and-materials`): deviation, they answer 409 `prj_billing_contract_exists` when the project has a
    billing contract (cap, retention and retainer apply only through the contract routes of T1-159); without a contract the wording follows the project currency.
  - WIP valuation: cost to cost, completed contract and milestone progress (OIC 23 / Swiss GAAP FER 22 labels), idempotent per project and period end (a replay
    returns the run and posts nothing); the expected-loss provision change is posted against the previous run. The batch route skips a project that cannot be
    valued and reports it in `skipped` (the reason is the English exception message, not translated). The run needs an open fiscal period (422 otherwise).
  - Revenue recognition: the date must not be in the future on `revenue-recognitions` only (not on the WIP run); the recognition posts to the ledger through
    `ProjectLedgerPoster` (accounts 1150, 4000, 5000, 1250; provision 6860 and 2680), idempotent per source, so it also needs a fiscal period. The unbilled summary now
    reads the WIP runs and the recognised revenue.
  - Closure: the checks block on open or pending timesheets and expenses, unbilled time and materials or milestones, draft invoices and unbilled recognised revenue;
    closing books the final settlement (release of the WIP and of the contract asset), sets `ClosedAt` and `ClosedBy` and writes the status history and the audit
    entry. Not ported: the closure approval workflow (`pending_closure`) and the `ProjectClosedEvent` consumers. Open commitments are the value still to receive on the open
    purchase orders of the project (T1-160b); the same figure feeds the forecast and the profitability report. The budget report by category keeps `committed` at 0
    because purchase orders carry no cost category.
  - Retention ledger posting to the general ledger is still not done (see T1-159). Tests are written but not run (CI only). Smoke run done on SQLite (schema creation, dependency injection validation and the 14 routes); not covered: the ledger posting of a recognition, a WIP run and a closure with recognised revenue (the smoke database has no fiscal year) and a successful milestone invoice.

### Customer portal: magic-link access, auth, branding, delivery notes, invoices and checkout (T2-1, `app-portal 1/3`)

12 of the 34 routes under `/api/v1/portal`: `GET /access/{token}`, `GET /appointments/{token}`, `GET /attachments/{token}/{attachment}`, `POST /auth/{request-link,verify,logout}`, `GET /branding`, `GET /delivery-notes`, `GET /delivery-notes/{id}/pdf`, `GET /invoices`, `GET /invoices/{id}` and `POST /invoices/{id}/checkout`. New tables `portal_activity_logs`, `appointments`, `attachments`, `portal_tickets`, `portal_service_reports`, `payment_links` and new columns on `portal_access_tokens` (`otp_hash`, `otp_expires_at`, `otp_attempts`) and `contacts` (`portal_consent_at`); there is no EF migration yet, so an existing development database must be recreated. Gaps and deviations:

- `IPortalMailer` defaults to `LoggingPortalMailer` (logs dispatch without exposing secrets and discards the email until an SMTP/provider transport is wired).
- `POST /api/v1/portal/invoices/{id}/checkout` uses the built-in `local` payment link provider (`PortalPaymentLink`); external payment gateway drivers (e.g. Stripe) and their webhook settlement are not ported yet.
- Unit and HTTP integration tests are written (and `PortalBrandingResolver` / `PortalTokenService` are registered in `CrossTenantReaderUsageTests`) but have not been run locally (CI only). Remaining 22 routes (`GET /invoices/{id}/pdf` onward) belong to T2-2 and T2-3.

### Customer portal: invoice downloads, dashboard, orders and quotes (T2-2, `app-portal 2/3`)

Next 12 of the 34 routes under `/api/v1/portal`: `GET /invoices/{id}/pdf`, `GET /invoices/{id}/xml`, `GET /invoices/{token}`, `GET /invoices/{token}/{id}/pdf`, `GET /me`, `GET /orders`, `GET /orders/{id}`, `GET /quotes`, `GET /quotes/{id}`, `POST /quotes/{id}/approve`, `GET /quotes/{id}/pdf` and `POST /quotes/{id}/reject`. Gaps and deviations:

- `POST /api/v1/portal/quotes/{id}/approve` and `/reject` update quote status, signature fields and notes and write `PortalActivityLog` entries; staff notification jobs/events (`QuoteApprovedByCustomer`, `QuoteRejectedByCustomer`, `NotifyQuoteStatusChangedJob`) are not wired yet.
- `GET /api/v1/portal/invoices/{id}/xml` reads `SdiInvoiceMetadata.XmlContent` and returns 404 (`portal.errors.xml_not_available`) when no XML has been generated/stored yet.
- Unit (`PortalDashboardAndOrdersTests`, `PortalQuotesAndDocumentsTests`) and HTTP integration tests (`CustomerPortalTests`) are written but have not been run locally (CI only). Remaining 10 routes (`GET /quotes/{token}` onward) belong to T2-3.

### Customer portal: magic-link quotes, service reports and support tickets (T2-3, `app-portal 3/3`)

Final 10 of the 34 routes under `/api/v1/portal` (completing `app-portal` 34/34): `GET /quotes/{token}`, `POST /quotes/{token}/approve`, `GET /quotes/{token}/pdf`, `POST /quotes/{token}/reject`, `GET /service-reports/{token}`, `GET /service-reports/{token}/{id}/pdf`, `GET|POST /tickets`, `GET /tickets/{token}` and `POST /tickets/{token}/reply/{ticketId}`. New tables `portal_service_report_lines` and `portal_ticket_messages`, plus new columns on `portal_service_reports` and `portal_tickets` (no EF migration yet; an existing development database must be recreated). Gaps and deviations:

- `PortalServiceReport` and `PortalTicket` are portal-scoped tables (`portal_service_reports`, `portal_tickets`) rather than the not-yet-migrated `field-service` / `service-management` (`esm_tickets`) modules; service report PDFs are rendered with `PortalServiceReportPdfRenderer` (`SimplePdfWriter`).
- `POST /api/v1/portal/quotes/{token}/approve` and `/reject` return JSON `PortalQuoteDto` (Blade HTML view fallback is omitted), and staff notification jobs/events are not wired yet.
- Unit (`PortalMagicLinkQuotesTests`, `PortalServiceReportsAndTicketsTests`) and HTTP integration tests (`CustomerPortalTests`) are written but have not been run locally (CI only).

### Analytics: due calendar, KPIs and saved reports (T1-265, `analytics 1/3`)

- Outstanding amounts use the amount due of the document (net of withholding, split payment and Enasarco) minus what was paid, not the gross total the original used.
- The pruning of KPI snapshots older than 800 days is not implemented, and there is no manual refresh command: the hosted service runs daily at 02:15 UTC (`Analytics:KpiSnapshots:Enabled=false` turns it off) and stores the previous day only.
- Stock quants, open documents and invoice lines are aggregated in memory, because SQLite cannot sum or compare decimals in SQL; very large companies will need a provider-specific optimisation.
- KPI names are sent in English, as in the original.
- The Angular screen does not match this contract yet: due calendar (expects a flat list with `inflow`/`outflow`), revenue comparison (`revenue`/`previous_year_revenue`/`variance` field names), breakdown dimensions (`category|customer|region|payment_method` instead of `customer-type|product|purchases`), and the KPI period selector (`period_preset` is not a parameter of `kpis`).
- Unit (`tests/FatturaFacile.UnitTests/Analytics`) and HTTP integration tests (`AnalyticsTests`) are written but have not been run locally (CI only).

### Analytics: semantic layer, report designer and designed reports (T1-266, `analytics 2/3`)

- Routes under `/api/v1/analytics`: `semantic/catalog|datasets|datasets/{dataset}`, `designer/run|export|pivot`, `designed-reports` (CRUD) and `designed-reports/{id}/run|pivot|export` (GET and POST). New table `analytics_designed_reports`, no EF migration.
- Fields, filters and groupings are resolved through a fixed allow list per dataset; the rows are read through the repositories and aggregated in memory in decimal. A table that feeds a report is limited to 100,000 records (422 `analytics_report_too_large`), a report to 10,000 rows, a pivot to 100,000 cells and a PDF to 2,000 rows. There is no statement timeout.
- Exports are built in memory and audit logged; export runs, stored files and schedules are described below (T1-267). The workbook has one sheet (no parameters sheet, native formulas or chart) and the PDF has no logo, chart or filter summary.
- Field errors of a definition are written in English. Deleted customers and suppliers show an empty name.
- Unit and HTTP tests are written but have not been run locally (CI only).

### Analytics: export schedules, execution log and signed downloads (T1-267, `analytics 3/3`)

- Routes: `export-schedules` (CRUD, `cron-preview`, `{id}/run`) and `execution-logs` under `/api/v1/analytics`, plus the anonymous, signed `GET /api/v1/report-downloads/analytics/{run}` (7 days, 30 requests per minute). New tables `analytics_export_schedules` and `analytics_export_runs`, no EF migration (an existing development database must be recreated).
- There is no e-mail, Telegram, webhook or SFTP transport: `IReportDeliveryGateway` defaults to an implementation that fails, so those channels mark the run and the schedule as failed (the file is kept). Only the documents delivery works. A real gateway must add the public base URL to the download path and refuse hosts of the private network.
- Files are kept in `Analytics:Storage:Directory` and never purged; the links are protected with ASP.NET Core Data Protection, whose key ring must be shared by all instances.
- Due schedules are run every minute by a hosted service (`Analytics:ExportSchedules:Enabled=false` turns it off). There is no lock between instances, so run it on one. A run interrupted by a shutdown stays `running`.
- Dated schedules run at 06:00 of their time zone (`Europe/Zurich` when not given). On-demand exports are logged without a file, and only when they succeed. The log returns the latest 100 runs.
- Error texts stored on runs and the field errors are written in English.
- Unit and HTTP tests (`ScheduleTimesTests`, `ExportScheduleValidatorTests`, `ExportFileTests`, `AnalyticsScheduleTests`) are written but have not been run locally (CI only).

### Executive decision support system (T1-268, `analytics-dss`)

The 9 routes under `/api/v1/analytics/dss` (overview, profitability-matrix, variance-bridge, drill-down, legal-entities, simulate, export-board-pack, admin/reconciliation, admin/consolidate). Known gaps:

- Nothing is materialized: there are no data mart tables, snapshots or caches, so every request computes from the operational tables and reads the ledger history into memory. `admin/consolidate` writes nothing (it counts the source documents and reconciles) and `snapshot_variance` is always 0.
- Stock movements have no company, so goods issued belong to the tenant itself; `on_time_delivery_pct` and the scorecard targets are not available; free cash flow deducts no capital expenditure.
- The budget baseline uses the approved (else latest) ledger budget; budget lines are converted at the month-end rate of the tenant currency.
- Unit (`Dss*Tests`) and HTTP integration tests (`AnalyticsDssTests`) are written but have not been run (CI only).

### Business intelligence: dashboards, layout and sharing (T1-269, `business-intelligence 1/3`)

- `GET dashboards` also returns the widgets (the original only loaded the owner), because the Angular list counts them.
- Removing a share answers `bi_share_not_found` for a second request; refusals are 403 `bi_access_denied`; the problem detail is translated by code, while the per-field messages of the business rules are in English.
- Member and owner names are read one account at a time (`IUserDirectory`).
- Concurrent layout saves of one dashboard are not serialised (the original took an advisory lock).
- Unit (`tests/FatturaFacile.UnitTests/BusinessIntelligence`) and HTTP integration tests (`BusinessIntelligenceTests`) are written but have not been run locally (CI only).

### Business intelligence: datasets, calculated measures, saved queries and explorer (T1-270, `business-intelligence 2/3`)

The 14 routes under `/api/v1/business-intelligence`: `datasets`, `datasets/{dataset}`, `calculated-measures` (CRUD), `saved-queries` (CRUD), `saved-queries/{id}/run` and `explorer/run`. Queries are resolved through the analytics semantic catalog of T1-266 and calculated with its formula parser; no SQL or code comes from the request. Known gaps:

- Calculated measures are company wide: anyone with write access to the module and read access to the dataset can change them (the table has no owner). Deleting one that a saved query uses makes that query answer 422 until it is edited.
- A formula names base measures only (not other calculated measures); percentages are not multiplied by 100 for you.
- A pivot shows row and column totals for additive measures only; the period comparison applies to the flat result, not to the pivot.
- Results are aggregated in memory with the limits of the semantic layer (100,000 source records, 10,000 rows, 100,000 pivot cells). Running and `explorer/run` use the rights of the caller, never those of the owner; `explorer/run` needs write access to the module, as in the original.
- Field errors of a specification are written in English.
- Unit (`Bi*Tests`) and HTTP integration tests (`BusinessIntelligenceQueryTests`) are written but have not been run locally (CI only).

### Business intelligence: widgets, data and snapshots (T1-271, `business-intelligence 3/3`)

The 9 routes under `/api/v1/business-intelligence`: `dashboards/{dashboardId}/widgets`, `widgets/{id}`, `widgets/{id}/data`, `dashboards/{id}/data`, `snapshots`, `snapshots/{id}` and `snapshots/{id}/compare`. A daily job (03:15 UTC, `BusinessIntelligence:Snapshots:Enabled`) takes the due snapshots of the scheduled saved queries with the rights of their owner. Deleting a saved query removes the widgets and snapshots that point to it; deleting a dashboard removes its snapshots. Known gaps:

- A widget with a drill path groups by one level of the path at a time (the first level replaces its own dimensions); pivot and KPI widgets are not drillable, and a drilled widget has no pivot.
- The viewer's filters on a dimension a widget's dataset does not have, and periods on datasets without one, are ignored for that widget.
- A snapshot holds the figures of whoever took it (the scheduled ones: of the owner of the query). Reading it needs read access to its datasets and to every company it covers; branch restrictions of the reader are not checked.
- Only snapshots of saved queries can be compared, and only while the query groups by the same dimensions. The comparison covers the flat result, not the pivot.
- Dashboard snapshots are manual only (saved queries alone have a schedule), and there is no retention: snapshots are kept until deleted.
- The schedule runs once a day with no catch-up; a run that crashes is logged and waits for the next due day. Several API instances would each run the job.
- Field errors and failure texts without a translation key are in English; the error stored on a failed snapshot uses the locale of the job.
- Unit (`Widget*Tests`, `SnapshotComparerTests`) and HTTP integration tests (`BusinessIntelligenceWidgetTests`, `BusinessIntelligenceSnapshotTests`) are written but have not been run locally (CI only).

### Forecasting: payment behaviour, liquidity and SKU demand (T1-273, `forecasting`)

The 8 routes under `/api/v1/forecasting`: `payment-models`, `payment-models/train`, `liquidity/simulate`, `liquidity/confidence-bands`, `demand/forecasts`, `demand/accuracy`, `demand/generate` and `demand/apply-reorder-rules` (module `forecasting`; applying needs `forecasting_wms`). New tables `customer_payment_behavior_models`, `invoice_expected_collections`, `ai_liquidity_forecast_runs` and `sku_demand_forecasts` (`EnsureCreated`, so an existing database must be recreated). The module also feeds `IPredictiveSignals` with the latest liquidity run and the payment models. Known gaps and deviations:

- The three nightly jobs of the previous implementation (training, liquidity refresh, demand generation) are not ported: the figures change only when the routes are called.
- A sales order line has no warehouse: the demand takes the warehouse of the order, else of its first delivery note, else the primary (or only) active warehouse. Lines without a product or without such a warehouse are ignored, and cancelled quantities of a line are not known.
- The statutory calendar rolls weekends to Monday and does not know public holidays. Amounts are estimated from payslips, VAT settlements (Swiss VAT returns when there are none) and the `forecasting` company setting, which has no write route.
- The expected collection date is kept in its own table and not written on the invoice. The projection uses the receivables and supplier bills in the company currency only.
- The reorder candidates of the predictive signals stay empty.
- Unit (`Forecasting/*Tests`) and HTTP integration tests (`ForecastingLiquidityTests`, `ForecastingDemandTests`) are written but have not been run locally (CI only).

### Master data management (T1-274, `master-data-management`)

The 8 routes under `/api/v1/mdm`: `registry-lookup`, `detect-duplicates`, `duplicates`, `duplicates/{id}/resolve`, `merge-preview`, `merge`, `merge-audits` and `batch-enrich`. Partners are the CRM contacts and their supplier profiles. A merge runs in one transaction, moves every column named like a partner reference whose value is the absorbed partner, fills the survivor and soft-deletes the absorbed partner. Known gaps:

- No official registry driver (ZEFIX, Registro Imprese, VIES): `registry-lookup` answers no results with an `unavailable` warning and the batch enrichment changes nothing until a host registers `IBusinessRegistrySearch`. There is no registry cache or circuit breaker.
- Partner identifiers kept inside JSON or text columns are not moved. Rows of audit, history, snapshot and log tables, rows whose unique value the survivor already holds and columns that are part of a key stay on the archived partner (`reassigned_relations_summary.retained`).
- There is no undo of a merge.
- A member restricted to some companies cannot merge partners that have documents in another one (403 `mdm_merge_outside_company_scope`).
- The batch queue is in memory (lost on restart, one per instance). Detection and the scan compare the partners in memory, and the scan caps each block of similar keys at 200 partners.
- `POST merge` takes `survivor_partner_id` and `absorbed_partner_ids` (the Angular contract) or `partner_ids` with the survivor first (the specification).
- Unit (`PartnerTextTests`, `PartnerRulesTests`) and HTTP integration tests (`MasterDataTests`) are written but have not been run locally (CI only).

### Workflow definitions (T1-278, `workflow 1/4`)

The 15 routes under `/api/v1/workflows/definitions`: list, show, create (optionally with nodes, transitions and `publish`), update (PUT, PATCH), delete, publish, and the nodes and transitions of a draft (create, PUT, PATCH, delete). Everybody with the `workflow` module reads, only `workflow_design` (owners and administrators) writes. New tables `workflow_definitions`, `workflow_nodes` and `workflow_transitions` (`EnsureCreated`, so an existing database must be recreated). Show, create, update and publish send the lock version as `ETag`; an update with a different `If-Match` answers 409. Known gaps and deviations:

- The engine arrived with T1-279 (below); the existing approval flows (procurement approval matrices, leave, expenses, contracts) are unchanged.
- `escalation_rule_id` on a node must name an escalation rule of the company (T1-280). `target_entity_type` is free text (`GET /workflows/subject-types` lists the types that can be approved). The default definitions of the Laravel seeding command are not seeded.
- Responses use the `data` envelope of this API on every route (Laravel answered the definition unwrapped).
- For the designer of the application: `config`, `position_x` and `position_y` are accepted and echoed on nodes (`approval_type`, `assignee_type`, `assignee_id`, `timeout_hours` and `escalation_rule_id` inside `config` apply when not sent on their own); a transition without `action_trigger` takes the outcome of its source (`start`, `approved`, else `*`); `label` and `condition_expression` are stored. A `condition_expression` is never evaluated, and publishing refuses a transition that has one without `condition_rules`. Publishing refuses `condition_rules` that are not a list of `{field, operator, value}` (or `{all|any: [...]}`) entries. An update accepts the unchanged `code`.
- The designer creates approval nodes without an assignee, so its wizard graphs cannot be published until an assignee is set in the node `config`.
- Unit (`Workflows/*Tests`) and HTTP integration tests (`WorkflowDefinitionsTests`) are written but have not been run locally (CI only).

### Workflow instances and decisions (T1-279, `workflow 2/4`)

The 15 routes of running approvals under `/api/v1/workflows`: `instances` (list, start, show, audit-trail, audit-trail/verify, cancel, withdraw, timeline), `steps/{stepId}/decide`, `my-tasks`, `my-pending`, `my-history`, `my-requests`, `pending-count` and `subject-types`. New tables `workflow_instances`, `workflow_instance_steps`, `approval_decisions` and `workflow_audit_entries` (`EnsureCreated`, so an existing database must be recreated). Only the assignee decides, never on the own request; concurrent decisions are serialised by the lock version of the instance. Condition rules are evaluated as data, and the `amount` and `currency` they read come from the document, not from the request. A definition with pending instances cannot be deleted. Known gaps and deviations:

- An outcome does not change the approved document (no module subscribes yet) and no notification is sent. The existing approval flows of other modules and the mobile approval gateway do not use the engine.
- Matrix assignees, delegations, escalation and timeout arrived with T1-280 (below). `due_at` is wall-clock time (business calendars arrive with T1-281).
- `opportunity` is listed by `subject-types` as not registered and cannot be started.
- `request_changes` closes the instance as rejected with `closing_reason` `changes_requested`; the initiator starts a new one.
- `my-pending` answers the same task rows as `my-tasks` (a superset of the Laravel shape), without its filters.
- Unit (`Workflows/*Tests`) and HTTP integration tests (`WorkflowInstancesTests`) are written but have not been run locally (CI only).

### Workflow matrices, delegations and escalation (T1-280, `workflow 3/4`)

13 routes under `/api/v1/workflows`: `GET|POST matrices`, `POST matrices/simulate`, `GET|PUT|DELETE matrices/{id}`, `GET|POST delegations`, `DELETE delegations/{id}`, `GET|POST escalation-rules`, `PUT|DELETE escalation-rules/{id}`. Matrices and escalation rules are written with `workflow_design` (owners and administrators), delegations with `workflow`.

- New tables `workflow_approval_matrices`, `workflow_delegations`, `workflow_escalation_rules` and new columns on `workflow_instance_steps`; a local SQLite database must be recreated. Conditions and tiers of a matrix are JSON columns.
- Matrix nodes: one step per tier (a role step is decided by one holder of the role). The voting rule is the `approval_type` of the node; the `approval_type` of a tier is stored and returned but not used. The later levels of `matrix_sequential` are recorded with the step, so changing a matrix does not change a running approval. Without a matching matrix or an eligible approver the instance is blocked.
- Matrix conditions read `amount`, `amount_functional`, `currency` and whatever the client sent in the context of the instance; no other document field (cost center, category, supplier) is filled by the server, and the cost center rules of Laravel are not ported.
- A background service applies the clock every 5 minutes (`Workflows:Timeouts:Enabled`, default on). Hours are working hours of the business calendar of the node, else of the default calendar, else calendar hours (T1-281). Reminders, escalations and time-outs are written to the audit chain; only a new approver gets an approval link (T1-281). A step that times out follows the `timeout` transition, else the node is settled with the votes given, else the instance is `expired`.
- Delegations are followed up to three hops and never let the initiator decide. Not ported: delegations created from approved leave, and the reassignment of steps whose assignee left the company.
- Unit (`Workflows/*Tests`) and HTTP integration tests (`WorkflowConfigurationTests`) are written but have not been run locally (CI only).

### Workflow calendars, remote approval and SLA (T1-281, `workflow 4/4`)

13 routes under `/api/v1/workflows`: `GET|POST calendars`, `PUT calendars/{id}`, `GET|POST calendars/{id}/holidays`, `DELETE calendars/{id}/holidays/{holidayId}`, `POST calendars/{id}/seed-holidays`, `POST remote-approval`, `GET remote-approval/{token}`, `POST remote-approval/{token}/confirm`, `GET sla-report`, `GET sla-report/export`, `GET instances/{id}/evidence`. This completes the workflow module. New tables `workflow_business_calendars`, `workflow_calendar_holidays`, `workflow_approval_tokens` and new columns `business_calendar_id` (nodes) and `channel` (decisions); a local SQLite database must be recreated.

The remote approval routes are anonymous and limited to 30 requests per minute and client address. A link carries a random secret stored as SHA-256, takes one decision, expires after `Workflows:Tokens:TtlHours` (72) and above `Workflows:Tokens:ReauthThreshold` (5000) needs the approver signed in with password or second factor; five failures lock it. Known gaps and deviations:

- `POST remote-approval` does not require a signed address as in Laravel: the secret is the credential.
- Links are sent only as mobile push messages (the default gateway only logs), to members with a registered device; no e-mail. The push is sent before the changes are committed.
- A change of a calendar does not move the due times of open steps. A calendar needs one working day. No default calendar is created for a new company.
- The SLA report is computed in memory over the steps of the period.
- Unit (`Workflows/*Tests`) and HTTP integration tests (`WorkflowCalendarAndRemoteApprovalTests`) are written but have not been run locally (CI only).

### Governance, risk register and controls library (T1-304, `governance 1/4`)

14 routes under `/api/v1/governance`: `members`, `risks` (7 routes) and `controls` (6 routes). Every member reads; owners, administrators, accountants and members granted `governance.manage` write; accepting a risk needs an owner, an administrator or `governance.approve`.

- Left after T1-304 (audit plans and obligations came with T1-305, audits, findings and actions with T1-306, below): segregation of duties and the dashboard.
- Deviations from Laravel: a suspended member cannot be named owner; the progressive codes (`RSK-`, `CTL-`, `FND-`) come from the tenant document sequences; updates of risks and controls are added to the audit ledger.
- Unit (`Governance/GovernanceRulesTests`) and HTTP integration tests (`GovernanceRiskAndControlTests`) are written but have not been run locally (CI only).

### Governance, audit plans and compliance calendar (T1-305, `governance 2/4`)

13 routes under `/api/v1/governance`: `audit-plans` (index, store, show, update, transition) and `obligations` (index, store, templates, seed-templates, show, update, complete, transition). Same access rules as T1-304; approving or closing a plan needs an owner, an administrator or `governance.approve`. New tables `gov_audit_plans`, `gov_audits` (read by the plans, written from T1-306; `gov_findings.audit_id` now references it) and `gov_obligations`, no EF migration.

- Changed records use an optimistic lock (409) instead of the row locks of the legacy code.
- Obligations have no reminder job: `reminder_days` only drives `is_due_soon`.
- Audits, findings and actions came with T1-306, segregation of duties and the dashboard with T1-307 (below).
- Unit (`Governance/GovernanceCalendarTests`) and HTTP integration tests (`GovernancePlanAndObligationTests`) are written but have not been run locally (CI only).

### Governance, audits, findings and remediation actions (T1-306, `governance 3/4`)

15 routes under `/api/v1/governance`: `audits` (index, store, show, update, transition), `findings` (index, store, show, update, transition, `{id}/actions`) and `actions` (index, show, update, transition). Every member reads; owners, administrators, accountants and members granted `governance.manage` write; the owner of an action may also start and complete it; verifying or sending back an action, accepting a risk and closing a high or critical finding need an owner, an administrator or `governance.approve`. New table `gov_actions`, no EF migration.

- Deviations from Laravel: suspended members cannot be named (auditors, owners); changed records use an optimistic lock (409) instead of row locks, and every action change also writes its finding so concurrent changes conflict; the due date of an action is checked against today only when it changes; detaching an audit from its plan no longer checks the previous plan.
- Segregation of duties (`sod/*`) and the dashboard came with T1-307 (below).
- Unit (`Governance/GovernanceFindingTests`) and HTTP integration tests (`GovernanceAuditAndFindingTests`) are written but have not been run locally (CI only).

### SIEM and access audit logs (T1-308)

15 routes: under `/api/v1/security` `dashboard`, `sessions` (list, `revoke-all`, `DELETE {id}`), `me/sessions` (same three), `access-logs`, `access-logs/verify-chain`, `personal-data-journal`, `technical-errors`, `technical-errors/trace/{traceId}`, `compliance-exports`; and `POST /api/v1/telemetry/errors` (240 per minute and user) and `errors/public` (30 per minute and address). Settings under `Siem`.

- New tables `user_access_logs`, `personal_data_access_audit_logs`, `system_technical_error_logs` and new columns on `user_sessions`, without EF migration: a local SQLite database must be recreated.
- The `slow_queries` series and the failed background jobs are fed by the observability module (T1-309, below).
- The threat blocklist is held in the memory of one process.
- Token refresh has no token family; tokens issued by the mobile PKCE flow are not written to the access log. A failed second factor on `two-factor/challenge` is recorded without the account.
- Server errors keep the component name `CoreApiLaravel` of the legacy clients.
- Unit (`Domain/Siem`) and HTTP integration tests (`SiemTests`) are written but have not been run locally (CI only).

### Governance, segregation of duties and dashboard (T1-307, `governance 4/4`)

14 routes under `/api/v1/governance`: `sod/rules` (index, store, seed-defaults, update, destroy), `sod/check`, `sod/violations`, `sod/scan`, `sod/exceptions` (index, store, revoke), `sod/document-rules` (index, update) and `dashboard`. With them the module is complete (56 of 56 routes). Segregation routes are for managers; exceptions are granted and revoked by approvers. New tables `gov_sod_rules`, `gov_sod_exceptions`, `gov_sod_violations` and `gov_sod_document_rules`, no EF migration.

- Blocking rules are enforced when a membership is created or changed (invitation acceptance, platform access management, access request approval). An assignment made while working in another company is checked but its non-blocking violations are recorded by the next scan.
- Document rules are enforced on payroll run approval (preparers: who created and last changed the run). Payment runs, purchase orders and journals keep their built-in four-eyes checks, which already refuse the author; a `warn` document rule does not relax them.
- Differences from Laravel: the code of a deleted rule stays taken also for `seed-defaults`; revoking a revoked exception is refused.
- Unit (`Governance/GovernanceSodTests`) and HTTP integration tests (`GovernanceSodAndDashboardTests`) are written but have not been run locally (CI only).

### Observability: profiler and connectors (T1-309, `observability 1/3`)

11 routes: under `/api/v1/admin/observability` (platform administrators) `profiler/slow-queries`, `slow-endpoints`, `statements`, `noisy-neighbors`, `settings` (read, update) and `connectors` (list, `probe`, `{key}/history`, `{key}/maintenance`); and `GET /api/v1/system/connector-status` for every company member. Settings under `Observability`. New tables `observability_slow_queries`, `observability_endpoint_samples`, `observability_connector_checks`, `observability_connector_statuses` and `observability_settings`, without EF migration: a local SQLite database must be recreated.

- Requests under `/api` are profiled; background work is not (no slow statements of runners). Errors that a `*Runner` or `*HostedService` logs with an exception are stored as technical errors of the `QueueWorker` component.
- Plans are `EXPLAIN` without `ANALYZE`, on PostgreSQL only; index suggestions cover filtered sequential scans (no join or sort advice). The settings cache and the probe schedule are per process (every instance probes).
- Not ported here: OpenTelemetry tracing and export, the Prometheus series listed under T1-311.
- Unit (`Application/Observability`) and HTTP integration tests (`ObservabilityTests`) are written but have not been run locally (CI only).

### Observability: signals, SLOs and alerting (T1-310, `observability 2/3`)

13 routes under `/api/v1/admin/observability` (platform administrators): `golden-signals`, `explorer`, `slo` (read, `{component}` update), `alert-rules` (list, create, read, update, delete) and `incidents` (list, acknowledge, resolve, publication). A hosted service records a metric snapshot and evaluates the rules every `Observability:SnapshotIntervalSeconds` (60); `Observability:SnapshotsEnabled` turns it off. New tables `observability_metric_snapshots`, `observability_alert_rules`, `observability_alert_incidents`, `observability_slo_objectives` and `observability_runbooks`, without EF migration.

Differences from the Laravel module:

- Alert channels are `webhook`, `slack` and `teams`. `email` is refused (422): there is no mail transport.
- The platform has no job queue, so the metrics `queue_depth`, `queue_failure_rate` and `workers_active` are not offered and the `background_workers` objective reports `no_data`.
- The explorer returns the recorded technical errors of the found traces as `logs`; no log file is read.
- Each instance stores the traffic since its previous snapshot; running several instances also runs several evaluators.
- No starter alert rules or runbook are seeded.
- Tests are written but have not been run locally (CI only).

### Observability: runbooks, maintenance, status page and metrics (T1-311, `observability 3/3`)

The last 11 routes; the module is complete (35 of 35). For platform administrators `runbooks` (list, create, read, update, delete) and `maintenance-windows` (list, create, update, delete) under `/api/v1/admin/observability`; anonymous `GET /api/v1/public/status` (60 per minute and address, cached for `Observability:StatusPageCacheSeconds`, 60); and `GET /metrics` in the Prometheus text format (120 per minute). `/metrics` needs the bearer token `Observability:MetricsToken` (or `X-Metrics-Token`) or an address in `Observability:MetricsAllowedIps`; with neither it answers 404. New tables `observability_maintenance_windows` and `observability_status_daily`, without EF migration.

Differences from the Laravel module:

- Metrics are counted per instance in memory and restart with the process: HTTP requests and durations, slow statements (only with capture on), memory, database, connector and open incident gauges. Queue, fiscal channel, QR-bill, MRP, cache and per-company consumption series are not exported, and OpenTelemetry tracing is not ported.
- The daily uptime bars are filled by the snapshot round, so they need `Observability:SnapshotsEnabled`. The status page cache is per instance.
- Maintenance windows are soft-deleted.
- `/metrics` is not part of the OpenAPI document. Tests are written but have not been run locally (CI only).

### Platform scalability: probes, datasets and task center (T1-318, `platform-scalability` 14/14)

- Routes: `GET /api/health`, `/api/readiness`, and under `/api/v1/platform` `tasks` (list, show, cancel, download, errors), `exports`, `imports`, `data-sources`, `data/{resource}` and `/stream`, `limits`, `dashboard-kpis`. New table `background_tasks`, no EF migration. Unit and HTTP tests compile but have not been run (CI only).
- Not ported: the per tenant and per user request rate limit, the payload ceiling per plan, the performance budget headers, the tenant cache (dashboard figures are computed on each call) and the console commands (benchmark, volume seeding, stateless audit). `limits` reports the plan ceilings but no `api_requests_remaining`; the API rate and payload values are not enforced per plan (the global rate limiter applies).
- Plan limits come from configuration (`PlatformScalability:Plans`, by tenant plan code); the per tenant `scale_plans` override table was not ported.
- Tasks run in one hosted worker (`PlatformScalability:Worker:Enabled`), one after another, without automatic retry; a task left processing for an hour is failed. The `Idempotency-Key` replay is handled by the shared middleware and repeats the original 202 response.
- Cursor pagination follows creation order only (`sort` applies to offset pagination). Imports accept files up to 10 MB; rows saved before a cancellation or a failure stay. Task files use the data export file store and are built in memory.
- As in Laravel, `dashboard-kpis` is visible to every member of the tenant, including the invoiced total.

### Core system: documentation routes (T1-319, `core-system 1/2`)

- The Swagger UI is replaced by a script-free HTML list of the operations: no interactive calls ("try it out"), no third-party assets.
- Not ported: `POST /_boost/browser-logs` (Laravel Boost), `GET /_scramble/dev-tools/devtools.js` (Scramble) and `GET /api/oauth2-callback` (the API has no OAuth2 authorization flow for documentation clients).
- `/api/v1/broadcasting/auth` has no equivalent: the SignalR hub authenticates with the session cookie and joins the tenant and user groups itself (see Realtime).
- `GET /docs/asset/{asset}` is not ported: the HTML reference has no assets.
- `GET` and `PUT /storage/{path}` (Laravel's signed access to the private disk) are not ported: nothing issued their signed URLs. There is no generic file route; files are read and written only through the authorized endpoints of their modules.
- `/sanctum/csrf-cookie` is `GET /api/v1/auth/csrf-cookie`; `/up` is `/health/live` (and `/api/health`).

### Fiscal retail (T1-325, `fiscal-retail 1/4`)

Served under `/api/v1/fiscal-retail` (module `fiscal_retail`), 13 of 46 routes: `commercial-documents` (6),
`corrispettivi` daily, close and register (3), `pos/gift-cards` (4). `2/4` starts at `GET omnichannel/catalog`
(omnichannel 7, then `pos/promotions`); gift cards are already done.

- Till sales are the `pos_orders` of the POS terminal: `pos_sale_id` is an order id. A sale that already has an invoice
  gets no commercial document. Documents and returns keep the amounts paid, discounts included.
- Only the `local` corrispettivi driver exists (status `simulated`); any other `Corrispettivi:Driver` value is refused.
  No fiscal printer is involved: wiring documents to the fiscal printers module is still open.
- The scheduled retry of failed transmissions is not ported: a document that is `failed`, `pending` or stuck in
  `transmitting` for 10 minutes is sent again with `retransmit`; daily totals in that state by closing the day again.
- Gift cards are issued in the default currency of the tenant; a till of another currency (CH: CHF, IT: EUR) refuses
  them. Issuing a card posts nothing to the ledger.
- The route lists use GridQuery pagination (Laravel returned at most 200 gift cards in one page).

### Fiscal retail (T1-326, `fiscal-retail 2/4`)

`omnichannel` (7) and `pos/promotions` (6): 26 of 46 routes. `3/4` starts at `GET pos/returns` (returns and refund,
`pos/sales/{id}/invoice`, sessions cash movements and X/Z reports, `pos/z-reports`, sync, terminals, tickets).

- Weekdays and time windows of promotions follow the time zone of the tenant.
- The channel feed records till sales, session closures, the stock of the lines of a till sale and stock holds. Stock
  movements of other modules are not announced, and an event that cannot be written is logged and dropped.
- A hold without warehouse counts against every warehouse.
- The overview reports till sales as channel `pos` and counts till sales with a sync conflict, not the open conflicts
  of `pos/sync/conflicts` (offline sales that were not taken in).

### Fiscal retail (T1-327, `fiscal-retail 3/4`)

`pos/returns`, `pos/sales/{id}/returns|refund|invoice`, session cash movements, X and Z reports and `pos/z-reports`: 36 of
46 routes. `4/4` starts at `POST pos/sync/sales` (sync sales, conflicts and resolve, terminals, tickets).

- Sales, sessions, drawer movements and Z reports are those of the POS terminal. A return does not support an exchange
  ticket (refused with 422); sell the new goods as a new sale.
- A cash refund is a `cash_refund` drawer movement and lowers the expected cash of the POS X and Z reports too. The
  closure of the session books the revenue and tax reversal of its returns.
- Only a sale without returns can be invoiced; simplified invoices are refused. A sale with a commercial document
  that is not voided is not invoiced (422), so its takings are declared once.
- X readings are not stored. The Z report is the one the POS terminal sealed; its returns and reconciliation are computed
  when read.

### Fiscal retail (T1-328, `fiscal-retail 4/4`)

`pos/sync/sales`, `pos/sync/conflicts` (and `resolve`), `pos/terminals` (5) and `pos/tickets` (2): all 46 routes.

- Tickets and offline sales are `pos_orders` sold by the checkout of the POS terminal; `client_uuid` is the order's
  client key, so a retry returns the stored sale. Every ticket line needs a `product_id` (free-text lines of Laravel are
  refused). `bank_transfer` and `other` payments stay on the customer account and need a `contact_id`; `voucher` and
  `store_credit` spend the gift card ledger.
- Running promotions are applied by the server to tickets, offline sales (as of `offline_created_at`) and to online
  `pos-terminal/orders/complete`; the discount is taken off the lines and printed as its own line on an invoice. A
  client must price a cart with `pos/promotions/preview`. Carts replayed by `pos-terminal/orders/sync` keep the price
  the till charged, and parked carts are discounted when completed.
- Held goods are refused at an online till (422 `pos_stock_held`); offline sales are kept and flagged, since the goods
  left the shop. The check does not lock the holds, so a hold made during a checkout can be missed. Lapsed holds are
  marked `expired` by the next till sale, reservation, commit or release (no scheduled job).
- A return first gives back what gift cards paid (as store credit when a card is cancelled or expired). The rest must be
  covered by the payments: cash by cash, card by card or TWINT, store credit by money received, `other` also by the
  customer account. A card sale is therefore not refunded in cash.
- The terminal configuration columns are stored only: `payment_methods` and `offline_enabled` are not enforced, and
  `receipt_prefix` is not used for numbering. `PUT` replaces the optional fields; the jurisdiction is set at creation.
- No EF migration (schema through `EnsureCreated`): an existing database lacks the new columns and tables.

### POS terminal (T1-321 and T1-322)

Served under `/api/v1/pos-terminal` (module `pos_terminal`), all 28 routes: terminals, sessions with cash movements,
X report and close, `catalog-snapshot`, `customers/quick`, orders (index, complete, park, sync, show, receipt, discard),
parked carts, Z reports, `gift-cards/lookup` and `loyalty/lookup`. Orders and Z reports are numbered per terminal
without gaps; completed sales, payments and Z reports cannot be changed or deleted, and each Z report carries the hash
of the previous one.

- Gift cards are spent from the fiscal retail ledger. The platform keeps no loyalty card ledger: the loyalty lookup answers
  404, the tender is refused online and kept with a conflict when replayed from an offline queue; no points are earned.
- `documento_commerciale` is issued with the sale by the fiscal retail module (receipt with a conflict on sync when it
  cannot be issued, for example on a closed day).
- A sale beyond the stock is kept as a shortfall, subtracted from the catalog availability and settled by the next till
  sale of the product in that warehouse; goods received by other modules do not settle it until then.
- The seal is a plain SHA-256 chain, not a signature of a certified fiscal device (`fiscal_device_id` of a terminal must be a fiscal printer of the tenant).
- A quick customer address needs street, postal code and city. The duplicate check matches the VAT number, then the
  tax code, then the UID.
- A cash-out refused for lack of cash does not return the drawer balance, to keep the closing count blind.
- A second open session is refused with 422, or 409 when two requests race.
