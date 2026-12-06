# Modulo: DATA EXPORT

Totale endpoint: **15**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/export-downloads/{job}` | `exports.download` | `Modules\DataExport\Http\Controllers\ExportDownloadController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Routing\Middleware\ValidateSignature` |
| `GET|HEAD` | `/api/v1/exports/accountant-archive` | `exports.accountant-archive` | `Modules\DataExport\Http\Controllers\AccountantExportController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/exports/csv/{dataset}` | `exports.csv` | `Modules\DataExport\Http\Controllers\ReportingExportController@csv` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `POST` | `/api/v1/exports/imports` | `exports.imports.store` | `Modules\DataExport\Http\Controllers\SpreadsheetImportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `POST` | `/api/v1/exports/imports/preview` | `exports.imports.preview` | `Modules\DataExport\Http\Controllers\SpreadsheetImportController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/exports/jobs` | `exports.jobs.index` | `Modules\DataExport\Http\Controllers\ExportJobController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `POST` | `/api/v1/exports/jobs` | `exports.jobs.store` | `Modules\DataExport\Http\Controllers\ExportJobController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/exports/jobs/{id}` | `exports.jobs.show` | `Modules\DataExport\Http\Controllers\ExportJobController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/exports/jobs/{id}/link` | `exports.jobs.link` | `Modules\DataExport\Http\Controllers\ExportJobController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `POST` | `/api/v1/exports/jobs/{id}/retry` | `exports.jobs.retry` | `Modules\DataExport\Http\Controllers\ExportJobController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/exports/schedules` | `exports.schedules.index` | `Modules\DataExport\Http\Controllers\ExportScheduleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `POST` | `/api/v1/exports/schedules` | `exports.schedules.store` | `Modules\DataExport\Http\Controllers\ExportScheduleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `PUT` | `/api/v1/exports/schedules/{id}` | `exports.schedules.update` | `Modules\DataExport\Http\Controllers\ExportScheduleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `DELETE` | `/api/v1/exports/schedules/{id}` | `exports.schedules.destroy` | `Modules\DataExport\Http\Controllers\ExportScheduleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports` |
| `GET|HEAD` | `/api/v1/reporting/feed/{dataset}` | `reporting.feed` | `Modules\DataExport\Http\Controllers\ReportingExportController@feed` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:reporting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/export-downloads/{job}`

- **Route Name**: `exports.download`
- **Action**: `Modules\DataExport\Http\Controllers\ExportDownloadController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Routing\Middleware\ValidateSignature`

#### Parametri di Route e Query String
- **Route Params**: `job`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/accountant-archive`

- **Route Name**: `exports.accountant-archive`
- **Action**: `Modules\DataExport\Http\Controllers\AccountantExportController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'date_format:Y-m-d']`
  - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!AccountantArchiveBuilder::periodFits($from, $to))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/csv/{dataset}`

- **Route Name**: `exports.csv`
- **Action**: `Modules\DataExport\Http\Controllers\ReportingExportController@csv`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `dataset`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->datasets->query()`, `$this->datasets->row()`, `$this->datasets->columns()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/exports/imports`

- **Route Name**: `exports.imports.store`
- **Action**: `Modules\DataExport\Http\Controllers\SpreadsheetImportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `dry_run`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataExport\Http\Requests\ImportSpreadsheetRequest`
  - `authorize()`: `return $this->user()?->can('create', Contact::class) ?? false;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(SpreadsheetImportMapper::datasets())]`
    - `file`: `['required', 'file', 'max:10240', 'extensions:csv,txt,xlsx']`
    - `mapping`: `[$import ? 'required' : 'prohibited', 'array', 'min:1']`
    - `mapping.*`: `['required', 'string', 'max:255']`
    - `dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->mapper->import($request->file('file'), $request->validated('dataset'), $request->validated('mapping'), $request->boolean('dry_run')), $request->boolean('dry_run') ? 'Import checked' : 'Import completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mapper->import()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/exports/imports/preview`

- **Route Name**: `exports.imports.preview`
- **Action**: `Modules\DataExport\Http\Controllers\SpreadsheetImportController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataExport\Http\Requests\ImportSpreadsheetRequest`
  - `authorize()`: `return $this->user()?->can('create', Contact::class) ?? false;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(SpreadsheetImportMapper::datasets())]`
    - `file`: `['required', 'file', 'max:10240', 'extensions:csv,txt,xlsx']`
    - `mapping`: `[$import ? 'required' : 'prohibited', 'array', 'min:1']`
    - `mapping.*`: `['required', 'string', 'max:255']`
    - `dry_run`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->mapper->preview($request->file('file'), $request->validated('dataset')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mapper->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/jobs`

- **Route Name**: `exports.jobs.index`
- **Action**: `Modules\DataExport\Http\Controllers\ExportJobController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'string', 'in:queued,running,completed,failed']`
  - `dataset`: `['nullable', 'string', 'in:' . implode(',', ExportJob::Datasets)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportJobResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `row_count`: `$this->row_count`
  - `error`: `$this->error`
  - `schedule_id`: `$this->schedule_id`
  - `is_downloadable`: `$this->isDownloadable()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/exports/jobs`

- **Route Name**: `exports.jobs.store`
- **Action**: `Modules\DataExport\Http\Controllers\ExportJobController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataExport\Http\Requests\StoreExportJobRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(ExportJob::Datasets)]`
    - `from`: `[$archive ? 'required' : 'nullable', 'date_format:Y-m-d']`
    - `to`: `[$archive ? 'required' : 'nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportJobResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `row_count`: `$this->row_count`
  - `error`: `$this->error`
  - `schedule_id`: `$this->schedule_id`
  - `is_downloadable`: `$this->isDownloadable()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->queue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/jobs/{id}`

- **Route Name**: `exports.jobs.show`
- **Action**: `Modules\DataExport\Http\Controllers\ExportJobController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportJobResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `row_count`: `$this->row_count`
  - `error`: `$this->error`
  - `schedule_id`: `$this->schedule_id`
  - `is_downloadable`: `$this->isDownloadable()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/jobs/{id}/link`

- **Route Name**: `exports.jobs.link`
- **Action**: `Modules\DataExport\Http\Controllers\ExportJobController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['url' => $this->service->downloadUrl($job), 'expires_in_minutes' => ExportJobService::LinkMinutes])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->downloadUrl()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$job->isDownloadable())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/exports/jobs/{id}/retry`

- **Route Name**: `exports.jobs.retry`
- **Action**: `Modules\DataExport\Http\Controllers\ExportJobController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportJobResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `status`: `$this->status`
  - `period_from`: `$this->period_from?->toDateString()`
  - `period_to`: `$this->period_to?->toDateString()`
  - `file_name`: `$this->file_name`
  - `size_bytes`: `$this->size_bytes`
  - `row_count`: `$this->row_count`
  - `error`: `$this->error`
  - `schedule_id`: `$this->schedule_id`
  - `is_downloadable`: `$this->isDownloadable()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->retry()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($job->status !== ExportJob::Failed)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/exports/schedules`

- **Route Name**: `exports.schedules.index`
- **Action**: `Modules\DataExport\Http\Controllers\ExportScheduleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportScheduleResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `frequency`: `$this->frequency`
  - `period`: `$this->period`
  - `is_active`: `(bool) $this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/exports/schedules`

- **Route Name**: `exports.schedules.store`
- **Action**: `Modules\DataExport\Http\Controllers\ExportScheduleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataExport\Http\Requests\StoreExportScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(ExportJob::Datasets)]`
    - `frequency`: `['required', 'string', Rule::in(ExportSchedule::Frequencies)]`
    - `period`: `['required', 'string', Rule::in($this->input('dataset') === 'accountant_archive' ? ['previous_month'] : ExportSchedule::Periods)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportScheduleResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `frequency`: `$this->frequency`
  - `period`: `$this->period`
  - `is_active`: `(bool) $this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->firstRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/exports/schedules/{id}`

- **Route Name**: `exports.schedules.update`
- **Action**: `Modules\DataExport\Http\Controllers\ExportScheduleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DataExport\Http\Requests\StoreExportScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(ExportJob::Datasets)]`
    - `frequency`: `['required', 'string', Rule::in(ExportSchedule::Frequencies)]`
    - `period`: `['required', 'string', Rule::in($this->input('dataset') === 'accountant_archive' ? ['previous_month'] : ExportSchedule::Periods)]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DataExport\Http\Resources\ExportScheduleResource`
  - `id`: `(string) $this->id`
  - `dataset`: `$this->dataset`
  - `frequency`: `$this->frequency`
  - `period`: `$this->period`
  - `is_active`: `(bool) $this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/exports/schedules/{id}`

- **Route Name**: `exports.schedules.destroy`
- **Action**: `Modules\DataExport\Http\Controllers\ExportScheduleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Schedule deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/reporting/feed/{dataset}`

- **Route Name**: `reporting.feed`
- **Action**: `Modules\DataExport\Http\Controllers\ReportingExportController@feed`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:reporting`

#### Parametri di Route e Query String
- **Route Params**: `dataset`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json($payload)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->datasets->query()`, `$this->datasets->row()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($skip + $top < $count)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

