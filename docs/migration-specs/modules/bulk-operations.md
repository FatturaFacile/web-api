# Modulo: BULK OPERATIONS

Totale endpoint: **20**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/bulk-operations/bulk-updates` | `bulk-operations.bulk-updates.store` | `Modules\BulkOperations\Http\Controllers\BulkUpdateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/bulk-updates/preview` | `bulk-operations.bulk-updates.preview` | `Modules\BulkOperations\Http\Controllers\BulkUpdateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations,read` |
| `GET|HEAD` | `/api/v1/bulk-operations/data-quality/audit` | `bulk-operations.data-quality.audit` | `Modules\BulkOperations\Http\Controllers\DataQualityController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/data-quality/duplicates` | `bulk-operations.data-quality.duplicates` | `Modules\BulkOperations\Http\Controllers\DataQualityController@duplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/data-quality/merge` | `bulk-operations.data-quality.merge` | `Modules\BulkOperations\Http\Controllers\DataQualityController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/data-quality/rules` | `bulk-operations.data-quality.rules` | `Modules\BulkOperations\Http\Controllers\DataQualityController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `PUT` | `/api/v1/bulk-operations/data-quality/rules` | `bulk-operations.data-quality.rules.save` | `Modules\BulkOperations\Http\Controllers\DataQualityController@saveRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/entities` | `bulk-operations.entities.index` | `Modules\BulkOperations\Http\Controllers\BulkEntityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/entities/{entity}/template` | `bulk-operations.entities.template` | `Modules\BulkOperations\Http\Controllers\BulkEntityController@template` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/exports` | `bulk-operations.exports.store` | `Modules\BulkOperations\Http\Controllers\ExportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/imports` | `bulk-operations.imports.store` | `Modules\BulkOperations\Http\Controllers\ImportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/imports/{id}/preview` | `bulk-operations.imports.preview` | `Modules\BulkOperations\Http\Controllers\ImportController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations,read` |
| `POST` | `/api/v1/bulk-operations/imports/{id}/start` | `bulk-operations.imports.start` | `Modules\BulkOperations\Http\Controllers\ImportController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/operations` | `bulk-operations.operations.index` | `Modules\BulkOperations\Http\Controllers\OperationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/operations/{id}` | `bulk-operations.operations.show` | `Modules\BulkOperations\Http\Controllers\OperationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/operations/{id}/download` | `bulk-operations.operations.download` | `Modules\BulkOperations\Http\Controllers\OperationController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/operations/{id}/duplicates` | `bulk-operations.operations.duplicates` | `Modules\BulkOperations\Http\Controllers\OperationController@duplicates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/operations/{id}/duplicates/{reviewId}/resolve` | `bulk-operations.operations.duplicates.resolve` | `Modules\BulkOperations\Http\Controllers\OperationController@resolveDuplicate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `GET|HEAD` | `/api/v1/bulk-operations/operations/{id}/error-report` | `bulk-operations.operations.error-report` | `Modules\BulkOperations\Http\Controllers\OperationController@errorReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |
| `POST` | `/api/v1/bulk-operations/operations/{id}/rollback` | `bulk-operations.operations.rollback` | `Modules\BulkOperations\Http\Controllers\OperationController@rollback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/bulk-operations/bulk-updates`

- **Route Name**: `bulk-operations.bulk-updates.store`
- **Action**: `Modules\BulkOperations\Http\Controllers\BulkUpdateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\BulkUpdateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `ids`: `['sometimes', 'array', 'max:10000']`
    - `ids.*`: `['string', 'max:64']`
    - `filters`: `['sometimes', 'array']`
    - `filters.*`: `['nullable']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `changes`: `['required', 'array', 'min:1', 'max:20']`
    - `changes.*.field`: `['required', 'string', 'max:100']`
    - `changes.*.mode`: `['required', 'string', Rule::enum(BulkUpdateMode::class)]`
    - `changes.*.value`: `['nullable']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/bulk-updates/preview`

- **Route Name**: `bulk-operations.bulk-updates.preview`
- **Action**: `Modules\BulkOperations\Http\Controllers\BulkUpdateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\BulkUpdateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `ids`: `['sometimes', 'array', 'max:10000']`
    - `ids.*`: `['string', 'max:64']`
    - `filters`: `['sometimes', 'array']`
    - `filters.*`: `['nullable']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `changes`: `['required', 'array', 'min:1', 'max:20']`
    - `changes.*.field`: `['required', 'string', 'max:100']`
    - `changes.*.mode`: `['required', 'string', Rule::enum(BulkUpdateMode::class)]`
    - `changes.*.value`: `['nullable']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->preview($request->validated()), __('bulk_operations.update_preview_ready'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/data-quality/audit`

- **Route Name**: `bulk-operations.data-quality.audit`
- **Action**: `Modules\BulkOperations\Http\Controllers\DataQualityController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `entity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\DataQualityQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `key`: `['sometimes', 'string', 'max:60']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->audit((string) $request->query('entity')), __('bulk_operations.audit_completed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/data-quality/duplicates`

- **Route Name**: `bulk-operations.data-quality.duplicates`
- **Action**: `Modules\BulkOperations\Http\Controllers\DataQualityController@duplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `20`)
  - `entity`
  - `key`
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\DataQualityQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `key`: `['sometimes', 'string', 'max:60']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result['groups'], __('bulk_operations.duplicates_listed'), meta: ['current_page' => $result['page'], 'last_page' => max(1, (int) ceil($result['total'] / $perPage)), 'per_page' => $perPage, 'total' => $result['total']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/data-quality/merge`

- **Route Name**: `bulk-operations.data-quality.merge`
- **Action**: `Modules\BulkOperations\Http\Controllers\DataQualityController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\MergeRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `survivor_id`: `['required', 'string', 'max:64']`
    - `duplicate_ids`: `['required', 'array', 'min:1', 'max:50']`
    - `duplicate_ids.*`: `['string', 'max:64']`
    - `field_choices`: `['sometimes', 'array']`
    - `field_choices.*`: `['string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/data-quality/rules`

- **Route Name**: `bulk-operations.data-quality.rules`
- **Action**: `Modules\BulkOperations\Http\Controllers\DataQualityController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `entity`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\DataQualityQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `key`: `['sometimes', 'string', 'max:60']`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['rules' => $service->rules((string) $request->query('entity'))], __('bulk_operations.rules_loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/bulk-operations/data-quality/rules`

- **Route Name**: `bulk-operations.data-quality.rules.save`
- **Action**: `Modules\BulkOperations\Http\Controllers\DataQualityController@saveRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\SaveQualityRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity_type`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `rules`: `['required', 'array', 'min:1', 'max:200']`
    - `rules.*.rule_type`: `['required', 'string', Rule::in(['normalization', 'integrity', 'deduplication'])]`
    - `rules.*.rule_code`: `['required', 'string', 'max:60']`
    - `rules.*.is_enabled`: `['required', 'boolean']`
    - `rules.*.severity`: `['sometimes', 'string', Rule::in(['error', 'warning', 'info'])]`
    - `rules.*.config`: `['sometimes', 'nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['rules' => $service->saveRules((string) $validated['entity_type'], (array) $validated['rules'])], __('bulk_operations.rules_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/entities`

- **Route Name**: `bulk-operations.entities.index`
- **Action**: `Modules\BulkOperations\Http\Controllers\BulkEntityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['entities' => array_values(array_map(static fn(BulkEntityDefinition $entity): array => $entity->toArray(), $registry->all())), 'dedupe_strategies' => array_map(static fn(DedupeStrategy $strategy): string => $strategy->value, DedupeStrategy::cases()), 'update_modes' => array_map(static fn(UpdateMode $mode): string => $mode->value, UpdateMode::cases()), 'delimiters' => SpreadsheetReader::DELIMITERS, 'encodings' => SpreadsheetReader::ENCODINGS, 'normalizers' => array_map(static fn(string $code, array $types)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/entities/{entity}/template`

- **Route Name**: `bulk-operations.entities.template`
- **Action**: `Modules\BulkOperations\Http\Controllers\BulkEntityController@template`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `entity`
- **Query/Input Estratti**:
  - `format` (default: `'csv'`)
  - `delimiter` (default: `$format === 'csv' ? ';' : ','`)
  - `bom` (default: `true`)
  - `locale`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\TemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `format`: `['sometimes', 'string', Rule::in(['csv', 'xlsx'])]`
    - `delimiter`: `['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)]`
    - `bom`: `['sometimes', 'boolean']`
    - `locale`: `['sometimes', 'string', Rule::in(array_merge(Translation::SUPPORTED_LOCALES, array_keys(Translation::REGIONAL_LOCALES)))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/exports`

- **Route Name**: `bulk-operations.exports.store`
- **Action**: `Modules\BulkOperations\Http\Controllers\ExportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\ExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `format`: `['required', 'string', Rule::in(['csv', 'xlsx'])]`
    - `delimiter`: `['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)]`
    - `bom`: `['sometimes', 'boolean']`
    - `columns`: `['sometimes', 'array']`
    - `columns.*`: `['string', 'max:100']`
    - `filters`: `['sometimes', 'array']`
    - `filters.*`: `['nullable']`
    - `search`: `['sometimes', 'nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/imports`

- **Route Name**: `bulk-operations.imports.store`
- **Action**: `Modules\BulkOperations\Http\Controllers\ImportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\UploadImportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `entity`: `['required', 'string', Rule::in(app(BulkEntityRegistry::class)->keys())]`
    - `file`: `['required', 'file', 'mimes:csv,txt,tsv,xlsx', 'max:51200']`
    - `delimiter`: `['nullable', 'string', Rule::in(SpreadsheetReader::DELIMITERS)]`
    - `encoding`: `['nullable', 'string', Rule::in(SpreadsheetReader::ENCODINGS)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/imports/{id}/preview`

- **Route Name**: `bulk-operations.imports.preview`
- **Action**: `Modules\BulkOperations\Http\Controllers\ImportController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations,read`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `full_dry_run`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\ImportOptionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mapping`: `['sometimes', 'array']`
    - `mapping.*`: `['nullable', 'string', 'max:100']`
    - `delimiter`: `['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)]`
    - `encoding`: `['sometimes', 'string', Rule::in(SpreadsheetReader::ENCODINGS)]`
    - `dedupe_key`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `dedupe_strategy`: `['sometimes', 'string', Rule::enum(DedupeStrategy::class)]`
    - `update_mode`: `['sometimes', 'string', Rule::enum(UpdateMode::class)]`
    - `normalizations`: `['sometimes', 'nullable', 'array']`
    - `normalizations.*`: `['string', Rule::in(array_keys(QualityCatalog::Normalizers))]`
    - `sample_size`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `full_dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('full_dry_run'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/imports/{id}/start`

- **Route Name**: `bulk-operations.imports.start`
- **Action**: `Modules\BulkOperations\Http\Controllers\ImportController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\ImportOptionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mapping`: `['sometimes', 'array']`
    - `mapping.*`: `['nullable', 'string', 'max:100']`
    - `delimiter`: `['sometimes', 'string', Rule::in(SpreadsheetReader::DELIMITERS)]`
    - `encoding`: `['sometimes', 'string', Rule::in(SpreadsheetReader::ENCODINGS)]`
    - `dedupe_key`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `dedupe_strategy`: `['sometimes', 'string', Rule::enum(DedupeStrategy::class)]`
    - `update_mode`: `['sometimes', 'string', Rule::enum(UpdateMode::class)]`
    - `normalizations`: `['sometimes', 'nullable', 'array']`
    - `normalizations.*`: `['string', Rule::in(array_keys(QualityCatalog::Normalizers))]`
    - `sample_size`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `full_dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/operations`

- **Route Name**: `bulk-operations.operations.index`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `type`
  - `status`
  - `entity_type`
  - `per_page` (default: `20`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\OperationListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['sometimes', 'string', Rule::enum(BulkOperationType::class)]`
    - `status`: `['sometimes', 'string', Rule::enum(BulkOperationStatus::class)]`
    - `entity_type`: `['sometimes', 'string', 'max:60']`
    - `format`: `['sometimes', 'string', Rule::in(['csv', 'xlsx'])]`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/operations/{id}`

- **Route Name**: `bulk-operations.operations.show`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/operations/{id}/download`

- **Route Name**: `bulk-operations.operations.download`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/bulk-operations/operations/{id}/duplicates`

- **Route Name**: `bulk-operations.operations.duplicates`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@duplicates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\DuplicateReviewResource`
  - `id`: `$review->id`
  - `row_number`: `$review->row_number`
  - `status`: `$review->status`
  - `match_key`: `$review->match_key`
  - `matched_record_id`: `$review->matched_record_id`
  - `payload`: `$review->payload`
  - `resolved_at`: `$review->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/operations/{id}/duplicates/{reviewId}/resolve`

- **Route Name**: `bulk-operations.operations.duplicates.resolve`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@resolveDuplicate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`, `reviewId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\ResolveDuplicateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', 'string', Rule::in(['merge', 'keep_both', 'dismiss'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\DuplicateReviewResource`
  - `id`: `$review->id`
  - `row_number`: `$review->row_number`
  - `status`: `$review->status`
  - `match_key`: `$review->match_key`
  - `matched_record_id`: `$review->matched_record_id`
  - `payload`: `$review->payload`
  - `resolved_at`: `$review->resolved_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/bulk-operations/operations/{id}/error-report`

- **Route Name**: `bulk-operations.operations.error-report`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@errorReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BulkOperations\Http\Requests\OperationListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['sometimes', 'string', Rule::enum(BulkOperationType::class)]`
    - `status`: `['sometimes', 'string', Rule::enum(BulkOperationStatus::class)]`
    - `entity_type`: `['sometimes', 'string', 'max:60']`
    - `format`: `['sometimes', 'string', Rule::in(['csv', 'xlsx'])]`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($format === 'csv' && $storage->exists($operation->error_report_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/bulk-operations/operations/{id}/rollback`

- **Route Name**: `bulk-operations.operations.rollback`
- **Action**: `Modules\BulkOperations\Http\Controllers\OperationController@rollback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:bulk_operations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BulkOperations\Http\Resources\BulkOperationResource`
  - `id`: `$operation->id`
  - `type`: `$operation->type->value`
  - `entity_type`: `$operation->entity_type`
  - `status`: `$operation->status->value`
  - `total_rows`: `$operation->total_rows`
  - `processed_rows`: `$operation->processed_rows`
  - `success_rows`: `$operation->success_rows`
  - `error_rows`: `$operation->error_rows`
  - `duplicate_rows`: `$operation->duplicate_rows`
  - `progress_percent`: `$operation->progressPercent()`
  - `file_name`: `$operation->file_name`
  - `has_error_report`: `$storage->exists($operation->error_report_path)`
  - `has_output_file`: `$storage->exists($operation->output_path)`
  - `can_rollback`: `$operation->canRollback()`
  - `is_finished`: `$operation->status->isFinished()`
  - `options`: `is_array($options) ? $options : $operation->meta('export')`
  - `summary`: `$operation->meta('summary')`
  - `dry_run`: `is_array($dryRun) ? $dryRun : null`
  - `failure_reason`: `$operation->failure_reason`
  - `started_at`: `$operation->started_at?->toIso8601String()`
  - `completed_at`: `$operation->completed_at?->toIso8601String()`
  - `created_at`: `$operation->created_at?->toIso8601String()`
  - `user`: `$operation->relationLoaded('user') && $operation->user !== null ? ['id' => (string) $operation->user->getKey(), 'name' => (string) $operation->user->name] : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

