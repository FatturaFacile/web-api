# Modulo: PLANNING

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `DELETE` | `/api/v1/planning/constraints/{id}` | `api.v1.planning.constraints.destroy` | `Modules\Planning\Http\Controllers\CapacityConstraintController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/dashboard` | `api.v1.planning.dashboard` | `Modules\Planning\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `PUT` | `/api/v1/planning/lines/{id}` | `api.v1.planning.lines.update` | `Modules\Planning\Http\Controllers\PlanLineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `DELETE` | `/api/v1/planning/lines/{id}` | `api.v1.planning.lines.destroy` | `Modules\Planning\Http\Controllers\PlanLineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/publications` | `api.v1.planning.publications.index` | `Modules\Planning\Http\Controllers\CycleController@publications` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `PUT` | `/api/v1/planning/rates/{id}` | `api.v1.planning.rates.update` | `Modules\Planning\Http\Controllers\ResourceController@updateRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `DELETE` | `/api/v1/planning/rates/{id}` | `api.v1.planning.rates.destroy` | `Modules\Planning\Http\Controllers\ResourceController@destroyRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/resources` | `api.v1.planning.resources.index` | `Modules\Planning\Http\Controllers\ResourceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/resources` | `api.v1.planning.resources.store` | `Modules\Planning\Http\Controllers\ResourceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/resources/{id}` | `api.v1.planning.resources.show` | `Modules\Planning\Http\Controllers\ResourceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `PUT` | `/api/v1/planning/resources/{id}` | `api.v1.planning.resources.update` | `Modules\Planning\Http\Controllers\ResourceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `DELETE` | `/api/v1/planning/resources/{id}` | `api.v1.planning.resources.destroy` | `Modules\Planning\Http\Controllers\ResourceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/resources/{id}/rates` | `api.v1.planning.resources.rates.store` | `Modules\Planning\Http\Controllers\ResourceController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios` | `api.v1.planning.scenarios.index` | `Modules\Planning\Http\Controllers\ScenarioController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios` | `api.v1.planning.scenarios.store` | `Modules\Planning\Http\Controllers\ScenarioController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/compare` | `api.v1.planning.scenarios.compare` | `Modules\Planning\Http\Controllers\ScenarioController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/{id}` | `api.v1.planning.scenarios.show` | `Modules\Planning\Http\Controllers\ScenarioController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `PUT` | `/api/v1/planning/scenarios/{id}` | `api.v1.planning.scenarios.update` | `Modules\Planning\Http\Controllers\ScenarioController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `DELETE` | `/api/v1/planning/scenarios/{id}` | `api.v1.planning.scenarios.destroy` | `Modules\Planning\Http\Controllers\ScenarioController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/approve` | `api.v1.planning.scenarios.approve` | `Modules\Planning\Http\Controllers\CycleController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/{id}/balance` | `api.v1.planning.scenarios.balance` | `Modules\Planning\Http\Controllers\AnalysisController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/{id}/capacity` | `api.v1.planning.scenarios.capacity` | `Modules\Planning\Http\Controllers\AnalysisController@capacity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/{id}/constraints` | `api.v1.planning.constraints.index` | `Modules\Planning\Http\Controllers\CapacityConstraintController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/constraints` | `api.v1.planning.constraints.store` | `Modules\Planning\Http\Controllers\CapacityConstraintController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/copy` | `api.v1.planning.scenarios.copy` | `Modules\Planning\Http\Controllers\ScenarioController@copy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/import-forecasts` | `api.v1.planning.lines.import-forecasts` | `Modules\Planning\Http\Controllers\PlanLineController@importForecasts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `GET|HEAD` | `/api/v1/planning/scenarios/{id}/lines` | `api.v1.planning.lines.index` | `Modules\Planning\Http\Controllers\PlanLineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/lines` | `api.v1.planning.lines.store` | `Modules\Planning\Http\Controllers\PlanLineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/lock` | `api.v1.planning.scenarios.lock` | `Modules\Planning\Http\Controllers\CycleController@lock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/publish` | `api.v1.planning.scenarios.publish` | `Modules\Planning\Http\Controllers\CycleController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/reject` | `api.v1.planning.scenarios.reject` | `Modules\Planning\Http\Controllers\CycleController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |
| `POST` | `/api/v1/planning/scenarios/{id}/submit` | `api.v1.planning.scenarios.submit` | `Modules\Planning\Http\Controllers\CycleController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `DELETE /api/v1/planning/constraints/{id}`

- **Route Name**: `api.v1.planning.constraints.destroy`
- **Action**: `Modules\Planning\Http\Controllers\CapacityConstraintController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $constraint`
- **Service / Action Calls**: `$this->scenarios->assertDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/dashboard`

- **Route Name**: `api.v1.planning.dashboard`
- **Action**: `Modules\Planning\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `scenario_id`: `['nullable', 'uuid', Rule::exists('planning_scenarios', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), $filters['scenario_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlanningScenario::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/planning/lines/{id}`

- **Route Name**: `api.v1.planning.lines.update`
- **Action**: `Modules\Planning\Http\Controllers\PlanLineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\PlanLineRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['line_type' => ['required', Rule::in(PlanningPlanLine::Types)], 'item_id' => ['nullable', 'uuid'], 'item_code' => ['nullable', 'string', 'max:60'], 'item_name' => ['nullable', 'string', 'max:160'], 'period' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:500']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\PlanLineResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `line_type`: `$this->line_type`
  - `item_id`: `$this->item_id`
  - `item_code`: `$this->item_code`
  - `item_name`: `$this->item_name`
  - `period`: `$this->period->toDateString()`
  - `quantity`: `$this->quantity`
  - `source`: `$this->source`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $line`
- **Service / Action Calls**: `$this->lines->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/planning/lines/{id}`

- **Route Name**: `api.v1.planning.lines.destroy`
- **Action**: `Modules\Planning\Http\Controllers\PlanLineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $line`
- **Service / Action Calls**: `$this->lines->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/publications`

- **Route Name**: `api.v1.planning.publications.index`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@publications`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `scenario_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\PublicationResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `version`: `$this->version`
  - `is_current`: `$this->is_current`
  - `snapshot`: `$this->snapshot`
  - `published_by`: `$this->published_by`
  - `published_at`: `$this->published_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlanningPublication::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/planning/rates/{id}`

- **Route Name**: `api.v1.planning.rates.update`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@updateRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ResourceRateRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['item_code' => ['required', 'string', 'max:60'], 'load_per_unit' => ['required', 'numeric', 'gt:0', 'max:999999999']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\RateResource`
  - `id`: `$this->id`
  - `resource_id`: `$this->resource_id`
  - `item_code`: `$this->item_code`
  - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rate`
- **Service / Action Calls**: `$this->capacity->saveRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/planning/rates/{id}`

- **Route Name**: `api.v1.planning.rates.destroy`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@destroyRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $rate`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/resources`

- **Route Name**: `api.v1.planning.resources.index`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Planning\Http\Resources\ResourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `unit`: `$this->unit`
  - `default_capacity`: `$this->default_capacity`
  - `is_active`: `$this->is_active`
  - `rates`: `RateResource::collection($this->whenLoaded('rates'))`
  - **Nested Resource `Modules\Planning\Http\Resources\RateResource`**:
    - `id`: `$this->id`
    - `resource_id`: `$this->resource_id`
    - `item_code`: `$this->item_code`
    - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlanningResource::class`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/resources`

- **Route Name**: `api.v1.planning.resources.store`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ResourceRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'work_center_id' => ['nullable', 'uuid'], 'unit' => ['required', 'string', 'max:20'], 'default_capacity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ResourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `unit`: `$this->unit`
  - `default_capacity`: `$this->default_capacity`
  - `is_active`: `$this->is_active`
  - `rates`: `RateResource::collection($this->whenLoaded('rates'))`
  - **Nested Resource `Modules\Planning\Http\Resources\RateResource`**:
    - `id`: `$this->id`
    - `resource_id`: `$this->resource_id`
    - `item_code`: `$this->item_code`
    - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlanningResource::class`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Service / Action Calls**: `$this->capacity->createResource()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/resources/{id}`

- **Route Name**: `api.v1.planning.resources.show`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Planning\Http\Resources\ResourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `unit`: `$this->unit`
  - `default_capacity`: `$this->default_capacity`
  - `is_active`: `$this->is_active`
  - `rates`: `RateResource::collection($this->whenLoaded('rates'))`
  - **Nested Resource `Modules\Planning\Http\Resources\RateResource`**:
    - `id`: `$this->id`
    - `resource_id`: `$this->resource_id`
    - `item_code`: `$this->item_code`
    - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $resource`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/planning/resources/{id}`

- **Route Name**: `api.v1.planning.resources.update`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ResourceRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'work_center_id' => ['nullable', 'uuid'], 'unit' => ['required', 'string', 'max:20'], 'default_capacity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'is_active' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ResourceResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `unit`: `$this->unit`
  - `default_capacity`: `$this->default_capacity`
  - `is_active`: `$this->is_active`
  - `rates`: `RateResource::collection($this->whenLoaded('rates'))`
  - **Nested Resource `Modules\Planning\Http\Resources\RateResource`**:
    - `id`: `$this->id`
    - `resource_id`: `$this->resource_id`
    - `item_code`: `$this->item_code`
    - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $resource`
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Service / Action Calls**: `$this->capacity->updateResource()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/planning/resources/{id}`

- **Route Name**: `api.v1.planning.resources.destroy`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $resource`
- **Service / Action Calls**: `$this->capacity->deleteResource()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/planning/resources/{id}/rates`

- **Route Name**: `api.v1.planning.resources.rates.store`
- **Action**: `Modules\Planning\Http\Controllers\ResourceController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ResourceRateRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['item_code' => ['required', 'string', 'max:60'], 'load_per_unit' => ['required', 'numeric', 'gt:0', 'max:999999999']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\RateResource`
  - `id`: `$this->id`
  - `resource_id`: `$this->resource_id`
  - `item_code`: `$this->item_code`
  - `load_per_unit`: `$this->load_per_unit`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $resource`
- **Service / Action Calls**: `$this->capacity->saveRate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios`

- **Route Name**: `api.v1.planning.scenarios.index`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(PlanningScenario::Statuses)]`
  - `scenario_type`: `['nullable', Rule::in(PlanningScenario::Types)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `scenario_type`: `$this->scenario_type`
  - `base_scenario_id`: `$this->base_scenario_id`
  - `status`: `$this->status`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `published_version`: `$this->published_version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Planning\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `scenario_id`: `$this->scenario_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlanningScenario::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios`

- **Route Name**: `api.v1.planning.scenarios.store`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ScenarioRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:2000'], 'scenario_type' => ['required', Rule::in(PlanningScenario::Types)], 'horizon_start' => ['required', 'date_format:Y-m-d'], 'horizon_end' => ['required', 'date_format:Y-m-d']]);
if ($this->isMethod('POST')) {
    $rules['horizon_end'][] = 'after_or_equal:horizon_start';
}
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `scenario_type`: `$this->scenario_type`
  - `base_scenario_id`: `$this->base_scenario_id`
  - `status`: `$this->status`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `published_version`: `$this->published_version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Planning\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `scenario_id`: `$this->scenario_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlanningScenario::class`
- **Service / Action Calls**: `$this->scenarios->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/compare`

- **Route Name**: `api.v1.planning.scenarios.compare`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `base_id`: `['required', 'uuid', Rule::exists('planning_scenarios', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
  - `other_id`: `['required', 'uuid', 'different:base_id', Rule::exists('planning_scenarios', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->scenarios->compare(PlanningScenario::query()->findOrFail($filters['base_id']), PlanningScenario::query()->findOrFail($filters['other_id']))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PlanningScenario::class`
- **Service / Action Calls**: `$this->scenarios->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/{id}`

- **Route Name**: `api.v1.planning.scenarios.show`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Planning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `scenario_type`: `$this->scenario_type`
  - `base_scenario_id`: `$this->base_scenario_id`
  - `status`: `$this->status`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `published_version`: `$this->published_version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Planning\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `scenario_id`: `$this->scenario_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $scenario`
- **Eager Loading (`with`/`load`)**: `'approvals'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/planning/scenarios/{id}`

- **Route Name**: `api.v1.planning.scenarios.update`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ScenarioRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:2000'], 'scenario_type' => ['required', Rule::in(PlanningScenario::Types)], 'horizon_start' => ['required', 'date_format:Y-m-d'], 'horizon_end' => ['required', 'date_format:Y-m-d']]);
if ($this->isMethod('POST')) {
    $rules['horizon_end'][] = 'after_or_equal:horizon_start';
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `scenario_type`: `$this->scenario_type`
  - `base_scenario_id`: `$this->base_scenario_id`
  - `status`: `$this->status`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `published_version`: `$this->published_version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Planning\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `scenario_id`: `$this->scenario_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $scenario`
- **Service / Action Calls**: `$this->scenarios->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/planning/scenarios/{id}`

- **Route Name**: `api.v1.planning.scenarios.destroy`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $scenario`
- **Service / Action Calls**: `$this->scenarios->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/approve`

- **Route Name**: `api.v1.planning.scenarios.approve`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CycleDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `accept_overload`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $scenario`
- **Service / Action Calls**: `$this->cycle->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/{id}/balance`

- **Route Name**: `api.v1.planning.scenarios.balance`
- **Action**: `Modules\Planning\Http\Controllers\AnalysisController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `carry_over`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->balance->balance($scenario, (bool) ($filters['carry_over'] ?? true))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $scenario`
- **Service / Action Calls**: `$this->balance->balance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/{id}/capacity`

- **Route Name**: `api.v1.planning.scenarios.capacity`
- **Action**: `Modules\Planning\Http\Controllers\AnalysisController@capacity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->capacity->check($scenario)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $scenario`
- **Service / Action Calls**: `$this->capacity->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/{id}/constraints`

- **Route Name**: `api.v1.planning.constraints.index`
- **Action**: `Modules\Planning\Http\Controllers\CapacityConstraintController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Planning\Http\Resources\ConstraintResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `resource_id`: `$this->resource_id`
  - `resource_code`: `$this->resource?->code`
  - `period`: `$this->period->toDateString()`
  - `available_capacity`: `$this->available_capacity`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $scenario`
- **Eager Loading (`with`/`load`)**: `'resource'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/constraints`

- **Route Name**: `api.v1.planning.constraints.store`
- **Action**: `Modules\Planning\Http\Controllers\CapacityConstraintController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CapacityConstraintRequest`
  - **Regole**:
    - `resource_id`: `['required', 'uuid', $this->ownRow('planning_resources')]`
    - `period`: `['required', 'date_format:Y-m-d']`
    - `available_capacity`: `['required', 'numeric', 'min:0', 'max:999999999999']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ConstraintResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `resource_id`: `$this->resource_id`
  - `resource_code`: `$this->resource?->code`
  - `period`: `$this->period->toDateString()`
  - `available_capacity`: `$this->available_capacity`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $scenario`
- **Eager Loading (`with`/`load`)**: `'resource'`
- **Service / Action Calls**: `$this->capacity->saveConstraint()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/copy`

- **Route Name**: `api.v1.planning.scenarios.copy`
- **Action**: `Modules\Planning\Http\Controllers\ScenarioController@copy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ScenarioCopyRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `demand_adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`
    - `supply_adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\ScenarioResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `scenario_type`: `$this->scenario_type`
  - `base_scenario_id`: `$this->base_scenario_id`
  - `status`: `$this->status`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `submitted_by`: `$this->submitted_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `locked_by`: `$this->locked_by`
  - `locked_at`: `$this->locked_at?->toIso8601String()`
  - `published_version`: `$this->published_version`
  - `published_at`: `$this->published_at?->toIso8601String()`
  - `lines_count`: `$this->whenCounted('lines')`
  - `approvals`: `ApprovalResource::collection($this->whenLoaded('approvals'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Planning\Http\Resources\ApprovalResource`**:
    - `id`: `$this->id`
    - `scenario_id`: `$this->scenario_id`
    - `action`: `$this->action`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `user_id`: `$this->user_id`
    - `comment`: `$this->comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PlanningScenario::class`; `'view', $source`
- **Service / Action Calls**: `$this->scenarios->copy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/import-forecasts`

- **Route Name**: `api.v1.planning.lines.import-forecasts`
- **Action**: `Modules\Planning\Http\Controllers\PlanLineController@importForecasts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\ImportForecastRequest`
  - **Regole**:
    - `overwrite`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->lines->importForecasts($scenario, (bool) ($request->validated()['overwrite'] ?? false))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $scenario`
- **Service / Action Calls**: `$this->lines->importForecasts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/planning/scenarios/{id}/lines`

- **Route Name**: `api.v1.planning.lines.index`
- **Action**: `Modules\Planning\Http\Controllers\PlanLineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `line_type`: `['nullable', Rule::in(PlanningPlanLine::Types)]`
  - `item_code`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\PlanLineResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `line_type`: `$this->line_type`
  - `item_id`: `$this->item_id`
  - `item_code`: `$this->item_code`
  - `item_name`: `$this->item_name`
  - `period`: `$this->period->toDateString()`
  - `quantity`: `$this->quantity`
  - `source`: `$this->source`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $scenario`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/lines`

- **Route Name**: `api.v1.planning.lines.store`
- **Action**: `Modules\Planning\Http\Controllers\PlanLineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\PlanLineRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['line_type' => ['required', Rule::in(PlanningPlanLine::Types)], 'item_id' => ['nullable', 'uuid'], 'item_code' => ['nullable', 'string', 'max:60'], 'item_name' => ['nullable', 'string', 'max:160'], 'period' => ['required', 'date_format:Y-m-d'], 'quantity' => ['required', 'numeric', 'min:0', 'max:999999999999'], 'notes' => ['nullable', 'string', 'max:500']]);`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\PlanLineResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `line_type`: `$this->line_type`
  - `item_id`: `$this->item_id`
  - `item_code`: `$this->item_code`
  - `item_name`: `$this->item_name`
  - `period`: `$this->period->toDateString()`
  - `quantity`: `$this->quantity`
  - `source`: `$this->source`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $scenario`
- **Service / Action Calls**: `$this->lines->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/lock`

- **Route Name**: `api.v1.planning.scenarios.lock`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@lock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CycleDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `accept_overload`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $scenario`
- **Service / Action Calls**: `$this->cycle->lock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/publish`

- **Route Name**: `api.v1.planning.scenarios.publish`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CycleDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `accept_overload`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Planning\Http\Resources\PublicationResource`
  - `id`: `$this->id`
  - `scenario_id`: `$this->scenario_id`
  - `version`: `$this->version`
  - `is_current`: `$this->is_current`
  - `snapshot`: `$this->snapshot`
  - `published_by`: `$this->published_by`
  - `published_at`: `$this->published_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $scenario`
- **Service / Action Calls**: `$this->cycle->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/reject`

- **Route Name**: `api.v1.planning.scenarios.reject`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CycleDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `accept_overload`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $scenario`
- **Service / Action Calls**: `$this->cycle->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/planning/scenarios/{id}/submit`

- **Route Name**: `api.v1.planning.scenarios.submit`
- **Action**: `Modules\Planning\Http\Controllers\CycleController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Planning\Http\Requests\CycleDecisionRequest`
  - **Regole**:
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `accept_overload`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $scenario`
- **Service / Action Calls**: `$this->cycle->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

