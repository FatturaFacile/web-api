# Modulo: LIQUIDITY PLANNING

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/liquidity-planning/alerts` | `liquidity-planning.alerts.index` | `Modules\LiquidityPlanning\Http\Controllers\AlertController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `POST` | `/api/v1/liquidity-planning/alerts/evaluate` | `liquidity-planning.alerts.evaluate` | `Modules\LiquidityPlanning\Http\Controllers\AlertController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `POST` | `/api/v1/liquidity-planning/alerts/{id}/acknowledge` | `liquidity-planning.alerts.acknowledge` | `Modules\LiquidityPlanning\Http\Controllers\AlertController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `POST` | `/api/v1/liquidity-planning/alerts/{id}/resolve` | `liquidity-planning.alerts.resolve` | `Modules\LiquidityPlanning\Http\Controllers\AlertController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `GET|HEAD` | `/api/v1/liquidity-planning/export/xlsx` | `liquidity-planning.export.xlsx` | `Modules\LiquidityPlanning\Http\Controllers\OverviewController@xlsx` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `GET|HEAD` | `/api/v1/liquidity-planning/manual-items` | `liquidity-planning.manual-items.index` | `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `POST` | `/api/v1/liquidity-planning/manual-items` | `liquidity-planning.manual-items.store` | `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `PUT` | `/api/v1/liquidity-planning/manual-items/{id}` | `liquidity-planning.manual-items.update` | `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `DELETE` | `/api/v1/liquidity-planning/manual-items/{id}` | `liquidity-planning.manual-items.destroy` | `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `GET|HEAD` | `/api/v1/liquidity-planning/overview` | `liquidity-planning.overview` | `Modules\LiquidityPlanning\Http\Controllers\OverviewController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `GET|HEAD` | `/api/v1/liquidity-planning/report` | `liquidity-planning.report` | `Modules\LiquidityPlanning\Http\Controllers\OverviewController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `GET|HEAD` | `/api/v1/liquidity-planning/report/pdf` | `liquidity-planning.report.pdf` | `Modules\LiquidityPlanning\Http\Controllers\OverviewController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `GET|HEAD` | `/api/v1/liquidity-planning/scenarios` | `liquidity-planning.scenarios.index` | `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `POST` | `/api/v1/liquidity-planning/scenarios` | `liquidity-planning.scenarios.store` | `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `GET|HEAD` | `/api/v1/liquidity-planning/scenarios/presets` | `liquidity-planning.scenarios.presets` | `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@presets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `PUT` | `/api/v1/liquidity-planning/scenarios/{id}` | `liquidity-planning.scenarios.update` | `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `DELETE` | `/api/v1/liquidity-planning/scenarios/{id}` | `liquidity-planning.scenarios.destroy` | `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |
| `GET|HEAD` | `/api/v1/liquidity-planning/settings` | `liquidity-planning.settings.show` | `Modules\LiquidityPlanning\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read` |
| `PUT` | `/api/v1/liquidity-planning/settings` | `liquidity-planning.settings.update` | `Modules\LiquidityPlanning\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/liquidity-planning/alerts`

- **Route Name**: `liquidity-planning.alerts.index`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\AlertController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\AlertIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in([LiquidityAlert::Open, LiquidityAlert::Acknowledged, LiquidityAlert::Resolved])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($alerts->map(static fn(LiquidityAlert $alert): array => AlertService::present($alert))->all(), LiquidityTexts::get('lpApi.message.alerts', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/liquidity-planning/alerts/evaluate`

- **Route Name**: `liquidity-planning.alerts.evaluate`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\AlertController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(LiquidityAlert $alert): array => AlertService::present($alert), $alerts), LiquidityTexts::get('lpApi.message.alerts_evaluated', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->alerts->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/liquidity-planning/alerts/{id}/acknowledge`

- **Route Name**: `liquidity-planning.alerts.acknowledge`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\AlertController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(AlertService::present($alert), LiquidityTexts::get('lpApi.message.alert_acknowledged', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->alerts->acknowledge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/liquidity-planning/alerts/{id}/resolve`

- **Route Name**: `liquidity-planning.alerts.resolve`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\AlertController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(AlertService::present($alert), LiquidityTexts::get('lpApi.message.alert_resolved', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->alerts->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/export/xlsx`

- **Route Name**: `liquidity-planning.export.xlsx`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\OverviewController@xlsx`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\OverviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `scenario_id`: `['nullable', 'uuid', Rule::exists('lp_scenarios', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `levers`: `['nullable', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->build()`, `$this->exporter->xlsx()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/manual-items`

- **Route Name**: `liquidity-planning.manual-items.index`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ManualItemResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `tier`: `$this->tier`
  - `category`: `$this->category`
  - `direction`: `$this->direction`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `first_date`: `$this->first_date->toDateString()`
  - `frequency`: `$this->frequency`
  - `end_date`: `$this->end_date?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/liquidity-planning/manual-items`

- **Route Name**: `liquidity-planning.manual-items.store`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\ManualItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `label`: `['required', 'string', 'max:150']`
    - `tier`: `['required', Rule::in(['certain', 'probable', 'estimated'])]`
    - `category`: `['required', Rule::in(ForecastManualItem::Categories)]`
    - `direction`: `['required', Rule::in(['inflow', 'outflow'])]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `currency`: `['required', 'string', 'size:3']`
    - `first_date`: `['required', 'date']`
    - `frequency`: `['required', Rule::in(ForecastManualItem::Frequencies)]`
    - `end_date`: `['nullable', 'date', 'after_or_equal:first_date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ManualItemResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `tier`: `$this->tier`
  - `category`: `$this->category`
  - `direction`: `$this->direction`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `first_date`: `$this->first_date->toDateString()`
  - `frequency`: `$this->frequency`
  - `end_date`: `$this->end_date?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/liquidity-planning/manual-items/{id}`

- **Route Name**: `liquidity-planning.manual-items.update`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\ManualItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `label`: `['required', 'string', 'max:150']`
    - `tier`: `['required', Rule::in(['certain', 'probable', 'estimated'])]`
    - `category`: `['required', Rule::in(ForecastManualItem::Categories)]`
    - `direction`: `['required', Rule::in(['inflow', 'outflow'])]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `currency`: `['required', 'string', 'size:3']`
    - `first_date`: `['required', 'date']`
    - `frequency`: `['required', Rule::in(ForecastManualItem::Frequencies)]`
    - `end_date`: `['nullable', 'date', 'after_or_equal:first_date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ManualItemResource`
  - `id`: `$this->id`
  - `label`: `$this->label`
  - `tier`: `$this->tier`
  - `category`: `$this->category`
  - `direction`: `$this->direction`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `first_date`: `$this->first_date->toDateString()`
  - `frequency`: `$this->frequency`
  - `end_date`: `$this->end_date?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/liquidity-planning/manual-items/{id}`

- **Route Name**: `liquidity-planning.manual-items.destroy`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ManualItemController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, LiquidityTexts::get('lpApi.message.manual_item_deleted', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/overview`

- **Route Name**: `liquidity-planning.overview`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\OverviewController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\OverviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `scenario_id`: `['nullable', 'uuid', Rule::exists('lp_scenarios', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `levers`: `['nullable', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->forecast->overview($this->tenant(), $request->levers(), $request->asOf(), $request->scenarioInfo()), LiquidityTexts::get('lpApi.message.overview', $request->locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->forecast->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/report`

- **Route Name**: `liquidity-planning.report`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\OverviewController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\OverviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `scenario_id`: `['nullable', 'uuid', Rule::exists('lp_scenarios', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `levers`: `['nullable', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->reports->build($this->tenant(), $request->levers(), $request->asOf(), $request->scenarioInfo()), LiquidityTexts::get('lpApi.message.report', $request->locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/report/pdf`

- **Route Name**: `liquidity-planning.report.pdf`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\OverviewController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\OverviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `scenario_id`: `['nullable', 'uuid', Rule::exists('lp_scenarios', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `levers`: `['nullable', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->build()`, `$this->exporter->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/scenarios`

- **Route Name**: `liquidity-planning.scenarios.index`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `levers`: `$this->leversObject()->toArray()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/liquidity-planning/scenarios`

- **Route Name**: `liquidity-planning.scenarios.store`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\ScenarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `levers`: `['required', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `levers`: `$this->leversObject()->toArray()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/scenarios/presets`

- **Route Name**: `liquidity-planning.scenarios.presets`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@presets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(ScenarioPresets::all(), LiquidityTexts::get('lpApi.message.presets', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/liquidity-planning/scenarios/{id}`

- **Route Name**: `liquidity-planning.scenarios.update`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\ScenarioRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `levers`: `['required', 'array']`
    - `levers.collection_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `levers.collection_delay_share_percent`: `['nullable', 'integer', 'between:0,100']`
    - `levers.inflow_change_percent`: `['nullable', 'numeric', 'between:-100,100']`
    - `levers.outflow_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.raw_material_increase_percent`: `['nullable', 'numeric', 'between:0,300']`
    - `levers.capex_acceleration_days`: `['nullable', 'integer', 'between:0,365']`
    - `levers.capex_change_percent`: `['nullable', 'numeric', 'between:-100,300']`
    - `levers.additional_financing_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `levers.additional_financing_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `levers`: `$this->leversObject()->toArray()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/liquidity-planning/scenarios/{id}`

- **Route Name**: `liquidity-planning.scenarios.destroy`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\ScenarioController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, LiquidityTexts::get('lpApi.message.scenario_deleted', LiquidityTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/liquidity-planning/settings`

- **Route Name**: `liquidity-planning.settings.show`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\SettingsResource`
  - `jurisdiction`: `$this->jurisdiction`
  - `share_capital`: `$money($this->share_capital)`
  - `legal_minimum_capital`: `$money($this->legal_minimum_capital)`
  - `minimum_liquidity`: `(string) $this->minimum_liquidity`
  - `dscr_critical_threshold`: `(string) $this->dscr_critical_threshold`
  - `dscr_warning_threshold`: `(string) $this->dscr_warning_threshold`
  - `max_pfn_ebitda`: `(string) $this->max_pfn_ebitda`
  - `ebitda_override`: `$money($this->ebitda_override)`
  - `net_equity_override`: `$money($this->net_equity_override)`
  - `alert_cooldown_hours`: `(int) $this->alert_cooldown_hours`
  - `notify_emails`: `$this->notify_emails ?? []`
  - `email_alerts_enabled`: `(bool) $this->email_alerts_enabled`
  - `collection_behavior_days`: `(int) $this->collection_behavior_days`
  - `payroll_monthly_override`: `$money($this->payroll_monthly_override)`
  - `payroll_pay_day`: `(int) $this->payroll_pay_day`
  - `tax_monthly_estimate`: `$money($this->tax_monthly_estimate)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/liquidity-planning/settings`

- **Route Name**: `liquidity-planning.settings.update`
- **Action**: `Modules\LiquidityPlanning\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:liquidity_planning,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LiquidityPlanning\Http\Requests\SettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(['CH', 'IT'])]`
    - `share_capital`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `legal_minimum_capital`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `minimum_liquidity`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `dscr_critical_threshold`: `['required', 'numeric', 'min:0', 'max:100']`
    - `dscr_warning_threshold`: `['required', 'numeric', 'min:0', 'max:100', 'gte:dscr_critical_threshold']`
    - `max_pfn_ebitda`: `['required', 'numeric', 'min:0', 'max:1000']`
    - `ebitda_override`: `['nullable', 'numeric', 'between:-999999999999,999999999999']`
    - `net_equity_override`: `['nullable', 'numeric', 'between:-999999999999,999999999999']`
    - `alert_cooldown_hours`: `['required', 'integer', 'between:1,720']`
    - `notify_emails`: `['nullable', 'array', 'max:20']`
    - `notify_emails.*`: `['email:rfc', 'max:190']`
    - `email_alerts_enabled`: `['required', 'boolean']`
    - `collection_behavior_days`: `['required', 'integer', 'between:0,180']`
    - `payroll_monthly_override`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `payroll_pay_day`: `['required', 'integer', 'between:1,28']`
    - `tax_monthly_estimate`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\LiquidityPlanning\Http\Resources\SettingsResource`
  - `jurisdiction`: `$this->jurisdiction`
  - `share_capital`: `$money($this->share_capital)`
  - `legal_minimum_capital`: `$money($this->legal_minimum_capital)`
  - `minimum_liquidity`: `(string) $this->minimum_liquidity`
  - `dscr_critical_threshold`: `(string) $this->dscr_critical_threshold`
  - `dscr_warning_threshold`: `(string) $this->dscr_warning_threshold`
  - `max_pfn_ebitda`: `(string) $this->max_pfn_ebitda`
  - `ebitda_override`: `$money($this->ebitda_override)`
  - `net_equity_override`: `$money($this->net_equity_override)`
  - `alert_cooldown_hours`: `(int) $this->alert_cooldown_hours`
  - `notify_emails`: `$this->notify_emails ?? []`
  - `email_alerts_enabled`: `(bool) $this->email_alerts_enabled`
  - `collection_behavior_days`: `(int) $this->collection_behavior_days`
  - `payroll_monthly_override`: `$money($this->payroll_monthly_override)`
  - `payroll_pay_day`: `(int) $this->payroll_pay_day`
  - `tax_monthly_estimate`: `$money($this->tax_monthly_estimate)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

