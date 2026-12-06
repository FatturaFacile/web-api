# Modulo: SIEM ACCESS LOGS

Totale endpoint: **15**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/security/access-logs` | `siem.access-logs.index` | `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/access-logs/verify-chain` | `siem.access-logs.verify-chain` | `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@verifyChain` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `POST` | `/api/v1/security/compliance-exports` | `siem.compliance-exports.store` | `Modules\SiemAccessLogs\Http\Controllers\ComplianceExportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/dashboard` | `siem.dashboard` | `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/me/sessions` | `siem.me.sessions.index` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@mine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/security/me/sessions/revoke-all` | `siem.me.sessions.revoke-all` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeAllMine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/security/me/sessions/{id}` | `siem.me.sessions.revoke` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeMine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/security/personal-data-journal` | `siem.personal-data-journal.index` | `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@journal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/sessions` | `siem.sessions.index` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `POST` | `/api/v1/security/sessions/revoke-all` | `siem.sessions.revoke-all` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeAll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `DELETE` | `/api/v1/security/sessions/{id}` | `siem.sessions.revoke` | `Modules\SiemAccessLogs\Http\Controllers\SessionController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/technical-errors` | `siem.technical-errors.index` | `Modules\SiemAccessLogs\Http\Controllers\TechnicalLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `GET|HEAD` | `/api/v1/security/technical-errors/trace/{traceId}` | `siem.technical-errors.trace` | `Modules\SiemAccessLogs\Http\Controllers\TechnicalLogController@trace` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem` |
| `POST` | `/api/v1/telemetry/errors` | `siem.telemetry.errors.store` | `Modules\SiemAccessLogs\Http\Controllers\TelemetryController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:240,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/telemetry/errors/public` | `siem.telemetry.errors.public` | `Modules\SiemAccessLogs\Http\Controllers\TelemetryController@storePublic` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/security/access-logs`

- **Route Name**: `siem.access-logs.index`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\AccessLogSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `event_type`: `['nullable', Rule::enum(AccessEventType::class)]`
    - `user_id`: `['nullable', 'uuid']`
    - `ip_address`: `['nullable', 'ip']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `sysadmin_only`: `['nullable', 'boolean']`
    - `anomaly`: `['nullable', Rule::enum(AccessAnomaly::class)]`
    - `anomalies_only`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\AccessLogResource`
  - `id`: `$this->id`
  - `chain_sequence`: `$this->chain_sequence`
  - `event_type`: `$this->event_type->value`
  - `anomaly`: `$this->anomaly?->value`
  - `user`: `$this->user`
  - `user_id`: `$this->user_id`
  - `email_attempted`: `$this->email_attempted`
  - `ip_address`: `$this->ip_address`
  - `geo_country_code`: `$this->geo_country_code`
  - `geo_city`: `$this->geo_city`
  - `geo_latitude`: `$this->geo_latitude === null ? null : (float) $this->geo_latitude`
  - `geo_longitude`: `$this->geo_longitude === null ? null : (float) $this->geo_longitude`
  - `user_agent`: `$this->user_agent`
  - `client_platform`: `$this->client_platform->value`
  - `device_fingerprint`: `$this->device_fingerprint`
  - `is_sysadmin_action`: `$this->is_sysadmin_action`
  - `metadata`: `$this->metadata ?? []`
  - `occurred_at`: `$this->occurred_at->clone()->utc()->toIso8601String()`
  - `previous_hash`: `$this->previous_hash`
  - `immutable_hash`: `$this->immutable_hash`
  - `hash_verified`: `hash_equals((new HashChain())->hash($this->previous_hash, $this->chainPayload()), (string) $this->immutable_hash)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/access-logs/verify-chain`

- **Route Name**: `siem.access-logs.verify-chain`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@verifyChain`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['access_log' => $verifier->verify(UserAccessLog::class, $tenantId), 'personal_data_journal' => $verifier->verify(PersonalDataAccessAuditLog::class, $tenantId)], $this->message('chain_verified'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/security/compliance-exports`

- **Route Name**: `siem.compliance-exports.store`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\ComplianceExportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\ComplianceExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(['IT', 'CH'])]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `administrator_access_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($package, $this->message('export_generated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/dashboard`

- **Route Name**: `siem.dashboard`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($this->tenantId()), $this->message('dashboard'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/me/sessions`

- **Route Name**: `siem.me.sessions.index`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@mine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/security/me/sessions/revoke-all`

- **Route Name**: `siem.me.sessions.revoke-all`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeAllMine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\RevokeAllSessionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `except_current`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['revoked' => $count], $this->message('sessions_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/security/me/sessions/{id}`

- **Route Name**: `siem.me.sessions.revoke`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeMine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\SessionResource`
  - `id`: `$this->id`
  - `user`: `$this->user`
  - `user_id`: `$this->user_id`
  - `client_platform`: `$this->client_platform->value`
  - `ip_address`: `$this->ip_address`
  - `geo_country_code`: `$this->geo_country_code`
  - `geo_city`: `$this->geo_city`
  - `user_agent`: `$this->user_agent`
  - `device_fingerprint`: `$this->device_fingerprint`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by_user_id`: `$this->revoked_by_user_id`
  - `revocation_reason`: `$this->revocation_reason`
  - `is_current`: `$this->currentSessionId !== null && $this->currentSessionId === (string) $this->id`
  - `status`: `$this->isRevoked() ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/personal-data-journal`

- **Route Name**: `siem.personal-data-journal.index`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\AccessLogController@journal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\PersonalDataJournalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `entity_type`: `['nullable', 'string', 'max:120']`
    - `actor_user_id`: `['nullable', 'uuid']`
    - `action`: `['nullable', Rule::enum(DataAccessAction::class)]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\PersonalDataJournalResource`
  - `id`: `$this->id`
  - `chain_sequence`: `$this->chain_sequence`
  - `actor_user_id`: `$this->actor_user_id`
  - `actor`: `$this->actor`
  - `subject_entity_type`: `$this->subject_entity_type`
  - `subject_entity_id`: `$this->subject_entity_id`
  - `action`: `$this->action->value`
  - `trace_id`: `$this->trace_id`
  - `ip_address`: `$this->ip_address`
  - `occurred_at`: `$this->occurred_at->clone()->utc()->toIso8601String()`
  - `immutable_hash`: `$this->immutable_hash`
  - `hash_verified`: `hash_equals((new HashChain())->hash($this->previous_hash, $this->chainPayload()), (string) $this->immutable_hash)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/sessions`

- **Route Name**: `siem.sessions.index`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/security/sessions/revoke-all`

- **Route Name**: `siem.sessions.revoke-all`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@revokeAll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\RevokeAllSessionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `except_current`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['revoked' => $count], $this->message('sessions_revoked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/security/sessions/{id}`

- **Route Name**: `siem.sessions.revoke`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\SessionController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\SessionListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`
    - `client_platform`: `['nullable', Rule::enum(ClientPlatform::class)]`
    - `ip_address`: `['nullable', 'ip']`
    - `status`: `['nullable', Rule::in(['active', 'revoked', 'all'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\SessionResource`
  - `id`: `$this->id`
  - `user`: `$this->user`
  - `user_id`: `$this->user_id`
  - `client_platform`: `$this->client_platform->value`
  - `ip_address`: `$this->ip_address`
  - `geo_country_code`: `$this->geo_country_code`
  - `geo_city`: `$this->geo_city`
  - `user_agent`: `$this->user_agent`
  - `device_fingerprint`: `$this->device_fingerprint`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `last_activity_at`: `$this->last_activity_at->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revoked_by_user_id`: `$this->revoked_by_user_id`
  - `revocation_reason`: `$this->revocation_reason`
  - `is_current`: `$this->currentSessionId !== null && $this->currentSessionId === (string) $this->id`
  - `status`: `$this->isRevoked() ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/technical-errors`

- **Route Name**: `siem.technical-errors.index`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\TechnicalLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\TechnicalErrorSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `trace_id`: `['nullable', 'string', 'regex:/^[0-9a-fA-F]{32}$/']`
    - `service_component`: `['nullable', Rule::enum(ServiceComponent::class)]`
    - `severity`: `['nullable', Rule::enum(ErrorSeverity::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `bucket`: `['nullable', Rule::in(['hour', 'day'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\TechnicalErrorResource`
  - `id`: `$this->id`
  - `trace_id`: `$this->trace_id`
  - `span_id`: `$this->span_id`
  - `service_component`: `$this->service_component->value`
  - `severity`: `$this->severity->value`
  - `exception_class`: `$this->exception_class`
  - `message`: `$this->message`
  - `stack_trace_sanitized`: `$this->stack_trace_sanitized`
  - `request_route`: `$this->request_route`
  - `http_status_code`: `$this->http_status_code`
  - `context_sanitized`: `$this->context_sanitized ?? []`
  - `occurred_at`: `$this->occurred_at->clone()->utc()->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/security/technical-errors/trace/{traceId}`

- **Route Name**: `siem.technical-errors.trace`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\TechnicalLogController@trace`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:siem`

#### Parametri di Route e Query String
- **Route Params**: `traceId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\TechnicalErrorSearchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `trace_id`: `['nullable', 'string', 'regex:/^[0-9a-fA-F]{32}$/']`
    - `service_component`: `['nullable', Rule::enum(ServiceComponent::class)]`
    - `severity`: `['nullable', Rule::enum(ErrorSeverity::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `bucket`: `['nullable', Rule::in(['hour', 'day'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SiemAccessLogs\Http\Resources\TechnicalErrorResource`
  - `id`: `$this->id`
  - `trace_id`: `$this->trace_id`
  - `span_id`: `$this->span_id`
  - `service_component`: `$this->service_component->value`
  - `severity`: `$this->severity->value`
  - `exception_class`: `$this->exception_class`
  - `message`: `$this->message`
  - `stack_trace_sanitized`: `$this->stack_trace_sanitized`
  - `request_route`: `$this->request_route`
  - `http_status_code`: `$this->http_status_code`
  - `context_sanitized`: `$this->context_sanitized ?? []`
  - `occurred_at`: `$this->occurred_at->clone()->utc()->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/telemetry/errors`

- **Route Name**: `siem.telemetry.errors.store`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\TelemetryController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:240,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\IngestTelemetryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `errors`: `['required', 'array', 'min:1', 'max:100']`
    - `errors.*.trace_id`: `['nullable', 'string', 'size:32']`
    - `errors.*.span_id`: `['nullable', 'string', 'size:16']`
    - `errors.*.service_component`: `['required', Rule::enum(ServiceComponent::class)]`
    - `errors.*.severity`: `['nullable', Rule::enum(ErrorSeverity::class)]`
    - `errors.*.exception_class`: `['nullable', 'string', 'max:255']`
    - `errors.*.message`: `['required', 'string', 'max:4000']`
    - `errors.*.stack_trace`: `['nullable', 'string', 'max:40000']`
    - `errors.*.request_route`: `['nullable', 'string', 'max:255']`
    - `errors.*.http_status_code`: `['nullable', 'integer', 'between:100,599']`
    - `errors.*.context`: `['nullable', 'array']`
    - `errors.*.occurred_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['accepted' => count($stored)], $this->message('telemetry_ingested'), 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/telemetry/errors/public`

- **Route Name**: `siem.telemetry.errors.public`
- **Action**: `Modules\SiemAccessLogs\Http\Controllers\TelemetryController@storePublic`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SiemAccessLogs\Http\Requests\IngestTelemetryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `errors`: `['required', 'array', 'min:1', 'max:100']`
    - `errors.*.trace_id`: `['nullable', 'string', 'size:32']`
    - `errors.*.span_id`: `['nullable', 'string', 'size:16']`
    - `errors.*.service_component`: `['required', Rule::enum(ServiceComponent::class)]`
    - `errors.*.severity`: `['nullable', Rule::enum(ErrorSeverity::class)]`
    - `errors.*.exception_class`: `['nullable', 'string', 'max:255']`
    - `errors.*.message`: `['required', 'string', 'max:4000']`
    - `errors.*.stack_trace`: `['nullable', 'string', 'max:40000']`
    - `errors.*.request_route`: `['nullable', 'string', 'max:255']`
    - `errors.*.http_status_code`: `['nullable', 'integer', 'between:100,599']`
    - `errors.*.context`: `['nullable', 'array']`
    - `errors.*.occurred_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['accepted' => count($stored)], $this->message('telemetry_ingested'), 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

