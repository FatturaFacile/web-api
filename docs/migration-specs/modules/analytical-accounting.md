# Modulo: ANALYTICAL ACCOUNTING

Totale endpoint: **38**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/analytical/centers` | `api.v1.analytical.centers.index` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/centers` | `api.v1.analytical.centers.store` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/centers/flat` | `api.v1.analytical.centers.flat` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@flat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/centers/tree` | `api.v1.analytical.centers.tree` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/centers/{id}` | `api.v1.analytical.centers.show` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `PUT` | `/api/v1/analytical/centers/{id}` | `api.v1.analytical.centers.update` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `DELETE` | `/api/v1/analytical/centers/{id}` | `api.v1.analytical.centers.destroy` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/centers/{id}/ancestors` | `api.v1.analytical.centers.ancestors` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@ancestors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/centers/{id}/deactivate` | `api.v1.analytical.centers.deactivate` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@deactivate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/centers/{id}/descendants` | `api.v1.analytical.centers.descendants` | `Modules\AnalyticalAccounting\Http\Controllers\CenterController@descendants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/derivation-rules` | `api.v1.analytical.rules.index` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/derivation-rules` | `api.v1.analytical.rules.store` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/derivation-rules/test` | `api.v1.analytical.rules.test` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/derivation-rules/{id}` | `api.v1.analytical.rules.show` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `PUT` | `/api/v1/analytical/derivation-rules/{id}` | `api.v1.analytical.rules.update` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `DELETE` | `/api/v1/analytical/derivation-rules/{id}` | `api.v1.analytical.rules.destroy` | `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/drivers` | `api.v1.analytical.drivers.index` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/drivers` | `api.v1.analytical.drivers.store` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `PUT` | `/api/v1/analytical/drivers/{id}` | `api.v1.analytical.drivers.update` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `DELETE` | `/api/v1/analytical/drivers/{id}` | `api.v1.analytical.drivers.destroy` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/drivers/{id}/values` | `api.v1.analytical.drivers.values.index` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@values` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `PUT` | `/api/v1/analytical/drivers/{id}/values` | `api.v1.analytical.drivers.values.store` | `Modules\AnalyticalAccounting\Http\Controllers\DriverController@storeValues` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/entries` | `api.v1.analytical.entries.index` | `Modules\AnalyticalAccounting\Http\Controllers\EntryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/entries` | `api.v1.analytical.entries.store` | `Modules\AnalyticalAccounting\Http\Controllers\EntryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/entries/{id}` | `api.v1.analytical.entries.show` | `Modules\AnalyticalAccounting\Http\Controllers\EntryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/entries/{id}/reverse` | `api.v1.analytical.entries.reverse` | `Modules\AnalyticalAccounting\Http\Controllers\EntryController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/reports/contribution-margin` | `api.v1.analytical.reports.contribution-margin` | `Modules\AnalyticalAccounting\Http\Controllers\ReportController@contributionMargin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/reports/direct-vs-apportioned` | `api.v1.analytical.reports.direct-vs-apportioned` | `Modules\AnalyticalAccounting\Http\Controllers\ReportController@directVsApportioned` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/runs` | `api.v1.analytical.runs.index` | `Modules\AnalyticalAccounting\Http\Controllers\RunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/runs/preview` | `api.v1.analytical.runs.preview` | `Modules\AnalyticalAccounting\Http\Controllers\RunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/runs/{id}` | `api.v1.analytical.runs.show` | `Modules\AnalyticalAccounting\Http\Controllers\RunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/runs/{id}/consolidate` | `api.v1.analytical.runs.consolidate` | `Modules\AnalyticalAccounting\Http\Controllers\RunController@consolidate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/runs/{id}/reverse` | `api.v1.analytical.runs.reverse` | `Modules\AnalyticalAccounting\Http\Controllers\RunController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/schedules` | `api.v1.analytical.schedules.index` | `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `POST` | `/api/v1/analytical/schedules` | `api.v1.analytical.schedules.store` | `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `GET|HEAD` | `/api/v1/analytical/schedules/{id}` | `api.v1.analytical.schedules.show` | `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `PUT` | `/api/v1/analytical/schedules/{id}` | `api.v1.analytical.schedules.update` | `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |
| `DELETE` | `/api/v1/analytical/schedules/{id}` | `api.v1.analytical.schedules.destroy` | `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/analytical/centers`

- **Route Name**: `api.v1.analytical.centers.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `is_active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\CenterResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalCenter::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Branch: `if ($request->has('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/centers`

- **Route Name**: `api.v1.analytical.centers.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\CenterRequest`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', $this->owned('analytical_centers'), Rule::notIn([$id])]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('analytical_centers', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:160']`
    - `name_translations`: `['nullable', 'array']`
    - `name_translations.*`: `['string', 'max:160']`
    - `center_type`: `[$required, Rule::in(CenterType::values())]`
    - `category`: `[$required, Rule::in(CenterCategory::values())]`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `manager_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `default_profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `default_project_id`: `['nullable', 'uuid']`
    - `default_product_line_id`: `['nullable', 'uuid']`
    - `default_cost_element_type`: `['nullable', Rule::in(CostElementType::values())]`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\CenterResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AnalyticalCenter::class`
- **Service / Action Calls**: `$this->centers->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/centers/flat`

- **Route Name**: `api.v1.analytical.centers.flat`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@flat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `active_only`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->centers->flat($this->tenantId(), $request->boolean('active_only'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalCenter::class`
- **Service / Action Calls**: `$this->centers->flat()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/centers/tree`

- **Route Name**: `api.v1.analytical.centers.tree`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `root_id`
  - `active_only`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->centers->tree($this->tenantId(), is_string($root) ? $root : null, $request->boolean('active_only'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalCenter::class`
- **Service / Action Calls**: `$this->centers->tree()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/centers/{id}`

- **Route Name**: `api.v1.analytical.centers.show`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\CenterResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $center`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytical/centers/{id}`

- **Route Name**: `api.v1.analytical.centers.update`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\CenterRequest`
  - **Regole**:
    - `parent_id`: `['nullable', 'uuid', $this->owned('analytical_centers'), Rule::notIn([$id])]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('analytical_centers', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:160']`
    - `name_translations`: `['nullable', 'array']`
    - `name_translations.*`: `['string', 'max:160']`
    - `center_type`: `[$required, Rule::in(CenterType::values())]`
    - `category`: `[$required, Rule::in(CenterCategory::values())]`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `manager_name`: `['nullable', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `default_profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `default_project_id`: `['nullable', 'uuid']`
    - `default_product_line_id`: `['nullable', 'uuid']`
    - `default_cost_element_type`: `['nullable', Rule::in(CostElementType::values())]`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\CenterResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $center`
- **Service / Action Calls**: `$this->centers->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytical/centers/{id}`

- **Route Name**: `api.v1.analytical.centers.destroy`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $center`
- **Service / Action Calls**: `$this->centers->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/centers/{id}/ancestors`

- **Route Name**: `api.v1.analytical.centers.ancestors`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@ancestors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->centers->ancestors($this->tenantId(), $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->find($id`
- **Service / Action Calls**: `$this->centers->ancestors()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/centers/{id}/deactivate`

- **Route Name**: `api.v1.analytical.centers.deactivate`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@deactivate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `with_descendants`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\CenterResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $center`
- **Service / Action Calls**: `$this->centers->deactivate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/centers/{id}/descendants`

- **Route Name**: `api.v1.analytical.centers.descendants`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\CenterController@descendants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->centers->descendants($this->tenantId(), $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->find($id`
- **Service / Action Calls**: `$this->centers->descendants()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/derivation-rules`

- **Route Name**: `api.v1.analytical.rules.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DerivationRuleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DerivationRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/derivation-rules`

- **Route Name**: `api.v1.analytical.rules.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DerivationRuleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `priority`: `['required', 'integer', 'between:0,100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `accounting_cause_id`: `['nullable', 'uuid']`
    - `journal_type`: `['nullable', 'string', 'max:40']`
    - `product_id`: `['nullable', 'uuid']`
    - `product_category_id`: `['nullable', 'uuid']`
    - `account_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(['customer', 'supplier', 'employee'])]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `project_id`: `['nullable', 'uuid']`
    - `product_line_id`: `['nullable', 'uuid']`
    - `cost_element_type`: `['nullable', Rule::in(CostElementType::values())]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DerivationRuleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', DerivationRule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/analytical/derivation-rules/test`

- **Route Name**: `api.v1.analytical.rules.test`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DerivationTestRequest`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `accounting_cause_id`: `['nullable', 'uuid']`
    - `journal_type`: `['nullable', 'string', 'max:40']`
    - `product_id`: `['nullable', 'uuid']`
    - `product_category_id`: `['nullable', 'uuid']`
    - `account_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', 'string', 'max:20']`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `explicit`: `['nullable', 'array']`
    - `explicit.cost_center_id`: `['nullable', 'uuid']`
    - `explicit.profit_center_id`: `['nullable', 'uuid']`
    - `explicit.project_id`: `['nullable', 'uuid']`
    - `explicit.product_line_id`: `['nullable', 'uuid']`
    - `explicit.cost_element_type`: `['nullable', Rule::in(CostElementType::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'data' => $this->posting->testDerivation($this->tenantId(), $data, $explicit)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DerivationRule::class`
- **Service / Action Calls**: `$this->posting->testDerivation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/derivation-rules/{id}`

- **Route Name**: `api.v1.analytical.rules.show`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DerivationRuleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytical/derivation-rules/{id}`

- **Route Name**: `api.v1.analytical.rules.update`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DerivationRuleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160']`
    - `priority`: `['required', 'integer', 'between:0,100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `accounting_cause_id`: `['nullable', 'uuid']`
    - `journal_type`: `['nullable', 'string', 'max:40']`
    - `product_id`: `['nullable', 'uuid']`
    - `product_category_id`: `['nullable', 'uuid']`
    - `account_id`: `['nullable', 'uuid']`
    - `counterparty_type`: `['nullable', Rule::in(['customer', 'supplier', 'employee'])]`
    - `counterparty_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `project_id`: `['nullable', 'uuid']`
    - `product_line_id`: `['nullable', 'uuid']`
    - `cost_element_type`: `['nullable', Rule::in(CostElementType::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DerivationRuleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $rule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytical/derivation-rules/{id}`

- **Route Name**: `api.v1.analytical.rules.destroy`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DerivationRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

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

### `GET|HEAD /api/v1/analytical/drivers`

- **Route Name**: `api.v1.analytical.drivers.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DriverResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AllocationDriver::class`
- **Service / Action Calls**: `$this->driverValues->ensureSystemDrivers()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/drivers`

- **Route Name**: `api.v1.analytical.drivers.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DriverRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_allocation_drivers', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `driver_type`: `['required', Rule::in(DriverType::values())]`
    - `unit`: `['nullable', 'string', 'max:24']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DriverResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AllocationDriver::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/analytical/drivers/{id}`

- **Route Name**: `api.v1.analytical.drivers.update`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DriverRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:40', Rule::unique('analytical_allocation_drivers', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `name`: `['required', 'string', 'max:160']`
    - `driver_type`: `['required', Rule::in(DriverType::values())]`
    - `unit`: `['nullable', 'string', 'max:24']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DriverResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $driver`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($driver->is_system)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytical/drivers/{id}`

- **Route Name**: `api.v1.analytical.drivers.destroy`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $driver`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($driver->is_system)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/drivers/{id}/values`

- **Route Name**: `api.v1.analytical.drivers.values.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@values`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `period_key`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DriverValueResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $driver`
- **Service / Action Calls**: `$this->driverValues->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytical/drivers/{id}/values`

- **Route Name**: `api.v1.analytical.drivers.values.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\DriverController@storeValues`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\DriverValuesRequest`
  - **Regole**:
    - `period_key`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `values`: `['required', 'array', 'min:1']`
    - `values.*.analytical_center_id`: `['required', 'uuid', $this->owned('analytical_centers')]`
    - `values.*.value`: `['required', 'numeric', 'min:0', 'max:99999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\DriverValueResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $driver`
- **Service / Action Calls**: `$this->driverValues->upsert()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/entries`

- **Route Name**: `api.v1.analytical.entries.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\EntryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\EntryResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalEntry::class`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Branch: `if ($request->filled($dimension))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/entries`

- **Route Name**: `api.v1.analytical.entries.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\EntryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\EntryRequest`
  - **Regole**:
    - `posting_date`: `['required', 'date']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `gl_journal_entry_id`: `['nullable', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.amount`: `['required', 'numeric']`
    - `lines.*.cost_element_type`: `$element`
    - `lines.*.cost_center_id`: `$dimension`
    - `lines.*.profit_center_id`: `$dimension`
    - `lines.*.project_id`: `['nullable', 'uuid']`
    - `lines.*.product_line_id`: `['nullable', 'uuid']`
    - `lines.*.account_id`: `['nullable', 'uuid']`
    - `lines.*.accounting_cause_id`: `['nullable', 'uuid']`
    - `lines.*.product_id`: `['nullable', 'uuid']`
    - `lines.*.product_category_id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`
    - `lines.*.vectors`: `['nullable', 'array', 'min:1']`
    - `lines.*.vectors.*.cost_center_id`: `$dimension`
    - `lines.*.vectors.*.profit_center_id`: `$dimension`
    - `lines.*.vectors.*.project_id`: `['nullable', 'uuid']`
    - `lines.*.vectors.*.product_line_id`: `['nullable', 'uuid']`
    - `lines.*.vectors.*.cost_element_type`: `$element`
    - `lines.*.vectors.*.percentage`: `['nullable', 'numeric', 'gt:0', 'max:100']`
    - `lines.*.vectors.*.amount`: `['nullable', 'numeric']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\EntryResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', AnalyticalEntry::class`
- **Service / Action Calls**: `$this->posting->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/entries/{id}`

- **Route Name**: `api.v1.analytical.entries.show`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\EntryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\EntryResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $entry`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/entries/{id}/reverse`

- **Route Name**: `api.v1.analytical.entries.reverse`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\EntryController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\RunRequest`
  - **Regole**:
    - `schedule_id`: `['required', 'uuid', $this->owned('apportionment_schedules')]`
    - `period_key`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\EntryResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $entry`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->posting->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/reports/contribution-margin`

- **Route Name**: `api.v1.analytical.reports.contribution-margin`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ReportController@contributionMargin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\ReportQueryRequest`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `cost_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `project_id`: `['nullable', 'uuid']`
    - `product_line_id`: `['nullable', 'uuid']`
    - `include_descendants`: `['nullable', 'boolean']`
    - `group_by`: `['nullable', Rule::in(['cost_center', 'profit_center', 'project', 'product_line'])]`
    - `format`: `['nullable', Rule::in(['json', 'csv'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'data' => $report])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalEntry::class`
- **Service / Action Calls**: `$this->margin->statement()`, `$this->margin->toRows()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($filters['format'] ?? 'json') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/reports/direct-vs-apportioned`

- **Route Name**: `api.v1.analytical.reports.direct-vs-apportioned`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ReportController@directVsApportioned`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\ReportQueryRequest`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `cost_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `profit_center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `center_id`: `['nullable', 'uuid', $this->owned('analytical_centers')]`
    - `project_id`: `['nullable', 'uuid']`
    - `product_line_id`: `['nullable', 'uuid']`
    - `include_descendants`: `['nullable', 'boolean']`
    - `group_by`: `['nullable', Rule::in(['cost_center', 'profit_center', 'project', 'product_line'])]`
    - `format`: `['nullable', Rule::in(['json', 'csv'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => true, 'data' => $report])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', AnalyticalEntry::class`
- **Service / Action Calls**: `$this->comparison->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($filters['format'] ?? 'json') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/runs`

- **Route Name**: `api.v1.analytical.runs.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\RunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\RunResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ApportionmentRun::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/runs/preview`

- **Route Name**: `api.v1.analytical.runs.preview`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\RunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\RunRequest`
  - **Regole**:
    - `schedule_id`: `['required', 'uuid', $this->owned('apportionment_schedules')]`
    - `period_key`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\RunResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'runApportionment', ApportionmentRun::class`
- **Eager Loading (`with`/`load`)**: `['steps', 'allocations']`
- **Service / Action Calls**: `$this->apportionment->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/runs/{id}`

- **Route Name**: `api.v1.analytical.runs.show`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\RunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\RunResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $run`
- **Eager Loading (`with`/`load`)**: `['steps', 'allocations']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/runs/{id}/consolidate`

- **Route Name**: `api.v1.analytical.runs.consolidate`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\RunController@consolidate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\RunResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'runApportionment', ApportionmentRun::class`
- **Eager Loading (`with`/`load`)**: `['steps', 'allocations']`
- **Service / Action Calls**: `$this->apportionment->consolidate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/runs/{id}/reverse`

- **Route Name**: `api.v1.analytical.runs.reverse`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\RunController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\RunRequest`
  - **Regole**:
    - `schedule_id`: `['required', 'uuid', $this->owned('apportionment_schedules')]`
    - `period_key`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\RunResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'runApportionment', ApportionmentRun::class`
- **Eager Loading (`with`/`load`)**: `['steps', 'allocations']`
- **Service / Action Calls**: `$this->apportionment->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/schedules`

- **Route Name**: `api.v1.analytical.schedules.index`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\ScheduleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ApportionmentSchedule::class`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/analytical/schedules`

- **Route Name**: `api.v1.analytical.schedules.store`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\ScheduleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160', Rule::unique('apportionment_schedules', 'name')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `['required', 'array', 'min:1']`
    - `steps.*.step_order`: `['required', 'integer', 'min:1', 'distinct']`
    - `steps.*.source_center_id`: `['required', 'uuid', 'distinct', $this->owned('analytical_centers')]`
    - `steps.*.driver_type`: `['required', Rule::in(DriverType::values())]`
    - `steps.*.allocation_driver_id`: `['nullable', 'uuid', $this->owned('analytical_allocation_drivers')]`
    - `steps.*.include_descendants`: `['sometimes', 'boolean']`
    - `steps.*.fixed_weights_json`: `['nullable', 'array']`
    - `steps.*.fixed_weights_json.*`: `['numeric', 'gt:0', 'max:100']`
    - `steps.*.target_filter_json`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\ScheduleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ApportionmentSchedule::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/analytical/schedules/{id}`

- **Route Name**: `api.v1.analytical.schedules.show`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\ScheduleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $schedule`
- **Eager Loading (`with`/`load`)**: `'steps'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/analytical/schedules/{id}`

- **Route Name**: `api.v1.analytical.schedules.update`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AnalyticalAccounting\Http\Requests\ScheduleRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:160', Rule::unique('apportionment_schedules', 'name')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')->ignore($id)]`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `steps`: `['required', 'array', 'min:1']`
    - `steps.*.step_order`: `['required', 'integer', 'min:1', 'distinct']`
    - `steps.*.source_center_id`: `['required', 'uuid', 'distinct', $this->owned('analytical_centers')]`
    - `steps.*.driver_type`: `['required', Rule::in(DriverType::values())]`
    - `steps.*.allocation_driver_id`: `['nullable', 'uuid', $this->owned('analytical_allocation_drivers')]`
    - `steps.*.include_descendants`: `['sometimes', 'boolean']`
    - `steps.*.fixed_weights_json`: `['nullable', 'array']`
    - `steps.*.fixed_weights_json.*`: `['numeric', 'gt:0', 'max:100']`
    - `steps.*.target_filter_json`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AnalyticalAccounting\Http\Resources\ScheduleResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $schedule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/analytical/schedules/{id}`

- **Route Name**: `api.v1.analytical.schedules.destroy`
- **Action**: `Modules\AnalyticalAccounting\Http\Controllers\ScheduleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:analytical_accounting`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Policy / Authorize**: `'delete', $schedule`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

