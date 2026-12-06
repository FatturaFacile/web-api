# Modulo: FORECASTING

Totale endpoint: **8**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/forecasting/demand/accuracy` | `forecasting.demand.accuracy` | `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@accuracy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `POST` | `/api/v1/forecasting/demand/apply-reorder-rules` | `forecasting.demand.apply-reorder-rules` | `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@applyReorderRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting_wms` |
| `GET|HEAD` | `/api/v1/forecasting/demand/forecasts` | `forecasting.demand.index` | `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `POST` | `/api/v1/forecasting/demand/generate` | `forecasting.demand.generate` | `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `GET|HEAD` | `/api/v1/forecasting/liquidity/confidence-bands` | `forecasting.liquidity.confidence-bands` | `Modules\Forecasting\Presentation\Http\Controllers\LiquidityForecastController@confidenceBands` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `POST` | `/api/v1/forecasting/liquidity/simulate` | `forecasting.liquidity.simulate` | `Modules\Forecasting\Presentation\Http\Controllers\LiquidityForecastController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `GET|HEAD` | `/api/v1/forecasting/payment-models` | `forecasting.payment-models.index` | `Modules\Forecasting\Presentation\Http\Controllers\PaymentModelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |
| `POST` | `/api/v1/forecasting/payment-models/train` | `forecasting.payment-models.train` | `Modules\Forecasting\Presentation\Http\Controllers\PaymentModelController@train` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/forecasting/demand/accuracy`

- **Route Name**: `forecasting.demand.accuracy`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@accuracy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\DemandFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetSkuForecastVsActualAccuracyQuery($this->tenantId(), $data['product_id'] ?? null, $data['warehouse_id'] ?? null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/forecasting/demand/apply-reorder-rules`

- **Route Name**: `forecasting.demand.apply-reorder-rules`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@applyReorderRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting_wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\ApplyReorderRulesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `forecast_ids`: `['required_without:product_ids', 'array', 'max:200']`
    - `forecast_ids.*`: `['uuid']`
    - `product_ids`: `['required_without:forecast_ids', 'array', 'max:200']`
    - `product_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ApplyAiRecommendedReorderRulesCommand($this->tenantId(), $data['forecast_ids'] ?? [], $data['product_ids'] ?? [])), 'Reorder rules applied'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/forecasting/demand/forecasts`

- **Route Name**: `forecasting.demand.index`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\DemandFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($this->tenantId(), $data['warehouse_id'] ?? null, $data['search'] ?? null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/forecasting/demand/generate`

- **Route Name**: `forecasting.demand.generate`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\DemandForecastController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\GenerateDemandForecastRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `periods_ahead`: `['nullable', 'integer', 'between:1,12']`
    - `service_level`: `['nullable', 'numeric', 'gt:0.5', 'lt:1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Forecasting\Presentation\Http\Resources\SkuDemandForecastResource`
  - `id`: `$this->id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `forecast_period_start`: `$this->forecast_period_start->toDateString()`
  - `forecast_period_end`: `$this->forecast_period_end->toDateString()`
  - `predicted_demand_qty`: `(float) $this->predicted_demand_qty`
  - `confidence_lower_bound`: `(float) $this->confidence_lower_bound`
  - `confidence_upper_bound`: `(float) $this->confidence_upper_bound`
  - `recommended_reorder_point`: `(float) $this->recommended_reorder_point`
  - `recommended_safety_stock`: `(float) $this->recommended_safety_stock`
  - `seasonality_index`: `(float) $this->seasonality_index`
  - `supplier_lead_time_avg_days`: `(float) $this->supplier_lead_time_avg_days`
  - `supplier_lead_time_std_dev_days`: `(float) $this->supplier_lead_time_std_dev_days`
  - `model`: `$this->model`
  - `applied_to_wms_at`: `$this->applied_to_wms_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/forecasting/liquidity/confidence-bands`

- **Route Name**: `forecasting.liquidity.confidence-bands`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\LiquidityForecastController@confidenceBands`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\ConfidenceBandsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `run_id`: `['nullable', 'uuid']`
    - `horizon_days`: `['nullable', 'integer', 'in:91,365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($series)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/forecasting/liquidity/simulate`

- **Route Name**: `forecasting.liquidity.simulate`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\LiquidityForecastController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\SimulateLiquidityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `horizon_days`: `['required', 'integer', 'in:91,365']`
    - `preview`: `['nullable', 'boolean']`
    - `what_if`: `['nullable', 'array']`
    - `what_if.global_customer_delay_shift_days`: `['nullable', 'integer', 'between:-60,90']`
    - `what_if.revenue_growth_percentage`: `['nullable', 'numeric', 'between:-100,300']`
    - `what_if.supplier_payment_extension_days`: `['nullable', 'integer', 'between:0,90']`
    - `what_if.interest_rate_delta`: `['nullable', 'numeric', 'between:0,25']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Forecasting\Presentation\Http\Resources\LiquidityForecastRunResource`
  - `id`: `$this->id`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `horizon_days`: `$this->horizon_days`
  - `currency`: `$this->currency`
  - `starting_cash_balance`: `(float) $this->starting_cash_balance`
  - `trough`: `$this->toDomain()->cashTrough()`
  - `daily_projections`: `$this->daily_projections_json`
  - `key_drivers`: `$this->key_drivers_json`
  - `what_if_parameters`: `$this->what_if_parameters_json`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/forecasting/payment-models`

- **Route Name**: `forecasting.payment-models.index`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\PaymentModelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle($this->tenantId())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/forecasting/payment-models/train`

- **Route Name**: `forecasting.payment-models.train`
- **Action**: `Modules\Forecasting\Presentation\Http\Controllers\PaymentModelController@train`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:forecasting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Forecasting\Presentation\Http\Requests\TrainPaymentModelsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `half_life_days`: `['nullable', 'integer', 'min:7', 'max:365']`
    - `lookback_months`: `['nullable', 'integer', 'min:6', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new TrainCustomerPaymentDelayModelCommand($this->tenantId(), (int) ($data['half_life_days'] ?? 90), (int) ($data['lookback_months'] ?? 24))), 'Payment models trained'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

