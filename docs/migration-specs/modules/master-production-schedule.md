# Modulo: MASTER PRODUCTION SCHEDULE

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PATCH` | `/api/v1/mps/buckets/{id}` | `mps.buckets.update` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateCell` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `PATCH` | `/api/v1/mps/buckets/{id}/override` | `mps.buckets.override` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@overrideCell` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_release` |
| `GET|HEAD` | `/api/v1/mps/horizons` | `mps.horizons.index` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@horizons` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `POST` | `/api/v1/mps/horizons` | `mps.horizons.store` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@storeHorizon` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `PUT` | `/api/v1/mps/horizons/{id}` | `mps.horizons.update` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateHorizon` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `POST` | `/api/v1/mps/horizons/{id}/import` | `mps.horizons.import` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `GET|HEAD` | `/api/v1/mps/horizons/{id}/matrix` | `mps.horizons.matrix` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `GET|HEAD` | `/api/v1/mps/horizons/{id}/rccp` | `mps.horizons.rccp` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@rccp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `POST` | `/api/v1/mps/horizons/{id}/recalculate` | `mps.horizons.recalculate` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@recalculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `POST` | `/api/v1/mps/horizons/{id}/release` | `mps.horizons.release` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_release` |
| `GET|HEAD` | `/api/v1/mps/horizons/{id}/release-validation` | `mps.horizons.release-validation` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@releaseValidation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `POST` | `/api/v1/mps/horizons/{id}/schedules` | `mps.schedules.store` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@storeSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `PUT` | `/api/v1/mps/schedules/{id}` | `mps.schedules.update` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |
| `DELETE` | `/api/v1/mps/schedules/{id}` | `mps.schedules.destroy` | `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@destroySchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PATCH /api/v1/mps/buckets/{id}`

- **Route Name**: `mps.buckets.update`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateCell`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\UpdateMpsCellRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `field`: `['required', Rule::enum(MpsCellField::class)]`
    - `value`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `locked`: `['sometimes', 'boolean']`
    - `management_override`: `['sometimes', 'boolean']`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/mps/buckets/{id}/override`

- **Route Name**: `mps.buckets.override`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@overrideCell`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_release`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\UpdateMpsCellRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `field`: `['required', Rule::enum(MpsCellField::class)]`
    - `value`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `locked`: `['sometimes', 'boolean']`
    - `management_override`: `['sometimes', 'boolean']`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mps/horizons`

- **Route Name**: `mps.horizons.index`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@horizons`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsHorizonResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `anchor_date`: `$this->anchor_date->toDateString()`
  - `bucket_granularity`: `$this->bucket_granularity->value`
  - `frozen_time_fence_days`: `$this->frozen_time_fence_days`
  - `slushy_time_fence_days`: `$this->slushy_time_fence_days`
  - `liquid_time_fence_days`: `$this->liquid_time_fence_days`
  - `net_demand_consumption_rule`: `$this->net_demand_consumption_rule->value`
  - `consumption_backward_buckets`: `$this->consumption_backward_buckets`
  - `consumption_forward_buckets`: `$this->consumption_forward_buckets`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `last_import_at`: `$this->last_import_at?->toIso8601String()`
  - `last_recalculated_at`: `$this->last_recalculated_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `schedules_count`: `$this->whenCounted('schedules')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mps/horizons`

- **Route Name**: `mps.horizons.store`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@storeHorizon`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsHorizonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48']`
    - `name`: `['required', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`
    - `horizon_start`: `['required', 'date']`
    - `horizon_end`: `['nullable', 'date', 'after_or_equal:horizon_start']`
    - `anchor_date`: `['required', 'date']`
    - `bucket_granularity`: `['required', Rule::enum(BucketGranularity::class)]`
    - `frozen_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `slushy_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `liquid_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `net_demand_consumption_rule`: `['required', Rule::enum(NetDemandConsumptionRule::class)]`
    - `consumption_backward_buckets`: `['sometimes', 'integer', 'min:0', 'max:12']`
    - `consumption_forward_buckets`: `['sometimes', 'integer', 'min:0', 'max:12']`
    - `working_calendar_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsHorizonResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `anchor_date`: `$this->anchor_date->toDateString()`
  - `bucket_granularity`: `$this->bucket_granularity->value`
  - `frozen_time_fence_days`: `$this->frozen_time_fence_days`
  - `slushy_time_fence_days`: `$this->slushy_time_fence_days`
  - `liquid_time_fence_days`: `$this->liquid_time_fence_days`
  - `net_demand_consumption_rule`: `$this->net_demand_consumption_rule->value`
  - `consumption_backward_buckets`: `$this->consumption_backward_buckets`
  - `consumption_forward_buckets`: `$this->consumption_forward_buckets`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `last_import_at`: `$this->last_import_at?->toIso8601String()`
  - `last_recalculated_at`: `$this->last_recalculated_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `schedules_count`: `$this->whenCounted('schedules')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/mps/horizons/{id}`

- **Route Name**: `mps.horizons.update`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateHorizon`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsHorizonRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:48']`
    - `name`: `['required', 'string', 'max:160']`
    - `is_active`: `['sometimes', 'boolean']`
    - `horizon_start`: `['required', 'date']`
    - `horizon_end`: `['nullable', 'date', 'after_or_equal:horizon_start']`
    - `anchor_date`: `['required', 'date']`
    - `bucket_granularity`: `['required', Rule::enum(BucketGranularity::class)]`
    - `frozen_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `slushy_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `liquid_time_fence_days`: `['required', 'integer', 'min:0', 'max:3650']`
    - `net_demand_consumption_rule`: `['required', Rule::enum(NetDemandConsumptionRule::class)]`
    - `consumption_backward_buckets`: `['sometimes', 'integer', 'min:0', 'max:12']`
    - `consumption_forward_buckets`: `['sometimes', 'integer', 'min:0', 'max:12']`
    - `working_calendar_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsHorizonResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `is_active`: `$this->is_active`
  - `horizon_start`: `$this->horizon_start->toDateString()`
  - `horizon_end`: `$this->horizon_end->toDateString()`
  - `anchor_date`: `$this->anchor_date->toDateString()`
  - `bucket_granularity`: `$this->bucket_granularity->value`
  - `frozen_time_fence_days`: `$this->frozen_time_fence_days`
  - `slushy_time_fence_days`: `$this->slushy_time_fence_days`
  - `liquid_time_fence_days`: `$this->liquid_time_fence_days`
  - `net_demand_consumption_rule`: `$this->net_demand_consumption_rule->value`
  - `consumption_backward_buckets`: `$this->consumption_backward_buckets`
  - `consumption_forward_buckets`: `$this->consumption_forward_buckets`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `last_import_at`: `$this->last_import_at?->toIso8601String()`
  - `last_recalculated_at`: `$this->last_recalculated_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `schedules_count`: `$this->whenCounted('schedules')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mps/horizons/{id}/import`

- **Route Name**: `mps.horizons.import`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `source` (default: `ForecastSource::Auto->value`)
  - `sync_on_hand` (default: `true`)
  - `recalculate` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\ImportMpsDemandRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source`: `['sometimes', Rule::enum(ForecastSource::class)]`
    - `sync_on_hand`: `['sometimes', 'boolean']`
    - `recalculate`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new ImportDemandForecastIntoMpsCommand($this->tenantId(), $id, ForecastSource::from((string) $request->input('source', ForecastSource::Auto->value)), $request->boolean('sync_on_hand', true), $request->boolean('recalculate', true)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mps/horizons/{id}/matrix`

- **Route Name**: `mps.horizons.matrix`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `warehouse_id`
  - `search`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\MpsMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GetMpsMatrixGridQuery($this->tenantId(), $id, $request->filled('warehouse_id') ? (string) $request->input('warehouse_id') : null, $request->filled('search') ? (string) $request->input('search') : null))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mps/horizons/{id}/rccp`

- **Route Name**: `mps.horizons.rccp`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@rccp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetMpsRccpCapacitySummaryQuery($this->tenantId(), $id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mps/horizons/{id}/recalculate`

- **Route Name**: `mps.horizons.recalculate`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@recalculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new RecalculateMpsNettingAndPabCommand($this->tenantId(), $id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mps/horizons/{id}/release`

- **Route Name**: `mps.horizons.release`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_release`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `acknowledge_warnings`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\ReleaseMpsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `schedule_ids`: `['sometimes', 'array', 'max:500']`
    - `schedule_ids.*`: `['uuid', 'distinct']`
    - `acknowledge_warnings`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new FreezeAndReleaseMpsToMrpCommand($this->tenantId(), $id, $this->scheduleIds($request), $request->boolean('acknowledge_warnings'), $this->userId()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mps/horizons/{id}/release-validation`

- **Route Name**: `mps.horizons.release-validation`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@releaseValidation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\ReleaseMpsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `schedule_ids`: `['sometimes', 'array', 'max:500']`
    - `schedule_ids.*`: `['uuid', 'distinct']`
    - `acknowledge_warnings`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GetMpsReleaseValidationQuery($this->tenantId(), $id, $this->scheduleIds($request)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mps/horizons/{id}/schedules`

- **Route Name**: `mps.schedules.store`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@storeSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsItemScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mfg_item_id`: `['required', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `lot_sizing_policy`: `['required', Rule::enum(LotSizingPolicy::class)]`
    - `fixed_order_qty`: `['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,FixedOrderQty']`
    - `eoq_qty`: `['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,EconomicOrderQty_EOQ']`
    - `period_order_buckets`: `['nullable', 'integer', 'min:1', 'max:52']`
    - `minimum_order_qty`: `['nullable', 'numeric', 'min:0']`
    - `order_multiple_qty`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `safety_stock_qty`: `['nullable', 'numeric', 'min:0']`
    - `initial_on_hand_qty`: `['nullable', 'numeric', 'min:0']`
    - `sales_quota_share_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsItemScheduleResource`
  - `id`: `$this->id`
  - `horizon_id`: `$this->mps_planning_horizon_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `lot_sizing_policy`: `$this->lot_sizing_policy->value`
  - `fixed_order_qty`: `(float) $this->fixed_order_qty`
  - `eoq_qty`: `(float) $this->eoq_qty`
  - `period_order_buckets`: `$this->period_order_buckets`
  - `minimum_order_qty`: `(float) $this->minimum_order_qty`
  - `order_multiple_qty`: `(float) $this->order_multiple_qty`
  - `lead_time_days`: `$this->lead_time_days`
  - `safety_stock_qty`: `(float) $this->safety_stock_qty`
  - `initial_on_hand_qty`: `(float) $this->initial_on_hand_qty`
  - `net_demand_consumption_rule`: `$this->net_demand_consumption_rule?->value`
  - `sales_quota_share_pct`: `(float) $this->sales_quota_share_pct`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/mps/schedules/{id}`

- **Route Name**: `mps.schedules.update`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@updateSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MasterProductionSchedule\Presentation\Http\Requests\SaveMpsItemScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mfg_item_id`: `['required', 'uuid', Rule::exists('mfg_items', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `lot_sizing_policy`: `['required', Rule::enum(LotSizingPolicy::class)]`
    - `fixed_order_qty`: `['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,FixedOrderQty']`
    - `eoq_qty`: `['nullable', 'numeric', 'min:0', 'required_if:lot_sizing_policy,EconomicOrderQty_EOQ']`
    - `period_order_buckets`: `['nullable', 'integer', 'min:1', 'max:52']`
    - `minimum_order_qty`: `['nullable', 'numeric', 'min:0']`
    - `order_multiple_qty`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `safety_stock_qty`: `['nullable', 'numeric', 'min:0']`
    - `initial_on_hand_qty`: `['nullable', 'numeric', 'min:0']`
    - `sales_quota_share_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MasterProductionSchedule\Presentation\Http\Resources\MpsItemScheduleResource`
  - `id`: `$this->id`
  - `horizon_id`: `$this->mps_planning_horizon_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `lot_sizing_policy`: `$this->lot_sizing_policy->value`
  - `fixed_order_qty`: `(float) $this->fixed_order_qty`
  - `eoq_qty`: `(float) $this->eoq_qty`
  - `period_order_buckets`: `$this->period_order_buckets`
  - `minimum_order_qty`: `(float) $this->minimum_order_qty`
  - `order_multiple_qty`: `(float) $this->order_multiple_qty`
  - `lead_time_days`: `$this->lead_time_days`
  - `safety_stock_qty`: `(float) $this->safety_stock_qty`
  - `initial_on_hand_qty`: `(float) $this->initial_on_hand_qty`
  - `net_demand_consumption_rule`: `$this->net_demand_consumption_rule?->value`
  - `sales_quota_share_pct`: `(float) $this->sales_quota_share_pct`
  - `status`: `$this->status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/mps/schedules/{id}`

- **Route Name**: `mps.schedules.destroy`
- **Action**: `Modules\MasterProductionSchedule\Presentation\Http\Controllers\MpsController@destroySchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mps_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Item schedule removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

