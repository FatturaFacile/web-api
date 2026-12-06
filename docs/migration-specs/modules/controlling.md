# Modulo: CONTROLLING

Totale endpoint: **42**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/analytics/financial-kpis` | `api.v1.analytics.financial-kpis` | `Modules\Controlling\Http\Controllers\FinancialKpiController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/analytics/financial-kpis/snapshots` | `api.v1.analytics.financial-kpis.snapshots` | `Modules\Controlling\Http\Controllers\FinancialKpiController@snapshot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/margins/explore` | `api.v1.analytics.margins.explore` | `Modules\Controlling\Http\Controllers\MarginController@explore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/margins/export` | `api.v1.analytics.margins.export` | `Modules\Controlling\Http\Controllers\MarginController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/margins/matrix` | `api.v1.analytics.margins.matrix` | `Modules\Controlling\Http\Controllers\MarginController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/margins/pareto` | `api.v1.analytics.margins.pareto` | `Modules\Controlling\Http\Controllers\MarginController@pareto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/margins/summary` | `api.v1.analytics.margins.summary` | `Modules\Controlling\Http\Controllers\MarginController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/variance` | `api.v1.analytics.variance` | `Modules\Controlling\Http\Controllers\VarianceController@variance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/analytics/variance/waterfall` | `api.v1.analytics.variance.waterfall` | `Modules\Controlling\Http\Controllers\VarianceController@waterfall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/budgets` | `api.v1.budgets.index` | `Modules\Controlling\Http\Controllers\BudgetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets` | `api.v1.budgets.store` | `Modules\Controlling\Http\Controllers\BudgetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/seed-from-prior-year` | `api.v1.budgets.seed` | `Modules\Controlling\Http\Controllers\BudgetController@seed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/budgets/{id}` | `api.v1.budgets.show` | `Modules\Controlling\Http\Controllers\BudgetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `PUT` | `/api/v1/budgets/{id}` | `api.v1.budgets.update` | `Modules\Controlling\Http\Controllers\BudgetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `DELETE` | `/api/v1/budgets/{id}` | `api.v1.budgets.destroy` | `Modules\Controlling\Http\Controllers\BudgetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/{id}/approve` | `api.v1.budgets.approve` | `Modules\Controlling\Http\Controllers\BudgetController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/{id}/clone` | `api.v1.budgets.clone` | `Modules\Controlling\Http\Controllers\BudgetController@clone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/{id}/generate-rolling-forecast` | `api.v1.budgets.rolling-forecast` | `Modules\Controlling\Http\Controllers\BudgetController@rollingForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `PUT` | `/api/v1/budgets/{id}/lines/bulk` | `api.v1.budgets.lines.bulk` | `Modules\Controlling\Http\Controllers\BudgetController@bulkLines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/{id}/lock` | `api.v1.budgets.lock` | `Modules\Controlling\Http\Controllers\BudgetController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/budgets/{id}/submit` | `api.v1.budgets.submit` | `Modules\Controlling\Http\Controllers\BudgetController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/allocation-rules` | `api.v1.controlling.allocation-rules.index` | `Modules\Controlling\Http\Controllers\AllocationController@rules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/allocation-rules` | `api.v1.controlling.allocation-rules.store` | `Modules\Controlling\Http\Controllers\AllocationController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `PUT` | `/api/v1/controlling/allocation-rules/{id}` | `api.v1.controlling.allocation-rules.update` | `Modules\Controlling\Http\Controllers\AllocationController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `DELETE` | `/api/v1/controlling/allocation-rules/{id}` | `api.v1.controlling.allocation-rules.destroy` | `Modules\Controlling\Http\Controllers\AllocationController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/allocations` | `api.v1.controlling.allocations.index` | `Modules\Controlling\Http\Controllers\AllocationController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/allocations/execute` | `api.v1.controlling.allocations.execute` | `Modules\Controlling\Http\Controllers\AllocationController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/allocations/preview` | `api.v1.controlling.allocations.preview` | `Modules\Controlling\Http\Controllers\AllocationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/allocations/{runId}/reverse` | `api.v1.controlling.allocations.reverse` | `Modules\Controlling\Http\Controllers\AllocationController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/analytical-ledger` | `api.v1.controlling.ledger.index` | `Modules\Controlling\Http\Controllers\AnalyticalLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/analytical-ledger` | `api.v1.controlling.ledger.store` | `Modules\Controlling\Http\Controllers\AnalyticalLedgerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/cost-centers` | `api.v1.controlling.cost-centers.index` | `Modules\Controlling\Http\Controllers\CostCenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/cost-centers` | `api.v1.controlling.cost-centers.store` | `Modules\Controlling\Http\Controllers\CostCenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/cost-centers/{id}` | `api.v1.controlling.cost-centers.show` | `Modules\Controlling\Http\Controllers\CostCenterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `PUT` | `/api/v1/controlling/cost-centers/{id}` | `api.v1.controlling.cost-centers.update` | `Modules\Controlling\Http\Controllers\CostCenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `DELETE` | `/api/v1/controlling/cost-centers/{id}` | `api.v1.controlling.cost-centers.destroy` | `Modules\Controlling\Http\Controllers\CostCenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/jobs` | `api.v1.controlling.jobs.index` | `Modules\Controlling\Http\Controllers\JobController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `POST` | `/api/v1/controlling/jobs` | `api.v1.controlling.jobs.store` | `Modules\Controlling\Http\Controllers\JobController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/jobs/{id}` | `api.v1.controlling.jobs.show` | `Modules\Controlling\Http\Controllers\JobController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `PUT` | `/api/v1/controlling/jobs/{id}` | `api.v1.controlling.jobs.update` | `Modules\Controlling\Http\Controllers\JobController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `DELETE` | `/api/v1/controlling/jobs/{id}` | `api.v1.controlling.jobs.destroy` | `Modules\Controlling\Http\Controllers\JobController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |
| `GET|HEAD` | `/api/v1/controlling/jobs/{id}/pnl` | `api.v1.controlling.jobs.pnl` | `Modules\Controlling\Http\Controllers\JobController@pnl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/analytics/financial-kpis`

- **Route Name**: `api.v1.analytics.financial-kpis`
- **Action**: `Modules\Controlling\Http\Controllers\FinancialKpiController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of`: `['nullable', 'date']`
  - `months`: `['nullable', 'integer', 'between:1,36']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->kpis->kpis($this->tenantId(), $filters['as_of'] ?? null, (int) ($filters['months'] ?? 12))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FinancialSnapshot::class`
- **Service / Action Calls**: `$this->kpis->kpis()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytics/financial-kpis/snapshots`

- **Route Name**: `api.v1.analytics.financial-kpis.snapshots`
- **Action**: `Modules\Controlling\Http\Controllers\FinancialKpiController@snapshot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\SnapshotRequest`
  - **Regole**:
    - `snapshot_date`: `['required', 'date']`
    - `mode`: `['nullable', Rule::in(['compute', 'manual'])]`
    - `accounts_receivable_balance`: `['required_if:mode,manual', 'numeric']`
    - `overdue_receivables_balance`: `['nullable', 'numeric']`
    - `accounts_payable_balance`: `['required_if:mode,manual', 'numeric']`
    - `inventory_valuation_balance`: `['required_if:mode,manual', 'numeric']`
    - `cash_and_bank_balance`: `['nullable', 'numeric']`
    - `credit_sales_period`: `['nullable', 'numeric']`
    - `credit_purchases_period`: `['nullable', 'numeric']`
    - `cogs_period`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $snapshot->only(['id', 'snapshot_date', 'fiscal_year', 'fiscal_month', 'accounts_receivable_balance', 'accounts_payable_balance', 'inventory_valuation_balance', 'net_working_capital'])], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FinancialSnapshot::class`
- **Service / Action Calls**: `$this->kpis->store()`, `$this->kpis->buildSnapshot()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/margins/explore`

- **Route Name**: `api.v1.analytics.margins.explore`
- **Action**: `Modules\Controlling\Http\Controllers\MarginController@explore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\MarginQueryRequest`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `margin_tier`: `['nullable', Rule::in(MultidimensionalMarginService::Tiers)]`
    - `compare_mode`: `['nullable', Rule::in(MultidimensionalMarginService::CompareModes)]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:16']`
    - `province_code`: `['nullable', 'string', 'max:16']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `production_department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `job_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `row_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `col_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `measure`: `['nullable', Rule::in(['net_revenue', 'gross_margin', 'commercial_margin', 'full_industrial_margin', 'margin_percent'])]`
    - `drill_path`: `['nullable', 'array', 'max:8']`
    - `drill_path.*.dimension`: `['required', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `drill_path.*.value`: `['required', 'string', 'max:64']`
    - `sort`: `['nullable', 'string', 'max:40']`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,500']`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->domain(fn(): array => $this->margins->explore($this->tenantId(), $request->validated())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesMarginFact::class`
- **Service / Action Calls**: `$this->margins->explore()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/margins/export`

- **Route Name**: `api.v1.analytics.margins.export`
- **Action**: `Modules\Controlling\Http\Controllers\MarginController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\MarginQueryRequest`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `margin_tier`: `['nullable', Rule::in(MultidimensionalMarginService::Tiers)]`
    - `compare_mode`: `['nullable', Rule::in(MultidimensionalMarginService::CompareModes)]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:16']`
    - `province_code`: `['nullable', 'string', 'max:16']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `production_department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `job_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `row_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `col_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `measure`: `['nullable', Rule::in(['net_revenue', 'gross_margin', 'commercial_margin', 'full_industrial_margin', 'margin_percent'])]`
    - `drill_path`: `['nullable', 'array', 'max:8']`
    - `drill_path.*.dimension`: `['required', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `drill_path.*.value`: `['required', 'string', 'max:64']`
    - `sort`: `['nullable', 'string', 'max:40']`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,500']`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesMarginFact::class`
- **Service / Action Calls**: `$this->margins->exportRows()`, `$this->exporter->xlsx()`, `$this->exporter->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/margins/matrix`

- **Route Name**: `api.v1.analytics.margins.matrix`
- **Action**: `Modules\Controlling\Http\Controllers\MarginController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\MarginQueryRequest`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `margin_tier`: `['nullable', Rule::in(MultidimensionalMarginService::Tiers)]`
    - `compare_mode`: `['nullable', Rule::in(MultidimensionalMarginService::CompareModes)]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:16']`
    - `province_code`: `['nullable', 'string', 'max:16']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `production_department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `job_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `row_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `col_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `measure`: `['nullable', Rule::in(['net_revenue', 'gross_margin', 'commercial_margin', 'full_industrial_margin', 'margin_percent'])]`
    - `drill_path`: `['nullable', 'array', 'max:8']`
    - `drill_path.*.dimension`: `['required', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `drill_path.*.value`: `['required', 'string', 'max:64']`
    - `sort`: `['nullable', 'string', 'max:40']`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,500']`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->domain(fn(): array => $this->margins->matrix($this->tenantId(), $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesMarginFact::class`
- **Service / Action Calls**: `$this->margins->matrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/margins/pareto`

- **Route Name**: `api.v1.analytics.margins.pareto`
- **Action**: `Modules\Controlling\Http\Controllers\MarginController@pareto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\MarginQueryRequest`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `margin_tier`: `['nullable', Rule::in(MultidimensionalMarginService::Tiers)]`
    - `compare_mode`: `['nullable', Rule::in(MultidimensionalMarginService::CompareModes)]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:16']`
    - `province_code`: `['nullable', 'string', 'max:16']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `production_department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `job_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `row_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `col_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `measure`: `['nullable', Rule::in(['net_revenue', 'gross_margin', 'commercial_margin', 'full_industrial_margin', 'margin_percent'])]`
    - `drill_path`: `['nullable', 'array', 'max:8']`
    - `drill_path.*.dimension`: `['required', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `drill_path.*.value`: `['required', 'string', 'max:64']`
    - `sort`: `['nullable', 'string', 'max:40']`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,500']`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->domain(fn(): array => $this->margins->pareto($this->tenantId(), $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesMarginFact::class`
- **Service / Action Calls**: `$this->margins->pareto()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/margins/summary`

- **Route Name**: `api.v1.analytics.margins.summary`
- **Action**: `Modules\Controlling\Http\Controllers\MarginController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\MarginQueryRequest`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `margin_tier`: `['nullable', Rule::in(MultidimensionalMarginService::Tiers)]`
    - `compare_mode`: `['nullable', Rule::in(MultidimensionalMarginService::CompareModes)]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `region_code`: `['nullable', 'string', 'max:16']`
    - `province_code`: `['nullable', 'string', 'max:16']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `production_department_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `job_id`: `['nullable', 'uuid']`
    - `group_by`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `row_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `col_dimension`: `['nullable', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `measure`: `['nullable', Rule::in(['net_revenue', 'gross_margin', 'commercial_margin', 'full_industrial_margin', 'margin_percent'])]`
    - `drill_path`: `['nullable', 'array', 'max:8']`
    - `drill_path.*.dimension`: `['required', Rule::in(MultidimensionalMarginService::Dimensions)]`
    - `drill_path.*.value`: `['required', 'string', 'max:64']`
    - `sort`: `['nullable', 'string', 'max:40']`
    - `direction`: `['nullable', Rule::in(['asc', 'desc'])]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'between:1,500']`
    - `format`: `['nullable', Rule::in(['csv', 'xlsx'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->domain(fn(): array => $this->margins->summary($this->tenantId(), $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SalesMarginFact::class`
- **Service / Action Calls**: `$this->margins->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/variance`

- **Route Name**: `api.v1.analytics.variance`
- **Action**: `Modules\Controlling\Http\Controllers\VarianceController@variance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\VarianceQueryRequest`
  - **Regole**:
    - `budget_id`: `['nullable', 'uuid', Rule::exists('controlling_budget_plans', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `forecast_id`: `['nullable', 'uuid', Rule::exists('controlling_budget_plans', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `group_by`: `['nullable', Rule::in(['nature', 'cost_center', 'job', 'product_family', 'customer', 'agent', 'department', 'geography'])]`
    - `period_mode`: `['nullable', Rule::in(['monthly', 'ytd', 'full_year_eac'])]`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `fiscal_year`: `['nullable', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->domain(fn(): array => $this->budgets->variance($this->tenantId(), $request->validated())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetPlan::class`
- **Service / Action Calls**: `$this->budgets->variance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytics/variance/waterfall`

- **Route Name**: `api.v1.analytics.variance.waterfall`
- **Action**: `Modules\Controlling\Http\Controllers\VarianceController@waterfall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\VarianceQueryRequest`
  - **Regole**:
    - `budget_id`: `['nullable', 'uuid', Rule::exists('controlling_budget_plans', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `forecast_id`: `['nullable', 'uuid', Rule::exists('controlling_budget_plans', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `group_by`: `['nullable', Rule::in(['nature', 'cost_center', 'job', 'product_family', 'customer', 'agent', 'department', 'geography'])]`
    - `period_mode`: `['nullable', Rule::in(['monthly', 'ytd', 'full_year_eac'])]`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `fiscal_year`: `['nullable', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->domain(fn(): array => $this->budgets->waterfall($this->tenantId(), $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetPlan::class`
- **Service / Action Calls**: `$this->budgets->waterfall()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgets`

- **Route Name**: `api.v1.budgets.index`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year`: `['nullable', 'integer']`
  - `plan_type`: `['nullable', Rule::in(BudgetPlan::Types)]`
  - `status`: `['nullable', Rule::in(BudgetPlan::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BudgetPlan::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgets`

- **Route Name**: `api.v1.budgets.store`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\BudgetPlanRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('controlling_budget_plans', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `plan_type`: `['nullable', Rule::in(BudgetPlan::Types)]`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `cutoff_month`: `['nullable', 'integer', 'between:1,12']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetPlan::class`
- **Service / Action Calls**: `$this->budgets->createPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgets/seed-from-prior-year`

- **Route Name**: `api.v1.budgets.seed`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@seed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\BudgetSeedRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('controlling_budget_plans', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:160']`
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `uplift_percent`: `['nullable', 'numeric', 'between:-100,1000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetPlan::class`
- **Service / Action Calls**: `$this->budgets->seedFromPriorYear()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/budgets/{id}`

- **Route Name**: `api.v1.budgets.show`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $plan`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/budgets/{id}`

- **Route Name**: `api.v1.budgets.update`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\BudgetPlanRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('controlling_budget_plans', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `plan_type`: `['nullable', Rule::in(BudgetPlan::Types)]`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `cutoff_month`: `['nullable', 'integer', 'between:1,12']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $plan`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($plan->status !== 'draft')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/budgets/{id}`

- **Route Name**: `api.v1.budgets.destroy`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $plan`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (in_array($plan->status, ['approved', 'locked'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/budgets/{id}/approve`

- **Route Name**: `api.v1.budgets.approve`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $plan`
- **Service / Action Calls**: `$this->budgets->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgets/{id}/clone`

- **Route Name**: `api.v1.budgets.clone`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@clone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\BudgetCloneRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('controlling_budget_plans', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:160']`
    - `uplift_percent`: `['nullable', 'numeric', 'between:-100,1000']`
    - `plan_type`: `['nullable', Rule::in(BudgetPlan::Types)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetPlan::class`
- **Service / Action Calls**: `$this->budgets->clonePlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/budgets/{id}/generate-rolling-forecast`

- **Route Name**: `api.v1.budgets.rolling-forecast`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@rollingForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\RollingForecastRequest`
  - **Regole**:
    - `cutoff_month`: `['required', 'integer', 'between:1,12']`
    - `method`: `['nullable', Rule::in(['run_rate', 'budget'])]`
    - `code`: `['nullable', 'string', 'max:40', Rule::unique('controlling_budget_plans', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `overrides`: `['nullable', 'array']`
    - `overrides.*`: `['array']`
    - `overrides.*.*`: `['numeric']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BudgetPlan::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->generateRollingForecast()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/budgets/{id}/lines/bulk`

- **Route Name**: `api.v1.budgets.lines.bulk`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@bulkLines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\BulkLinesRequest`
  - **Regole**:
    - `__raw__`: `$tenant = $this->tenantId();
$months = [];
foreach (BudgetLine::monthColumns() as $column) {
    $months['lines.*.' . $column] = ['nullable', 'numeric', 'between:-99999999999999,99999999999999'];
}
return $months + ['lines' => ['required', 'array', 'min:1', 'max:500'], 'lines.*.id' => ['nullable', 'uuid'], 'lines.*.nature_type' => ['required_without:lines.*.id', Rule::in(AnalyticalLedgerEntry::Natures)], 'lines.*.annual_total' => ['nullable', 'numeric', 'between:-99999999999999,99999999999999'], 'lines.*.distribution_driver' => ['nullable', Rule::in(BudgetLine::Drivers)], 'lines.*.weights' => ['nullable', 'array', 'size:12'], 'lines.*.weights.*' => ['numeric', 'min:0'], 'lines.*.account_code' => ['nullable', 'string', 'max:40'], 'lines.*.cost_center_id' => ['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')], 'lines.*.job_id' => ['nullable', 'uuid', Rule::exists('analytical_jobs', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')], 'lines.*.product_family_id' => ['nullable', 'uuid'], 'lines.*.customer_id' => ['nullable', 'uuid'], 'lines.*.sales_agent_id' => ['nullable', 'uuid'], 'lines.*.production_department_id' => ['nullable', 'uuid'], 'lines.*.country_code' => ['nullable', 'string', 'size:2'], 'lines.*.region_code' => ['nullable', 'string', 'max:16'], 'lines.*.target_quantity' => ['nullable', 'numeric', 'min:0'], 'lines.*.target_margin_percent' => ['nullable', 'numeric']];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $plan`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->budgets->bulkUpsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgets/{id}/lock`

- **Route Name**: `api.v1.budgets.lock`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $plan`
- **Service / Action Calls**: `$this->budgets->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/budgets/{id}/submit`

- **Route Name**: `api.v1.budgets.submit`
- **Action**: `Modules\Controlling\Http\Controllers\BudgetController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\BudgetPlanResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `plan_type`: `$this->resource->plan_type`
  - `version_number`: `$this->resource->version_number`
  - `parent_plan_id`: `$this->resource->parent_plan_id`
  - `cutoff_month`: `$this->resource->cutoff_month`
  - `status`: `$this->resource->status`
  - `currency_code`: `$this->resource->currency_code`
  - `approved_by`: `$this->resource->approved_by`
  - `approved_at`: `$this->resource->approved_at`
  - `notes`: `$this->resource->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->resource->lines->map(static fn(BudgetLine $line): array => $line->only(['id', 'plan_id', 'account_code', 'nature_type', 'cost_center_id', 'job_id', 'product_family_id', 'customer_id', 'country_code', 'region_code', 'sales_agent_id', 'production_department_id', ...BudgetLine::monthColumns(), 'annual_total', 'target_quantity', 'target_amount', 'target_margin_percent', 'distribution_driver']))->all())`
  - `lines_count`: `$this->whenCounted('lines')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $plan`
- **Service / Action Calls**: `$this->budgets->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/allocation-rules`

- **Route Name**: `api.v1.controlling.allocation-rules.index`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@rules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRuleResource`
  - `id`: `$this->resource->id`
  - `name`: `$this->resource->name`
  - `source_cost_center_id`: `$this->resource->source_cost_center_id`
  - `driver_type`: `$this->resource->driver_type`
  - `step_order`: `$this->resource->step_order`
  - `recipients`: `$this->resource->recipients`
  - `is_active`: `$this->resource->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CostAllocationRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/allocation-rules`

- **Route Name**: `api.v1.controlling.allocation-rules.store`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\AllocationRuleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `source_cost_center_id`: `['required', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `driver_type`: `['required', Rule::in(CostAllocationRule::Drivers)]`
    - `step_order`: `['nullable', 'integer', 'min:1', 'max:99']`
    - `recipients`: `['required', 'array', 'min:1']`
    - `recipients.*.type`: `['required', Rule::in(['cost_center', 'job'])]`
    - `recipients.*.id`: `['required', 'uuid']`
    - `recipients.*.weight`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRuleResource`
  - `id`: `$this->resource->id`
  - `name`: `$this->resource->name`
  - `source_cost_center_id`: `$this->resource->source_cost_center_id`
  - `driver_type`: `$this->resource->driver_type`
  - `step_order`: `$this->resource->step_order`
  - `recipients`: `$this->resource->recipients`
  - `is_active`: `$this->resource->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CostAllocationRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/controlling/allocation-rules/{id}`

- **Route Name**: `api.v1.controlling.allocation-rules.update`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\AllocationRuleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `source_cost_center_id`: `['required', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `driver_type`: `['required', Rule::in(CostAllocationRule::Drivers)]`
    - `step_order`: `['nullable', 'integer', 'min:1', 'max:99']`
    - `recipients`: `['required', 'array', 'min:1']`
    - `recipients.*.type`: `['required', Rule::in(['cost_center', 'job'])]`
    - `recipients.*.id`: `['required', 'uuid']`
    - `recipients.*.weight`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRuleResource`
  - `id`: `$this->resource->id`
  - `name`: `$this->resource->name`
  - `source_cost_center_id`: `$this->resource->source_cost_center_id`
  - `driver_type`: `$this->resource->driver_type`
  - `step_order`: `$this->resource->step_order`
  - `recipients`: `$this->resource->recipients`
  - `is_active`: `$this->resource->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/controlling/allocation-rules/{id}`

- **Route Name**: `api.v1.controlling.allocation-rules.destroy`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/allocations`

- **Route Name**: `api.v1.controlling.allocations.index`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRunResource`
  - `id`: `$this->resource->id`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `fiscal_month`: `$this->resource->fiscal_month`
  - `status`: `$this->resource->status`
  - `total_allocated_amount`: `$this->resource->total_allocated_amount`
  - `executed_by`: `$this->resource->executed_by`
  - `executed_at`: `$this->resource->executed_at`
  - `reversed_at`: `$this->resource->reversed_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CostAllocationRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/allocations/execute`

- **Route Name**: `api.v1.controlling.allocations.execute`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\AllocationPeriodRequest`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `fiscal_month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRunResource`
  - `id`: `$this->resource->id`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `fiscal_month`: `$this->resource->fiscal_month`
  - `status`: `$this->resource->status`
  - `total_allocated_amount`: `$this->resource->total_allocated_amount`
  - `executed_by`: `$this->resource->executed_by`
  - `executed_at`: `$this->resource->executed_at`
  - `reversed_at`: `$this->resource->reversed_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'runAllocations', CostAllocationRun::class`
- **Service / Action Calls**: `$this->engine->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/controlling/allocations/preview`

- **Route Name**: `api.v1.controlling.allocations.preview`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\AllocationPeriodRequest`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `fiscal_month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->engine->preview($this->tenantId(), (int) $data['fiscal_year'], (int) $data['fiscal_month'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CostAllocationRule::class`
- **Service / Action Calls**: `$this->engine->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/allocations/{runId}/reverse`

- **Route Name**: `api.v1.controlling.allocations.reverse`
- **Action**: `Modules\Controlling\Http\Controllers\AllocationController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `runId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\AllocationRunResource`
  - `id`: `$this->resource->id`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `fiscal_month`: `$this->resource->fiscal_month`
  - `status`: `$this->resource->status`
  - `total_allocated_amount`: `$this->resource->total_allocated_amount`
  - `executed_by`: `$this->resource->executed_by`
  - `executed_at`: `$this->resource->executed_at`
  - `reversed_at`: `$this->resource->reversed_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'runAllocations', CostAllocationRun::class`
- **Service / Action Calls**: `$this->engine->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/analytical-ledger`

- **Route Name**: `api.v1.controlling.ledger.index`
- **Action**: `Modules\Controlling\Http\Controllers\AnalyticalLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date_from`: `['nullable', 'date']`
  - `date_to`: `['nullable', 'date']`
  - `fiscal_year`: `['nullable', 'integer']`
  - `fiscal_month`: `['nullable', 'integer', 'between:1,12']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `job_id`: `['nullable', 'uuid']`
  - `nature_type`: `['nullable', Rule::in(AnalyticalLedgerEntry::Natures)]`
  - `source_type`: `['nullable', Rule::in(AnalyticalLedgerEntry::SourceTypes)]`
  - `allocation_run_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\LedgerEntryResource`
  - `id`: `$this->resource->id`
  - `posting_date`: `$this->resource->posting_date`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `fiscal_month`: `$this->resource->fiscal_month`
  - `source_type`: `$this->resource->source_type`
  - `source_id`: `$this->resource->source_id`
  - `account_code`: `$this->resource->account_code`
  - `nature_type`: `$this->resource->nature_type`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `job_id`: `$this->resource->job_id`
  - `product_id`: `$this->resource->product_id`
  - `product_family_id`: `$this->resource->product_family_id`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_agent_id`: `$this->resource->sales_agent_id`
  - `amount`: `$this->resource->amount`
  - `quantity`: `$this->resource->quantity`
  - `description`: `$this->resource->description`
  - `is_allocated`: `$this->resource->is_allocated`
  - `allocation_run_id`: `$this->resource->allocation_run_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalLedgerEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/analytical-ledger`

- **Route Name**: `api.v1.controlling.ledger.store`
- **Action**: `Modules\Controlling\Http\Controllers\AnalyticalLedgerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\LedgerEntryRequest`
  - **Regole**:
    - `posting_date`: `['required', 'date']`
    - `account_code`: `['nullable', 'string', 'max:40']`
    - `nature_type`: `['required', Rule::in(AnalyticalLedgerEntry::Natures)]`
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `job_id`: `['nullable', 'uuid', Rule::exists('analytical_jobs', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `product_id`: `['nullable', 'uuid']`
    - `product_family_id`: `['nullable', 'uuid']`
    - `customer_id`: `['nullable', 'uuid']`
    - `sales_agent_id`: `['nullable', 'uuid']`
    - `amount`: `['required', 'numeric', 'between:-99999999999999,99999999999999']`
    - `quantity`: `['nullable', 'numeric']`
    - `description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\LedgerEntryResource`
  - `id`: `$this->resource->id`
  - `posting_date`: `$this->resource->posting_date`
  - `fiscal_year`: `$this->resource->fiscal_year`
  - `fiscal_month`: `$this->resource->fiscal_month`
  - `source_type`: `$this->resource->source_type`
  - `source_id`: `$this->resource->source_id`
  - `account_code`: `$this->resource->account_code`
  - `nature_type`: `$this->resource->nature_type`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `job_id`: `$this->resource->job_id`
  - `product_id`: `$this->resource->product_id`
  - `product_family_id`: `$this->resource->product_family_id`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_agent_id`: `$this->resource->sales_agent_id`
  - `amount`: `$this->resource->amount`
  - `quantity`: `$this->resource->quantity`
  - `description`: `$this->resource->description`
  - `is_allocated`: `$this->resource->is_allocated`
  - `allocation_run_id`: `$this->resource->allocation_run_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AnalyticalLedgerEntry::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/cost-centers`

- **Route Name**: `api.v1.controlling.cost-centers.index`
- **Action**: `Modules\Controlling\Http\Controllers\CostCenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `view`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
  - `from_month`: `['nullable', 'integer', 'between:1,12']`
  - `to_month`: `['nullable', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\CostCenterResource`
  - `id`: `$this->resource->id`
  - `parent_id`: `$this->resource->parent_id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `center_type`: `$this->resource->center_type`
  - `responsible_user_id`: `$this->resource->responsible_user_id`
  - `is_active`: `$this->resource->is_active`
  - `valid_from`: `$this->resource->valid_from`
  - `valid_to`: `$this->resource->valid_to`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalCostCenter::class`
- **Service / Action Calls**: `$this->reports->tree()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('view') === 'tree')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/cost-centers`

- **Route Name**: `api.v1.controlling.cost-centers.store`
- **Action**: `Modules\Controlling\Http\Controllers\CostCenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\CostCenterRequest`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at'), Rule::notIn([$id])]`
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_cost_centers', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `center_type`: `['required', Rule::in(AnalyticalCostCenter::Types)]`
    - `responsible_user_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\CostCenterResource`
  - `id`: `$this->resource->id`
  - `parent_id`: `$this->resource->parent_id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `center_type`: `$this->resource->center_type`
  - `responsible_user_id`: `$this->resource->responsible_user_id`
  - `is_active`: `$this->resource->is_active`
  - `valid_from`: `$this->resource->valid_from`
  - `valid_to`: `$this->resource->valid_to`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AnalyticalCostCenter::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/cost-centers/{id}`

- **Route Name**: `api.v1.controlling.cost-centers.show`
- **Action**: `Modules\Controlling\Http\Controllers\CostCenterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\CostCenterResource`
  - `id`: `$this->resource->id`
  - `parent_id`: `$this->resource->parent_id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `center_type`: `$this->resource->center_type`
  - `responsible_user_id`: `$this->resource->responsible_user_id`
  - `is_active`: `$this->resource->is_active`
  - `valid_from`: `$this->resource->valid_from`
  - `valid_to`: `$this->resource->valid_to`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $center`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/controlling/cost-centers/{id}`

- **Route Name**: `api.v1.controlling.cost-centers.update`
- **Action**: `Modules\Controlling\Http\Controllers\CostCenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\CostCenterRequest`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at'), Rule::notIn([$id])]`
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_cost_centers', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `center_type`: `['required', Rule::in(AnalyticalCostCenter::Types)]`
    - `responsible_user_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\CostCenterResource`
  - `id`: `$this->resource->id`
  - `parent_id`: `$this->resource->parent_id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `center_type`: `$this->resource->center_type`
  - `responsible_user_id`: `$this->resource->responsible_user_id`
  - `is_active`: `$this->resource->is_active`
  - `valid_from`: `$this->resource->valid_from`
  - `valid_to`: `$this->resource->valid_to`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $center`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/controlling/cost-centers/{id}`

- **Route Name**: `api.v1.controlling.cost-centers.destroy`
- **Action**: `Modules\Controlling\Http\Controllers\CostCenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $center`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($center->children()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/jobs`

- **Route Name**: `api.v1.controlling.jobs.index`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(AnalyticalJob::Statuses)]`
  - `cost_center_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\JobResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_order_id`: `$this->resource->sales_order_id`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `status`: `$this->resource->status`
  - `start_date`: `$this->resource->start_date`
  - `end_date`: `$this->resource->end_date`
  - `contract_value`: `$this->resource->contract_value`
  - `estimated_cost_budget`: `$this->resource->estimated_cost_budget`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalJob::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/controlling/jobs`

- **Route Name**: `api.v1.controlling.jobs.store`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\JobRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_jobs', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `customer_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `sales_order_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `status`: `['required', Rule::in(AnalyticalJob::Statuses)]`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `contract_value`: `['nullable', 'numeric', 'min:0']`
    - `estimated_cost_budget`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\JobResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_order_id`: `$this->resource->sales_order_id`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `status`: `$this->resource->status`
  - `start_date`: `$this->resource->start_date`
  - `end_date`: `$this->resource->end_date`
  - `contract_value`: `$this->resource->contract_value`
  - `estimated_cost_budget`: `$this->resource->estimated_cost_budget`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AnalyticalJob::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/jobs/{id}`

- **Route Name**: `api.v1.controlling.jobs.show`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Controlling\Http\Resources\JobResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_order_id`: `$this->resource->sales_order_id`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `status`: `$this->resource->status`
  - `start_date`: `$this->resource->start_date`
  - `end_date`: `$this->resource->end_date`
  - `contract_value`: `$this->resource->contract_value`
  - `estimated_cost_budget`: `$this->resource->estimated_cost_budget`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $job`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/controlling/jobs/{id}`

- **Route Name**: `api.v1.controlling.jobs.update`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Controlling\Http\Requests\JobRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_jobs', 'code')->where('tenant_id', $tenant)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `customer_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `sales_order_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('analytical_cost_centers', 'id')->where('tenant_id', $tenant)->whereNull('deleted_at')]`
    - `status`: `['required', Rule::in(AnalyticalJob::Statuses)]`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `contract_value`: `['nullable', 'numeric', 'min:0']`
    - `estimated_cost_budget`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Controlling\Http\Resources\JobResource`
  - `id`: `$this->resource->id`
  - `code`: `$this->resource->code`
  - `name`: `$this->resource->name`
  - `customer_id`: `$this->resource->customer_id`
  - `sales_order_id`: `$this->resource->sales_order_id`
  - `cost_center_id`: `$this->resource->cost_center_id`
  - `status`: `$this->resource->status`
  - `start_date`: `$this->resource->start_date`
  - `end_date`: `$this->resource->end_date`
  - `contract_value`: `$this->resource->contract_value`
  - `estimated_cost_budget`: `$this->resource->estimated_cost_budget`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $job`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/controlling/jobs/{id}`

- **Route Name**: `api.v1.controlling.jobs.destroy`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $job`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/controlling/jobs/{id}/pnl`

- **Route Name**: `api.v1.controlling.jobs.pnl`
- **Action**: `Modules\Controlling\Http\Controllers\JobController@pnl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:controlling`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->reports->jobPnl($job)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $job`
- **Service / Action Calls**: `$this->reports->jobPnl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

