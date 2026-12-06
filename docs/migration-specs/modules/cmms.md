# Modulo: CMMS

Totale endpoint: **49**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/cmms/assets` | `cmms.assets.index` | `Modules\Cmms\Http\Controllers\AssetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/assets` | `cmms.assets.store` | `Modules\Cmms\Http\Controllers\AssetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/assets/tree` | `cmms.assets.tree` | `Modules\Cmms\Http\Controllers\AssetController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/assets/{id}` | `cmms.assets.show` | `Modules\Cmms\Http\Controllers\AssetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `PUT` | `/api/v1/cmms/assets/{id}` | `cmms.assets.update` | `Modules\Cmms\Http\Controllers\AssetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `DELETE` | `/api/v1/cmms/assets/{id}` | `cmms.assets.destroy` | `Modules\Cmms\Http\Controllers\AssetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/assets/{id}/meter-readings` | `cmms.assets.readings.index` | `Modules\Cmms\Http\Controllers\AssetController@readings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/assets/{id}/meter-readings` | `cmms.assets.readings.store` | `Modules\Cmms\Http\Controllers\AssetController@storeReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/assets/{id}/move` | `cmms.assets.move` | `Modules\Cmms\Http\Controllers\AssetController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/assets/{id}/spare-parts` | `cmms.assets.spare-parts.index` | `Modules\Cmms\Http\Controllers\AssetController@spareParts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/assets/{id}/spare-parts` | `cmms.assets.spare-parts.store` | `Modules\Cmms\Http\Controllers\AssetController@storeSparePart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/assets/{id}/summary` | `cmms.assets.summary` | `Modules\Cmms\Http\Controllers\AssetController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/plans` | `cmms.plans.index` | `Modules\Cmms\Http\Controllers\PlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/plans` | `cmms.plans.store` | `Modules\Cmms\Http\Controllers\PlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/plans/calendar` | `cmms.plans.calendar` | `Modules\Cmms\Http\Controllers\PlanController@calendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/plans/evaluate` | `cmms.plans.evaluate` | `Modules\Cmms\Http\Controllers\PlanController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/plans/{id}` | `cmms.plans.show` | `Modules\Cmms\Http\Controllers\PlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `PUT` | `/api/v1/cmms/plans/{id}` | `cmms.plans.update` | `Modules\Cmms\Http\Controllers\PlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `DELETE` | `/api/v1/cmms/plans/{id}` | `cmms.plans.destroy` | `Modules\Cmms\Http\Controllers\PlanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/plans/{id}/generate` | `cmms.plans.generate` | `Modules\Cmms\Http\Controllers\PlanController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/reorder-requests` | `cmms.reorder-requests.index` | `Modules\Cmms\Http\Controllers\ReorderRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/reorder-requests` | `cmms.reorder-requests.store` | `Modules\Cmms\Http\Controllers\ReorderRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/reorder-requests/evaluate` | `cmms.reorder-requests.evaluate` | `Modules\Cmms\Http\Controllers\ReorderRequestController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/reorder-requests/{id}/approve` | `cmms.reorder-requests.approve` | `Modules\Cmms\Http\Controllers\ReorderRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/reorder-requests/{id}/reject` | `cmms.reorder-requests.reject` | `Modules\Cmms\Http\Controllers\ReorderRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/reports/costs` | `cmms.reports.costs` | `Modules\Cmms\Http\Controllers\ReportController@costs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/reports/dashboard` | `cmms.reports.dashboard` | `Modules\Cmms\Http\Controllers\ReportController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/reports/pareto` | `cmms.reports.pareto` | `Modules\Cmms\Http\Controllers\ReportController@pareto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/reports/reliability` | `cmms.reports.reliability` | `Modules\Cmms\Http\Controllers\ReportController@reliability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/spare-parts` | `cmms.spare-parts.index` | `Modules\Cmms\Http\Controllers\SparePartController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/spare-parts` | `cmms.spare-parts.store` | `Modules\Cmms\Http\Controllers\SparePartController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `PUT` | `/api/v1/cmms/spare-parts/{id}` | `cmms.spare-parts.update` | `Modules\Cmms\Http\Controllers\SparePartController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `DELETE` | `/api/v1/cmms/spare-parts/{id}` | `cmms.spare-parts.destroy` | `Modules\Cmms\Http\Controllers\SparePartController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/telemetry/readings` | `cmms.telemetry.ingest` | `Modules\Cmms\Http\Controllers\TelemetryController@ingest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/telemetry/readings/batch` | `cmms.telemetry.batch` | `Modules\Cmms\Http\Controllers\TelemetryController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/work-orders` | `cmms.work-orders.index` | `Modules\Cmms\Http\Controllers\WorkOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders` | `cmms.work-orders.store` | `Modules\Cmms\Http\Controllers\WorkOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/breakdown` | `cmms.work-orders.breakdown` | `Modules\Cmms\Http\Controllers\WorkOrderController@breakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `GET|HEAD` | `/api/v1/cmms/work-orders/{id}` | `cmms.work-orders.show` | `Modules\Cmms\Http\Controllers\WorkOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `PUT` | `/api/v1/cmms/work-orders/{id}` | `cmms.work-orders.update` | `Modules\Cmms\Http\Controllers\WorkOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `DELETE` | `/api/v1/cmms/work-orders/{id}` | `cmms.work-orders.destroy` | `Modules\Cmms\Http\Controllers\WorkOrderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/assign` | `cmms.work-orders.assign` | `Modules\Cmms\Http\Controllers\WorkOrderController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/parts` | `cmms.work-orders.parts.store` | `Modules\Cmms\Http\Controllers\WorkOrderController@addPart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/parts/{partId}/consume` | `cmms.work-orders.parts.consume` | `Modules\Cmms\Http\Controllers\WorkOrderController@consumePart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/tasks/{taskId}/result` | `cmms.work-orders.tasks.result` | `Modules\Cmms\Http\Controllers\WorkOrderController@taskResult` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/time-logs` | `cmms.work-orders.time-logs.store` | `Modules\Cmms\Http\Controllers\WorkOrderController@timeLog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/timer/start` | `cmms.work-orders.timer.start` | `Modules\Cmms\Http\Controllers\WorkOrderController@timerStart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/timer/stop` | `cmms.work-orders.timer.stop` | `Modules\Cmms\Http\Controllers\WorkOrderController@timerStop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |
| `POST` | `/api/v1/cmms/work-orders/{id}/transition` | `cmms.work-orders.transition` | `Modules\Cmms\Http\Controllers\WorkOrderController@transition` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/cmms/assets`

- **Route Name**: `cmms.assets.index`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/assets`

- **Route Name**: `cmms.assets.store`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `[$required, Rule::in(AssetLevel::values())]`
    - `code`: `[$required, 'string', 'max:60', Rule::unique('cmms_assets', 'code')->where('tenant_id', $tenantId)->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `manufacturer`: `['nullable', 'string', 'max:160']`
    - `model`: `['nullable', 'string', 'max:160']`
    - `manufacture_year`: `['nullable', 'integer', 'min:1800', 'max:2200']`
    - `installation_date`: `['nullable', 'date']`
    - `warranty_expires_at`: `['nullable', 'date']`
    - `criticality`: `['sometimes', Rule::in(Criticality::values())]`
    - `operational_status`: `['sometimes', Rule::in(OperationalStatus::values())]`
    - `location`: `['nullable', 'string', 'max:200']`
    - `department`: `['nullable', 'string', 'max:160']`
    - `specs`: `['nullable', 'array', 'max:100']`
    - `barcode`: `['nullable', 'string', 'max:120', Rule::unique('cmms_assets', 'barcode')->where('tenant_id', $tenantId)->ignore($id)]`
    - `meter_type`: `['nullable', Rule::in(MeterType::values())]`
    - `meter_unit`: `['nullable', 'string', 'max:30']`
    - `operating_hours_per_day`: `['sometimes', 'numeric', 'min:0', 'max:24']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `path`: `$this->path`
  - `depth`: `$this->depth`
  - `asset_level`: `$this->asset_level->value`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `manufacture_year`: `$this->manufacture_year`
  - `installation_date`: `$this->installation_date?->toDateString()`
  - `warranty_expires_at`: `$this->warranty_expires_at?->toDateString()`
  - `criticality`: `$this->criticality->value`
  - `operational_status`: `$this->operational_status->value`
  - `location`: `$this->location`
  - `department`: `$this->department`
  - `specs`: `$this->specs ?? (object) []`
  - `barcode`: `$this->barcode`
  - `meter_type`: `$this->meter_type?->value`
  - `meter_unit`: `$this->meter_unit`
  - `current_reading`: `$this->current_reading`
  - `last_reading_at`: `$this->last_reading_at?->toIso8601String()`
  - `operating_hours_per_day`: `$this->operating_hours_per_day`
  - `children_count`: `$this->whenCounted('children')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/assets/tree`

- **Route Name**: `cmms.assets.tree`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->tree($request->validated('root_id')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/assets/{id}`

- **Route Name**: `cmms.assets.show`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `path`: `$this->path`
  - `depth`: `$this->depth`
  - `asset_level`: `$this->asset_level->value`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `manufacture_year`: `$this->manufacture_year`
  - `installation_date`: `$this->installation_date?->toDateString()`
  - `warranty_expires_at`: `$this->warranty_expires_at?->toDateString()`
  - `criticality`: `$this->criticality->value`
  - `operational_status`: `$this->operational_status->value`
  - `location`: `$this->location`
  - `department`: `$this->department`
  - `specs`: `$this->specs ?? (object) []`
  - `barcode`: `$this->barcode`
  - `meter_type`: `$this->meter_type?->value`
  - `meter_unit`: `$this->meter_unit`
  - `current_reading`: `$this->current_reading`
  - `last_reading_at`: `$this->last_reading_at?->toIso8601String()`
  - `operating_hours_per_day`: `$this->operating_hours_per_day`
  - `children_count`: `$this->whenCounted('children')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/cmms/assets/{id}`

- **Route Name**: `cmms.assets.update`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `[$required, Rule::in(AssetLevel::values())]`
    - `code`: `[$required, 'string', 'max:60', Rule::unique('cmms_assets', 'code')->where('tenant_id', $tenantId)->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `manufacturer`: `['nullable', 'string', 'max:160']`
    - `model`: `['nullable', 'string', 'max:160']`
    - `manufacture_year`: `['nullable', 'integer', 'min:1800', 'max:2200']`
    - `installation_date`: `['nullable', 'date']`
    - `warranty_expires_at`: `['nullable', 'date']`
    - `criticality`: `['sometimes', Rule::in(Criticality::values())]`
    - `operational_status`: `['sometimes', Rule::in(OperationalStatus::values())]`
    - `location`: `['nullable', 'string', 'max:200']`
    - `department`: `['nullable', 'string', 'max:160']`
    - `specs`: `['nullable', 'array', 'max:100']`
    - `barcode`: `['nullable', 'string', 'max:120', Rule::unique('cmms_assets', 'barcode')->where('tenant_id', $tenantId)->ignore($id)]`
    - `meter_type`: `['nullable', Rule::in(MeterType::values())]`
    - `meter_unit`: `['nullable', 'string', 'max:30']`
    - `operating_hours_per_day`: `['sometimes', 'numeric', 'min:0', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `path`: `$this->path`
  - `depth`: `$this->depth`
  - `asset_level`: `$this->asset_level->value`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `manufacture_year`: `$this->manufacture_year`
  - `installation_date`: `$this->installation_date?->toDateString()`
  - `warranty_expires_at`: `$this->warranty_expires_at?->toDateString()`
  - `criticality`: `$this->criticality->value`
  - `operational_status`: `$this->operational_status->value`
  - `location`: `$this->location`
  - `department`: `$this->department`
  - `specs`: `$this->specs ?? (object) []`
  - `barcode`: `$this->barcode`
  - `meter_type`: `$this->meter_type?->value`
  - `meter_unit`: `$this->meter_unit`
  - `current_reading`: `$this->current_reading`
  - `last_reading_at`: `$this->last_reading_at?->toIso8601String()`
  - `operating_hours_per_day`: `$this->operating_hours_per_day`
  - `children_count`: `$this->whenCounted('children')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cmms/assets/{id}`

- **Route Name**: `cmms.assets.destroy`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('asset_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/assets/{id}/meter-readings`

- **Route Name**: `cmms.assets.readings.index`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@readings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/cmms/assets/{id}/meter-readings`

- **Route Name**: `cmms.assets.readings.store`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@storeReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\MeterReadingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reading_value`: `['required', 'numeric', 'min:0']`
    - `recorded_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\MeterReadingResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `reading_value`: `$this->reading_value`
  - `delta`: `$this->delta`
  - `source`: `$this->source->value`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`
  - `recorded_by`: `$this->recorded_by`
  - `external_ref`: `$this->external_ref`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/assets/{id}/move`

- **Route Name**: `cmms.assets.move`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\MoveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_id`: `['present', 'nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\AssetResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `path`: `$this->path`
  - `depth`: `$this->depth`
  - `asset_level`: `$this->asset_level->value`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `serial_number`: `$this->serial_number`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `manufacture_year`: `$this->manufacture_year`
  - `installation_date`: `$this->installation_date?->toDateString()`
  - `warranty_expires_at`: `$this->warranty_expires_at?->toDateString()`
  - `criticality`: `$this->criticality->value`
  - `operational_status`: `$this->operational_status->value`
  - `location`: `$this->location`
  - `department`: `$this->department`
  - `specs`: `$this->specs ?? (object) []`
  - `barcode`: `$this->barcode`
  - `meter_type`: `$this->meter_type?->value`
  - `meter_unit`: `$this->meter_unit`
  - `current_reading`: `$this->current_reading`
  - `last_reading_at`: `$this->last_reading_at?->toIso8601String()`
  - `operating_hours_per_day`: `$this->operating_hours_per_day`
  - `children_count`: `$this->whenCounted('children')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/assets/{id}/spare-parts`

- **Route Name**: `cmms.assets.spare-parts.index`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@spareParts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\SparePartResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `is_critical`: `$this->is_critical`
  - `recommended_quantity`: `$this->recommended_quantity`
  - `lead_time_days`: `$this->lead_time_days`
  - `reorder_point`: `$this->reorder_point`
  - `min_stock`: `$this->min_stock`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_quantity`: `$this->reorder_quantity`
  - `on_hand`: `$this->getAttribute('on_hand')`
  - `health`: `$this->getAttribute('health')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/assets/{id}/spare-parts`

- **Route Name**: `cmms.assets.spare-parts.store`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@storeSparePart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveSparePartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$creating && $this->route('id') === null ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `product_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)]`
    - `recommended_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `is_critical`: `['sometimes', 'boolean']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `reorder_point`: `['sometimes', 'numeric', 'min:0']`
    - `min_stock`: `['sometimes', 'numeric', 'min:0']`
    - `safety_stock`: `['sometimes', 'numeric', 'min:0']`
    - `reorder_quantity`: `['sometimes', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\SparePartResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `is_critical`: `$this->is_critical`
  - `recommended_quantity`: `$this->recommended_quantity`
  - `lead_time_days`: `$this->lead_time_days`
  - `reorder_point`: `$this->reorder_point`
  - `min_stock`: `$this->min_stock`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_quantity`: `$this->reorder_quantity`
  - `on_hand`: `$this->getAttribute('on_hand')`
  - `health`: `$this->getAttribute('health')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/assets/{id}/summary`

- **Route Name**: `cmms.assets.summary`
- **Action**: `Modules\Cmms\Http\Controllers\AssetController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `asset_id`: `['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `by`: `['nullable', Rule::in(['asset', 'cause'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($query->summary($asset, $from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/plans`

- **Route Name**: `cmms.plans.index`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/plans`

- **Route Name**: `cmms.plans.store`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SavePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('cmms_maintenance_plans', 'code')->where('tenant_id', $tenantId)->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `asset_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `trigger_type`: `[$required, Rule::in(TriggerType::values())]`
    - `time_interval`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `time_unit`: `['nullable', Rule::in(TimeUnit::values())]`
    - `usage_interval`: `['nullable', 'numeric', 'gt:0']`
    - `advance_notice_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `tolerance_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_minutes`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `required_skills`: `['nullable', 'array', 'max:50']`
    - `required_skills.*`: `['string', 'max:120']`
    - `safety_instructions`: `['nullable', 'string', 'max:5000']`
    - `loto_procedure`: `['nullable', 'string', 'max:5000']`
    - `priority`: `['sometimes', Rule::in(WorkOrderPriority::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `start_date`: `['nullable', 'date']`
    - `tasks`: `['sometimes', 'array', 'max:200']`
    - `tasks.*.title`: `['required', 'string', 'max:255']`
    - `tasks.*.description`: `['nullable', 'string', 'max:2000']`
    - `tasks.*.task_type`: `['required', Rule::in(TaskType::values())]`
    - `tasks.*.unit`: `['nullable', 'string', 'max:30']`
    - `tasks.*.min_value`: `['nullable', 'numeric']`
    - `tasks.*.max_value`: `['nullable', 'numeric', 'gte:tasks.*.min_value']`
    - `tasks.*.is_required`: `['sometimes', 'boolean']`
    - `parts`: `['sometimes', 'array', 'max:200']`
    - `parts.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `parts.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): array => ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name])`
  - `trigger_type`: `$this->trigger_type->value`
  - `time_interval`: `$this->time_interval`
  - `time_unit`: `$this->time_unit?->value`
  - `usage_interval`: `$this->usage_interval`
  - `advance_notice_days`: `$this->advance_notice_days`
  - `tolerance_days`: `$this->tolerance_days`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `required_skills`: `$this->required_skills ?? []`
  - `safety_instructions`: `$this->safety_instructions`
  - `loto_procedure`: `$this->loto_procedure`
  - `priority`: `$this->priority->value`
  - `is_active`: `$this->is_active`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_reading`: `$this->next_due_reading`
  - `last_completed_at`: `$this->last_completed_at?->toIso8601String()`
  - `last_completed_reading`: `$this->last_completed_reading`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'quantity' => $part->quantity, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/plans/calendar`

- **Route Name**: `cmms.plans.calendar`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@calendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->calendar($from, $to), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/plans/evaluate`

- **Route Name**: `cmms.plans.evaluate`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/plans/{id}`

- **Route Name**: `cmms.plans.show`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): array => ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name])`
  - `trigger_type`: `$this->trigger_type->value`
  - `time_interval`: `$this->time_interval`
  - `time_unit`: `$this->time_unit?->value`
  - `usage_interval`: `$this->usage_interval`
  - `advance_notice_days`: `$this->advance_notice_days`
  - `tolerance_days`: `$this->tolerance_days`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `required_skills`: `$this->required_skills ?? []`
  - `safety_instructions`: `$this->safety_instructions`
  - `loto_procedure`: `$this->loto_procedure`
  - `priority`: `$this->priority->value`
  - `is_active`: `$this->is_active`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_reading`: `$this->next_due_reading`
  - `last_completed_at`: `$this->last_completed_at?->toIso8601String()`
  - `last_completed_reading`: `$this->last_completed_reading`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'quantity' => $part->quantity, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/cmms/plans/{id}`

- **Route Name**: `cmms.plans.update`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SavePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:60', Rule::unique('cmms_maintenance_plans', 'code')->where('tenant_id', $tenantId)->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `asset_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `trigger_type`: `[$required, Rule::in(TriggerType::values())]`
    - `time_interval`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `time_unit`: `['nullable', Rule::in(TimeUnit::values())]`
    - `usage_interval`: `['nullable', 'numeric', 'gt:0']`
    - `advance_notice_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `tolerance_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_minutes`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `required_skills`: `['nullable', 'array', 'max:50']`
    - `required_skills.*`: `['string', 'max:120']`
    - `safety_instructions`: `['nullable', 'string', 'max:5000']`
    - `loto_procedure`: `['nullable', 'string', 'max:5000']`
    - `priority`: `['sometimes', Rule::in(WorkOrderPriority::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `start_date`: `['nullable', 'date']`
    - `tasks`: `['sometimes', 'array', 'max:200']`
    - `tasks.*.title`: `['required', 'string', 'max:255']`
    - `tasks.*.description`: `['nullable', 'string', 'max:2000']`
    - `tasks.*.task_type`: `['required', Rule::in(TaskType::values())]`
    - `tasks.*.unit`: `['nullable', 'string', 'max:30']`
    - `tasks.*.min_value`: `['nullable', 'numeric']`
    - `tasks.*.max_value`: `['nullable', 'numeric', 'gte:tasks.*.min_value']`
    - `tasks.*.is_required`: `['sometimes', 'boolean']`
    - `parts`: `['sometimes', 'array', 'max:200']`
    - `parts.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `parts.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\PlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): array => ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name])`
  - `trigger_type`: `$this->trigger_type->value`
  - `time_interval`: `$this->time_interval`
  - `time_unit`: `$this->time_unit?->value`
  - `usage_interval`: `$this->usage_interval`
  - `advance_notice_days`: `$this->advance_notice_days`
  - `tolerance_days`: `$this->tolerance_days`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `required_skills`: `$this->required_skills ?? []`
  - `safety_instructions`: `$this->safety_instructions`
  - `loto_procedure`: `$this->loto_procedure`
  - `priority`: `$this->priority->value`
  - `is_active`: `$this->is_active`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_reading`: `$this->next_due_reading`
  - `last_completed_at`: `$this->last_completed_at?->toIso8601String()`
  - `last_completed_reading`: `$this->last_completed_reading`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'quantity' => $part->quantity, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cmms/plans/{id}`

- **Route Name**: `cmms.plans.destroy`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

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

### `POST /api/v1/cmms/plans/{id}/generate`

- **Route Name**: `cmms.plans.generate`
- **Action**: `Modules\Cmms\Http\Controllers\PlanController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/reorder-requests`

- **Route Name**: `cmms.reorder-requests.index`
- **Action**: `Modules\Cmms\Http\Controllers\ReorderRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/reorder-requests`

- **Route Name**: `cmms.reorder-requests.store`
- **Action**: `Modules\Cmms\Http\Controllers\ReorderRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\CreateReorderRequestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `spare_part_id`: `['required', 'uuid', Rule::exists('cmms_spare_parts', 'id')->where('tenant_id', $tenantId)]`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\ReorderRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `spare_part_id`: `$this->spare_part_id`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger->value`
  - `work_order_id`: `$this->work_order_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/reorder-requests/evaluate`

- **Route Name**: `cmms.reorder-requests.evaluate`
- **Action**: `Modules\Cmms\Http\Controllers\ReorderRequestController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Cmms\Http\Resources\ReorderRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `spare_part_id`: `$this->spare_part_id`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger->value`
  - `work_order_id`: `$this->work_order_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/reorder-requests/{id}/approve`

- **Route Name**: `cmms.reorder-requests.approve`
- **Action**: `Modules\Cmms\Http\Controllers\ReorderRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ApproveReorderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `convert`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\ReorderRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `spare_part_id`: `$this->spare_part_id`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger->value`
  - `work_order_id`: `$this->work_order_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/reorder-requests/{id}/reject`

- **Route Name**: `cmms.reorder-requests.reject`
- **Action**: `Modules\Cmms\Http\Controllers\ReorderRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\RejectReorderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\ReorderRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `spare_part_id`: `$this->spare_part_id`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `status`: `$this->status->value`
  - `trigger`: `$this->trigger->value`
  - `work_order_id`: `$this->work_order_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `requested_by`: `$this->requested_by`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/reports/costs`

- **Route Name**: `cmms.reports.costs`
- **Action**: `Modules\Cmms\Http\Controllers\ReportController@costs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `asset_id`: `['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `by`: `['nullable', Rule::in(['asset', 'cause'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->costs($from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/reports/dashboard`

- **Route Name**: `cmms.reports.dashboard`
- **Action**: `Modules\Cmms\Http\Controllers\ReportController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `asset_id`: `['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `by`: `['nullable', Rule::in(['asset', 'cause'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->dashboard($from, $to, $request->validated('asset_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/reports/pareto`

- **Route Name**: `cmms.reports.pareto`
- **Action**: `Modules\Cmms\Http\Controllers\ReportController@pareto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `asset_id`: `['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `by`: `['nullable', Rule::in(['asset', 'cause'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->pareto($from, $to, (string) ($request->validated('by') ?? 'asset'), $request->validated('asset_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/reports/reliability`

- **Route Name**: `cmms.reports.reliability`
- **Action**: `Modules\Cmms\Http\Controllers\ReportController@reliability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `asset_id`: `['nullable', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `by`: `['nullable', Rule::in(['asset', 'cause'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query->byAsset($from, $to, $request->validated('asset_id'), $request->validated('asset_level')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/spare-parts`

- **Route Name**: `cmms.spare-parts.index`
- **Action**: `Modules\Cmms\Http\Controllers\SparePartController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/spare-parts`

- **Route Name**: `cmms.spare-parts.store`
- **Action**: `Modules\Cmms\Http\Controllers\SparePartController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveSparePartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$creating && $this->route('id') === null ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `product_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)]`
    - `recommended_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `is_critical`: `['sometimes', 'boolean']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `reorder_point`: `['sometimes', 'numeric', 'min:0']`
    - `min_stock`: `['sometimes', 'numeric', 'min:0']`
    - `safety_stock`: `['sometimes', 'numeric', 'min:0']`
    - `reorder_quantity`: `['sometimes', 'numeric', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\SparePartResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `is_critical`: `$this->is_critical`
  - `recommended_quantity`: `$this->recommended_quantity`
  - `lead_time_days`: `$this->lead_time_days`
  - `reorder_point`: `$this->reorder_point`
  - `min_stock`: `$this->min_stock`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_quantity`: `$this->reorder_quantity`
  - `on_hand`: `$this->getAttribute('on_hand')`
  - `health`: `$this->getAttribute('health')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/cmms/spare-parts/{id}`

- **Route Name**: `cmms.spare-parts.update`
- **Action**: `Modules\Cmms\Http\Controllers\SparePartController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveSparePartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$creating && $this->route('id') === null ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `product_id`: `[$creating ? 'required' : 'prohibited', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('suppliers', 'id')->where('tenant_id', $tenantId)]`
    - `recommended_quantity`: `['sometimes', 'numeric', 'min:0']`
    - `is_critical`: `['sometimes', 'boolean']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `reorder_point`: `['sometimes', 'numeric', 'min:0']`
    - `min_stock`: `['sometimes', 'numeric', 'min:0']`
    - `safety_stock`: `['sometimes', 'numeric', 'min:0']`
    - `reorder_quantity`: `['sometimes', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\SparePartResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `product_id`: `$this->product_id`
  - `product`: `$this->whenLoaded('product', fn(): ?array => $this->product !== null ? ['id' => $this->product->id, 'sku' => $this->product->sku, 'name' => $this->product->name] : null)`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `is_critical`: `$this->is_critical`
  - `recommended_quantity`: `$this->recommended_quantity`
  - `lead_time_days`: `$this->lead_time_days`
  - `reorder_point`: `$this->reorder_point`
  - `min_stock`: `$this->min_stock`
  - `safety_stock`: `$this->safety_stock`
  - `reorder_quantity`: `$this->reorder_quantity`
  - `on_hand`: `$this->getAttribute('on_hand')`
  - `health`: `$this->getAttribute('health')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cmms/spare-parts/{id}`

- **Route Name**: `cmms.spare-parts.destroy`
- **Action**: `Modules\Cmms\Http\Controllers\SparePartController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('spare_part_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/telemetry/readings`

- **Route Name**: `cmms.telemetry.ingest`
- **Action**: `Modules\Cmms\Http\Controllers\TelemetryController@ingest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\TelemetryReadingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `['nullable', 'uuid', 'required_without_all:asset_code,barcode']`
    - `asset_code`: `['nullable', 'string', 'max:60']`
    - `barcode`: `['nullable', 'string', 'max:120']`
    - `reading_value`: `['required', 'numeric', 'min:0']`
    - `recorded_at`: `['nullable', 'date']`
    - `source`: `['nullable', Rule::in(ReadingSource::values())]`
    - `external_ref`: `['nullable', 'string', 'max:120']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\MeterReadingResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `reading_value`: `$this->reading_value`
  - `delta`: `$this->delta`
  - `source`: `$this->source->value`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`
  - `recorded_by`: `$this->recorded_by`
  - `external_ref`: `$this->external_ref`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/telemetry/readings/batch`

- **Route Name**: `cmms.telemetry.batch`
- **Action**: `Modules\Cmms\Http\Controllers\TelemetryController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\TelemetryBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `readings`: `['required', 'array', 'min:1', 'max:500']`
    - `readings.*.asset_id`: `['nullable', 'uuid']`
    - `readings.*.asset_code`: `['nullable', 'string', 'max:60']`
    - `readings.*.barcode`: `['nullable', 'string', 'max:120']`
    - `readings.*.reading_value`: `['required', 'numeric', 'min:0']`
    - `readings.*.recorded_at`: `['nullable', 'date']`
    - `readings.*.source`: `['nullable', Rule::in(ReadingSource::values())]`
    - `readings.*.external_ref`: `['nullable', 'string', 'max:120']`
    - `readings.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('batch_processed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/work-orders`

- **Route Name**: `cmms.work-orders.index`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'max:120']`
    - `asset_level`: `['nullable', Rule::in(AssetLevel::values())]`
    - `operational_status`: `['nullable', Rule::in(OperationalStatus::values())]`
    - `criticality`: `['nullable', Rule::in(Criticality::values())]`
    - `parent_id`: `['nullable', 'uuid']`
    - `root_id`: `['nullable', 'uuid']`
    - `asset_id`: `['nullable', 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `product_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `type`: `['nullable', Rule::in(WorkOrderType::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_to_user_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(StockHealth::values())]`
    - `is_critical`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders`

- **Route Name**: `cmms.work-orders.store`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(WorkOrderType::values())]`
    - `status`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(['draft', 'open'])]`
    - `asset_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `title`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `priority`: `['sometimes', Rule::in(WorkOrderPriority::values())]`
    - `failure_mode`: `['nullable', 'string', 'max:255']`
    - `symptom`: `['nullable', 'string', 'max:5000']`
    - `root_cause`: `['nullable', 'string', 'max:5000']`
    - `resolution_notes`: `['nullable', 'string', 'max:10000']`
    - `failed_at`: `['nullable', 'date']`
    - `scheduled_for`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `assigned_to_user_id`: `['nullable', 'uuid', 'exists:users,id']`
    - `technician_id`: `['nullable', 'uuid', Rule::exists('esm_service_technicians', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/breakdown`

- **Route Name**: `cmms.work-orders.breakdown`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@breakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ReportBreakdownRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `['required', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `title`: `['required', 'string', 'max:255']`
    - `symptom`: `['nullable', 'string', 'max:5000']`
    - `failure_mode`: `['nullable', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `failed_at`: `['nullable', 'date', 'before_or_equal:now']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/cmms/work-orders/{id}`

- **Route Name**: `cmms.work-orders.show`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/cmms/work-orders/{id}`

- **Route Name**: `cmms.work-orders.update`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\SaveWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(WorkOrderType::values())]`
    - `status`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', Rule::in(['draft', 'open'])]`
    - `asset_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', Rule::exists('cmms_assets', 'id')->where('tenant_id', $tenantId)]`
    - `title`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:10000']`
    - `priority`: `['sometimes', Rule::in(WorkOrderPriority::values())]`
    - `failure_mode`: `['nullable', 'string', 'max:255']`
    - `symptom`: `['nullable', 'string', 'max:5000']`
    - `root_cause`: `['nullable', 'string', 'max:5000']`
    - `resolution_notes`: `['nullable', 'string', 'max:10000']`
    - `failed_at`: `['nullable', 'date']`
    - `scheduled_for`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `assigned_to_user_id`: `['nullable', 'uuid', 'exists:users,id']`
    - `technician_id`: `['nullable', 'uuid', Rule::exists('esm_service_technicians', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/cmms/work-orders/{id}`

- **Route Name**: `cmms.work-orders.destroy`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('work_order_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/assign`

- **Route Name**: `cmms.work-orders.assign`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\AssignWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assigned_to_user_id`: `['nullable', 'uuid', 'exists:users,id']`
    - `technician_id`: `['nullable', 'uuid', Rule::exists('esm_service_technicians', 'id')->where('tenant_id', $tenantId)]`
    - `scheduled_for`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/parts`

- **Route Name**: `cmms.work-orders.parts.store`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@addPart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\AddWorkOrderPartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/parts/{partId}/consume`

- **Route Name**: `cmms.work-orders.parts.consume`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@consumePart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `partId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\ConsumeWorkOrderPartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/tasks/{taskId}/result`

- **Route Name**: `cmms.work-orders.tasks.result`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@taskResult`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`, `taskId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\TaskResultRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `result_boolean`: `['nullable', 'boolean']`
    - `result_value`: `['nullable', 'numeric']`
    - `result_text`: `['nullable', 'string', 'max:5000']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/time-logs`

- **Route Name**: `cmms.work-orders.time-logs.store`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@timeLog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\TimeLogRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `started_at`: `['required', 'date']`
    - `ended_at`: `['required', 'date', 'after_or_equal:started_at']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/timer/start`

- **Route Name**: `cmms.work-orders.timer.start`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@timerStart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/timer/stop`

- **Route Name**: `cmms.work-orders.timer.stop`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@timerStop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/cmms/work-orders/{id}/transition`

- **Route Name**: `cmms.work-orders.transition`
- **Action**: `Modules\Cmms\Http\Controllers\WorkOrderController@transition`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:cmms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Cmms\Http\Requests\TransitionWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `to`: `['required', Rule::in(WorkOrderStatus::values())]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `root_cause`: `['nullable', 'string', 'max:5000']`
    - `resolution_notes`: `['nullable', 'string', 'max:10000']`
    - `failure_mode`: `['nullable', 'string', 'max:255']`
    - `restored_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Cmms\Http\Resources\WorkOrderResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `type`: `$this->type->value`
  - `status`: `$this->status->value`
  - `priority`: `$this->priority->value`
  - `asset_id`: `$this->asset_id`
  - `asset`: `$this->whenLoaded('asset', fn(): ?array => $this->asset !== null ? ['id' => $this->asset->id, 'code' => $this->asset->code, 'name' => $this->asset->name] : null)`
  - `plan_id`: `$this->plan_id`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `failure_mode`: `$this->failure_mode`
  - `symptom`: `$this->symptom`
  - `root_cause`: `$this->root_cause`
  - `resolution_notes`: `$this->resolution_notes`
  - `waiting_reason`: `$this->waiting_reason`
  - `failed_at`: `$this->failed_at?->toIso8601String()`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `restored_at`: `$this->restored_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `labor_cost`: `$this->labor_cost`
  - `parts_cost`: `$this->parts_cost`
  - `total_cost`: `$this->total_cost`
  - `assigned_to_user_id`: `$this->assigned_to_user_id`
  - `technician_id`: `$this->technician_id`
  - `requested_by`: `$this->requested_by`
  - `allowed_transitions`: `array_map(static fn(WorkOrderStatus $status): string => $status->value, $this->status->next())`
  - `tasks`: `$this->whenLoaded('tasks', fn(): array => $this->tasks->map(static fn($task): array => ['id' => $task->id, 'sequence' => $task->sequence, 'title' => $task->title, 'description' => $task->description, 'task_type' => $task->task_type->value, 'unit' => $task->unit, 'min_value' => $task->min_value, 'max_value' => $task->max_value, 'is_required' => $task->is_required, 'result_boolean' => $task->result_boolean, 'result_value' => $task->result_value, 'result_text' => $task->result_text, 'is_ok' => $task->is_ok, 'notes' => $task->notes, 'completed_at' => $task->completed_at?->toIso8601String()])->values()->all())`
  - `time_logs`: `$this->whenLoaded('timeLogs', fn(): array => $this->timeLogs->map(static fn($log): array => ['id' => $log->id, 'user_id' => $log->user_id, 'started_at' => $log->started_at->toIso8601String(), 'ended_at' => $log->ended_at?->toIso8601String(), 'minutes' => $log->minutes, 'notes' => $log->notes])->values()->all())`
  - `parts`: `$this->whenLoaded('parts', fn(): array => $this->parts->map(static fn($part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product' => $part->relationLoaded('product') && $part->product !== null ? ['id' => $part->product->id, 'sku' => $part->product->sku, 'name' => $part->product->name] : null, 'warehouse_id' => $part->warehouse_id, 'quantity_planned' => $part->quantity_planned, 'quantity_consumed' => $part->quantity_consumed, 'unit_cost' => $part->unit_cost, 'consumed_at' => $part->consumed_at?->toIso8601String()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

