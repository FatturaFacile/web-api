# Modulo: STRATEGIC FINANCIAL PLANNING

Totale endpoint: **21**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/financial-plans` | `sfp.plans.index` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `POST` | `/api/v1/financial-plans` | `sfp.plans.store` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/meta` | `sfp.meta` | `Modules\StrategicFinancialPlanning\Http\Controllers\MetaController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}` | `sfp.plans.show` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}` | `sfp.plans.update` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `DELETE` | `/api/v1/financial-plans/{id}` | `sfp.plans.destroy` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/capex` | `sfp.plans.capex` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@capex` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}/compare` | `sfp.compare` | `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/covenants` | `sfp.plans.covenants` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@covenants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/debts` | `sfp.plans.debts` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@debts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/headcount` | `sfp.plans.headcount` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@headcount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/opening` | `sfp.plans.opening` | `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@opening` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}/scenarios` | `sfp.scenarios.index` | `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `POST` | `/api/v1/financial-plans/{id}/scenarios` | `sfp.scenarios.store` | `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `PUT` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}` | `sfp.scenarios.update` | `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `DELETE` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}` | `sfp.scenarios.destroy` | `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/excel` | `sfp.export.excel` | `Modules\StrategicFinancialPlanning\Http\Controllers\ExportController@excel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/pdf` | `sfp.export.pdf` | `Modules\StrategicFinancialPlanning\Http\Controllers\ExportController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `POST` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}/monte-carlo` | `sfp.monte-carlo` | `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@monteCarlo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning,read` |
| `GET|HEAD` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}/results` | `sfp.results` | `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@results` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning` |
| `POST` | `/api/v1/financial-plans/{id}/scenarios/{scenarioId}/simulate` | `sfp.simulate` | `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning,read` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/financial-plans`

- **Route Name**: `sfp.plans.index`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/financial-plans`

- **Route Name**: `sfp.plans.store`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\StorePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `currency`: `['nullable', Rule::in(['EUR', 'CHF'])]`
    - `fx_chf_eur`: `['nullable', 'numeric', 'min:0.01', 'max:10']`
    - `horizon_months`: `['nullable', 'integer', 'min:12', 'max:60']`
    - `start_month`: `['nullable', 'date']`
    - `opening_source`: `['required', Rule::in(OpeningSource::values())]`
    - `opening_as_of`: `['nullable', 'date']`
    - `opening`: `['required_if:opening_source,manual', 'array']`
    - `opening.*`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/meta`

- **Route Name**: `sfp.meta`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\MetaController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['drivers' => DriverCatalog::definitions(), 'jurisdictions' => Jurisdiction::values(), 'amortization_types' => AmortizationType::values(), 'benchmarks' => RateBenchmark::values(), 'covenant_codes' => CovenantCode::values(), 'default_covenants' => CovenantEvaluator::defaultThresholds(), 'sensitivity_shocks' => DriverCatalog::sensitivityShocks(), 'horizon_months' => ['min' => 12, 'max' => 60, 'default' => 36], 'monte_carlo' => ['min_iterations' => MonteCarloSimulator::MIN_ITERATIONS, 'max_iterations' => MonteCarloSimulator::MAX_ITERATIONS, 'default_iterations' => 250]], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/{id}`

- **Route Name**: `sfp.plans.show`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}`

- **Route Name**: `sfp.plans.update`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\UpdatePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `currency`: `['sometimes', Rule::in(['EUR', 'CHF'])]`
    - `fx_chf_eur`: `['nullable', 'numeric', 'min:0.01', 'max:10']`
    - `horizon_months`: `['sometimes', 'integer', 'min:12', 'max:60']`
    - `start_month`: `['sometimes', 'date']`
    - `status`: `['sometimes', Rule::in(PlanStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/financial-plans/{id}`

- **Route Name**: `sfp.plans.destroy`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('plan_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/capex`

- **Route Name**: `sfp.plans.capex`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@capex`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\ReplaceCapexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `items`: `['present', 'array', 'max:200']`
    - `items.*.category`: `['required', 'string', 'max:120']`
    - `items.*.amount`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `items.*.month`: `['required', 'integer', 'min:1', 'max:60']`
    - `items.*.useful_life_months`: `['required', 'integer', 'min:1', 'max:600']`
    - `items.*.depreciation_start_month`: `['nullable', 'integer', 'min:1', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/{id}/compare`

- **Route Name**: `sfp.compare`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\CompareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scenario_ids`: `['sometimes', 'array', 'max:20']`
    - `scenario_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->compare($id, $request->validated('scenario_ids')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/covenants`

- **Route Name**: `sfp.plans.covenants`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@covenants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\ReplaceCovenantsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `thresholds`: `['present', 'array', 'max:20']`
    - `thresholds.*.code`: `['required', Rule::in(CovenantCode::values()), 'distinct']`
    - `thresholds.*.comparator`: `['required', Rule::in(['min', 'max'])]`
    - `thresholds.*.threshold`: `['required', 'numeric', 'min:-1000000000', 'max:1000000000']`
    - `thresholds.*.warning_margin`: `['nullable', 'numeric', 'min:0', 'max:1000000000']`
    - `thresholds.*.is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/debts`

- **Route Name**: `sfp.plans.debts`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@debts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\ReplaceDebtsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `facilities`: `['present', 'array', 'max:100']`
    - `facilities.*.name`: `['required', 'string', 'max:160']`
    - `facilities.*.principal`: `['required', 'numeric', 'min:0', 'max:1000000000']`
    - `facilities.*.start_month`: `['required', 'integer', 'min:1', 'max:60']`
    - `facilities.*.duration_months`: `['required', 'integer', 'min:1', 'max:600']`
    - `facilities.*.amortization`: `['required', Rule::in(AmortizationType::values())]`
    - `facilities.*.benchmark`: `['required', Rule::in(RateBenchmark::values())]`
    - `facilities.*.fixed_rate_pct`: `['nullable', 'numeric', 'min:0', 'max:30']`
    - `facilities.*.spread_bps`: `['nullable', 'numeric', 'min:0', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/headcount`

- **Route Name**: `sfp.plans.headcount`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanItemController@headcount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\ReplaceHeadcountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['present', 'array', 'max:200']`
    - `lines.*.role`: `['required', 'string', 'max:120']`
    - `lines.*.headcount`: `['required', 'numeric', 'min:-1000', 'max:1000', 'not_in:0']`
    - `lines.*.gross_annual_salary`: `['required', 'numeric', 'min:0', 'max:10000000']`
    - `lines.*.start_month`: `['required', 'integer', 'min:1', 'max:60']`
    - `lines.*.end_month`: `['nullable', 'integer', 'min:1', 'max:60', 'gte:lines.*.start_month']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/opening`

- **Route Name**: `sfp.plans.opening`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\PlanController@opening`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\SetOpeningRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `opening_source`: `['required', Rule::in(OpeningSource::values())]`
    - `opening_as_of`: `['nullable', 'date']`
    - `opening`: `['required_if:opening_source,manual', 'array']`
    - `opening.*`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `currency`: `$this->currency`
  - `fx_chf_eur`: `$this->fx_chf_eur === null ? null : (float) $this->fx_chf_eur`
  - `horizon_months`: `$this->horizon_months`
  - `start_month`: `$this->start_month->toDateString()`
  - `status`: `$this->status->value`
  - `opening_source`: `$this->opening_source->value`
  - `opening_as_of`: `$this->opening_as_of?->toDateString()`
  - `opening`: `$this->opening_snapshot`
  - `scenarios_count`: `$this->whenCounted('scenarios')`
  - `scenarios`: `ScenarioResource::collection($this->whenLoaded('scenarios'))`
  - `headcount`: `$this->whenLoaded('headcountLines', fn(): array => $this->headcountLines->map(static fn($l): array => ['id' => $l->id, 'role' => $l->role, 'headcount' => (float) $l->headcount, 'gross_annual_salary' => (float) $l->gross_annual_salary, 'start_month' => $l->start_month, 'end_month' => $l->end_month])->all())`
  - `capex`: `$this->whenLoaded('capexItems', fn(): array => $this->capexItems->map(static fn($c): array => ['id' => $c->id, 'category' => $c->category, 'amount' => (float) $c->amount, 'month' => $c->month, 'useful_life_months' => $c->useful_life_months, 'depreciation_start_month' => $c->depreciation_start_month])->all())`
  - `debts`: `$this->whenLoaded('debtFacilities', fn(): array => $this->debtFacilities->map(static fn($f): array => ['id' => $f->id, 'name' => $f->name, 'principal' => (float) $f->principal, 'start_month' => $f->start_month, 'duration_months' => $f->duration_months, 'amortization' => $f->amortization->value, 'benchmark' => $f->benchmark->value, 'fixed_rate_pct' => (float) $f->fixed_rate_pct, 'spread_bps' => (float) $f->spread_bps])->all())`
  - `covenants`: `$this->whenLoaded('covenantThresholds', fn(): array => $this->covenantThresholds->map(static fn($t): array => ['id' => $t->id, 'code' => $t->code, 'comparator' => $t->comparator, 'threshold' => (float) $t->threshold, 'warning_margin' => (float) $t->warning_margin, 'is_active' => $t->is_active])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`**:
    - `id`: `$this->id`
    - `plan_id`: `$this->plan_id`
    - `kind`: `$this->kind->value`
    - `name`: `$this->name`
    - `sort_order`: `$this->sort_order`
    - `revenue_mix`: `$this->revenue_mix ?? []`
    - `drivers`: `$values`
    - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/{id}/scenarios`

- **Route Name**: `sfp.scenarios.index`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `plan_id`: `$this->plan_id`
  - `kind`: `$this->kind->value`
  - `name`: `$this->name`
  - `sort_order`: `$this->sort_order`
  - `revenue_mix`: `$this->revenue_mix ?? []`
  - `drivers`: `$values`
  - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/financial-plans/{id}/scenarios`

- **Route Name**: `sfp.scenarios.store`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\SaveScenarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `copy_from`: `['nullable', 'uuid']`
    - `revenue_mix`: `['sometimes', 'array', 'max:20']`
    - `revenue_mix.*.category`: `['required', 'string', 'max:120']`
    - `revenue_mix.*.share_pct`: `['required', 'numeric', 'min:0', 'max:100']`
    - `revenue_mix.*.volume_growth_delta_pct`: `['nullable', 'numeric', 'min:-50', 'max:50']`
    - `revenue_mix.*.price_index_delta_pct`: `['nullable', 'numeric', 'min:-30', 'max:30']`
    - `drivers`: `['sometimes', 'array']`
    - `drivers.*`: `['numeric']`
    - `overrides`: `['sometimes', 'array', 'max:400']`
    - `overrides.*.driver_key`: `['required', 'string', 'max:60']`
    - `overrides.*.value`: `['required', 'numeric']`
    - `overrides.*.month_from`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `overrides.*.month_to`: `['nullable', 'integer', 'min:1', 'max:60']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `plan_id`: `$this->plan_id`
  - `kind`: `$this->kind->value`
  - `name`: `$this->name`
  - `sort_order`: `$this->sort_order`
  - `revenue_mix`: `$this->revenue_mix ?? []`
  - `drivers`: `$values`
  - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('drivers') || $request->has('overrides') || $request->has('revenue_mix'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/financial-plans/{id}/scenarios/{scenarioId}`

- **Route Name**: `sfp.scenarios.update`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\SaveScenarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:160']`
    - `copy_from`: `['nullable', 'uuid']`
    - `revenue_mix`: `['sometimes', 'array', 'max:20']`
    - `revenue_mix.*.category`: `['required', 'string', 'max:120']`
    - `revenue_mix.*.share_pct`: `['required', 'numeric', 'min:0', 'max:100']`
    - `revenue_mix.*.volume_growth_delta_pct`: `['nullable', 'numeric', 'min:-50', 'max:50']`
    - `revenue_mix.*.price_index_delta_pct`: `['nullable', 'numeric', 'min:-30', 'max:30']`
    - `drivers`: `['sometimes', 'array']`
    - `drivers.*`: `['numeric']`
    - `overrides`: `['sometimes', 'array', 'max:400']`
    - `overrides.*.driver_key`: `['required', 'string', 'max:60']`
    - `overrides.*.value`: `['required', 'numeric']`
    - `overrides.*.month_from`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `overrides.*.month_to`: `['nullable', 'integer', 'min:1', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\StrategicFinancialPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `plan_id`: `$this->plan_id`
  - `kind`: `$this->kind->value`
  - `name`: `$this->name`
  - `sort_order`: `$this->sort_order`
  - `revenue_mix`: `$this->revenue_mix ?? []`
  - `drivers`: `$values`
  - `overrides`: `$overrides`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/financial-plans/{id}/scenarios/{scenarioId}`

- **Route Name**: `sfp.scenarios.destroy`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ScenarioController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('scenario_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/excel`

- **Route Name**: `sfp.export.excel`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ExportController@excel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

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

### `GET|HEAD /api/v1/financial-plans/{id}/scenarios/{scenarioId}/export/pdf`

- **Route Name**: `sfp.export.pdf`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\ExportController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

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

### `POST /api/v1/financial-plans/{id}/scenarios/{scenarioId}/monte-carlo`

- **Route Name**: `sfp.monte-carlo`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@monteCarlo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning,read`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\MonteCarloRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `iterations`: `['sometimes', 'integer', 'min:' . MonteCarloSimulator::MIN_ITERATIONS, 'max:' . MonteCarloSimulator::MAX_ITERATIONS]`
    - `seed`: `['sometimes', 'integer', 'min:1', 'max:2147483646']`
    - `drivers`: `['sometimes', 'array']`
    - `drivers.*`: `['numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->monteCarlo($id, $scenarioId, (array) $request->validated('drivers', []), (int) $request->validated('iterations', 250), (int) $request->validated('seed', 20260101)), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/financial-plans/{id}/scenarios/{scenarioId}/results`

- **Route Name**: `sfp.results`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@results`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->persisted($id, $scenarioId), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/financial-plans/{id}/scenarios/{scenarioId}/simulate`

- **Route Name**: `sfp.simulate`
- **Action**: `Modules\StrategicFinancialPlanning\Http\Controllers\SimulationController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:strategic_financial_planning,read`

#### Parametri di Route e Query String
- **Route Params**: `id`, `scenarioId`
- **Query/Input Estratti**:
  - `persist`
  - `with_sensitivity` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\StrategicFinancialPlanning\Http\Requests\SimulateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `drivers`: `['sometimes', 'array']`
    - `drivers.*`: `['numeric']`
    - `overrides`: `['sometimes', 'array', 'max:400']`
    - `overrides.*.driver_key`: `['required', 'string', 'max:60']`
    - `overrides.*.value`: `['required', 'numeric']`
    - `overrides.*.month_from`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `overrides.*.month_to`: `['nullable', 'integer', 'min:1', 'max:60']`
    - `persist`: `['sometimes', 'boolean']`
    - `with_sensitivity`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->simulate($id, $scenarioId, $options, $this->userId()), $this->message($options['persist'] ? 'results_saved' : 'simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

