# Modulo: DIGITAL PRESERVATION

Totale endpoint: **23**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/preservation/audit-logs` | `preservation.audit-logs.index` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationAuditLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches` | `preservation.batches.index` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/batches` | `preservation.batches.store` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches/{id}` | `preservation.batches.show` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/batches/{id}/dispatch` | `preservation.batches.dispatch` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches/{id}/export-pdd` | `preservation.batches.export` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@exportPdd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches/{id}/gebuev-manifest` | `preservation.batches.gebuev-manifest` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@manifest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches/{id}/integrity-audit-report` | `preservation.batches.audit-report` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/batches/{id}/periodic-checks` | `preservation.batches.checks.index` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@checks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/batches/{id}/periodic-checks` | `preservation.batches.checks.run` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@runChecks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/batches/{id}/seal` | `preservation.batches.seal` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@seal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/batches/{id}/verify` | `preservation.batches.verify` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/configuration` | `preservation.configuration.show` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `PUT` | `/api/v1/preservation/configuration` | `preservation.configuration.update` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/configuration/test-connection` | `preservation.configuration.test` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/dashboard` | `preservation.dashboard` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationDashboardController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/gebuev/dossiers` | `preservation.gebuev.dossiers.index` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@dossiers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/gebuev/dossiers` | `preservation.gebuev.dossiers.store` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@storeDossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/gebuev/dossiers/{id}/approve` | `preservation.gebuev.dossiers.approve` | `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@approveDossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/items` | `preservation.items.index` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/items/{id}/export-pdd` | `preservation.items.export` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@exportPdd` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `GET|HEAD` | `/api/v1/preservation/items/{id}/merkle-proof` | `preservation.items.merkle-proof` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@merkleProof` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |
| `POST` | `/api/v1/preservation/items/{id}/verify` | `preservation.items.verify` | `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/preservation/audit-logs`

- **Route Name**: `preservation.audit-logs.index`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationAuditLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `action`
  - `batch_id`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches`

- **Route Name**: `preservation.batches.index`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `jurisdiction`
  - `document_category`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/batches`

- **Route Name**: `preservation.batches.store`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DigitalPreservation\Presentation\Http\Requests\CreatePreservationBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_category`: `['required', Rule::enum(DocumentCategory::class)]`
    - `period_from`: `['required', 'date']`
    - `period_to`: `['required', 'date', 'after_or_equal:period_from']`
    - `jurisdiction`: `['nullable', Rule::enum(JurisdictionMode::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationBatchResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `status`: `$this->status->value`
  - `document_category`: `$this->document_category->value`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `item_count`: `$this->item_count`
  - `total_size_bytes`: `$this->total_size_bytes`
  - `pdv_sha256`: `$this->pdv_sha256`
  - `pda_sha256`: `$this->pda_sha256`
  - `merkle_root_sha256`: `$this->merkle_root_sha256`
  - `previous_batch_sha256`: `$this->previous_batch_sha256`
  - `rfc3161_gen_time`: `$this->rfc3161_gen_time?->toIso8601String()`
  - `external_conservator_id`: `$this->external_conservator_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `has_timestamp`: `$this->rfc3161_token_path !== null`
  - `has_rdv`: `$this->rdv_receipt_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches/{id}`

- **Route Name**: `preservation.batches.show`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationItemResource`
  - `id`: `$this->id`
  - `batch_id`: `$this->preservation_batch_id`
  - `batch_number`: `$this->relationLoaded('batch') ? $this->batch->batch_number : null`
  - `document_uuid`: `$this->document_uuid`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toDateString()`
  - `counterparty_name`: `$this->counterparty_name`
  - `counterparty_tax_id`: `$this->counterparty_tax_id`
  - `original_filename`: `$this->original_filename`
  - `archived_filename`: `$this->archived_filename`
  - `mime_type`: `$this->mime_type`
  - `is_pdfa_compliant`: `$this->is_pdfa_compliant`
  - `pdfa_conformance_level`: `$this->pdfa_conformance_level`
  - `file_size_bytes`: `$this->file_size_bytes`
  - `sha256_hash`: `$this->sha256_hash`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `jurisdiction`: `$this->relationLoaded('batch') ? $this->batch->jurisdiction->value : null`
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationBatchResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `status`: `$this->status->value`
  - `document_category`: `$this->document_category->value`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `item_count`: `$this->item_count`
  - `total_size_bytes`: `$this->total_size_bytes`
  - `pdv_sha256`: `$this->pdv_sha256`
  - `pda_sha256`: `$this->pda_sha256`
  - `merkle_root_sha256`: `$this->merkle_root_sha256`
  - `previous_batch_sha256`: `$this->previous_batch_sha256`
  - `rfc3161_gen_time`: `$this->rfc3161_gen_time?->toIso8601String()`
  - `external_conservator_id`: `$this->external_conservator_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `has_timestamp`: `$this->rfc3161_token_path !== null`
  - `has_rdv`: `$this->rdv_receipt_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $detail['batch']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/batches/{id}/dispatch`

- **Route Name**: `preservation.batches.dispatch`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationBatchResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `status`: `$this->status->value`
  - `document_category`: `$this->document_category->value`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `item_count`: `$this->item_count`
  - `total_size_bytes`: `$this->total_size_bytes`
  - `pdv_sha256`: `$this->pdv_sha256`
  - `pda_sha256`: `$this->pda_sha256`
  - `merkle_root_sha256`: `$this->merkle_root_sha256`
  - `previous_batch_sha256`: `$this->previous_batch_sha256`
  - `rfc3161_gen_time`: `$this->rfc3161_gen_time?->toIso8601String()`
  - `external_conservator_id`: `$this->external_conservator_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `has_timestamp`: `$this->rfc3161_token_path !== null`
  - `has_rdv`: `$this->rdv_receipt_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches/{id}/export-pdd`

- **Route Name**: `preservation.batches.export`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@exportPdd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (PreservationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches/{id}/gebuev-manifest`

- **Route Name**: `preservation.batches.gebuev-manifest`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@manifest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->manifest($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches/{id}/integrity-audit-report`

- **Route Name**: `preservation.batches.audit-report`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->report($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/batches/{id}/periodic-checks`

- **Route Name**: `preservation.batches.checks.index`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@checks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PeriodicCheckResource`
  - `id`: `$this->id`
  - `preservation_batch_id`: `$this->preservation_batch_id`
  - `check_type`: `$this->check_type->value`
  - `passed`: `$this->passed`
  - `files_checked`: `$this->files_checked`
  - `files_failed`: `$this->files_failed`
  - `details`: `$this->details_json ?? (object) []`
  - `performed_at`: `$this->performed_at->toIso8601String()`
  - `performed_by`: `$this->performed_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/batches/{id}/periodic-checks`

- **Route Name**: `preservation.batches.checks.run`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@runChecks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PeriodicCheckResource`
  - `id`: `$this->id`
  - `preservation_batch_id`: `$this->preservation_batch_id`
  - `check_type`: `$this->check_type->value`
  - `passed`: `$this->passed`
  - `files_checked`: `$this->files_checked`
  - `files_failed`: `$this->files_failed`
  - `details`: `$this->details_json ?? (object) []`
  - `performed_at`: `$this->performed_at->toIso8601String()`
  - `performed_by`: `$this->performed_by`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/batches/{id}/seal`

- **Route Name**: `preservation.batches.seal`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@seal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationBatchResource`
  - `id`: `$this->id`
  - `batch_number`: `$this->batch_number`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `status`: `$this->status->value`
  - `document_category`: `$this->document_category->value`
  - `period_from`: `$this->period_from->toDateString()`
  - `period_to`: `$this->period_to->toDateString()`
  - `item_count`: `$this->item_count`
  - `total_size_bytes`: `$this->total_size_bytes`
  - `pdv_sha256`: `$this->pdv_sha256`
  - `pda_sha256`: `$this->pda_sha256`
  - `merkle_root_sha256`: `$this->merkle_root_sha256`
  - `previous_batch_sha256`: `$this->previous_batch_sha256`
  - `rfc3161_gen_time`: `$this->rfc3161_gen_time?->toIso8601String()`
  - `external_conservator_id`: `$this->external_conservator_id`
  - `retention_until`: `$this->retention_until?->toDateString()`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `has_timestamp`: `$this->rfc3161_token_path !== null`
  - `has_rdv`: `$this->rdv_receipt_path !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/batches/{id}/verify`

- **Route Name**: `preservation.batches.verify`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationBatchController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new VerifyPreservationIntegrityCommand(batchId: $id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatch::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/configuration`

- **Route Name**: `preservation.configuration.show`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationConfigurationResource`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider`: `$this->provider->value`
  - `has_credentials`: `!empty($this->credentials)`
  - `preservation_officer_name`: `$this->preservation_officer_name`
  - `preservation_officer_tax_code`: `$this->preservation_officer_tax_code`
  - `tsa_url`: `$this->tsa_url`
  - `has_tsa_credentials`: `!empty($this->tsa_credentials)`
  - `auto_seal_frequency`: `$this->auto_seal_frequency->value`
  - `default_retention_years`: `$this->default_retention_years`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/preservation/configuration`

- **Route Name**: `preservation.configuration.update`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DigitalPreservation\Presentation\Http\Requests\UpdatePreservationConfigurationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::enum(JurisdictionMode::class)]`
    - `provider`: `['required', Rule::enum(PreservationProvider::class)]`
    - `credentials`: `['nullable', 'array']`
    - `preservation_officer_name`: `['nullable', 'string', 'max:200']`
    - `preservation_officer_tax_code`: `['nullable', 'string', 'max:32']`
    - `tsa_url`: `['nullable', 'url:https', 'max:500']`
    - `tsa_credentials`: `['nullable', 'array']`
    - `auto_seal_frequency`: `['required', Rule::enum(AutoSealFrequency::class)]`
    - `default_retention_years`: `['required', 'integer', 'min:10', 'max:50']`
    - `is_active`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\PreservationConfigurationResource`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `provider`: `$this->provider->value`
  - `has_credentials`: `!empty($this->credentials)`
  - `preservation_officer_name`: `$this->preservation_officer_name`
  - `preservation_officer_tax_code`: `$this->preservation_officer_tax_code`
  - `tsa_url`: `$this->tsa_url`
  - `has_tsa_credentials`: `!empty($this->tsa_credentials)`
  - `auto_seal_frequency`: `$this->auto_seal_frequency->value`
  - `default_retention_years`: `$this->default_retention_years`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/configuration/test-connection`

- **Route Name**: `preservation.configuration.test`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationConfigurationController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['ok' => $ok, 'message' => $ok ? 'Connection successful.' : 'The conservator could not be reached or refused the credentials.', 'provider' => $configuration->provider->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/dashboard`

- **Route Name**: `preservation.dashboard`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationDashboardController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(new GetPreservationDashboardStatsQuery()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/gebuev/dossiers`

- **Route Name**: `preservation.gebuev.dossiers.index`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@dossiers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\ProcedureDossierResource`
  - `id`: `$this->id`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `organisation_description`: `$this->organisation_description`
  - `responsibilities`: `$this->responsibilities`
  - `process_description`: `$this->process_description`
  - `technical_description`: `$this->technical_description`
  - `security_measures`: `$this->security_measures`
  - `periodic_check_policy`: `$this->periodic_check_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `status`: `$this->status->value`
  - `content_sha256`: `$this->content_sha256`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/gebuev/dossiers`

- **Route Name**: `preservation.gebuev.dossiers.store`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@storeDossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DigitalPreservation\Presentation\Http\Requests\StoreProcedureDossierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:200']`
    - `organisation_description`: `['required', 'string', 'max:20000']`
    - `responsibilities`: `['required', 'string', 'max:20000']`
    - `process_description`: `['required', 'string', 'max:20000']`
    - `technical_description`: `['required', 'string', 'max:20000']`
    - `security_measures`: `['required', 'string', 'max:20000']`
    - `periodic_check_policy`: `['required', 'string', 'max:20000']`
    - `valid_from`: `['required', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\ProcedureDossierResource`
  - `id`: `$this->id`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `organisation_description`: `$this->organisation_description`
  - `responsibilities`: `$this->responsibilities`
  - `process_description`: `$this->process_description`
  - `technical_description`: `$this->technical_description`
  - `security_measures`: `$this->security_measures`
  - `periodic_check_policy`: `$this->periodic_check_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `status`: `$this->status->value`
  - `content_sha256`: `$this->content_sha256`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/gebuev/dossiers/{id}/approve`

- **Route Name**: `preservation.gebuev.dossiers.approve`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\SwissGebuevController@approveDossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DigitalPreservation\Presentation\Http\Resources\ProcedureDossierResource`
  - `id`: `$this->id`
  - `version`: `$this->version`
  - `title`: `$this->title`
  - `organisation_description`: `$this->organisation_description`
  - `responsibilities`: `$this->responsibilities`
  - `process_description`: `$this->process_description`
  - `technical_description`: `$this->technical_description`
  - `security_measures`: `$this->security_measures`
  - `periodic_check_policy`: `$this->periodic_check_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `status`: `$this->status->value`
  - `content_sha256`: `$this->content_sha256`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', PreservationProcedureDossier::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/items`

- **Route Name**: `preservation.items.index`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/items/{id}/export-pdd`

- **Route Name**: `preservation.items.export`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@exportPdd`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatchItem::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (PreservationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/preservation/items/{id}/merkle-proof`

- **Route Name**: `preservation.items.merkle-proof`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@merkleProof`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($proof)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $item`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/preservation/items/{id}/verify`

- **Route Name**: `preservation.items.verify`
- **Action**: `Modules\DigitalPreservation\Presentation\Http\Controllers\PreservationItemController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:digital_preservation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new VerifyPreservationIntegrityCommand(itemId: $id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PreservationBatchItem::findOrFail($id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

