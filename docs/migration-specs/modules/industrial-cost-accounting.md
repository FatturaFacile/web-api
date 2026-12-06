# Modulo: INDUSTRIAL COST ACCOUNTING

Totale endpoint: **28**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/industrial-accounting/abc/calculations` | `industrial.abc.calculations` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@calculations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/abc/calculations/compute` | `industrial.abc.compute` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/abc/contribution-margin` | `industrial.abc.contribution-margin` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@contributionMargin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/abc/pools` | `industrial.abc.pools.index` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@pools` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/abc/pools` | `industrial.abc.pools.store` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@storePool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `PUT` | `/api/v1/industrial-accounting/abc/pools/{id}` | `industrial.abc.pools.update` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@updatePool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `DELETE` | `/api/v1/industrial-accounting/abc/pools/{id}` | `industrial.abc.pools.destroy` | `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@destroyPool` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/allocation-runs` | `industrial.runs.index` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/allocation-runs/close` | `industrial.runs.close` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/allocation-runs/simulate` | `industrial.runs.simulate` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/allocation-runs/{id}` | `industrial.runs.show` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/allocation-runs/{id}/journal` | `industrial.runs.journal` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@journal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/allocation-runs/{id}/matrix` | `industrial.runs.matrix` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/cost-centers` | `industrial.cost-centers.index` | `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/cost-centers` | `industrial.cost-centers.store` | `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `PUT` | `/api/v1/industrial-accounting/cost-centers/{id}` | `industrial.cost-centers.update` | `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `DELETE` | `/api/v1/industrial-accounting/cost-centers/{id}` | `industrial.cost-centers.destroy` | `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/cost-flows` | `industrial.cost-flows` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@sankey` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/driver-matrix` | `industrial.driver-matrix.show` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `PUT` | `/api/v1/industrial-accounting/driver-matrix` | `industrial.driver-matrix.save` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@saveMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/driver-matrix/sync` | `industrial.driver-matrix.sync` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/drivers` | `industrial.drivers.index` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/drivers` | `industrial.drivers.store` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `PUT` | `/api/v1/industrial-accounting/drivers/{id}` | `industrial.drivers.update` | `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/variances` | `industrial.variances` | `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@variances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/wip-valuations` | `industrial.wip.index` | `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `GET|HEAD` | `/api/v1/industrial-accounting/wip-valuations/export` | `industrial.wip.export` | `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |
| `POST` | `/api/v1/industrial-accounting/wip-valuations/generate` | `industrial.wip.generate` | `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/industrial-accounting/abc/calculations`

- **Route Name**: `industrial.abc.calculations`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@calculations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/industrial-accounting/abc/calculations/compute`

- **Route Name**: `industrial.abc.compute`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\ComputeAbcCostingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accounting_standard`: `['required', Rule::enum(AccountingStandard::class)]`
    - `run_id`: `['nullable', 'uuid', Rule::exists('cost_allocation_cascade_runs', 'id')]`
    - `persist`: `['nullable', 'boolean']`
    - `items`: `['required', 'array', 'min:1', 'max:500']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0', 'max:1000000000']`
    - `items.*.selling_price`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `items.*.direct_material`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `items.*.direct_labor`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `items.*.direct_machine`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `items.*.sub_activity_cost`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `items.*.product_id`: `['nullable', 'uuid']`
    - `items.*.product_family`: `['nullable', 'string', 'max:80']`
    - `items.*.customer_id`: `['nullable', 'uuid']`
    - `items.*.lot_number`: `['nullable', 'string', 'max:60']`
    - `items.*.production_order_id`: `['nullable', 'uuid']`
    - `items.*.consumption`: `['nullable', 'array', 'max:50']`
    - `items.*.consumption.*.pool_code`: `['required', 'string', 'max:40']`
    - `items.*.consumption.*.driver_volume`: `['required', 'numeric', 'min:0', 'max:1000000000000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\ProductCostCalculationResource`
  - `id`: `$this->id`
  - `run_id`: `$this->run_id`
  - `product_id`: `$this->product_id`
  - `production_order_id`: `$this->production_order_id`
  - `lot_number`: `$this->lot_number`
  - `product_family`: `$this->product_family`
  - `customer_id`: `$this->customer_id`
  - `valuation_strategy`: `$this->valuation_strategy->value`
  - `batch_quantity`: `(float) $this->batch_quantity`
  - `direct_material_cost`: `(float) $this->direct_material_cost`
  - `direct_labor_cost`: `(float) $this->direct_labor_cost`
  - `direct_machine_cost`: `(float) $this->direct_machine_cost`
  - `abc_indirect_activities_json`: `$this->abc_indirect_activities_json`
  - `total_industrial_cost`: `(float) $this->total_industrial_cost`
  - `commercial_admin_overhead_cost`: `(float) $this->commercial_admin_overhead_cost`
  - `full_commercial_cost`: `(float) $this->full_commercial_cost`
  - `unit_industrial_cost`: `(float) $this->unit_industrial_cost`
  - `unit_full_cost`: `(float) $this->unit_full_cost`
  - `traditional_unit_cost`: `(float) $this->traditional_unit_cost`
  - `selling_price`: `(float) $this->selling_price`
  - `contribution_margin_1`: `(float) $this->contribution_margin_1`
  - `contribution_margin_2`: `(float) $this->contribution_margin_2`
  - `contribution_margin_3`: `(float) $this->contribution_margin_3`
  - `is_low_volume_margin_erosion`: `$this->is_low_volume_margin_erosion`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/abc/contribution-margin`

- **Route Name**: `industrial.abc.contribution-margin`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@contributionMargin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->contributionMargin($groupBy, $this->stringQuery('from'), $this->stringQuery('to')), $this->message('loaded'), 200, ['group_by' => $groupBy])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/abc/pools`

- **Route Name**: `industrial.abc.pools.index`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@pools`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\ActivityPoolResource`
  - `id`: `$this->id`
  - `cost_center_id`: `$this->cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type->value`
  - `driver_id`: `$this->driver_id`
  - `total_activity_cost`: `(float) $this->total_activity_cost`
  - `total_driver_volume`: `(float) $this->total_driver_volume`
  - `calculated_rate_per_driver_unit`: `(float) $this->calculated_rate_per_driver_unit`
  - `standard_rate_per_driver_unit`: `(float) $this->standard_rate_per_driver_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/abc/pools`

- **Route Name**: `industrial.abc.pools.store`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@storePool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveActivityPoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('abc_activity_pools', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `activity_type`: `[$required, Rule::enum(ActivityType::class)]`
    - `driver_id`: `['nullable', 'uuid', Rule::exists('cost_allocation_drivers', 'id')]`
    - `total_activity_cost`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `total_driver_volume`: `['nullable', 'numeric', 'min:0', 'max:1000000000000']`
    - `standard_rate_per_driver_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\ActivityPoolResource`
  - `id`: `$this->id`
  - `cost_center_id`: `$this->cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type->value`
  - `driver_id`: `$this->driver_id`
  - `total_activity_cost`: `(float) $this->total_activity_cost`
  - `total_driver_volume`: `(float) $this->total_driver_volume`
  - `calculated_rate_per_driver_unit`: `(float) $this->calculated_rate_per_driver_unit`
  - `standard_rate_per_driver_unit`: `(float) $this->standard_rate_per_driver_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-accounting/abc/pools/{id}`

- **Route Name**: `industrial.abc.pools.update`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@updatePool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveActivityPoolRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('abc_activity_pools', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `activity_type`: `[$required, Rule::enum(ActivityType::class)]`
    - `driver_id`: `['nullable', 'uuid', Rule::exists('cost_allocation_drivers', 'id')]`
    - `total_activity_cost`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `total_driver_volume`: `['nullable', 'numeric', 'min:0', 'max:1000000000000']`
    - `standard_rate_per_driver_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\ActivityPoolResource`
  - `id`: `$this->id`
  - `cost_center_id`: `$this->cost_center_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `activity_type`: `$this->activity_type->value`
  - `driver_id`: `$this->driver_id`
  - `total_activity_cost`: `(float) $this->total_activity_cost`
  - `total_driver_volume`: `(float) $this->total_driver_volume`
  - `calculated_rate_per_driver_unit`: `(float) $this->calculated_rate_per_driver_unit`
  - `standard_rate_per_driver_unit`: `(float) $this->standard_rate_per_driver_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/industrial-accounting/abc/pools/{id}`

- **Route Name**: `industrial.abc.pools.destroy`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AbcController@destroyPool`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/allocation-runs`

- **Route Name**: `industrial.runs.index`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `POST /api/v1/industrial-accounting/allocation-runs/close`

- **Route Name**: `industrial.runs.close`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\RunAllocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `period_month`: `['required', 'integer', 'min:1', 'max:12']`
    - `accounting_standard`: `['required', Rule::enum(AccountingStandard::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `collect_from_erp`: `['nullable', 'boolean']`
    - `hours`: `['nullable', 'array', 'max:500']`
    - `hours.*.cost_center_id`: `['required', 'uuid']`
    - `hours.*.actual_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `hours.*.standard_hours_allowed`: `['nullable', 'numeric', 'min:0', 'max:100000000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\AllocationRunResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `status`: `$this->status->value`
  - `step_down_allocations`: `$this->step_down_allocations_json`
  - `kalkulatorische_adjustments`: `$this->kalkulatorische_adjustments_json`
  - `analytical_journal_entries_count`: `count($this->analytical_journal_entries_json ?? [])`
  - `executed_by`: `$this->executed_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `results`: `$this->whenLoaded('results', fn() => $this->results->map(fn($result): array => (new PeriodResultResource($result))->toArray($request) + ['cost_center' => $result->costCenter === null ? null : ['code' => $result->costCenter->code, 'name' => $result->costCenter->name, 'category' => $result->costCenter->category->value]])->values()->all())`
  - **Nested Resource `Modules\IndustrialCostAccounting\Http\Resources\PeriodResultResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `primary_fixed_costs`: `(float) $this->primary_fixed_costs`
    - `primary_variable_costs`: `(float) $this->primary_variable_costs`
    - `kalkulatorische_costs`: `(float) $this->kalkulatorische_costs`
    - `secondary_received_costs`: `(float) $this->secondary_received_costs`
    - `secondary_ceded_costs`: `(float) $this->secondary_ceded_costs`
    - `total_allocated_cost`: `(float) $this->total_allocated_cost`
    - `actual_hours`: `(float) $this->actual_hours`
    - `standard_hours_allowed`: `(float) $this->standard_hours_allowed`
    - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
    - `actual_hourly_rate`: `(float) $this->actual_hourly_rate`
    - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
    - `price_variance`: `(float) $this->price_variance`
    - `efficiency_variance`: `(float) $this->efficiency_variance`
    - `volume_absorption_variance`: `(float) $this->volume_absorption_variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/allocation-runs/simulate`

- **Route Name**: `industrial.runs.simulate`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\RunAllocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `period_month`: `['required', 'integer', 'min:1', 'max:12']`
    - `accounting_standard`: `['required', Rule::enum(AccountingStandard::class)]`
    - `allocation_method`: `['required', Rule::enum(AllocationMethod::class)]`
    - `collect_from_erp`: `['nullable', 'boolean']`
    - `hours`: `['nullable', 'array', 'max:500']`
    - `hours.*.cost_center_id`: `['required', 'uuid']`
    - `hours.*.actual_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `hours.*.standard_hours_allowed`: `['nullable', 'numeric', 'min:0', 'max:100000000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\AllocationRunResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `status`: `$this->status->value`
  - `step_down_allocations`: `$this->step_down_allocations_json`
  - `kalkulatorische_adjustments`: `$this->kalkulatorische_adjustments_json`
  - `analytical_journal_entries_count`: `count($this->analytical_journal_entries_json ?? [])`
  - `executed_by`: `$this->executed_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `results`: `$this->whenLoaded('results', fn() => $this->results->map(fn($result): array => (new PeriodResultResource($result))->toArray($request) + ['cost_center' => $result->costCenter === null ? null : ['code' => $result->costCenter->code, 'name' => $result->costCenter->name, 'category' => $result->costCenter->category->value]])->values()->all())`
  - **Nested Resource `Modules\IndustrialCostAccounting\Http\Resources\PeriodResultResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `primary_fixed_costs`: `(float) $this->primary_fixed_costs`
    - `primary_variable_costs`: `(float) $this->primary_variable_costs`
    - `kalkulatorische_costs`: `(float) $this->kalkulatorische_costs`
    - `secondary_received_costs`: `(float) $this->secondary_received_costs`
    - `secondary_ceded_costs`: `(float) $this->secondary_ceded_costs`
    - `total_allocated_cost`: `(float) $this->total_allocated_cost`
    - `actual_hours`: `(float) $this->actual_hours`
    - `standard_hours_allowed`: `(float) $this->standard_hours_allowed`
    - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
    - `actual_hourly_rate`: `(float) $this->actual_hourly_rate`
    - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
    - `price_variance`: `(float) $this->price_variance`
    - `efficiency_variance`: `(float) $this->efficiency_variance`
    - `volume_absorption_variance`: `(float) $this->volume_absorption_variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/allocation-runs/{id}`

- **Route Name**: `industrial.runs.show`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\AllocationRunResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `status`: `$this->status->value`
  - `step_down_allocations`: `$this->step_down_allocations_json`
  - `kalkulatorische_adjustments`: `$this->kalkulatorische_adjustments_json`
  - `analytical_journal_entries_count`: `count($this->analytical_journal_entries_json ?? [])`
  - `executed_by`: `$this->executed_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `results`: `$this->whenLoaded('results', fn() => $this->results->map(fn($result): array => (new PeriodResultResource($result))->toArray($request) + ['cost_center' => $result->costCenter === null ? null : ['code' => $result->costCenter->code, 'name' => $result->costCenter->name, 'category' => $result->costCenter->category->value]])->values()->all())`
  - **Nested Resource `Modules\IndustrialCostAccounting\Http\Resources\PeriodResultResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `primary_fixed_costs`: `(float) $this->primary_fixed_costs`
    - `primary_variable_costs`: `(float) $this->primary_variable_costs`
    - `kalkulatorische_costs`: `(float) $this->kalkulatorische_costs`
    - `secondary_received_costs`: `(float) $this->secondary_received_costs`
    - `secondary_ceded_costs`: `(float) $this->secondary_ceded_costs`
    - `total_allocated_cost`: `(float) $this->total_allocated_cost`
    - `actual_hours`: `(float) $this->actual_hours`
    - `standard_hours_allowed`: `(float) $this->standard_hours_allowed`
    - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
    - `actual_hourly_rate`: `(float) $this->actual_hourly_rate`
    - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
    - `price_variance`: `(float) $this->price_variance`
    - `efficiency_variance`: `(float) $this->efficiency_variance`
    - `volume_absorption_variance`: `(float) $this->volume_absorption_variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/allocation-runs/{id}/journal`

- **Route Name**: `industrial.runs.journal`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@journal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->run($id)->analytical_journal_entries_json ?? [], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/allocation-runs/{id}/matrix`

- **Route Name**: `industrial.runs.matrix`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\AllocationRunResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `allocation_method`: `$this->allocation_method->value`
  - `status`: `$this->status->value`
  - `step_down_allocations`: `$this->step_down_allocations_json`
  - `kalkulatorische_adjustments`: `$this->kalkulatorische_adjustments_json`
  - `analytical_journal_entries_count`: `count($this->analytical_journal_entries_json ?? [])`
  - `executed_by`: `$this->executed_by`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `results`: `$this->whenLoaded('results', fn() => $this->results->map(fn($result): array => (new PeriodResultResource($result))->toArray($request) + ['cost_center' => $result->costCenter === null ? null : ['code' => $result->costCenter->code, 'name' => $result->costCenter->name, 'category' => $result->costCenter->category->value]])->values()->all())`
  - **Nested Resource `Modules\IndustrialCostAccounting\Http\Resources\PeriodResultResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `cost_center_id`: `$this->cost_center_id`
    - `primary_fixed_costs`: `(float) $this->primary_fixed_costs`
    - `primary_variable_costs`: `(float) $this->primary_variable_costs`
    - `kalkulatorische_costs`: `(float) $this->kalkulatorische_costs`
    - `secondary_received_costs`: `(float) $this->secondary_received_costs`
    - `secondary_ceded_costs`: `(float) $this->secondary_ceded_costs`
    - `total_allocated_cost`: `(float) $this->total_allocated_cost`
    - `actual_hours`: `(float) $this->actual_hours`
    - `standard_hours_allowed`: `(float) $this->standard_hours_allowed`
    - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
    - `actual_hourly_rate`: `(float) $this->actual_hourly_rate`
    - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
    - `price_variance`: `(float) $this->price_variance`
    - `efficiency_variance`: `(float) $this->efficiency_variance`
    - `volume_absorption_variance`: `(float) $this->volume_absorption_variance`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/cost-centers`

- **Route Name**: `industrial.cost-centers.index`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\CostCenterResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category`: `$this->category->value`
  - `sub_category`: `$this->sub_category?->value`
  - `allocation_order`: `(int) $this->allocation_order`
  - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
  - `capacity_practical_hours`: `(float) $this->capacity_practical_hours`
  - `fixed_cost_pool`: `(float) $this->fixed_cost_pool`
  - `variable_cost_pool`: `(float) $this->variable_cost_pool`
  - `kalkulatorische_depreciation_delta`: `(float) $this->kalkulatorische_depreciation_delta`
  - `kalkulatorische_interest_rate`: `(float) $this->kalkulatorische_interest_rate`
  - `invested_capital_base`: `(float) $this->invested_capital_base`
  - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
  - `mes_machine_center_id`: `$this->mes_machine_center_id`
  - `gl_account_prefix`: `$this->gl_account_prefix`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/cost-centers`

- **Route Name**: `industrial.cost-centers.store`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveCostCenterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('industrial_cost_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `category`: `[$required, Rule::enum(CostCenterCategory::class)]`
    - `sub_category`: `['nullable', Rule::enum(CostCenterSubCategory::class)]`
    - `allocation_order`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `capacity_normal_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `capacity_practical_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `fixed_cost_pool`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `variable_cost_pool`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `kalkulatorische_depreciation_delta`: `['nullable', 'numeric', 'min:-100000000000', 'max:100000000000']`
    - `kalkulatorische_interest_rate`: `['nullable', 'numeric', 'min:0', 'max:1']`
    - `invested_capital_base`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `standard_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mes_machine_center_id`: `['nullable', 'uuid']`
    - `gl_account_prefix`: `['nullable', 'string', 'max:20']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\CostCenterResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category`: `$this->category->value`
  - `sub_category`: `$this->sub_category?->value`
  - `allocation_order`: `(int) $this->allocation_order`
  - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
  - `capacity_practical_hours`: `(float) $this->capacity_practical_hours`
  - `fixed_cost_pool`: `(float) $this->fixed_cost_pool`
  - `variable_cost_pool`: `(float) $this->variable_cost_pool`
  - `kalkulatorische_depreciation_delta`: `(float) $this->kalkulatorische_depreciation_delta`
  - `kalkulatorische_interest_rate`: `(float) $this->kalkulatorische_interest_rate`
  - `invested_capital_base`: `(float) $this->invested_capital_base`
  - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
  - `mes_machine_center_id`: `$this->mes_machine_center_id`
  - `gl_account_prefix`: `$this->gl_account_prefix`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-accounting/cost-centers/{id}`

- **Route Name**: `industrial.cost-centers.update`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveCostCenterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', Rule::exists('industrial_cost_centers', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('industrial_cost_centers', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `category`: `[$required, Rule::enum(CostCenterCategory::class)]`
    - `sub_category`: `['nullable', Rule::enum(CostCenterSubCategory::class)]`
    - `allocation_order`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `capacity_normal_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `capacity_practical_hours`: `['nullable', 'numeric', 'min:0', 'max:100000000']`
    - `fixed_cost_pool`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `variable_cost_pool`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `kalkulatorische_depreciation_delta`: `['nullable', 'numeric', 'min:-100000000000', 'max:100000000000']`
    - `kalkulatorische_interest_rate`: `['nullable', 'numeric', 'min:0', 'max:1']`
    - `invested_capital_base`: `['nullable', 'numeric', 'min:0', 'max:100000000000']`
    - `standard_hourly_rate`: `['nullable', 'numeric', 'min:0', 'max:1000000']`
    - `mes_machine_center_id`: `['nullable', 'uuid']`
    - `gl_account_prefix`: `['nullable', 'string', 'max:20']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\CostCenterResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category`: `$this->category->value`
  - `sub_category`: `$this->sub_category?->value`
  - `allocation_order`: `(int) $this->allocation_order`
  - `capacity_normal_hours`: `(float) $this->capacity_normal_hours`
  - `capacity_practical_hours`: `(float) $this->capacity_practical_hours`
  - `fixed_cost_pool`: `(float) $this->fixed_cost_pool`
  - `variable_cost_pool`: `(float) $this->variable_cost_pool`
  - `kalkulatorische_depreciation_delta`: `(float) $this->kalkulatorische_depreciation_delta`
  - `kalkulatorische_interest_rate`: `(float) $this->kalkulatorische_interest_rate`
  - `invested_capital_base`: `(float) $this->invested_capital_base`
  - `standard_hourly_rate`: `(float) $this->standard_hourly_rate`
  - `mes_machine_center_id`: `$this->mes_machine_center_id`
  - `gl_account_prefix`: `$this->gl_account_prefix`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/industrial-accounting/cost-centers/{id}`

- **Route Name**: `industrial.cost-centers.destroy`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\CostCenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/cost-flows`

- **Route Name**: `industrial.cost-flows`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@sankey`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->sankey($this->stringQuery('run_id'), $this->intQuery('period_year'), $this->intQuery('period_month')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/driver-matrix`

- **Route Name**: `industrial.driver-matrix.show`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\DriverMatrixResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `source_cost_center_id`: `$this->source_cost_center_id`
  - `target_cost_center_id`: `$this->target_cost_center_id`
  - `driver_id`: `$this->driver_id`
  - `driver_quantity`: `(float) $this->driver_quantity`
  - `allocation_percentage`: `$this->allocation_percentage === null ? null : (float) $this->allocation_percentage`
  - `is_override`: `$this->is_override`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-accounting/driver-matrix`

- **Route Name**: `industrial.driver-matrix.save`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@saveMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveDriverMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `period_month`: `['required', 'integer', 'min:1', 'max:12']`
    - `cells`: `['required', 'array', 'min:1', 'max:2000']`
    - `cells.*.source_cost_center_id`: `['required', 'uuid', $center]`
    - `cells.*.target_cost_center_id`: `['required', 'uuid', $center]`
    - `cells.*.driver_id`: `['nullable', 'uuid', Rule::exists('cost_allocation_drivers', 'id')]`
    - `cells.*.driver_quantity`: `['nullable', 'numeric', 'min:0', 'max:1000000000000']`
    - `cells.*.allocation_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `cells.*.is_override`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\DriverMatrixResource`
  - `id`: `$this->id`
  - `period_year`: `(int) $this->period_year`
  - `period_month`: `(int) $this->period_month`
  - `source_cost_center_id`: `$this->source_cost_center_id`
  - `target_cost_center_id`: `$this->target_cost_center_id`
  - `driver_id`: `$this->driver_id`
  - `driver_quantity`: `(float) $this->driver_quantity`
  - `allocation_percentage`: `$this->allocation_percentage === null ? null : (float) $this->allocation_percentage`
  - `is_override`: `$this->is_override`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/driver-matrix/sync`

- **Route Name**: `industrial.driver-matrix.sync`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SyncDriversRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `period_month`: `['required', 'integer', 'min:1', 'max:12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->syncDrivers((int) $data['period_year'], (int) $data['period_month']), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/drivers`

- **Route Name**: `industrial.drivers.index`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `source_module`: `$this->source_module->value`
  - `driver_type`: `$this->driver_type->value`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/drivers`

- **Route Name**: `industrial.drivers.store`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveDriverRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('cost_allocation_drivers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `unit_of_measure`: `[$required, 'string', 'max:40']`
    - `source_module`: `['nullable', Rule::enum(DriverSource::class)]`
    - `driver_type`: `['nullable', Rule::enum(DriverType::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `source_module`: `$this->source_module->value`
  - `driver_type`: `$this->driver_type->value`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/industrial-accounting/drivers/{id}`

- **Route Name**: `industrial.drivers.update`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\DriverController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\SaveDriverRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:40', Rule::unique('cost_allocation_drivers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:160']`
    - `unit_of_measure`: `[$required, 'string', 'max:40']`
    - `source_module`: `['nullable', Rule::enum(DriverSource::class)]`
    - `driver_type`: `['nullable', Rule::enum(DriverType::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\DriverResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit_of_measure`: `$this->unit_of_measure`
  - `source_module`: `$this->source_module->value`
  - `driver_type`: `$this->driver_type->value`
  - `is_global`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/variances`

- **Route Name**: `industrial.variances`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\AllocationRunController@variances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->forRun($this->stringQuery('run_id'), $this->intQuery('period_year'), $this->intQuery('period_month')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/industrial-accounting/wip-valuations`

- **Route Name**: `industrial.wip.index`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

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

### `GET|HEAD /api/v1/industrial-accounting/wip-valuations/export`

- **Route Name**: `industrial.wip.export`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($year === null || $month === null || $standard === null || !in_array($format, WipInventoryValuationExportService::FORMATS, true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/industrial-accounting/wip-valuations/generate`

- **Route Name**: `industrial.wip.generate`
- **Action**: `Modules\IndustrialCostAccounting\Http\Controllers\WipValuationController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_costing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialCostAccounting\Http\Requests\GenerateWipValuationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `period_month`: `['required', 'integer', 'min:1', 'max:12']`
    - `accounting_standard`: `['required', Rule::enum(AccountingStandard::class)]`
    - `lines`: `['required', 'array', 'min:1', 'max:5000']`
    - `lines.*.item_type`: `['required', Rule::enum(WipItemType::class)]`
    - `lines.*.quantity`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `lines.*.completion_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.direct_cost_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `lines.*.fixed_overhead_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `lines.*.variable_overhead_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `lines.*.capacity_utilization`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `lines.*.admin_commercial_unit`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.product_label`: `['nullable', 'string', 'max:160']`
    - `lines.*.warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialCostAccounting\Http\Resources\WipValuationResource`
  - `id`: `$this->id`
  - `fiscal_year`: `(int) $this->fiscal_year`
  - `period_month`: `(int) $this->period_month`
  - `accounting_standard`: `$this->accounting_standard->value`
  - `warehouse_id`: `$this->warehouse_id`
  - `product_id`: `$this->product_id`
  - `product_label`: `$this->product_label`
  - `item_type`: `$this->item_type->value`
  - `quantity`: `(float) $this->quantity`
  - `completion_percentage`: `(float) $this->completion_percentage`
  - `direct_cost_component`: `(float) $this->direct_cost_component`
  - `indirect_industrial_overhead_component`: `(float) $this->indirect_industrial_overhead_component`
  - `excluded_sub_activity_cost`: `(float) $this->excluded_sub_activity_cost`
  - `excluded_admin_commercial_cost`: `(float) $this->excluded_admin_commercial_cost`
  - `unit_valuation`: `(float) $this->unit_valuation`
  - `total_valuation`: `(float) $this->total_valuation`
  - `exported_at`: `$this->exported_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

