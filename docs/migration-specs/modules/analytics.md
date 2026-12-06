# Modulo: ANALYTICS

Totale endpoint: **38**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/analytics/breakdown/{dimension}` | `analytics.breakdown` | `Modules\Analytics\Http\Controllers\AnalyticsController@breakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/designed-reports` | `analytics.designed-reports.index` | `Modules\Analytics\Http\Controllers\DesignedReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/designed-reports` | `analytics.designed-reports.store` | `Modules\Analytics\Http\Controllers\DesignedReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/designed-reports/{id}` | `analytics.designed-reports.show` | `Modules\Analytics\Http\Controllers\DesignedReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `PUT` | `/api/v1/analytics/designed-reports/{id}` | `analytics.designed-reports.update` | `Modules\Analytics\Http\Controllers\DesignedReportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `DELETE` | `/api/v1/analytics/designed-reports/{id}` | `analytics.designed-reports.destroy` | `Modules\Analytics\Http\Controllers\DesignedReportController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/designed-reports/{id}/export` | `analytics.designed-reports.export` | `Modules\Analytics\Http\Controllers\DesignedReportController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/designed-reports/{id}/pivot` | `analytics.designed-reports.pivot` | `Modules\Analytics\Http\Controllers\DesignedReportController@pivot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/designed-reports/{id}/run` | `analytics.designed-reports.run` | `Modules\Analytics\Http\Controllers\DesignedReportController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/designer/export` | `analytics.designer.export` | `Modules\Analytics\Http\Controllers\SemanticLayerController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/designer/pivot` | `analytics.designer.pivot` | `Modules\Analytics\Http\Controllers\SemanticLayerController@pivot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/designer/run` | `analytics.designer.run` | `Modules\Analytics\Http\Controllers\SemanticLayerController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/due-calendar` | `analytics.due-calendar` | `Modules\Analytics\Http\Controllers\AnalyticsController@dueCalendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/execution-logs` | `analytics.execution-logs.index` | `Modules\Analytics\Http\Controllers\ExportScheduleController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/export-schedules` | `analytics.export-schedules.index` | `Modules\Analytics\Http\Controllers\ExportScheduleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/export-schedules` | `analytics.export-schedules.store` | `Modules\Analytics\Http\Controllers\ExportScheduleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/export-schedules/cron-preview` | `analytics.export-schedules.cron-preview` | `Modules\Analytics\Http\Controllers\ExportScheduleController@cronPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/export-schedules/{id}` | `analytics.export-schedules.show` | `Modules\Analytics\Http\Controllers\ExportScheduleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `PUT` | `/api/v1/analytics/export-schedules/{id}` | `analytics.export-schedules.update` | `Modules\Analytics\Http\Controllers\ExportScheduleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `DELETE` | `/api/v1/analytics/export-schedules/{id}` | `analytics.export-schedules.destroy` | `Modules\Analytics\Http\Controllers\ExportScheduleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/export-schedules/{id}/run` | `analytics.export-schedules.run` | `Modules\Analytics\Http\Controllers\ExportScheduleController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/kpi-snapshots` | `analytics.kpi-snapshots.index` | `Modules\Analytics\Http\Controllers\KpiSnapshotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/kpis` | `analytics.kpis.index` | `Modules\Analytics\Http\Controllers\KpiController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/kpis-export` | `analytics.kpis.export` | `Modules\Analytics\Http\Controllers\KpiController@exportSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/kpis/{kpi}` | `analytics.kpis.show` | `Modules\Analytics\Http\Controllers\KpiController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/kpis/{kpi}/export` | `analytics.kpis.export-detail` | `Modules\Analytics\Http\Controllers\KpiController@exportDetail` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/report-definitions` | `analytics.report-definitions.index` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `POST` | `/api/v1/analytics/report-definitions` | `analytics.report-definitions.store` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/report-definitions/{id}` | `analytics.report-definitions.show` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `PUT` | `/api/v1/analytics/report-definitions/{id}` | `analytics.report-definitions.update` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `DELETE` | `/api/v1/analytics/report-definitions/{id}` | `analytics.report-definitions.destroy` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/report-definitions/{id}/export` | `analytics.report-definitions.export` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/report-definitions/{id}/run` | `analytics.report-definitions.run` | `Modules\Analytics\Http\Controllers\ReportDefinitionController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/revenue-comparison` | `analytics.revenue-comparison` | `Modules\Analytics\Http\Controllers\AnalyticsController@revenueComparison` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/semantic/catalog` | `analytics.semantic.catalog` | `Modules\Analytics\Http\Controllers\SemanticLayerController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/semantic/datasets` | `analytics.semantic.datasets.index` | `Modules\Analytics\Http\Controllers\SemanticLayerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/analytics/semantic/datasets/{dataset}` | `analytics.semantic.datasets.show` | `Modules\Analytics\Http\Controllers\SemanticLayerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics` |
| `GET|HEAD` | `/api/v1/report-downloads/analytics/{run}` | `analytics.exports.download` | `Modules\Analytics\Http\Controllers\ExportDownloadController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:30,1, Illuminate\Routing\Middleware\ValidateSignature` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/analytics/breakdown/{dimension}`

- **Route Name**: `analytics.breakdown`
- **Action**: `Modules\Analytics\Http\Controllers\AnalyticsController@breakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `dimension`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($analytics->breakdown($dimension, (int) ($validated['year'] ?? now()->format('Y'))), 'Breakdown retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/designed-reports`

- **Route Name**: `analytics.designed-reports.index`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Analytics\Http\Resources\DesignedReportResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `pivot`: `$this->pivot`
  - `calculated_fields`: `$this->calculated_fields`
  - `conditional_formatting`: `$this->conditional_formatting`
  - `chart_config`: `$this->chart_config`
  - `visibility`: `$this->visibility`
  - `shared_role_ids`: `$this->shared_role_ids`
  - `is_shared`: `$this->is_shared`
  - `shared_with`: `$isOwner ? $this->shared_with : []`
  - `is_owner`: `$isOwner`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/designed-reports`

- **Route Name**: `analytics.designed-reports.store`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveDesignedReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150', Rule::unique('analytics_designed_reports', 'name')->where('tenant_id', $tenantId)->where('user_id', $this->user()?->id)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `dataset`: `['required', 'string', Rule::in(array_keys(app(SemanticCatalog::class)->all()))]`
    - `spec`: `['required', 'array']`
    - `pivot`: `['nullable', 'array']`
    - `calculated_fields`: `['nullable', 'array', 'max:10']`
    - `conditional_formatting`: `['nullable', 'array', 'max:20']`
    - `chart_config`: `['nullable', 'array']`
    - `is_shared`: `['nullable', 'boolean']`
    - `visibility`: `['nullable', Rule::in(DesignedReport::Visibilities)]`
    - `shared_role_ids`: `['nullable', 'array', 'max:20']`
    - `shared_role_ids.*`: `['string', 'regex:/^[a-z][a-z0-9_]{1,39}$/', 'distinct']`
    - `shared_with`: `['nullable', 'array', 'max:50']`
    - `shared_with.*`: `['uuid', 'distinct', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\DesignedReportResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `pivot`: `$this->pivot`
  - `calculated_fields`: `$this->calculated_fields`
  - `conditional_formatting`: `$this->conditional_formatting`
  - `chart_config`: `$this->chart_config`
  - `visibility`: `$this->visibility`
  - `shared_role_ids`: `$this->shared_role_ids`
  - `is_shared`: `$this->is_shared`
  - `shared_with`: `$isOwner ? $this->shared_with : []`
  - `is_owner`: `$isOwner`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saver->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/designed-reports/{id}`

- **Route Name**: `analytics.designed-reports.show`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Analytics\Http\Resources\DesignedReportResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `pivot`: `$this->pivot`
  - `calculated_fields`: `$this->calculated_fields`
  - `conditional_formatting`: `$this->conditional_formatting`
  - `chart_config`: `$this->chart_config`
  - `visibility`: `$this->visibility`
  - `shared_role_ids`: `$this->shared_role_ids`
  - `is_shared`: `$this->is_shared`
  - `shared_with`: `$isOwner ? $this->shared_with : []`
  - `is_owner`: `$isOwner`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytics/designed-reports/{id}`

- **Route Name**: `analytics.designed-reports.update`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveDesignedReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150', Rule::unique('analytics_designed_reports', 'name')->where('tenant_id', $tenantId)->where('user_id', $this->user()?->id)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `dataset`: `['required', 'string', Rule::in(array_keys(app(SemanticCatalog::class)->all()))]`
    - `spec`: `['required', 'array']`
    - `pivot`: `['nullable', 'array']`
    - `calculated_fields`: `['nullable', 'array', 'max:10']`
    - `conditional_formatting`: `['nullable', 'array', 'max:20']`
    - `chart_config`: `['nullable', 'array']`
    - `is_shared`: `['nullable', 'boolean']`
    - `visibility`: `['nullable', Rule::in(DesignedReport::Visibilities)]`
    - `shared_role_ids`: `['nullable', 'array', 'max:20']`
    - `shared_role_ids.*`: `['string', 'regex:/^[a-z][a-z0-9_]{1,39}$/', 'distinct']`
    - `shared_with`: `['nullable', 'array', 'max:50']`
    - `shared_with.*`: `['uuid', 'distinct', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\DesignedReportResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `pivot`: `$this->pivot`
  - `calculated_fields`: `$this->calculated_fields`
  - `conditional_formatting`: `$this->conditional_formatting`
  - `chart_config`: `$this->chart_config`
  - `visibility`: `$this->visibility`
  - `shared_role_ids`: `$this->shared_role_ids`
  - `is_shared`: `$this->is_shared`
  - `shared_with`: `$isOwner ? $this->shared_with : []`
  - `is_owner`: `$isOwner`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saver->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytics/designed-reports/{id}`

- **Route Name**: `analytics.designed-reports.destroy`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Designed report deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deleter->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/designed-reports/{id}/export`

- **Route Name**: `analytics.designed-reports.export`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `format`: `['nullable', Rule::in(ReportExportFormatter::Formats)]`
  - `locale`: `['nullable', Rule::in(RegionalReportFormatter::Locales)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exports->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/designed-reports/{id}/pivot`

- **Route Name**: `analytics.designed-reports.pivot`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@pivot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->pivots->handle(new ExecuteAdHocPivotQuery($request->user(), $this->definitionOf($report))), 'Pivot calculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pivots->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/designed-reports/{id}/run`

- **Route Name**: `analytics.designed-reports.run`
- **Action**: `Modules\Analytics\Http\Controllers\DesignedReportController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `page` (default: `1`)
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `page`: `['nullable', 'integer', 'min:1', 'max:100000']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('analytics.reporting.max_per_page', 500)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->runner->handle(new RunReportQuery($request->user(), $report->dataset, $report->spec, (int) $request->query('page', 1), (int) $request->query('per_page', 50))), 'Report calculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runner->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/designer/export`

- **Route Name**: `analytics.designer.export`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format` (default: `'csv'`)
  - `locale`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\DesignerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(array_keys(app(SemanticCatalog::class)->all()))]`
    - `spec`: `['required', 'array']`
    - `page`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('analytics.reporting.max_per_page', 500)]`
    - `format`: `['nullable', Rule::in(ReportExportFormatter::Formats)]`
    - `locale`: `['nullable', Rule::in(RegionalReportFormatter::Locales)]`
    - `pivot`: `['nullable', 'array']`
    - `calculated_fields`: `['nullable', 'array', 'max:10']`
    - `conditional_formatting`: `['nullable', 'array', 'max:20']`
    - `chart_config`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exports->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/designer/pivot`

- **Route Name**: `analytics.designer.pivot`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@pivot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\DesignerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(array_keys(app(SemanticCatalog::class)->all()))]`
    - `spec`: `['required', 'array']`
    - `page`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('analytics.reporting.max_per_page', 500)]`
    - `format`: `['nullable', Rule::in(ReportExportFormatter::Formats)]`
    - `locale`: `['nullable', Rule::in(RegionalReportFormatter::Locales)]`
    - `pivot`: `['nullable', 'array']`
    - `calculated_fields`: `['nullable', 'array', 'max:10']`
    - `conditional_formatting`: `['nullable', 'array', 'max:20']`
    - `chart_config`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->pivots->handle(new ExecuteAdHocPivotQuery($request->user(), $request->definition())), 'Pivot calculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->pivots->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/designer/run`

- **Route Name**: `analytics.designer.run`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `dataset`
  - `spec`
  - `page` (default: `1`)
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\DesignerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `dataset`: `['required', 'string', Rule::in(array_keys(app(SemanticCatalog::class)->all()))]`
    - `spec`: `['required', 'array']`
    - `page`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('analytics.reporting.max_per_page', 500)]`
    - `format`: `['nullable', Rule::in(ReportExportFormatter::Formats)]`
    - `locale`: `['nullable', Rule::in(RegionalReportFormatter::Locales)]`
    - `pivot`: `['nullable', 'array']`
    - `calculated_fields`: `['nullable', 'array', 'max:10']`
    - `conditional_formatting`: `['nullable', 'array', 'max:20']`
    - `chart_config`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->runner->handle(new RunReportQuery($request->user(), (string) $request->input('dataset'), (array) $request->input('spec'), (int) $request->input('page', 1), (int) $request->input('per_page', 50), 'spec.')), 'Report calculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runner->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/due-calendar`

- **Route Name**: `analytics.due-calendar`
- **Action**: `Modules\Analytics\Http\Controllers\AnalyticsController@dueCalendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `direction`: `['nullable', 'in:in,out']`
  - `contact_id`: `['nullable', 'uuid']`
  - `overdue_only`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['from' => $from->toDateString(), 'to' => $to->toDateString(), 'entries' => $entries->all(), 'totals' => ['to_collect' => $sum('in'), 'to_pay' => $sum('out'), 'balance' => bcsub($sum('in'), $sum('out'), 2)]], 'Due calendar retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($from->diffInDays($to) > 366)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/execution-logs`

- **Route Name**: `analytics.execution-logs.index`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `designed_report_id`: `['nullable', 'uuid']`
  - `schedule_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($runs->map(static fn(ExportRun $run): array => ['id' => $run->id, 'designed_report_id' => $run->designed_report_id, 'schedule_id' => $run->schedule_id, 'dataset' => $run->dataset, 'format' => $run->format, 'locale' => $run->locale, 'status' => $run->status, 'row_count' => $run->row_count, 'truncated' => $run->truncated, 'duration_ms' => $run->duration_ms, 'size_bytes' => $run->size_bytes, 'error_message' => $run->error_message, 'executed_at' => $run->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/export-schedules`

- **Route Name**: `analytics.export-schedules.index`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Analytics\Http\Resources\ExportScheduleResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `designed_report_id`: `$this->designed_report_id`
  - `name`: `$this->name`
  - `frequency`: `$this->frequency`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `cron_expression`: `$this->cron_expression`
  - `timezone`: `$this->timezone`
  - `locale`: `$this->locale`
  - `format`: `$this->format`
  - `delivery`: `$this->delivery`
  - `recipients`: `$this->recipients`
  - `recipient_user_ids`: `$this->recipient_user_ids`
  - `external_emails`: `$this->external_emails`
  - `delivery_channels`: `$this->delivery_channels`
  - `sftp`: `$sftp === [] ? null : ['host' => $sftp['host'] ?? null, 'port' => $sftp['port'] ?? 22, 'username' => $sftp['username'] ?? null, 'path' => $sftp['path'] ?? '/', 'secret_set' => !empty($sftp['password']) || !empty($sftp['private_key'])]`
  - `webhook_secret_set`: `!empty($secrets['webhook_secret'])`
  - `is_active`: `$this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `next_run_at`: `$this->next_run_at?->toIso8601String()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `last_status`: `$this->last_status`
  - `last_error`: `$this->last_error`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/export-schedules`

- **Route Name**: `analytics.export-schedules.store`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveExportScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->isCron() ? $this->cronRules() : $this->datedRules();`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\ExportScheduleResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `designed_report_id`: `$this->designed_report_id`
  - `name`: `$this->name`
  - `frequency`: `$this->frequency`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `cron_expression`: `$this->cron_expression`
  - `timezone`: `$this->timezone`
  - `locale`: `$this->locale`
  - `format`: `$this->format`
  - `delivery`: `$this->delivery`
  - `recipients`: `$this->recipients`
  - `recipient_user_ids`: `$this->recipient_user_ids`
  - `external_emails`: `$this->external_emails`
  - `delivery_channels`: `$this->delivery_channels`
  - `sftp`: `$sftp === [] ? null : ['host' => $sftp['host'] ?? null, 'port' => $sftp['port'] ?? 22, 'username' => $sftp['username'] ?? null, 'path' => $sftp['path'] ?? '/', 'secret_set' => !empty($sftp['password']) || !empty($sftp['private_key'])]`
  - `webhook_secret_set`: `!empty($secrets['webhook_secret'])`
  - `is_active`: `$this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `next_run_at`: `$this->next_run_at?->toIso8601String()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `last_status`: `$this->last_status`
  - `last_error`: `$this->last_error`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurer->handle()`, `$this->scheduler->firstRunOn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->isCron())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/export-schedules/cron-preview`

- **Route Name**: `analytics.export-schedules.cron-preview`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@cronPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cron_expression`: `['required', 'string', 'max:100']`
  - `timezone`: `['nullable', 'timezone:all']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['next_runs' => $this->cron->preview($data['cron_expression'], $timezone)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cron->assertValid()`, `$this->cron->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/export-schedules/{id}`

- **Route Name**: `analytics.export-schedules.show`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Analytics\Http\Resources\ExportScheduleResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `designed_report_id`: `$this->designed_report_id`
  - `name`: `$this->name`
  - `frequency`: `$this->frequency`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `cron_expression`: `$this->cron_expression`
  - `timezone`: `$this->timezone`
  - `locale`: `$this->locale`
  - `format`: `$this->format`
  - `delivery`: `$this->delivery`
  - `recipients`: `$this->recipients`
  - `recipient_user_ids`: `$this->recipient_user_ids`
  - `external_emails`: `$this->external_emails`
  - `delivery_channels`: `$this->delivery_channels`
  - `sftp`: `$sftp === [] ? null : ['host' => $sftp['host'] ?? null, 'port' => $sftp['port'] ?? 22, 'username' => $sftp['username'] ?? null, 'path' => $sftp['path'] ?? '/', 'secret_set' => !empty($sftp['password']) || !empty($sftp['private_key'])]`
  - `webhook_secret_set`: `!empty($secrets['webhook_secret'])`
  - `is_active`: `$this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `next_run_at`: `$this->next_run_at?->toIso8601String()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `last_status`: `$this->last_status`
  - `last_error`: `$this->last_error`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytics/export-schedules/{id}`

- **Route Name**: `analytics.export-schedules.update`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveExportScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->isCron() ? $this->cronRules() : $this->datedRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\ExportScheduleResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `designed_report_id`: `$this->designed_report_id`
  - `name`: `$this->name`
  - `frequency`: `$this->frequency`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `cron_expression`: `$this->cron_expression`
  - `timezone`: `$this->timezone`
  - `locale`: `$this->locale`
  - `format`: `$this->format`
  - `delivery`: `$this->delivery`
  - `recipients`: `$this->recipients`
  - `recipient_user_ids`: `$this->recipient_user_ids`
  - `external_emails`: `$this->external_emails`
  - `delivery_channels`: `$this->delivery_channels`
  - `sftp`: `$sftp === [] ? null : ['host' => $sftp['host'] ?? null, 'port' => $sftp['port'] ?? 22, 'username' => $sftp['username'] ?? null, 'path' => $sftp['path'] ?? '/', 'secret_set' => !empty($sftp['password']) || !empty($sftp['private_key'])]`
  - `webhook_secret_set`: `!empty($secrets['webhook_secret'])`
  - `is_active`: `$this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `next_run_at`: `$this->next_run_at?->toIso8601String()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `last_status`: `$this->last_status`
  - `last_error`: `$this->last_error`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->configurer->handle()`, `$this->scheduler->firstRunOn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->isCron())`
  - Branch: `if ((string) $attributes['designed_report_id'] !== (string) $schedule->designed_report_id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytics/export-schedules/{id}`

- **Route Name**: `analytics.export-schedules.destroy`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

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

### `POST /api/v1/analytics/export-schedules/{id}/run`

- **Route Name**: `analytics.export-schedules.run`
- **Action**: `Modules\Analytics\Http\Controllers\ExportScheduleController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Analytics\Http\Resources\ExportScheduleResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `designed_report_id`: `$this->designed_report_id`
  - `name`: `$this->name`
  - `frequency`: `$this->frequency`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `cron_expression`: `$this->cron_expression`
  - `timezone`: `$this->timezone`
  - `locale`: `$this->locale`
  - `format`: `$this->format`
  - `delivery`: `$this->delivery`
  - `recipients`: `$this->recipients`
  - `recipient_user_ids`: `$this->recipient_user_ids`
  - `external_emails`: `$this->external_emails`
  - `delivery_channels`: `$this->delivery_channels`
  - `sftp`: `$sftp === [] ? null : ['host' => $sftp['host'] ?? null, 'port' => $sftp['port'] ?? 22, 'username' => $sftp['username'] ?? null, 'path' => $sftp['path'] ?? '/', 'secret_set' => !empty($sftp['password']) || !empty($sftp['private_key'])]`
  - `webhook_secret_set`: `!empty($secrets['webhook_secret'])`
  - `is_active`: `$this->is_active`
  - `next_run_on`: `$this->next_run_on?->toDateString()`
  - `next_run_at`: `$this->next_run_at?->toIso8601String()`
  - `last_run_at`: `$this->last_run_at?->toIso8601String()`
  - `last_status`: `$this->last_status`
  - `last_error`: `$this->last_error`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->trigger->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/kpi-snapshots`

- **Route Name**: `analytics.kpi-snapshots.index`
- **Action**: `Modules\Analytics\Http\Controllers\KpiSnapshotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `kpi`: `['nullable', 'string', Rule::in($this->snapshots->keys())]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rows, 'KPI snapshots retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->snapshots->keys()`, `$this->clock->today()`, `$this->catalog->canRead()`, `$this->catalog->calculator()`, `$this->snapshots->series()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->catalog->canRead($this->catalog->calculator($key), $request->user()))`
  - Branch: `if (isset($data['kpi']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/kpis`

- **Route Name**: `analytics.kpis.index`
- **Action**: `Modules\Analytics\Http\Controllers\KpiController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\KpiQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `source`: `['nullable', Rule::in(['live', 'snapshot'])]`
    - `kpis`: `['nullable', 'array', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', Rule::in(KpiCatalog::keys())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->snapshots->report($request->kpiKeys(), $request->period(), $request->user()), 'KPIs retrieved from the daily snapshots')`
- **Inline Response**: `successResponse($this->catalog->report($request->kpiKeys(), $request->period(), $request->user()), 'KPIs retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->snapshots->report()`, `$this->catalog->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->wantsSnapshots())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/kpis-export`

- **Route Name**: `analytics.kpis.export`
- **Action**: `Modules\Analytics\Http\Controllers\KpiController@exportSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\KpiQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `source`: `['nullable', Rule::in(['live', 'snapshot'])]`
    - `kpis`: `['nullable', 'array', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', Rule::in(KpiCatalog::keys())]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->report()`, `$this->exporter->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/kpis/{kpi}`

- **Route Name**: `analytics.kpis.show`
- **Action**: `Modules\Analytics\Http\Controllers\KpiController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `kpi`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\KpiQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `source`: `['nullable', Rule::in(['live', 'snapshot'])]`
    - `kpis`: `['nullable', 'array', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', Rule::in(KpiCatalog::keys())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->snapshots->report([$kpi], $request->period(), $request->user())['kpis'][0], 'KPI retrieved from the daily snapshots')`
- **Inline Response**: `successResponse($this->catalog->report([$kpi], $request->period(), $request->user())['kpis'][0], 'KPI retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->snapshots->report()`, `$this->catalog->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->wantsSnapshots())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/kpis/{kpi}/export`

- **Route Name**: `analytics.kpis.export-detail`
- **Action**: `Modules\Analytics\Http\Controllers\KpiController@exportDetail`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `kpi`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\KpiQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `source`: `['nullable', Rule::in(['live', 'snapshot'])]`
    - `kpis`: `['nullable', 'array', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', Rule::in(KpiCatalog::keys())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->canRead()`, `$this->catalog->calculator()`, `$this->catalog->rows()`, `$this->exporter->detail()`, `$this->exporter->isTruncated()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/report-definitions`

- **Route Name**: `analytics.report-definitions.index`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `200`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Analytics\Http\Resources\ReportDefinitionResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `kpis`: `$this->kpis`
  - `period_preset`: `$this->period_preset`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `compare`: `$this->compare`
  - `is_shared`: `$this->is_shared`
  - `is_owner`: `(string) $this->user_id === (string) $request->user()?->id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/report-definitions`

- **Route Name**: `analytics.report-definitions.store`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveReportDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150', Rule::unique('analytics_report_definitions', 'name')->where('tenant_id', $tenantId)->where('user_id', $this->user()?->id)->whereNull('deleted_at')->ignore($ignore)]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `kpis`: `['required', 'array', 'min:1', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', 'distinct', Rule::in(KpiCatalog::keys())]`
    - `period_preset`: `['required', Rule::in(ReportDefinition::Presets)]`
    - `from_date`: `['nullable', 'required_if:period_preset,custom', 'date_format:Y-m-d']`
    - `to_date`: `['nullable', 'required_if:period_preset,custom', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `is_shared`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\ReportDefinitionResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `kpis`: `$this->kpis`
  - `period_preset`: `$this->period_preset`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `compare`: `$this->compare`
  - `is_shared`: `$this->is_shared`
  - `is_owner`: `(string) $this->user_id === (string) $request->user()?->id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/report-definitions/{id}`

- **Route Name**: `analytics.report-definitions.show`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Analytics\Http\Resources\ReportDefinitionResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `kpis`: `$this->kpis`
  - `period_preset`: `$this->period_preset`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `compare`: `$this->compare`
  - `is_shared`: `$this->is_shared`
  - `is_owner`: `(string) $this->user_id === (string) $request->user()?->id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytics/report-definitions/{id}`

- **Route Name**: `analytics.report-definitions.update`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Analytics\Http\Requests\SaveReportDefinitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150', Rule::unique('analytics_report_definitions', 'name')->where('tenant_id', $tenantId)->where('user_id', $this->user()?->id)->whereNull('deleted_at')->ignore($ignore)]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `kpis`: `['required', 'array', 'min:1', 'max:' . count(KpiCatalog::keys())]`
    - `kpis.*`: `['string', 'distinct', Rule::in(KpiCatalog::keys())]`
    - `period_preset`: `['required', Rule::in(ReportDefinition::Presets)]`
    - `from_date`: `['nullable', 'required_if:period_preset,custom', 'date_format:Y-m-d']`
    - `to_date`: `['nullable', 'required_if:period_preset,custom', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `compare`: `['nullable', Rule::in([ReportPeriod::CompareNone, ReportPeriod::ComparePreviousPeriod, ReportPeriod::ComparePreviousYear])]`
    - `is_shared`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Analytics\Http\Resources\ReportDefinitionResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `kpis`: `$this->kpis`
  - `period_preset`: `$this->period_preset`
  - `from_date`: `$this->from_date?->toDateString()`
  - `to_date`: `$this->to_date?->toDateString()`
  - `compare`: `$this->compare`
  - `is_shared`: `$this->is_shared`
  - `is_owner`: `(string) $this->user_id === (string) $request->user()?->id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $definition`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytics/report-definitions/{id}`

- **Route Name**: `analytics.report-definitions.destroy`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Report definition deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $definition`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/report-definitions/{id}/export`

- **Route Name**: `analytics.report-definitions.export`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->exporter->summary()`, `$this->runner->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/report-definitions/{id}/run`

- **Route Name**: `analytics.report-definitions.run`
- **Action**: `Modules\Analytics\Http\Controllers\ReportDefinitionController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->runner->run($this->find($request, $id), $request->user()), 'Report calculated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runner->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/revenue-comparison`

- **Route Name**: `analytics.revenue-comparison`
- **Action**: `Modules\Analytics\Http\Controllers\AnalyticsController@revenueComparison`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($analytics->yearOverYear((int) ($validated['year'] ?? now()->format('Y'))), 'Revenue comparison retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/semantic/catalog`

- **Route Name**: `analytics.semantic.catalog`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->catalogHandler->handle(new GetSemanticLayerCatalogQuery($request->user())), 'Catalog retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogHandler->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/semantic/datasets`

- **Route Name**: `analytics.semantic.datasets.index`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($datasets, 'Datasets retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->readableBy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/semantic/datasets/{dataset}`

- **Route Name**: `analytics.semantic.datasets.show`
- **Action**: `Modules\Analytics\Http\Controllers\SemanticLayerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytics`

#### Parametri di Route e Query String
- **Route Params**: `dataset`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->engine->datasetFor($found->key, $request->user())->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->find()`, `$this->engine->datasetFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/report-downloads/analytics/{run}`

- **Route Name**: `analytics.exports.download`
- **Action**: `Modules\Analytics\Http\Controllers\ExportDownloadController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`, `Illuminate\Routing\Middleware\ValidateSignature`

#### Parametri di Route e Query String
- **Route Params**: `run`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auditLedger->recordPayload()`, `$this->formatter->mimeType()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

