# Modulo: MRP PLANNING

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/mrp/proposals` | `mrp.proposals.index` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@proposals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `POST` | `/api/v1/mrp/proposals/actions` | `mrp.proposals.actions` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@act` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_release` |
| `GET|HEAD` | `/api/v1/mrp/proposals/{id}/pegging` | `mrp.proposals.pegging` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@pegging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `GET|HEAD` | `/api/v1/mrp/runs` | `mrp.runs.index` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `POST` | `/api/v1/mrp/runs` | `mrp.runs.store` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `GET|HEAD` | `/api/v1/mrp/runs/{id}` | `mrp.runs.show` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `POST` | `/api/v1/mrp/runs/{id}/auto-level` | `mrp.runs.auto-level` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@autoLevel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `GET|HEAD` | `/api/v1/mrp/runs/{id}/gantt` | `mrp.runs.gantt` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@gantt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |
| `POST` | `/api/v1/mrp/schedule-blocks/{id}/reschedule` | `mrp.schedule-blocks.reschedule` | `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@reschedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/mrp/proposals`

- **Route Name**: `mrp.proposals.index`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@proposals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `run_id`
  - `proposal_type`
  - `status`
  - `exception_code`
  - `item_id`
  - `work_center_id`
  - `need_by_from`
  - `need_by_to`
  - `sort_by` (default: `'need_by_date'`)
  - `sort_direction` (default: `'asc'`)
  - `page` (default: `1`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\ListMrpProposalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `run_id`: `['nullable', 'uuid']`
    - `proposal_type`: `['nullable', Rule::enum(ProposalType::class)]`
    - `status`: `['nullable', Rule::enum(ProposalStatus::class)]`
    - `exception_code`: `['nullable', Rule::enum(ExceptionCode::class)]`
    - `item_id`: `['nullable', 'uuid']`
    - `work_center_id`: `['nullable', 'uuid']`
    - `need_by_from`: `['nullable', 'date']`
    - `need_by_to`: `['nullable', 'date', 'after_or_equal:need_by_from']`
    - `sort_by`: `['nullable', 'string', 'max:40']`
    - `sort_direction`: `['nullable', 'in:asc,desc']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpProposalResource`
  - `id`: `$proposal->id`
  - `mrp_run_id`: `$proposal->mrp_run_id`
  - `product_id`: `$proposal->product_id`
  - `mfg_item_id`: `$proposal->mfg_item_id`
  - `item_code`: `$proposal->relationLoaded('item') ? $proposal->item?->item_code : null`
  - `item_name`: `$proposal->relationLoaded('item') ? $proposal->item?->name : null`
  - `bom_version_id`: `$proposal->bom_version_id`
  - `work_center_id`: `$proposal->work_center_id`
  - `low_level_code`: `$proposal->low_level_code`
  - `proposal_type`: `$proposal->proposal_type->value`
  - `status`: `$proposal->status->value`
  - `gross_requirement_qty`: `$proposal->gross_requirement_qty`
  - `projected_on_hand_qty`: `$proposal->projected_on_hand_qty`
  - `net_requirement_qty`: `$proposal->net_requirement_qty`
  - `required_qty`: `$proposal->required_qty`
  - `suggested_order_qty`: `$proposal->suggested_order_qty`
  - `need_by_date`: `$proposal->need_by_date->toDateString()`
  - `release_order_by_date`: `$proposal->release_order_by_date->toDateString()`
  - `planned_start_at`: `$proposal->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$proposal->planned_end_at?->toIso8601String()`
  - `pegged_demand_source_ids`: `$proposal->pegged_demand_source_ids ?? []`
  - `exception_messages`: `$proposal->exception_messages ?? []`
  - `supply_reference`: `$proposal->supply_reference`
  - `firm_reference_type`: `$proposal->firm_reference_type`
  - `firm_reference_id`: `$proposal->firm_reference_id`
  - `firmed_at`: `$proposal->firmed_at?->toIso8601String()`
  - `released_at`: `$proposal->released_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mrp/proposals/actions`

- **Route Name**: `mrp.proposals.actions`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@act`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_release`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `proposal_ids`
  - `action`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\FirmReleaseProposalsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `proposal_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `proposal_ids.*`: `['required', 'uuid', 'distinct']`
    - `action`: `['required', Rule::enum(ReleaseAction::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpProposalResource`
  - `id`: `$proposal->id`
  - `mrp_run_id`: `$proposal->mrp_run_id`
  - `product_id`: `$proposal->product_id`
  - `mfg_item_id`: `$proposal->mfg_item_id`
  - `item_code`: `$proposal->relationLoaded('item') ? $proposal->item?->item_code : null`
  - `item_name`: `$proposal->relationLoaded('item') ? $proposal->item?->name : null`
  - `bom_version_id`: `$proposal->bom_version_id`
  - `work_center_id`: `$proposal->work_center_id`
  - `low_level_code`: `$proposal->low_level_code`
  - `proposal_type`: `$proposal->proposal_type->value`
  - `status`: `$proposal->status->value`
  - `gross_requirement_qty`: `$proposal->gross_requirement_qty`
  - `projected_on_hand_qty`: `$proposal->projected_on_hand_qty`
  - `net_requirement_qty`: `$proposal->net_requirement_qty`
  - `required_qty`: `$proposal->required_qty`
  - `suggested_order_qty`: `$proposal->suggested_order_qty`
  - `need_by_date`: `$proposal->need_by_date->toDateString()`
  - `release_order_by_date`: `$proposal->release_order_by_date->toDateString()`
  - `planned_start_at`: `$proposal->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$proposal->planned_end_at?->toIso8601String()`
  - `pegged_demand_source_ids`: `$proposal->pegged_demand_source_ids ?? []`
  - `exception_messages`: `$proposal->exception_messages ?? []`
  - `supply_reference`: `$proposal->supply_reference`
  - `firm_reference_type`: `$proposal->firm_reference_type`
  - `firm_reference_id`: `$proposal->firm_reference_id`
  - `firmed_at`: `$proposal->firmed_at?->toIso8601String()`
  - `released_at`: `$proposal->released_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mrp/proposals/{id}/pegging`

- **Route Name**: `mrp.proposals.pegging`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@pegging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetMrpPeggingTreeQuery($this->tenantId(), $id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mrp/runs`

- **Route Name**: `mrp.runs.index`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `page` (default: `1`)
  - `per_page` (default: `25`)
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\ListMrpRunsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(MrpRunStatus::class)]`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpRunResource`
  - `id`: `$run->id`
  - `run_code`: `$run->run_code`
  - `status`: `$run->status->value`
  - `run_mode`: `$run->run_mode->value`
  - `planning_horizon_days`: `$run->planning_horizon_days`
  - `capacity_scheduling_mode`: `$run->capacity_scheduling_mode->value`
  - `scheduling_direction`: `$run->scheduling_direction->value`
  - `include_cross_border_customs_lead_time`: `$run->include_cross_border_customs_lead_time`
  - `apply_supplier_shutdown_calendars`: `$run->apply_supplier_shutdown_calendars`
  - `started_at`: `$run->started_at?->toIso8601String()`
  - `completed_at`: `$run->completed_at?->toIso8601String()`
  - `execution_duration_ms`: `$run->execution_duration_ms`
  - `summary_metrics`: `$metrics`
  - `error_message`: `$run->error_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mrp/runs`

- **Route Name**: `mrp.runs.store`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `planning_horizon_days`
  - `run_mode` (default: `MrpRunMode::RegenerativeFull->value`)
  - `capacity_scheduling_mode` (default: `CapacitySchedulingMode::InfiniteCapacity->value`)
  - `scheduling_direction` (default: `SchedulingDirection::BackwardFromDueDate->value`)
  - `include_cross_border_customs_lead_time`
  - `apply_supplier_shutdown_calendars`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\ExecuteMrpRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `run_mode`: `['sometimes', Rule::enum(MrpRunMode::class)]`
    - `planning_horizon_days`: `['required', 'integer', 'min:1', 'max:730']`
    - `capacity_scheduling_mode`: `['sometimes', Rule::enum(CapacitySchedulingMode::class)]`
    - `scheduling_direction`: `['sometimes', Rule::enum(SchedulingDirection::class)]`
    - `include_cross_border_customs_lead_time`: `['sometimes', 'boolean']`
    - `apply_supplier_shutdown_calendars`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpRunResource`
  - `id`: `$run->id`
  - `run_code`: `$run->run_code`
  - `status`: `$run->status->value`
  - `run_mode`: `$run->run_mode->value`
  - `planning_horizon_days`: `$run->planning_horizon_days`
  - `capacity_scheduling_mode`: `$run->capacity_scheduling_mode->value`
  - `scheduling_direction`: `$run->scheduling_direction->value`
  - `include_cross_border_customs_lead_time`: `$run->include_cross_border_customs_lead_time`
  - `apply_supplier_shutdown_calendars`: `$run->apply_supplier_shutdown_calendars`
  - `started_at`: `$run->started_at?->toIso8601String()`
  - `completed_at`: `$run->completed_at?->toIso8601String()`
  - `execution_duration_ms`: `$run->execution_duration_ms`
  - `summary_metrics`: `$metrics`
  - `error_message`: `$run->error_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mrp/runs/{id}`

- **Route Name**: `mrp.runs.show`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpRunResource`
  - `id`: `$run->id`
  - `run_code`: `$run->run_code`
  - `status`: `$run->status->value`
  - `run_mode`: `$run->run_mode->value`
  - `planning_horizon_days`: `$run->planning_horizon_days`
  - `capacity_scheduling_mode`: `$run->capacity_scheduling_mode->value`
  - `scheduling_direction`: `$run->scheduling_direction->value`
  - `include_cross_border_customs_lead_time`: `$run->include_cross_border_customs_lead_time`
  - `apply_supplier_shutdown_calendars`: `$run->apply_supplier_shutdown_calendars`
  - `started_at`: `$run->started_at?->toIso8601String()`
  - `completed_at`: `$run->completed_at?->toIso8601String()`
  - `execution_duration_ms`: `$run->execution_duration_ms`
  - `summary_metrics`: `$metrics`
  - `error_message`: `$run->error_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mrp/runs/{id}/auto-level`

- **Route Name**: `mrp.runs.auto-level`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@autoLevel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `scheduling_direction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\AutoLevelCapacityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheduling_direction`: `['sometimes', Rule::enum(SchedulingDirection::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpRunResource`
  - `id`: `$run->id`
  - `run_code`: `$run->run_code`
  - `status`: `$run->status->value`
  - `run_mode`: `$run->run_mode->value`
  - `planning_horizon_days`: `$run->planning_horizon_days`
  - `capacity_scheduling_mode`: `$run->capacity_scheduling_mode->value`
  - `scheduling_direction`: `$run->scheduling_direction->value`
  - `include_cross_border_customs_lead_time`: `$run->include_cross_border_customs_lead_time`
  - `apply_supplier_shutdown_calendars`: `$run->apply_supplier_shutdown_calendars`
  - `started_at`: `$run->started_at?->toIso8601String()`
  - `completed_at`: `$run->completed_at?->toIso8601String()`
  - `execution_duration_ms`: `$run->execution_duration_ms`
  - `summary_metrics`: `$metrics`
  - `error_message`: `$run->error_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mrp/runs/{id}/gantt`

- **Route Name**: `mrp.runs.gantt`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@gantt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `work_center_ids` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\GanttScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `work_center_ids`: `['nullable', 'array', 'max:100']`
    - `work_center_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new GetGanttCapacityScheduleQuery($this->tenantId(), $id, CarbonImmutable::parse((string) $request->input('from')), CarbonImmutable::parse((string) $request->input('to')), array_values(array_map('strval', (array) $request->input('work_center_ids', [])))))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mrp/schedule-blocks/{id}/reschedule`

- **Route Name**: `mrp.schedule-blocks.reschedule`
- **Action**: `Modules\MrpPlanning\Presentation\Http\Controllers\MrpController@reschedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mrp_planning`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `start_date`
  - `end_date`
  - `work_center_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MrpPlanning\Presentation\Http\Requests\RescheduleBlockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `start_date`: `['nullable', 'date', 'required_without_all:end_date,work_center_id']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `work_center_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpScheduleBlockResource`
  - `id`: `$block->id`
  - `mrp_run_id`: `$block->mrp_run_id`
  - `proposal_id`: `$block->proposal_id`
  - `work_center_id`: `$block->work_center_id`
  - `original_work_center_id`: `$block->original_work_center_id`
  - `operation_sequence`: `$block->operation_sequence`
  - `start_date`: `$block->start_date->toDateString()`
  - `end_date`: `$block->end_date->toDateString()`
  - `minutes`: `$block->minutes`
  - `segments`: `$block->segments ?? []`
  - `is_manual`: `$block->is_manual`
- **JsonResource**: `Modules\MrpPlanning\Presentation\Http\Resources\MrpProposalResource`
  - `id`: `$proposal->id`
  - `mrp_run_id`: `$proposal->mrp_run_id`
  - `product_id`: `$proposal->product_id`
  - `mfg_item_id`: `$proposal->mfg_item_id`
  - `item_code`: `$proposal->relationLoaded('item') ? $proposal->item?->item_code : null`
  - `item_name`: `$proposal->relationLoaded('item') ? $proposal->item?->name : null`
  - `bom_version_id`: `$proposal->bom_version_id`
  - `work_center_id`: `$proposal->work_center_id`
  - `low_level_code`: `$proposal->low_level_code`
  - `proposal_type`: `$proposal->proposal_type->value`
  - `status`: `$proposal->status->value`
  - `gross_requirement_qty`: `$proposal->gross_requirement_qty`
  - `projected_on_hand_qty`: `$proposal->projected_on_hand_qty`
  - `net_requirement_qty`: `$proposal->net_requirement_qty`
  - `required_qty`: `$proposal->required_qty`
  - `suggested_order_qty`: `$proposal->suggested_order_qty`
  - `need_by_date`: `$proposal->need_by_date->toDateString()`
  - `release_order_by_date`: `$proposal->release_order_by_date->toDateString()`
  - `planned_start_at`: `$proposal->planned_start_at?->toIso8601String()`
  - `planned_end_at`: `$proposal->planned_end_at?->toIso8601String()`
  - `pegged_demand_source_ids`: `$proposal->pegged_demand_source_ids ?? []`
  - `exception_messages`: `$proposal->exception_messages ?? []`
  - `supply_reference`: `$proposal->supply_reference`
  - `firm_reference_type`: `$proposal->firm_reference_type`
  - `firm_reference_id`: `$proposal->firm_reference_id`
  - `firmed_at`: `$proposal->firmed_at?->toIso8601String()`
  - `released_at`: `$proposal->released_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

