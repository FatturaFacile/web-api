# 00 — Architettura, Sicurezza, Multi-Tenancy e Autenticazione

Questo documento descrive l'architettura trasversale del backend Laravel (`C:\dev\fattura-facile\web-api`) per il porting 1:1 in C# .NET 11: pipeline middleware, guard di autenticazione, multi-tenancy e global scope, policy e permessi, trait condivisi, gestione eccezioni HTTP, payload standard (envelope, paginazione, RFC 7807, 422), rate limiting e flussi di autenticazione.

---

## 1. Stack e Struttura Modulare

- **Runtime**: PHP `^8.6` (`declare(strict_types=1)`), Laravel `^13.17`, Sanctum, Spatie Permission (`HasRoles` su `User`), L5-Swagger / Dedoc Scramble.
- **Database**: SQLite (dev/test) e PostgreSQL (CI/prod) con SQL portabile. Chiavi primarie UUIDv7 (`string(36)`).
- **Organizzazione**:
  - `app/`: core HTTP, Middleware, Policies, Models (`User`, `Tenant`, documenti core), Services, Responses (`ApiResponse`), Support (`GridQuery`).
  - `modules/`: ~170 moduli di dominio numerati (`02_CRM`, `05_Invoicing`, `06_SDI`, `13_Procurement`, `14_Inventory`, `22_GeneralLedger`, `24_Treasury`, `58_Platform`, `69_DataResidency`, `88_Observability`, `99_MultiBranch`, ecc.).
  - `packages/`: foundation packages (`Enterprise\Foundation`, `Enterprise\MultiTenant`, `Enterprise\AuditLedger`, `Enterprise\AiGateway`, `Enterprise\EventBus`, `Enterprise\FeatureFlags`, `Enterprise\OpenApi`).
  - `routes/`: `api.php` (prefisso `/api`, v1 `/api/v1`), `enterprise_auth.php`, `advanced_mfa.php`, `audit.php`, `hcm_dossier.php`, `privacy_governance.php`, `privacy_operations.php`, `security_center.php`, `web.php`, `console.php`.

---

## 2. Pipeline Middleware e Ordine di Priorità

Definita in `bootstrap/app.php`.

### 2.1 Middleware Globali (eseguiti su ogni richiesta)

1. **`App\Http\Middleware\EnforceHttps`** (prepended per primo; sostituisce `Illuminate\Http\Middleware\TrustProxies`):
   - Rispetta `X-Forwarded-Proto` solo dai proxy configurati in `TRUSTED_PROXIES` (default `127.0.0.1,::1,10.0.0.0/8,172.16.0.0/12,192.168.0.0/16`; `*` consentito solo in `local`/`testing`).
   - Se `$request->isSecure()` è `false`:
     - Se `GET`/`HEAD` su path in `security.https.insecure_allowed_paths` (liveness probe): lascia passare.
     - Se `GET`/`HEAD` su altri path: `308 Permanent Redirect` verso `https://<app.url_host>[:port]<requestUri>` (mai verso l'header `Host` del client).
     - Altri metodi (`POST`, `PUT`, `PATCH`, `DELETE`): rifiuta con **426 Upgrade Required** (`application/problem+json`, header `Upgrade: TLS/1.2, HTTP/1.1`, `Connection: Upgrade`) senza leggere il body.
   - In uscita su risposte HTTPS: forza su tutti i cookie `Secure=true`, `HttpOnly=true` (eccetto `XSRF-TOKEN` leggibile dalla SPA), `SameSite=Lax` (se non già impostato).
2. **`App\Http\Middleware\NormalizeTenantInput`** (prepended secondo):
   - Normalizza `tenant_id` (query/form/JSON body) e header `X-Tenant-Id` / `x-tenant-id` / `X-Tenant-ID`: se il valore è `'default'`, `'null'`, `'undefined'` o `''` (case-insensitive), lo converte in `null` (o rimuove l'header).
3. **`Modules\Observability\Http\Middleware\ObservabilityMiddleware`** (prepended terzo):
   - Propaga o genera `X-Correlation-ID` (`CorrelationContext`).
   - Se `observability.enabled` è `true` e il path non è in `observability.tracing.skip_paths`: avvia span W3C (`traceparent`/`tracestate`), imposta `X-Trace-Id` e `traceresponse` nella response.
   - In `terminate()`: registra metriche HTTP (`http_duration`, `http_requests`, `tenant_consumption.api_calls`), campiona endpoint lenti/casuali su `observability_endpoint_samples` e fa flush di profiler e tracer.
4. **`App\Http\Middleware\SecurityHeaders`** (appended in uscita su tutte le risposte):
   - `X-Content-Type-Options: nosniff`
   - `X-Frame-Options: DENY`
   - `Referrer-Policy: no-referrer`
   - `Content-Security-Policy: default-src 'none'; frame-ancestors 'none'; base-uri 'none'; form-action 'none'` (esclusi i path HTML docs: `api/documentation`, `api/documentation/*`, `api/oauth2-callback`, `docs/api`).
   - Su HTTPS: `Strict-Transport-Security: max-age=31536000; includeSubDomains` (configurabile via `security.hsts.*`).
5. **Cookie & Stringhe**:
   - `encryptCookies(except: ['sso_browser_binding'])` (`SsoBrowserBinding::COOKIE`).
   - `trimStrings(except: ['number_format.thousands_separator'])` (preserva lo spazio singolo come separatore delle migliaia).

### 2.2 Gruppi Middleware (`api`, `web`, `tenant`)

- **`web`**: include `throttle:web-public` (`60/min` su `sanctum.csrf-cookie`, `240/min` sul resto per IP).
- **`api`**: `statefulApi()` con `EnsureFrontendRequestsAreStateful` sostituito da `App\Http\Middleware\EnsureHttpsFrontendRequestsAreStateful` (accetta cookie sessione SPA solo se `Referer` o `Origin` inizia con `https://` ed è in `SANCTUM_STATEFUL_DOMAINS`), più `throttle:api` (`300/min`).
- **`tenant`** (eseguito nell'ordine esatto):
  1. `App\Http\Middleware\IdentifyTenant`
  2. `App\Http\Middleware\EnforceConditionalAccess`
  3. `App\Http\Middleware\EnforceSessionPolicy`
  4. `App\Http\Middleware\EnsureTwoFactorEnrolled`
  5. `Modules\Platform\Identity\Http\Middleware\EnsureCompanyAccess`
  6. `Modules\DataResidency\Presentation\Http\Middleware\EnforceDataResidencyMiddleware`
  7. `Modules\Platform\Identity\Http\Middleware\AppendMaskedFieldsMeta`
  8. `Modules\Platform\Http\Middleware\EnforceIdempotency`
  9. `Modules\Platform\Http\Middleware\HandleConditionalRequests`
  10. `Modules\MultiBranch\Http\Middleware\ResolveActiveBranch`

### 2.3 Middleware Alias (assegnati alle singole rotte)

| Alias | Classe | Comportamento |
|---|---|---|
| `module.access` | `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess` | Verifica accesso `read` (GET/HEAD) o `write` (altri metodi, o override `module.access:<mod>,read`) contro `config/permissions.php` o `api_key_scopes`. Ritorna 403 Problem Details se negato. |
| `platform.admin` | `App\Http\Middleware\EnsurePlatformAdmin` | Richiede `$user->is_platform_admin === true`. Altrimenti 403 Problem Details. |
| `locale` | `App\Http\Middleware\SetLocale` | Imposta `App::setLocale()` tra `['it', 'de', 'fr', 'en']` in ordine di priorità: 1) `X-Language-Code` (primi 2 char), 2) `Accept-Language` (primi 2 char), 3) `$user->locale`, 4) `config('app.locale', 'it')`. |
| `deprecated` | `App\Http\Middleware\MarkDeprecated` | Aggiunge header di deprecazione HTTP (`Deprecation`, `Sunset`, `Link`) sulle rotte legacy. |
| `normalize.tenant` | `App\Http\Middleware\NormalizeTenantInput` | Normalizza `tenant_id` nullish. |
| `privacy.sensitive.log` | `App\Http\Middleware\LogSensitiveDataReadAccess` | Registra l'accesso in lettura a dati sensibili (GDPR/nLPD). |
| `mobile.device` | `App\Http\Middleware\EnsureMobileDeviceActive` | Se il token Sanctum corrente è legato a una `MobileDeviceSession` revocata (`is_revoked=true`), rifiuta con 401 Problem Details + header `X-Mobile-Wipe: required|done` (eccetto `mobile.devices.wipe-ack`). Aggiorna `last_active_at` ogni 60s. |
| `feature` | `App\Http\Middleware\EnsureFeatureFlagEnabled` | Controlla `config("features.modules.{$flag}")`; se `false` o `null` (con `open_issue_modules_enabled=false`), risponde `abort(404)`. |
| `audit.access` | `App\Http\Middleware\AuditSensitiveAccess` | Registra accesso ad endpoint di audit. |
| `audit.permission` | `App\Http\Middleware\EnsureAuditPermission` | Verifica permessi granulari `audit.view`, `audit.verify`, `audit.export`, `audit.worm.manage`. |
| `audit.login.throttle` | `App\Http\Middleware\EnforceAuditLoginThrottle` | Throttle dedicato per log/audit login. |
| `portal.session` | `App\Http\Middleware\EnsurePortalSession` | Autentica il portale clienti self-service tramite Bearer token (`PortalTokenService::SESSION_TOKEN_TYPE`, 8 ore, ability `portal:customer`). Imposta `$request->attributes->set('portal_token', $session)`. |
| `rfq.invitation.token` | `App\Http\Middleware\ValidateRfqInvitationToken` | Valida il token pubblico di invito RFQ fornitore. |
| *(diretto)* | `App\Http\Middleware\AuthenticateScim` | Autenticazione SCIM 2.0 (`/api/v1/scim/v2/*`): legge Bearer token SCIM del tenant (`ScimTokens`), imposta `TenantContext`, rifiuta con 401/403 in formato `application/scim+json` (`urn:ietf:params:scim:api:messages:2.0:Error`). |

### 2.4 Ordine di Priorità Middleware (`$middleware->priority`)

1. `ThrottleRequests` / `ThrottleRequestsWithRedis`
2. `AuthenticatesRequests` / `Authenticate`
3. `IdentifyTenant`
4. `SubstituteBindings`
5. `Authorize`

*(Nota critica per .NET: l'identificazione del tenant avviene **prima** del route model binding (`SubstituteBindings`) e dell'autorizzazione (`Authorize`), così il `TenantScope` filtra automaticamente i record caricati dai route parameters.)*

---

## 3. Guard, Autenticazione e Flussi di Sessione

### 3.1 Configurazione Guard (`config/auth.php` e `config/sanctum.php`)

- **Default Guard**: `web` (`driver: session`, `provider: users` -> `App\Models\User`).
- **API Guard (`auth:sanctum`)**:
  - **Modalità predefinita (`cookieAuth`)**: Cookie di sessione Sanctum (`HttpOnly`, `Secure`, `SameSite=Lax`, nome `__Host-fatturafacile_session` / `SESSION_COOKIE`) + protezione CSRF (`GET /sanctum/csrf-cookie` -> `XSRF-TOKEN` cookie -> header `X-XSRF-TOKEN` sulle scritture). Richiede origine `https://` presente in `SANCTUM_STATEFUL_DOMAINS` (`EnsureHttpsFrontendRequestsAreStateful`).
  - **Token Mode (`bearerAuth`, opzionale)**: Controllato da `auth.token_mode.enabled` (`AUTH_TOKEN_MODE_ENABLED`, default `false`).
    - Registrato in `CookieAuthenticationServiceProvider`: `Sanctum::getAccessTokenFromRequestUsing` restituisce `null` se `auth.token_mode.enabled` è `false`. Quindi con il flag disattivo i Bearer token personali non vengono accettati.
    - Quando abilitato, il client può inviare `token_mode: true` al login/SSO/2FA per ricevere un `PersonalAccessToken` con scadenza `SANCTUM_EXPIRATION` (default `720` minuti).
- **Portal Guard (`portal.session`)**: Bearer token opaco `portal:customer` (durata 8h) emesso dopo verifica magic link, isolato sul singolo `Contact` e `Tenant`.
- **SCIM Guard (`AuthenticateScim`)**: Bearer token per-tenant sulla tabella `scim_tokens`, isolato alle rotte `/api/v1/scim/v2/*`.
- **Integration API Keys**: Prefisso `ff_...` (modulo `Integrations`), gestite dal middleware `api.key` che popola `$request->attributes->set('api_key_scopes', [...])` con scope `<module>.<read|write>` o `<resource>:<read|write>`.

### 3.2 Flussi Principali (`AuthController`, `routes/api.php`, `routes/enterprise_auth.php`, `routes/advanced_mfa.php`)

1. **Login (`POST /api/v1/auth/login`)**:
   - Validazione: `email` (`required|email`), `password` (`required|string`), `tenant_id` (`nullable|uuid`), `token_mode` (`sometimes|boolean`), `trusted_device_token` (`sometimes|nullable|string|size:64`).
   - Verifica `cannotOpenAccess`: se `token_mode=true` e flag disattivo -> `422`; se `token_mode=false` e richiesta non proviene da dominio stateful HTTPS -> `400`.
   - Timing-safe password check (`Hash::check` anche contro `timingDummyHash()` se utente inesistente). Se errata: evento `Failed`, audit `LOGIN_FAILED`, incrementa `LoginLockout`, ritorna `401`.
   - Se account bloccato (`LoginLockout::isLocked`): ritorna `423 Locked` (`AuthProblem::AccountLocked`) con `locked_until`, `retry_after` e header `Retry-After`.
   - Controlli stato utente: `!is_active` -> `403`, `email_verified_at === null` -> `403` (`EmailNotVerified`), tutte le membership sospese via SCIM -> `403`, richiesta accesso tenant pending -> `403` (`TenantApprovalPending`) o rejected -> `403` (`TenantAccessRejected`).
   - Verifica policy tenant (`TenantSecurityPolicies`): `ConditionalAccess` (IP/Paese), `ssoOnly` (rifiuta password se non `is_platform_admin` o `BreakGlassAccess`), scadenza password (`PasswordExpired`).
   - Se 2FA attivo e non saltato da `trusted_device_token` valido: emette `challenge_token` (TTL 5 min, max 5 tentativi) con i metodi disponibili (`totp`, `email`, `sms`, `webauthn`, `push`, `recovery_code`).
   - Altrimenti: rigenera sessione (`cookieAuth`) o emette `PersonalAccessToken` (`token_mode`), registra `auth_method` (`password`/`sso`), `auth_tenant_id`, `session_started_at`, `last_activity_at`.
2. **Two-Factor Challenge (`POST /api/v1/auth/two-factor-challenge` + `/api/v1/auth/two-factor/challenge/{email,sms,webauthn/options,push,push/status}`)**:
   - Scambia `challenge_token` + codice/asserzione per completare il login nella stessa modalità (`cookie` o `token`). Supporta `remember_device: true` che rilascia un `trusted_device_token` (durata default 30 giorni).
3. **Profilo (`GET /api/v1/auth/profile`)**:
   - Restituisce dati utente (`id`, `name`, `email`, `phone`, `locale`, `is_active`, `is_platform_admin`), `permissions` (unione permessi pivot tenant attivo + `LogisticsPermissions::forUser($user)`), `active_tenant` (`id`, `name`, `country`, `role`), `tenants[]` (`id`, `name`, `role`, `permissions`).
4. **Switch Tenant (`POST /api/v1/auth/switch-tenant`)**:
   - Valida `tenant_id` (`nullable|uuid|exists:tenants,id`). Se `null`, azzera il contesto; se l'utente non appartiene al tenant -> `403`; altrimenti imposta il nuovo tenant e restituisce `{tenant_id, name, country, role}`.
5. **Logout (`POST /api/v1/auth/logout`)**:
   - Elimina `PersonalAccessToken` corrente (se token mode) o esegue `Auth::guard('web')->logout()` + `session()->invalidate()` + `regenerateToken()`.
   - Emette evento `Logout('sanctum', $user)`.
   - Se la sessione era stata aperta via SSO, calcola `data.idp_logout_url` (OIDC `end_session_endpoint` o SAML `LogoutRequest`), altrimenti `null`.
6. **Refresh (`POST /api/v1/auth/refresh`)**:
   - In cookie mode: rigenera l'ID di sessione (`$request->session()->regenerate()`) e ritorna `{auth_mode: 'cookie'}`.
   - In token mode: revoca il vecchio `PersonalAccessToken`, emette un nuovo token mantenendo `auth_method` e `auth_tenant_id`, aggiorna `MobileDeviceSession.access_token_id`, emette `AccessTokenRefreshed` e ritorna `{auth_mode: 'token', token, token_type: 'Bearer', expires_at}`.
7. **Enterprise SSO / SAML / Passkeys / SCIM**:
   - OIDC (`/api/v1/auth/sso/{discover,start,callback,exchange}`), SAML (`/api/v1/auth/saml/{start,{tenantId}/metadata,{tenantId}/acs,{tenantId}/slo}`), Passkeys/WebAuthn (`api.v1.iam.passkeys.*`), Impostazioni sicurezza (`/api/v1/settings/security/*`).

---

## 4. Multi-Tenancy, Global Scopes e Isolamento Dati

### 4.1 Risoluzione del Tenant (`IdentifyTenant`)

1. Verifica `$user->is_active !== false` (altrimenti `403 Account Disabled`).
2. Legge `tenant_id` da header `X-Tenant-Id` o query `tenant_id`.
3. Legge `declaredUserId` da `X-User-Id` o query `user_id`:
   - Se `config('tenancy.require_request_context')` è `true` (default `true`): `tenant_id` e `user_id` sono obbligatori (`400 Missing Request Context`).
   - Se `declaredUserId` è presente e non corrisponde a `$user->getKey()` (`hash_equals`): `403 User Mismatch`.
4. Se `tenant_id` è vuoto, ripiega su `$user->tenants()->first()?->id`; se ancora vuoto -> `400 Missing Tenant Context`.
5. Cerca `Tenant::find($tenantId)` (`404` se assente).
6. Verifica appartenenza `$user->belongsToTenant($tenant->id)` (`403` se non membro; le membership con `suspended_at != null` sono escluse).
7. Verifica `$tenant->status` in `[null, 'active']` (`403 Tenant Suspended`).
8. Se `$tenant->is_maintenance` e metodo HTTP non sicuro (`POST/PUT/PATCH/DELETE`): `503 Service Unavailable` con header `Retry-After: 60`.
9. Se utente ha ruolo `read_only_roles` (`['accountant_readonly']`) e metodo non sicuro e rotta non in `auth.*` o `read_only_safe_routes`: `403 Read-Only Access`.
10. Imposta `$tenantContext->setTenant($tenant)` e lo ripulisce in `finally` / `terminate()`.

### 4.2 Global Scopes

1. **`Enterprise\MultiTenant\Scopes\TenantScope`** (applicato dal trait `BelongsToTenant`):
   - Su tutte le query di lettura: filtra `WHERE tenant_id = <activeTenantId>`.
   - Se il model usa il trait marker `AllowsGlobalRecords` (lookup, traduzioni, cataloghi, dati legali condivisi): `WHERE (tenant_id = <activeTenantId> OR tenant_id IS NULL)`.
   - Senza contesto tenant attivo: se `AllowsGlobalRecords` mostra solo `tenant_id IS NULL`; altrimenti forza `WHERE 1 = 0` (nessuna riga visibile).
   - **Scrittura (`creating`/`updating`/`deleting`)**:
     - `creating`: imposta automaticamente `tenant_id` dal `TenantContext` esplicito; record globali (`tenant_id = null`) creabili solo da console, `createGlobal()`, `makeGlobal()`, `TenantContext::runAsGlobal()`, o da `is_platform_admin`.
     - `updating`/`deleting`: record con `tenant_id = null` sono **read-only** per gli utenti tenant (`AccessDeniedHttpException` -> 403), modificabili solo da `is_platform_admin` o da contesto non esplicito; inoltre un utente tenant non può cambiare `tenant_id` di un record.
2. **`Enterprise\MultiTenant\Concerns\StampsTenantFromParent`** (per tabelle figlie es. righe fattura, righe ordine, righe prima nota):
   - Non applica `TenantScope` in lettura (filtrate tramite il padre).
   - In `creating`: eredita `tenant_id` dal record padre definito in `TenantSchemaPolicy::CHILD_TABLES`, bloccando con 403 se il padre appartiene a un altro tenant o è globale (per non-platform-admin).
3. **`Enterprise\MultiTenant\Scopes\CompanyScope`** (applicato dal trait `BelongsToCompany`):
   - Isola le righe per entità legale (`company_id`), gestito da `EnsureCompanyAccess` (`X-Company-Id`).
   - Se `CompanyContext::hasActive()`: `WHERE (company_id = <activeCompanyId> OR company_id IS NULL)`.
   - Se `allowedIds()` è impostato: `WHERE (company_id IN (...) OR company_id IS NULL)`.
   - In `creating`: imposta automaticamente `company_id` se vuoto e `CompanyContext::hasActive()`.
4. **`SoftDeletingScope`**: Applicato da `Illuminate\Database\Eloquent\SoftDeletes` su tutti i `BaseEnterpriseModel` (`deleted_at IS NULL`).
5. **Data Residency & Branch**:
   - `EnforceDataResidencyMiddleware`: legge `X-Company-Id`, se la chiave BYOK (`CustomerManagedKeyEnvelope`) del tenant/entità è `suspended` o `revoked_crypto_shredded`, blocca ogni rotta (eccetto `/api/v1/sovereignty/*`) con **423 Locked** (`TENANT_CRYPTO_SHREDDED_OR_SUSPENDED`).
   - `ResolveActiveBranch`: legge `X-Active-Branch-Id` e valida i branch accessibili all'utente.

---

## 5. Ruoli, Permessi e Policy

### 5.1 Modello RBAC Ibrido

1. **Ruolo e Permessi per Tenant** (`tenant_user` pivot: `role`, `permissions` JSON array, `suspended_at`):
   - Ruoli principali presenti in `config/permissions.php`: `owner`, `admin`, `accountant`, `accountant_readonly`, `external_fiduciary`, `finance_director`, `cfo`, `ceo`, `sales`, `sales_manager`, `purchasing`, `procurement_manager`, `department_manager`, `division_director`, `warehouse`, `production`, `technician`, `service_manager`, `project_manager`, `hr`, `hr_manager`, `payroll`, `customs`, `medico`, `hse`, `secretary`, `childcare_manager`, `educator`, `dispatcher`, `operations_manager`, `manager`, `operator`, `member`.
   - **Permessi granulari**: array JSON di stringhe sul pivot `tenant_user.permissions` (es. `*`, `<module>.read`, `<module>.write`, `gl.*`, `audit.view`, `deny:<module>`, `deny:<module>.<access>`).
   - **Regola di negazione esplicita (`ModuleAccessGate`)**: `deny:<module>` o `deny:<module>.<access>` blocca l'accesso anche se il ruolo lo consentirebbe (tranne per `owner`, che non è mai bloccabile).
   - **Deleghe temporanee**: `AccessDelegations::delegatorAllows()` permette a un delegato di agire con i permessi del delegante nel periodo attivo della delega.
   - **Company-scoped Role Assignments** (`RoleAssignment` in `Modules\Platform\Identity`): se un utente ha assegnazioni limitate a specifiche `company_id` e nessuna globale (`company_id = null`), `EnsureCompanyAccess` nega l'accesso con `403 company_access_revoked` quando `X-Company-Id` non è tra quelle assegnate.
2. **Spatie Permission (`HasRoles` su `User`)**: utilizzato per ruoli/permessi di sistema dove applicabile.
3. **Policy Laravel (`App\Policies\*` e `Modules\*\Policies\*`)**:
   - Registrate in `AppServiceProvider`: `InvoicePolicy`, `QuotePolicy`, `DeliveryNotePolicy`, `SalesReturnPolicy`, `DiscountPolicyPolicy`, `SalesOrderPolicy`, `WorkOrderPolicy`, `ContactPolicy`, `PaymentPolicy`, `AppointmentPolicy`, `ServiceReportPolicy`, `ExpensePolicy` (oltre alle policy interne ai moduli).
   - Usano `ResolvesTenantMembership` (`isMember`, `hasRoleOrPermission`, `isOwnRecord`, `isVisibleRecord`).
   - Gate espliciti: `customs.manage`, `viewApiDocs` (`is_platform_admin` o email in `config('docs.allowed_emails')`).

---

## 6. Trait Condivisi (`BaseEnterpriseModel` e Controller)

Tutti i model di dominio estendono `Enterprise\Foundation\Models\BaseEnterpriseModel` (abstract, `keyType = 'string'`, `incrementing = false`, `$guarded = ['id', 'created_at', 'updated_at', 'deleted_at']`, genera UUIDv7 nel costruttore e blocca la modifica di `id` su record esistenti):

- `HasUuidV7`: generazione automatica UUIDv7 (RFC 9562) su `initialize` e `creating`.
- `BelongsToTenant`: `TenantScope` + auto-stamping `tenant_id` + protezione record globali.
- `SoftDeletes`: cancellazione logica (`deleted_at`).
- `Auditable`: integrazione con `Enterprise\AuditLedger` per tracciamento immutabile delle modifiche (su `User` usa `HasImmutableAuditTrail` con `$auditExclude`).
- `EventAware`: supporto eventi di dominio.
- `FeatureAware`: consapevolezza feature flag.
- `WorkflowAware`: integrazione con il motore di approvazioni (`Modules\Workflow`).
- `AiEnabled`: hook per funzionalità AI/Copilot.
- `HasFactory`: risoluzione factory per basename esatto del model.

Nei controller:
- `AuthorizesRequests` (in `App\Http\Controllers\Controller`).
- `App\Http\Responses\ApiResponse` (`successResponse`, `createdResponse`, `problemDetailsResponse`).

---

## 7. Struttura Esatta dei Payload HTTP (Envelope, Paginazione, Errori)

### 7.1 Risposta di Successo Standard (`ApiResponse::successResponse` / `createdResponse`)

- **Status `200 OK` / `201 Created`**:
```json
{
  "success": true,
  "message": "Operation successful",
  "data": { ... },
  "meta": {
    "masked_fields": ["..."]
  }
}
```
*(Il campo `meta` è omesso se vuoto; `AppendMaskedFieldsMeta` vi inietta `masked_fields` quando `FieldPolicyResolver` maschera campi per il caller.)*

- **Status `204 No Content`**: corpo vuoto (usato su alcune `DELETE` o endpoint `ack`).

### 7.2 Paginazione Standard e `GridQuery` (`gridPaginate()`)

Le liste usano `RequestedPerPage::resolve(default: 25)` (min `1`, max `200`, query param `per_page`) e `gridPaginate()` (`App\Support\Http\GridQuery`):
- **Query string supportata da ogni griglia**:
  - `page` (int), `per_page` (int, max 200, default 25)
  - `sort_by=<colonna>` & `sort_dir=asc|desc` (supporta `relation.column`, colonne `gridColumns()` e accessor PHP in memoria fino a `MEMORY_CAP=5000`)
  - `filter[<colonna>][]=valore` (`__empty__` seleziona NULL/vuoto)
  - `filter_like[<colonna>]=testo` (`LOWER(col) LIKE %testo% ESCAPE '!'`)
  - `grid_group_by=<colonna>`
  - `grid_values=<colonna>[&grid_scope=filtered]` -> **Intercetta la richiesta** (via `HttpResponseException`) e risponde immediatamente `200`:
    ```json
    {
      "success": true,
      "message": "Grid values retrieved successfully",
      "data": [
        { "value": "paid", "count": 42 },
        { "value": null, "count": 3 }
      ],
      "meta": { "column": "status", "truncated": false }
    }
    ```
    *(Max `VALUES_LIMIT = 1000` valori).*
- **Payload paginato**: i controller tipicamente passano il `LengthAwarePaginator` o `ResourceCollection` dentro `successResponse` o direttamente come `Resource::collection($paginator)`, producendo struttura `data` + `links` + `meta` (`current_page`, `from`, `last_page`, `links`, `path`, `per_page`, `to`, `total`) oppure `meta.pagination` secondo il singolo controller (documentato per ogni endpoint nei file `modules/*.md`).

### 7.3 Errori HTTP e RFC 7807 Problem Details

Tutte le rotte `api/*` forzano JSON (`$exceptions->shouldRenderJsonWhen(...)` in `bootstrap/app.php`).

1. **RFC 7807 (`ApiResponse::problemDetailsResponse` e `bootstrap/app.php`)** — `Content-Type: application/problem+json`:
```json
{
  "type": "https://httpstatuses.com/400",
  "title": "Bad Request",
  "status": 400,
  "detail": "Descrizione dettagliata dell'errore",
  "instance": "/api/v1/...",
  "invalid_params": [
    { "name": "field", "reason": "motivo" }
  ]
}
```
*(Il campo `invalid_params` è presente solo se non vuoto.)*

2. **401 Unauthenticated**:
   - Laravel `AuthenticationException` (token/sessione assente o scaduta):
     ```json
     { "message": "Unauthenticated." }
     ```
   - `EnforceSessionPolicy` (timeout idle/assoluto), `EnsureMobileDeviceActive` (device revocato), `AuthController::login` (credenziali errate): ritornano RFC 7807 `401` (`application/problem+json`), con eventuale `type: "urn:fatturafacile:problem:session-expired"` o header `X-Mobile-Wipe`.

3. **403 Forbidden (`AuthorizationException` / `AccessDeniedHttpException`)**:
   - Gestito globalmente in `bootstrap/app.php` (escluso `SodDocumentConflictException`):
     ```json
     {
       "type": "urn:fatturafacile:problem:permission-denied",
       "title": "Forbidden",
       "status": 403,
       "code": "permission_denied",
       "detail": "This action is unauthorized.",
       "message": "This action is unauthorized."
     }
     ```
   - Altri `code` 403 da `AuthProblem`: `company_access_revoked`, `mfa_required`, `mfa_cannot_be_disabled`, `conditional_access_denied`, `mfa_method_not_allowed`.

4. **404 Not Found**:
   - `ModelNotFoundException` / `NotFoundHttpException`: JSON standard Laravel `{"message": "..."}` con status `404` (oppure `problemDetailsResponse` quando esplicitato nel controller/middleware come `IdentifyTenant`).

5. **422 Unprocessable Entity (Validazione)**:
   - Gestito da `LocalizedAttributeValidator` (nomi attributi tradotti da `lang/<locale>/validation_attributes.php`):
     ```json
     {
       "message": "The given data was invalid.",
       "errors": {
         "field_name": ["Messaggio di errore localizzato."]
       }
     }
     ```
   - Alcuni errori di business/idempotenza usano invece `problemDetailsResponse(..., 422)`.

6. **423 Locked**:
   - Account bloccato (`AuthProblem::AccountLocked` + `locked_until`, `retry_after`, header `Retry-After`) oppure Data Residency key suspended/crypto-shredded (`EnforceDataResidencyMiddleware`).

7. **429 Too Many Requests / 500 Internal Server Error**:
   - `429`: Throttle exceeded (`Retry-After`, `X-RateLimit-Limit`, `X-RateLimit-Remaining`).
   - `500`: JSON standard Laravel (`{"message": "Server Error"}` con `APP_DEBUG=false`).

### 7.4 Header di Ottimizzazione e Sicurezza Applicativi

- **`Idempotency-Key`** (`EnforceIdempotency` su `POST/PUT/PATCH/DELETE`): memorizza risposta `< 500` (non file/stream, <= 1MB) per 24h per `(user_id, key)`. Retry identico restituisce la risposta salvata + `Idempotent-Replayed: true`; payload/metodo/path diverso -> `422`; richiesta concorrente in corso -> `409`.
- **`ETag` / `If-Match` / `If-None-Match`** (`HandleConditionalRequests` sulle risorse in `config('platform.etag_resources')`): `GET` con `If-None-Match` corrispondente -> `304 Not Modified`; `PUT/PATCH/DELETE` con `If-Match` non corrispondente -> `412 Precondition Failed` (`application/problem+json`).

---

## 8. Rate Limiting (`AppServiceProvider`)

| Limiter | Limite | Chiave di Bucket |
|---|---|---|
| `api` | `300 / min` | `$user->getKey()` oppure IP |
| `web-public` | `60 / min` (`sanctum.csrf-cookie`), `240 / min` (altri) | IP |
| `login` | `5 / min` per account AND `20 / min` per IP | `account:<email>` e `ip:<ip>` |
| `sensitive-system` | `10 / min` | `sensitive:<userId\|ip>:<X-Tenant-Id>` |
| `invitation` | `20 / min` | `invitation:<ip>` |
| `health` | `120 / min` | `health:<ip>` |
| `registration` | `5 / min` per IP AND `3 / ora` per email | `ip:<ip>` e `email:<email>` |
| `email-verification` | `20 / min` | IP |
| `verification-resend` | `3 / min` per IP AND `5 / ora` per email | `ip:<ip>` e `email:<email>` |
| `password-reset-request` | `5 / min` per IP (+ config per email/ora) | IP |
| `password-reset-attempt` | `20 / min` | IP |
| `password-change` | `6 / min` | `user:<userId\|ip>` |
| `two-factor-challenge` | `10 / min` per challenge token AND `30 / min` per IP | `challenge:<sha256>` e `ip:<ip>` |
| *(inline route)* | `6/1`, `10/1`, `20/1`, `30/1`, `60/1`, `90/1`, `300/1` | Variabili per endpoint (SSO, SAML, SCIM, MFA push) |
