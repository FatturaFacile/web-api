# Modulo: BUSINESS INTELLIGENCE

Totale endpoint: **35**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/business-intelligence/calculated-measures` | `api.v1.business-intelligence.calculated-measures.index` | `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/calculated-measures` | `api.v1.business-intelligence.calculated-measures.store` | `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/calculated-measures/{id}` | `api.v1.business-intelligence.calculated-measures.show` | `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `PUT` | `/api/v1/business-intelligence/calculated-measures/{id}` | `api.v1.business-intelligence.calculated-measures.update` | `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/calculated-measures/{id}` | `api.v1.business-intelligence.calculated-measures.destroy` | `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/dashboards` | `api.v1.business-intelligence.dashboards.index` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/dashboards` | `api.v1.business-intelligence.dashboards.store` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/dashboards/{dashboardId}/widgets` | `api.v1.business-intelligence.widgets.store` | `Modules\BusinessIntelligence\Http\Controllers\WidgetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/dashboards/{id}` | `api.v1.business-intelligence.dashboards.show` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `PUT` | `/api/v1/business-intelligence/dashboards/{id}` | `api.v1.business-intelligence.dashboards.update` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/dashboards/{id}` | `api.v1.business-intelligence.dashboards.destroy` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/dashboards/{id}/data` | `api.v1.business-intelligence.dashboards.data` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@data` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `PUT` | `/api/v1/business-intelligence/dashboards/{id}/layout` | `api.v1.business-intelligence.dashboards.layout` | `Modules\BusinessIntelligence\Http\Controllers\DashboardController@layout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/datasets` | `api.v1.business-intelligence.datasets.index` | `Modules\BusinessIntelligence\Http\Controllers\CatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/datasets/{dataset}` | `api.v1.business-intelligence.datasets.show` | `Modules\BusinessIntelligence\Http\Controllers\CatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/explorer/run` | `api.v1.business-intelligence.explorer.run` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@explore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/members` | `api.v1.business-intelligence.members.index` | `Modules\BusinessIntelligence\Http\Controllers\ShareController@members` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/overview` | `api.v1.business-intelligence.overview` | `Modules\BusinessIntelligence\Http\Controllers\OverviewController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/saved-queries` | `api.v1.business-intelligence.saved-queries.index` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/saved-queries` | `api.v1.business-intelligence.saved-queries.store` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/saved-queries/{id}` | `api.v1.business-intelligence.saved-queries.show` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `PUT` | `/api/v1/business-intelligence/saved-queries/{id}` | `api.v1.business-intelligence.saved-queries.update` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/saved-queries/{id}` | `api.v1.business-intelligence.saved-queries.destroy` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/saved-queries/{id}/run` | `api.v1.business-intelligence.saved-queries.run` | `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/shares` | `api.v1.business-intelligence.shares.index` | `Modules\BusinessIntelligence\Http\Controllers\ShareController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/shares` | `api.v1.business-intelligence.shares.store` | `Modules\BusinessIntelligence\Http\Controllers\ShareController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/shares/{id}` | `api.v1.business-intelligence.shares.destroy` | `Modules\BusinessIntelligence\Http\Controllers\ShareController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/snapshots` | `api.v1.business-intelligence.snapshots.index` | `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `POST` | `/api/v1/business-intelligence/snapshots` | `api.v1.business-intelligence.snapshots.store` | `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/snapshots/{id}` | `api.v1.business-intelligence.snapshots.show` | `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/snapshots/{id}` | `api.v1.business-intelligence.snapshots.destroy` | `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/snapshots/{id}/compare` | `api.v1.business-intelligence.snapshots.compare` | `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@compare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `PUT` | `/api/v1/business-intelligence/widgets/{id}` | `api.v1.business-intelligence.widgets.update` | `Modules\BusinessIntelligence\Http\Controllers\WidgetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `DELETE` | `/api/v1/business-intelligence/widgets/{id}` | `api.v1.business-intelligence.widgets.destroy` | `Modules\BusinessIntelligence\Http\Controllers\WidgetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |
| `GET|HEAD` | `/api/v1/business-intelligence/widgets/{id}/data` | `api.v1.business-intelligence.widgets.data` | `Modules\BusinessIntelligence\Http\Controllers\WidgetController@data` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/business-intelligence/calculated-measures`

- **Route Name**: `api.v1.business-intelligence.calculated-measures.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `dataset`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\CalculatedMeasureResource`
  - `id`: `$this->id`
  - `dataset`: `$this->dataset`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `formula`: `$this->formula`
  - `unit`: `$this->unit`
  - `scale`: `$this->scale`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BiCalculatedMeasure::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/calculated-measures`

- **Route Name**: `api.v1.business-intelligence.calculated-measures.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\CalculatedMeasureRequest`
  - **Regole**:
    - `label`: `['sometimes', 'string', 'max:120']`
    - `formula`: `['sometimes', 'string', 'max:500']`
    - `unit`: `['sometimes', Rule::in($units)]`
    - `scale`: `['sometimes', 'integer', 'min:0', 'max:6']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\CalculatedMeasureResource`
  - `id`: `$this->id`
  - `dataset`: `$this->dataset`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `formula`: `$this->formula`
  - `unit`: `$this->unit`
  - `scale`: `$this->scale`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BiCalculatedMeasure::class`
- **Service / Action Calls**: `$this->measures->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/calculated-measures/{id}`

- **Route Name**: `api.v1.business-intelligence.calculated-measures.show`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\CalculatedMeasureResource`
  - `id`: `$this->id`
  - `dataset`: `$this->dataset`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `formula`: `$this->formula`
  - `unit`: `$this->unit`
  - `scale`: `$this->scale`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $measure`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/business-intelligence/calculated-measures/{id}`

- **Route Name**: `api.v1.business-intelligence.calculated-measures.update`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\CalculatedMeasureRequest`
  - **Regole**:
    - `label`: `['sometimes', 'string', 'max:120']`
    - `formula`: `['sometimes', 'string', 'max:500']`
    - `unit`: `['sometimes', Rule::in($units)]`
    - `scale`: `['sometimes', 'integer', 'min:0', 'max:6']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\CalculatedMeasureResource`
  - `id`: `$this->id`
  - `dataset`: `$this->dataset`
  - `key`: `$this->key`
  - `label`: `$this->label`
  - `formula`: `$this->formula`
  - `unit`: `$this->unit`
  - `scale`: `$this->scale`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $measure`
- **Service / Action Calls**: `$this->measures->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/calculated-measures/{id}`

- **Route Name**: `api.v1.business-intelligence.calculated-measures.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CalculatedMeasureController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $measure`
- **Service / Action Calls**: `$this->measures->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/dashboards`

- **Route Name**: `api.v1.business-intelligence.dashboards.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\DashboardResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === (string) $request->user()?->id`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `visibility`: `$this->visibility`
  - `filters`: `$this->filters ?? (object) []`
  - `widgets`: `WidgetResource::collection($this->whenLoaded('widgets'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\BusinessIntelligence\Http\Resources\WidgetResource`**:
    - `id`: `$this->id`
    - `dashboard_id`: `$this->dashboard_id`
    - `saved_query_id`: `$this->saved_query_id`
    - `title`: `$this->title`
    - `widget_type`: `$this->widget_type`
    - `dataset`: `$this->dataset`
    - `spec`: `$this->spec`
    - `calculated_measures`: `$this->calculated_measures ?? []`
    - `config`: `$this->config ?? (object) []`
    - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BiDashboard::class`
- **Eager Loading (`with`/`load`)**: `'owner:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/dashboards`

- **Route Name**: `api.v1.business-intelligence.dashboards.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\DashboardRequest`
  - **Regole**:
    - `description`: `['nullable', 'string', 'max:2000']`
    - `visibility`: `['sometimes', Rule::in([BiSavedQuery::Private, BiSavedQuery::Company])]`
    - `filters`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\DashboardResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === (string) $request->user()?->id`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `visibility`: `$this->visibility`
  - `filters`: `$this->filters ?? (object) []`
  - `widgets`: `WidgetResource::collection($this->whenLoaded('widgets'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\BusinessIntelligence\Http\Resources\WidgetResource`**:
    - `id`: `$this->id`
    - `dashboard_id`: `$this->dashboard_id`
    - `saved_query_id`: `$this->saved_query_id`
    - `title`: `$this->title`
    - `widget_type`: `$this->widget_type`
    - `dataset`: `$this->dataset`
    - `spec`: `$this->spec`
    - `calculated_measures`: `$this->calculated_measures ?? []`
    - `config`: `$this->config ?? (object) []`
    - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BiDashboard::class`
- **Eager Loading (`with`/`load`)**: `'widgets'`
- **Service / Action Calls**: `$this->dashboards->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/dashboards/{dashboardId}/widgets`

- **Route Name**: `api.v1.business-intelligence.widgets.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\WidgetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `dashboardId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\WidgetRequest`
  - **Regole**:
    - `saved_query_id`: `['nullable', 'uuid', $this->ownRow('bi_saved_queries')]`
    - `dataset`: `['nullable', 'string', 'regex:/^[a-z][a-z0-9_]{0,39}$/']`
    - `spec`: `['nullable', 'array']`
    - `calculated_measures`: `['nullable', 'array', 'max:8']`
    - `calculated_measures.*`: `['string', 'max:41']`
    - `config`: `['nullable', 'array']`
    - `config.drill_path`: `['nullable', 'array', 'max:6']`
    - `config.drill_path.*`: `['string', 'max:41']`
    - `layout`: `['nullable', 'array']`
    - `layout.x`: `['nullable', 'integer', 'min:0', 'max:11']`
    - `layout.y`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `layout.w`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `layout.h`: `['nullable', 'integer', 'min:1', 'max:40']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\WidgetResource`
  - `id`: `$this->id`
  - `dashboard_id`: `$this->dashboard_id`
  - `saved_query_id`: `$this->saved_query_id`
  - `title`: `$this->title`
  - `widget_type`: `$this->widget_type`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `config`: `$this->config ?? (object) []`
  - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dashboard`
- **Service / Action Calls**: `$this->dashboards->addWidget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/dashboards/{id}`

- **Route Name**: `api.v1.business-intelligence.dashboards.show`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\DashboardResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === (string) $request->user()?->id`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `visibility`: `$this->visibility`
  - `filters`: `$this->filters ?? (object) []`
  - `widgets`: `WidgetResource::collection($this->whenLoaded('widgets'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\BusinessIntelligence\Http\Resources\WidgetResource`**:
    - `id`: `$this->id`
    - `dashboard_id`: `$this->dashboard_id`
    - `saved_query_id`: `$this->saved_query_id`
    - `title`: `$this->title`
    - `widget_type`: `$this->widget_type`
    - `dataset`: `$this->dataset`
    - `spec`: `$this->spec`
    - `calculated_measures`: `$this->calculated_measures ?? []`
    - `config`: `$this->config ?? (object) []`
    - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dashboard`
- **Eager Loading (`with`/`load`)**: `['widgets', 'owner:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/business-intelligence/dashboards/{id}`

- **Route Name**: `api.v1.business-intelligence.dashboards.update`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\DashboardRequest`
  - **Regole**:
    - `description`: `['nullable', 'string', 'max:2000']`
    - `visibility`: `['sometimes', Rule::in([BiSavedQuery::Private, BiSavedQuery::Company])]`
    - `filters`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\DashboardResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === (string) $request->user()?->id`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `visibility`: `$this->visibility`
  - `filters`: `$this->filters ?? (object) []`
  - `widgets`: `WidgetResource::collection($this->whenLoaded('widgets'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\BusinessIntelligence\Http\Resources\WidgetResource`**:
    - `id`: `$this->id`
    - `dashboard_id`: `$this->dashboard_id`
    - `saved_query_id`: `$this->saved_query_id`
    - `title`: `$this->title`
    - `widget_type`: `$this->widget_type`
    - `dataset`: `$this->dataset`
    - `spec`: `$this->spec`
    - `calculated_measures`: `$this->calculated_measures ?? []`
    - `config`: `$this->config ?? (object) []`
    - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dashboard`
- **Eager Loading (`with`/`load`)**: `'widgets'`
- **Service / Action Calls**: `$this->dashboards->update()`, `$this->sharing->syncVisibility()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/dashboards/{id}`

- **Route Name**: `api.v1.business-intelligence.dashboards.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $dashboard`
- **Service / Action Calls**: `$this->sharing->purge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/dashboards/{id}/data`

- **Route Name**: `api.v1.business-intelligence.dashboards.data`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@data`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\DashboardDataRequest`
  - **Regole**:
    - `drill`: `['nullable', 'array', 'max:6']`
    - `drill.*`: `['array']`
    - `drill.*.dimension`: `['required', 'string', 'max:41']`
    - `drill.*.value`: `['nullable']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboards->data($dashboard, $this->currentUser(), $request->safe()->only(['period', 'filters']))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dashboard`
- **Service / Action Calls**: `$this->dashboards->data()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/business-intelligence/dashboards/{id}/layout`

- **Route Name**: `api.v1.business-intelligence.dashboards.layout`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\DashboardController@layout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\LayoutRequest`
  - **Regole**:
    - `layout`: `['required', 'array', 'min:1', 'max:30']`
    - `layout.*.id`: `['required', 'uuid', 'distinct', $this->ownRow('bi_dashboard_widgets')]`
    - `layout.*.x`: `['required', 'integer', 'min:0', 'max:11']`
    - `layout.*.y`: `['required', 'integer', 'min:0', 'max:1000']`
    - `layout.*.w`: `['required', 'integer', 'min:1', 'max:12']`
    - `layout.*.h`: `['required', 'integer', 'min:1', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\DashboardResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === (string) $request->user()?->id`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `visibility`: `$this->visibility`
  - `filters`: `$this->filters ?? (object) []`
  - `widgets`: `WidgetResource::collection($this->whenLoaded('widgets'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\BusinessIntelligence\Http\Resources\WidgetResource`**:
    - `id`: `$this->id`
    - `dashboard_id`: `$this->dashboard_id`
    - `saved_query_id`: `$this->saved_query_id`
    - `title`: `$this->title`
    - `widget_type`: `$this->widget_type`
    - `dataset`: `$this->dataset`
    - `spec`: `$this->spec`
    - `calculated_measures`: `$this->calculated_measures ?? []`
    - `config`: `$this->config ?? (object) []`
    - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $dashboard`
- **Eager Loading (`with`/`load`)**: `'widgets'`
- **Service / Action Calls**: `$this->dashboards->relayout()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/datasets`

- **Route Name**: `api.v1.business-intelligence.datasets.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $datasets])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->readableBy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/datasets/{dataset}`

- **Route Name**: `api.v1.business-intelligence.datasets.show`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\CatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `dataset`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->describe($dataset, BiCalculatedMeasure::query()->where('dataset', $dataset->key)->orderBy('key')->get()->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalog->find()`, `$this->engine->datasetFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/explorer/run`

- **Route Name**: `api.v1.business-intelligence.explorer.run`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@explore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\AdHocQueryRequest`
  - **Regole**:
    - `dataset`: `['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,39}$/']`
    - `spec`: `['required', 'array']`
    - `calculated_measures`: `['nullable', 'array', 'max:8']`
    - `calculated_measures.*`: `['string', 'max:41']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->queries->runAdHoc((string) $data['dataset'], (array) $data['spec'], array_values((array) ($data['calculated_measures'] ?? [])), $pivot, $this->currentUser())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BiSavedQuery::class`
- **Service / Action Calls**: `$this->queries->runAdHoc()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/members`

- **Route Name**: `api.v1.business-intelligence.members.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\ShareController@members`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $members])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/overview`

- **Route Name**: `api.v1.business-intelligence.overview`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\OverviewController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['dashboards' => BiDashboard::query()->visibleTo($user)->count(), 'saved_queries' => (clone $queries)->count(), 'scheduled_queries' => (clone $queries)->whereNotNull('snapshot_frequency')->count(), 'calculated_measures' => BiCalculatedMeasure::query()->count(), 'recent_dashboards' => BiDashboard::query()->visibleTo($user)->orderByDesc('updated_at')->limit(5)->get(['id', 'name', 'updated_at'])->map(static fn(BiDashboard $dashboard): array => ['id' => $dashboard->id, 'name' => $dashboard->name, 'updated_at' => $dashboard->updated_at?->toIso8601String()])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BiDashboard::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/saved-queries`

- **Route Name**: `api.v1.business-intelligence.saved-queries.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `dataset`: `['nullable', 'string', 'max:40']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SavedQueryResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === $userId`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `pivot`: `$this->pivot`
  - `visibility`: `$this->visibility`
  - `snapshot_frequency`: `$this->snapshot_frequency`
  - `next_snapshot_on`: `$this->next_snapshot_on?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', BiSavedQuery::class`
- **Eager Loading (`with`/`load`)**: `'owner:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/saved-queries`

- **Route Name**: `api.v1.business-intelligence.saved-queries.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\SavedQueryRequest`
  - **Regole**:
    - `description`: `['nullable', 'string', 'max:2000']`
    - `calculated_measures`: `['nullable', 'array', 'max:8']`
    - `calculated_measures.*`: `['string', 'max:41']`
    - `visibility`: `['sometimes', Rule::in([BiSavedQuery::Private, BiSavedQuery::Company])]`
    - `snapshot_frequency`: `['nullable', Rule::in(BiSavedQuery::SnapshotFrequencies)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SavedQueryResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === $userId`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `pivot`: `$this->pivot`
  - `visibility`: `$this->visibility`
  - `snapshot_frequency`: `$this->snapshot_frequency`
  - `next_snapshot_on`: `$this->next_snapshot_on?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', BiSavedQuery::class`
- **Service / Action Calls**: `$this->queries->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/saved-queries/{id}`

- **Route Name**: `api.v1.business-intelligence.saved-queries.show`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SavedQueryResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === $userId`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `pivot`: `$this->pivot`
  - `visibility`: `$this->visibility`
  - `snapshot_frequency`: `$this->snapshot_frequency`
  - `next_snapshot_on`: `$this->next_snapshot_on?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $query`
- **Eager Loading (`with`/`load`)**: `'owner:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/business-intelligence/saved-queries/{id}`

- **Route Name**: `api.v1.business-intelligence.saved-queries.update`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\SavedQueryRequest`
  - **Regole**:
    - `description`: `['nullable', 'string', 'max:2000']`
    - `calculated_measures`: `['nullable', 'array', 'max:8']`
    - `calculated_measures.*`: `['string', 'max:41']`
    - `visibility`: `['sometimes', Rule::in([BiSavedQuery::Private, BiSavedQuery::Company])]`
    - `snapshot_frequency`: `['nullable', Rule::in(BiSavedQuery::SnapshotFrequencies)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SavedQueryResource`
  - `id`: `$this->id`
  - `owner_id`: `$this->owner_id`
  - `owner_name`: `$this->whenLoaded('owner', fn(): ?string => $this->owner?->name)`
  - `is_owner`: `(string) $this->owner_id === $userId`
  - `can_edit`: `(bool) $request->user()?->can('update', $this->resource)`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `pivot`: `$this->pivot`
  - `visibility`: `$this->visibility`
  - `snapshot_frequency`: `$this->snapshot_frequency`
  - `next_snapshot_on`: `$this->next_snapshot_on?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $query`
- **Service / Action Calls**: `$this->queries->update()`, `$this->sharing->syncVisibility()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/saved-queries/{id}`

- **Route Name**: `api.v1.business-intelligence.saved-queries.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $query`
- **Service / Action Calls**: `$this->sharing->purge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/saved-queries/{id}/run`

- **Route Name**: `api.v1.business-intelligence.saved-queries.run`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SavedQueryController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->queries->run($query, $this->currentUser())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $query`
- **Service / Action Calls**: `$this->queries->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/shares`

- **Route Name**: `api.v1.business-intelligence.shares.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\ShareController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `resource_type`: `['required', Rule::in(BiShare::ResourceTypes)]`
  - `resource_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\ShareResource`
  - `id`: `$this->id`
  - `resource_type`: `$this->resource_type`
  - `resource_id`: `$this->resource_id`
  - `user_id`: `$this->user_id`
  - `user_name`: `$this->whenLoaded('user', fn(): ?string => $this->user?->name)`
  - `permission`: `$this->permission`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'share', $resource`
- **Eager Loading (`with`/`load`)**: `'user:id,name'`
- **Service / Action Calls**: `$this->sharing->resource()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/shares`

- **Route Name**: `api.v1.business-intelligence.shares.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\ShareController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\ShareRequest`
  - **Regole**:
    - `resource_type`: `['required', Rule::in(BiShare::ResourceTypes)]`
    - `resource_id`: `['required', 'uuid']`
    - `user_id`: `['required', 'uuid']`
    - `permission`: `['required', Rule::in(BiShare::Permissions)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\ShareResource`
  - `id`: `$this->id`
  - `resource_type`: `$this->resource_type`
  - `resource_id`: `$this->resource_id`
  - `user_id`: `$this->user_id`
  - `user_name`: `$this->whenLoaded('user', fn(): ?string => $this->user?->name)`
  - `permission`: `$this->permission`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'share', $resource`
- **Eager Loading (`with`/`load`)**: `'user:id,name'`
- **Service / Action Calls**: `$this->sharing->resource()`, `$this->sharing->share()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/shares/{id}`

- **Route Name**: `api.v1.business-intelligence.shares.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\ShareController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'share', $this->sharing->resource($share->resource_type, $share->resource_id`
- **Service / Action Calls**: `$this->sharing->resource()`, `$this->sharing->unshare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/snapshots`

- **Route Name**: `api.v1.business-intelligence.snapshots.index`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `source_type`: `['required', Rule::in([BiSnapshot::SavedQuery, BiSnapshot::Dashboard])]`
  - `source_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SnapshotResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `taken_by`: `$this->taken_by`
  - `taken_on`: `$this->taken_on->toDateString()`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `error`: `$this->error`
  - `row_count`: `$this->row_count`
  - `payload`: `$this->when(array_key_exists('payload', $this->resource->getAttributes()), fn(): mixed => $this->payload)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->source($filters['source_type'], $filters['source_id']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/business-intelligence/snapshots`

- **Route Name**: `api.v1.business-intelligence.snapshots.store`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `source_type`: `['required', Rule::in([BiSnapshot::SavedQuery, BiSnapshot::Dashboard])]`
  - `source_id`: `['required', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SnapshotResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `taken_by`: `$this->taken_by`
  - `taken_on`: `$this->taken_on->toDateString()`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `error`: `$this->error`
  - `row_count`: `$this->row_count`
  - `payload`: `$this->when(array_key_exists('payload', $this->resource->getAttributes()), fn(): mixed => $this->payload)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $source`
- **Service / Action Calls**: `$this->snapshots->takeForQuery()`, `$this->snapshots->takeForDashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/snapshots/{id}`

- **Route Name**: `api.v1.business-intelligence.snapshots.show`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\SnapshotResource`
  - `id`: `$this->id`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `taken_by`: `$this->taken_by`
  - `taken_on`: `$this->taken_on->toDateString()`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `error`: `$this->error`
  - `row_count`: `$this->row_count`
  - `payload`: `$this->when(array_key_exists('payload', $this->resource->getAttributes()), fn(): mixed => $this->payload)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $this->source($snapshot->source_type, $snapshot->source_id`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/snapshots/{id}`

- **Route Name**: `api.v1.business-intelligence.snapshots.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $snapshot`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/snapshots/{id}/compare`

- **Route Name**: `api.v1.business-intelligence.snapshots.compare`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\SnapshotController@compare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->snapshots->compareWithCurrent($snapshot, $query, $this->currentUser())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $query`
- **Service / Action Calls**: `$this->snapshots->compareWithCurrent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/business-intelligence/widgets/{id}`

- **Route Name**: `api.v1.business-intelligence.widgets.update`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\WidgetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\WidgetRequest`
  - **Regole**:
    - `saved_query_id`: `['nullable', 'uuid', $this->ownRow('bi_saved_queries')]`
    - `dataset`: `['nullable', 'string', 'regex:/^[a-z][a-z0-9_]{0,39}$/']`
    - `spec`: `['nullable', 'array']`
    - `calculated_measures`: `['nullable', 'array', 'max:8']`
    - `calculated_measures.*`: `['string', 'max:41']`
    - `config`: `['nullable', 'array']`
    - `config.drill_path`: `['nullable', 'array', 'max:6']`
    - `config.drill_path.*`: `['string', 'max:41']`
    - `layout`: `['nullable', 'array']`
    - `layout.x`: `['nullable', 'integer', 'min:0', 'max:11']`
    - `layout.y`: `['nullable', 'integer', 'min:0', 'max:1000']`
    - `layout.w`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `layout.h`: `['nullable', 'integer', 'min:1', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\BusinessIntelligence\Http\Resources\WidgetResource`
  - `id`: `$this->id`
  - `dashboard_id`: `$this->dashboard_id`
  - `saved_query_id`: `$this->saved_query_id`
  - `title`: `$this->title`
  - `widget_type`: `$this->widget_type`
  - `dataset`: `$this->dataset`
  - `spec`: `$this->spec`
  - `calculated_measures`: `$this->calculated_measures ?? []`
  - `config`: `$this->config ?? (object) []`
  - `layout`: `$this->rectangle()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $widget->dashboard`
- **Service / Action Calls**: `$this->dashboards->updateWidget()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/business-intelligence/widgets/{id}`

- **Route Name**: `api.v1.business-intelligence.widgets.destroy`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\WidgetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $widget->dashboard`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/business-intelligence/widgets/{id}/data`

- **Route Name**: `api.v1.business-intelligence.widgets.data`
- **Action**: `Modules\BusinessIntelligence\Http\Controllers\WidgetController@data`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:business_intelligence`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\BusinessIntelligence\Http\Requests\DashboardDataRequest`
  - **Regole**:
    - `drill`: `['nullable', 'array', 'max:6']`
    - `drill.*`: `['array']`
    - `drill.*.dimension`: `['required', 'string', 'max:41']`
    - `drill.*.value`: `['nullable']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['widget_id' => $widget->id, 'status' => 'ok', 'error' => null, ...$this->dashboards->widgetData($dashboard, $widget, $this->currentUser(), $request->safe()->only(['period', 'filters', 'drill']))]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $dashboard`
- **Service / Action Calls**: `$this->dashboards->widgetData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

