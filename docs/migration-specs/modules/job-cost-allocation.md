# Modulo: JOB COST ALLOCATION

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/job-cost-allocation/jobs` | `job-cost-allocation.jobs` | `Modules\JobCostAllocation\Http\Controllers\ReportController@jobs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/lookups` | `job-cost-allocation.lookups` | `Modules\JobCostAllocation\Http\Controllers\ReportController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/pools` | `job-cost-allocation.pools.index` | `Modules\JobCostAllocation\Http\Controllers\PoolController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `POST` | `/api/v1/job-cost-allocation/pools` | `job-cost-allocation.pools.store` | `Modules\JobCostAllocation\Http\Controllers\PoolController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/pools/{id}` | `job-cost-allocation.pools.show` | `Modules\JobCostAllocation\Http\Controllers\PoolController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `PUT` | `/api/v1/job-cost-allocation/pools/{id}` | `job-cost-allocation.pools.update` | `Modules\JobCostAllocation\Http\Controllers\PoolController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `DELETE` | `/api/v1/job-cost-allocation/pools/{id}` | `job-cost-allocation.pools.destroy` | `Modules\JobCostAllocation\Http\Controllers\PoolController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/pools/{id}/driver-weights` | `job-cost-allocation.pools.weights` | `Modules\JobCostAllocation\Http\Controllers\PoolController@weights` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `PUT` | `/api/v1/job-cost-allocation/pools/{id}/driver-weights` | `job-cost-allocation.pools.weights.update` | `Modules\JobCostAllocation\Http\Controllers\PoolController@configureWeights` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/reports/three-level-margins` | `job-cost-allocation.reports.three-level-margins` | `Modules\JobCostAllocation\Http\Controllers\ReportController@threeLevelMargins` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/reports/wip-valuation` | `job-cost-allocation.reports.wip-valuation` | `Modules\JobCostAllocation\Http\Controllers\ReportController@wipValuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/runs` | `job-cost-allocation.runs.index` | `Modules\JobCostAllocation\Http\Controllers\RunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `POST` | `/api/v1/job-cost-allocation/runs/simulate` | `job-cost-allocation.runs.simulate` | `Modules\JobCostAllocation\Http\Controllers\RunController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/runs/{id}` | `job-cost-allocation.runs.show` | `Modules\JobCostAllocation\Http\Controllers\RunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `POST` | `/api/v1/job-cost-allocation/runs/{id}/consolidate` | `job-cost-allocation.runs.consolidate` | `Modules\JobCostAllocation\Http\Controllers\RunController@consolidate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/runs/{id}/postings` | `job-cost-allocation.runs.postings` | `Modules\JobCostAllocation\Http\Controllers\RunController@postings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/runs/{id}/preview` | `job-cost-allocation.runs.preview` | `Modules\JobCostAllocation\Http\Controllers\RunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `GET|HEAD` | `/api/v1/job-cost-allocation/runs/{id}/reconciliation` | `job-cost-allocation.runs.reconciliation` | `Modules\JobCostAllocation\Http\Controllers\RunController@reconciliation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |
| `POST` | `/api/v1/job-cost-allocation/runs/{id}/reverse` | `job-cost-allocation.runs.reverse` | `Modules\JobCostAllocation\Http\Controllers\RunController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/job-cost-allocation/jobs`

- **Route Name**: `job-cost-allocation.jobs`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\ReportController@jobs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year` (default: `(string`)
  - `month` (default: `(string`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($read->jobs($year, $month), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/lookups`

- **Route Name**: `job-cost-allocation.lookups`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\ReportController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($read->lookups(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/pools`

- **Route Name**: `job-cost-allocation.pools.index`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `cost_tier`
  - `is_active`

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

### `POST /api/v1/job-cost-allocation/pools`

- **Route Name**: `job-cost-allocation.pools.store`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\SavePoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9_.\-]+$/', $unique]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `cost_tier`: `[$required, Rule::in(CostTier::values())]`
    - `driver_type`: `[$required, Rule::in(DriverType::values())]`
    - `fallback_driver_type`: `['nullable', Rule::in(DriverType::values())]`
    - `source_account_codes`: `['nullable', 'array', 'max:100']`
    - `source_account_codes.*`: `['string', 'max:40']`
    - `source_cost_center_ids`: `['nullable', 'array', 'max:100']`
    - `source_cost_center_ids.*`: `['uuid', Rule::exists('cost_centers', 'id')->where('tenant_id', $tenantId)]`
    - `eligibility_filters`: `['nullable', 'array']`
    - `eligibility_filters.project_types`: `['sometimes', 'array']`
    - `eligibility_filters.project_types.*`: `['string', 'max:60']`
    - `eligibility_filters.statuses`: `['sometimes', 'array']`
    - `eligibility_filters.statuses.*`: `['string', 'max:40']`
    - `eligibility_filters.excluded_project_ids`: `['sometimes', 'array']`
    - `eligibility_filters.excluded_project_ids.*`: `['uuid']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\PoolResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `cost_tier`: `$this->cost_tier->value`
  - `driver_type`: `$this->driver_type->value`
  - `driver_is_manual`: `$this->driver_type->isManual()`
  - `fallback_driver_type`: `$this->fallback_driver_type?->value`
  - `source_account_codes`: `$this->source_account_codes ?? []`
  - `source_cost_center_ids`: `$this->source_cost_center_ids ?? []`
  - `eligibility_filters`: `$this->eligibility_filters ?? (object) []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/pools/{id}`

- **Route Name**: `job-cost-allocation.pools.show`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\PoolResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `cost_tier`: `$this->cost_tier->value`
  - `driver_type`: `$this->driver_type->value`
  - `driver_is_manual`: `$this->driver_type->isManual()`
  - `fallback_driver_type`: `$this->fallback_driver_type?->value`
  - `source_account_codes`: `$this->source_account_codes ?? []`
  - `source_cost_center_ids`: `$this->source_cost_center_ids ?? []`
  - `eligibility_filters`: `$this->eligibility_filters ?? (object) []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/job-cost-allocation/pools/{id}`

- **Route Name**: `job-cost-allocation.pools.update`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\SavePoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', 'regex:/^[A-Za-z0-9_.\-]+$/', $unique]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `cost_tier`: `[$required, Rule::in(CostTier::values())]`
    - `driver_type`: `[$required, Rule::in(DriverType::values())]`
    - `fallback_driver_type`: `['nullable', Rule::in(DriverType::values())]`
    - `source_account_codes`: `['nullable', 'array', 'max:100']`
    - `source_account_codes.*`: `['string', 'max:40']`
    - `source_cost_center_ids`: `['nullable', 'array', 'max:100']`
    - `source_cost_center_ids.*`: `['uuid', Rule::exists('cost_centers', 'id')->where('tenant_id', $tenantId)]`
    - `eligibility_filters`: `['nullable', 'array']`
    - `eligibility_filters.project_types`: `['sometimes', 'array']`
    - `eligibility_filters.project_types.*`: `['string', 'max:60']`
    - `eligibility_filters.statuses`: `['sometimes', 'array']`
    - `eligibility_filters.statuses.*`: `['string', 'max:40']`
    - `eligibility_filters.excluded_project_ids`: `['sometimes', 'array']`
    - `eligibility_filters.excluded_project_ids.*`: `['uuid']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\PoolResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `cost_tier`: `$this->cost_tier->value`
  - `driver_type`: `$this->driver_type->value`
  - `driver_is_manual`: `$this->driver_type->isManual()`
  - `fallback_driver_type`: `$this->fallback_driver_type?->value`
  - `source_account_codes`: `$this->source_account_codes ?? []`
  - `source_cost_center_ids`: `$this->source_cost_center_ids ?? []`
  - `eligibility_filters`: `$this->eligibility_filters ?? (object) []`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/job-cost-allocation/pools/{id}`

- **Route Name**: `job-cost-allocation.pools.destroy`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('pool_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/pools/{id}/driver-weights`

- **Route Name**: `job-cost-allocation.pools.weights`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@weights`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `year` (default: `(string`)
  - `month` (default: `(string`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($read->manualWeights($pool->id, (int) $request->query('year', (string) now()->year), (int) $request->query('month', (string) now()->month)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/job-cost-allocation/pools/{id}/driver-weights`

- **Route Name**: `job-cost-allocation.pools.weights.update`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\PoolController@configureWeights`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ConfigureDriverWeightsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['required', 'integer', 'min:1', 'max:12']`
    - `bases`: `['present', 'array', 'max:2000']`
    - `bases.*.project_id`: `['required', 'uuid', 'distinct', Rule::exists('projects', 'id')->where('tenant_id', $tenantId)]`
    - `bases.*.raw_base_value`: `['required', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $this->message('weights_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/reports/three-level-margins`

- **Route Name**: `job-cost-allocation.reports.three-level-margins`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\ReportController@threeLevelMargins`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ReportFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_from`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `period_to`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `project_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `project_manager_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `run_status`: `['nullable', Rule::in(AllocationRunStatus::values())]`
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `format`: `['nullable', Rule::in(['json', 'csv', 'xlsx'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->execute($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/reports/wip-valuation`

- **Route Name**: `job-cost-allocation.reports.wip-valuation`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\ReportController@wipValuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `download`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ReportFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_from`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `period_to`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `project_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `project_manager_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `run_status`: `['nullable', Rule::in(AllocationRunStatus::values())]`
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `format`: `['nullable', Rule::in(['json', 'csv', 'xlsx'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->execute($year), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($format === 'json' && !$request->boolean('download'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/runs`

- **Route Name**: `job-cost-allocation.runs.index`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ReportFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_from`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `period_to`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `project_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `project_manager_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'max:40']`
    - `run_status`: `['nullable', Rule::in(AllocationRunStatus::values())]`
    - `year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `format`: `['nullable', Rule::in(['json', 'csv', 'xlsx'])]`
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

### `POST /api/v1/job-cost-allocation/runs/simulate`

- **Route Name**: `job-cost-allocation.runs.simulate`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\SimulateRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `month`: `['required', 'integer', 'min:1', 'max:12']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `status`: `$this->status->value`
  - `total_pool_amount`: `$this->total_pool_amount`
  - `total_indirect_labor_amount`: `$this->total_indirect_labor_amount`
  - `total_allocated_amount`: `$this->total_allocated_amount`
  - `total_indirect_hours`: `$this->total_indirect_hours`
  - `jobs_count`: `$this->jobs_count`
  - `journal_reference`: `$this->journal_reference`
  - `reversal_reference`: `$this->reversal_reference`
  - `reversal_reason`: `$this->reversal_reason`
  - `notes`: `$this->notes`
  - `simulated_at`: `$this->simulated_at?->toIso8601String()`
  - `consolidated_at`: `$this->consolidated_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `preview`: `$this->when($request->boolean('with_preview') || $request->routeIs('job-cost-allocation.runs.show', 'job-cost-allocation.runs.simulate'), fn(): array => $this->preview ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/runs/{id}`

- **Route Name**: `job-cost-allocation.runs.show`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `status`: `$this->status->value`
  - `total_pool_amount`: `$this->total_pool_amount`
  - `total_indirect_labor_amount`: `$this->total_indirect_labor_amount`
  - `total_allocated_amount`: `$this->total_allocated_amount`
  - `total_indirect_hours`: `$this->total_indirect_hours`
  - `jobs_count`: `$this->jobs_count`
  - `journal_reference`: `$this->journal_reference`
  - `reversal_reference`: `$this->reversal_reference`
  - `reversal_reason`: `$this->reversal_reason`
  - `notes`: `$this->notes`
  - `simulated_at`: `$this->simulated_at?->toIso8601String()`
  - `consolidated_at`: `$this->consolidated_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `preview`: `$this->when($request->boolean('with_preview') || $request->routeIs('job-cost-allocation.runs.show', 'job-cost-allocation.runs.simulate'), fn(): array => $this->preview ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/job-cost-allocation/runs/{id}/consolidate`

- **Route Name**: `job-cost-allocation.runs.consolidate`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@consolidate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ConsolidateRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `confirm`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `status`: `$this->status->value`
  - `total_pool_amount`: `$this->total_pool_amount`
  - `total_indirect_labor_amount`: `$this->total_indirect_labor_amount`
  - `total_allocated_amount`: `$this->total_allocated_amount`
  - `total_indirect_hours`: `$this->total_indirect_hours`
  - `jobs_count`: `$this->jobs_count`
  - `journal_reference`: `$this->journal_reference`
  - `reversal_reference`: `$this->reversal_reference`
  - `reversal_reason`: `$this->reversal_reason`
  - `notes`: `$this->notes`
  - `simulated_at`: `$this->simulated_at?->toIso8601String()`
  - `consolidated_at`: `$this->consolidated_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `preview`: `$this->when($request->boolean('with_preview') || $request->routeIs('job-cost-allocation.runs.show', 'job-cost-allocation.runs.simulate'), fn(): array => $this->preview ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/runs/{id}/postings`

- **Route Name**: `job-cost-allocation.runs.postings`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@postings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\PostingResource`
  - `id`: `$this->id`
  - `run_id`: `$this->run_id`
  - `pool_id`: `$this->pool_id`
  - `project_id`: `$this->project_id`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `posting_type`: `$this->posting_type->value`
  - `driver_base`: `$this->driver_base`
  - `weight_percentage`: `$this->weight_percentage`
  - `amount`: `$this->amount`
  - `journal_reference`: `$this->journal_reference`
  - `reverses_posting_id`: `$this->reverses_posting_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/runs/{id}/preview`

- **Route Name**: `job-cost-allocation.runs.preview`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($query->execute($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/job-cost-allocation/runs/{id}/reconciliation`

- **Route Name**: `job-cost-allocation.runs.reconciliation`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@reconciliation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\ReconciliationResource`
  - `id`: `$this->id`
  - `employee_id`: `$this->employee_id`
  - `department_id`: `$this->department_id`
  - `payroll_hours`: `$this->payroll_hours`
  - `direct_hours`: `$this->direct_hours`
  - `indirect_hours`: `$this->indirect_hours`
  - `overbooked_hours`: `$this->overbooked_hours`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `indirect_cost`: `$this->indirect_cost`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/job-cost-allocation/runs/{id}/reverse`

- **Route Name**: `job-cost-allocation.runs.reverse`
- **Action**: `Modules\JobCostAllocation\Http\Controllers\RunController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:job_cost_allocation`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\JobCostAllocation\Http\Requests\ReverseRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\JobCostAllocation\Http\Resources\RunResource`
  - `id`: `$this->id`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `status`: `$this->status->value`
  - `total_pool_amount`: `$this->total_pool_amount`
  - `total_indirect_labor_amount`: `$this->total_indirect_labor_amount`
  - `total_allocated_amount`: `$this->total_allocated_amount`
  - `total_indirect_hours`: `$this->total_indirect_hours`
  - `jobs_count`: `$this->jobs_count`
  - `journal_reference`: `$this->journal_reference`
  - `reversal_reference`: `$this->reversal_reference`
  - `reversal_reason`: `$this->reversal_reason`
  - `notes`: `$this->notes`
  - `simulated_at`: `$this->simulated_at?->toIso8601String()`
  - `consolidated_at`: `$this->consolidated_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `preview`: `$this->when($request->boolean('with_preview') || $request->routeIs('job-cost-allocation.runs.show', 'job-cost-allocation.runs.simulate'), fn(): array => $this->preview ?? [])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

