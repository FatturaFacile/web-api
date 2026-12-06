# Modulo: QUALITY MAINTENANCE

Totale endpoint: **65**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/qmc/assets` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/assets/{assetId}/history` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/assets/{assetId}/meter` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@recordMeter` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/assets/{assetId}/profile` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@showProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/assets/{assetId}/profile` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@saveProfile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/assets/{assetId}/readings` | `-` | `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@readings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/condition-rules` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@indexRules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/condition-rules` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@storeRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/condition-rules/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@showRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/condition-rules/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@updateRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `DELETE` | `/api/v1/qmc/condition-rules/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@destroyRule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/eight-d` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/eight-d/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/eight-d/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/actions` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@addAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/eight-d/{id}/actions/{aid}` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@updateAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/actions/{aid}/complete` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@completeAction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/advance` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/cancel` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/close` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/eight-d/{id}/disciplines/{n}` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@saveDiscipline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/eight-d/{id}/verify-effectiveness` | `-` | `Modules\QualityMaintenance\Http\Controllers\EightDController@verifyEffectiveness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/inspection-plans` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspection-plans` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/inspection-plans/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/inspection-plans/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `DELETE` | `/api/v1/qmc/inspection-plans/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspection-plans/{id}/activate` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspection-plans/{id}/revisions` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/inspections` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspections` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/inspections/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspections/{id}/complete` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/inspections/{id}/ncr` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@raiseNcr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/inspections/{id}/results` | `-` | `Modules\QualityMaintenance\Http\Controllers\InspectionController@recordResults` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/instruments/calibration-status` | `-` | `Modules\QualityMaintenance\Http\Controllers\InstrumentStatusController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/kpis/cmms` | `-` | `Modules\QualityMaintenance\Http\Controllers\KpiController@cmms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/kpis/overview` | `-` | `Modules\QualityMaintenance\Http\Controllers\KpiController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/kpis/qms` | `-` | `Modules\QualityMaintenance\Http\Controllers\KpiController@qms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/ncrs` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/ncrs` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/ncrs/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/ncrs/{id}/containment` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@containment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/ncrs/{id}/details` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@updateDetails` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/ncrs/{id}/escalate-to-8d` | `-` | `Modules\QualityMaintenance\Http\Controllers\NcrController@escalate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/plans` | `-` | `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/plans` | `-` | `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/plans/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/plans/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/plans/{id}/generate-work-order` | `-` | `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@generateWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/readings` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@indexReadings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/readings` | `-` | `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@storeReadings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/work-orders` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `GET|HEAD` | `/api/v1/qmc/work-orders/{id}` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/cancel` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/complete` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `PUT` | `/api/v1/qmc/work-orders/{id}/details` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@updateDetails` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/downtime` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@logDowntime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/parts` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@consumePart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/start` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/tasks/{tid}/toggle` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@toggleTask` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/verify` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |
| `POST` | `/api/v1/qmc/work-orders/{id}/wait-parts` | `-` | `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@waitParts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/qmc/assets`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\PlantAssetResource`
  - `asset_id`: `$asset->id`
  - `code`: `$asset->asset_number`
  - `name`: `$asset->name`
  - `serial_number`: `$asset->serial_number`
  - `parent_asset_id`: `$asset->parent_asset_id`
  - `asset_status`: `$asset->status`
  - `has_profile`: `$profile !== null`
  - `criticality`: `$profile->criticality ?? 'medium'`
  - `operational_status`: `$profile->operational_status ?? 'operational'`
  - `node_type`: `$profile->node_type ?? 'machine'`
  - `manufacturer`: `$profile?->manufacturer`
  - `model`: `$profile?->model`
  - `operating_hours`: `$this->dec($profile->operating_hours ?? 0)`
  - `cycle_count`: `(int) ($profile->cycle_count ?? 0)`
  - `hours_meter_code`: `$profile->hours_meter_code ?? 'hours'`
  - `cycles_meter_code`: `PlantAssetProfile::CyclesMeterCode`
  - `spare_parts`: `$profile->spare_parts ?? []`
  - `technical_specs`: `$profile->technical_specs ?? []`
  - `open_work_orders`: `$this->openWorkOrders`
  - `children`: `$this->when($this->children !== [], fn() => self::collection($this->children))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($filters['tree']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/assets/{assetId}/history`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `assetId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\AssetHistoryResource`
  - `asset`: `new PlantAssetResource($history['asset'])`
  - `plans`: `MaintenancePlanResource::collection($history['plans'])`
  - `work_orders`: `WorkOrderResource::collection($history['work_orders'])`
  - `meter_readings`: `MeterReadingResource::collection($history['meter_readings'])`
  - `condition_readings`: `ConditionReadingResource::collection($history['condition_readings'])`
  - `summary`: `$history['summary']`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\PlantAssetResource`**:
    - `asset_id`: `$asset->id`
    - `code`: `$asset->asset_number`
    - `name`: `$asset->name`
    - `serial_number`: `$asset->serial_number`
    - `parent_asset_id`: `$asset->parent_asset_id`
    - `asset_status`: `$asset->status`
    - `has_profile`: `$profile !== null`
    - `criticality`: `$profile->criticality ?? 'medium'`
    - `operational_status`: `$profile->operational_status ?? 'operational'`
    - `node_type`: `$profile->node_type ?? 'machine'`
    - `manufacturer`: `$profile?->manufacturer`
    - `model`: `$profile?->model`
    - `operating_hours`: `$this->dec($profile->operating_hours ?? 0)`
    - `cycle_count`: `(int) ($profile->cycle_count ?? 0)`
    - `hours_meter_code`: `$profile->hours_meter_code ?? 'hours'`
    - `cycles_meter_code`: `PlantAssetProfile::CyclesMeterCode`
    - `spare_parts`: `$profile->spare_parts ?? []`
    - `technical_specs`: `$profile->technical_specs ?? []`
    - `open_work_orders`: `$this->openWorkOrders`
    - `children`: `$this->when($this->children !== [], fn() => self::collection($this->children))`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\MaintenancePlanResource`**:
    - `id`: `$plan->id`
    - `plan_code`: `$plan->plan_code`
    - `name`: `$plan->name`
    - `asset_id`: `$plan->asset_id`
    - `asset_code`: `$this->asset?->asset_number`
    - `asset_name`: `$this->asset?->name`
    - `maintenance_type`: `$plan->maintenance_type`
    - `strategy`: `$extension->strategy ?? ($plan->maintenance_type === 'predictive' ? 'predictive' : 'preventive')`
    - `trigger_type`: `$plan->trigger_type`
    - `recurrence_unit`: `$extension->recurrence_unit ?? 'custom'`
    - `recurrence_interval`: `$extension->recurrence_interval ?? max(1, (int) $plan->frequency_days)`
    - `frequency_days`: `$plan->frequency_days`
    - `lead_time_days`: `(int) $plan->lead_time_days`
    - `meter_code`: `$plan->meter_code`
    - `meter_interval_units`: `$this->dec($plan->meter_interval_units)`
    - `last_meter_reading`: `$this->dec($plan->last_meter_reading)`
    - `next_due_meter`: `$this->dec($plan->next_due_meter)`
    - `current_meter`: `$this->dec($this->currentMeter)`
    - `last_executed_date`: `$this->day($plan->last_executed_date)`
    - `next_due_date`: `$this->day($plan->next_due_date)`
    - `days_to_due`: `$plan->next_due_date === null ? null : (int) $today->diffInDays($plan->next_due_date->copy()->startOfDay(), false)`
    - `is_due`: `$timeDue || $meterDue`
    - `due_reason`: `$timeDue ? 'time' : ($meterDue ? 'meter' : null)`
    - `has_open_work_order`: `$this->hasOpenWorkOrder`
    - `estimated_duration_hours`: `$this->dec($plan->estimated_duration_hours)`
    - `estimated_cost`: `$this->dec($plan->estimated_cost)`
    - `is_active`: `$plan->is_active`
    - `checklist`: `collect($plan->checklist ?? [])->sortBy('sort')->values()->all()`
    - `safety_instructions`: `$extension?->safety_instructions`
    - `loto_required`: `(bool) $extension?->loto_required`
    - `required_skills`: `$extension->required_skills ?? []`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`**:
    - `id`: `$workOrder->id`
    - `work_order_number`: `$workOrder->work_order_number`
    - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
    - `status`: `$this->effectiveStatus`
    - `base_status`: `$workOrder->status`
    - `maintenance_type`: `$workOrder->maintenance_type`
    - `priority`: `$workOrder->priority`
    - `title`: `$detail?->title`
    - `asset_id`: `$workOrder->asset_id`
    - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
    - `plan_id`: `$workOrder->plan_id`
    - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
    - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
    - `started_at`: `$this->stamp($workOrder->started_at)`
    - `completed_at`: `$this->stamp($workOrder->completed_at)`
    - `assigned_technician_id`: `$workOrder->assigned_technician_id`
    - `technicians`: `$this->technicians`
    - `problem_description`: `$workOrder->problem_description`
    - `resolution_notes`: `$workOrder->resolution_notes`
    - `failure_code`: `$detail?->failure_code`
    - `symptom`: `$detail?->symptom`
    - `cause`: `$detail?->cause`
    - `remedy`: `$detail?->remedy`
    - `ncr_id`: `$detail?->ncr_id`
    - `condition_rule_id`: `$detail?->condition_rule_id`
    - `stops_asset`: `(bool) $detail?->stops_asset`
    - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
    - `verified_by`: `$detail?->verified_by`
    - `verified_at`: `$this->stamp($detail?->verified_at)`
    - `is_locked`: `(bool) $workOrder->is_locked`
    - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
    - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
    - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
    - `labor_cost`: `$this->dec($workOrder->labor_cost)`
    - `parts_cost`: `$this->dec($workOrder->parts_cost)`
    - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
    - `total_cost`: `$this->dec($workOrder->total_cost)`
    - `tasks_total`: `$this->tasks->count()`
    - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
    - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
    - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
    - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\MeterReadingResource`**:
    - `id`: `$this->id`
    - `asset_id`: `$this->asset_id`
    - `meter_code`: `$this->meter_code`
    - `reading_value`: `$this->dec($this->reading_value)`
    - `read_at`: `$this->stamp($this->read_at)`
    - `source`: `$this->source`
    - `notes`: `$this->notes`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\ConditionReadingResource`**:
    - `id`: `$this->id`
    - `asset_id`: `$this->asset_id`
    - `rule_id`: `$this->rule_id`
    - `rule_name`: `$this->relationLoaded('rule') ? $this->rule?->name : null`
    - `parameter_code`: `$this->relationLoaded('rule') ? $this->rule?->parameter_code : null`
    - `unit`: `$this->relationLoaded('rule') ? $this->rule?->unit : null`
    - `value`: `$this->dec($this->value)`
    - `read_at`: `$this->stamp($this->read_at)`
    - `status`: `$this->status`
    - `work_order_id`: `$this->work_order_id`
    - `source`: `$this->source`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/assets/{assetId}/meter`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@recordMeter`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `assetId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\RecordMeterRequest`
  - **Regole**:
    - `operating_hours`: `['required_without:cycle_count', 'nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `cycle_count`: `['required_without:operating_hours', 'nullable', 'integer', 'min:0']`
    - `read_at`: `['sometimes', 'nullable', 'date']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\PlantAssetResource`
  - `asset_id`: `$asset->id`
  - `code`: `$asset->asset_number`
  - `name`: `$asset->name`
  - `serial_number`: `$asset->serial_number`
  - `parent_asset_id`: `$asset->parent_asset_id`
  - `asset_status`: `$asset->status`
  - `has_profile`: `$profile !== null`
  - `criticality`: `$profile->criticality ?? 'medium'`
  - `operational_status`: `$profile->operational_status ?? 'operational'`
  - `node_type`: `$profile->node_type ?? 'machine'`
  - `manufacturer`: `$profile?->manufacturer`
  - `model`: `$profile?->model`
  - `operating_hours`: `$this->dec($profile->operating_hours ?? 0)`
  - `cycle_count`: `(int) ($profile->cycle_count ?? 0)`
  - `hours_meter_code`: `$profile->hours_meter_code ?? 'hours'`
  - `cycles_meter_code`: `PlantAssetProfile::CyclesMeterCode`
  - `spare_parts`: `$profile->spare_parts ?? []`
  - `technical_specs`: `$profile->technical_specs ?? []`
  - `open_work_orders`: `$this->openWorkOrders`
  - `children`: `$this->when($this->children !== [], fn() => self::collection($this->children))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/assets/{assetId}/profile`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@showProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `assetId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\PlantAssetResource`
  - `asset_id`: `$asset->id`
  - `code`: `$asset->asset_number`
  - `name`: `$asset->name`
  - `serial_number`: `$asset->serial_number`
  - `parent_asset_id`: `$asset->parent_asset_id`
  - `asset_status`: `$asset->status`
  - `has_profile`: `$profile !== null`
  - `criticality`: `$profile->criticality ?? 'medium'`
  - `operational_status`: `$profile->operational_status ?? 'operational'`
  - `node_type`: `$profile->node_type ?? 'machine'`
  - `manufacturer`: `$profile?->manufacturer`
  - `model`: `$profile?->model`
  - `operating_hours`: `$this->dec($profile->operating_hours ?? 0)`
  - `cycle_count`: `(int) ($profile->cycle_count ?? 0)`
  - `hours_meter_code`: `$profile->hours_meter_code ?? 'hours'`
  - `cycles_meter_code`: `PlantAssetProfile::CyclesMeterCode`
  - `spare_parts`: `$profile->spare_parts ?? []`
  - `technical_specs`: `$profile->technical_specs ?? []`
  - `open_work_orders`: `$this->openWorkOrders`
  - `children`: `$this->when($this->children !== [], fn() => self::collection($this->children))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/assets/{assetId}/profile`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@saveProfile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `assetId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveAssetProfileRequest`
  - **Regole**:
    - `criticality`: `['sometimes', Rule::in(PlantAssetProfile::Criticalities)]`
    - `operational_status`: `['sometimes', Rule::in(PlantAssetProfile::OperationalStatuses)]`
    - `node_type`: `['sometimes', Rule::in(PlantAssetProfile::NodeTypes)]`
    - `manufacturer`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `model`: `['sometimes', 'nullable', 'string', 'max:160']`
    - `operating_hours`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `cycle_count`: `['sometimes', 'integer', 'min:0']`
    - `hours_meter_code`: `['sometimes', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `spare_parts`: `['sometimes', 'nullable', 'array', 'max:200']`
    - `spare_parts.*.product_id`: `['required', 'uuid', $this->ownRecord('products')]`
    - `spare_parts.*.quantity`: `['required', 'numeric', 'min:0']`
    - `spare_parts.*.notes`: `['nullable', 'string', 'max:500']`
    - `technical_specs`: `['sometimes', 'nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\PlantAssetResource`
  - `asset_id`: `$asset->id`
  - `code`: `$asset->asset_number`
  - `name`: `$asset->name`
  - `serial_number`: `$asset->serial_number`
  - `parent_asset_id`: `$asset->parent_asset_id`
  - `asset_status`: `$asset->status`
  - `has_profile`: `$profile !== null`
  - `criticality`: `$profile->criticality ?? 'medium'`
  - `operational_status`: `$profile->operational_status ?? 'operational'`
  - `node_type`: `$profile->node_type ?? 'machine'`
  - `manufacturer`: `$profile?->manufacturer`
  - `model`: `$profile?->model`
  - `operating_hours`: `$this->dec($profile->operating_hours ?? 0)`
  - `cycle_count`: `(int) ($profile->cycle_count ?? 0)`
  - `hours_meter_code`: `$profile->hours_meter_code ?? 'hours'`
  - `cycles_meter_code`: `PlantAssetProfile::CyclesMeterCode`
  - `spare_parts`: `$profile->spare_parts ?? []`
  - `technical_specs`: `$profile->technical_specs ?? []`
  - `open_work_orders`: `$this->openWorkOrders`
  - `children`: `$this->when($this->children !== [], fn() => self::collection($this->children))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/assets/{assetId}/readings`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\PlantAssetController@readings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `assetId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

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

### `GET|HEAD /api/v1/qmc/condition-rules`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@indexRules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/condition-rules`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@storeRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveConditionRuleRequest`
  - **Regole**:
    - `asset_id`: `$this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:200']`
    - `parameter_code`: `[$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `unit`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `direction`: `[$required, Rule::in(ConditionRule::Directions)]`
    - `warning_threshold`: `[$required, 'numeric']`
    - `critical_threshold`: `[$required, 'numeric']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')]`
    - `auto_work_order`: `['sometimes', 'boolean']`
    - `cooldown_hours`: `['sometimes', 'integer', 'min:0', 'max:8760']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\ConditionRuleResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_code`: `$this->relationLoaded('asset') ? $this->asset?->asset_number : null`
  - `asset_name`: `$this->relationLoaded('asset') ? $this->asset?->name : null`
  - `name`: `$this->name`
  - `parameter_code`: `$this->parameter_code`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `warning_threshold`: `$this->dec($this->warning_threshold)`
  - `critical_threshold`: `$this->dec($this->critical_threshold)`
  - `plan_id`: `$this->plan_id`
  - `auto_work_order`: `$this->auto_work_order`
  - `cooldown_hours`: `$this->cooldown_hours`
  - `is_active`: `$this->is_active`
  - `last_triggered_at`: `$this->stamp($this->last_triggered_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/condition-rules/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@showRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\ConditionRuleResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_code`: `$this->relationLoaded('asset') ? $this->asset?->asset_number : null`
  - `asset_name`: `$this->relationLoaded('asset') ? $this->asset?->name : null`
  - `name`: `$this->name`
  - `parameter_code`: `$this->parameter_code`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `warning_threshold`: `$this->dec($this->warning_threshold)`
  - `critical_threshold`: `$this->dec($this->critical_threshold)`
  - `plan_id`: `$this->plan_id`
  - `auto_work_order`: `$this->auto_work_order`
  - `cooldown_hours`: `$this->cooldown_hours`
  - `is_active`: `$this->is_active`
  - `last_triggered_at`: `$this->stamp($this->last_triggered_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/condition-rules/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@updateRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveConditionRuleRequest`
  - **Regole**:
    - `asset_id`: `$this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited']`
    - `name`: `[$required, 'string', 'max:200']`
    - `parameter_code`: `[$required, 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/']`
    - `unit`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `direction`: `[$required, Rule::in(ConditionRule::Directions)]`
    - `warning_threshold`: `[$required, 'numeric']`
    - `critical_threshold`: `[$required, 'numeric']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')]`
    - `auto_work_order`: `['sometimes', 'boolean']`
    - `cooldown_hours`: `['sometimes', 'integer', 'min:0', 'max:8760']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\ConditionRuleResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_code`: `$this->relationLoaded('asset') ? $this->asset?->asset_number : null`
  - `asset_name`: `$this->relationLoaded('asset') ? $this->asset?->name : null`
  - `name`: `$this->name`
  - `parameter_code`: `$this->parameter_code`
  - `unit`: `$this->unit`
  - `direction`: `$this->direction`
  - `warning_threshold`: `$this->dec($this->warning_threshold)`
  - `critical_threshold`: `$this->dec($this->critical_threshold)`
  - `plan_id`: `$this->plan_id`
  - `auto_work_order`: `$this->auto_work_order`
  - `cooldown_hours`: `$this->cooldown_hours`
  - `is_active`: `$this->is_active`
  - `last_triggered_at`: `$this->stamp($this->last_triggered_at)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/qmc/condition-rules/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@destroyRule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/eight-d`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDRequest`
  - **Regole**:
    - `title`: `[$creatingStandalone ? 'required' : 'sometimes', 'string', 'max:250']`
    - `origin`: `$this->isCreating() ? ['sometimes', Rule::in(EightDReport::Origins)] : ['prohibited']`
    - `kind`: `['sometimes', Rule::in(EightDReport::Kinds)]`
    - `ncr_ids`: `['sometimes', 'array', 'max:50']`
    - `ncr_ids.*`: `['uuid', 'distinct', $this->ownRecord('qms_nonconformities')]`
    - `leader_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `target_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/eight-d/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/eight-d/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDRequest`
  - **Regole**:
    - `title`: `[$creatingStandalone ? 'required' : 'sometimes', 'string', 'max:250']`
    - `origin`: `$this->isCreating() ? ['sometimes', Rule::in(EightDReport::Origins)] : ['prohibited']`
    - `kind`: `['sometimes', Rule::in(EightDReport::Kinds)]`
    - `ncr_ids`: `['sometimes', 'array', 'max:50']`
    - `ncr_ids.*`: `['uuid', 'distinct', $this->ownRecord('qms_nonconformities')]`
    - `leader_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `target_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/actions`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@addAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDActionRequest`
  - **Regole**:
    - `discipline`: `$creating ? ['required', 'integer', Rule::in(EightDAction::Disciplines)] : ['prohibited']`
    - `type`: `$creating ? ['required', Rule::in(EightDAction::Types)] : ['prohibited']`
    - `title`: `[$required, 'string', 'max:250']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `target_date`: `['sometimes', 'nullable', 'date']`
    - `status`: `$creating ? ['prohibited'] : ['sometimes', Rule::in(['in_progress', 'cancelled'])]`
    - `evidence_document_id`: `['sometimes', 'nullable', 'uuid']`
    - `evidence_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDActionResource`
  - `id`: `$this->id`
  - `eight_d_id`: `$this->eight_d_id`
  - `discipline`: `$this->discipline`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assignee_id`: `$this->assignee_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `evidence_notes`: `$this->evidence_notes`
  - `status`: `$this->status`
  - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/eight-d/{id}/actions/{aid}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@updateAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `aid`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDActionRequest`
  - **Regole**:
    - `discipline`: `$creating ? ['required', 'integer', Rule::in(EightDAction::Disciplines)] : ['prohibited']`
    - `type`: `$creating ? ['required', Rule::in(EightDAction::Types)] : ['prohibited']`
    - `title`: `[$required, 'string', 'max:250']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `target_date`: `['sometimes', 'nullable', 'date']`
    - `status`: `$creating ? ['prohibited'] : ['sometimes', Rule::in(['in_progress', 'cancelled'])]`
    - `evidence_document_id`: `['sometimes', 'nullable', 'uuid']`
    - `evidence_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDActionResource`
  - `id`: `$this->id`
  - `eight_d_id`: `$this->eight_d_id`
  - `discipline`: `$this->discipline`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assignee_id`: `$this->assignee_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `evidence_notes`: `$this->evidence_notes`
  - `status`: `$this->status`
  - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/actions/{aid}/complete`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@completeAction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `aid`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\CompleteEightDActionRequest`
  - **Regole**:
    - `evidence_document_id`: `['sometimes', 'nullable', 'uuid']`
    - `evidence_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDActionResource`
  - `id`: `$this->id`
  - `eight_d_id`: `$this->eight_d_id`
  - `discipline`: `$this->discipline`
  - `type`: `$this->type`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `assignee_id`: `$this->assignee_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `evidence_document_id`: `$this->evidence_document_id`
  - `evidence_notes`: `$this->evidence_notes`
  - `status`: `$this->status`
  - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/advance`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/cancel`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/close`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\CloseEightDRequest`
  - **Regole**:
    - `recognition_notes`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `closure_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/eight-d/{id}/disciplines/{n}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@saveDiscipline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `n`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDDisciplineRequest`
  - **Regole**:
    - `__raw__`: `return match ((int) $this->route('n')) {
    1 => ['leader_id' => ['required', 'uuid', Rule::exists('users', 'id')], 'members' => ['sometimes', 'array', 'max:30'], 'members.*.user_id' => ['required', 'uuid', Rule::exists('users', 'id')], 'members.*.role' => ['nullable', 'string', 'max:80']],
    2 => ['who' => ['sometimes', 'nullable', 'string', 'max:2000'], 'what' => ['sometimes', 'nullable', 'string', 'max:2000'], 'where' => ['sometimes', 'nullable', 'string', 'max:2000'], 'when' => ['sometimes', 'nullable', 'string', 'max:200'], 'why' => ['sometimes', 'nullable', 'string', 'max:2000'], 'how' => ['sometimes', 'nullable', 'string', 'max:2000'], 'how_many' => ['sometimes', 'nullable', 'string', 'max:200']],
    3 => ['actions' => ['sometimes', 'array', 'max:50'], 'actions.*.description' => ['required', 'string', 'max:2000'], 'actions.*.responsible_id' => ['nullable', 'uuid', Rule::exists('users', 'id')], 'actions.*.due_date' => ['nullable', 'date'], 'actions.*.done' => ['nullable', 'boolean'], 'effectiveness_verified' => ['sometimes', 'boolean'], 'verified_at' => ['sometimes', 'nullable', 'date']],
    4 => ['why_chain' => ['sometimes', 'array', 'max:5'], 'why_chain.*' => ['nullable', 'string', 'max:1000'], 'ishikawa' => ['sometimes', 'array'], 'ishikawa.man' => ['sometimes', 'array'], 'ishikawa.machine' => ['sometimes', 'array'], 'ishikawa.material' => ['sometimes', 'array'], 'ishikawa.method' => ['sometimes', 'array'], 'ishikawa.measurement' => ['sometimes', 'array'], 'ishikawa.environment' => ['sometimes', 'array'], 'ishikawa.*.*' => ['string', 'max:500'], 'escape_point' => ['sometimes', 'nullable', 'string', 'max:2000']],
    5, 6 => ['notes' => ['sometimes', 'nullable', 'string', 'max:10000']],
    7 => ['items' => ['sometimes', 'array', 'max:50'], 'items.*.type' => ['required', Rule::in(['fmea', 'control_plan', 'sop', 'training', 'other'])], 'items.*.description' => ['required', 'string', 'max:2000'], 'items.*.done' => ['nullable', 'boolean']],
    8 => ['recognition_notes' => ['sometimes', 'nullable', 'string', 'max:10000']],
    default => ['n' => ['prohibited']],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/eight-d/{id}/verify-effectiveness`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\EightDController@verifyEffectiveness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\VerifyEightDEffectivenessRequest`
  - **Regole**:
    - `result`: `['required', Rule::in(['effective', 'not_effective'])]`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/inspection-plans`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/inspection-plans`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveInspectionPlanRequest`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `code`: `$this->isCreating() ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-\/]+$/', Rule::unique('qmc_inspection_plans', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')] : ['sometimes', 'nullable', 'string']`
    - `name`: `[$required, 'string', 'max:200']`
    - `scope`: `[$required, Rule::in(InspectionPlan::Scopes)]`
    - `item_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('products')]`
    - `item_category`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `production_order_id`: `['sometimes', 'nullable', 'uuid']`
    - `production_order_reference`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `standards`: `['sometimes', 'nullable', 'array']`
    - `standards.iso_9001`: `['sometimes', 'boolean']`
    - `standards.iatf_16949`: `['sometimes', 'boolean']`
    - `standards.gmp`: `['sometimes', 'boolean']`
    - `sampling_method`: `['sometimes', Rule::in(InspectionPlan::SamplingMethods)]`
    - `aql_level`: `['nullable', 'string', 'max:20', 'required_if:sampling_method,aql']`
    - `sample_size`: `['nullable', 'integer', 'min:1', 'max:1000000', 'required_if:sampling_method,fixed']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `items`: `$this->isCreating() ? ['required', 'array', 'min:1', 'max:200'] : ['sometimes', 'array', 'min:1', 'max:200']`
    - `items.*.characteristic_code`: `['required', 'string', 'max:60', 'distinct']`
    - `items.*.name`: `['required', 'string', 'max:200']`
    - `items.*.inspection_type`: `['required', Rule::in(InspectionPlanItem::Types)]`
    - `items.*.unit`: `['nullable', 'string', 'max:20']`
    - `items.*.nominal`: `['nullable', 'numeric']`
    - `items.*.lsl`: `['nullable', 'numeric']`
    - `items.*.usl`: `['nullable', 'numeric']`
    - `items.*.warning_margin_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.severity`: `['nullable', Rule::in(InspectionPlanItem::Severities)]`
    - `items.*.instrument_type`: `['nullable', 'string', 'max:80']`
    - `items.*.is_mandatory`: `['nullable', 'boolean']`
    - `items.*.sort_order`: `['nullable', 'integer', 'min:0']`
    - `items.*.max_defects`: `['nullable', 'integer', 'min:0']`
    - `items.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `item_id`: `$this->item_id`
  - `item_category`: `$this->item_category`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_reference`: `$this->production_order_reference`
  - `standards`: `$this->standards`
  - `sampling_method`: `$this->sampling_method`
  - `aql_level`: `$this->aql_level`
  - `sample_size`: `$this->sample_size`
  - `description`: `$this->description`
  - `is_active`: `$this->is_active`
  - `previous_revision_id`: `$this->previous_revision_id`
  - `items_count`: `$this->relationLoaded('items') ? $this->items->count() : $this->items_count ?? null`
  - `items`: `$this->when($this->relationLoaded('items'), fn() => InspectionPlanItemResource::collection($this->items))`
  - `created_at`: `$this->stamp($this->created_at)`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionPlanItemResource`**:
    - `id`: `$this->id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `instrument_type`: `$this->instrument_type`
    - `is_mandatory`: `$this->is_mandatory`
    - `sort_order`: `$this->sort_order`
    - `max_defects`: `$this->max_defects`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/inspection-plans/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `item_id`: `$this->item_id`
  - `item_category`: `$this->item_category`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_reference`: `$this->production_order_reference`
  - `standards`: `$this->standards`
  - `sampling_method`: `$this->sampling_method`
  - `aql_level`: `$this->aql_level`
  - `sample_size`: `$this->sample_size`
  - `description`: `$this->description`
  - `is_active`: `$this->is_active`
  - `previous_revision_id`: `$this->previous_revision_id`
  - `items_count`: `$this->relationLoaded('items') ? $this->items->count() : $this->items_count ?? null`
  - `items`: `$this->when($this->relationLoaded('items'), fn() => InspectionPlanItemResource::collection($this->items))`
  - `created_at`: `$this->stamp($this->created_at)`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionPlanItemResource`**:
    - `id`: `$this->id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `instrument_type`: `$this->instrument_type`
    - `is_mandatory`: `$this->is_mandatory`
    - `sort_order`: `$this->sort_order`
    - `max_defects`: `$this->max_defects`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/inspection-plans/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveInspectionPlanRequest`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `code`: `$this->isCreating() ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-\/]+$/', Rule::unique('qmc_inspection_plans', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')] : ['sometimes', 'nullable', 'string']`
    - `name`: `[$required, 'string', 'max:200']`
    - `scope`: `[$required, Rule::in(InspectionPlan::Scopes)]`
    - `item_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('products')]`
    - `item_category`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `production_order_id`: `['sometimes', 'nullable', 'uuid']`
    - `production_order_reference`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `standards`: `['sometimes', 'nullable', 'array']`
    - `standards.iso_9001`: `['sometimes', 'boolean']`
    - `standards.iatf_16949`: `['sometimes', 'boolean']`
    - `standards.gmp`: `['sometimes', 'boolean']`
    - `sampling_method`: `['sometimes', Rule::in(InspectionPlan::SamplingMethods)]`
    - `aql_level`: `['nullable', 'string', 'max:20', 'required_if:sampling_method,aql']`
    - `sample_size`: `['nullable', 'integer', 'min:1', 'max:1000000', 'required_if:sampling_method,fixed']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `items`: `$this->isCreating() ? ['required', 'array', 'min:1', 'max:200'] : ['sometimes', 'array', 'min:1', 'max:200']`
    - `items.*.characteristic_code`: `['required', 'string', 'max:60', 'distinct']`
    - `items.*.name`: `['required', 'string', 'max:200']`
    - `items.*.inspection_type`: `['required', Rule::in(InspectionPlanItem::Types)]`
    - `items.*.unit`: `['nullable', 'string', 'max:20']`
    - `items.*.nominal`: `['nullable', 'numeric']`
    - `items.*.lsl`: `['nullable', 'numeric']`
    - `items.*.usl`: `['nullable', 'numeric']`
    - `items.*.warning_margin_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.severity`: `['nullable', Rule::in(InspectionPlanItem::Severities)]`
    - `items.*.instrument_type`: `['nullable', 'string', 'max:80']`
    - `items.*.is_mandatory`: `['nullable', 'boolean']`
    - `items.*.sort_order`: `['nullable', 'integer', 'min:0']`
    - `items.*.max_defects`: `['nullable', 'integer', 'min:0']`
    - `items.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `item_id`: `$this->item_id`
  - `item_category`: `$this->item_category`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_reference`: `$this->production_order_reference`
  - `standards`: `$this->standards`
  - `sampling_method`: `$this->sampling_method`
  - `aql_level`: `$this->aql_level`
  - `sample_size`: `$this->sample_size`
  - `description`: `$this->description`
  - `is_active`: `$this->is_active`
  - `previous_revision_id`: `$this->previous_revision_id`
  - `items_count`: `$this->relationLoaded('items') ? $this->items->count() : $this->items_count ?? null`
  - `items`: `$this->when($this->relationLoaded('items'), fn() => InspectionPlanItemResource::collection($this->items))`
  - `created_at`: `$this->stamp($this->created_at)`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionPlanItemResource`**:
    - `id`: `$this->id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `instrument_type`: `$this->instrument_type`
    - `is_mandatory`: `$this->is_mandatory`
    - `sort_order`: `$this->sort_order`
    - `max_defects`: `$this->max_defects`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/qmc/inspection-plans/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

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

### `POST /api/v1/qmc/inspection-plans/{id}/activate`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `item_id`: `$this->item_id`
  - `item_category`: `$this->item_category`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_reference`: `$this->production_order_reference`
  - `standards`: `$this->standards`
  - `sampling_method`: `$this->sampling_method`
  - `aql_level`: `$this->aql_level`
  - `sample_size`: `$this->sample_size`
  - `description`: `$this->description`
  - `is_active`: `$this->is_active`
  - `previous_revision_id`: `$this->previous_revision_id`
  - `items_count`: `$this->relationLoaded('items') ? $this->items->count() : $this->items_count ?? null`
  - `items`: `$this->when($this->relationLoaded('items'), fn() => InspectionPlanItemResource::collection($this->items))`
  - `created_at`: `$this->stamp($this->created_at)`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionPlanItemResource`**:
    - `id`: `$this->id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `instrument_type`: `$this->instrument_type`
    - `is_mandatory`: `$this->is_mandatory`
    - `sort_order`: `$this->sort_order`
    - `max_defects`: `$this->max_defects`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/inspection-plans/{id}/revisions`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionPlanController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveInspectionPlanRequest`
  - `prepareForValidation()`: `if (is_string($this->input('code'))) {
    $this->merge(['code' => strtoupper(trim($this->input('code')))]);
}`
  - **Regole**:
    - `code`: `$this->isCreating() ? ['required', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.\-\/]+$/', Rule::unique('qmc_inspection_plans', 'code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')] : ['sometimes', 'nullable', 'string']`
    - `name`: `[$required, 'string', 'max:200']`
    - `scope`: `[$required, Rule::in(InspectionPlan::Scopes)]`
    - `item_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('products')]`
    - `item_category`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `production_order_id`: `['sometimes', 'nullable', 'uuid']`
    - `production_order_reference`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `standards`: `['sometimes', 'nullable', 'array']`
    - `standards.iso_9001`: `['sometimes', 'boolean']`
    - `standards.iatf_16949`: `['sometimes', 'boolean']`
    - `standards.gmp`: `['sometimes', 'boolean']`
    - `sampling_method`: `['sometimes', Rule::in(InspectionPlan::SamplingMethods)]`
    - `aql_level`: `['nullable', 'string', 'max:20', 'required_if:sampling_method,aql']`
    - `sample_size`: `['nullable', 'integer', 'min:1', 'max:1000000', 'required_if:sampling_method,fixed']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `items`: `$this->isCreating() ? ['required', 'array', 'min:1', 'max:200'] : ['sometimes', 'array', 'min:1', 'max:200']`
    - `items.*.characteristic_code`: `['required', 'string', 'max:60', 'distinct']`
    - `items.*.name`: `['required', 'string', 'max:200']`
    - `items.*.inspection_type`: `['required', Rule::in(InspectionPlanItem::Types)]`
    - `items.*.unit`: `['nullable', 'string', 'max:20']`
    - `items.*.nominal`: `['nullable', 'numeric']`
    - `items.*.lsl`: `['nullable', 'numeric']`
    - `items.*.usl`: `['nullable', 'numeric']`
    - `items.*.warning_margin_pct`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.severity`: `['nullable', Rule::in(InspectionPlanItem::Severities)]`
    - `items.*.instrument_type`: `['nullable', 'string', 'max:80']`
    - `items.*.is_mandatory`: `['nullable', 'boolean']`
    - `items.*.sort_order`: `['nullable', 'integer', 'min:0']`
    - `items.*.max_defects`: `['nullable', 'integer', 'min:0']`
    - `items.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionPlanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `scope`: `$this->scope`
  - `item_id`: `$this->item_id`
  - `item_category`: `$this->item_category`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_reference`: `$this->production_order_reference`
  - `standards`: `$this->standards`
  - `sampling_method`: `$this->sampling_method`
  - `aql_level`: `$this->aql_level`
  - `sample_size`: `$this->sample_size`
  - `description`: `$this->description`
  - `is_active`: `$this->is_active`
  - `previous_revision_id`: `$this->previous_revision_id`
  - `items_count`: `$this->relationLoaded('items') ? $this->items->count() : $this->items_count ?? null`
  - `items`: `$this->when($this->relationLoaded('items'), fn() => InspectionPlanItemResource::collection($this->items))`
  - `created_at`: `$this->stamp($this->created_at)`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionPlanItemResource`**:
    - `id`: `$this->id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `instrument_type`: `$this->instrument_type`
    - `is_mandatory`: `$this->is_mandatory`
    - `sort_order`: `$this->sort_order`
    - `max_defects`: `$this->max_defects`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/inspections`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/inspections`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\StartInspectionRequest`
  - **Regole**:
    - `plan_id`: `['required', 'uuid', $this->ownRecord('qmc_inspection_plans')]`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `serial_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `reference_type`: `['sometimes', 'nullable', Rule::in(Inspection::ReferenceTypes)]`
    - `reference_id`: `['sometimes', 'nullable', 'string', 'max:64']`
    - `reference_label`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `quantity_inspected`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `auto_ncr`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `plan_id`: `$this->plan_id`
  - `plan_code`: `$this->relationLoaded('plan') ? $this->plan?->code : null`
  - `plan_name`: `$this->relationLoaded('plan') ? $this->plan?->name : null`
  - `plan_revision`: `$this->plan_revision`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `computed_status`: `$this->computed_status`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_label`: `$this->reference_label`
  - `inspector_id`: `$this->inspector_id`
  - `instrument_id`: `$this->instrument_id`
  - `inspected_at`: `$this->stamp($this->inspected_at)`
  - `quantity_inspected`: `$this->dec($this->quantity_inspected)`
  - `quantity_rejected`: `$this->dec($this->quantity_rejected)`
  - `disposition_notes`: `$this->disposition_notes`
  - `overridden_by`: `$this->overridden_by`
  - `auto_ncr`: `$this->auto_ncr`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `completed_by`: `$this->completed_by`
  - `created_at`: `$this->stamp($this->created_at)`
  - `summary`: `$this->when($results !== null, fn(): array => ['total' => $results->count(), 'recorded' => $results->whereNotNull('outcome')->count(), 'failed' => $results->where('outcome', 'fail')->count(), 'near_limit' => $results->where('outcome', 'warning_near_limit')->count()])`
  - `results`: `$this->when($results !== null, fn() => InspectionResultResource::collection($results))`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionResultResource`**:
    - `id`: `$this->id`
    - `plan_item_id`: `$this->plan_item_id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `is_mandatory`: `$this->is_mandatory`
    - `max_defects`: `$this->max_defects`
    - `sort_order`: `$this->sort_order`
    - `measured_value`: `$this->dec($this->measured_value)`
    - `defect_count`: `$this->defect_count`
    - `qualitative_result`: `$this->qualitative_result`
    - `outcome`: `$this->outcome`
    - `instrument_id`: `$this->instrument_id`
    - `measured_at`: `$this->stamp($this->measured_at)`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/inspections/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `plan_id`: `$this->plan_id`
  - `plan_code`: `$this->relationLoaded('plan') ? $this->plan?->code : null`
  - `plan_name`: `$this->relationLoaded('plan') ? $this->plan?->name : null`
  - `plan_revision`: `$this->plan_revision`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `computed_status`: `$this->computed_status`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_label`: `$this->reference_label`
  - `inspector_id`: `$this->inspector_id`
  - `instrument_id`: `$this->instrument_id`
  - `inspected_at`: `$this->stamp($this->inspected_at)`
  - `quantity_inspected`: `$this->dec($this->quantity_inspected)`
  - `quantity_rejected`: `$this->dec($this->quantity_rejected)`
  - `disposition_notes`: `$this->disposition_notes`
  - `overridden_by`: `$this->overridden_by`
  - `auto_ncr`: `$this->auto_ncr`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `completed_by`: `$this->completed_by`
  - `created_at`: `$this->stamp($this->created_at)`
  - `summary`: `$this->when($results !== null, fn(): array => ['total' => $results->count(), 'recorded' => $results->whereNotNull('outcome')->count(), 'failed' => $results->where('outcome', 'fail')->count(), 'near_limit' => $results->where('outcome', 'warning_near_limit')->count()])`
  - `results`: `$this->when($results !== null, fn() => InspectionResultResource::collection($results))`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionResultResource`**:
    - `id`: `$this->id`
    - `plan_item_id`: `$this->plan_item_id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `is_mandatory`: `$this->is_mandatory`
    - `max_defects`: `$this->max_defects`
    - `sort_order`: `$this->sort_order`
    - `measured_value`: `$this->dec($this->measured_value)`
    - `defect_count`: `$this->defect_count`
    - `qualitative_result`: `$this->qualitative_result`
    - `outcome`: `$this->outcome`
    - `instrument_id`: `$this->instrument_id`
    - `measured_at`: `$this->stamp($this->measured_at)`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/inspections/{id}/complete`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\CompleteInspectionRequest`
  - **Regole**:
    - `auto_ncr`: `['sometimes', 'boolean']`
    - `override_status`: `['sometimes', 'nullable', Rule::in(Inspection::FinalStatuses)]`
    - `disposition_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `quantity_inspected`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `quantity_rejected`: `['sometimes', 'nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `plan_id`: `$this->plan_id`
  - `plan_code`: `$this->relationLoaded('plan') ? $this->plan?->code : null`
  - `plan_name`: `$this->relationLoaded('plan') ? $this->plan?->name : null`
  - `plan_revision`: `$this->plan_revision`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `computed_status`: `$this->computed_status`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_label`: `$this->reference_label`
  - `inspector_id`: `$this->inspector_id`
  - `instrument_id`: `$this->instrument_id`
  - `inspected_at`: `$this->stamp($this->inspected_at)`
  - `quantity_inspected`: `$this->dec($this->quantity_inspected)`
  - `quantity_rejected`: `$this->dec($this->quantity_rejected)`
  - `disposition_notes`: `$this->disposition_notes`
  - `overridden_by`: `$this->overridden_by`
  - `auto_ncr`: `$this->auto_ncr`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `completed_by`: `$this->completed_by`
  - `created_at`: `$this->stamp($this->created_at)`
  - `summary`: `$this->when($results !== null, fn(): array => ['total' => $results->count(), 'recorded' => $results->whereNotNull('outcome')->count(), 'failed' => $results->where('outcome', 'fail')->count(), 'near_limit' => $results->where('outcome', 'warning_near_limit')->count()])`
  - `results`: `$this->when($results !== null, fn() => InspectionResultResource::collection($results))`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionResultResource`**:
    - `id`: `$this->id`
    - `plan_item_id`: `$this->plan_item_id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `is_mandatory`: `$this->is_mandatory`
    - `max_defects`: `$this->max_defects`
    - `sort_order`: `$this->sort_order`
    - `measured_value`: `$this->dec($this->measured_value)`
    - `defect_count`: `$this->defect_count`
    - `qualitative_result`: `$this->qualitative_result`
    - `outcome`: `$this->outcome`
    - `instrument_id`: `$this->instrument_id`
    - `measured_at`: `$this->stamp($this->measured_at)`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/inspections/{id}/ncr`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@raiseNcr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\NcrResource`
  - `id`: `$ncr->id`
  - `number`: `$ncr->number`
  - `title`: `$ncr->title`
  - `description`: `$ncr->description`
  - `source`: `$ncr->source`
  - `severity`: `$ncr->severity`
  - `status`: `$ncr->status`
  - `effective_status`: `$this->effectiveStatus`
  - `extended_status`: `$detail?->extended_status`
  - `detected_at`: `$this->day($ncr->detected_at)`
  - `detected_by`: `$ncr->detected_by`
  - `owner_id`: `$ncr->owner_id`
  - `containment_action`: `$ncr->containment_action`
  - `root_cause`: `$ncr->root_cause`
  - `closed_at`: `$this->stamp($ncr->closed_at)`
  - `closure_notes`: `$ncr->closure_notes`
  - `product_id`: `$detail?->product_id`
  - `lot_number`: `$detail?->lot_number`
  - `quantity_affected`: `$this->dec($detail->quantity_affected ?? 0)`
  - `quantity_defective`: `$this->dec($detail->quantity_defective ?? 0)`
  - `defect_code`: `$detail?->defect_code`
  - `containment_disposition`: `$detail?->containment_disposition`
  - `containment_applied_at`: `$this->stamp($detail?->containment_applied_at)`
  - `estimated_cost`: `$this->dec($detail->estimated_cost ?? 0)`
  - `actual_cost`: `$this->dec($detail->actual_cost ?? 0)`
  - `due_date`: `$this->day($detail?->due_date)`
  - `is_overdue`: `$open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast()`
  - `inspection_id`: `$detail?->inspection_id`
  - `inspection_number`: `$this->inspectionNumber`
  - `capa_actions`: `$this->capaActions->map(fn(QmsCapaAction $action): array => ['id' => $action->id, 'number' => $action->number, 'type' => $action->type, 'title' => $action->title, 'status' => $action->status, 'owner_id' => $action->owner_id, 'due_date' => $this->day($action->due_date)])->values()->all()`
  - `eight_d_reports`: `$this->eightDReports->map(static fn(EightDReport $report): array => ['id' => $report->id, 'number' => $report->number, 'title' => $report->title, 'status' => $report->status, 'current_discipline' => $report->current_discipline])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/inspections/{id}/results`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InspectionController@recordResults`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\RecordInspectionResultsRequest`
  - **Regole**:
    - `instrument_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('qms_instruments')]`
    - `results`: `['required', 'array', 'min:1', 'max:200']`
    - `results.*.characteristic_code`: `['required', 'string', 'max:60', 'distinct']`
    - `results.*.measured_value`: `['nullable', 'numeric']`
    - `results.*.defect_count`: `['nullable', 'integer', 'min:0']`
    - `results.*.qualitative_result`: `['nullable', Rule::in(InspectionResult::QualitativeResults)]`
    - `results.*.instrument_id`: `['nullable', 'uuid', $this->ownRecord('qms_instruments')]`
    - `results.*.measured_at`: `['nullable', 'date']`
    - `results.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `plan_id`: `$this->plan_id`
  - `plan_code`: `$this->relationLoaded('plan') ? $this->plan?->code : null`
  - `plan_name`: `$this->relationLoaded('plan') ? $this->plan?->name : null`
  - `plan_revision`: `$this->plan_revision`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `computed_status`: `$this->computed_status`
  - `lot_number`: `$this->lot_number`
  - `serial_number`: `$this->serial_number`
  - `reference_type`: `$this->reference_type`
  - `reference_id`: `$this->reference_id`
  - `reference_label`: `$this->reference_label`
  - `inspector_id`: `$this->inspector_id`
  - `instrument_id`: `$this->instrument_id`
  - `inspected_at`: `$this->stamp($this->inspected_at)`
  - `quantity_inspected`: `$this->dec($this->quantity_inspected)`
  - `quantity_rejected`: `$this->dec($this->quantity_rejected)`
  - `disposition_notes`: `$this->disposition_notes`
  - `overridden_by`: `$this->overridden_by`
  - `auto_ncr`: `$this->auto_ncr`
  - `ncr_id`: `$this->ncr_id`
  - `completed_at`: `$this->stamp($this->completed_at)`
  - `completed_by`: `$this->completed_by`
  - `created_at`: `$this->stamp($this->created_at)`
  - `summary`: `$this->when($results !== null, fn(): array => ['total' => $results->count(), 'recorded' => $results->whereNotNull('outcome')->count(), 'failed' => $results->where('outcome', 'fail')->count(), 'near_limit' => $results->where('outcome', 'warning_near_limit')->count()])`
  - `results`: `$this->when($results !== null, fn() => InspectionResultResource::collection($results))`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\InspectionResultResource`**:
    - `id`: `$this->id`
    - `plan_item_id`: `$this->plan_item_id`
    - `characteristic_code`: `$this->characteristic_code`
    - `name`: `$this->name`
    - `inspection_type`: `$this->inspection_type`
    - `unit`: `$this->unit`
    - `nominal`: `$this->dec($this->nominal)`
    - `lsl`: `$this->dec($this->lsl)`
    - `usl`: `$this->dec($this->usl)`
    - `warning_margin_pct`: `$this->dec($this->warning_margin_pct)`
    - `severity`: `$this->severity`
    - `is_mandatory`: `$this->is_mandatory`
    - `max_defects`: `$this->max_defects`
    - `sort_order`: `$this->sort_order`
    - `measured_value`: `$this->dec($this->measured_value)`
    - `defect_count`: `$this->defect_count`
    - `qualitative_result`: `$this->qualitative_result`
    - `outcome`: `$this->outcome`
    - `instrument_id`: `$this->instrument_id`
    - `measured_at`: `$this->stamp($this->measured_at)`
    - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/instruments/calibration-status`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\InstrumentStatusController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/kpis/cmms`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\KpiController@cmms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\PeriodRequest`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->cmms($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/kpis/overview`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\KpiController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\PeriodRequest`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->overview($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/kpis/qms`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\KpiController@qms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\PeriodRequest`
  - **Regole**:
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->qms($period['from'] ?? null, $period['to'] ?? null), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/ncrs`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/ncrs`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveNcrRequest`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:250']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `source`: `['sometimes', Rule::in(QmsNonconformity::Sources)]`
    - `severity`: `['sometimes', Rule::in(QmsNonconformity::Severities)]`
    - `detected_at`: `['sometimes', 'date']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `root_cause`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `containment_action`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `product_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('products')]`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `quantity_affected`: `['sometimes', 'numeric', 'min:0']`
    - `quantity_defective`: `['sometimes', 'numeric', 'min:0']`
    - `defect_code`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `containment_disposition`: `['sometimes', 'nullable', Rule::in(NcrDetail::Dispositions)]`
    - `estimated_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `actual_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `due_date`: `['sometimes', 'nullable', 'date']`
    - `extended_status`: `['sometimes', Rule::in($this->isCreating() ? ['draft', 'open'] : ['draft', 'open', 'under_investigation', 'containment_applied', 'verification'])]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\NcrResource`
  - `id`: `$ncr->id`
  - `number`: `$ncr->number`
  - `title`: `$ncr->title`
  - `description`: `$ncr->description`
  - `source`: `$ncr->source`
  - `severity`: `$ncr->severity`
  - `status`: `$ncr->status`
  - `effective_status`: `$this->effectiveStatus`
  - `extended_status`: `$detail?->extended_status`
  - `detected_at`: `$this->day($ncr->detected_at)`
  - `detected_by`: `$ncr->detected_by`
  - `owner_id`: `$ncr->owner_id`
  - `containment_action`: `$ncr->containment_action`
  - `root_cause`: `$ncr->root_cause`
  - `closed_at`: `$this->stamp($ncr->closed_at)`
  - `closure_notes`: `$ncr->closure_notes`
  - `product_id`: `$detail?->product_id`
  - `lot_number`: `$detail?->lot_number`
  - `quantity_affected`: `$this->dec($detail->quantity_affected ?? 0)`
  - `quantity_defective`: `$this->dec($detail->quantity_defective ?? 0)`
  - `defect_code`: `$detail?->defect_code`
  - `containment_disposition`: `$detail?->containment_disposition`
  - `containment_applied_at`: `$this->stamp($detail?->containment_applied_at)`
  - `estimated_cost`: `$this->dec($detail->estimated_cost ?? 0)`
  - `actual_cost`: `$this->dec($detail->actual_cost ?? 0)`
  - `due_date`: `$this->day($detail?->due_date)`
  - `is_overdue`: `$open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast()`
  - `inspection_id`: `$detail?->inspection_id`
  - `inspection_number`: `$this->inspectionNumber`
  - `capa_actions`: `$this->capaActions->map(fn(QmsCapaAction $action): array => ['id' => $action->id, 'number' => $action->number, 'type' => $action->type, 'title' => $action->title, 'status' => $action->status, 'owner_id' => $action->owner_id, 'due_date' => $this->day($action->due_date)])->values()->all()`
  - `eight_d_reports`: `$this->eightDReports->map(static fn(EightDReport $report): array => ['id' => $report->id, 'number' => $report->number, 'title' => $report->title, 'status' => $report->status, 'current_discipline' => $report->current_discipline])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/ncrs/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\NcrResource`
  - `id`: `$ncr->id`
  - `number`: `$ncr->number`
  - `title`: `$ncr->title`
  - `description`: `$ncr->description`
  - `source`: `$ncr->source`
  - `severity`: `$ncr->severity`
  - `status`: `$ncr->status`
  - `effective_status`: `$this->effectiveStatus`
  - `extended_status`: `$detail?->extended_status`
  - `detected_at`: `$this->day($ncr->detected_at)`
  - `detected_by`: `$ncr->detected_by`
  - `owner_id`: `$ncr->owner_id`
  - `containment_action`: `$ncr->containment_action`
  - `root_cause`: `$ncr->root_cause`
  - `closed_at`: `$this->stamp($ncr->closed_at)`
  - `closure_notes`: `$ncr->closure_notes`
  - `product_id`: `$detail?->product_id`
  - `lot_number`: `$detail?->lot_number`
  - `quantity_affected`: `$this->dec($detail->quantity_affected ?? 0)`
  - `quantity_defective`: `$this->dec($detail->quantity_defective ?? 0)`
  - `defect_code`: `$detail?->defect_code`
  - `containment_disposition`: `$detail?->containment_disposition`
  - `containment_applied_at`: `$this->stamp($detail?->containment_applied_at)`
  - `estimated_cost`: `$this->dec($detail->estimated_cost ?? 0)`
  - `actual_cost`: `$this->dec($detail->actual_cost ?? 0)`
  - `due_date`: `$this->day($detail?->due_date)`
  - `is_overdue`: `$open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast()`
  - `inspection_id`: `$detail?->inspection_id`
  - `inspection_number`: `$this->inspectionNumber`
  - `capa_actions`: `$this->capaActions->map(fn(QmsCapaAction $action): array => ['id' => $action->id, 'number' => $action->number, 'type' => $action->type, 'title' => $action->title, 'status' => $action->status, 'owner_id' => $action->owner_id, 'due_date' => $this->day($action->due_date)])->values()->all()`
  - `eight_d_reports`: `$this->eightDReports->map(static fn(EightDReport $report): array => ['id' => $report->id, 'number' => $report->number, 'title' => $report->title, 'status' => $report->status, 'current_discipline' => $report->current_discipline])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/ncrs/{id}/containment`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@containment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ContainmentRequest`
  - **Regole**:
    - `disposition`: `['required', Rule::in(NcrDetail::Dispositions)]`
    - `action`: `['required', 'string', 'max:10000']`
    - `quantity_affected`: `['sometimes', 'numeric', 'min:0']`
    - `quantity_defective`: `['sometimes', 'numeric', 'min:0']`
    - `estimated_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\NcrResource`
  - `id`: `$ncr->id`
  - `number`: `$ncr->number`
  - `title`: `$ncr->title`
  - `description`: `$ncr->description`
  - `source`: `$ncr->source`
  - `severity`: `$ncr->severity`
  - `status`: `$ncr->status`
  - `effective_status`: `$this->effectiveStatus`
  - `extended_status`: `$detail?->extended_status`
  - `detected_at`: `$this->day($ncr->detected_at)`
  - `detected_by`: `$ncr->detected_by`
  - `owner_id`: `$ncr->owner_id`
  - `containment_action`: `$ncr->containment_action`
  - `root_cause`: `$ncr->root_cause`
  - `closed_at`: `$this->stamp($ncr->closed_at)`
  - `closure_notes`: `$ncr->closure_notes`
  - `product_id`: `$detail?->product_id`
  - `lot_number`: `$detail?->lot_number`
  - `quantity_affected`: `$this->dec($detail->quantity_affected ?? 0)`
  - `quantity_defective`: `$this->dec($detail->quantity_defective ?? 0)`
  - `defect_code`: `$detail?->defect_code`
  - `containment_disposition`: `$detail?->containment_disposition`
  - `containment_applied_at`: `$this->stamp($detail?->containment_applied_at)`
  - `estimated_cost`: `$this->dec($detail->estimated_cost ?? 0)`
  - `actual_cost`: `$this->dec($detail->actual_cost ?? 0)`
  - `due_date`: `$this->day($detail?->due_date)`
  - `is_overdue`: `$open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast()`
  - `inspection_id`: `$detail?->inspection_id`
  - `inspection_number`: `$this->inspectionNumber`
  - `capa_actions`: `$this->capaActions->map(fn(QmsCapaAction $action): array => ['id' => $action->id, 'number' => $action->number, 'type' => $action->type, 'title' => $action->title, 'status' => $action->status, 'owner_id' => $action->owner_id, 'due_date' => $this->day($action->due_date)])->values()->all()`
  - `eight_d_reports`: `$this->eightDReports->map(static fn(EightDReport $report): array => ['id' => $report->id, 'number' => $report->number, 'title' => $report->title, 'status' => $report->status, 'current_discipline' => $report->current_discipline])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/ncrs/{id}/details`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@updateDetails`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveNcrRequest`
  - **Regole**:
    - `title`: `[$required, 'string', 'max:250']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `source`: `['sometimes', Rule::in(QmsNonconformity::Sources)]`
    - `severity`: `['sometimes', Rule::in(QmsNonconformity::Severities)]`
    - `detected_at`: `['sometimes', 'date']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `root_cause`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `containment_action`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `product_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('products')]`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `quantity_affected`: `['sometimes', 'numeric', 'min:0']`
    - `quantity_defective`: `['sometimes', 'numeric', 'min:0']`
    - `defect_code`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `containment_disposition`: `['sometimes', 'nullable', Rule::in(NcrDetail::Dispositions)]`
    - `estimated_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `actual_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `due_date`: `['sometimes', 'nullable', 'date']`
    - `extended_status`: `['sometimes', Rule::in($this->isCreating() ? ['draft', 'open'] : ['draft', 'open', 'under_investigation', 'containment_applied', 'verification'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\NcrResource`
  - `id`: `$ncr->id`
  - `number`: `$ncr->number`
  - `title`: `$ncr->title`
  - `description`: `$ncr->description`
  - `source`: `$ncr->source`
  - `severity`: `$ncr->severity`
  - `status`: `$ncr->status`
  - `effective_status`: `$this->effectiveStatus`
  - `extended_status`: `$detail?->extended_status`
  - `detected_at`: `$this->day($ncr->detected_at)`
  - `detected_by`: `$ncr->detected_by`
  - `owner_id`: `$ncr->owner_id`
  - `containment_action`: `$ncr->containment_action`
  - `root_cause`: `$ncr->root_cause`
  - `closed_at`: `$this->stamp($ncr->closed_at)`
  - `closure_notes`: `$ncr->closure_notes`
  - `product_id`: `$detail?->product_id`
  - `lot_number`: `$detail?->lot_number`
  - `quantity_affected`: `$this->dec($detail->quantity_affected ?? 0)`
  - `quantity_defective`: `$this->dec($detail->quantity_defective ?? 0)`
  - `defect_code`: `$detail?->defect_code`
  - `containment_disposition`: `$detail?->containment_disposition`
  - `containment_applied_at`: `$this->stamp($detail?->containment_applied_at)`
  - `estimated_cost`: `$this->dec($detail->estimated_cost ?? 0)`
  - `actual_cost`: `$this->dec($detail->actual_cost ?? 0)`
  - `due_date`: `$this->day($detail?->due_date)`
  - `is_overdue`: `$open && $detail?->due_date !== null && $detail->due_date->endOfDay()->isPast()`
  - `inspection_id`: `$detail?->inspection_id`
  - `inspection_number`: `$this->inspectionNumber`
  - `capa_actions`: `$this->capaActions->map(fn(QmsCapaAction $action): array => ['id' => $action->id, 'number' => $action->number, 'type' => $action->type, 'title' => $action->title, 'status' => $action->status, 'owner_id' => $action->owner_id, 'due_date' => $this->day($action->due_date)])->values()->all()`
  - `eight_d_reports`: `$this->eightDReports->map(static fn(EightDReport $report): array => ['id' => $report->id, 'number' => $report->number, 'title' => $report->title, 'status' => $report->status, 'current_discipline' => $report->current_discipline])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/ncrs/{id}/escalate-to-8d`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\NcrController@escalate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveEightDRequest`
  - **Regole**:
    - `title`: `[$creatingStandalone ? 'required' : 'sometimes', 'string', 'max:250']`
    - `origin`: `$this->isCreating() ? ['sometimes', Rule::in(EightDReport::Origins)] : ['prohibited']`
    - `kind`: `['sometimes', Rule::in(EightDReport::Kinds)]`
    - `ncr_ids`: `['sometimes', 'array', 'max:50']`
    - `ncr_ids.*`: `['uuid', 'distinct', $this->ownRecord('qms_nonconformities')]`
    - `leader_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `target_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\EightDResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `origin`: `$this->origin`
  - `kind`: `$this->kind`
  - `current_discipline`: `$this->current_discipline`
  - `status`: `$this->status`
  - `leader_id`: `$this->leader_id`
  - `target_date`: `$this->day($this->target_date)`
  - `is_overdue`: `in_array($this->status, EightDReport::ActiveStatuses, true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
  - `d1_team`: `$this->d1_team`
  - `d2_problem`: `$this->d2_problem`
  - `d3_containment`: `$this->d3_containment`
  - `d4_root_cause`: `$this->d4_root_cause`
  - `d5_notes`: `$this->d5_notes`
  - `d6_notes`: `$this->d6_notes`
  - `d7_prevention`: `$this->d7_prevention`
  - `d8_closure`: `$this->d8_closure`
  - `effectiveness_verified_at`: `$this->stamp($this->effectiveness_verified_at)`
  - `effectiveness_result`: `$this->effectiveness_result`
  - `effectiveness_notes`: `$this->effectiveness_notes`
  - `opened_by`: `$this->opened_by`
  - `closed_at`: `$this->stamp($this->closed_at)`
  - `cancelled_at`: `$this->stamp($this->cancelled_at)`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->stamp($this->created_at)`
  - `actions_count`: `$this->relationLoaded('actions') ? $this->actions->count() : $this->actions_count ?? null`
  - `actions`: `$this->when($this->relationLoaded('actions'), fn() => EightDActionResource::collection($this->actions))`
  - `ncrs`: `$this->when($this->relationLoaded('ncrs'), fn(): array => $this->ncrs->map(static fn(QmsNonconformity $ncr): array => ['id' => $ncr->id, 'number' => $ncr->number, 'title' => $ncr->title, 'severity' => $ncr->severity, 'status' => $ncr->status])->values()->all())`
  - **Nested Resource `Modules\QualityMaintenance\Http\Resources\EightDActionResource`**:
    - `id`: `$this->id`
    - `eight_d_id`: `$this->eight_d_id`
    - `discipline`: `$this->discipline`
    - `type`: `$this->type`
    - `title`: `$this->title`
    - `description`: `$this->description`
    - `assignee_id`: `$this->assignee_id`
    - `target_date`: `$this->day($this->target_date)`
    - `is_overdue`: `in_array($this->status, ['open', 'in_progress'], true) && $this->target_date !== null && $this->target_date->endOfDay()->isPast()`
    - `completed_at`: `$this->stamp($this->completed_at)`
    - `evidence_document_id`: `$this->evidence_document_id`
    - `evidence_notes`: `$this->evidence_notes`
    - `status`: `$this->status`
    - `capa_action_id`: `$this->capa_action_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/plans`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/plans`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveMaintenancePlanRequest`
  - **Regole**:
    - `plan_code`: `$this->isCreating() ? ['sometimes', 'nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('eam_maintenance_plans', 'plan_code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')] : ['sometimes', 'nullable', 'string']`
    - `asset_id`: `$this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['sometimes', 'uuid']`
    - `name`: `[$required, 'string', 'max:200']`
    - `maintenance_type`: `['sometimes', Rule::in(['preventive', 'predictive', 'condition_based', 'calibration'])]`
    - `strategy`: `['sometimes', Rule::in(PlanExtension::Strategies)]`
    - `trigger_type`: `['sometimes', Rule::in(['time', 'meter', 'time_or_meter'])]`
    - `meter_code`: `['nullable', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', 'required_if:trigger_type,meter,time_or_meter']`
    - `meter_interval_units`: `['nullable', 'numeric', 'gt:0', 'max:999999999999', 'required_if:trigger_type,meter,time_or_meter']`
    - `recurrence_unit`: `['sometimes', Rule::in(PlanExtension::RecurrenceUnits)]`
    - `recurrence_interval`: `['sometimes', 'integer', 'min:1', 'max:3650']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_hours`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999']`
    - `estimated_cost`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `next_due_date`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `safety_instructions`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `loto_required`: `['sometimes', 'boolean']`
    - `required_skills`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `required_skills.*`: `['string', 'max:120']`
    - `checklist`: `['sometimes', 'nullable', 'array', 'max:200']`
    - `checklist.*.title`: `['required', 'string', 'max:250']`
    - `checklist.*.required`: `['nullable', 'boolean']`
    - `checklist.*.sort`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\MaintenancePlanResource`
  - `id`: `$plan->id`
  - `plan_code`: `$plan->plan_code`
  - `name`: `$plan->name`
  - `asset_id`: `$plan->asset_id`
  - `asset_code`: `$this->asset?->asset_number`
  - `asset_name`: `$this->asset?->name`
  - `maintenance_type`: `$plan->maintenance_type`
  - `strategy`: `$extension->strategy ?? ($plan->maintenance_type === 'predictive' ? 'predictive' : 'preventive')`
  - `trigger_type`: `$plan->trigger_type`
  - `recurrence_unit`: `$extension->recurrence_unit ?? 'custom'`
  - `recurrence_interval`: `$extension->recurrence_interval ?? max(1, (int) $plan->frequency_days)`
  - `frequency_days`: `$plan->frequency_days`
  - `lead_time_days`: `(int) $plan->lead_time_days`
  - `meter_code`: `$plan->meter_code`
  - `meter_interval_units`: `$this->dec($plan->meter_interval_units)`
  - `last_meter_reading`: `$this->dec($plan->last_meter_reading)`
  - `next_due_meter`: `$this->dec($plan->next_due_meter)`
  - `current_meter`: `$this->dec($this->currentMeter)`
  - `last_executed_date`: `$this->day($plan->last_executed_date)`
  - `next_due_date`: `$this->day($plan->next_due_date)`
  - `days_to_due`: `$plan->next_due_date === null ? null : (int) $today->diffInDays($plan->next_due_date->copy()->startOfDay(), false)`
  - `is_due`: `$timeDue || $meterDue`
  - `due_reason`: `$timeDue ? 'time' : ($meterDue ? 'meter' : null)`
  - `has_open_work_order`: `$this->hasOpenWorkOrder`
  - `estimated_duration_hours`: `$this->dec($plan->estimated_duration_hours)`
  - `estimated_cost`: `$this->dec($plan->estimated_cost)`
  - `is_active`: `$plan->is_active`
  - `checklist`: `collect($plan->checklist ?? [])->sortBy('sort')->values()->all()`
  - `safety_instructions`: `$extension?->safety_instructions`
  - `loto_required`: `(bool) $extension?->loto_required`
  - `required_skills`: `$extension->required_skills ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/plans/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\MaintenancePlanResource`
  - `id`: `$plan->id`
  - `plan_code`: `$plan->plan_code`
  - `name`: `$plan->name`
  - `asset_id`: `$plan->asset_id`
  - `asset_code`: `$this->asset?->asset_number`
  - `asset_name`: `$this->asset?->name`
  - `maintenance_type`: `$plan->maintenance_type`
  - `strategy`: `$extension->strategy ?? ($plan->maintenance_type === 'predictive' ? 'predictive' : 'preventive')`
  - `trigger_type`: `$plan->trigger_type`
  - `recurrence_unit`: `$extension->recurrence_unit ?? 'custom'`
  - `recurrence_interval`: `$extension->recurrence_interval ?? max(1, (int) $plan->frequency_days)`
  - `frequency_days`: `$plan->frequency_days`
  - `lead_time_days`: `(int) $plan->lead_time_days`
  - `meter_code`: `$plan->meter_code`
  - `meter_interval_units`: `$this->dec($plan->meter_interval_units)`
  - `last_meter_reading`: `$this->dec($plan->last_meter_reading)`
  - `next_due_meter`: `$this->dec($plan->next_due_meter)`
  - `current_meter`: `$this->dec($this->currentMeter)`
  - `last_executed_date`: `$this->day($plan->last_executed_date)`
  - `next_due_date`: `$this->day($plan->next_due_date)`
  - `days_to_due`: `$plan->next_due_date === null ? null : (int) $today->diffInDays($plan->next_due_date->copy()->startOfDay(), false)`
  - `is_due`: `$timeDue || $meterDue`
  - `due_reason`: `$timeDue ? 'time' : ($meterDue ? 'meter' : null)`
  - `has_open_work_order`: `$this->hasOpenWorkOrder`
  - `estimated_duration_hours`: `$this->dec($plan->estimated_duration_hours)`
  - `estimated_cost`: `$this->dec($plan->estimated_cost)`
  - `is_active`: `$plan->is_active`
  - `checklist`: `collect($plan->checklist ?? [])->sortBy('sort')->values()->all()`
  - `safety_instructions`: `$extension?->safety_instructions`
  - `loto_required`: `(bool) $extension?->loto_required`
  - `required_skills`: `$extension->required_skills ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/plans/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveMaintenancePlanRequest`
  - **Regole**:
    - `plan_code`: `$this->isCreating() ? ['sometimes', 'nullable', 'string', 'max:60', 'regex:/^[A-Za-z0-9_.-]+$/', Rule::unique('eam_maintenance_plans', 'plan_code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')] : ['sometimes', 'nullable', 'string']`
    - `asset_id`: `$this->isCreating() ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['sometimes', 'uuid']`
    - `name`: `[$required, 'string', 'max:200']`
    - `maintenance_type`: `['sometimes', Rule::in(['preventive', 'predictive', 'condition_based', 'calibration'])]`
    - `strategy`: `['sometimes', Rule::in(PlanExtension::Strategies)]`
    - `trigger_type`: `['sometimes', Rule::in(['time', 'meter', 'time_or_meter'])]`
    - `meter_code`: `['nullable', 'string', 'max:40', 'regex:/^[A-Za-z0-9_.-]+$/', 'required_if:trigger_type,meter,time_or_meter']`
    - `meter_interval_units`: `['nullable', 'numeric', 'gt:0', 'max:999999999999', 'required_if:trigger_type,meter,time_or_meter']`
    - `recurrence_unit`: `['sometimes', Rule::in(PlanExtension::RecurrenceUnits)]`
    - `recurrence_interval`: `['sometimes', 'integer', 'min:1', 'max:3650']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_hours`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999']`
    - `estimated_cost`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `next_due_date`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `safety_instructions`: `['sometimes', 'nullable', 'string', 'max:10000']`
    - `loto_required`: `['sometimes', 'boolean']`
    - `required_skills`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `required_skills.*`: `['string', 'max:120']`
    - `checklist`: `['sometimes', 'nullable', 'array', 'max:200']`
    - `checklist.*.title`: `['required', 'string', 'max:250']`
    - `checklist.*.required`: `['nullable', 'boolean']`
    - `checklist.*.sort`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\MaintenancePlanResource`
  - `id`: `$plan->id`
  - `plan_code`: `$plan->plan_code`
  - `name`: `$plan->name`
  - `asset_id`: `$plan->asset_id`
  - `asset_code`: `$this->asset?->asset_number`
  - `asset_name`: `$this->asset?->name`
  - `maintenance_type`: `$plan->maintenance_type`
  - `strategy`: `$extension->strategy ?? ($plan->maintenance_type === 'predictive' ? 'predictive' : 'preventive')`
  - `trigger_type`: `$plan->trigger_type`
  - `recurrence_unit`: `$extension->recurrence_unit ?? 'custom'`
  - `recurrence_interval`: `$extension->recurrence_interval ?? max(1, (int) $plan->frequency_days)`
  - `frequency_days`: `$plan->frequency_days`
  - `lead_time_days`: `(int) $plan->lead_time_days`
  - `meter_code`: `$plan->meter_code`
  - `meter_interval_units`: `$this->dec($plan->meter_interval_units)`
  - `last_meter_reading`: `$this->dec($plan->last_meter_reading)`
  - `next_due_meter`: `$this->dec($plan->next_due_meter)`
  - `current_meter`: `$this->dec($this->currentMeter)`
  - `last_executed_date`: `$this->day($plan->last_executed_date)`
  - `next_due_date`: `$this->day($plan->next_due_date)`
  - `days_to_due`: `$plan->next_due_date === null ? null : (int) $today->diffInDays($plan->next_due_date->copy()->startOfDay(), false)`
  - `is_due`: `$timeDue || $meterDue`
  - `due_reason`: `$timeDue ? 'time' : ($meterDue ? 'meter' : null)`
  - `has_open_work_order`: `$this->hasOpenWorkOrder`
  - `estimated_duration_hours`: `$this->dec($plan->estimated_duration_hours)`
  - `estimated_cost`: `$this->dec($plan->estimated_cost)`
  - `is_active`: `$plan->is_active`
  - `checklist`: `collect($plan->checklist ?? [])->sortBy('sort')->values()->all()`
  - `safety_instructions`: `$extension?->safety_instructions`
  - `loto_required`: `(bool) $extension?->loto_required`
  - `required_skills`: `$extension->required_skills ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/plans/{id}/generate-work-order`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\MaintenancePlanController@generateWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\GenerateWorkOrderRequest`
  - **Regole**:
    - `scheduled_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/readings`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@indexReadings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/readings`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\ConditionMonitoringController@storeReadings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\RecordConditionReadingsRequest`
  - `prepareForValidation()`: `if (!$this->has('readings') && $this->has('rule_id')) {
    $this->merge(['readings' => [$this->only(['rule_id', 'value', 'read_at', 'source'])]]);
}`
  - **Regole**:
    - `readings`: `['required', 'array', 'min:1', 'max:500']`
    - `readings.*.rule_id`: `['required', 'uuid', $this->ownRecord('qmc_condition_rules')]`
    - `readings.*.value`: `['required', 'numeric']`
    - `readings.*.read_at`: `['nullable', 'date']`
    - `readings.*.source`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\ConditionReadingResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `rule_id`: `$this->rule_id`
  - `rule_name`: `$this->relationLoaded('rule') ? $this->rule?->name : null`
  - `parameter_code`: `$this->relationLoaded('rule') ? $this->rule?->parameter_code : null`
  - `unit`: `$this->relationLoaded('rule') ? $this->rule?->unit : null`
  - `value`: `$this->dec($this->value)`
  - `read_at`: `$this->stamp($this->read_at)`
  - `status`: `$this->status`
  - `work_order_id`: `$this->work_order_id`
  - `source`: `$this->source`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/work-orders`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\FilterRequest`
  - **Regole**:
    - `q`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `extended_status`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `kind`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `scope`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `origin`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `source`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `severity`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `priority`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `criticality`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `node_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `strategy`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `sampling_method`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `reference_type`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `lot_number`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `parent_asset_id`: `['sometimes', 'nullable', 'uuid']`
    - `plan_id`: `['sometimes', 'nullable', 'uuid']`
    - `rule_id`: `['sometimes', 'nullable', 'uuid']`
    - `item_id`: `['sometimes', 'nullable', 'uuid']`
    - `product_id`: `['sometimes', 'nullable', 'uuid']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid']`
    - `owner_id`: `['sometimes', 'nullable', 'uuid']`
    - `leader_id`: `['sometimes', 'nullable', 'uuid']`
    - `inspector_id`: `['sometimes', 'nullable', 'uuid']`
    - `assignee_id`: `['sometimes', 'nullable', 'uuid']`
    - `from`: `['sometimes', 'nullable', 'date']`
    - `to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'nullable', 'boolean']`
    - `due`: `['sometimes', 'nullable', 'boolean']`
    - `overdue`: `['sometimes', 'nullable', 'boolean']`
    - `tree`: `['sometimes', 'nullable', 'boolean']`
    - `include_closed`: `['sometimes', 'nullable', 'boolean']`
    - `group_by`: `['sometimes', 'nullable', 'in:status']`
    - `per_page`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['sometimes', 'nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($filters['group_by'] ?? null) === 'status')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveWorkOrderRequest`
  - **Regole**:
    - `asset_id`: `$creating ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited']`
    - `kind`: `$creating ? ['required', Rule::in(WorkOrderDetail::Kinds)] : ['prohibited']`
    - `plan_id`: `$creating ? ['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')] : ['prohibited']`
    - `draft`: `$creating ? ['sometimes', 'boolean'] : ['prohibited']`
    - `tasks`: `$creating ? ['sometimes', 'array', 'max:200'] : ['prohibited']`
    - `tasks.*.title`: `['required', 'string', 'max:250']`
    - `tasks.*.is_required`: `['nullable', 'boolean']`
    - `tasks.*.notes`: `['nullable', 'string', 'max:2000']`
    - `title`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `priority`: `['sometimes', Rule::in(['low', 'medium', 'high', 'critical'])]`
    - `scheduled_date`: `['sometimes', 'nullable', 'date']`
    - `assigned_technician_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `technician_ids`: `['sometimes', 'array', 'max:20']`
    - `technician_ids.*`: `['uuid', 'distinct', Rule::exists('users', 'id')]`
    - `problem_description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `symptom`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `cause`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `remedy`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `failure_code`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('qms_nonconformities')]`
    - `condition_rule_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('qmc_condition_rules')]`
    - `estimated_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `stops_asset`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/qmc/work-orders/{id}`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/cancel`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/complete`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\CompleteWorkOrderRequest`
  - **Regole**:
    - `downtime_hours`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:99999999']`
    - `labor_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `parts_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `external_service_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `capitalize_as_upgrade`: `['sometimes', 'boolean']`
    - `condition_after_maintenance`: `['sometimes', 'string', 'max:40']`
    - `resolution_notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `cause`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `remedy`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `failure_code`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `meter_reading`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/qmc/work-orders/{id}/details`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@updateDetails`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\SaveWorkOrderRequest`
  - **Regole**:
    - `asset_id`: `$creating ? ['required', 'uuid', $this->ownRecord('eam_fixed_assets')] : ['prohibited']`
    - `kind`: `$creating ? ['required', Rule::in(WorkOrderDetail::Kinds)] : ['prohibited']`
    - `plan_id`: `$creating ? ['sometimes', 'nullable', 'uuid', $this->ownRecord('eam_maintenance_plans')] : ['prohibited']`
    - `draft`: `$creating ? ['sometimes', 'boolean'] : ['prohibited']`
    - `tasks`: `$creating ? ['sometimes', 'array', 'max:200'] : ['prohibited']`
    - `tasks.*.title`: `['required', 'string', 'max:250']`
    - `tasks.*.is_required`: `['nullable', 'boolean']`
    - `tasks.*.notes`: `['nullable', 'string', 'max:2000']`
    - `title`: `['sometimes', 'nullable', 'string', 'max:200']`
    - `priority`: `['sometimes', Rule::in(['low', 'medium', 'high', 'critical'])]`
    - `scheduled_date`: `['sometimes', 'nullable', 'date']`
    - `assigned_technician_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('users', 'id')]`
    - `technician_ids`: `['sometimes', 'array', 'max:20']`
    - `technician_ids.*`: `['uuid', 'distinct', Rule::exists('users', 'id')]`
    - `problem_description`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `symptom`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `cause`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `remedy`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `failure_code`: `['sometimes', 'nullable', 'string', 'max:60']`
    - `ncr_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('qms_nonconformities')]`
    - `condition_rule_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('qmc_condition_rules')]`
    - `estimated_cost`: `['sometimes', 'numeric', 'min:0', 'max:999999999999']`
    - `stops_asset`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/downtime`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@logDowntime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\LogDowntimeRequest`
  - **Regole**:
    - `minutes`: `['required', 'integer', 'min:1', 'max:525600']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/parts`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@consumePart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ConsumePartRequest`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->ownRecord('products')]`
    - `quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid', $this->ownRecord('warehouses')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/start`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\StartWorkOrderRequest`
  - **Regole**:
    - `stops_asset`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/tasks/{tid}/toggle`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@toggleTask`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`, `tid`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/verify`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/qmc/work-orders/{id}/wait-parts`

- **Route Name**: `-`
- **Action**: `Modules\QualityMaintenance\Http\Controllers\WorkOrderController@waitParts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:quality_maintenance`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\QualityMaintenance\Http\Requests\ActionRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\QualityMaintenance\Http\Resources\WorkOrderResource`
  - `id`: `$workOrder->id`
  - `work_order_number`: `$workOrder->work_order_number`
  - `kind`: `$detail->kind ?? self::TypeToKind[$workOrder->maintenance_type] ?? 'preventive'`
  - `status`: `$this->effectiveStatus`
  - `base_status`: `$workOrder->status`
  - `maintenance_type`: `$workOrder->maintenance_type`
  - `priority`: `$workOrder->priority`
  - `title`: `$detail?->title`
  - `asset_id`: `$workOrder->asset_id`
  - `asset`: `$this->asset === null ? null : ['id' => $this->asset->id, 'code' => $this->asset->asset_number, 'name' => $this->asset->name]`
  - `plan_id`: `$workOrder->plan_id`
  - `scheduled_date`: `$this->day($workOrder->scheduled_date)`
  - `is_overdue`: `$open && $workOrder->scheduled_date !== null && $workOrder->scheduled_date->copy()->endOfDay()->isPast()`
  - `started_at`: `$this->stamp($workOrder->started_at)`
  - `completed_at`: `$this->stamp($workOrder->completed_at)`
  - `assigned_technician_id`: `$workOrder->assigned_technician_id`
  - `technicians`: `$this->technicians`
  - `problem_description`: `$workOrder->problem_description`
  - `resolution_notes`: `$workOrder->resolution_notes`
  - `failure_code`: `$detail?->failure_code`
  - `symptom`: `$detail?->symptom`
  - `cause`: `$detail?->cause`
  - `remedy`: `$detail?->remedy`
  - `ncr_id`: `$detail?->ncr_id`
  - `condition_rule_id`: `$detail?->condition_rule_id`
  - `stops_asset`: `(bool) $detail?->stops_asset`
  - `waiting_parts_since`: `$this->stamp($detail?->waiting_parts_since)`
  - `verified_by`: `$detail?->verified_by`
  - `verified_at`: `$this->stamp($detail?->verified_at)`
  - `is_locked`: `(bool) $workOrder->is_locked`
  - `downtime_hours`: `$this->dec($workOrder->downtime_hours)`
  - `manual_downtime_minutes`: `(int) ($detail->manual_downtime_minutes ?? 0)`
  - `estimated_cost`: `$this->dec($workOrder->estimated_cost)`
  - `labor_cost`: `$this->dec($workOrder->labor_cost)`
  - `parts_cost`: `$this->dec($workOrder->parts_cost)`
  - `external_service_cost`: `$this->dec($workOrder->external_service_cost)`
  - `total_cost`: `$this->dec($workOrder->total_cost)`
  - `tasks_total`: `$this->tasks->count()`
  - `tasks_done`: `$this->tasks->where('is_done', true)->count()`
  - `required_tasks_pending`: `$this->tasks->where('is_required', true)->where('is_done', false)->count()`
  - `tasks`: `$this->when($this->full, fn(): array => $this->tasks->map(fn(WorkOrderTask $task): array => ['id' => $task->id, 'title' => $task->title, 'is_required' => $task->is_required, 'is_done' => $task->is_done, 'done_by' => $task->done_by, 'done_at' => $this->stamp($task->done_at), 'notes' => $task->notes, 'sort_order' => $task->sort_order])->values()->all())`
  - `parts`: `$this->when($this->full, fn(): array => $this->parts->map(fn(WorkOrderPart $part): array => ['id' => $part->id, 'product_id' => $part->product_id, 'product_name' => $part->getAttribute('product_name'), 'warehouse_id' => $part->warehouse_id, 'quantity' => $this->dec($part->quantity), 'unit_cost' => $this->dec($part->unit_cost), 'total_cost' => $this->dec($part->total_cost), 'consumed_at' => $this->stamp($part->consumed_at)])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

