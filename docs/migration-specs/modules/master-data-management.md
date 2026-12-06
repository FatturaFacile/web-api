# Modulo: MASTER DATA MANAGEMENT

Totale endpoint: **8**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/mdm/batch-enrich` | `mdm.batch-enrich` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@batchEnrich` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `POST` | `/api/v1/mdm/detect-duplicates` | `mdm.detect-duplicates` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@detectDuplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `GET|HEAD` | `/api/v1/mdm/duplicates` | `mdm.duplicates.index` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@duplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `POST` | `/api/v1/mdm/duplicates/{id}/resolve` | `mdm.duplicates.resolve` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `POST` | `/api/v1/mdm/merge` | `mdm.merge` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `GET|HEAD` | `/api/v1/mdm/merge-audits` | `mdm.merge-audits` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@mergeAudits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `GET|HEAD` | `/api/v1/mdm/merge-preview` | `mdm.merge-preview` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@mergePreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |
| `GET|HEAD` | `/api/v1/mdm/registry-lookup` | `mdm.registry-lookup` | `Modules\MasterDataManagement\Http\Controllers\MasterDataController@registryLookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/mdm/batch-enrich`

- **Route Name**: `mdm.batch-enrich`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@batchEnrich`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\BatchEnrichRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `enrich`: `['sometimes', 'boolean']`
    - `scan_duplicates`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['enrich' => $enrich, 'scan_duplicates' => $scan], __('mdm.messages.batch_queued'), 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `EnrichBusinessPartnersBatchJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mdm/detect-duplicates`

- **Route Name**: `mdm.detect-duplicates`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@detectDuplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\DetectDuplicatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_name`: `['nullable', 'string', 'max:255']`
    - `first_name`: `['nullable', 'string', 'max:120']`
    - `last_name`: `['nullable', 'string', 'max:120']`
    - `vat_number`: `['nullable', 'string', 'max:40']`
    - `uid_number`: `['nullable', 'string', 'max:40']`
    - `fiscal_code`: `['nullable', 'string', 'max:40']`
    - `iban`: `['nullable', 'string', 'max:40']`
    - `email`: `['nullable', 'string', 'max:190']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `type`: `['nullable', 'string', 'max:30']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `exclude_partner_id`: `['nullable', 'uuid']`
    - `persist`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($matches, __('mdm.messages.duplicates_checked'), 200, ['count' => count($matches)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mdm/duplicates`

- **Route Name**: `mdm.duplicates.index`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@duplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MasterDataManagement\Http\Resources\DuplicateCandidateResource`
  - `id`: `$candidate->id`
  - `existing_partner_id`: `$candidate->existing_partner_id`
  - `other_partner_id`: `$candidate->other_partner_id`
  - `existing_partner`: `$this->partners[$candidate->existing_partner_id] ?? null`
  - `other_partner`: `$candidate->other_partner_id !== null ? $this->partners[$candidate->other_partner_id] ?? null : null`
  - `incoming_partner_payload`: `array_diff_key($candidate->incoming_partner_payload, ['_fingerprint' => true])`
  - `similarity_score_percentage`: `$candidate->similarity_score_percentage`
  - `match_reasons`: `$candidate->match_reasons`
  - `source`: `$candidate->source`
  - `resolution_action`: `$candidate->resolution_action->value`
  - `resolved_by_user_id`: `$candidate->resolved_by_user_id`
  - `resolved_at`: `$candidate->resolved_at?->toIso8601String()`
  - `created_at`: `$candidate->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mdm/duplicates/{id}/resolve`

- **Route Name**: `mdm.duplicates.resolve`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\ResolveCandidateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in([ResolutionAction::Merge->value, ResolutionAction::KeepBoth->value, ResolutionAction::Discard->value])]`
    - `survivor_partner_id`: `['nullable', 'uuid', 'required_if:action,' . ResolutionAction::Merge->value]`
    - `field_resolutions`: `['sometimes', 'array']`
    - `field_resolutions.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MasterDataManagement\Http\Resources\DuplicateCandidateResource`
  - `id`: `$candidate->id`
  - `existing_partner_id`: `$candidate->existing_partner_id`
  - `other_partner_id`: `$candidate->other_partner_id`
  - `existing_partner`: `$this->partners[$candidate->existing_partner_id] ?? null`
  - `other_partner`: `$candidate->other_partner_id !== null ? $this->partners[$candidate->other_partner_id] ?? null : null`
  - `incoming_partner_payload`: `array_diff_key($candidate->incoming_partner_payload, ['_fingerprint' => true])`
  - `similarity_score_percentage`: `$candidate->similarity_score_percentage`
  - `match_reasons`: `$candidate->match_reasons`
  - `source`: `$candidate->source`
  - `resolution_action`: `$candidate->resolution_action->value`
  - `resolved_by_user_id`: `$candidate->resolved_by_user_id`
  - `resolved_at`: `$candidate->resolved_at?->toIso8601String()`
  - `created_at`: `$candidate->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mdm/merge`

- **Route Name**: `mdm.merge`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\MergePartnersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_ids`: `['required', 'array', 'min:2', 'max:6']`
    - `partner_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MasterDataManagement\Http\Resources\MergeAuditResource`
  - `id`: `$record->id`
  - `survivor_partner_id`: `$record->survivor_partner_id`
  - `absorbed_partner_id`: `$record->absorbed_partner_id`
  - `survivor_partner`: `$this->partners[$record->survivor_partner_id] ?? null`
  - `absorbed_partner`: `$this->partners[$record->absorbed_partner_id] ?? null`
  - `absorbed_partner_snapshot`: `$record->absorbed_partner_snapshot`
  - `field_resolution_map`: `$record->field_resolution_map`
  - `reassigned_invoices_count`: `$record->reassigned_invoices_count`
  - `reassigned_orders_count`: `$record->reassigned_orders_count`
  - `reassigned_ledger_entries_count`: `$record->reassigned_ledger_entries_count`
  - `reassigned_relations_summary`: `$record->reassigned_relations_summary`
  - `executed_by_user_id`: `$record->executed_by_user_id`
  - `created_at`: `$record->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mdm/merge-audits`

- **Route Name**: `mdm.merge-audits`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@mergeAudits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MasterDataManagement\Http\Resources\MergeAuditResource`
  - `id`: `$record->id`
  - `survivor_partner_id`: `$record->survivor_partner_id`
  - `absorbed_partner_id`: `$record->absorbed_partner_id`
  - `survivor_partner`: `$this->partners[$record->survivor_partner_id] ?? null`
  - `absorbed_partner`: `$this->partners[$record->absorbed_partner_id] ?? null`
  - `absorbed_partner_snapshot`: `$record->absorbed_partner_snapshot`
  - `field_resolution_map`: `$record->field_resolution_map`
  - `reassigned_invoices_count`: `$record->reassigned_invoices_count`
  - `reassigned_orders_count`: `$record->reassigned_orders_count`
  - `reassigned_ledger_entries_count`: `$record->reassigned_ledger_entries_count`
  - `reassigned_relations_summary`: `$record->reassigned_relations_summary`
  - `executed_by_user_id`: `$record->executed_by_user_id`
  - `created_at`: `$record->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mdm/merge-preview`

- **Route Name**: `mdm.merge-preview`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@mergePreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\MergePartnersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `partner_ids`: `['required', 'array', 'min:2', 'max:6']`
    - `partner_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->mergePreview($this->tenantId(), array_values($request->validated('partner_ids'))), __('mdm.messages.preview_loaded')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mdm/registry-lookup`

- **Route Name**: `mdm.registry-lookup`
- **Action**: `Modules\MasterDataManagement\Http\Controllers\MasterDataController@registryLookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mdm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterDataManagement\Http\Requests\RegistryLookupRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['required', 'string', 'min:3', 'max:120']`
    - `scope`: `['nullable', Rule::enum(RegistryScope::class)]`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `canton`: `['nullable', 'string', 'min:2', 'max:30']`
    - `limit`: `['nullable', 'integer', 'between:1,25']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MasterDataManagement\Http\Resources\RegistryLookupResultResource`
  - `__raw__`: `$this->resource->toArray()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

