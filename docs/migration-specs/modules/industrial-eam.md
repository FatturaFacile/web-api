# Modulo: INDUSTRIAL EAM

Totale endpoint: **50**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/eam/assets` | `eam.assets.index` | `Modules\IndustrialEam\Http\Controllers\AssetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/assets` | `eam.assets.store` | `Modules\IndustrialEam\Http\Controllers\AssetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/assets/by-qr/{tag}` | `eam.assets.by-qr` | `Modules\IndustrialEam\Http\Controllers\AssetController@byQr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/assets/tree` | `eam.assets.tree` | `Modules\IndustrialEam\Http\Controllers\AssetController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}` | `eam.assets.show` | `Modules\IndustrialEam\Http\Controllers\AssetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `PUT` | `/api/v1/eam/assets/{id}` | `eam.assets.update` | `Modules\IndustrialEam\Http\Controllers\AssetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `DELETE` | `/api/v1/eam/assets/{id}` | `eam.assets.destroy` | `Modules\IndustrialEam\Http\Controllers\AssetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/assets/{id}/counters` | `eam.assets.counters` | `Modules\IndustrialEam\Http\Controllers\AssetController@counters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/kpis` | `eam.assets.kpis` | `Modules\IndustrialEam\Http\Controllers\AssetController@kpis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/catalogs` | `eam.catalogs` | `Modules\IndustrialEam\Http\Controllers\CockpitController@catalogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/dashboard` | `eam.dashboard` | `Modules\IndustrialEam\Http\Controllers\CockpitController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/dictionary` | `eam.dictionary` | `Modules\IndustrialEam\Http\Controllers\CockpitController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/lookups/items` | `eam.lookups.items` | `Modules\IndustrialEam\Http\Controllers\CockpitController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/lookups/suppliers` | `eam.lookups.suppliers` | `Modules\IndustrialEam\Http\Controllers\CockpitController@suppliers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/lookups/users` | `eam.lookups.users` | `Modules\IndustrialEam\Http\Controllers\CockpitController@users` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/lookups/warehouses` | `eam.lookups.warehouses` | `Modules\IndustrialEam\Http\Controllers\CockpitController@warehouses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/lookups/work-centers` | `eam.lookups.work-centers` | `Modules\IndustrialEam\Http\Controllers\CockpitController@workCenters` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/mro-spares` | `eam.spares.index` | `Modules\IndustrialEam\Http\Controllers\SpareController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/mro-spares` | `eam.spares.store` | `Modules\IndustrialEam\Http\Controllers\SpareController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/mro-spares/alerts` | `eam.spares.alerts` | `Modules\IndustrialEam\Http\Controllers\SpareController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `PUT` | `/api/v1/eam/mro-spares/{id}` | `eam.spares.update` | `Modules\IndustrialEam\Http\Controllers\SpareController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `DELETE` | `/api/v1/eam/mro-spares/{id}` | `eam.spares.destroy` | `Modules\IndustrialEam\Http\Controllers\SpareController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/preventive-plans` | `eam.plans.index` | `Modules\IndustrialEam\Http\Controllers\PlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/preventive-plans` | `eam.plans.store` | `Modules\IndustrialEam\Http\Controllers\PlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/preventive-plans/evaluate` | `eam.plans.evaluate` | `Modules\IndustrialEam\Http\Controllers\PlanController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/preventive-plans/{id}` | `eam.plans.show` | `Modules\IndustrialEam\Http\Controllers\PlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `PUT` | `/api/v1/eam/preventive-plans/{id}` | `eam.plans.update` | `Modules\IndustrialEam\Http\Controllers\PlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `DELETE` | `/api/v1/eam/preventive-plans/{id}` | `eam.plans.destroy` | `Modules\IndustrialEam\Http\Controllers\PlanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/safety-register` | `eam.register.index` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/safety-register/due` | `eam.register.due` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@due` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/safety-register/export` | `eam.register.export` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/safety-register/inspections` | `eam.register.inspection` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@inspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/safety-register/schedules` | `eam.schedules.index` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@schedules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/safety-register/schedules` | `eam.schedules.store` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@storeSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `PUT` | `/api/v1/eam/safety-register/schedules/{id}` | `eam.schedules.update` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@updateSchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `DELETE` | `/api/v1/eam/safety-register/schedules/{id}` | `eam.schedules.destroy` | `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@destroySchedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/schedule-calendar` | `eam.calendar` | `Modules\IndustrialEam\Http\Controllers\CockpitController@calendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/work-orders` | `eam.work-orders.index` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders` | `eam.work-orders.store` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/breakdown` | `eam.work-orders.breakdown` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@breakdown` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `GET|HEAD` | `/api/v1/eam/work-orders/{id}` | `eam.work-orders.show` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `PUT` | `/api/v1/eam/work-orders/{id}` | `eam.work-orders.update` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/assign` | `eam.work-orders.assign` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/cancel` | `eam.work-orders.cancel` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/complete` | `eam.work-orders.complete` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/consume-parts` | `eam.work-orders.consume-parts` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@consumeParts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/pending-parts` | `eam.work-orders.pending-parts` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@pendingParts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/sign-loto` | `eam.work-orders.sign-loto` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@signLoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/start` | `eam.work-orders.start` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |
| `POST` | `/api/v1/eam/work-orders/{id}/verify-close` | `eam.work-orders.verify-close` | `Modules\IndustrialEam\Http\Controllers\WorkOrderController@verifyClose` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/eam/assets`

- **Route Name**: `eam.assets.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))]`
    - `criticality_class`: `['nullable', Rule::in(CriticalityClass::values())]`
    - `hierarchy_level`: `['nullable', Rule::in(HierarchyLevel::values())]`
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `asset_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `maintenance_type`: `['nullable', Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(SpareHealth::values())]`
    - `only_low`: `['nullable', 'boolean']`
    - `outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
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

### `POST /api/v1/eam/assets`

- **Route Name**: `eam.assets.store`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `hierarchy_level`: `['sometimes', Rule::in(HierarchyLevel::values())]`
    - `work_center_id`: `['nullable', 'uuid']`
    - `fixed_asset_id`: `['nullable', 'uuid']`
    - `asset_code`: `[$required, 'string', 'max:60', $unique('asset_code', $self)]`
    - `asset_tag_qr`: `['nullable', 'string', 'max:120', $unique('asset_tag_qr', $self)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `manufacturer`: `['nullable', 'string', 'max:160']`
    - `model`: `['nullable', 'string', 'max:160']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `commissioning_date`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['sometimes', Rule::in(AssetStatus::values())]`
    - `criticality_class`: `['sometimes', Rule::in(CriticalityClass::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `equipment_class`: `['nullable', 'string', 'max:40']`
    - `replacement_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `running_hours_counter`: `['nullable', 'numeric', 'min:0']`
    - `cycles_stroke_counter`: `['nullable', 'integer', 'min:0']`
    - `tax_credit_program`: `['sometimes', Rule::in(TaxCreditProgram::values())]`
    - `sworn_appraisal_reference`: `['nullable', 'string', 'max:120']`
    - `sworn_appraisal_date`: `['nullable', 'date_format:Y-m-d']`
    - `responsible_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/by-qr/{tag}`

- **Route Name**: `eam.assets.by-qr`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@byQr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `tag`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/tree`

- **Route Name**: `eam.assets.tree`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}`

- **Route Name**: `eam.assets.show`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/assets/{id}`

- **Route Name**: `eam.assets.update`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `hierarchy_level`: `['sometimes', Rule::in(HierarchyLevel::values())]`
    - `work_center_id`: `['nullable', 'uuid']`
    - `fixed_asset_id`: `['nullable', 'uuid']`
    - `asset_code`: `[$required, 'string', 'max:60', $unique('asset_code', $self)]`
    - `asset_tag_qr`: `['nullable', 'string', 'max:120', $unique('asset_tag_qr', $self)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `manufacturer`: `['nullable', 'string', 'max:160']`
    - `model`: `['nullable', 'string', 'max:160']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `commissioning_date`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['sometimes', Rule::in(AssetStatus::values())]`
    - `criticality_class`: `['sometimes', Rule::in(CriticalityClass::values())]`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `equipment_class`: `['nullable', 'string', 'max:40']`
    - `replacement_value`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `running_hours_counter`: `['nullable', 'numeric', 'min:0']`
    - `cycles_stroke_counter`: `['nullable', 'integer', 'min:0']`
    - `tax_credit_program`: `['sometimes', Rule::in(TaxCreditProgram::values())]`
    - `sworn_appraisal_reference`: `['nullable', 'string', 'max:120']`
    - `sworn_appraisal_date`: `['nullable', 'date_format:Y-m-d']`
    - `responsible_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eam/assets/{id}`

- **Route Name**: `eam.assets.destroy`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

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

### `POST /api/v1/eam/assets/{id}/counters`

- **Route Name**: `eam.assets.counters`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@counters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\CounterReadingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `running_hours`: `['nullable', 'numeric', 'min:0']`
    - `running_hours_delta`: `['nullable', 'numeric', 'min:0']`
    - `cycles_stroke`: `['nullable', 'integer', 'min:0']`
    - `cycles_stroke_delta`: `['nullable', 'integer', 'min:0']`
    - `iot_metrics`: `['nullable', 'array']`
    - `iot_metrics.*`: `['numeric']`
    - `source`: `['required', Rule::in(CounterSource::values())]`
    - `recorded_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\AssetResource`
  - `id`: `(string) $this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `hierarchy_level`: `$this->hierarchy_level->value`
  - `work_center_id`: `$this->work_center_id`
  - `work_center_name`: `$this->getAttribute('work_center_name')`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `asset_code`: `$this->asset_code`
  - `asset_tag_qr`: `$this->asset_tag_qr`
  - `name`: `$this->name`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `commissioning_date`: `$this->commissioning_date?->toDateString()`
  - `status`: `$this->status->value`
  - `criticality_class`: `$this->criticality_class->value`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `equipment_class`: `$this->equipment_class`
  - `running_hours_counter`: `$this->running_hours_counter`
  - `cycles_stroke_counter`: `$this->cycles_stroke_counter`
  - `last_counter_at`: `$this->last_counter_at?->toIso8601String()`
  - `iot_metrics`: `$this->iot_metrics_json ?? (object) []`
  - `mtbf_hours`: `$this->mtbf_hours`
  - `mttr_minutes`: `$this->mttr_minutes`
  - `availability_percentage`: `$this->availability_percentage`
  - `replacement_value`: `$this->replacement_value`
  - `annual_cost_ratio_percentage`: `$this->annual_cost_ratio_percentage`
  - `tax_credit_program`: `$this->tax_credit_program->value`
  - `sworn_appraisal_reference`: `$this->sworn_appraisal_reference`
  - `sworn_appraisal_date`: `$this->sworn_appraisal_date?->toDateString()`
  - `responsible_user_id`: `$this->responsible_user_id`
  - `children_count`: `(int) ($this->getAttribute('children_count') ?? 0)`
  - `open_work_orders`: `(int) ($this->getAttribute('open_work_orders') ?? 0)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `children`: `self::collection($this->whenLoaded('children'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/kpis`

- **Route Name**: `eam.assets.kpis`
- **Action**: `Modules\IndustrialEam\Http\Controllers\AssetController@kpis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/catalogs`

- **Route Name**: `eam.catalogs`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@catalogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->all($this->locale()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/dashboard`

- **Route Name**: `eam.dashboard`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->summary(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/dictionary`

- **Route Name**: `eam.dictionary`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $dictionary->language($this->locale()), 'texts' => $dictionary->texts($this->locale())], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/lookups/items`

- **Route Name**: `eam.lookups.items`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->items(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/lookups/suppliers`

- **Route Name**: `eam.lookups.suppliers`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@suppliers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->suppliers(request()->query('q') !== null ? (string) request()->query('q') : null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/lookups/users`

- **Route Name**: `eam.lookups.users`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@users`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->users(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/lookups/warehouses`

- **Route Name**: `eam.lookups.warehouses`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@warehouses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->warehouses(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/lookups/work-centers`

- **Route Name**: `eam.lookups.work-centers`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@workCenters`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->workCenters(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/mro-spares`

- **Route Name**: `eam.spares.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SpareController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))]`
    - `criticality_class`: `['nullable', Rule::in(CriticalityClass::values())]`
    - `hierarchy_level`: `['nullable', Rule::in(HierarchyLevel::values())]`
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `asset_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `maintenance_type`: `['nullable', Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(SpareHealth::values())]`
    - `only_low`: `['nullable', 'boolean']`
    - `outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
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

### `POST /api/v1/eam/mro-spares`

- **Route Name**: `eam.spares.store`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SpareController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveSpareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `warehouse_item_id`: `[$required, 'uuid']`
    - `min_stock_threshold`: `[$required, 'numeric', 'min:0']`
    - `reorder_qty`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `is_critical_spare`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\SpareResource`
  - `id`: `$row['id']`
  - `asset_id`: `$row['asset_id']`
  - `asset_code`: `$row['asset_code']`
  - `asset_name`: `$row['asset_name']`
  - `warehouse_item_id`: `$row['warehouse_item_id']`
  - `item_name`: `$row['item_name']`
  - `sku`: `$row['sku']`
  - `min_stock_threshold`: `$row['min_stock_threshold']`
  - `reorder_qty`: `$row['reorder_qty']`
  - `lead_time_days`: `$row['lead_time_days']`
  - `is_critical_spare`: `$row['is_critical_spare']`
  - `on_hand`: `$row['on_hand']`
  - `reserved_qty`: `$row['reserved_qty']`
  - `available_qty`: `$row['available_qty']`
  - `health`: `$row['health']`
  - `reorder_status`: `$row['reorder_status']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/mro-spares/alerts`

- **Route Name**: `eam.spares.alerts`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SpareController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\SpareResource`
  - `id`: `$row['id']`
  - `asset_id`: `$row['asset_id']`
  - `asset_code`: `$row['asset_code']`
  - `asset_name`: `$row['asset_name']`
  - `warehouse_item_id`: `$row['warehouse_item_id']`
  - `item_name`: `$row['item_name']`
  - `sku`: `$row['sku']`
  - `min_stock_threshold`: `$row['min_stock_threshold']`
  - `reorder_qty`: `$row['reorder_qty']`
  - `lead_time_days`: `$row['lead_time_days']`
  - `is_critical_spare`: `$row['is_critical_spare']`
  - `on_hand`: `$row['on_hand']`
  - `reserved_qty`: `$row['reserved_qty']`
  - `available_qty`: `$row['available_qty']`
  - `health`: `$row['health']`
  - `reorder_status`: `$row['reorder_status']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/mro-spares/{id}`

- **Route Name**: `eam.spares.update`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SpareController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveSpareRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `warehouse_item_id`: `[$required, 'uuid']`
    - `min_stock_threshold`: `[$required, 'numeric', 'min:0']`
    - `reorder_qty`: `['nullable', 'numeric', 'min:0']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `is_critical_spare`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\SpareResource`
  - `id`: `$row['id']`
  - `asset_id`: `$row['asset_id']`
  - `asset_code`: `$row['asset_code']`
  - `asset_name`: `$row['asset_name']`
  - `warehouse_item_id`: `$row['warehouse_item_id']`
  - `item_name`: `$row['item_name']`
  - `sku`: `$row['sku']`
  - `min_stock_threshold`: `$row['min_stock_threshold']`
  - `reorder_qty`: `$row['reorder_qty']`
  - `lead_time_days`: `$row['lead_time_days']`
  - `is_critical_spare`: `$row['is_critical_spare']`
  - `on_hand`: `$row['on_hand']`
  - `reserved_qty`: `$row['reserved_qty']`
  - `available_qty`: `$row['available_qty']`
  - `health`: `$row['health']`
  - `reorder_status`: `$row['reorder_status']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eam/mro-spares/{id}`

- **Route Name**: `eam.spares.destroy`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SpareController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('spare_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/preventive-plans`

- **Route Name**: `eam.plans.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))]`
    - `criticality_class`: `['nullable', Rule::in(CriticalityClass::values())]`
    - `hierarchy_level`: `['nullable', Rule::in(HierarchyLevel::values())]`
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `asset_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `maintenance_type`: `['nullable', Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(SpareHealth::values())]`
    - `only_low`: `['nullable', 'boolean']`
    - `outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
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

### `POST /api/v1/eam/preventive-plans`

- **Route Name**: `eam.plans.store`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SavePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `plan_code`: `[$required, 'string', 'max:60', Rule::unique('ieam_preventive_plans', 'plan_code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `title`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `trigger_type`: `[$required, Rule::in(TriggerType::values())]`
    - `calendar_interval_days`: `['nullable', 'integer', 'min:1', 'max:36500']`
    - `hours_interval`: `['nullable', 'numeric', 'gt:0']`
    - `strokes_interval`: `['nullable', 'integer', 'min:1']`
    - `iot_metric_key`: `['nullable', 'string', 'max:80']`
    - `iot_threshold_value`: `['nullable', 'numeric']`
    - `checklist_tasks`: `['nullable', 'array']`
    - `checklist_tasks.*.step`: `['nullable', 'integer', 'min:1']`
    - `checklist_tasks.*.description`: `['required', 'string', 'max:500']`
    - `checklist_tasks.*.mandatory`: `['nullable', 'boolean']`
    - `required_spare_parts_kit`: `['nullable', 'array']`
    - `required_spare_parts_kit.*.warehouse_item_id`: `['required', 'uuid']`
    - `required_spare_parts_kit.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `estimated_downtime_minutes`: `['nullable', 'integer', 'min:0', 'max:525600']`
    - `requires_loto`: `['nullable', 'boolean']`
    - `safety_lockout_procedure_loto`: `['nullable', 'array']`
    - `safety_lockout_procedure_loto.template_code`: `['nullable', 'string', 'max:60']`
    - `safety_lockout_procedure_loto.steps`: `['nullable', 'array']`
    - `safety_lockout_procedure_loto.steps.*.step`: `['required', 'integer', 'min:1']`
    - `safety_lockout_procedure_loto.steps.*.text`: `['required', 'string', 'max:500']`
    - `safety_lockout_procedure_loto.notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\PlanResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `plan_code`: `$this->plan_code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `trigger_type`: `$this->trigger_type->value`
  - `calendar_interval_days`: `$this->calendar_interval_days`
  - `hours_interval`: `$this->hours_interval`
  - `strokes_interval`: `$this->strokes_interval`
  - `iot_metric_key`: `$this->iot_metric_key`
  - `iot_threshold_value`: `$this->iot_threshold_value`
  - `last_triggered_at`: `$this->last_triggered_at?->toIso8601String()`
  - `last_triggered_hours`: `$this->last_triggered_hours`
  - `last_triggered_strokes`: `$this->last_triggered_strokes`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_hours`: `$this->next_due_hours`
  - `next_due_strokes`: `$this->next_due_strokes`
  - `checklist_tasks`: `$this->checklist_tasks_json ?? []`
  - `required_spare_parts_kit`: `$this->getAttribute('kit_view') ?? []`
  - `estimated_downtime_minutes`: `$this->estimated_downtime_minutes`
  - `requires_loto`: `$this->requires_loto`
  - `safety_lockout_procedure_loto`: `['template_code' => $loto['template_code'] ?? null, 'steps' => $loto['steps'] ?? [], 'notes' => $loto['notes'] ?? null]`
  - `is_active`: `$this->is_active`
  - `is_overdue`: `(bool) ($this->getAttribute('overdue') ?? false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/preventive-plans/evaluate`

- **Route Name**: `eam.plans.evaluate`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/preventive-plans/{id}`

- **Route Name**: `eam.plans.show`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\PlanResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `plan_code`: `$this->plan_code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `trigger_type`: `$this->trigger_type->value`
  - `calendar_interval_days`: `$this->calendar_interval_days`
  - `hours_interval`: `$this->hours_interval`
  - `strokes_interval`: `$this->strokes_interval`
  - `iot_metric_key`: `$this->iot_metric_key`
  - `iot_threshold_value`: `$this->iot_threshold_value`
  - `last_triggered_at`: `$this->last_triggered_at?->toIso8601String()`
  - `last_triggered_hours`: `$this->last_triggered_hours`
  - `last_triggered_strokes`: `$this->last_triggered_strokes`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_hours`: `$this->next_due_hours`
  - `next_due_strokes`: `$this->next_due_strokes`
  - `checklist_tasks`: `$this->checklist_tasks_json ?? []`
  - `required_spare_parts_kit`: `$this->getAttribute('kit_view') ?? []`
  - `estimated_downtime_minutes`: `$this->estimated_downtime_minutes`
  - `requires_loto`: `$this->requires_loto`
  - `safety_lockout_procedure_loto`: `['template_code' => $loto['template_code'] ?? null, 'steps' => $loto['steps'] ?? [], 'notes' => $loto['notes'] ?? null]`
  - `is_active`: `$this->is_active`
  - `is_overdue`: `(bool) ($this->getAttribute('overdue') ?? false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/preventive-plans/{id}`

- **Route Name**: `eam.plans.update`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SavePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `plan_code`: `[$required, 'string', 'max:60', Rule::unique('ieam_preventive_plans', 'plan_code')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `title`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `trigger_type`: `[$required, Rule::in(TriggerType::values())]`
    - `calendar_interval_days`: `['nullable', 'integer', 'min:1', 'max:36500']`
    - `hours_interval`: `['nullable', 'numeric', 'gt:0']`
    - `strokes_interval`: `['nullable', 'integer', 'min:1']`
    - `iot_metric_key`: `['nullable', 'string', 'max:80']`
    - `iot_threshold_value`: `['nullable', 'numeric']`
    - `checklist_tasks`: `['nullable', 'array']`
    - `checklist_tasks.*.step`: `['nullable', 'integer', 'min:1']`
    - `checklist_tasks.*.description`: `['required', 'string', 'max:500']`
    - `checklist_tasks.*.mandatory`: `['nullable', 'boolean']`
    - `required_spare_parts_kit`: `['nullable', 'array']`
    - `required_spare_parts_kit.*.warehouse_item_id`: `['required', 'uuid']`
    - `required_spare_parts_kit.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `estimated_downtime_minutes`: `['nullable', 'integer', 'min:0', 'max:525600']`
    - `requires_loto`: `['nullable', 'boolean']`
    - `safety_lockout_procedure_loto`: `['nullable', 'array']`
    - `safety_lockout_procedure_loto.template_code`: `['nullable', 'string', 'max:60']`
    - `safety_lockout_procedure_loto.steps`: `['nullable', 'array']`
    - `safety_lockout_procedure_loto.steps.*.step`: `['required', 'integer', 'min:1']`
    - `safety_lockout_procedure_loto.steps.*.text`: `['required', 'string', 'max:500']`
    - `safety_lockout_procedure_loto.notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\PlanResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `plan_code`: `$this->plan_code`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `trigger_type`: `$this->trigger_type->value`
  - `calendar_interval_days`: `$this->calendar_interval_days`
  - `hours_interval`: `$this->hours_interval`
  - `strokes_interval`: `$this->strokes_interval`
  - `iot_metric_key`: `$this->iot_metric_key`
  - `iot_threshold_value`: `$this->iot_threshold_value`
  - `last_triggered_at`: `$this->last_triggered_at?->toIso8601String()`
  - `last_triggered_hours`: `$this->last_triggered_hours`
  - `last_triggered_strokes`: `$this->last_triggered_strokes`
  - `next_due_date`: `$this->next_due_date?->toDateString()`
  - `next_due_hours`: `$this->next_due_hours`
  - `next_due_strokes`: `$this->next_due_strokes`
  - `checklist_tasks`: `$this->checklist_tasks_json ?? []`
  - `required_spare_parts_kit`: `$this->getAttribute('kit_view') ?? []`
  - `estimated_downtime_minutes`: `$this->estimated_downtime_minutes`
  - `requires_loto`: `$this->requires_loto`
  - `safety_lockout_procedure_loto`: `['template_code' => $loto['template_code'] ?? null, 'steps' => $loto['steps'] ?? [], 'notes' => $loto['notes'] ?? null]`
  - `is_active`: `$this->is_active`
  - `is_overdue`: `(bool) ($this->getAttribute('overdue') ?? false)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eam/preventive-plans/{id}`

- **Route Name**: `eam.plans.destroy`
- **Action**: `Modules\IndustrialEam\Http\Controllers\PlanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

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

### `GET|HEAD /api/v1/eam/safety-register`

- **Route Name**: `eam.register.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))]`
    - `criticality_class`: `['nullable', Rule::in(CriticalityClass::values())]`
    - `hierarchy_level`: `['nullable', Rule::in(HierarchyLevel::values())]`
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `asset_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `maintenance_type`: `['nullable', Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(SpareHealth::values())]`
    - `only_low`: `['nullable', 'boolean']`
    - `outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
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

### `GET|HEAD /api/v1/eam/safety-register/due`

- **Route Name**: `eam.register.due`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@due`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\DueInspectionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\ScheduleResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `inspection_type`: `$this->inspection_type`
  - `regulation_reference`: `$this->regulation_reference`
  - `inspecting_body`: `$this->inspecting_body`
  - `interval_months`: `$this->interval_months`
  - `last_inspected_on`: `$this->last_inspected_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `days_to_due`: `$this->getAttribute('days_to_due')`
  - `status`: `$this->getAttribute('due_status') ?? 'ok'`
  - `findings`: `$this->getAttribute('findings') ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/safety-register/export`

- **Route Name**: `eam.register.export`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\RegisterExportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['required', Rule::in(Jurisdiction::values())]`
    - `format`: `['nullable', Rule::in(['pdf', 'json'])]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($reports->report($jurisdiction, $data['from'] ?? null, $data['to'] ?? null, $this->locale()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($data['format'] ?? 'pdf') === 'json')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/safety-register/inspections`

- **Route Name**: `eam.register.inspection`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@inspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\RecordInspectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `['required', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `inspection_type`: `['required', 'string', 'max:60']`
    - `outcome`: `['required', Rule::in(InspectionOutcome::values())]`
    - `checklist_template_code`: `['nullable', 'string', 'max:60']`
    - `checklist_results`: `['nullable', 'array']`
    - `next_mandatory_inspection_date`: `['nullable', 'date_format:Y-m-d']`
    - `inspector_name`: `['required', 'string', 'max:160']`
    - `inspector_license_or_body`: `['nullable', 'string', 'max:160']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\RegisterEntryResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `work_order_id`: `$this->work_order_id`
  - `work_order_number`: `$this->workOrder?->work_order_number`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `regulation_reference`: `$this->regulation_reference`
  - `inspection_type`: `$this->inspection_type`
  - `checklist_snapshot`: `$this->checklist_snapshot_json`
  - `outcome`: `$this->outcome->value`
  - `next_mandatory_inspection_date`: `$this->next_mandatory_inspection_date?->toDateString()`
  - `inspector_name`: `$this->inspector_name`
  - `inspector_license_or_body`: `$this->inspector_license_or_body`
  - `notes`: `$this->notes`
  - `digital_signature_payload`: `$this->digital_signature_payload`
  - `previous_hash`: `$this->previous_hash`
  - `entry_hash`: `$this->entry_hash`
  - `signed_at`: `$this->signed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/safety-register/schedules`

- **Route Name**: `eam.schedules.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@schedules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\DueInspectionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\ScheduleResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `inspection_type`: `$this->inspection_type`
  - `regulation_reference`: `$this->regulation_reference`
  - `inspecting_body`: `$this->inspecting_body`
  - `interval_months`: `$this->interval_months`
  - `last_inspected_on`: `$this->last_inspected_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `days_to_due`: `$this->getAttribute('days_to_due')`
  - `status`: `$this->getAttribute('due_status') ?? 'ok'`
  - `findings`: `$this->getAttribute('findings') ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/safety-register/schedules`

- **Route Name**: `eam.schedules.store`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@storeSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `inspection_type`: `[$required, 'string', 'max:60']`
    - `regulation_reference`: `['nullable', 'string', 'max:200']`
    - `inspecting_body`: `['nullable', 'string', 'max:120']`
    - `interval_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `last_inspected_on`: `['nullable', 'date_format:Y-m-d']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\ScheduleResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `inspection_type`: `$this->inspection_type`
  - `regulation_reference`: `$this->regulation_reference`
  - `inspecting_body`: `$this->inspecting_body`
  - `interval_months`: `$this->interval_months`
  - `last_inspected_on`: `$this->last_inspected_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `days_to_due`: `$this->getAttribute('days_to_due')`
  - `status`: `$this->getAttribute('due_status') ?? 'ok'`
  - `findings`: `$this->getAttribute('findings') ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/safety-register/schedules/{id}`

- **Route Name**: `eam.schedules.update`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@updateSchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `inspection_type`: `[$required, 'string', 'max:60']`
    - `regulation_reference`: `['nullable', 'string', 'max:200']`
    - `inspecting_body`: `['nullable', 'string', 'max:120']`
    - `interval_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `last_inspected_on`: `['nullable', 'date_format:Y-m-d']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\ScheduleResource`
  - `id`: `(string) $this->id`
  - `asset_id`: `(string) $this->asset_id`
  - `asset_code`: `$this->asset?->asset_code`
  - `asset_name`: `$this->asset?->name`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `inspection_type`: `$this->inspection_type`
  - `regulation_reference`: `$this->regulation_reference`
  - `inspecting_body`: `$this->inspecting_body`
  - `interval_months`: `$this->interval_months`
  - `last_inspected_on`: `$this->last_inspected_on?->toDateString()`
  - `next_due_on`: `$this->next_due_on?->toDateString()`
  - `days_to_due`: `$this->getAttribute('days_to_due')`
  - `status`: `$this->getAttribute('due_status') ?? 'ok'`
  - `findings`: `$this->getAttribute('findings') ?? []`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/eam/safety-register/schedules/{id}`

- **Route Name**: `eam.schedules.destroy`
- **Action**: `Modules\IndustrialEam\Http\Controllers\SafetyRegisterController@destroySchedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('schedule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/schedule-calendar`

- **Route Name**: `eam.calendar`
- **Action**: `Modules\IndustrialEam\Http\Controllers\CockpitController@calendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\CalendarRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:' . date('Y-m-d', strtotime((string) $this->input('from', 'today') . ' +92 days'))]`
    - `work_center_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->feed(CarbonImmutable::parse((string) $data['from']), CarbonImmutable::parse((string) $data['to']), $data['work_center_id'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/work-orders`

- **Route Name**: `eam.work-orders.index`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `q`: `['nullable', 'string', 'max:120']`
    - `status`: `['nullable', Rule::in(array_merge(AssetStatus::values(), WorkOrderStatus::values()))]`
    - `criticality_class`: `['nullable', Rule::in(CriticalityClass::values())]`
    - `hierarchy_level`: `['nullable', Rule::in(HierarchyLevel::values())]`
    - `parent_asset_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', Rule::in(Jurisdiction::values())]`
    - `asset_id`: `['nullable', 'uuid']`
    - `trigger_type`: `['nullable', Rule::in(TriggerType::values())]`
    - `is_active`: `['nullable', 'boolean']`
    - `overdue`: `['nullable', 'boolean']`
    - `maintenance_type`: `['nullable', Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `health`: `['nullable', Rule::in(SpareHealth::values())]`
    - `only_low`: `['nullable', 'boolean']`
    - `outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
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

### `POST /api/v1/eam/work-orders`

- **Route Name**: `eam.work-orders.store`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `maintenance_type`: `[$required, Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `failure_description`: `['nullable', 'string', 'max:5000']`
    - `scheduled_for`: `['nullable', 'date']`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `external_vendor_id`: `['nullable', 'uuid']`
    - `requires_loto`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/breakdown`

- **Route Name**: `eam.work-orders.breakdown`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@breakdown`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ReportBreakdownRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_tag_qr`: `['required_without:asset_id', 'nullable', 'string', 'max:120']`
    - `asset_id`: `['required_without:asset_tag_qr', 'nullable', 'uuid']`
    - `failure_description`: `['required', 'string', 'max:5000']`
    - `failure_code_iso14224`: `['nullable', 'string', 'max:40']`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `external_vendor_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/work-orders/{id}`

- **Route Name**: `eam.work-orders.show`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/work-orders/{id}`

- **Route Name**: `eam.work-orders.update`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SaveWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `[$required, 'uuid']`
    - `plan_id`: `['nullable', 'uuid']`
    - `maintenance_type`: `[$required, Rule::in(MaintenanceType::values())]`
    - `priority`: `['nullable', Rule::in(WorkOrderPriority::values())]`
    - `failure_description`: `['nullable', 'string', 'max:5000']`
    - `scheduled_for`: `['nullable', 'date']`
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `external_vendor_id`: `['nullable', 'uuid']`
    - `requires_loto`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/assign`

- **Route Name**: `eam.work-orders.assign`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\AssignWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assigned_technician_id`: `['nullable', 'uuid']`
    - `external_vendor_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/cancel`

- **Route Name**: `eam.work-orders.cancel`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\CancelWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/complete`

- **Route Name**: `eam.work-orders.complete`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\CompleteWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `failure_code_iso14224`: `['nullable', 'string', 'max:40']`
    - `root_cause_analysis`: `['nullable', 'string', 'max:5000']`
    - `resolution_notes`: `['nullable', 'string', 'max:5000']`
    - `internal_labor_hours`: `['required', 'numeric', 'min:0', 'max:100000']`
    - `internal_labor_cost`: `['nullable', 'numeric', 'min:0']`
    - `external_vendor_cost`: `['nullable', 'numeric', 'min:0']`
    - `operator_signature`: `['required', 'string', 'min:2', 'max:200']`
    - `technician_signature`: `['required', 'string', 'min:2', 'max:200']`
    - `inspection_outcome`: `['nullable', Rule::in(InspectionOutcome::values())]`
    - `inspection_type`: `['nullable', 'string', 'max:60']`
    - `inspector_name`: `['nullable', 'string', 'max:160']`
    - `inspector_license_or_body`: `['nullable', 'string', 'max:160']`
    - `next_mandatory_inspection_date`: `['nullable', 'date_format:Y-m-d']`
    - `checklist_results`: `['nullable', 'array']`
    - `machine_restarted_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/consume-parts`

- **Route Name**: `eam.work-orders.consume-parts`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@consumeParts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\ConsumePartsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `parts`: `['required', 'array', 'min:1', 'max:100']`
    - `parts.*.warehouse_item_id`: `['required', 'uuid']`
    - `parts.*.warehouse_id`: `['nullable', 'uuid']`
    - `parts.*.consumed_qty`: `['required', 'numeric', 'gt:0']`
    - `parts.*.unit_cost`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/pending-parts`

- **Route Name**: `eam.work-orders.pending-parts`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@pendingParts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/sign-loto`

- **Route Name**: `eam.work-orders.sign-loto`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@signLoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\IndustrialEam\Http\Requests\SignLotoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `completed_steps`: `['required', 'array']`
    - `completed_steps.*`: `['integer', 'min:1']`
    - `padlock_reference`: `['nullable', 'string', 'max:120']`
    - `photo_references`: `['nullable', 'array', 'max:20']`
    - `photo_references.*`: `['string', 'max:500']`
    - `signature`: `['required', 'string', 'min:2', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/start`

- **Route Name**: `eam.work-orders.start`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/work-orders/{id}/verify-close`

- **Route Name**: `eam.work-orders.verify-close`
- **Action**: `Modules\IndustrialEam\Http\Controllers\WorkOrderController@verifyClose`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:industrial_eam`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\IndustrialEam\Http\Resources\WorkOrderResource`
  - `id`: `(string) $this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `(string) $this->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => (string) $this->asset->id, 'asset_code' => $this->asset->asset_code, 'name' => $this->asset->name, 'status' => $this->asset->status->value, 'criticality_class' => $this->asset->criticality_class->value, 'work_center_id' => $this->asset->work_center_id]`
  - `plan_id`: `$this->plan_id`
  - `plan_title`: `$this->plan_id !== null ? $this->plan->title : null`
  - `plan_tasks`: `$this->plan_id !== null ? $this->plan->checklist_tasks_json ?? [] : []`
  - `maintenance_type`: `$this->maintenance_type->value`
  - `priority`: `$this->priority->value`
  - `status`: `$this->status->value`
  - `failure_code_iso14224`: `$this->failure_code_iso14224`
  - `failure_description`: `$this->failure_description`
  - `root_cause_analysis`: `$this->root_cause_analysis`
  - `resolution_notes`: `$this->resolution_notes`
  - `reported_by_operator_id`: `$this->reported_by_operator_id`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `assigned_technician_name`: `$this->getAttribute('assigned_technician_name')`
  - `external_vendor_id`: `$this->external_vendor_id`
  - `external_vendor_name`: `$this->getAttribute('external_vendor_name')`
  - `external_vendor_cost`: `$this->external_vendor_cost`
  - `internal_labor_hours`: `$this->internal_labor_hours`
  - `internal_labor_cost`: `$this->internal_labor_cost`
  - `spare_parts_total_cost`: `$this->spare_parts_total_cost`
  - `total_cost`: `$this->totalCost()`
  - `machine_stopped_at`: `$this->machine_stopped_at?->toIso8601String()`
  - `machine_restarted_at`: `$this->machine_restarted_at?->toIso8601String()`
  - `actual_downtime_minutes`: `$this->actual_downtime_minutes`
  - `running_downtime_minutes`: `(int) ($this->getAttribute('running_downtime_minutes') ?? 0)`
  - `requires_loto`: `$this->requires_loto`
  - `loto_steps`: `$this->loto_instructions_json['steps'] ?? []`
  - `loto_template_code`: `$this->loto_instructions_json['template_code'] ?? null`
  - `safety_permit_signed`: `$this->safety_permit_signed`
  - `loto_checklist_completed`: `$this->loto_checklist_completed_json`
  - `operator_signature_hash`: `$this->operator_signature_hash`
  - `technician_signature_hash`: `$this->technician_signature_hash`
  - `reported_via`: `$this->reported_via`
  - `scheduled_for`: `$this->scheduled_for?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
  - `spare_parts`: `$this->parts->map(static fn(EamWorkOrderPart $part): array => ['id' => (string) $part->id, 'warehouse_item_id' => (string) $part->warehouse_item_id, 'warehouse_id' => $part->warehouse_id, 'name' => $part->getAttribute('name'), 'sku' => $part->getAttribute('sku'), 'reserved_qty' => $part->reserved_qty, 'consumed_qty' => $part->consumed_qty, 'unit_cost' => $part->unit_cost])->values()->all()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

