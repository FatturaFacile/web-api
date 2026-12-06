# Modulo: APP V1 AUDIT

Totale endpoint: **10**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/audit/history/{resourceType}/{resourceId}` | `audit.history` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT|PATCH|DELETE|POST` | `/api/v1/audit/history/{resourceType}/{resourceId}` | `audit.history.reject-mutation` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@rejectMutation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/audit-logs` | `settings.audit-logs.index` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/audit-logs/archive` | `settings.audit-logs.archive` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@archive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/settings/audit-logs/exports` | `settings.audit-logs.exports.store` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/audit-logs/exports/{id}` | `settings.audit-logs.exports.show` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/audit-logs/exports/{id}/download` | `settings.audit-logs.exports.download` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@download` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/audit-logs/integrity` | `settings.audit-logs.integrity` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@integrity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/settings/audit-logs/integrity/verify` | `settings.audit-logs.integrity.verify` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT|PATCH|DELETE|POST` | `/api/v1/settings/audit-logs/{entry}` | `settings.audit-logs.reject-mutation` | `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@rejectMutation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/audit/history/{resourceType}/{resourceId}`

- **Route Name**: `audit.history`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `resourceType`, `resourceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Audit\ResourceHistoryItemResource`
  - `id`: `$item->id`
  - `sequence`: `$item->sequence`
  - `occurred_at`: `$item->occurredAt`
  - `action`: `$item->action`
  - `category`: `$item->category`
  - `display_actor`: `$item->displayActor`
  - `display_impersonator`: `$item->displayImpersonator`
  - `channel`: `$item->channel`
  - `changed_fields`: `$item->changedFields`
  - `changes`: `$item->changes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!Gate::forUser($request->user())->allows('audit-ledger.history', [$resourceType]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH|DELETE|POST /api/v1/audit/history/{resourceType}/{resourceId}`

- **Route Name**: `audit.history.reject-mutation`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@rejectMutation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `resourceType`, `resourceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/audit-logs`

- **Route Name**: `settings.audit-logs.index`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `limit` (default: `SearchAuditEntriesQuery::DEFAULT_LIMIT`)
  - `cursor`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\SearchAuditEntriesRequest`
  - `authorize()`: `return Gate::forUser($this->user())->allows('audit-ledger.search');`
  - **Regole**:
    - `__raw__`: `return ['from' => ['nullable', 'date_format:Y-m-d'], 'to' => ['nullable', 'date_format:Y-m-d', 'after_or_equal:from'], 'cursor' => ['nullable', 'string', 'max:100'], 'limit' => ['nullable', 'integer', 'min:1', 'max:200']] + $this->filterRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditEntryResource`
  - `id`: `$entry->id`
  - `sequence`: `$entry->sequence`
  - `occurred_at`: `$entry->occurredAt`
  - `tenant_id`: `$entry->tenantId`
  - `company_id`: `$entry->companyId`
  - `category`: `$entry->category`
  - `module`: `$entry->moduleCode`
  - `action`: `$entry->action`
  - `resource_type`: `$entry->resourceType`
  - `resource_id`: `$entry->resourceId`
  - `actor_type`: `$entry->actorType`
  - `actor_ref`: `$entry->actorRef`
  - `display_actor`: `$entry->displayActor`
  - `impersonator_ref`: `$entry->impersonatorRef`
  - `display_impersonator`: `$entry->displayImpersonator`
  - `changes`: `$entry->changes`
  - `context`: `$entry->context`
  - `previous_hash`: `$entry->previousHash`
  - `hash`: `$entry->hash`
  - `key_version`: `$entry->keyVersion`
  - `hash_version`: `$entry->hashVersion`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/audit-logs/archive`

- **Route Name**: `settings.audit-logs.archive`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@archive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `restore_id`
  - `cursor`
  - `limit` (default: `ListArchivedEntriesQuery::DEFAULT_LIMIT`)
  - `verify`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\ListArchivedAuditEntriesRequest`
  - `authorize()`: `return Gate::forUser($this->user())->allows('audit-ledger.search');`
  - **Regole**:
    - `restore_id`: `['nullable', 'uuid']`
    - `cursor`: `['nullable', 'string', 'regex:/^\d{1,12}$/']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`
    - `verify`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditEntryResource`
  - `id`: `$entry->id`
  - `sequence`: `$entry->sequence`
  - `occurred_at`: `$entry->occurredAt`
  - `tenant_id`: `$entry->tenantId`
  - `company_id`: `$entry->companyId`
  - `category`: `$entry->category`
  - `module`: `$entry->moduleCode`
  - `action`: `$entry->action`
  - `resource_type`: `$entry->resourceType`
  - `resource_id`: `$entry->resourceId`
  - `actor_type`: `$entry->actorType`
  - `actor_ref`: `$entry->actorRef`
  - `display_actor`: `$entry->displayActor`
  - `impersonator_ref`: `$entry->impersonatorRef`
  - `display_impersonator`: `$entry->displayImpersonator`
  - `changes`: `$entry->changes`
  - `context`: `$entry->context`
  - `previous_hash`: `$entry->previousHash`
  - `hash`: `$entry->hash`
  - `key_version`: `$entry->keyVersion`
  - `hash_version`: `$entry->hashVersion`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_string($restoreId) || $restoreId === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/audit-logs/exports`

- **Route Name**: `settings.audit-logs.exports.store`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\ExportAuditRequest`
  - `authorize()`: `return Gate::forUser($this->user())->allows('audit-ledger.export');`
  - `prepareForValidation()`: `$key = $this->header('Idempotency-Key');
if (is_string($key) && $key !== '') {
    $this->merge(['idempotency_key' => $key]);
}`
  - **Regole**:
    - `__raw__`: `return ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from'], 'idempotency_key' => ['nullable', 'string', 'max:120']] + $this->filterRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditExportResource`
  - `id`: `$export->id`
  - `status`: `$export->status`
  - `from`: `$export->from_date->toDateString()`
  - `to`: `$export->to_date->toDateString()`
  - `filters`: `$export->filters ?? []`
  - `entries_count`: `$export->entries_count`
  - `from_sequence`: `$export->from_sequence`
  - `to_sequence`: `$export->to_sequence`
  - `start_hash`: `$export->start_hash`
  - `end_hash`: `$export->end_hash`
  - `verification_outcome`: `$export->verification_outcome`
  - `sha256`: `$export->sha256`
  - `signature`: `$export->signature`
  - `error`: `$export->status === AuditExport::STATUS_FAILED ? 'export_failed' : null`
  - `created_at`: `$export->created_at?->toIso8601String()`
  - `completed_at`: `$export->completed_at?->toIso8601String()`
  - `download_url`: `$export->status === AuditExport::STATUS_COMPLETED ? url('/api/v1/settings/audit-logs/exports/' . $export->id . '/download') : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/audit-logs/exports/{id}`

- **Route Name**: `settings.audit-logs.exports.show`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Audit\AuditExportResource`
  - `id`: `$export->id`
  - `status`: `$export->status`
  - `from`: `$export->from_date->toDateString()`
  - `to`: `$export->to_date->toDateString()`
  - `filters`: `$export->filters ?? []`
  - `entries_count`: `$export->entries_count`
  - `from_sequence`: `$export->from_sequence`
  - `to_sequence`: `$export->to_sequence`
  - `start_hash`: `$export->start_hash`
  - `end_hash`: `$export->end_hash`
  - `verification_outcome`: `$export->verification_outcome`
  - `sha256`: `$export->sha256`
  - `signature`: `$export->signature`
  - `error`: `$export->status === AuditExport::STATUS_FAILED ? 'export_failed' : null`
  - `created_at`: `$export->created_at?->toIso8601String()`
  - `completed_at`: `$export->completed_at?->toIso8601String()`
  - `download_url`: `$export->status === AuditExport::STATUS_COMPLETED ? url('/api/v1/settings/audit-logs/exports/' . $export->id . '/download') : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$export instanceof AuditExport)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/audit-logs/exports/{id}/download`

- **Route Name**: `settings.audit-logs.exports.download`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerExportController@download`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$export instanceof AuditExport || $export->status !== AuditExport::STATUS_COMPLETED || $export->path === null)`
  - Branch: `if (!$disk->exists($export->path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/audit-logs/integrity`

- **Route Name**: `settings.audit-logs.integrity`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@integrity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Audit\AuditCheckpointResource`
  - `id`: `$checkpoint->id`
  - `type`: `$checkpoint->type`
  - `period_ref`: `$checkpoint->period_ref`
  - `sequence`: `$checkpoint->sequence`
  - `hash`: `$checkpoint->hash`
  - `signature`: `$checkpoint->signature`
  - `key_version`: `$checkpoint->key_version`
  - `created_at`: `$checkpoint->created_at->toIso8601String()`
  - `anchored_at`: `$checkpoint->anchored_at?->toIso8601String()`
  - `anchor_uri`: `$checkpoint->anchor_uri`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/audit-logs/integrity/verify`

- **Route Name**: `settings.audit-logs.integrity.verify`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\VerifyAuditIntegrityRunRequest`
  - `authorize()`: `return Gate::forUser($this->user())->allows('audit-ledger.verify');`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditIntegrityRunResource`
  - `__raw__`: `GetIntegrityStatusQuery::run($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (VerificationAlreadyRunning)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH|DELETE|POST /api/v1/settings/audit-logs/{entry}`

- **Route Name**: `settings.audit-logs.reject-mutation`
- **Action**: `App\Http\Controllers\Api\V1\Audit\AuditLedgerController@rejectMutation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `entry`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

