# Modulo: ASSET MANAGEMENT

Totale endpoint: **59**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/eam/alerts/expiring` | `eam.alerts.expiring` | `Modules\AssetManagement\Http\Controllers\AssetReportController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/acquire` | `eam.assets.acquire` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@acquire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/pending-invoice-lines` | `eam.assets.pending_invoice_lines` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@pendingInvoiceLines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/tags` | `eam.assets.tags` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@tags` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `PATCH` | `/api/v1/eam/assets/{id}` | `eam.assets.patch` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/assignments` | `eam.assets.assignments.store` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@assignAsset` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/books` | `eam.assets.books` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@books` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `PUT` | `/api/v1/eam/assets/{id}/books/{ledgerType}` | `eam.assets.books.configure` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@configureBook` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/capitalize` | `eam.assets.capitalize` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@capitalize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/commission` | `eam.assets.commission` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@commission` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/components` | `eam.assets.components.index` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@components` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/components` | `eam.assets.components.store` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@attachComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/components/{componentId}/retire` | `eam.assets.components.retire` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@retireComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/custodians` | `eam.assets.custodians.store` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@assignCustodian` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/depreciation-preview` | `eam.assets.depreciation_preview` | `Modules\AssetManagement\Http\Controllers\DepreciationController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/depreciation-schedules` | `eam.assets.depreciation_schedules` | `Modules\AssetManagement\Http\Controllers\DepreciationController@assetSchedules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/dispose` | `eam.assets.dispose` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@dispose` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/dispose/preview` | `eam.assets.dispose.preview` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@previewDisposal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/history` | `eam.assets.history` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/improve` | `eam.assets.improve` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@improve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/maintenance-summary` | `eam.assets.maintenance_summary` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@maintenanceSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/meter-readings` | `eam.assets.meter_readings.index` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@meterReadings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/meter-readings` | `eam.assets.meter_readings.store` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@storeMeterReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/parallel-schedules` | `eam.assets.parallel_schedules` | `Modules\AssetManagement\Http\Controllers\DepreciationController@parallelSchedules` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/project-allocations` | `eam.assets.project_allocations.store` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@allocateToProject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/reverse-impairment` | `eam.assets.reverse_impairment` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@reverseImpairment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/assets/{id}/tag` | `eam.assets.tag` | `Modules\AssetManagement\Http\Controllers\AssetOperationsController@tag` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/transfer` | `eam.assets.transfer` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/assets/{id}/valuate` | `eam.assets.valuate` | `Modules\AssetManagement\Http\Controllers\FixedAssetController@valuate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/categories` | `eam.categories.index` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@categories` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/categories` | `eam.categories.store` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/categories/{id}` | `eam.categories.show` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@showCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `PUT` | `/api/v1/eam/categories/{id}` | `eam.categories.update` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@updateCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/classes` | `eam.classes.index` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@classes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/classes` | `eam.classes.store` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeClass` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/depreciation/runs` | `eam.depreciation.runs.index` | `Modules\AssetManagement\Http\Controllers\DepreciationController@indexRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/depreciation/runs` | `eam.depreciation.runs.execute` | `Modules\AssetManagement\Http\Controllers\DepreciationController@executeRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/depreciation/runs/{id}` | `eam.depreciation.runs.show` | `Modules\AssetManagement\Http\Controllers\DepreciationController@showRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/depreciation/runs/{id}/post-to-gl` | `eam.depreciation.runs.post_to_gl` | `Modules\AssetManagement\Http\Controllers\DepreciationController@postRunToGl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/depreciation/simulate` | `eam.depreciation.simulate` | `Modules\AssetManagement\Http\Controllers\DepreciationController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/depreciation/year-end-batch` | `eam.depreciation.year_end_batch` | `Modules\AssetManagement\Http\Controllers\DepreciationController@executeYearEndBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/fiscal-rates` | `eam.fiscal_rates.index` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@fiscalRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/locations` | `eam.locations.index` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@locations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/locations` | `eam.locations.store` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeLocation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `PUT` | `/api/v1/eam/locations/{id}` | `eam.locations.update` | `Modules\AssetManagement\Http\Controllers\AssetCatalogController@updateLocation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/maintenance/plans` | `eam.maintenance.plans.index` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@indexPlans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/plans` | `eam.maintenance.plans.store` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@storePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/maintenance/plans/due` | `eam.maintenance.plans.due` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@duePlans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/maintenance/plans/{id}` | `eam.maintenance.plans.show` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@showPlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `PUT` | `/api/v1/eam/maintenance/plans/{id}` | `eam.maintenance.plans.update` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@updatePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/plans/{id}/work-orders` | `eam.maintenance.plans.work_orders.store` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@generateWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/maintenance/work-orders` | `eam.maintenance.work_orders.index` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@indexWorkOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/work-orders` | `eam.maintenance.work_orders.store` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@storeWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/maintenance/work-orders/{id}` | `eam.maintenance.work_orders.show` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@showWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/work-orders/{id}/cancel` | `eam.maintenance.work_orders.cancel` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@cancelWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/work-orders/{id}/complete` | `eam.maintenance.work_orders.complete` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@completeWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/work-orders/{id}/parts` | `eam.maintenance.work_orders.parts.store` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@consumePart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `POST` | `/api/v1/eam/maintenance/work-orders/{id}/start` | `eam.maintenance.work_orders.start` | `Modules\AssetManagement\Http\Controllers\MaintenanceController@startWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |
| `GET|HEAD` | `/api/v1/eam/reports/asset-register` | `eam.reports.asset_register` | `Modules\AssetManagement\Http\Controllers\AssetReportController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/eam/alerts/expiring`

- **Route Name**: `eam.alerts.expiring`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetReportController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `days` (default: `'30'`)
  - `expired`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $assets->map(static fn(FixedAsset $asset): array => ['asset_id' => (string) $asset->id, 'asset_number' => (string) $asset->asset_number, 'name' => (string) $asset->name, 'custodian_user_id' => $asset->custodian_user_id, 'warranty_expiry_date' => $asset->warranty_expiry_date?->format('Y-m-d'), 'warranty_provider' => $asset->warranty_provider, 'insurance_expiry_date' => $asset->insurance_expiry_date?->format('Y-m-d'), 'insurance_provider' => $asset->insurance_provider, 'insurance_policy_number' => $asset->insurance_policy_number])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->coverage->expiringQuery()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/acquire`

- **Route Name**: `eam.assets.acquire`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@acquire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AcquireAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `source_type`: `['required', 'string', 'in:passive_invoice_line,purchase_order_item']`
    - `source_id`: `['required', 'uuid']`
    - `category_id`: `['required', 'uuid', $this->tenantOwns('eam_asset_categories')]`
    - `name`: `['nullable', 'string', 'max:255']`
    - `asset_class_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_classes')]`
    - `location_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_locations')]`
    - `custodian_user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `salvage_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `warranty_expiry_date`: `['nullable', 'date']`
    - `capitalize`: `['nullable', 'boolean']`
    - `capitalization_date`: `['nullable', 'date']`
    - `in_service_date`: `['nullable', 'date']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`
    - `fiscal_jurisdiction`: `['nullable', 'string', 'in:CH,IT']`
    - `fiscal_rate_id`: `['nullable', 'uuid', 'exists:eam_fiscal_depreciation_rates,id']`
    - `fiscal_sector_code`: `['nullable', 'string', 'max:40']`
    - `incentive_regime`: `['nullable', 'string', 'in:none,super_ammortamento,iper_ammortamento,transition_4_0_tangible,transition_4_0_intangible,transition_5_0']`
    - `incentive_rate_percent`: `['nullable', 'numeric', 'decimal:0,4', 'min:0', 'max:500']`
    - `incentive_installment_years`: `['nullable', 'integer', 'min:1', 'max:20']`
    - `incentive_interconnection_date`: `['nullable', 'date']`
    - `immediate_expensing_applied`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\FixedAssetResource`
  - `id`: `$this->id`
  - `asset_number`: `$this->asset_number`
  - `barcode_tag`: `$this->barcode_tag`
  - `serial_number`: `$this->serial_number`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category_id`: `$this->category_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `location_id`: `$this->location_id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `custodian_user_id`: `$this->custodian_user_id`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `purchase_invoice_line_id`: `$this->purchase_invoice_line_id`
  - `purchase_order_item_id`: `$this->purchase_order_item_id`
  - `status`: `$this->status`
  - `condition`: `$this->condition`
  - `acquisition_type`: `$this->acquisition_type`
  - `acquisition_date`: `$this->acquisition_date?->format('Y-m-d')`
  - `capitalization_date`: `$this->capitalization_date?->format('Y-m-d')`
  - `commissioning_date`: `$this->commissioning_date?->format('Y-m-d')`
  - `in_service_date`: `$this->in_service_date?->format('Y-m-d')`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `retirement_date`: `$this->retirement_date?->format('Y-m-d')`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `currency`: `$this->currency`
  - `acquisition_cost`: `$this->acquisition_cost !== null ? (string) $this->acquisition_cost : null`
  - `capitalized_cost`: `$this->capitalized_cost !== null ? (string) $this->capitalized_cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`
  - `revaluation_surplus_total`: `$this->revaluation_surplus_total !== null ? (string) $this->revaluation_surplus_total : null`
  - `carrying_amount`: `$this->carrying_amount !== null ? (string) $this->carrying_amount : null`
  - `replacement_cost`: `$this->replacement_cost !== null ? (string) $this->replacement_cost : null`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `depreciation_rate_percent`: `$this->depreciation_rate_percent !== null ? (string) $this->depreciation_rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_depreciation_date`: `$this->last_depreciation_date?->format('Y-m-d')`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `approval_status`: `$this->approval_status`
  - `is_locked`: `(bool) $this->is_locked`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `fiscal_sector_code`: `$this->fiscal_sector_code`
  - `incentive_regime`: `$this->incentive_regime ?? 'none'`
  - `incentive_rate_percent`: `$this->incentive_rate_percent !== null ? (string) $this->incentive_rate_percent : null`
  - `incentive_installment_years`: `$this->incentive_installment_years !== null ? (int) $this->incentive_installment_years : null`
  - `incentive_interconnection_date`: `$this->incentive_interconnection_date?->format('Y-m-d')`
  - `incentive_tax_credit_total`: `$this->incentive_tax_credit_total !== null ? (string) $this->incentive_tax_credit_total : null`
  - `incentive_extra_deduction_base`: `$this->incentive_extra_deduction_base !== null ? (string) $this->incentive_extra_deduction_base : null`
  - `immediate_expensing_applied`: `(bool) $this->immediate_expensing_applied`
  - `warranty_expiry_date`: `$this->warranty_expiry_date?->format('Y-m-d')`
  - `warranty_provider`: `$this->warranty_provider`
  - `insurance_provider`: `$this->insurance_provider`
  - `insurance_policy_number`: `$this->insurance_policy_number`
  - `insured_value`: `$this->insured_value !== null ? (string) $this->insured_value : null`
  - `insurance_expiry_date`: `$this->insurance_expiry_date?->format('Y-m-d')`
  - `specifications`: `$this->specifications`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycleService->registerFromPurchaseDocument()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/pending-invoice-lines`

- **Route Name**: `eam.assets.pending_invoice_lines`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@pendingInvoiceLines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `only_capital`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rows, 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'total' => $page->total(), 'per_page' => $page->perPage()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'invoice.supplier'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('only_capital'))`
  - Branch: `if ($request->filled('search'))`
  - Branch: `if (!$line instanceof PassiveInvoiceLine)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/tags`

- **Route Name**: `eam.assets.tags`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@tags`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AssetTagsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `asset_ids.*`: `['uuid', $this->tenantOwns('eam_fixed_assets')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $assets->map(fn(FixedAsset $asset): array => $this->tags->tagData($asset))->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'location'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->tags->tagData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/eam/assets/{id}`

- **Route Name**: `eam.assets.patch`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\UpdateFixedAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'required', 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `barcode_tag`: `['nullable', 'string', 'max:100']`
    - `condition`: `['sometimes', 'string', 'in:new,excellent,good,fair,poor,damaged']`
    - `asset_class_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_classes')]`
    - `replacement_cost`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `warranty_expiry_date`: `['nullable', 'date']`
    - `warranty_provider`: `['nullable', 'string', 'max:150']`
    - `insurance_provider`: `['nullable', 'string', 'max:150']`
    - `insurance_policy_number`: `['nullable', 'string', 'max:100']`
    - `insured_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `insurance_expiry_date`: `['nullable', 'date']`
    - `specifications`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\FixedAssetResource`
  - `id`: `$this->id`
  - `asset_number`: `$this->asset_number`
  - `barcode_tag`: `$this->barcode_tag`
  - `serial_number`: `$this->serial_number`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category_id`: `$this->category_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `location_id`: `$this->location_id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `custodian_user_id`: `$this->custodian_user_id`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `purchase_invoice_line_id`: `$this->purchase_invoice_line_id`
  - `purchase_order_item_id`: `$this->purchase_order_item_id`
  - `status`: `$this->status`
  - `condition`: `$this->condition`
  - `acquisition_type`: `$this->acquisition_type`
  - `acquisition_date`: `$this->acquisition_date?->format('Y-m-d')`
  - `capitalization_date`: `$this->capitalization_date?->format('Y-m-d')`
  - `commissioning_date`: `$this->commissioning_date?->format('Y-m-d')`
  - `in_service_date`: `$this->in_service_date?->format('Y-m-d')`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `retirement_date`: `$this->retirement_date?->format('Y-m-d')`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `currency`: `$this->currency`
  - `acquisition_cost`: `$this->acquisition_cost !== null ? (string) $this->acquisition_cost : null`
  - `capitalized_cost`: `$this->capitalized_cost !== null ? (string) $this->capitalized_cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`
  - `revaluation_surplus_total`: `$this->revaluation_surplus_total !== null ? (string) $this->revaluation_surplus_total : null`
  - `carrying_amount`: `$this->carrying_amount !== null ? (string) $this->carrying_amount : null`
  - `replacement_cost`: `$this->replacement_cost !== null ? (string) $this->replacement_cost : null`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `depreciation_rate_percent`: `$this->depreciation_rate_percent !== null ? (string) $this->depreciation_rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_depreciation_date`: `$this->last_depreciation_date?->format('Y-m-d')`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `approval_status`: `$this->approval_status`
  - `is_locked`: `(bool) $this->is_locked`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `fiscal_sector_code`: `$this->fiscal_sector_code`
  - `incentive_regime`: `$this->incentive_regime ?? 'none'`
  - `incentive_rate_percent`: `$this->incentive_rate_percent !== null ? (string) $this->incentive_rate_percent : null`
  - `incentive_installment_years`: `$this->incentive_installment_years !== null ? (int) $this->incentive_installment_years : null`
  - `incentive_interconnection_date`: `$this->incentive_interconnection_date?->format('Y-m-d')`
  - `incentive_tax_credit_total`: `$this->incentive_tax_credit_total !== null ? (string) $this->incentive_tax_credit_total : null`
  - `incentive_extra_deduction_base`: `$this->incentive_extra_deduction_base !== null ? (string) $this->incentive_extra_deduction_base : null`
  - `immediate_expensing_applied`: `(bool) $this->immediate_expensing_applied`
  - `warranty_expiry_date`: `$this->warranty_expiry_date?->format('Y-m-d')`
  - `warranty_provider`: `$this->warranty_provider`
  - `insurance_provider`: `$this->insurance_provider`
  - `insurance_policy_number`: `$this->insurance_policy_number`
  - `insured_value`: `$this->insured_value !== null ? (string) $this->insured_value : null`
  - `insurance_expiry_date`: `$this->insurance_expiry_date?->format('Y-m-d')`
  - `specifications`: `$this->specifications`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->updateAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/assignments`

- **Route Name**: `eam.assets.assignments.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@assignAsset`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AssignAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assignee_type`: `['required', 'string', 'in:employee,department,project,site,vehicle_operator']`
    - `assignee_id`: `['nullable', 'uuid']`
    - `assignee_name`: `['required', 'string', 'max:180']`
    - `department_id`: `['nullable', 'uuid', $this->tenantOwns('hr_departments')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `location_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_locations')]`
    - `assigned_at`: `['nullable', 'date']`
    - `expected_return_at`: `['nullable', 'date', 'after_or_equal:assigned_at']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetAssignmentResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `assignment_number`: `$this->assignment_number`
  - `assignee_type`: `$this->assignee_type`
  - `assignee_id`: `$this->assignee_id`
  - `assignee_name`: `$this->assignee_name`
  - `department_id`: `$this->department_id`
  - `project_id`: `$this->project_id`
  - `location_id`: `$this->location_id`
  - `assigned_at`: `$this->assigned_at?->format('Y-m-d')`
  - `expected_return_at`: `$this->expected_return_at?->format('Y-m-d')`
  - `returned_at`: `$this->returned_at?->format('Y-m-d')`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->assignAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/books`

- **Route Name**: `eam.assets.books`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@books`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetBookResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `ledger_type`: `$this->ledger_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `rate_percent`: `$this->rate_percent !== null ? (string) $this->rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `cost`: `$this->cost !== null ? (string) $this->cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `net_book_value`: `$this->net_book_value !== null ? (string) $this->net_book_value : null`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_period_code`: `$this->last_period_code`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `posts_to_gl`: `(bool) $this->posts_to_gl`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `switch_to_straight_line`: `(bool) $this->switch_to_straight_line`
  - `immediate_expensing`: `(bool) $this->immediate_expensing`
  - `first_year_half_rate`: `(bool) $this->first_year_half_rate`
  - `pro_memoria_value`: `$this->pro_memoria_value !== null ? (string) $this->pro_memoria_value : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/assets/{id}/books/{ledgerType}`

- **Route Name**: `eam.assets.books.configure`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@configureBook`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`, `ledgerType`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\ConfigureAssetBookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_regime`: `['nullable', 'string', 'in:civil_linear,ch_afc_degressive,ch_afc_linear,ch_afc_immediate,it_dm_1988']`
    - `fiscal_rate_id`: `['nullable', 'uuid', 'exists:eam_fiscal_depreciation_rates,id']`
    - `depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production,immediate_expensing']`
    - `rate_percent`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:100']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:1200']`
    - `declining_balance_factor`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:10']`
    - `pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `switch_to_straight_line`: `['nullable', 'boolean']`
    - `immediate_expensing`: `['nullable', 'boolean']`
    - `first_year_half_rate`: `['nullable', 'boolean']`
    - `pro_memoria_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:1000000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetBookResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `ledger_type`: `$this->ledger_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `rate_percent`: `$this->rate_percent !== null ? (string) $this->rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `cost`: `$this->cost !== null ? (string) $this->cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `net_book_value`: `$this->net_book_value !== null ? (string) $this->net_book_value : null`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_period_code`: `$this->last_period_code`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `posts_to_gl`: `(bool) $this->posts_to_gl`
  - `fiscal_regime`: `$this->fiscal_regime`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `switch_to_straight_line`: `(bool) $this->switch_to_straight_line`
  - `immediate_expensing`: `(bool) $this->immediate_expensing`
  - `first_year_half_rate`: `(bool) $this->first_year_half_rate`
  - `pro_memoria_value`: `$this->pro_memoria_value !== null ? (string) $this->pro_memoria_value : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->bookService->configureBook()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($normalized, AssetLedger::all(), true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/capitalize`

- **Route Name**: `eam.assets.capitalize`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@capitalize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\CapitalizeAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `capitalized_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `salvage_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `capitalization_date`: `['nullable', 'date']`
    - `in_service_date`: `['nullable', 'date', 'after_or_equal:capitalization_date']`
    - `depreciation_start_date`: `['nullable', 'date']`
    - `depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production']`
    - `pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\FixedAssetResource`
  - `id`: `$this->id`
  - `asset_number`: `$this->asset_number`
  - `barcode_tag`: `$this->barcode_tag`
  - `serial_number`: `$this->serial_number`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category_id`: `$this->category_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `location_id`: `$this->location_id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `custodian_user_id`: `$this->custodian_user_id`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `purchase_invoice_line_id`: `$this->purchase_invoice_line_id`
  - `purchase_order_item_id`: `$this->purchase_order_item_id`
  - `status`: `$this->status`
  - `condition`: `$this->condition`
  - `acquisition_type`: `$this->acquisition_type`
  - `acquisition_date`: `$this->acquisition_date?->format('Y-m-d')`
  - `capitalization_date`: `$this->capitalization_date?->format('Y-m-d')`
  - `commissioning_date`: `$this->commissioning_date?->format('Y-m-d')`
  - `in_service_date`: `$this->in_service_date?->format('Y-m-d')`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `retirement_date`: `$this->retirement_date?->format('Y-m-d')`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `currency`: `$this->currency`
  - `acquisition_cost`: `$this->acquisition_cost !== null ? (string) $this->acquisition_cost : null`
  - `capitalized_cost`: `$this->capitalized_cost !== null ? (string) $this->capitalized_cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`
  - `revaluation_surplus_total`: `$this->revaluation_surplus_total !== null ? (string) $this->revaluation_surplus_total : null`
  - `carrying_amount`: `$this->carrying_amount !== null ? (string) $this->carrying_amount : null`
  - `replacement_cost`: `$this->replacement_cost !== null ? (string) $this->replacement_cost : null`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `depreciation_rate_percent`: `$this->depreciation_rate_percent !== null ? (string) $this->depreciation_rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_depreciation_date`: `$this->last_depreciation_date?->format('Y-m-d')`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `approval_status`: `$this->approval_status`
  - `is_locked`: `(bool) $this->is_locked`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `fiscal_sector_code`: `$this->fiscal_sector_code`
  - `incentive_regime`: `$this->incentive_regime ?? 'none'`
  - `incentive_rate_percent`: `$this->incentive_rate_percent !== null ? (string) $this->incentive_rate_percent : null`
  - `incentive_installment_years`: `$this->incentive_installment_years !== null ? (int) $this->incentive_installment_years : null`
  - `incentive_interconnection_date`: `$this->incentive_interconnection_date?->format('Y-m-d')`
  - `incentive_tax_credit_total`: `$this->incentive_tax_credit_total !== null ? (string) $this->incentive_tax_credit_total : null`
  - `incentive_extra_deduction_base`: `$this->incentive_extra_deduction_base !== null ? (string) $this->incentive_extra_deduction_base : null`
  - `immediate_expensing_applied`: `(bool) $this->immediate_expensing_applied`
  - `warranty_expiry_date`: `$this->warranty_expiry_date?->format('Y-m-d')`
  - `warranty_provider`: `$this->warranty_provider`
  - `insurance_provider`: `$this->insurance_provider`
  - `insurance_policy_number`: `$this->insurance_policy_number`
  - `insured_value`: `$this->insured_value !== null ? (string) $this->insured_value : null`
  - `insurance_expiry_date`: `$this->insurance_expiry_date?->format('Y-m-d')`
  - `specifications`: `$this->specifications`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'capitalize', $asset`
- **Service / Action Calls**: `$this->lifecycleService->capitalizeAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/commission`

- **Route Name**: `eam.assets.commission`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@commission`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\CommissionAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `commissioning_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\FixedAssetResource`
  - `id`: `$this->id`
  - `asset_number`: `$this->asset_number`
  - `barcode_tag`: `$this->barcode_tag`
  - `serial_number`: `$this->serial_number`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `category_id`: `$this->category_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `location_id`: `$this->location_id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `custodian_user_id`: `$this->custodian_user_id`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `purchase_invoice_line_id`: `$this->purchase_invoice_line_id`
  - `purchase_order_item_id`: `$this->purchase_order_item_id`
  - `status`: `$this->status`
  - `condition`: `$this->condition`
  - `acquisition_type`: `$this->acquisition_type`
  - `acquisition_date`: `$this->acquisition_date?->format('Y-m-d')`
  - `capitalization_date`: `$this->capitalization_date?->format('Y-m-d')`
  - `commissioning_date`: `$this->commissioning_date?->format('Y-m-d')`
  - `in_service_date`: `$this->in_service_date?->format('Y-m-d')`
  - `depreciation_start_date`: `$this->depreciation_start_date?->format('Y-m-d')`
  - `retirement_date`: `$this->retirement_date?->format('Y-m-d')`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `currency`: `$this->currency`
  - `acquisition_cost`: `$this->acquisition_cost !== null ? (string) $this->acquisition_cost : null`
  - `capitalized_cost`: `$this->capitalized_cost !== null ? (string) $this->capitalized_cost : null`
  - `salvage_value`: `$this->salvage_value !== null ? (string) $this->salvage_value : null`
  - `depreciable_base`: `$this->depreciable_base !== null ? (string) $this->depreciable_base : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `impairment_loss_total`: `$this->impairment_loss_total !== null ? (string) $this->impairment_loss_total : null`
  - `revaluation_surplus_total`: `$this->revaluation_surplus_total !== null ? (string) $this->revaluation_surplus_total : null`
  - `carrying_amount`: `$this->carrying_amount !== null ? (string) $this->carrying_amount : null`
  - `replacement_cost`: `$this->replacement_cost !== null ? (string) $this->replacement_cost : null`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `depreciation_rate_percent`: `$this->depreciation_rate_percent !== null ? (string) $this->depreciation_rate_percent : null`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `total_expected_units`: `$this->total_expected_units !== null ? (string) $this->total_expected_units : null`
  - `consumed_units`: `$this->consumed_units !== null ? (string) $this->consumed_units : null`
  - `last_depreciation_date`: `$this->last_depreciation_date?->format('Y-m-d')`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_fully_depreciated`: `(bool) $this->is_fully_depreciated`
  - `approval_status`: `$this->approval_status`
  - `is_locked`: `(bool) $this->is_locked`
  - `fiscal_jurisdiction`: `$this->fiscal_jurisdiction`
  - `fiscal_rate_id`: `$this->fiscal_rate_id`
  - `fiscal_sector_code`: `$this->fiscal_sector_code`
  - `incentive_regime`: `$this->incentive_regime ?? 'none'`
  - `incentive_rate_percent`: `$this->incentive_rate_percent !== null ? (string) $this->incentive_rate_percent : null`
  - `incentive_installment_years`: `$this->incentive_installment_years !== null ? (int) $this->incentive_installment_years : null`
  - `incentive_interconnection_date`: `$this->incentive_interconnection_date?->format('Y-m-d')`
  - `incentive_tax_credit_total`: `$this->incentive_tax_credit_total !== null ? (string) $this->incentive_tax_credit_total : null`
  - `incentive_extra_deduction_base`: `$this->incentive_extra_deduction_base !== null ? (string) $this->incentive_extra_deduction_base : null`
  - `immediate_expensing_applied`: `(bool) $this->immediate_expensing_applied`
  - `warranty_expiry_date`: `$this->warranty_expiry_date?->format('Y-m-d')`
  - `warranty_provider`: `$this->warranty_provider`
  - `insurance_provider`: `$this->insurance_provider`
  - `insurance_policy_number`: `$this->insurance_policy_number`
  - `insured_value`: `$this->insured_value !== null ? (string) $this->insured_value : null`
  - `insurance_expiry_date`: `$this->insurance_expiry_date?->format('Y-m-d')`
  - `specifications`: `$this->specifications`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->commissionAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/components`

- **Route Name**: `eam.assets.components.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@components`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetComponentResource`
  - `id`: `$this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `component_asset_id`: `$this->component_asset_id`
  - `component_code`: `$this->component_code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `cost_allocation`: `$this->cost_allocation !== null ? (string) $this->cost_allocation : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `condition`: `$this->condition`
  - `status`: `$this->status`
  - `installed_date`: `$this->installed_date?->format('Y-m-d')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/components`

- **Route Name**: `eam.assets.components.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@attachComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AttachComponentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `component_code`: `['nullable', 'string', 'max:60']`
    - `component_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `cost_allocation`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:1200']`
    - `condition`: `['nullable', 'string', 'in:new,excellent,good,fair,poor,damaged']`
    - `installed_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetComponentResource`
  - `id`: `$this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `component_asset_id`: `$this->component_asset_id`
  - `component_code`: `$this->component_code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `cost_allocation`: `$this->cost_allocation !== null ? (string) $this->cost_allocation : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `condition`: `$this->condition`
  - `status`: `$this->status`
  - `installed_date`: `$this->installed_date?->format('Y-m-d')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->attachComponent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/components/{componentId}/retire`

- **Route Name**: `eam.assets.components.retire`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@retireComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`, `componentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\RetireComponentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'in:replaced,detached,failed']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetComponentResource`
  - `id`: `$this->id`
  - `parent_asset_id`: `$this->parent_asset_id`
  - `component_asset_id`: `$this->component_asset_id`
  - `component_code`: `$this->component_code`
  - `name`: `$this->name`
  - `serial_number`: `$this->serial_number`
  - `cost_allocation`: `$this->cost_allocation !== null ? (string) $this->cost_allocation : null`
  - `useful_life_months`: `$this->useful_life_months !== null ? (int) $this->useful_life_months : null`
  - `condition`: `$this->condition`
  - `status`: `$this->status`
  - `installed_date`: `$this->installed_date?->format('Y-m-d')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->retireComponent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/custodians`

- **Route Name**: `eam.assets.custodians.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@assignCustodian`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AssignCustodianRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `custodian_user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `department`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetCustodianResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `custodian_user_id`: `$this->custodian_user_id`
  - `assigned_by_user_id`: `$this->assigned_by_user_id`
  - `department`: `$this->department`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `returned_at`: `$this->returned_at?->toIso8601String()`
  - `condition_on_checkout`: `$this->condition_on_checkout`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->lifecycleService->assignCustodian()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/depreciation-preview`

- **Route Name**: `eam.assets.depreciation_preview`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\DepreciationPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs,management,civil,fiscal']`
    - `period_type`: `['nullable', 'string', 'in:monthly,quarterly,yearly']`
    - `periods`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `units_per_period`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->depreciationEngine->previewSchedule($this->asset($id), (string) ($data['ledger_type'] ?? AssetLedger::Statutory), (string) ($data['period_type'] ?? 'yearly'), (int) ($data['periods'] ?? 60), (string) ($data['units_per_period'] ?? '0'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->depreciationEngine->previewSchedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/depreciation-schedules`

- **Route Name**: `eam.assets.depreciation_schedules`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@assetSchedules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `ledger_type`
  - `per_page` (default: `100`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationScheduleResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `run_id`: `$this->run_id`
  - `ledger_type`: `$this->ledger_type`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `opening_book_value`: `$this->opening_book_value !== null ? (string) $this->opening_book_value : null`
  - `depreciation_amount`: `$this->depreciation_amount !== null ? (string) $this->depreciation_amount : null`
  - `closing_book_value`: `$this->closing_book_value !== null ? (string) $this->closing_book_value : null`
  - `accumulated_depreciation`: `$this->accumulated_depreciation !== null ? (string) $this->accumulated_depreciation : null`
  - `units_produced`: `$this->units_produced !== null ? (string) $this->units_produced : null`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `calculated_at`: `$this->calculated_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('ledger_type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/dispose`

- **Route Name**: `eam.assets.dispose`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@dispose`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\DisposeAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `disposal_type`: `['required', 'string', 'in:sale,scrap,retirement,donation,theft_loss']`
    - `disposed_percentage`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:100']`
    - `proceeds_amount`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `disposal_costs`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `disposal_date`: `['nullable', 'date']`
    - `buyer_contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `sales_invoice_id`: `['nullable', 'uuid', $this->tenantOwns('invoices')]`
    - `disposal_document_number`: `['nullable', 'string', 'max:100']`
    - `fiscal_gain_spread_years`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `reason`: `['nullable', 'string', 'max:2000']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetDisposalResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `disposal_number`: `$this->disposal_number`
  - `disposal_type`: `$this->disposal_type`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `disposed_percentage`: `$this->disposed_percentage !== null ? (string) $this->disposed_percentage : null`
  - `is_partial`: `(bool) $this->is_partial`
  - `asset_cost_at_disposal`: `$this->asset_cost_at_disposal !== null ? (string) $this->asset_cost_at_disposal : null`
  - `accumulated_depreciation_at_disposal`: `$this->accumulated_depreciation_at_disposal !== null ? (string) $this->accumulated_depreciation_at_disposal : null`
  - `carrying_amount_at_disposal`: `$this->carrying_amount_at_disposal !== null ? (string) $this->carrying_amount_at_disposal : null`
  - `proceeds_amount`: `$this->proceeds_amount !== null ? (string) $this->proceeds_amount : null`
  - `disposal_costs`: `$this->disposal_costs !== null ? (string) $this->disposal_costs : null`
  - `gain_loss_amount`: `$this->gain_loss_amount !== null ? (string) $this->gain_loss_amount : null`
  - `fiscal_carrying_amount_at_disposal`: `$this->fiscal_carrying_amount_at_disposal !== null ? (string) $this->fiscal_carrying_amount_at_disposal : null`
  - `fiscal_gain_loss_amount`: `$this->fiscal_gain_loss_amount !== null ? (string) $this->fiscal_gain_loss_amount : null`
  - `fiscal_gain_spread_years`: `$this->fiscal_gain_spread_years !== null ? (int) $this->fiscal_gain_spread_years : null`
  - `buyer_contact_id`: `$this->buyer_contact_id`
  - `sales_invoice_id`: `$this->sales_invoice_id`
  - `disposal_document_number`: `$this->disposal_document_number`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `reason`: `$this->reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'dispose', $asset`
- **Service / Action Calls**: `$this->lifecycleService->disposeAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/dispose/preview`

- **Route Name**: `eam.assets.dispose.preview`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@previewDisposal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\DisposeAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `disposal_type`: `['required', 'string', 'in:sale,scrap,retirement,donation,theft_loss']`
    - `disposed_percentage`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:100']`
    - `proceeds_amount`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `disposal_costs`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `disposal_date`: `['nullable', 'date']`
    - `buyer_contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `sales_invoice_id`: `['nullable', 'uuid', $this->tenantOwns('invoices')]`
    - `disposal_document_number`: `['nullable', 'string', 'max:100']`
    - `fiscal_gain_spread_years`: `['nullable', 'integer', 'min:1', 'max:5']`
    - `reason`: `['nullable', 'string', 'max:2000']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $preview])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycleService->previewDisposal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/history`

- **Route Name**: `eam.assets.history`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetTransferResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `transfer_number`: `$this->transfer_number`
  - `from_location_id`: `$this->from_location_id`
  - `to_location_id`: `$this->to_location_id`
  - `from_custodian_id`: `$this->from_custodian_id`
  - `to_custodian_id`: `$this->to_custodian_id`
  - `from_project_id`: `$this->from_project_id`
  - `to_project_id`: `$this->to_project_id`
  - `from_cost_center_id`: `$this->from_cost_center_id`
  - `to_cost_center_id`: `$this->to_cost_center_id`
  - `transfer_date`: `$this->transfer_date?->format('Y-m-d')`
  - `status`: `$this->status`
  - `reason`: `$this->reason`
  - `is_locked`: `(bool) $this->is_locked`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetValuationResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `valuation_number`: `$this->valuation_number`
  - `valuation_type`: `$this->valuation_type`
  - `valuation_date`: `$this->valuation_date?->format('Y-m-d')`
  - `carrying_amount_before`: `$this->carrying_amount_before !== null ? (string) $this->carrying_amount_before : null`
  - `fair_value`: `$this->fair_value !== null ? (string) $this->fair_value : null`
  - `value_in_use`: `$this->value_in_use !== null ? (string) $this->value_in_use : null`
  - `recoverable_amount`: `$this->recoverable_amount !== null ? (string) $this->recoverable_amount : null`
  - `adjustment_amount`: `$this->adjustment_amount !== null ? (string) $this->adjustment_amount : null`
  - `revaluation_reserve_delta`: `$this->revaluation_reserve_delta !== null ? (string) $this->revaluation_reserve_delta : null`
  - `impairment_loss_amount`: `$this->impairment_loss_amount !== null ? (string) $this->impairment_loss_amount : null`
  - `carrying_amount_after`: `$this->carrying_amount_after !== null ? (string) $this->carrying_amount_after : null`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `appraiser_name`: `$this->appraiser_name`
  - `reason`: `$this->reason`
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetImprovementResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `improvement_number`: `$this->improvement_number`
  - `improvement_date`: `$this->improvement_date->format('Y-m-d')`
  - `amount`: `(string) $this->amount`
  - `description`: `$this->description`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `extends_useful_life_months`: `(int) $this->extends_useful_life_months`
  - `affects_tax_book`: `(bool) $this->affects_tax_book`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetDisposalResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `disposal_number`: `$this->disposal_number`
  - `disposal_type`: `$this->disposal_type`
  - `disposal_date`: `$this->disposal_date?->format('Y-m-d')`
  - `disposed_percentage`: `$this->disposed_percentage !== null ? (string) $this->disposed_percentage : null`
  - `is_partial`: `(bool) $this->is_partial`
  - `asset_cost_at_disposal`: `$this->asset_cost_at_disposal !== null ? (string) $this->asset_cost_at_disposal : null`
  - `accumulated_depreciation_at_disposal`: `$this->accumulated_depreciation_at_disposal !== null ? (string) $this->accumulated_depreciation_at_disposal : null`
  - `carrying_amount_at_disposal`: `$this->carrying_amount_at_disposal !== null ? (string) $this->carrying_amount_at_disposal : null`
  - `proceeds_amount`: `$this->proceeds_amount !== null ? (string) $this->proceeds_amount : null`
  - `disposal_costs`: `$this->disposal_costs !== null ? (string) $this->disposal_costs : null`
  - `gain_loss_amount`: `$this->gain_loss_amount !== null ? (string) $this->gain_loss_amount : null`
  - `fiscal_carrying_amount_at_disposal`: `$this->fiscal_carrying_amount_at_disposal !== null ? (string) $this->fiscal_carrying_amount_at_disposal : null`
  - `fiscal_gain_loss_amount`: `$this->fiscal_gain_loss_amount !== null ? (string) $this->fiscal_gain_loss_amount : null`
  - `fiscal_gain_spread_years`: `$this->fiscal_gain_spread_years !== null ? (int) $this->fiscal_gain_spread_years : null`
  - `buyer_contact_id`: `$this->buyer_contact_id`
  - `sales_invoice_id`: `$this->sales_invoice_id`
  - `disposal_document_number`: `$this->disposal_document_number`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `reason`: `$this->reason`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/improve`

- **Route Name**: `eam.assets.improve`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@improve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\RecordAssetImprovementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'decimal:0,2', 'gt:0', 'max:9999999999999.99']`
    - `description`: `['required', 'string', 'max:500']`
    - `improvement_date`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `purchase_invoice_id`: `['nullable', 'uuid', $this->tenantOwns('passive_invoices')]`
    - `purchase_invoice_number`: `['nullable', 'string', 'max:100']`
    - `extends_useful_life_months`: `['nullable', 'integer', 'min:0', 'max:600']`
    - `affects_tax_book`: `['nullable', 'boolean']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetImprovementResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `improvement_number`: `$this->improvement_number`
  - `improvement_date`: `$this->improvement_date->format('Y-m-d')`
  - `amount`: `(string) $this->amount`
  - `description`: `$this->description`
  - `supplier_id`: `$this->supplier_id`
  - `purchase_invoice_id`: `$this->purchase_invoice_id`
  - `purchase_invoice_number`: `$this->purchase_invoice_number`
  - `extends_useful_life_months`: `(int) $this->extends_useful_life_months`
  - `affects_tax_book`: `(bool) $this->affects_tax_book`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'valuate', $asset`
- **Service / Action Calls**: `$this->lifecycleService->recordImprovement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/maintenance-summary`

- **Route Name**: `eam.assets.maintenance_summary`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@maintenanceSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->maintenanceService->maintenanceSummary($this->asset($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->maintenanceSummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/meter-readings`

- **Route Name**: `eam.assets.meter_readings.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@meterReadings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `meter_code`
  - `per_page` (default: `'25'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetMeterReadingResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `meter_code`: `$this->meter_code`
  - `reading_value`: `$this->reading_value !== null ? (string) $this->reading_value : null`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `source`: `$this->source`
  - `recorded_by_user_id`: `$this->recorded_by_user_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('meter_code'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/meter-readings`

- **Route Name**: `eam.assets.meter_readings.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@storeMeterReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreMeterReadingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `meter_code`: `['required', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/']`
    - `reading_value`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `read_at`: `['nullable', 'date', 'before_or_equal:now']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetMeterReadingResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `meter_code`: `$this->meter_code`
  - `reading_value`: `$this->reading_value !== null ? (string) $this->reading_value : null`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `source`: `$this->source`
  - `recorded_by_user_id`: `$this->recorded_by_user_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->recordMeterReading()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/parallel-schedules`

- **Route Name**: `eam.assets.parallel_schedules`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@parallelSchedules`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `period_type` (default: `'yearly'`)
  - `periods` (default: `'30'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->parallelSchedules->compare($asset, $periodType, $periods)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parallelSchedules->compare()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/project-allocations`

- **Route Name**: `eam.assets.project_allocations.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@allocateToProject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AllocateProjectAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `project_id`: `['required', 'uuid', $this->tenantOwns('projects')]`
    - `allocated_from`: `['nullable', 'date']`
    - `allocated_to`: `['nullable', 'date', 'after_or_equal:allocated_from']`
    - `hourly_rate`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `daily_rate`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `utilized_hours`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `utilized_days`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\ProjectAssetAllocationResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `project_id`: `$this->project_id`
  - `allocated_from`: `$this->allocated_from?->format('Y-m-d')`
  - `allocated_to`: `$this->allocated_to?->format('Y-m-d')`
  - `hourly_rate`: `$this->hourly_rate !== null ? (string) $this->hourly_rate : null`
  - `daily_rate`: `$this->daily_rate !== null ? (string) $this->daily_rate : null`
  - `utilized_hours`: `$this->utilized_hours !== null ? (string) $this->utilized_hours : null`
  - `utilized_days`: `$this->utilized_days !== null ? (string) $this->utilized_days : null`
  - `attributed_cost`: `$this->attributed_cost !== null ? (string) $this->attributed_cost : null`
  - `status`: `$this->status`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $asset`
- **Service / Action Calls**: `$this->projectAssetService->allocateAssetToProject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/reverse-impairment`

- **Route Name**: `eam.assets.reverse_impairment`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@reverseImpairment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\ReverseImpairmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `recoverable_amount`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetValuationResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `valuation_number`: `$this->valuation_number`
  - `valuation_type`: `$this->valuation_type`
  - `valuation_date`: `$this->valuation_date?->format('Y-m-d')`
  - `carrying_amount_before`: `$this->carrying_amount_before !== null ? (string) $this->carrying_amount_before : null`
  - `fair_value`: `$this->fair_value !== null ? (string) $this->fair_value : null`
  - `value_in_use`: `$this->value_in_use !== null ? (string) $this->value_in_use : null`
  - `recoverable_amount`: `$this->recoverable_amount !== null ? (string) $this->recoverable_amount : null`
  - `adjustment_amount`: `$this->adjustment_amount !== null ? (string) $this->adjustment_amount : null`
  - `revaluation_reserve_delta`: `$this->revaluation_reserve_delta !== null ? (string) $this->revaluation_reserve_delta : null`
  - `impairment_loss_amount`: `$this->impairment_loss_amount !== null ? (string) $this->impairment_loss_amount : null`
  - `carrying_amount_after`: `$this->carrying_amount_after !== null ? (string) $this->carrying_amount_after : null`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `appraiser_name`: `$this->appraiser_name`
  - `reason`: `$this->reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'valuate', $asset`
- **Service / Action Calls**: `$this->lifecycleService->reverseImpairment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/assets/{id}/tag`

- **Route Name**: `eam.assets.tag`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetOperationsController@tag`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->tags->tagData($this->asset($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tags->tagData()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/transfer`

- **Route Name**: `eam.assets.transfer`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\TransferAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `to_location_id`: `['nullable', 'required_without_all:to_custodian_id,to_project_id,to_cost_center_id', 'uuid', $this->tenantOwns('eam_asset_locations')]`
    - `to_custodian_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `to_project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `to_cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `transfer_date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetTransferResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `transfer_number`: `$this->transfer_number`
  - `from_location_id`: `$this->from_location_id`
  - `to_location_id`: `$this->to_location_id`
  - `from_custodian_id`: `$this->from_custodian_id`
  - `to_custodian_id`: `$this->to_custodian_id`
  - `from_project_id`: `$this->from_project_id`
  - `to_project_id`: `$this->to_project_id`
  - `from_cost_center_id`: `$this->from_cost_center_id`
  - `to_cost_center_id`: `$this->to_cost_center_id`
  - `transfer_date`: `$this->transfer_date?->format('Y-m-d')`
  - `status`: `$this->status`
  - `reason`: `$this->reason`
  - `is_locked`: `(bool) $this->is_locked`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'transfer', $asset`
- **Service / Action Calls**: `$this->lifecycleService->transferAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/assets/{id}/valuate`

- **Route Name**: `eam.assets.valuate`
- **Action**: `Modules\AssetManagement\Http\Controllers\FixedAssetController@valuate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\ValuateAssetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_type`: `['required', 'string', 'in:revaluation,impairment']`
    - `fair_value`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `value_in_use`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `valuation_date`: `['nullable', 'date']`
    - `appraiser_name`: `['nullable', 'string', 'max:150']`
    - `reason`: `['nullable', 'string', 'max:2000']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`
    - `apply_to_tax_book`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetValuationResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `valuation_number`: `$this->valuation_number`
  - `valuation_type`: `$this->valuation_type`
  - `valuation_date`: `$this->valuation_date?->format('Y-m-d')`
  - `carrying_amount_before`: `$this->carrying_amount_before !== null ? (string) $this->carrying_amount_before : null`
  - `fair_value`: `$this->fair_value !== null ? (string) $this->fair_value : null`
  - `value_in_use`: `$this->value_in_use !== null ? (string) $this->value_in_use : null`
  - `recoverable_amount`: `$this->recoverable_amount !== null ? (string) $this->recoverable_amount : null`
  - `adjustment_amount`: `$this->adjustment_amount !== null ? (string) $this->adjustment_amount : null`
  - `revaluation_reserve_delta`: `$this->revaluation_reserve_delta !== null ? (string) $this->revaluation_reserve_delta : null`
  - `impairment_loss_amount`: `$this->impairment_loss_amount !== null ? (string) $this->impairment_loss_amount : null`
  - `carrying_amount_after`: `$this->carrying_amount_after !== null ? (string) $this->carrying_amount_after : null`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `appraiser_name`: `$this->appraiser_name`
  - `reason`: `$this->reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'valuate', $asset`
- **Service / Action Calls**: `$this->lifecycleService->valuateAsset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/categories`

- **Route Name**: `eam.categories.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@categories`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `statutory_rate_percent`: `$this->statutory_rate_percent !== null ? (string) $this->statutory_rate_percent : null`
  - `salvage_value_percent`: `$this->salvage_value_percent !== null ? (string) $this->salvage_value_percent : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `fiscal_depreciation_method`: `$this->fiscal_depreciation_method`
  - `fiscal_rate_percent`: `$this->fiscal_rate_percent !== null ? (string) $this->fiscal_rate_percent : null`
  - `fiscal_useful_life_years`: `$this->fiscal_useful_life_years !== null ? (int) $this->fiscal_useful_life_years : null`
  - `fiscal_pro_rata_convention`: `$this->fiscal_pro_rata_convention`
  - `rate_reference`: `$this->rate_reference`
  - `gl_asset_account_code`: `$this->gl_asset_account_code`
  - `gl_accumulated_depreciation_code`: `$this->gl_accumulated_depreciation_code`
  - `gl_depreciation_expense_code`: `$this->gl_depreciation_expense_code`
  - `gl_impairment_account_code`: `$this->gl_impairment_account_code`
  - `gl_revaluation_reserve_code`: `$this->gl_revaluation_reserve_code`
  - `gl_disposal_gain_loss_code`: `$this->gl_disposal_gain_loss_code`
  - `gl_disposal_loss_code`: `$this->gl_disposal_loss_code`
  - `gl_disposal_proceeds_code`: `$this->gl_disposal_proceeds_code`
  - `gl_clearing_account_code`: `$this->gl_clearing_account_code`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/categories`

- **Route Name**: `eam.categories.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreAssetCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:60', Rule::unique('eam_asset_categories', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_categories')]`
    - `asset_type`: `['nullable', 'string', 'in:tangible,intangible,financial,real_estate,right_of_use']`
    - `depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production']`
    - `useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `statutory_rate_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `salvage_value_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `declining_balance_factor`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:10']`
    - `fiscal_depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production']`
    - `fiscal_rate_percent`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:100']`
    - `fiscal_useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `fiscal_pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `rate_reference`: `['nullable', 'string', 'max:500']`
    - `gl_asset_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_accumulated_depreciation_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_depreciation_expense_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_impairment_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_revaluation_reserve_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_gain_loss_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_loss_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_proceeds_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_clearing_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `is_depreciable`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `statutory_rate_percent`: `$this->statutory_rate_percent !== null ? (string) $this->statutory_rate_percent : null`
  - `salvage_value_percent`: `$this->salvage_value_percent !== null ? (string) $this->salvage_value_percent : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `fiscal_depreciation_method`: `$this->fiscal_depreciation_method`
  - `fiscal_rate_percent`: `$this->fiscal_rate_percent !== null ? (string) $this->fiscal_rate_percent : null`
  - `fiscal_useful_life_years`: `$this->fiscal_useful_life_years !== null ? (int) $this->fiscal_useful_life_years : null`
  - `fiscal_pro_rata_convention`: `$this->fiscal_pro_rata_convention`
  - `rate_reference`: `$this->rate_reference`
  - `gl_asset_account_code`: `$this->gl_asset_account_code`
  - `gl_accumulated_depreciation_code`: `$this->gl_accumulated_depreciation_code`
  - `gl_depreciation_expense_code`: `$this->gl_depreciation_expense_code`
  - `gl_impairment_account_code`: `$this->gl_impairment_account_code`
  - `gl_revaluation_reserve_code`: `$this->gl_revaluation_reserve_code`
  - `gl_disposal_gain_loss_code`: `$this->gl_disposal_gain_loss_code`
  - `gl_disposal_loss_code`: `$this->gl_disposal_loss_code`
  - `gl_disposal_proceeds_code`: `$this->gl_disposal_proceeds_code`
  - `gl_clearing_account_code`: `$this->gl_clearing_account_code`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->auditLedger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/categories/{id}`

- **Route Name**: `eam.categories.show`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@showCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `statutory_rate_percent`: `$this->statutory_rate_percent !== null ? (string) $this->statutory_rate_percent : null`
  - `salvage_value_percent`: `$this->salvage_value_percent !== null ? (string) $this->salvage_value_percent : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `fiscal_depreciation_method`: `$this->fiscal_depreciation_method`
  - `fiscal_rate_percent`: `$this->fiscal_rate_percent !== null ? (string) $this->fiscal_rate_percent : null`
  - `fiscal_useful_life_years`: `$this->fiscal_useful_life_years !== null ? (int) $this->fiscal_useful_life_years : null`
  - `fiscal_pro_rata_convention`: `$this->fiscal_pro_rata_convention`
  - `rate_reference`: `$this->rate_reference`
  - `gl_asset_account_code`: `$this->gl_asset_account_code`
  - `gl_accumulated_depreciation_code`: `$this->gl_accumulated_depreciation_code`
  - `gl_depreciation_expense_code`: `$this->gl_depreciation_expense_code`
  - `gl_impairment_account_code`: `$this->gl_impairment_account_code`
  - `gl_revaluation_reserve_code`: `$this->gl_revaluation_reserve_code`
  - `gl_disposal_gain_loss_code`: `$this->gl_disposal_gain_loss_code`
  - `gl_disposal_loss_code`: `$this->gl_disposal_loss_code`
  - `gl_disposal_proceeds_code`: `$this->gl_disposal_proceeds_code`
  - `gl_clearing_account_code`: `$this->gl_clearing_account_code`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/categories/{id}`

- **Route Name**: `eam.categories.update`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@updateCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreAssetCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:60', Rule::unique('eam_asset_categories', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_categories')]`
    - `asset_type`: `['nullable', 'string', 'in:tangible,intangible,financial,real_estate,right_of_use']`
    - `depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production']`
    - `useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `statutory_rate_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `salvage_value_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `declining_balance_factor`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:10']`
    - `fiscal_depreciation_method`: `['nullable', 'string', 'in:straight_line,declining_balance,double_declining_balance,units_of_production']`
    - `fiscal_rate_percent`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:100']`
    - `fiscal_useful_life_years`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `fiscal_pro_rata_convention`: `['nullable', 'string', 'in:full,monthly,daily,half_year']`
    - `rate_reference`: `['nullable', 'string', 'max:500']`
    - `gl_asset_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_accumulated_depreciation_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_depreciation_expense_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_impairment_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_revaluation_reserve_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_gain_loss_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_loss_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_disposal_proceeds_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `gl_clearing_account_code`: `['nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9._-]+$/']`
    - `is_depreciable`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetCategoryResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `asset_type`: `$this->asset_type`
  - `depreciation_method`: `$this->depreciation_method`
  - `useful_life_years`: `$this->useful_life_years !== null ? (int) $this->useful_life_years : null`
  - `statutory_rate_percent`: `$this->statutory_rate_percent !== null ? (string) $this->statutory_rate_percent : null`
  - `salvage_value_percent`: `$this->salvage_value_percent !== null ? (string) $this->salvage_value_percent : null`
  - `pro_rata_convention`: `$this->pro_rata_convention`
  - `declining_balance_factor`: `$this->declining_balance_factor !== null ? (string) $this->declining_balance_factor : null`
  - `fiscal_depreciation_method`: `$this->fiscal_depreciation_method`
  - `fiscal_rate_percent`: `$this->fiscal_rate_percent !== null ? (string) $this->fiscal_rate_percent : null`
  - `fiscal_useful_life_years`: `$this->fiscal_useful_life_years !== null ? (int) $this->fiscal_useful_life_years : null`
  - `fiscal_pro_rata_convention`: `$this->fiscal_pro_rata_convention`
  - `rate_reference`: `$this->rate_reference`
  - `gl_asset_account_code`: `$this->gl_asset_account_code`
  - `gl_accumulated_depreciation_code`: `$this->gl_accumulated_depreciation_code`
  - `gl_depreciation_expense_code`: `$this->gl_depreciation_expense_code`
  - `gl_impairment_account_code`: `$this->gl_impairment_account_code`
  - `gl_revaluation_reserve_code`: `$this->gl_revaluation_reserve_code`
  - `gl_disposal_gain_loss_code`: `$this->gl_disposal_gain_loss_code`
  - `gl_disposal_loss_code`: `$this->gl_disposal_loss_code`
  - `gl_disposal_proceeds_code`: `$this->gl_disposal_proceeds_code`
  - `gl_clearing_account_code`: `$this->gl_clearing_account_code`
  - `is_depreciable`: `(bool) $this->is_depreciable`
  - `is_active`: `(bool) $this->is_active`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->auditLedger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($data['parent_id'] ?? null) === (string) $category->id)`
  - Branch: `if (isset($data['useful_life_years']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/classes`

- **Route Name**: `eam.classes.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@classes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetClassResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `criticality`: `$this->criticality`
  - `default_maintenance_interval_days`: `$this->default_maintenance_interval_days !== null ? (int) $this->default_maintenance_interval_days : null`
  - `requires_custodian`: `(bool) $this->requires_custodian`
  - `requires_calibration`: `(bool) $this->requires_calibration`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/classes`

- **Route Name**: `eam.classes.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeClass`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreAssetClassRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:60', Rule::unique('eam_asset_classes', 'code')->where('tenant_id', $this->tenantId())]`
    - `name`: `['required', 'string', 'max:150']`
    - `criticality`: `['nullable', 'string', 'in:low,medium,high,mission_critical']`
    - `default_maintenance_interval_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `requires_custodian`: `['nullable', 'boolean']`
    - `requires_calibration`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetClassResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `criticality`: `$this->criticality`
  - `default_maintenance_interval_days`: `$this->default_maintenance_interval_days !== null ? (int) $this->default_maintenance_interval_days : null`
  - `requires_custodian`: `(bool) $this->requires_custodian`
  - `requires_calibration`: `(bool) $this->requires_calibration`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/depreciation/runs`

- **Route Name**: `eam.depreciation.runs.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@indexRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `ledger_type`
  - `per_page` (default: `'25'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `ledger_type`: `$this->ledger_type`
  - `assets_processed_count`: `$this->assets_processed_count !== null ? (int) $this->assets_processed_count : null`
  - `total_depreciation_amount`: `$this->total_depreciation_amount !== null ? (string) $this->total_depreciation_amount : null`
  - `status`: `$this->status`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `summary_metrics`: `$this->summary_metrics`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('ledger_type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/depreciation/runs`

- **Route Name**: `eam.depreciation.runs.execute`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@executeRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\RunDepreciationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_code`: `['required', 'string', 'max:20']`
    - `period_type`: `['nullable', 'string', 'in:monthly,quarterly,yearly']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs,management,civil,fiscal']`
    - `single_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `category_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_categories')]`
    - `units_produced_by_asset_id`: `['nullable', 'array', 'max:5000']`
    - `units_produced_by_asset_id.*`: `['numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `ledger_type`: `$this->ledger_type`
  - `assets_processed_count`: `$this->assets_processed_count !== null ? (int) $this->assets_processed_count : null`
  - `total_depreciation_amount`: `$this->total_depreciation_amount !== null ? (string) $this->total_depreciation_amount : null`
  - `status`: `$this->status`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `summary_metrics`: `$this->summary_metrics`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->depreciationEngine->executeDepreciationRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/depreciation/runs/{id}`

- **Route Name**: `eam.depreciation.runs.show`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@showRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `ledger_type`: `$this->ledger_type`
  - `assets_processed_count`: `$this->assets_processed_count !== null ? (int) $this->assets_processed_count : null`
  - `total_depreciation_amount`: `$this->total_depreciation_amount !== null ? (string) $this->total_depreciation_amount : null`
  - `status`: `$this->status`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `summary_metrics`: `$this->summary_metrics`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/depreciation/runs/{id}/post-to-gl`

- **Route Name**: `eam.depreciation.runs.post_to_gl`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@postRunToGl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `ledger_type`: `$this->ledger_type`
  - `assets_processed_count`: `$this->assets_processed_count !== null ? (int) $this->assets_processed_count : null`
  - `total_depreciation_amount`: `$this->total_depreciation_amount !== null ? (string) $this->total_depreciation_amount : null`
  - `status`: `$this->status`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `summary_metrics`: `$this->summary_metrics`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->depreciationEngine->postRunToGl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/depreciation/simulate`

- **Route Name**: `eam.depreciation.simulate`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\RunDepreciationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_code`: `['required', 'string', 'max:20']`
    - `period_type`: `['nullable', 'string', 'in:monthly,quarterly,yearly']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs,management,civil,fiscal']`
    - `single_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `category_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_categories')]`
    - `units_produced_by_asset_id`: `['nullable', 'array', 'max:5000']`
    - `units_produced_by_asset_id.*`: `['numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->depreciationEngine->simulateRun($this->runDto($request), $request->validated('category_id'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->depreciationEngine->simulateRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/depreciation/year-end-batch`

- **Route Name**: `eam.depreciation.year_end_batch`
- **Action**: `Modules\AssetManagement\Http\Controllers\DepreciationController@executeYearEndBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\ExecuteYearEndBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:1900', 'max:2200']`
    - `auto_post_to_gl`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\DepreciationRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `period_code`: `$this->period_code`
  - `period_type`: `$this->period_type`
  - `ledger_type`: `$this->ledger_type`
  - `assets_processed_count`: `$this->assets_processed_count !== null ? (int) $this->assets_processed_count : null`
  - `total_depreciation_amount`: `$this->total_depreciation_amount !== null ? (string) $this->total_depreciation_amount : null`
  - `status`: `$this->status`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `summary_metrics`: `$this->summary_metrics`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->depreciationEngine->executeYearEndBatch()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/fiscal-rates`

- **Route Name**: `eam.fiscal_rates.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@fiscalRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `jurisdiction`
  - `sector_code`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\FiscalDepreciationRateResource`
  - `id`: `$this->id`
  - `jurisdiction`: `$this->jurisdiction`
  - `regime_code`: `$this->regime_code`
  - `sector_code`: `$this->sector_code`
  - `sector_name`: `$this->sector_name`
  - `category_code`: `$this->category_code`
  - `category_name`: `$this->category_name`
  - `localized_category_name`: `$this->localizedCategoryName($locale)`
  - `declining_rate_percent`: `$this->declining_rate_percent !== null ? (string) $this->declining_rate_percent : null`
  - `linear_rate_percent`: `$this->linear_rate_percent !== null ? (string) $this->linear_rate_percent : null`
  - `first_year_half_rate`: `(bool) $this->first_year_half_rate`
  - `immediate_expensing_allowed`: `(bool) $this->immediate_expensing_allowed`
  - `immediate_expensing_threshold`: `$this->immediate_expensing_threshold !== null ? (string) $this->immediate_expensing_threshold : null`
  - `legal_reference`: `$this->legal_reference`
  - `translations`: `$this->translations`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('jurisdiction'))`
  - Branch: `if ($request->filled('sector_code'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/locations`

- **Route Name**: `eam.locations.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@locations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetLocationResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `location_type`: `$this->location_type`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/locations`

- **Route Name**: `eam.locations.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@storeLocation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreAssetLocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:60', Rule::unique('eam_asset_locations', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_locations')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `location_type`: `['nullable', 'string', 'in:facility,building,floor,room,yard,mobile,project_site']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetLocationResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `location_type`: `$this->location_type`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/locations/{id}`

- **Route Name**: `eam.locations.update`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetCatalogController@updateLocation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreAssetLocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:60', Rule::unique('eam_asset_locations', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:150']`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_locations')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `location_type`: `['nullable', 'string', 'in:facility,building,floor,room,yard,mobile,project_site']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\AssetLocationResource`
  - `id`: `$this->id`
  - `parent_id`: `$this->parent_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `location_type`: `$this->location_type`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($data['parent_id'] ?? null) === (string) $location->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/maintenance/plans`

- **Route Name**: `eam.maintenance.plans.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@indexPlans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `asset_id`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenancePlanResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `maintenance_type`: `$this->maintenance_type`
  - `trigger_type`: `$this->trigger_type`
  - `frequency_days`: `$this->frequency_days !== null ? (int) $this->frequency_days : null`
  - `meter_code`: `$this->meter_code`
  - `meter_interval_units`: `$this->meter_interval_units !== null ? (string) $this->meter_interval_units : null`
  - `last_meter_reading`: `$this->last_meter_reading !== null ? (string) $this->last_meter_reading : null`
  - `next_due_meter`: `$this->next_due_meter !== null ? (string) $this->next_due_meter : null`
  - `lead_time_days`: `$this->lead_time_days !== null ? (int) $this->lead_time_days : null`
  - `estimated_duration_hours`: `$this->estimated_duration_hours !== null ? (string) $this->estimated_duration_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `last_executed_date`: `$this->last_executed_date?->format('Y-m-d')`
  - `next_due_date`: `$this->next_due_date?->format('Y-m-d')`
  - `is_active`: `(bool) $this->is_active`
  - `checklist`: `$this->checklist`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('asset_id'))`
  - Branch: `if ($request->boolean('active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/plans`

- **Route Name**: `eam.maintenance.plans.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@storePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreMaintenancePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:200']`
    - `plan_code`: `['nullable', 'string', 'max:60', Rule::unique('eam_maintenance_plans', 'plan_code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `asset_id`: `['nullable', $this->isMethod('post') ? 'required_without:asset_class_id' : 'sometimes', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `asset_class_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_classes')]`
    - `maintenance_type`: `['nullable', 'string', 'in:preventive,condition_based,predictive,calibration']`
    - `trigger_type`: `['nullable', 'string', 'in:time,meter,time_or_meter']`
    - `frequency_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `meter_code`: `['nullable', 'required_if:trigger_type,meter,time_or_meter', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/']`
    - `meter_interval_units`: `['nullable', 'required_if:trigger_type,meter,time_or_meter', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_hours`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `estimated_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `next_due_date`: `['nullable', 'date']`
    - `is_active`: `['nullable', 'boolean']`
    - `checklist`: `['nullable', 'array', 'max:200']`
    - `checklist.*`: `['string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenancePlanResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `maintenance_type`: `$this->maintenance_type`
  - `trigger_type`: `$this->trigger_type`
  - `frequency_days`: `$this->frequency_days !== null ? (int) $this->frequency_days : null`
  - `meter_code`: `$this->meter_code`
  - `meter_interval_units`: `$this->meter_interval_units !== null ? (string) $this->meter_interval_units : null`
  - `last_meter_reading`: `$this->last_meter_reading !== null ? (string) $this->last_meter_reading : null`
  - `next_due_meter`: `$this->next_due_meter !== null ? (string) $this->next_due_meter : null`
  - `lead_time_days`: `$this->lead_time_days !== null ? (int) $this->lead_time_days : null`
  - `estimated_duration_hours`: `$this->estimated_duration_hours !== null ? (string) $this->estimated_duration_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `last_executed_date`: `$this->last_executed_date?->format('Y-m-d')`
  - `next_due_date`: `$this->next_due_date?->format('Y-m-d')`
  - `is_active`: `(bool) $this->is_active`
  - `checklist`: `$this->checklist`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->createMaintenancePlan()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/maintenance/plans/due`

- **Route Name**: `eam.maintenance.plans.due`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@duePlans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenancePlanResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `maintenance_type`: `$this->maintenance_type`
  - `trigger_type`: `$this->trigger_type`
  - `frequency_days`: `$this->frequency_days !== null ? (int) $this->frequency_days : null`
  - `meter_code`: `$this->meter_code`
  - `meter_interval_units`: `$this->meter_interval_units !== null ? (string) $this->meter_interval_units : null`
  - `last_meter_reading`: `$this->last_meter_reading !== null ? (string) $this->last_meter_reading : null`
  - `next_due_meter`: `$this->next_due_meter !== null ? (string) $this->next_due_meter : null`
  - `lead_time_days`: `$this->lead_time_days !== null ? (int) $this->lead_time_days : null`
  - `estimated_duration_hours`: `$this->estimated_duration_hours !== null ? (string) $this->estimated_duration_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `last_executed_date`: `$this->last_executed_date?->format('Y-m-d')`
  - `next_due_date`: `$this->next_due_date?->format('Y-m-d')`
  - `is_active`: `(bool) $this->is_active`
  - `checklist`: `$this->checklist`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->duePlans()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/maintenance/plans/{id}`

- **Route Name**: `eam.maintenance.plans.show`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@showPlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenancePlanResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `maintenance_type`: `$this->maintenance_type`
  - `trigger_type`: `$this->trigger_type`
  - `frequency_days`: `$this->frequency_days !== null ? (int) $this->frequency_days : null`
  - `meter_code`: `$this->meter_code`
  - `meter_interval_units`: `$this->meter_interval_units !== null ? (string) $this->meter_interval_units : null`
  - `last_meter_reading`: `$this->last_meter_reading !== null ? (string) $this->last_meter_reading : null`
  - `next_due_meter`: `$this->next_due_meter !== null ? (string) $this->next_due_meter : null`
  - `lead_time_days`: `$this->lead_time_days !== null ? (int) $this->lead_time_days : null`
  - `estimated_duration_hours`: `$this->estimated_duration_hours !== null ? (string) $this->estimated_duration_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `last_executed_date`: `$this->last_executed_date?->format('Y-m-d')`
  - `next_due_date`: `$this->next_due_date?->format('Y-m-d')`
  - `is_active`: `(bool) $this->is_active`
  - `checklist`: `$this->checklist`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/eam/maintenance/plans/{id}`

- **Route Name**: `eam.maintenance.plans.update`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@updatePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreMaintenancePlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('post') ? 'required' : 'sometimes', 'string', 'max:200']`
    - `plan_code`: `['nullable', 'string', 'max:60', Rule::unique('eam_maintenance_plans', 'plan_code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `asset_id`: `['nullable', $this->isMethod('post') ? 'required_without:asset_class_id' : 'sometimes', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `asset_class_id`: `['nullable', 'uuid', $this->tenantOwns('eam_asset_classes')]`
    - `maintenance_type`: `['nullable', 'string', 'in:preventive,condition_based,predictive,calibration']`
    - `trigger_type`: `['nullable', 'string', 'in:time,meter,time_or_meter']`
    - `frequency_days`: `['nullable', 'integer', 'min:1', 'max:3650']`
    - `meter_code`: `['nullable', 'required_if:trigger_type,meter,time_or_meter', 'string', 'max:40', 'regex:/^[a-z0-9_]+$/']`
    - `meter_interval_units`: `['nullable', 'required_if:trigger_type,meter,time_or_meter', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `estimated_duration_hours`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `estimated_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `next_due_date`: `['nullable', 'date']`
    - `is_active`: `['nullable', 'boolean']`
    - `checklist`: `['nullable', 'array', 'max:200']`
    - `checklist.*`: `['string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenancePlanResource`
  - `id`: `$this->id`
  - `asset_id`: `$this->asset_id`
  - `asset_class_id`: `$this->asset_class_id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `maintenance_type`: `$this->maintenance_type`
  - `trigger_type`: `$this->trigger_type`
  - `frequency_days`: `$this->frequency_days !== null ? (int) $this->frequency_days : null`
  - `meter_code`: `$this->meter_code`
  - `meter_interval_units`: `$this->meter_interval_units !== null ? (string) $this->meter_interval_units : null`
  - `last_meter_reading`: `$this->last_meter_reading !== null ? (string) $this->last_meter_reading : null`
  - `next_due_meter`: `$this->next_due_meter !== null ? (string) $this->next_due_meter : null`
  - `lead_time_days`: `$this->lead_time_days !== null ? (int) $this->lead_time_days : null`
  - `estimated_duration_hours`: `$this->estimated_duration_hours !== null ? (string) $this->estimated_duration_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `last_executed_date`: `$this->last_executed_date?->format('Y-m-d')`
  - `next_due_date`: `$this->next_due_date?->format('Y-m-d')`
  - `is_active`: `(bool) $this->is_active`
  - `checklist`: `$this->checklist`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->updateMaintenancePlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/plans/{id}/work-orders`

- **Route Name**: `eam.maintenance.plans.work_orders.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@generateWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\GenerateWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheduled_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->generateWorkOrderFromPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/maintenance/work-orders`

- **Route Name**: `eam.maintenance.work_orders.index`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@indexWorkOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/work-orders`

- **Route Name**: `eam.maintenance.work_orders.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@storeWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StoreMaintenanceWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `asset_id`: `['required', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `plan_id`: `['nullable', 'uuid', $this->tenantOwns('eam_maintenance_plans')]`
    - `maintenance_type`: `['nullable', 'string', 'in:preventive,corrective,condition_based,emergency,upgrade']`
    - `priority`: `['nullable', 'string', 'in:low,medium,high,critical']`
    - `scheduled_date`: `['nullable', 'date']`
    - `assigned_technician_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `problem_description`: `['nullable', 'string', 'max:5000']`
    - `estimated_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->createWorkOrder()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/maintenance/work-orders/{id}`

- **Route Name**: `eam.maintenance.work_orders.show`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@showWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\WorkOrderPartResource`
  - `id`: `$this->id`
  - `work_order_id`: `$this->work_order_id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity !== null ? (string) $this->quantity : null`
  - `unit_cost`: `$this->unit_cost !== null ? (string) $this->unit_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `consumed_at`: `$this->consumed_at?->toIso8601String()`
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/work-orders/{id}/cancel`

- **Route Name**: `eam.maintenance.work_orders.cancel`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@cancelWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\CancelWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->cancelWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/work-orders/{id}/complete`

- **Route Name**: `eam.maintenance.work_orders.complete`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@completeWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\CompleteMaintenanceWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `downtime_hours`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `labor_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `parts_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `external_service_cost`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `capitalize_as_upgrade`: `['nullable', 'boolean']`
    - `condition_after_maintenance`: `['nullable', 'string', 'in:new,excellent,good,fair,poor,damaged']`
    - `meter_reading`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:9999999999999.99']`
    - `resolution_notes`: `['nullable', 'string', 'max:5000']`
    - `parts_consumed`: `['nullable', 'array', 'max:200']`
    - `parts_consumed.*.description`: `['required_with:parts_consumed', 'string', 'max:255']`
    - `parts_consumed.*.quantity`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->completeWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/work-orders/{id}/parts`

- **Route Name**: `eam.maintenance.work_orders.parts.store`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@consumePart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\ConsumePartRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->tenantOwns('products')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `quantity`: `['required', 'numeric', 'decimal:0,4', 'gt:0', 'max:99999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\WorkOrderPartResource`
  - `id`: `$this->id`
  - `work_order_id`: `$this->work_order_id`
  - `product_id`: `$this->product_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity !== null ? (string) $this->quantity : null`
  - `unit_cost`: `$this->unit_cost !== null ? (string) $this->unit_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `consumed_at`: `$this->consumed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->consumePart()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/eam/maintenance/work-orders/{id}/start`

- **Route Name**: `eam.maintenance.work_orders.start`
- **Action**: `Modules\AssetManagement\Http\Controllers\MaintenanceController@startWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\StartWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stops_asset`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AssetManagement\Http\Resources\MaintenanceWorkOrderResource`
  - `id`: `$this->id`
  - `work_order_number`: `$this->work_order_number`
  - `asset_id`: `$this->asset_id`
  - `plan_id`: `$this->plan_id`
  - `maintenance_type`: `$this->maintenance_type`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `approval_status`: `$this->approval_status`
  - `scheduled_date`: `$this->scheduled_date?->format('Y-m-d')`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `downtime_started_at`: `$this->downtime_started_at?->toIso8601String()`
  - `downtime_ended_at`: `$this->downtime_ended_at?->toIso8601String()`
  - `downtime_hours`: `$this->downtime_hours !== null ? (string) $this->downtime_hours : null`
  - `estimated_cost`: `$this->estimated_cost !== null ? (string) $this->estimated_cost : null`
  - `labor_cost`: `$this->labor_cost !== null ? (string) $this->labor_cost : null`
  - `parts_cost`: `$this->parts_cost !== null ? (string) $this->parts_cost : null`
  - `external_service_cost`: `$this->external_service_cost !== null ? (string) $this->external_service_cost : null`
  - `total_cost`: `$this->total_cost !== null ? (string) $this->total_cost : null`
  - `capitalize_as_upgrade`: `(bool) $this->capitalize_as_upgrade`
  - `condition_after_maintenance`: `$this->condition_after_maintenance`
  - `meter_reading_at_completion`: `$this->meter_reading_at_completion !== null ? (string) $this->meter_reading_at_completion : null`
  - `assigned_technician_id`: `$this->assigned_technician_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `problem_description`: `$this->problem_description`
  - `resolution_notes`: `$this->resolution_notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->maintenanceService->startWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/eam/reports/asset-register`

- **Route Name**: `eam.reports.asset_register`
- **Action**: `Modules\AssetManagement\Http\Controllers\AssetReportController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assets`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AssetManagement\Http\Requests\AssetRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:1900', 'max:2200']`
    - `ledger_type`: `['nullable', 'string', 'in:statutory,tax,ifrs,management,civil,fiscal']`
    - `format`: `['nullable', 'string', 'in:json,csv,pdf']`
    - `jurisdiction`: `['nullable', 'string', 'in:CH,IT']`
    - `locale`: `['nullable', 'string', 'in:it,en,de,fr,it-CH,de-CH,fr-CH,it-IT']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'total' => $page->total(), 'year' => $year, 'ledger_type' => $ledgerType, 'compliance_header' => $this->register->complianceHeader($tenantId, $year, $ledgerType, $jurisdiction), 'category_subtotals' => $this->register->categorySubtotals($tenantId, $year, $ledgerType), 'totals' => $this->register->totals($tenantId, $year, $ledgerType)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->register->all()`, `$this->register->complianceHeader()`, `$this->register->categorySubtotals()`, `$this->register->totals()`, `$this->register->page()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($format === 'csv')`
  - Branch: `if ($format === 'pdf')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

