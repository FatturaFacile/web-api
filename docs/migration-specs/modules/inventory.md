# Modulo: INVENTORY

Totale endpoint: **217**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/inventory/abc-classification/run` | `inventory.abc-classification.run` | `Modules\Inventory\Http\Controllers\CycleCountController@classify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/abc-overrides` | `inventory.abc-overrides.index` | `Modules\Inventory\Http\Controllers\CountingSetupController@indexOverrides` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/abc-overrides` | `inventory.abc-overrides.store` | `Modules\Inventory\Http\Controllers\CountingSetupController@storeOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/abc-runs` | `inventory.abc-runs.index` | `Modules\Inventory\Http\Controllers\CountingSetupController@indexRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/abc-runs` | `inventory.abc-runs.store` | `Modules\Inventory\Http\Controllers\CountingSetupController@storeRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/abc-runs/{id}` | `inventory.abc-runs.show` | `Modules\Inventory\Http\Controllers\CountingSetupController@showRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/adjustments` | `inventory.adjustments.index` | `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/adjustments` | `inventory.adjustments.store` | `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/adjustments/{id}` | `inventory.adjustments.show` | `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/adjustments/{id}/approve` | `inventory.adjustments.approve` | `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/adjustments/{id}/reject` | `inventory.adjustments.reject` | `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/availability` | `inventory.availability` | `Modules\Inventory\Http\Controllers\StockLotController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/barcode/lookup` | `inventory.barcode.lookup` | `Modules\Inventory\Http\Controllers\BarcodeController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/barcode/scan` | `inventory.barcode.scan` | `Modules\Inventory\Http\Controllers\BarcodeController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PATCH` | `/api/v1/inventory/bins/{id}` | `inventory.bins.update` | `Modules\Inventory\Http\Controllers\WarehouseStructureController@updateBin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/book` | `inventory.book.show` | `Modules\Inventory\Http\Controllers\InventoryBookController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/book/exports` | `inventory.book.exports.index` | `Modules\Inventory\Http\Controllers\InventoryBookController@indexExports` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/book/exports` | `inventory.book.exports.store` | `Modules\Inventory\Http\Controllers\InventoryBookController@storeExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/book/exports/{id}/download` | `inventory.book.exports.download` | `Modules\Inventory\Http\Controllers\InventoryBookController@downloadExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/carrier-drivers` | `inventory.carrier-drivers.index` | `Modules\Inventory\Http\Controllers\CarrierIntegrationController@drivers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/carriers` | `inventory.carriers.index` | `Modules\Inventory\Http\Controllers\ShippingController@carriers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/carriers` | `inventory.carriers.store` | `Modules\Inventory\Http\Controllers\ShippingController@storeCarrier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/carriers/{id}` | `inventory.carriers.update` | `Modules\Inventory\Http\Controllers\CarrierIntegrationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/carriers/{id}/rates` | `inventory.carriers.rates` | `Modules\Inventory\Http\Controllers\CarrierIntegrationController@rates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/carriers/{id}/test-connection` | `inventory.carriers.test-connection` | `Modules\Inventory\Http\Controllers\CarrierIntegrationController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/count-policy` | `inventory.count-policy.show` | `Modules\Inventory\Http\Controllers\CountingSetupController@showPolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/count-policy` | `inventory.count-policy.update` | `Modules\Inventory\Http\Controllers\CountingSetupController@updatePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts` | `inventory.counts.index` | `Modules\Inventory\Http\Controllers\InventoryCountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts` | `inventory.counts.store` | `Modules\Inventory\Http\Controllers\InventoryCountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts/assigned` | `inventory.counts.assigned` | `Modules\Inventory\Http\Controllers\CountWorkflowController@assigned` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts/{id}` | `inventory.counts.show` | `Modules\Inventory\Http\Controllers\InventoryCountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/approvals/{level}/approve` | `inventory.counts.approvals.approve` | `Modules\Inventory\Http\Controllers\CountWorkflowController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/approvals/{level}/reject` | `inventory.counts.approvals.reject` | `Modules\Inventory\Http\Controllers\CountWorkflowController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/assign` | `inventory.counts.assign` | `Modules\Inventory\Http\Controllers\CountWorkflowController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/cancel` | `inventory.counts.cancel` | `Modules\Inventory\Http\Controllers\InventoryCountController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts/{id}/events` | `inventory.counts.events` | `Modules\Inventory\Http\Controllers\CountWorkflowController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/freeze` | `inventory.counts.freeze` | `Modules\Inventory\Http\Controllers\CountWorkflowController@freeze` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/reconcile` | `inventory.counts.reconcile` | `Modules\Inventory\Http\Controllers\InventoryCountController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/record-count` | `inventory.counts.record-count` | `Modules\Inventory\Http\Controllers\InventoryCountController@recordCount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/record-counts` | `inventory.counts.record-counts` | `Modules\Inventory\Http\Controllers\CountWorkflowController@recordBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/recount` | `inventory.counts.recount` | `Modules\Inventory\Http\Controllers\InventoryCountController@recount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts/{id}/sheet` | `inventory.counts.sheet` | `Modules\Inventory\Http\Controllers\CountWorkflowController@sheet` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/counts/{id}/unfreeze` | `inventory.counts.unfreeze` | `Modules\Inventory\Http\Controllers\CountWorkflowController@unfreeze` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/counts/{id}/variance` | `inventory.counts.variance` | `Modules\Inventory\Http\Controllers\CountWorkflowController@variance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/cycle-count-plans` | `inventory.cycle-count-plans.index` | `Modules\Inventory\Http\Controllers\CycleCountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/cycle-count-plans` | `inventory.cycle-count-plans.store` | `Modules\Inventory\Http\Controllers\CycleCountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/cycle-count-plans/generate` | `inventory.cycle-count-plans.generate` | `Modules\Inventory\Http\Controllers\CountingSetupController@generatePlans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/cycle-count-plans/run-due` | `inventory.cycle-count-plans.run-due` | `Modules\Inventory\Http\Controllers\CycleCountController@runDue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/cycle-count-plans/{id}` | `inventory.cycle-count-plans.update` | `Modules\Inventory\Http\Controllers\CycleCountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/cycle-count-plans/{id}` | `inventory.cycle-count-plans.destroy` | `Modules\Inventory\Http\Controllers\CycleCountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/cycle-count-plans/{id}/run` | `inventory.cycle-count-plans.run` | `Modules\Inventory\Http\Controllers\CycleCountController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/in-transit` | `inventory.in-transit` | `Modules\Inventory\Http\Controllers\LocationTopologyController@inTransit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/items` | `inventory.items.index` | `Modules\Inventory\Http\Controllers\StockItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/items` | `inventory.items.store` | `Modules\Inventory\Http\Controllers\StockItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/items/{item}` | `inventory.items.show` | `Modules\Inventory\Http\Controllers\StockItemController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT|PATCH` | `/api/v1/inventory/items/{item}` | `inventory.items.update` | `Modules\Inventory\Http\Controllers\StockItemController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/items/{item}` | `inventory.items.destroy` | `Modules\Inventory\Http\Controllers\StockItemController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/kpis` | `inventory.kpis` | `Modules\Inventory\Http\Controllers\StockValuationController@kpis` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/labels/barcode` | `inventory.labels.barcode` | `Modules\Inventory\Http\Controllers\StockLabelController@barcode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/labels/locations` | `inventory.labels.locations` | `Modules\Inventory\Http\Controllers\LocationTopologyController@labels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/landed-costs` | `inventory.landed-costs.index` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/landed-costs` | `inventory.landed-costs.store` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/landed-costs/preview` | `inventory.landed-costs.preview` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/landed-costs/{id}` | `inventory.landed-costs.show` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/landed-costs/{id}/apply` | `inventory.landed-costs.apply` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/landed-costs/{id}/reverse` | `inventory.landed-costs.reverse` | `Modules\Inventory\Http\Controllers\LandedCostDocumentController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots` | `inventory.lots.index` | `Modules\Inventory\Http\Controllers\StockLotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots` | `inventory.lots.store` | `Modules\Inventory\Http\Controllers\StockLotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/stock` | `inventory.lots.stock` | `Modules\Inventory\Http\Controllers\StockLotController@stock` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}` | `inventory.lots.show` | `Modules\Inventory\Http\Controllers\StockLotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PATCH` | `/api/v1/inventory/lots/{id}` | `inventory.lots.update` | `Modules\Inventory\Http\Controllers\StockLotController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/block` | `inventory.lots.block` | `Modules\Inventory\Http\Controllers\StockLotController@block` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/coa` | `inventory.lots.coa.upload` | `Modules\Inventory\Http\Controllers\StockLotController@uploadCoa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}/coa` | `inventory.lots.coa.download` | `Modules\Inventory\Http\Controllers\StockLotController@downloadCoa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/components` | `inventory.lots.components.store` | `Modules\Inventory\Http\Controllers\StockLotController@addComponent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}/graph` | `inventory.lots.graph` | `Modules\Inventory\Http\Controllers\StockLotController@graph` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/quarantine` | `inventory.lots.quarantine` | `Modules\Inventory\Http\Controllers\StockLotController@quarantine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}/recall` | `inventory.lots.recall-report` | `Modules\Inventory\Http\Controllers\StockLotController@recallReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/recall` | `inventory.lots.recall` | `Modules\Inventory\Http\Controllers\StockLotController@recall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}/recall/export` | `inventory.lots.recall.export` | `Modules\Inventory\Http\Controllers\StockLotController@exportRecall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/lots/{id}/release` | `inventory.lots.release` | `Modules\Inventory\Http\Controllers\StockLotController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/lots/{id}/traceability` | `inventory.lots.traceability` | `Modules\Inventory\Http\Controllers\StockLotController@traceability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/movements` | `inventory.movements.index` | `Modules\Inventory\Http\Controllers\StockMovementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/movements/transfer` | `inventory.movements.transfer` | `Modules\Inventory\Http\Controllers\StockMovementController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/packing-lists/{id}` | `inventory.packing-lists.show` | `Modules\Inventory\Http\Controllers\StockPackingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/packing/calculate` | `inventory.packing.calculate` | `Modules\Inventory\Http\Controllers\StockPackingController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/period-closings` | `inventory.period-closings.index` | `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/period-closings` | `inventory.period-closings.store` | `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/period-closings/{id}` | `inventory.period-closings.show` | `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/period-closings/{id}/reopen` | `inventory.period-closings.reopen` | `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/pick-lists` | `inventory.pick-lists.index` | `Modules\Inventory\Http\Controllers\StockPickListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/pick-lists` | `inventory.pick-lists.store` | `Modules\Inventory\Http\Controllers\StockPickListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/pick-lists/{id}` | `inventory.pick-lists.show` | `Modules\Inventory\Http\Controllers\StockPickListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/pick-lists/{id}/cancel` | `inventory.pick-lists.cancel` | `Modules\Inventory\Http\Controllers\StockPickListController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/pick-lists/{id}/lines/{lineId}/confirm` | `inventory.pick-lists.lines.confirm` | `Modules\Inventory\Http\Controllers\StockPickListController@confirmLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/pick-lists/{id}/next-stop` | `inventory.pick-lists.next-stop` | `Modules\Inventory\Http\Controllers\StockPickListController@nextStop` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/pick-lists/{id}/packing-list` | `inventory.pick-lists.packing-list` | `Modules\Inventory\Http\Controllers\StockPackingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/pick-lists/{id}/ship` | `inventory.pick-lists.ship` | `Modules\Inventory\Http\Controllers\OutboundController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/portal-requests` | `inventory.portal-requests.index` | `Modules\Inventory\Http\Controllers\PortalMovementRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/portal-requests/{id}/approve` | `inventory.portal-requests.approve` | `Modules\Inventory\Http\Controllers\PortalMovementRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/portal-requests/{id}/reject` | `inventory.portal-requests.reject` | `Modules\Inventory\Http\Controllers\PortalMovementRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/putaway` | `inventory.putaway.execute` | `Modules\Inventory\Http\Controllers\PutawayController@putAway` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/putaway-rules` | `inventory.putaway-rules.index` | `Modules\Inventory\Http\Controllers\PutawayController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/putaway-rules` | `inventory.putaway-rules.store` | `Modules\Inventory\Http\Controllers\PutawayController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/putaway-rules/{id}` | `inventory.putaway-rules.update` | `Modules\Inventory\Http\Controllers\PutawayController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/putaway-rules/{id}` | `inventory.putaway-rules.destroy` | `Modules\Inventory\Http\Controllers\PutawayController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/putaway/suggest` | `inventory.putaway.suggest` | `Modules\Inventory\Http\Controllers\PutawayController@suggest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/quants` | `inventory.quants.index` | `Modules\Inventory\Http\Controllers\StockQuantController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/quants/as-of` | `inventory.quants.as-of` | `Modules\Inventory\Http\Controllers\StockQuantController@asOf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/quants/{id}` | `inventory.quants.show` | `Modules\Inventory\Http\Controllers\StockQuantController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/reorder-rules` | `inventory.reorder-rules.index` | `Modules\Inventory\Http\Controllers\ReplenishmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/reorder-rules` | `inventory.reorder-rules.store` | `Modules\Inventory\Http\Controllers\ReplenishmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/reorder-rules/{id}` | `inventory.reorder-rules.update` | `Modules\Inventory\Http\Controllers\ReplenishmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/reorder-rules/{id}` | `inventory.reorder-rules.destroy` | `Modules\Inventory\Http\Controllers\ReplenishmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/repair-orders` | `inventory.repair-orders.index` | `Modules\Inventory\Http\Controllers\RepairOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/repair-orders` | `inventory.repair-orders.store` | `Modules\Inventory\Http\Controllers\RepairOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/repair-orders/{id}` | `inventory.repair-orders.show` | `Modules\Inventory\Http\Controllers\RepairOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/repair-orders/{id}/invoice` | `inventory.repair-orders.invoice` | `Modules\Inventory\Http\Controllers\RepairOrderController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/repair-orders/{id}/parts` | `inventory.repair-orders.parts` | `Modules\Inventory\Http\Controllers\RepairOrderController@addPart` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/repair-orders/{id}/status` | `inventory.repair-orders.status` | `Modules\Inventory\Http\Controllers\RepairOrderController@advance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/replenishment/hand-off` | `inventory.replenishment.hand-off` | `Modules\Inventory\Http\Controllers\ReplenishmentController@handOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/inventory/replenishment/suggestions` | `inventory.replenishment.suggestions` | `Modules\Inventory\Http\Controllers\ReplenishmentController@suggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/reservations` | `inventory.reservations.index` | `Modules\Inventory\Http\Controllers\StockReservationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/reservations` | `inventory.reservations.store` | `Modules\Inventory\Http\Controllers\StockReservationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/reservations/{id}/release` | `inventory.reservations.release` | `Modules\Inventory\Http\Controllers\StockReservationController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/safety-sheets` | `inventory.safety-sheets.index` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/safety-sheets` | `inventory.safety-sheets.store` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/safety-sheets/deliveries/{deliveryNoteId}` | `inventory.safety-sheets.deliveries` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@deliveries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/safety-sheets/deliveries/{deliveryNoteId}/send` | `inventory.safety-sheets.deliveries.send` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/safety-sheets/versions/{versionId}/file` | `inventory.safety-sheets.versions.file` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/safety-sheets/{id}/versions` | `inventory.safety-sheets.versions.index` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@versions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/safety-sheets/{id}/versions` | `inventory.safety-sheets.versions.store` | `Modules\Inventory\Http\Controllers\SafetyDataSheetController@addVersion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/sales-order-auto-reservations` | `inventory.sales-order-auto-reservations.index` | `Modules\Inventory\Http\Controllers\SalesOrderAutoReservationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/sales-orders/{id}/release-reservations` | `inventory.sales-orders.release-reservations` | `Modules\Inventory\Http\Controllers\OutboundController@releaseReservations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/sales-orders/{id}/reserve` | `inventory.sales-orders.reserve` | `Modules\Inventory\Http\Controllers\OutboundController@reserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/serials` | `inventory.serials.index` | `Modules\Inventory\Http\Controllers\StockSerialController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/serials` | `inventory.serials.store` | `Modules\Inventory\Http\Controllers\StockSerialController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/serials/warranty-lookup` | `inventory.serials.warranty-lookup` | `Modules\Inventory\Http\Controllers\StockSerialController@warrantyLookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/serials/{id}` | `inventory.serials.show` | `Modules\Inventory\Http\Controllers\StockSerialController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PATCH` | `/api/v1/inventory/serials/{id}` | `inventory.serials.update` | `Modules\Inventory\Http\Controllers\StockSerialController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/serials/{id}/block` | `inventory.serials.block` | `Modules\Inventory\Http\Controllers\StockSerialController@block` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/serials/{id}/graph` | `inventory.serials.graph` | `Modules\Inventory\Http\Controllers\StockSerialController@graph` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/serials/{id}/quarantine` | `inventory.serials.quarantine` | `Modules\Inventory\Http\Controllers\StockSerialController@quarantine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/serials/{id}/recall` | `inventory.serials.recall-report` | `Modules\Inventory\Http\Controllers\StockSerialController@recallReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/serials/{id}/release` | `inventory.serials.release` | `Modules\Inventory\Http\Controllers\StockSerialController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/serials/{id}/warranty` | `inventory.serials.warranty` | `Modules\Inventory\Http\Controllers\RepairOrderController@recordWarranty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PATCH` | `/api/v1/inventory/serials/{id}/warranty` | `inventory.serials.warranty.update` | `Modules\Inventory\Http\Controllers\StockSerialController@updateWarranty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/shelf-life/dashboard` | `inventory.shelf-life.dashboard` | `Modules\Inventory\Http\Controllers\ShelfLifeController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/shelf-life/override-logs` | `inventory.shelf-life.override-logs` | `Modules\Inventory\Http\Controllers\ShelfLifeController@overrideLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/shelf-life/run-quarantine-check` | `inventory.shelf-life.run-quarantine-check` | `Modules\Inventory\Http\Controllers\ShelfLifeController@runQuarantineCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/shipments` | `inventory.shipments.store` | `Modules\Inventory\Http\Controllers\ShippingController@storeShipment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/shipments/{id}` | `inventory.shipments.show` | `Modules\Inventory\Http\Controllers\ShippingController@showShipment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/shipments/{id}/cancel` | `inventory.shipments.cancel` | `Modules\Inventory\Http\Controllers\CarrierIntegrationController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/shipments/{id}/label` | `inventory.shipments.label` | `Modules\Inventory\Http\Controllers\ShippingController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/shipments/{id}/refresh` | `inventory.shipments.refresh` | `Modules\Inventory\Http\Controllers\ShippingController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/shipments/{id}/tracking` | `inventory.shipments.tracking` | `Modules\Inventory\Http\Controllers\ShippingController@addTrackingEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/terminal/count` | `inventory.terminal.count` | `Modules\Inventory\Http\Controllers\WarehouseTerminalController@count` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/terminal/pick` | `inventory.terminal.pick` | `Modules\Inventory\Http\Controllers\WarehouseTerminalController@pick` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/terminal/receipt` | `inventory.terminal.receipt` | `Modules\Inventory\Http\Controllers\WarehouseTerminalController@receipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/terminal/transfer` | `inventory.terminal.transfer` | `Modules\Inventory\Http\Controllers\WarehouseTerminalController@transfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/traceability/ddt/{deliveryNoteId}/graph` | `inventory.traceability.ddt.graph` | `Modules\Inventory\Http\Controllers\StockLotController@ddtGraph` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/transfer-orders` | `inventory.transfer-orders.index` | `Modules\Inventory\Http\Controllers\TransferOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders` | `inventory.transfer-orders.store` | `Modules\Inventory\Http\Controllers\TransferOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/transfer-orders/{id}` | `inventory.transfer-orders.show` | `Modules\Inventory\Http\Controllers\TransferOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders/{id}/approve` | `inventory.transfer-orders.approve` | `Modules\Inventory\Http\Controllers\TransferOrderController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders/{id}/cancel` | `inventory.transfer-orders.cancel` | `Modules\Inventory\Http\Controllers\TransferOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders/{id}/close` | `inventory.transfer-orders.close` | `Modules\Inventory\Http\Controllers\TransferOrderController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders/{id}/receive` | `inventory.transfer-orders.receive` | `Modules\Inventory\Http\Controllers\TransferOrderController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/transfer-orders/{id}/ship` | `inventory.transfer-orders.ship` | `Modules\Inventory\Http\Controllers\TransferOrderController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/valuation/at-date` | `inventory.valuation.at-date` | `Modules\Inventory\Http\Controllers\StockValuationController@atDate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/valuation/categories/{id}` | `inventory.valuation.categories.update` | `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@updateCategory` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/valuation/config` | `inventory.valuation.config` | `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/valuation/cost-layers` | `inventory.valuation.cost-layers.index` | `Modules\Inventory\Http\Controllers\InventoryCostLayerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/valuation/items/{id}` | `inventory.valuation.items.update` | `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@updateItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/valuation/snapshot` | `inventory.valuation.snapshot` | `Modules\Inventory\Http\Controllers\StockValuationController@captureSnapshot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/valuation/summary` | `inventory.valuation.summary` | `Modules\Inventory\Http\Controllers\StockValuationController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses` | `inventory.warehouses.index` | `Modules\Inventory\Http\Controllers\WarehouseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/warehouses` | `inventory.warehouses.store` | `Modules\Inventory\Http\Controllers\WarehouseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses/{id}/bins` | `inventory.warehouses.bins.index` | `Modules\Inventory\Http\Controllers\WarehouseStructureController@bins` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses/{id}/capacity-summary` | `inventory.warehouses.capacity-summary` | `Modules\Inventory\Http\Controllers\LocationTopologyController@capacitySummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/warehouses/{id}/locations` | `inventory.warehouses.locations.store` | `Modules\Inventory\Http\Controllers\WarehouseLocationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/warehouses/{id}/locations/bulk` | `inventory.warehouses.locations.bulk` | `Modules\Inventory\Http\Controllers\LocationTopologyController@bulk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses/{id}/tree` | `inventory.warehouses.tree` | `Modules\Inventory\Http\Controllers\LocationTopologyController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses/{id}/zones` | `inventory.warehouses.zones.index` | `Modules\Inventory\Http\Controllers\WarehouseStructureController@zones` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warehouses/{warehouse}` | `inventory.warehouses.show` | `Modules\Inventory\Http\Controllers\WarehouseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT|PATCH` | `/api/v1/inventory/warehouses/{warehouse}` | `inventory.warehouses.update` | `Modules\Inventory\Http\Controllers\WarehouseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/warehouses/{warehouse}` | `inventory.warehouses.destroy` | `Modules\Inventory\Http\Controllers\WarehouseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/warranties/lookup` | `inventory.warranties.lookup` | `Modules\Inventory\Http\Controllers\RepairOrderController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/waves` | `inventory.waves.index` | `Modules\Inventory\Http\Controllers\OutboundController@waves` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/waves` | `inventory.waves.store` | `Modules\Inventory\Http\Controllers\OutboundController@releaseWave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/waves/{id}` | `inventory.waves.show` | `Modules\Inventory\Http\Controllers\OutboundController@showWave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/waves/{id}/cancel` | `inventory.waves.cancel` | `Modules\Inventory\Http\Controllers\OutboundController@cancelWave` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/weighbridge/readings` | `inventory.weighbridge.readings.store` | `Modules\Inventory\Http\Controllers\WeighbridgeController@storeReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/weighbridge/readings/latest` | `inventory.weighbridge.readings.latest` | `Modules\Inventory\Http\Controllers\WeighbridgeController@latestReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/weighbridge/tickets` | `inventory.weighbridge.tickets.index` | `Modules\Inventory\Http\Controllers\WeighbridgeController@tickets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/weighbridge/tickets` | `inventory.weighbridge.tickets.store` | `Modules\Inventory\Http\Controllers\WeighbridgeController@open` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/weighbridge/tickets/{id}/bill` | `inventory.weighbridge.tickets.bill` | `Modules\Inventory\Http\Controllers\WeighbridgeController@bill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/weighbridge/tickets/{id}/second-weighing` | `inventory.weighbridge.tickets.second-weighing` | `Modules\Inventory\Http\Controllers\WeighbridgeController@secondWeighing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/weighbridge/vehicles` | `inventory.weighbridge.vehicles.index` | `Modules\Inventory\Http\Controllers\WeighbridgeController@vehicles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/weighbridge/vehicles` | `inventory.weighbridge.vehicles.store` | `Modules\Inventory\Http\Controllers\WeighbridgeController@storeVehicle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PATCH` | `/api/v1/inventory/zones/{id}` | `inventory.zones.update` | `Modules\Inventory\Http\Controllers\WarehouseStructureController@updateZone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/invoicing/product-charges` | `invoicing.product-charges.index` | `Modules\Inventory\Http\Controllers\ProductChargeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/product-charges` | `invoicing.product-charges.store` | `Modules\Inventory\Http\Controllers\ProductChargeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/product-charges/preview` | `invoicing.product-charges.preview` | `Modules\Inventory\Http\Controllers\ProductChargeController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/product-charges/{id}/products` | `invoicing.product-charges.products.store` | `Modules\Inventory\Http\Controllers\ProductChargeController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/product-charges/{id}/rates` | `invoicing.product-charges.rates.store` | `Modules\Inventory\Http\Controllers\ProductChargeController@storeRate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/portal/movement-requests/{token}` | `portal.movement-requests.index` | `Modules\Inventory\Http\Controllers\CustomerPortalStockController@requests` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/movement-requests/{token}` | `portal.movement-requests.store` | `Modules\Inventory\Http\Controllers\CustomerPortalStockController@storeRequest` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/stock-movements/{token}` | `portal.stock-movements` | `Modules\Inventory\Http\Controllers\CustomerPortalStockController@movements` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/stock/{token}` | `portal.stock` | `Modules\Inventory\Http\Controllers\CustomerPortalStockController@stock` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/sales/shelf-life-rules` | `sales.shelf-life-rules.index` | `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/sales/shelf-life-rules` | `sales.shelf-life-rules.store` | `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/sales/shelf-life-rules/{id}` | `sales.shelf-life-rules.show` | `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT|PATCH` | `/api/v1/sales/shelf-life-rules/{id}` | `sales.shelf-life-rules.update` | `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/sales/shelf-life-rules/{id}` | `sales.shelf-life-rules.destroy` | `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/warehouse/picking/allocate-fefo` | `warehouse.picking.allocate-fefo` | `Modules\Inventory\Http\Controllers\FefoPickingController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/warehouse/picking/{pickList}/lines/{line}/confirm` | `warehouse.picking.lines.confirm` | `Modules\Inventory\Http\Controllers\FefoPickingController@confirmLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/inventory/abc-classification/run`

- **Route Name**: `inventory.abc-classification.run`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@classify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period_days`
  - `a_share` (default: `'80'`)
  - `b_share` (default: `'95'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $abc->classify((int) $request->input('period_days'), (string) $request->input('a_share', '80'), (string) $request->input('b_share', '95'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/abc-overrides`

- **Route Name**: `inventory.abc-overrides.index`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@indexOverrides`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rows])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/abc-overrides`

- **Route Name**: `inventory.abc-overrides.store`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@storeOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`
  - `abc_class`
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\AbcOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `abc_class`: `['present', 'nullable', 'string', Rule::in(['A', 'B', 'C'])]`
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($audit->only(['id', 'stock_item_id', 'previous_class', 'new_class', 'reason', 'set_by']) + ['set_at' => $audit->set_at->toIso8601String()], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/abc-runs`

- **Route Name**: `inventory.abc-runs.index`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@indexRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAbcRunResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `period_days`: `(int) $this->period_days`
  - `a_share`: `(string) $this->a_share`
  - `b_share`: `(string) $this->b_share`
  - `period_start`: `$this->period_start->toIso8601String()`
  - `period_end`: `$this->period_end->toIso8601String()`
  - `total_consumption_value`: `(string) $this->total_consumption_value`
  - `item_count`: `(int) $this->item_count`
  - `class_a_count`: `(int) $this->class_a_count`
  - `class_b_count`: `(int) $this->class_b_count`
  - `class_c_count`: `(int) $this->class_c_count`
  - `applied`: `(bool) $this->applied`
  - `run_by`: `$this->run_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('rank')->map(static fn(InventoryAbcRunItem $item): array => ['stock_item_id' => $item->stock_item_id, 'sku' => $item->item?->sku, 'name' => $item->item?->name, 'rank' => (int) $item->rank, 'consumption_value' => (string) $item->consumption_value, 'cumulative_share' => (string) $item->cumulative_share, 'abc_class' => $item->abc_class, 'previous_class' => $item->previous_class, 'is_manual_override' => (bool) $item->is_manual_override, 'is_new_item' => (bool) $item->is_new_item])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/abc-runs`

- **Route Name**: `inventory.abc-runs.store`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@storeRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period_days`
  - `a_share`
  - `b_share`
  - `warehouse_id`
  - `apply` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\AbcRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period_days`: `['sometimes', 'integer', 'min:1', 'max:3660']`
    - `a_share`: `['sometimes', 'numeric', 'gt:0', 'lt:100']`
    - `b_share`: `['sometimes', 'numeric', 'gt:0', 'lte:100', 'gt:a_share']`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `apply`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAbcRunResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `period_days`: `(int) $this->period_days`
  - `a_share`: `(string) $this->a_share`
  - `b_share`: `(string) $this->b_share`
  - `period_start`: `$this->period_start->toIso8601String()`
  - `period_end`: `$this->period_end->toIso8601String()`
  - `total_consumption_value`: `(string) $this->total_consumption_value`
  - `item_count`: `(int) $this->item_count`
  - `class_a_count`: `(int) $this->class_a_count`
  - `class_b_count`: `(int) $this->class_b_count`
  - `class_c_count`: `(int) $this->class_c_count`
  - `applied`: `(bool) $this->applied`
  - `run_by`: `$this->run_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('rank')->map(static fn(InventoryAbcRunItem $item): array => ['stock_item_id' => $item->stock_item_id, 'sku' => $item->item?->sku, 'name' => $item->item?->name, 'rank' => (int) $item->rank, 'consumption_value' => (string) $item->consumption_value, 'cumulative_share' => (string) $item->cumulative_share, 'abc_class' => $item->abc_class, 'previous_class' => $item->previous_class, 'is_manual_override' => (bool) $item->is_manual_override, 'is_new_item' => (bool) $item->is_new_item])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Eager Loading (`with`/`load`)**: `'items.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/abc-runs/{id}`

- **Route Name**: `inventory.abc-runs.show`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@showRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAbcRunResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `period_days`: `(int) $this->period_days`
  - `a_share`: `(string) $this->a_share`
  - `b_share`: `(string) $this->b_share`
  - `period_start`: `$this->period_start->toIso8601String()`
  - `period_end`: `$this->period_end->toIso8601String()`
  - `total_consumption_value`: `(string) $this->total_consumption_value`
  - `item_count`: `(int) $this->item_count`
  - `class_a_count`: `(int) $this->class_a_count`
  - `class_b_count`: `(int) $this->class_b_count`
  - `class_c_count`: `(int) $this->class_c_count`
  - `applied`: `(bool) $this->applied`
  - `run_by`: `$this->run_by`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('rank')->map(static fn(InventoryAbcRunItem $item): array => ['stock_item_id' => $item->stock_item_id, 'sku' => $item->item?->sku, 'name' => $item->item?->name, 'rank' => (int) $item->rank, 'consumption_value' => (string) $item->consumption_value, 'cumulative_share' => (string) $item->cumulative_share, 'abc_class' => $item->abc_class, 'previous_class' => $item->previous_class, 'is_manual_override' => (bool) $item->is_manual_override, 'is_new_item' => (bool) $item->is_new_item])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/adjustments`

- **Route Name**: `inventory.adjustments.index`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', InventoryAdjustment::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/adjustments`

- **Route Name**: `inventory.adjustments.store`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `reason`
  - `lines`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreInventoryAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `reason`: `['required', 'string', 'in:cycle_count_variance,damage_loss,obsolete_write_off,found_stock,scrap']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lines.*.warehouse_bin_id`: `['required', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `lines.*.quantity_delta`: `['required', 'numeric', 'not_in:0']`
    - `lines.*.unit_cost`: `['required', 'numeric', 'min:0']`
    - `lines.*.lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', InventoryAdjustment::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/adjustments/{id}`

- **Route Name**: `inventory.adjustments.show`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $adjustment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/adjustments/{id}/approve`

- **Route Name**: `inventory.adjustments.approve`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $adjustment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/adjustments/{id}/reject`

- **Route Name**: `inventory.adjustments.reject`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryAdjustmentController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reject', $adjustment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/availability`

- **Route Name**: `inventory.availability`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `stock_item_id`: `['required', 'uuid']`
  - `warehouse_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['strategy' => $planner->strategyFor($item, $warehouse)->value, 'quants' => $planner->availability($item, $warehouse)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/barcode/lookup`

- **Route Name**: `inventory.barcode.lookup`
- **Action**: `Modules\Inventory\Http\Controllers\BarcodeController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `code`
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($lookup->lookup($request->string('code')->value(), $request->input('warehouse_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/barcode/scan`

- **Route Name**: `inventory.barcode.scan`
- **Action**: `Modules\Inventory\Http\Controllers\BarcodeController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `raw_payload`
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\BarcodeScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `raw_payload`: `['required', 'string', 'max:500']`
    - `symbology`: `['required', 'string', 'in:auto,GS1-128,EAN-13,CODE-128,QR,DataMatrix']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/inventory/bins/{id}`

- **Route Name**: `inventory.bins.update`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseStructureController@updateBin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateWarehouseBinRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bin_type`: `['sometimes', 'string', Rule::in(WarehouseBin::BIN_TYPES)]`
    - `max_quantity`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `max_weight_kg`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `max_volume_cbm`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `is_locked`: `['sometimes', 'boolean']`
    - `pick_sequence`: `['sometimes', 'nullable', 'integer', 'min:0']`
    - `block_reason`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `coord_x`: `['sometimes', 'nullable', 'numeric']`
    - `coord_y`: `['sometimes', 'nullable', 'numeric']`
    - `coord_z`: `['sometimes', 'nullable', 'numeric']`
    - `length_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `width_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `height_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0']`
    - `allow_mixed_skus`: `['sometimes', 'boolean']`
    - `allow_mixed_lots`: `['sometimes', 'boolean']`
    - `storage_type`: `['sometimes', 'string', Rule::in(WarehouseBin::STORAGE_TYPES)]`
    - `min_temp_c`: `['sometimes', 'nullable', 'numeric', 'between:-80,80']`
    - `max_temp_c`: `['sometimes', 'nullable', 'numeric', 'between:-80,80']`
    - `is_hazmat_allowed`: `['sometimes', 'boolean']`
    - `abc_velocity_class`: `['sometimes', 'nullable', 'string', 'in:A,B,C']`
    - `max_handling_units`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($capacity->describe(WarehouseBin::query()->with('rack.aisle.zone')->whereKey($bin->id)->get())[0])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/book`

- **Route Name**: `inventory.book.show`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryBookController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\InventoryBookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:1900', 'max:2999']`
    - `as_of`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `format`: `['sometimes', 'string', 'in:json,csv']`
    - `require_closed`: `['sometimes', 'nullable']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($book)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `$request->wantsCsv(`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->wantsCsv())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/book/exports`

- **Route Name**: `inventory.book.exports.index`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryBookController@indexExports`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `year`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['sometimes', 'integer']`
  - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryBookExportResource`
  - `id`: `$export->id`
  - `year`: `$export->year`
  - `as_of`: `$export->as_of->toDateString()`
  - `company_id`: `$export->company_id`
  - `warehouse_id`: `$export->warehouse_id`
  - `status`: `$export->status`
  - `rows_count`: `$export->rows_count`
  - `totals`: `['quantity' => Decimal::quantity((string) $export->total_quantity), 'total_value' => Decimal::money((string) $export->total_value)]`
  - `reconciliation`: `['gl_inventory_balance' => Decimal::money((string) $export->gl_inventory_balance), 'difference' => Decimal::money((string) $export->difference)]`
  - `method_breakdown`: `$export->method_breakdown ?? []`
  - `checksum`: `$export->checksum`
  - `generated_by`: `$export->generated_by`
  - `generated_at`: `$export->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', InventoryBookExport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('year'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/book/exports`

- **Route Name**: `inventory.book.exports.store`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryBookController@storeExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\InventoryBookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'min:1900', 'max:2999']`
    - `as_of`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `warehouse_id`: `['sometimes', 'nullable', 'uuid']`
    - `format`: `['sometimes', 'string', 'in:json,csv']`
    - `require_closed`: `['sometimes', 'nullable']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryBookExportResource`
  - `id`: `$export->id`
  - `year`: `$export->year`
  - `as_of`: `$export->as_of->toDateString()`
  - `company_id`: `$export->company_id`
  - `warehouse_id`: `$export->warehouse_id`
  - `status`: `$export->status`
  - `rows_count`: `$export->rows_count`
  - `totals`: `['quantity' => Decimal::quantity((string) $export->total_quantity), 'total_value' => Decimal::money((string) $export->total_value)]`
  - `reconciliation`: `['gl_inventory_balance' => Decimal::money((string) $export->gl_inventory_balance), 'difference' => Decimal::money((string) $export->difference)]`
  - `method_breakdown`: `$export->method_breakdown ?? []`
  - `checksum`: `$export->checksum`
  - `generated_by`: `$export->generated_by`
  - `generated_at`: `$export->generated_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', InventoryBookExport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/book/exports/{id}/download`

- **Route Name**: `inventory.book.exports.download`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryBookController@downloadExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'download', $export`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/carrier-drivers`

- **Route Name**: `inventory.carrier-drivers.index`
- **Action**: `Modules\Inventory\Http\Controllers\CarrierIntegrationController@drivers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ShippingManager::definitions()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/carriers`

- **Route Name**: `inventory.carriers.index`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@carriers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\ShippingCarrierResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `driver`: `$this->driver`
  - `contract_number`: `$this->contract_number`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `is_active`: `(bool) $this->is_active`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => $value !== null && $value !== '' && $value !== []))`
  - `sender`: `is_array($credentials['sender'] ?? null) ? $credentials['sender'] : null`
  - `base_url`: `$credentials['base_url'] ?? null`
  - `service_code`: `$credentials['service_code'] ?? null`
  - `label_format`: `$credentials['label_format'] ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/carriers`

- **Route Name**: `inventory.carriers.store`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@storeCarrier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreShippingCarrierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return ['code' => ['required', 'string', 'max:50', Rule::unique('shipping_carriers', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())], 'name' => ['required', 'string', 'max:150'], 'driver' => ['required', 'string', Rule::in(ShippingManager::driverNames())], 'contract_number' => ['nullable', 'string', 'max:100'], 'tracking_url_template' => ['nullable', 'string', 'max:255'], 'is_active' => ['sometimes', 'boolean']] + $this->credentialRules((string) $this->input('driver'));`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\ShippingCarrierResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `driver`: `$this->driver`
  - `contract_number`: `$this->contract_number`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `is_active`: `(bool) $this->is_active`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => $value !== null && $value !== '' && $value !== []))`
  - `sender`: `is_array($credentials['sender'] ?? null) ? $credentials['sender'] : null`
  - `base_url`: `$credentials['base_url'] ?? null`
  - `service_code`: `$credentials['service_code'] ?? null`
  - `label_format`: `$credentials['label_format'] ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/carriers/{id}`

- **Route Name**: `inventory.carriers.update`
- **Action**: `Modules\Inventory\Http\Controllers\CarrierIntegrationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateShippingCarrierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$carrier = ShippingCarrier::query()->find($this->route('id'));
return ['name' => ['sometimes', 'required', 'string', 'max:150'], 'contract_number' => ['nullable', 'string', 'max:100'], 'tracking_url_template' => ['nullable', 'string', 'max:255'], 'is_active' => ['sometimes', 'boolean']] + $this->credentialRules((string) $carrier?->driver);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\ShippingCarrierResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `driver`: `$this->driver`
  - `contract_number`: `$this->contract_number`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `is_active`: `(bool) $this->is_active`
  - `configured_credentials`: `array_keys(array_filter($credentials, static fn(mixed $value): bool => $value !== null && $value !== '' && $value !== []))`
  - `sender`: `is_array($credentials['sender'] ?? null) ? $credentials['sender'] : null`
  - `base_url`: `$credentials['base_url'] ?? null`
  - `service_code`: `$credentials['service_code'] ?? null`
  - `label_format`: `$credentials['label_format'] ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('credentials', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/carriers/{id}/rates`

- **Route Name**: `inventory.carriers.rates`
- **Action**: `Modules\Inventory\Http\Controllers\CarrierIntegrationController@rates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\QuoteShipmentRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_packing_list_id`: `['nullable', 'uuid', $this->tenantExists('stock_packing_lists')]`
    - `packages_count`: `['nullable', 'integer', 'min:1', 'max:99']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `recipient`: `['required', 'array']`
    - `recipient.name`: `['required', 'string', 'max:150']`
    - `recipient.address`: `['required', 'string', 'max:255']`
    - `recipient.city`: `['required', 'string', 'max:100']`
    - `recipient.postal_code`: `['required', 'string', 'max:20']`
    - `recipient.country`: `['required', 'string', 'size:2']`
    - `recipient.phone`: `['nullable', 'string', 'max:50']`
    - `recipient.email`: `['nullable', 'email']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn(CarrierRate $rate): array => $rate->toArray(), $rates)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/carriers/{id}/test-connection`

- **Route Name**: `inventory.carriers.test-connection`
- **Action**: `Modules\Inventory\Http\Controllers\CarrierIntegrationController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['ok' => true, 'driver' => $carrier->driver])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/count-policy`

- **Route Name**: `inventory.count-policy.show`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@showPolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountPolicyResource`
  - `__raw__`: `['is_default' => !$this->exists] + $data + ['cadence_a' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_a), 'cadence_b' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_b), 'cadence_c' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_c)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/count-policy`

- **Route Name**: `inventory.count-policy.update`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@updatePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateCountPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `abc_a_share`: `['sometimes', 'numeric', 'gt:0', 'lt:100']`
    - `abc_b_share`: `['sometimes', 'numeric', 'gt:0', 'lte:100']`
    - `abc_period_days`: `['sometimes', 'integer', 'min:1', 'max:3660']`
    - `interval_days_a`: `['sometimes', 'integer', 'min:1', 'max:3660']`
    - `interval_days_b`: `['sometimes', 'integer', 'min:1', 'max:3660']`
    - `interval_days_c`: `['sometimes', 'integer', 'min:1', 'max:3660']`
    - `new_item_class`: `['sometimes', 'string', Rule::in(['A', 'B', 'C'])]`
    - `blind_by_default`: `['sometimes', 'boolean']`
    - `reveal_first_count_on_recount`: `['sometimes', 'boolean']`
    - `recount_threshold_percent`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000']`
    - `recount_threshold_value`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `max_recount_rounds`: `['sometimes', 'integer', 'min:0', 'max:10']`
    - `approval_mode`: `['sometimes', 'string', Rule::in([InventoryCountPolicy::MODE_WORKFLOW, InventoryCountPolicy::MODE_MULTI_LEVEL])]`
    - `auto_approve_within_tolerance`: `['sometimes', 'boolean']`
    - `level1_threshold_percent`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000']`
    - `level1_threshold_value`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `level2_threshold_percent`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100000']`
    - `level2_threshold_value`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `enforce_segregation_of_duties`: `['sometimes', 'boolean']`
    - `inventory_account_code`: `['sometimes', 'string', 'max:20']`
    - `gain_account_code`: `['sometimes', 'string', 'max:20']`
    - `loss_account_code`: `['sometimes', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountPolicyResource`
  - `__raw__`: `['is_default' => !$this->exists] + $data + ['cadence_a' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_a), 'cadence_b' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_b), 'cadence_c' => InventoryCountPolicy::cadenceLabel((int) $this->interval_days_c)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($policy->exists)`
  - Branch: `else (ramo negativo di `$policy->exists`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts`

- **Route Name**: `inventory.counts.index`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', InventoryCountSession::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts`

- **Route Name**: `inventory.counts.store`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `count_type`
  - `scheduled_date`
  - `bin_ids` (default: `[]`)
  - `warehouse_zone_id`
  - `notes`
  - `effective_at`
  - `freezes_stock`
  - `is_blind`
  - `assigned_to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CreateInventoryCountSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `count_type`: `['required', 'string', 'in:full_physical,cycle_count_abc,spot_check,zone_sweep']`
    - `scheduled_date`: `['required', 'date']`
    - `warehouse_zone_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `freezes_stock`: `['sometimes', 'boolean']`
    - `bin_ids`: `['sometimes', 'array', 'max:5000']`
    - `bin_ids.*`: `['uuid', $this->tenantExists('warehouse_bins')]`
    - `is_blind`: `['sometimes', 'boolean']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `effective_at`: `['nullable', 'date', 'before_or_equal:now']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', InventoryCountSession::class`
- **Eager Loading (`with`/`load`)**: `['warehouse', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts/assigned`

- **Route Name**: `inventory.counts.assigned`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@assigned`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `assigned_to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'zone']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts/{id}`

- **Route Name**: `inventory.counts.show`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/approvals/{level}/approve`

- **Route Name**: `inventory.counts.approvals.approve`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`, `level`
- **Query/Input Estratti**:
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CountDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$reasonRequired ? 'required' : 'sometimes', 'nullable', 'string', 'max:1000']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveLevel', [$session, $level]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/approvals/{level}/reject`

- **Route Name**: `inventory.counts.approvals.reject`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`, `level`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CountDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$reasonRequired ? 'required' : 'sometimes', 'nullable', 'string', 'max:1000']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveLevel', [$session, $level]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/assign`

- **Route Name**: `inventory.counts.assign`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `assigned_to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CountDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$reasonRequired ? 'required' : 'sometimes', 'nullable', 'string', 'max:1000']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'administer', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/cancel`

- **Route Name**: `inventory.counts.cancel`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts/{id}/events`

- **Route Name**: `inventory.counts.events`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => InventoryCountEvent::query()->where('inventory_count_session_id', $session->id)->orderBy('created_at')->get(['id', 'inventory_count_line_id', 'event', 'user_id', 'payload', 'created_at'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewVariance', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/freeze`

- **Route Name**: `inventory.counts.freeze`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@freeze`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CountDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$reasonRequired ? 'required' : 'sometimes', 'nullable', 'string', 'max:1000']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'administer', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/reconcile`

- **Route Name**: `inventory.counts.reconcile`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryAdjustmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `adjustment_number`: `$this->adjustment_number`
  - `reason`: `$this->reason`
  - `status`: `$this->status`
  - `net_valuation_change`: `(float) $this->net_valuation_change`
  - `is_locked`: `(bool) $this->is_locked`
  - `created_by`: `$this->created_by`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `gl_posted_at`: `$this->gl_posted_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reconcile', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/record-count`

- **Route Name**: `inventory.counts.record-count`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@recordCount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `session_line_id`
  - `counted_quantity`
  - `client_entry_id`
  - `notes`
  - `device_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\RecordCountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `session_line_id`: `['required', 'uuid', $this->tenantExists('inventory_count_lines')]`
    - `counted_quantity`: `['required', 'numeric', 'min:0']`
    - `client_entry_id`: `['sometimes', 'nullable', 'uuid']`
    - `device_id`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Count recorded successfully', 'recount_required' => (bool) $line->recount_required, 'recount_round' => (int) $line->recount_count])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recordCount', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/record-counts`

- **Route Name**: `inventory.counts.record-counts`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@recordBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `entries`
  - `device_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\RecordCountsBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `entries`: `['required', 'array', 'min:1', 'max:500']`
    - `entries.*.client_entry_id`: `['required', 'uuid']`
    - `entries.*.session_line_id`: `['required', 'uuid', $this->tenantExists('inventory_count_lines')]`
    - `entries.*.counted_quantity`: `['required', 'numeric', 'min:0']`
    - `entries.*.notes`: `['sometimes', 'nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $results])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recordCount', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (StockRuleViolation)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/recount`

- **Route Name**: `inventory.counts.recount`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCountController@recount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `line_ids`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['recount_lines' => $service->requestRecount($session, array_values((array) $request->input('line_ids')), (string) auth()->id())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recount', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts/{id}/sheet`

- **Route Name**: `inventory.counts.sheet`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@sheet`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `pending`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountLineResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`
- **Eager Loading (`with`/`load`)**: `['item', 'bin']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/counts/{id}/unfreeze`

- **Route Name**: `inventory.counts.unfreeze`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@unfreeze`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CountDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$reasonRequired ? 'required' : 'sometimes', 'nullable', 'string', 'max:1000']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `assigned_to`: `['sometimes', 'nullable', 'uuid', 'exists:users,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'administer', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/counts/{id}/variance`

- **Route Name**: `inventory.counts.variance`
- **Action**: `Modules\Inventory\Http\Controllers\CountWorkflowController@variance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountLineResource`
  - `__raw__`: `$data`
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountApprovalResource`
  - `id`: `$this->id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `level`: `(int) $this->level`
  - `required_role`: `$this->required_role`
  - `status`: `$this->status`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewVariance', $session`
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/cycle-count-plans`

- **Route Name**: `inventory.cycle-count-plans.index`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $plans->map(static fn(CycleCountPlan $plan): array => self::plan($plan))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/cycle-count-plans`

- **Route Name**: `inventory.cycle-count-plans.store`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CycleCountPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `warehouse_zone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `abc_class`: `['sometimes', 'nullable', 'string', 'in:A,B,C']`
    - `interval_days`: `[$presence, 'integer', 'min:1', 'max:3660']`
    - `freezes_stock`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `next_run_on`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(self::plan($plan->fresh() ?? $plan), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/cycle-count-plans/generate`

- **Route Name**: `inventory.cycle-count-plans.generate`
- **Action**: `Modules\Inventory\Http\Controllers\CountingSetupController@generatePlans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `freezes_stock`
  - `warehouse_zone_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\GenerateAbcPlansRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `warehouse_zone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `freezes_stock`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn(CycleCountPlan $plan): array => ['id' => (string) $plan->id, 'warehouse_id' => (string) $plan->warehouse_id, 'warehouse_zone_id' => $plan->warehouse_zone_id !== null ? (string) $plan->warehouse_zone_id : null, 'name' => (string) $plan->name, 'abc_class' => $plan->abc_class, 'interval_days' => (int) $plan->interval_days, 'cadence' => InventoryCountPolicy::cadenceLabel((int) $plan->interval_days), 'freezes_stock' => (bool) $plan->freezes_stock, 'is_active' => (bool) $plan->is_active, 'next_run_on' => $plan->next_run_on?->toDateString()], $generated)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/cycle-count-plans/run-due`

- **Route Name**: `inventory.cycle-count-plans.run-due`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@runDue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['opened' => $plans->runDue((string) auth()->id())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/cycle-count-plans/{id}`

- **Route Name**: `inventory.cycle-count-plans.update`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\CycleCountPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `warehouse_zone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `name`: `[$presence, 'string', 'max:150']`
    - `abc_class`: `['sometimes', 'nullable', 'string', 'in:A,B,C']`
    - `interval_days`: `[$presence, 'integer', 'min:1', 'max:3660']`
    - `freezes_stock`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `next_run_on`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::plan($plan->fresh() ?? $plan))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/cycle-count-plans/{id}`

- **Route Name**: `inventory.cycle-count-plans.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/inventory/cycle-count-plans/{id}/run`

- **Route Name**: `inventory.cycle-count-plans.run`
- **Action**: `Modules\Inventory\Http\Controllers\CycleCountController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCountSessionResource`
  - `id`: `$this->id`
  - `session_number`: `$this->session_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `count_type`: `$this->count_type`
  - `status`: `$this->status`
  - `scheduled_date`: `$this->scheduled_date?->toDateString()`
  - `effective_at`: `$this->effective_at?->toIso8601String()`
  - `snapshot_at`: `$this->snapshot_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_locked`: `(bool) $this->is_locked`
  - `is_blind`: `(bool) $this->is_blind`
  - `freezes_stock`: `(bool) $this->freezes_stock`
  - `freeze_scope`: `$this->freeze_scope`
  - `frozen_at`: `$this->frozen_at?->toIso8601String()`
  - `assigned_to`: `$this->assigned_to`
  - `cycle_count_plan_id`: `$this->cycle_count_plan_id`
  - `inventory_adjustment_id`: `$this->inventory_adjustment_id`
  - `approval_mode`: `$this->approval_mode`
  - `approval_level_required`: `$this->approval_level_required`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new InventoryCountLineResource($line, !$this->is_blind, $revealFirstCount))->resolve($request))->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\InventoryCountLineResource`**:
    - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['warehouse', 'zone', 'lines.item', 'lines.bin']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/in-transit`

- **Route Name**: `inventory.in-transit`
- **Action**: `Modules\Inventory\Http\Controllers\LocationTopologyController@inTransit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `destination_warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $topology->inTransit($destination)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/items`

- **Route Name**: `inventory.items.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `category_id`
  - `tracking_type`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockItemResource`
  - `id`: `$this->id`
  - `category_id`: `$this->category_id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `uom`: `$this->uom`
  - `description`: `$this->description`
  - `barcode_ean13`: `$this->barcode_ean13`
  - `barcode_custom`: `$this->barcode_custom`
  - `tracking_type`: `$this->tracking_type`
  - `standard_cost`: `(float) $this->standard_cost`
  - `moving_average_cost`: `(float) $this->current_moving_average_cost`
  - `weight_kg`: `(float) $this->weight_kg`
  - `product_id`: `$this->product_id`
  - `picking_strategy`: `$this->picking_strategy`
  - `shelf_life_days`: `$this->shelf_life_days`
  - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
  - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
  - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
  - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
  - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `units_per_carton`: `$this->units_per_carton`
  - `cartons_per_pallet`: `$this->cartons_per_pallet`
  - `carton_tare_kg`: `$this->carton_tare_kg`
  - `pallet_tare_kg`: `$this->pallet_tare_kg`
  - `is_active`: `(bool) $this->is_active`
  - `category`: `$this->whenLoaded('category')`
  - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
  - `lots`: `$this->whenLoaded('lots')`
  - `reorder_rules`: `$this->whenLoaded('reorderRules')`
  - `total_on_hand`: `$this->totalOnHand()`
  - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockQuantResource`**:
    - `id`: `$this->id`
    - `warehouse_bin_id`: `$this->warehouse_bin_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `lot_id`: `$this->lot_id`
    - `quantity`: `(float) $this->quantity_on_hand`
    - `reserved_quantity`: `(float) $this->quantity_reserved`
    - `available_quantity`: `$this->quantity_available`
    - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
    - `item`: `new StockItemResource($this->whenLoaded('item'))`
    - `lot`: `$this->whenLoaded('lot')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', StockItem::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('category_id'))`
  - Branch: `if ($request->filled('tracking_type'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/items`

- **Route Name**: `inventory.items.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `category_id`
  - `sku`
  - `name`
  - `uom` (default: `'PCE'`)
  - `description`
  - `barcode_ean13`
  - `barcode_custom`
  - `tracking_type` (default: `'none'`)
  - `standard_cost` (default: `0.0`)
  - `moving_average_cost` (default: `0.0`)
  - `weight_kg`
  - `is_active` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreStockItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category_id`: `['required', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `sku`: `['required', 'string', 'max:100']`
    - `name`: `['required', 'string', 'max:255']`
    - `uom`: `['required', 'string', 'max:20']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `barcode_ean13`: `['nullable', 'string', 'max:13']`
    - `barcode_custom`: `['nullable', 'string', 'max:100']`
    - `tracking_type`: `['required', 'string', 'in:none,lot,serial']`
    - `standard_cost`: `['nullable', 'numeric', 'min:0']`
    - `moving_average_cost`: `['nullable', 'numeric', 'min:0']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `picking_strategy`: `['nullable', Rule::enum(PickingStrategy::class)]`
    - `shelf_life_days`: `['nullable', 'integer', 'min:1']`
    - `min_remaining_shelf_life_days`: `['nullable', 'integer', 'min:0']`
    - `shelf_life_tracking_mode`: `['nullable', Rule::enum(ShelfLifeTrackingMode::class)]`
    - `default_min_residual_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `alert_lead_days`: `['nullable', 'integer', 'min:0']`
    - `expiry_basis`: `['nullable', Rule::enum(ExpiryBasis::class)]`
    - `net_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `volume_m3`: `['nullable', 'numeric', 'min:0']`
    - `units_per_carton`: `['nullable', 'integer', 'min:1']`
    - `cartons_per_pallet`: `['nullable', 'integer', 'min:1']`
    - `carton_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `pallet_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockItemResource`
  - `id`: `$this->id`
  - `category_id`: `$this->category_id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `uom`: `$this->uom`
  - `description`: `$this->description`
  - `barcode_ean13`: `$this->barcode_ean13`
  - `barcode_custom`: `$this->barcode_custom`
  - `tracking_type`: `$this->tracking_type`
  - `standard_cost`: `(float) $this->standard_cost`
  - `moving_average_cost`: `(float) $this->current_moving_average_cost`
  - `weight_kg`: `(float) $this->weight_kg`
  - `product_id`: `$this->product_id`
  - `picking_strategy`: `$this->picking_strategy`
  - `shelf_life_days`: `$this->shelf_life_days`
  - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
  - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
  - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
  - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
  - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `units_per_carton`: `$this->units_per_carton`
  - `cartons_per_pallet`: `$this->cartons_per_pallet`
  - `carton_tare_kg`: `$this->carton_tare_kg`
  - `pallet_tare_kg`: `$this->pallet_tare_kg`
  - `is_active`: `(bool) $this->is_active`
  - `category`: `$this->whenLoaded('category')`
  - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
  - `lots`: `$this->whenLoaded('lots')`
  - `reorder_rules`: `$this->whenLoaded('reorderRules')`
  - `total_on_hand`: `$this->totalOnHand()`
  - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockQuantResource`**:
    - `id`: `$this->id`
    - `warehouse_bin_id`: `$this->warehouse_bin_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `lot_id`: `$this->lot_id`
    - `quantity`: `(float) $this->quantity_on_hand`
    - `reserved_quantity`: `(float) $this->quantity_reserved`
    - `available_quantity`: `$this->quantity_available`
    - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
    - `item`: `new StockItemResource($this->whenLoaded('item'))`
    - `lot`: `$this->whenLoaded('lot')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', StockItem::class`
- **Eager Loading (`with`/`load`)**: `'category'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/items/{item}`

- **Route Name**: `inventory.items.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockItemController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `item`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockItemResource`
  - `id`: `$this->id`
  - `category_id`: `$this->category_id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `uom`: `$this->uom`
  - `description`: `$this->description`
  - `barcode_ean13`: `$this->barcode_ean13`
  - `barcode_custom`: `$this->barcode_custom`
  - `tracking_type`: `$this->tracking_type`
  - `standard_cost`: `(float) $this->standard_cost`
  - `moving_average_cost`: `(float) $this->current_moving_average_cost`
  - `weight_kg`: `(float) $this->weight_kg`
  - `product_id`: `$this->product_id`
  - `picking_strategy`: `$this->picking_strategy`
  - `shelf_life_days`: `$this->shelf_life_days`
  - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
  - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
  - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
  - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
  - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `units_per_carton`: `$this->units_per_carton`
  - `cartons_per_pallet`: `$this->cartons_per_pallet`
  - `carton_tare_kg`: `$this->carton_tare_kg`
  - `pallet_tare_kg`: `$this->pallet_tare_kg`
  - `is_active`: `(bool) $this->is_active`
  - `category`: `$this->whenLoaded('category')`
  - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
  - `lots`: `$this->whenLoaded('lots')`
  - `reorder_rules`: `$this->whenLoaded('reorderRules')`
  - `total_on_hand`: `$this->totalOnHand()`
  - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockQuantResource`**:
    - `id`: `$this->id`
    - `warehouse_bin_id`: `$this->warehouse_bin_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `lot_id`: `$this->lot_id`
    - `quantity`: `(float) $this->quantity_on_hand`
    - `reserved_quantity`: `(float) $this->quantity_reserved`
    - `available_quantity`: `$this->quantity_available`
    - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
    - `item`: `new StockItemResource($this->whenLoaded('item'))`
    - `lot`: `$this->whenLoaded('lot')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $item`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/inventory/items/{item}`

- **Route Name**: `inventory.items.update`
- **Action**: `Modules\Inventory\Http\Controllers\StockItemController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `item`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateStockItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category_id`: `['sometimes', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `sku`: `['sometimes', 'string', 'max:100']`
    - `name`: `['sometimes', 'string', 'max:255']`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `barcode_ean13`: `['nullable', 'string', 'max:13']`
    - `barcode_custom`: `['nullable', 'string', 'max:100']`
    - `tracking_type`: `['sometimes', 'string', 'in:none,lot,serial']`
    - `standard_cost`: `['sometimes', 'numeric', 'min:0']`
    - `moving_average_cost`: `['sometimes', 'numeric', 'min:0']`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `picking_strategy`: `['nullable', Rule::enum(PickingStrategy::class)]`
    - `shelf_life_days`: `['nullable', 'integer', 'min:1']`
    - `min_remaining_shelf_life_days`: `['nullable', 'integer', 'min:0']`
    - `shelf_life_tracking_mode`: `['nullable', Rule::enum(ShelfLifeTrackingMode::class)]`
    - `default_min_residual_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `alert_lead_days`: `['nullable', 'integer', 'min:0']`
    - `expiry_basis`: `['nullable', Rule::enum(ExpiryBasis::class)]`
    - `net_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `volume_m3`: `['nullable', 'numeric', 'min:0']`
    - `units_per_carton`: `['nullable', 'integer', 'min:1']`
    - `cartons_per_pallet`: `['nullable', 'integer', 'min:1']`
    - `carton_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `pallet_tare_kg`: `['nullable', 'numeric', 'min:0']`
    - `weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockItemResource`
  - `id`: `$this->id`
  - `category_id`: `$this->category_id`
  - `sku`: `$this->sku`
  - `name`: `$this->name`
  - `uom`: `$this->uom`
  - `description`: `$this->description`
  - `barcode_ean13`: `$this->barcode_ean13`
  - `barcode_custom`: `$this->barcode_custom`
  - `tracking_type`: `$this->tracking_type`
  - `standard_cost`: `(float) $this->standard_cost`
  - `moving_average_cost`: `(float) $this->current_moving_average_cost`
  - `weight_kg`: `(float) $this->weight_kg`
  - `product_id`: `$this->product_id`
  - `picking_strategy`: `$this->picking_strategy`
  - `shelf_life_days`: `$this->shelf_life_days`
  - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
  - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
  - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
  - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
  - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
  - `net_weight_kg`: `$this->net_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `units_per_carton`: `$this->units_per_carton`
  - `cartons_per_pallet`: `$this->cartons_per_pallet`
  - `carton_tare_kg`: `$this->carton_tare_kg`
  - `pallet_tare_kg`: `$this->pallet_tare_kg`
  - `is_active`: `(bool) $this->is_active`
  - `category`: `$this->whenLoaded('category')`
  - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
  - `lots`: `$this->whenLoaded('lots')`
  - `reorder_rules`: `$this->whenLoaded('reorderRules')`
  - `total_on_hand`: `$this->totalOnHand()`
  - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockQuantResource`**:
    - `id`: `$this->id`
    - `warehouse_bin_id`: `$this->warehouse_bin_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `lot_id`: `$this->lot_id`
    - `quantity`: `(float) $this->quantity_on_hand`
    - `reserved_quantity`: `(float) $this->quantity_reserved`
    - `available_quantity`: `$this->quantity_available`
    - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
    - `item`: `new StockItemResource($this->whenLoaded('item'))`
    - `lot`: `$this->whenLoaded('lot')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $item`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/items/{item}`

- **Route Name**: `inventory.items.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\StockItemController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `item`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $item`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/kpis`

- **Route Name**: `inventory.kpis`
- **Action**: `Modules\Inventory\Http\Controllers\StockValuationController@kpis`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `warehouse_id`
  - `dead_stock_days`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($kpis->kpis(CarbonImmutable::parse((string) $request->input('from'), $clock->timezone()), CarbonImmutable::parse((string) $request->input('to'), $clock->timezone()), $request->input('warehouse_id'), (int) $request->input('dead_stock_days')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/labels/barcode`

- **Route Name**: `inventory.labels.barcode`
- **Action**: `Modules\Inventory\Http\Controllers\StockLabelController@barcode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `target`: `['required', 'string', 'in:item,lot,serial,bin,package']`
  - `id`: `['required', 'uuid']`
  - `symbology`: `['required', 'string', Rule::in([BarcodeType::Ean13->value, BarcodeType::Code39->value])]`
  - `format`: `['nullable', 'string', 'in:svg,png']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($labels->render($validated['target'], $validated['id'], BarcodeType::from($validated['symbology']), $validated['format'] ?? 'svg'))`
- **Inline Response**: `response()->json(['message' => $e->getMessage()], 422)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (BarcodeGenerationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/labels/locations`

- **Route Name**: `inventory.labels.locations`
- **Action**: `Modules\Inventory\Http\Controllers\LocationTopologyController@labels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bin_ids`
  - `size` (default: `'100x50'`)
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\LocationLabelsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bin_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `bin_ids.*`: `['uuid', $this->tenantExists('warehouse_bins')]`
    - `format`: `['required', Rule::in(['pdf', 'zpl'])]`
    - `size`: `['sometimes', Rule::in(['100x50', '50x25'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->input('format') === 'zpl')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/landed-costs`

- **Route Name**: `inventory.landed-costs.index`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `receipt_id`
  - `from`
  - `to`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['sometimes', 'string', 'in:' . implode(',', LandedCostStatus::values())]`
  - `receipt_id`: `['sometimes', 'uuid']`
  - `from`: `['sometimes', 'date']`
  - `to`: `['sometimes', 'date']`
  - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\LandedCostDocumentResource`
  - `id`: `$document->id`
  - `number`: `$document->number`
  - `status`: `$document->status`
  - `cost_type`: `$document->cost_type`
  - `allocation_key`: `$document->allocation_key`
  - `currency`: `$document->currency`
  - `exchange_rate`: `Decimal::round((string) $document->exchange_rate, 8)`
  - `total_amount`: `Decimal::money((string) $document->total_amount)`
  - `document_date`: `$document->document_date->toDateString()`
  - `supplier_invoice_id`: `$document->supplier_invoice_id`
  - `notes`: `$document->notes`
  - `receipts`: `array_map(static fn(string $receiptId): array => ['receipt_id' => $receiptId, 'receipt_number' => $receiptNumbers[$receiptId] ?? null], $document->receiptIds())`
  - `allocations`: `$allocations`
  - `journal_entry_id`: `$document->journal_entry_id`
  - `applied_at`: `$document->applied_at?->toIso8601String()`
  - `reversal_of_id`: `$document->reversal_of_id`
  - `reversed_at`: `$document->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$document->reversal_reason`
  - `revaluation`: `$revaluation !== null ? ['id' => $revaluation->id, 'total_inventory_delta' => Decimal::money((string) $revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $revaluation->total_cogs_delta), 'total_variance_delta' => Decimal::money((string) $revaluation->total_variance_delta), 'journal_entry_id' => $revaluation->journal_entry_id] : null`
  - `created_by`: `$document->created_by`
  - `created_at`: `$document->created_at?->toIso8601String()`
  - `updated_at`: `$document->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LandedCostDocument::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('receipt_id'))`
  - Branch: `if ($request->filled('from'))`
  - Branch: `if ($request->filled('to'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/landed-costs`

- **Route Name**: `inventory.landed-costs.store`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreLandedCostDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_date`: `['required', 'date']`
    - `cost_type`: `['required', 'string', Rule::in(LandedCostType::values())]`
    - `allocation_key`: `['required', 'string', Rule::in(LandedCostAllocationKey::values())]`
    - `currency`: `['required', 'string', 'size:3']`
    - `exchange_rate`: `['sometimes', 'numeric', 'gt:0']`
    - `total_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99', 'decimal:0,2']`
    - `supplier_invoice_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `receipt_ids`: `['required_without:purchase_order_ids', 'array', 'min:1']`
    - `purchase_order_ids`: `['required_without:receipt_ids', 'array', 'min:1']`
    - `purchase_order_ids.*`: `['required', 'uuid', 'distinct', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `receipt_ids.*`: `['required', 'uuid', 'distinct', Rule::exists('purchase_receipts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\LandedCostDocumentResource`
  - `id`: `$document->id`
  - `number`: `$document->number`
  - `status`: `$document->status`
  - `cost_type`: `$document->cost_type`
  - `allocation_key`: `$document->allocation_key`
  - `currency`: `$document->currency`
  - `exchange_rate`: `Decimal::round((string) $document->exchange_rate, 8)`
  - `total_amount`: `Decimal::money((string) $document->total_amount)`
  - `document_date`: `$document->document_date->toDateString()`
  - `supplier_invoice_id`: `$document->supplier_invoice_id`
  - `notes`: `$document->notes`
  - `receipts`: `array_map(static fn(string $receiptId): array => ['receipt_id' => $receiptId, 'receipt_number' => $receiptNumbers[$receiptId] ?? null], $document->receiptIds())`
  - `allocations`: `$allocations`
  - `journal_entry_id`: `$document->journal_entry_id`
  - `applied_at`: `$document->applied_at?->toIso8601String()`
  - `reversal_of_id`: `$document->reversal_of_id`
  - `reversed_at`: `$document->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$document->reversal_reason`
  - `revaluation`: `$revaluation !== null ? ['id' => $revaluation->id, 'total_inventory_delta' => Decimal::money((string) $revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $revaluation->total_cogs_delta), 'total_variance_delta' => Decimal::money((string) $revaluation->total_variance_delta), 'journal_entry_id' => $revaluation->journal_entry_id] : null`
  - `created_by`: `$document->created_by`
  - `created_at`: `$document->created_at?->toIso8601String()`
  - `updated_at`: `$document->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LandedCostDocument::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/landed-costs/preview`

- **Route Name**: `inventory.landed-costs.preview`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreLandedCostDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_date`: `['required', 'date']`
    - `cost_type`: `['required', 'string', Rule::in(LandedCostType::values())]`
    - `allocation_key`: `['required', 'string', Rule::in(LandedCostAllocationKey::values())]`
    - `currency`: `['required', 'string', 'size:3']`
    - `exchange_rate`: `['sometimes', 'numeric', 'gt:0']`
    - `total_amount`: `['required', 'numeric', 'gt:0', 'max:999999999999.99', 'decimal:0,2']`
    - `supplier_invoice_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `receipt_ids`: `['required_without:purchase_order_ids', 'array', 'min:1']`
    - `purchase_order_ids`: `['required_without:receipt_ids', 'array', 'min:1']`
    - `purchase_order_ids.*`: `['required', 'uuid', 'distinct', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `receipt_ids.*`: `['required', 'uuid', 'distinct', Rule::exists('purchase_receipts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['allocations' => array_map(static fn(LandedCostAllocationLine $line): array => LandedCostDocumentResource::allocationFromLine($line), $preview['allocations']), 'totals' => $preview['totals']])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LandedCostDocument::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/landed-costs/{id}`

- **Route Name**: `inventory.landed-costs.show`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\LandedCostDocumentResource`
  - `id`: `$document->id`
  - `number`: `$document->number`
  - `status`: `$document->status`
  - `cost_type`: `$document->cost_type`
  - `allocation_key`: `$document->allocation_key`
  - `currency`: `$document->currency`
  - `exchange_rate`: `Decimal::round((string) $document->exchange_rate, 8)`
  - `total_amount`: `Decimal::money((string) $document->total_amount)`
  - `document_date`: `$document->document_date->toDateString()`
  - `supplier_invoice_id`: `$document->supplier_invoice_id`
  - `notes`: `$document->notes`
  - `receipts`: `array_map(static fn(string $receiptId): array => ['receipt_id' => $receiptId, 'receipt_number' => $receiptNumbers[$receiptId] ?? null], $document->receiptIds())`
  - `allocations`: `$allocations`
  - `journal_entry_id`: `$document->journal_entry_id`
  - `applied_at`: `$document->applied_at?->toIso8601String()`
  - `reversal_of_id`: `$document->reversal_of_id`
  - `reversed_at`: `$document->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$document->reversal_reason`
  - `revaluation`: `$revaluation !== null ? ['id' => $revaluation->id, 'total_inventory_delta' => Decimal::money((string) $revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $revaluation->total_cogs_delta), 'total_variance_delta' => Decimal::money((string) $revaluation->total_variance_delta), 'journal_entry_id' => $revaluation->journal_entry_id] : null`
  - `created_by`: `$document->created_by`
  - `created_at`: `$document->created_at?->toIso8601String()`
  - `updated_at`: `$document->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $document`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document->isDraft())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/landed-costs/{id}/apply`

- **Route Name**: `inventory.landed-costs.apply`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\LandedCostDocumentResource`
  - `id`: `$document->id`
  - `number`: `$document->number`
  - `status`: `$document->status`
  - `cost_type`: `$document->cost_type`
  - `allocation_key`: `$document->allocation_key`
  - `currency`: `$document->currency`
  - `exchange_rate`: `Decimal::round((string) $document->exchange_rate, 8)`
  - `total_amount`: `Decimal::money((string) $document->total_amount)`
  - `document_date`: `$document->document_date->toDateString()`
  - `supplier_invoice_id`: `$document->supplier_invoice_id`
  - `notes`: `$document->notes`
  - `receipts`: `array_map(static fn(string $receiptId): array => ['receipt_id' => $receiptId, 'receipt_number' => $receiptNumbers[$receiptId] ?? null], $document->receiptIds())`
  - `allocations`: `$allocations`
  - `journal_entry_id`: `$document->journal_entry_id`
  - `applied_at`: `$document->applied_at?->toIso8601String()`
  - `reversal_of_id`: `$document->reversal_of_id`
  - `reversed_at`: `$document->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$document->reversal_reason`
  - `revaluation`: `$revaluation !== null ? ['id' => $revaluation->id, 'total_inventory_delta' => Decimal::money((string) $revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $revaluation->total_cogs_delta), 'total_variance_delta' => Decimal::money((string) $revaluation->total_variance_delta), 'journal_entry_id' => $revaluation->journal_entry_id] : null`
  - `created_by`: `$document->created_by`
  - `created_at`: `$document->created_at?->toIso8601String()`
  - `updated_at`: `$document->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'apply', $document`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/landed-costs/{id}/reverse`

- **Route Name**: `inventory.landed-costs.reverse`
- **Action**: `Modules\Inventory\Http\Controllers\LandedCostDocumentController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReverseLandedCostDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\LandedCostDocumentResource`
  - `id`: `$document->id`
  - `number`: `$document->number`
  - `status`: `$document->status`
  - `cost_type`: `$document->cost_type`
  - `allocation_key`: `$document->allocation_key`
  - `currency`: `$document->currency`
  - `exchange_rate`: `Decimal::round((string) $document->exchange_rate, 8)`
  - `total_amount`: `Decimal::money((string) $document->total_amount)`
  - `document_date`: `$document->document_date->toDateString()`
  - `supplier_invoice_id`: `$document->supplier_invoice_id`
  - `notes`: `$document->notes`
  - `receipts`: `array_map(static fn(string $receiptId): array => ['receipt_id' => $receiptId, 'receipt_number' => $receiptNumbers[$receiptId] ?? null], $document->receiptIds())`
  - `allocations`: `$allocations`
  - `journal_entry_id`: `$document->journal_entry_id`
  - `applied_at`: `$document->applied_at?->toIso8601String()`
  - `reversal_of_id`: `$document->reversal_of_id`
  - `reversed_at`: `$document->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$document->reversal_reason`
  - `revaluation`: `$revaluation !== null ? ['id' => $revaluation->id, 'total_inventory_delta' => Decimal::money((string) $revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $revaluation->total_cogs_delta), 'total_variance_delta' => Decimal::money((string) $revaluation->total_variance_delta), 'journal_entry_id' => $revaluation->journal_entry_id] : null`
  - `created_by`: `$document->created_by`
  - `created_at`: `$document->created_at?->toIso8601String()`
  - `updated_at`: `$document->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reverse', $document`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots`

- **Route Name**: `inventory.lots.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `stock_item_id`
  - `supplier_id`
  - `lot_level`
  - `is_quarantined`
  - `compliance_status`
  - `expiring_within_days`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('supplier_id'))`
  - Branch: `if ($request->filled('lot_level'))`
  - Branch: `if ($request->has('is_quarantined'))`
  - Branch: `if ($request->filled('compliance_status'))`
  - Branch: `if ($status === 'expired')`
  - Branch: `else (ramo negativo di `$status === 'expired'`)`
  - Branch: `if ($request->filled('expiring_within_days'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots`

- **Route Name**: `inventory.lots.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreStockLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `[$presence, 'uuid', $this->tenantExists('stock_items')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `lot_number`: `[$presence, 'string', 'max:100']`
    - `lot_level`: `['nullable', Rule::enum(LotLevel::class)]`
    - `supplier_lot_number`: `['nullable', 'string', 'max:100']`
    - `supplier_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `manufacturing_date`: `['nullable', 'date']`
    - `production_date`: `['nullable', 'date']`
    - `expiration_date`: `['nullable', 'date']`
    - `best_before_date`: `['nullable', 'date']`
    - `removal_alert_date`: `['nullable', 'date']`
    - `serial_or_sscc`: `['nullable', 'string', 'max:100']`
    - `received_at`: `['nullable', 'date']`
    - `is_quarantined`: `['nullable', 'boolean']`
    - `compliance_status`: `['nullable', Rule::enum(LotComplianceStatus::class)]`
    - `block_reason`: `['nullable', 'string', 'max:1000']`
    - `certification_scheme`: `['nullable', 'string', 'max:100']`
    - `certification_reference`: `['nullable', 'string', 'max:150']`
    - `certification_date`: `['nullable', 'date']`
    - `coa_reference`: `['nullable', 'string', 'max:150']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (empty($attributes['expiration_date']) && $item->shelf_life_days !== null)`
  - Branch: `if (empty($attributes['removal_alert_date']) && $item->alert_lead_days !== null)`
  - Branch: `if ($governing !== '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/stock`

- **Route Name**: `inventory.lots.stock`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@stock`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`
  - `warehouse_id`
  - `certification_reference`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rows])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lot', 'bin.rack.aisle.zone']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('certification_reference'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}`

- **Route Name**: `inventory.lots.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/inventory/lots/{id}`

- **Route Name**: `inventory.lots.update`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreStockLotRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `[$presence, 'uuid', $this->tenantExists('stock_items')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `lot_number`: `[$presence, 'string', 'max:100']`
    - `lot_level`: `['nullable', Rule::enum(LotLevel::class)]`
    - `supplier_lot_number`: `['nullable', 'string', 'max:100']`
    - `supplier_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `manufacturing_date`: `['nullable', 'date']`
    - `production_date`: `['nullable', 'date']`
    - `expiration_date`: `['nullable', 'date']`
    - `best_before_date`: `['nullable', 'date']`
    - `removal_alert_date`: `['nullable', 'date']`
    - `serial_or_sscc`: `['nullable', 'string', 'max:100']`
    - `received_at`: `['nullable', 'date']`
    - `is_quarantined`: `['nullable', 'boolean']`
    - `compliance_status`: `['nullable', Rule::enum(LotComplianceStatus::class)]`
    - `block_reason`: `['nullable', 'string', 'max:1000']`
    - `certification_scheme`: `['nullable', 'string', 'max:100']`
    - `certification_reference`: `['nullable', 'string', 'max:150']`
    - `certification_date`: `['nullable', 'date']`
    - `coa_reference`: `['nullable', 'string', 'max:150']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/block`

- **Route Name**: `inventory.lots.block`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@block`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`
  - `compliance_status` (default: `'blocked'`)
  - `cascade_downstream` (default: `false`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PrecautionaryBlockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`
    - `compliance_status`: `['nullable', 'string', Rule::in([LotComplianceStatus::Quarantine->value, LotComplianceStatus::Blocked->value])]`
    - `cascade_downstream`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/coa`

- **Route Name**: `inventory.lots.coa.upload`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@uploadCoa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `coa_reference` (default: `$lot->coa_reference`)
  - `certification_scheme` (default: `$lot->certification_scheme`)
  - `certification_date` (default: `$lot->certification_date`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UploadLotCoaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:pdf,png,jpg,jpeg']`
    - `coa_reference`: `['nullable', 'string', 'max:150']`
    - `certification_scheme`: `['nullable', 'string', 'max:100']`
    - `certification_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}/coa`

- **Route Name**: `inventory.lots.coa.download`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@downloadCoa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Certificate of Analysis not found for this lot.'], 404)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$lot->coa_document_path || !Storage::disk($disk)->exists($lot->coa_document_path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/components`

- **Route Name**: `inventory.lots.components.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@addComponent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `component_lot_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\AddLotComponentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `component_lot_id`: `['required', 'uuid', $this->tenantExists('stock_lots')]`
    - `quantity_consumed`: `['nullable', 'numeric', 'gt:0']`
    - `production_order_id`: `['nullable', 'uuid', $this->tenantExists('mfg_production_orders')]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['id' => $link->id, 'lot_id' => $link->lot_id, 'component_lot_id' => $link->component_lot_id], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}/graph`

- **Route Name**: `inventory.lots.graph`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@graph`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `direction` (default: `'both'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($traceability->bidirectionalGraph($lot, $direction))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/quarantine`

- **Route Name**: `inventory.lots.quarantine`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@quarantine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`
  - `compliance_status` (default: `'quarantine'`)
  - `cascade_downstream` (default: `false`)
  - `move_stock`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK))`
  - Branch: `if ($request->boolean('move_stock'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}/recall`

- **Route Name**: `inventory.lots.recall-report`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@recallReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json($recall->report(StockLot::query()->findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/recall`

- **Route Name**: `inventory.lots.recall`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@recall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `quarantine` (default: `true`)
  - `reason`
  - `compliance_status` (default: `'quarantine'`)
  - `cascade_downstream` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json($recall->report(lot: StockLot::query()->findOrFail($id), quarantine: $request->boolean('quarantine', true), reason: $request->input('reason'), targetStatus: (string) $request->input('compliance_status', 'quarantine'), cascadeDownstream: $request->boolean('cascade_downstream', true), actorId: $user?->id ? (string) $user->id : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}/recall/export`

- **Route Name**: `inventory.lots.recall.export`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@exportRecall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'csv'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL))`
  - Branch: `if ($format === 'pdf')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/lots/{id}/release`

- **Route Name**: `inventory.lots.release`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`
  - `cascade_downstream` (default: `false`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockLotResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_number`: `$this->lot_number`
  - `lot_level`: `$this->lot_level`
  - `supplier_lot_number`: `$this->supplier_lot_number`
  - `supplier_id`: `$this->supplier_id`
  - `manufacturing_date`: `$this->manufacturing_date?->toDateString()`
  - `production_date`: `($this->production_date ?? $this->manufacturing_date)?->toDateString()`
  - `expiration_date`: `$this->expiration_date?->toDateString()`
  - `best_before_date`: `$this->best_before_date?->toDateString()`
  - `removal_alert_date`: `$this->removal_alert_date?->toDateString()`
  - `serial_or_sscc`: `$this->serial_or_sscc`
  - `quarantined_at`: `$this->quarantined_at?->toIso8601String()`
  - `quarantine_reason`: `$this->quarantine_reason`
  - `quarantine_location_id`: `$this->quarantine_location_id`
  - `received_at`: `$this->received_at?->toDateString()`
  - `is_quarantined`: `(bool) $this->is_quarantined`
  - `compliance_status`: `$this->effectiveComplianceStatus()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `certification_scheme`: `$this->certification_scheme`
  - `certification_reference`: `$this->certification_reference`
  - `certification_date`: `$this->certification_date?->toDateString()`
  - `coa_reference`: `$this->coa_reference`
  - `coa_document_path`: `$this->coa_document_path`
  - `coa_original_name`: `$this->coa_original_name`
  - `coa_mime_type`: `$this->coa_mime_type`
  - `coa_size`: `$this->coa_size`
  - `has_coa`: `$this->coa_document_path !== null && $this->coa_document_path !== ''`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `supplier_name`: `$this->whenLoaded('supplier', fn(): ?string => $this->supplier->company_name ?: (trim($this->supplier->first_name . ' ' . $this->supplier->last_name) ?: null))`
  - `on_hand_quantity`: `$onHand`
  - `available_quantity`: `$available`
  - `quants`: `$this->whenLoaded('quants', fn() => $this->quants->map(static fn(StockQuant $q): array => ['id' => $q->id, 'warehouse_bin_id' => $q->warehouse_bin_id, 'bin_barcode' => $q->bin?->barcode, 'bin_code' => $q->bin->code ?? $q->bin?->barcode, 'warehouse_id' => $q->bin?->rack?->aisle?->zone?->warehouse_id, 'warehouse_name' => $q->bin?->rack?->aisle?->zone?->warehouse?->name, 'quantity_on_hand' => (string) $q->quantity_on_hand, 'quantity_reserved' => (string) $q->quantity_reserved, 'quantity_available' => bcsub((string) $q->quantity_on_hand, (string) $q->quantity_reserved, 4)])->values()->all())`
  - `serial_numbers`: `$this->whenLoaded('serialNumbers', fn() => $this->serialNumbers->map(static fn(StockSerialNumber $s): array => ['id' => $s->id, 'serial_number' => $s->serial_number, 'status' => $s->status, 'compliance_status' => $s->compliance_status ?: 'released', 'warranty_start_date' => $s->warranty_start_date?->toDateString(), 'warranty_end_date' => $s->warranty_end_date?->toDateString()])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'supplier', 'quants']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_BLOCK))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/lots/{id}/traceability`

- **Route Name**: `inventory.lots.traceability`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@traceability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `direction`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($request->query('direction') === 'forward' ? $traceability->forward($lot) : $traceability->backward($lot))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/movements`

- **Route Name**: `inventory.movements.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockMovementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `stock_item_id`
  - `warehouse_id`
  - `movement_type`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockMovementResource`
  - `id`: `$this->id`
  - `movement_number`: `$this->movement_number ?? substr((string) $this->id, 0, 8)`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$source`
  - `destination_bin_id`: `$destination`
  - `movement_type`: `$this->movement_type`
  - `quantity`: `$quantity`
  - `signed_quantity`: `$source !== null && $destination === null ? -abs($quantity) : abs($quantity)`
  - `unit_cost`: `(float) $this->unit_cost`
  - `total_valuation`: `(float) $this->total_valuation`
  - `stock_lot_id`: `$this->lot_id`
  - `stock_serial_number_id`: `$this->serial_number_id`
  - `reference_type`: `$this->origin_document_type`
  - `reference_id`: `$this->origin_document_id`
  - `created_by`: `$this->executed_by_user_id`
  - `notes`: `$this->notes`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `source_bin`: `new WarehouseBinResource($this->whenLoaded('sourceBin'))`
  - `destination_bin`: `new WarehouseBinResource($this->whenLoaded('destinationBin'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `id`: `$this->id`
    - `category_id`: `$this->category_id`
    - `sku`: `$this->sku`
    - `name`: `$this->name`
    - `uom`: `$this->uom`
    - `description`: `$this->description`
    - `barcode_ean13`: `$this->barcode_ean13`
    - `barcode_custom`: `$this->barcode_custom`
    - `tracking_type`: `$this->tracking_type`
    - `standard_cost`: `(float) $this->standard_cost`
    - `moving_average_cost`: `(float) $this->current_moving_average_cost`
    - `weight_kg`: `(float) $this->weight_kg`
    - `product_id`: `$this->product_id`
    - `picking_strategy`: `$this->picking_strategy`
    - `shelf_life_days`: `$this->shelf_life_days`
    - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
    - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
    - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
    - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
    - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `volume_m3`: `$this->volume_m3`
    - `units_per_carton`: `$this->units_per_carton`
    - `cartons_per_pallet`: `$this->cartons_per_pallet`
    - `carton_tare_kg`: `$this->carton_tare_kg`
    - `pallet_tare_kg`: `$this->pallet_tare_kg`
    - `is_active`: `(bool) $this->is_active`
    - `category`: `$this->whenLoaded('category')`
    - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
    - `lots`: `$this->whenLoaded('lots')`
    - `reorder_rules`: `$this->whenLoaded('reorderRules')`
    - `total_on_hand`: `$this->totalOnHand()`
    - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseBinResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `warehouse_rack_id`: `$this->warehouse_rack_id`
    - `code`: `$this->code`
    - `barcode`: `$this->barcode`
    - `bin_type`: `$this->bin_type`
    - `max_weight_kg`: `(float) $this->max_weight_kg`
    - `max_volume_cbm`: `(float) $this->max_volume_cbm`
    - `is_quarantine`: `(bool) $this->is_quarantine`
    - `is_active`: `(bool) $this->is_active`
    - `rack`: `$this->whenLoaded('rack')`
    - `quants`: `$this->whenLoaded('quants')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', StockMovement::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('movement_type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/movements/transfer`

- **Route Name**: `inventory.movements.transfer`
- **Action**: `Modules\Inventory\Http\Controllers\StockMovementController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `source_bin_id`
  - `destination_bin_id`
  - `stock_item_id`
  - `quantity`
  - `stock_lot_id`
  - `stock_serial_number_id`
  - `reference_type`
  - `reference_id`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TransferStockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `quantity`: `['required', 'numeric', 'min:0.0001']`
    - `movement_type`: `['sometimes', 'string', 'in:INTERNAL_TRANSFER']`
    - `source_bin_id`: `['required', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `destination_bin_id`: `['required', 'uuid', 'different:source_bin_id', $this->tenantExists('warehouse_bins')]`
    - `stock_lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `stock_serial_number_id`: `['nullable', 'uuid', $this->tenantExists('stock_serial_numbers')]`
    - `unit_cost`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `reference_type`: `['nullable', 'string', 'max:255']`
    - `reference_id`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockMovementResource`
  - `id`: `$this->id`
  - `movement_number`: `$this->movement_number ?? substr((string) $this->id, 0, 8)`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$source`
  - `destination_bin_id`: `$destination`
  - `movement_type`: `$this->movement_type`
  - `quantity`: `$quantity`
  - `signed_quantity`: `$source !== null && $destination === null ? -abs($quantity) : abs($quantity)`
  - `unit_cost`: `(float) $this->unit_cost`
  - `total_valuation`: `(float) $this->total_valuation`
  - `stock_lot_id`: `$this->lot_id`
  - `stock_serial_number_id`: `$this->serial_number_id`
  - `reference_type`: `$this->origin_document_type`
  - `reference_id`: `$this->origin_document_id`
  - `created_by`: `$this->executed_by_user_id`
  - `notes`: `$this->notes`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `source_bin`: `new WarehouseBinResource($this->whenLoaded('sourceBin'))`
  - `destination_bin`: `new WarehouseBinResource($this->whenLoaded('destinationBin'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `id`: `$this->id`
    - `category_id`: `$this->category_id`
    - `sku`: `$this->sku`
    - `name`: `$this->name`
    - `uom`: `$this->uom`
    - `description`: `$this->description`
    - `barcode_ean13`: `$this->barcode_ean13`
    - `barcode_custom`: `$this->barcode_custom`
    - `tracking_type`: `$this->tracking_type`
    - `standard_cost`: `(float) $this->standard_cost`
    - `moving_average_cost`: `(float) $this->current_moving_average_cost`
    - `weight_kg`: `(float) $this->weight_kg`
    - `product_id`: `$this->product_id`
    - `picking_strategy`: `$this->picking_strategy`
    - `shelf_life_days`: `$this->shelf_life_days`
    - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
    - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
    - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
    - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
    - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `volume_m3`: `$this->volume_m3`
    - `units_per_carton`: `$this->units_per_carton`
    - `cartons_per_pallet`: `$this->cartons_per_pallet`
    - `carton_tare_kg`: `$this->carton_tare_kg`
    - `pallet_tare_kg`: `$this->pallet_tare_kg`
    - `is_active`: `(bool) $this->is_active`
    - `category`: `$this->whenLoaded('category')`
    - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
    - `lots`: `$this->whenLoaded('lots')`
    - `reorder_rules`: `$this->whenLoaded('reorderRules')`
    - `total_on_hand`: `$this->totalOnHand()`
    - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseBinResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `warehouse_rack_id`: `$this->warehouse_rack_id`
    - `code`: `$this->code`
    - `barcode`: `$this->barcode`
    - `bin_type`: `$this->bin_type`
    - `max_weight_kg`: `(float) $this->max_weight_kg`
    - `max_volume_cbm`: `(float) $this->max_volume_cbm`
    - `is_quarantine`: `(bool) $this->is_quarantine`
    - `is_active`: `(bool) $this->is_active`
    - `rack`: `$this->whenLoaded('rack')`
    - `quants`: `$this->whenLoaded('quants')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', StockMovement::class`
- **Eager Loading (`with`/`load`)**: `['item', 'sourceBin', 'destinationBin']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (WarehouseBin::query()->whereIn('id', $binIds)->whereHas('rack.aisle.zone', static fn($zone) => $zone->where('warehouse_id', $warehouseId))->count() !== 2)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/packing-lists/{id}`

- **Route Name**: `inventory.packing-lists.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockPackingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->present(StockPackingList::with('packages.items')->findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/packing/calculate`

- **Route Name**: `inventory.packing.calculate`
- **Action**: `Modules\Inventory\Http\Controllers\StockPackingController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `items`: `['required', 'array', 'min:1']`
  - `items.*.stock_item_id`: `['required', 'uuid']`
  - `items.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($calculator->forLines($lines))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/period-closings`

- **Route Name**: `inventory.period-closings.index`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ListPeriodClosingsRequest`
  - `authorize()`: `return $this->user()?->can('viewAny', InventoryPeriodClosing::class) ?? false;`
  - **Regole**:
    - `period`: `['sometimes', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'in:' . implode(',', [InventoryPeriodClosing::CLOSED, InventoryPeriodClosing::REOPENED, ...SalesOrderAutoReservation::FINAL, SalesOrderAutoReservation::PENDING, SalesOrderAutoReservation::FAILED])]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryPeriodClosingResource`
  - `id`: `$closing->id`
  - `warehouse_id`: `$closing->warehouse_id`
  - `warehouse`: `$closing->relationLoaded('warehouse') && $closing->warehouse !== null ? ['id' => $closing->warehouse->id, 'code' => $closing->warehouse->code, 'name' => $closing->warehouse->name] : null`
  - `period`: `$closing->period`
  - `period_start`: `$closing->period_start->toDateString()`
  - `period_end`: `$closing->period_end->toDateString()`
  - `status`: `$closing->status`
  - `accounting_standard`: `$closing->accounting_standard`
  - `version`: `$closing->version`
  - `items_count`: `$closing->items_count`
  - `total_quantity`: `(string) $closing->total_quantity`
  - `total_valuation`: `(string) $closing->total_valuation`
  - `ledger`: `['inventory_balance' => $closing->gl_inventory_balance !== null ? (string) $closing->gl_inventory_balance : null, 'adjustment' => (string) $closing->gl_adjustment, 'journal_entry_id' => $closing->journal_entry_id]`
  - `closed_by`: `$closing->closed_by`
  - `closed_at`: `$closing->closed_at?->toIso8601String()`
  - `reopened_by`: `$closing->reopened_by`
  - `reopened_at`: `$closing->reopened_at?->toIso8601String()`
  - `reopen_reason`: `$closing->reopen_reason`
  - `lines`: `$closing->relationLoaded('lines') ? $closing->lines->map(static fn(InventoryPeriodClosingLine $line): array => ['stock_item_id' => $line->stock_item_id, 'sku' => $line->relationLoaded('item') ? $line->item?->sku : null, 'name' => $line->relationLoaded('item') ? $line->item?->name : null, 'valuation_method' => $line->valuation_method, 'quantity_on_hand' => (string) $line->quantity_on_hand, 'unit_cost' => (string) $line->unit_cost, 'total_valuation' => (string) $line->total_valuation])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/period-closings`

- **Route Name**: `inventory.period-closings.store`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `period`
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ClosePeriodRequest`
  - `authorize()`: `return $this->user()?->can('close', InventoryPeriodClosing::class) ?? false;`
  - **Regole**:
    - `period`: `['required', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryPeriodClosingResource`
  - `id`: `$closing->id`
  - `warehouse_id`: `$closing->warehouse_id`
  - `warehouse`: `$closing->relationLoaded('warehouse') && $closing->warehouse !== null ? ['id' => $closing->warehouse->id, 'code' => $closing->warehouse->code, 'name' => $closing->warehouse->name] : null`
  - `period`: `$closing->period`
  - `period_start`: `$closing->period_start->toDateString()`
  - `period_end`: `$closing->period_end->toDateString()`
  - `status`: `$closing->status`
  - `accounting_standard`: `$closing->accounting_standard`
  - `version`: `$closing->version`
  - `items_count`: `$closing->items_count`
  - `total_quantity`: `(string) $closing->total_quantity`
  - `total_valuation`: `(string) $closing->total_valuation`
  - `ledger`: `['inventory_balance' => $closing->gl_inventory_balance !== null ? (string) $closing->gl_inventory_balance : null, 'adjustment' => (string) $closing->gl_adjustment, 'journal_entry_id' => $closing->journal_entry_id]`
  - `closed_by`: `$closing->closed_by`
  - `closed_at`: `$closing->closed_at?->toIso8601String()`
  - `reopened_by`: `$closing->reopened_by`
  - `reopened_at`: `$closing->reopened_at?->toIso8601String()`
  - `reopen_reason`: `$closing->reopen_reason`
  - `lines`: `$closing->relationLoaded('lines') ? $closing->lines->map(static fn(InventoryPeriodClosingLine $line): array => ['stock_item_id' => $line->stock_item_id, 'sku' => $line->relationLoaded('item') ? $line->item?->sku : null, 'name' => $line->relationLoaded('item') ? $line->item?->name : null, 'valuation_method' => $line->valuation_method, 'quantity_on_hand' => (string) $line->quantity_on_hand, 'unit_cost' => (string) $line->unit_cost, 'total_valuation' => (string) $line->total_valuation])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/period-closings/{id}`

- **Route Name**: `inventory.period-closings.show`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryPeriodClosingResource`
  - `id`: `$closing->id`
  - `warehouse_id`: `$closing->warehouse_id`
  - `warehouse`: `$closing->relationLoaded('warehouse') && $closing->warehouse !== null ? ['id' => $closing->warehouse->id, 'code' => $closing->warehouse->code, 'name' => $closing->warehouse->name] : null`
  - `period`: `$closing->period`
  - `period_start`: `$closing->period_start->toDateString()`
  - `period_end`: `$closing->period_end->toDateString()`
  - `status`: `$closing->status`
  - `accounting_standard`: `$closing->accounting_standard`
  - `version`: `$closing->version`
  - `items_count`: `$closing->items_count`
  - `total_quantity`: `(string) $closing->total_quantity`
  - `total_valuation`: `(string) $closing->total_valuation`
  - `ledger`: `['inventory_balance' => $closing->gl_inventory_balance !== null ? (string) $closing->gl_inventory_balance : null, 'adjustment' => (string) $closing->gl_adjustment, 'journal_entry_id' => $closing->journal_entry_id]`
  - `closed_by`: `$closing->closed_by`
  - `closed_at`: `$closing->closed_at?->toIso8601String()`
  - `reopened_by`: `$closing->reopened_by`
  - `reopened_at`: `$closing->reopened_at?->toIso8601String()`
  - `reopen_reason`: `$closing->reopen_reason`
  - `lines`: `$closing->relationLoaded('lines') ? $closing->lines->map(static fn(InventoryPeriodClosingLine $line): array => ['stock_item_id' => $line->stock_item_id, 'sku' => $line->relationLoaded('item') ? $line->item?->sku : null, 'name' => $line->relationLoaded('item') ? $line->item?->name : null, 'valuation_method' => $line->valuation_method, 'quantity_on_hand' => (string) $line->quantity_on_hand, 'unit_cost' => (string) $line->unit_cost, 'total_valuation' => (string) $line->total_valuation])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $closing`
- **Eager Loading (`with`/`load`)**: `['warehouse', 'lines.item']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/period-closings/{id}/reopen`

- **Route Name**: `inventory.period-closings.reopen`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryPeriodClosingController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReopenPeriodRequest`
  - `authorize()`: `$closing = InventoryPeriodClosing::query()->find((string) $this->route('id'));
// An unknown id is a 404 of the controller, not a 403.
return $closing === null || ($this->user()?->can('reopen', $closing) ?? false);`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryPeriodClosingResource`
  - `id`: `$closing->id`
  - `warehouse_id`: `$closing->warehouse_id`
  - `warehouse`: `$closing->relationLoaded('warehouse') && $closing->warehouse !== null ? ['id' => $closing->warehouse->id, 'code' => $closing->warehouse->code, 'name' => $closing->warehouse->name] : null`
  - `period`: `$closing->period`
  - `period_start`: `$closing->period_start->toDateString()`
  - `period_end`: `$closing->period_end->toDateString()`
  - `status`: `$closing->status`
  - `accounting_standard`: `$closing->accounting_standard`
  - `version`: `$closing->version`
  - `items_count`: `$closing->items_count`
  - `total_quantity`: `(string) $closing->total_quantity`
  - `total_valuation`: `(string) $closing->total_valuation`
  - `ledger`: `['inventory_balance' => $closing->gl_inventory_balance !== null ? (string) $closing->gl_inventory_balance : null, 'adjustment' => (string) $closing->gl_adjustment, 'journal_entry_id' => $closing->journal_entry_id]`
  - `closed_by`: `$closing->closed_by`
  - `closed_at`: `$closing->closed_at?->toIso8601String()`
  - `reopened_by`: `$closing->reopened_by`
  - `reopened_at`: `$closing->reopened_at?->toIso8601String()`
  - `reopen_reason`: `$closing->reopen_reason`
  - `lines`: `$closing->relationLoaded('lines') ? $closing->lines->map(static fn(InventoryPeriodClosingLine $line): array => ['stock_item_id' => $line->stock_item_id, 'sku' => $line->relationLoaded('item') ? $line->item?->sku : null, 'name' => $line->relationLoaded('item') ? $line->item?->name : null, 'valuation_method' => $line->valuation_method, 'quantity_on_hand' => (string) $line->quantity_on_hand, 'unit_cost' => (string) $line->unit_cost, 'total_valuation' => (string) $line->total_valuation])->values()->all() : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'warehouse'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/pick-lists`

- **Route Name**: `inventory.pick-lists.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockPickListResource`
  - `id`: `$this->id`
  - `pick_list_number`: `$this->pick_list_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `assigned_picker_user_id`: `$this->assigned_picker_user_id`
  - `status`: `$this->status`
  - `origin_document_type`: `$this->origin_document_type`
  - `origin_document_id`: `$this->origin_document_id`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `shortages`: `$this->shortages`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `pick_wave_id`: `$this->pick_wave_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/pick-lists`

- **Route Name**: `inventory.pick-lists.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\GeneratePickListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `assigned_picker_user_id`: `['nullable', 'uuid']`
    - `origin_document_type`: `['nullable', 'string', 'max:255']`
    - `origin_document_id`: `['nullable', 'uuid']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `items.*.quantity`: `['required_without:items.*.reservation_id', 'nullable', 'numeric', 'min:0.0001']`
    - `items.*.lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `items.*.reservation_id`: `['nullable', 'uuid', $this->tenantExists('stock_reservations')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockPickListResource`
  - `id`: `$this->id`
  - `pick_list_number`: `$this->pick_list_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `assigned_picker_user_id`: `$this->assigned_picker_user_id`
  - `status`: `$this->status`
  - `origin_document_type`: `$this->origin_document_type`
  - `origin_document_id`: `$this->origin_document_id`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `shortages`: `$this->shortages`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `pick_wave_id`: `$this->pick_wave_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/pick-lists/{id}`

- **Route Name**: `inventory.pick-lists.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockPickListResource`
  - `id`: `$this->id`
  - `pick_list_number`: `$this->pick_list_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `assigned_picker_user_id`: `$this->assigned_picker_user_id`
  - `status`: `$this->status`
  - `origin_document_type`: `$this->origin_document_type`
  - `origin_document_id`: `$this->origin_document_id`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `shortages`: `$this->shortages`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `pick_wave_id`: `$this->pick_wave_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/pick-lists/{id}/cancel`

- **Route Name**: `inventory.pick-lists.cancel`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockPickListResource`
  - `id`: `$this->id`
  - `pick_list_number`: `$this->pick_list_number`
  - `warehouse_id`: `$this->warehouse_id`
  - `assigned_picker_user_id`: `$this->assigned_picker_user_id`
  - `status`: `$this->status`
  - `origin_document_type`: `$this->origin_document_type`
  - `origin_document_id`: `$this->origin_document_id`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `shortages`: `$this->shortages`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `pick_wave_id`: `$this->pick_wave_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/pick-lists/{id}/lines/{lineId}/confirm`

- **Route Name**: `inventory.pick-lists.lines.confirm`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@confirmLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`
- **Query/Input Estratti**:
  - `quantity`
  - `destination_bin_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ConfirmPickLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'min:0']`
    - `destination_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($picked->fresh())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/pick-lists/{id}/next-stop`

- **Route Name**: `inventory.pick-lists.next-stop`
- **Action**: `Modules\Inventory\Http\Controllers\StockPickListController@nextStop`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['remaining_stops' => $pending->count(), 'line' => $line === null ? null : ['id' => $line->id, 'sequence_number' => $line->sequence_number, 'bin_code' => $line->bin?->code, 'bin_barcode' => $line->bin?->barcode, 'stock_item_id' => $line->stock_item_id, 'sku' => $line->item?->sku, 'item_name' => $line->item?->name, 'lot_number' => $line->lot?->lot_number, 'expiration_date' => $line->lot?->expiration_date?->toDateString(), 'quantity_to_pick' => (string) $line->quantity_to_pick]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['bin', 'item', 'lot']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/pick-lists/{id}/packing-list`

- **Route Name**: `inventory.pick-lists.packing-list`
- **Action**: `Modules\Inventory\Http\Controllers\StockPackingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `delivery_note_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PackPickListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_id`: `['nullable', 'uuid', $this->tenantExists('delivery_notes')]`
    - `packages`: `['nullable', 'array', 'min:1']`
    - `packages.*.package_type`: `['required', 'string', 'in:box,carton,pallet']`
    - `packages.*.tare_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `packages.*.items`: `['required', 'array', 'min:1']`
    - `packages.*.items.*.stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `packages.*.items.*.lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `packages.*.items.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($packingList), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/pick-lists/{id}/ship`

- **Route Name**: `inventory.pick-lists.ship`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `response()->json(['pick_list_id' => (string) $list->id, 'status' => 'shipped', 'delivery_note_id' => (string) $note->id, 'ddt_number' => (string) $note->ddt_number, 'sales_order_id' => (string) $note->sales_order_id, 'lines' => $note->items->map(static fn($line): array => ['sales_order_item_id' => $line->sales_order_item_id, 'product_id' => $line->product_id, 'quantity' => (string) $line->quantity])->values()->all()], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/portal-requests`

- **Route Name**: `inventory.portal-requests.index`
- **Action**: `Modules\Inventory\Http\Controllers\PortalMovementRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(PortalMovementRequest::query()->when($request->filled('status'), static fn($query) => $query->where('status', $request->query('status')))->orderBy('created_at')->gridPaginate(RequestedPerPage::resolve(25)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/portal-requests/{id}/approve`

- **Route Name**: `inventory.portal-requests.approve`
- **Action**: `Modules\Inventory\Http\Controllers\PortalMovementRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision_note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($decided)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($movementRequest->request_type !== 'return')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/portal-requests/{id}/reject`

- **Route Name**: `inventory.portal-requests.reject`
- **Action**: `Modules\Inventory\Http\Controllers\PortalMovementRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `decision_note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($decided)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/putaway`

- **Route Name**: `inventory.putaway.execute`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@putAway`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_bin_id`
  - `stock_item_id`
  - `destination_bin_id`
  - `quantity`
  - `lot_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PutawayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$suggesting ? 'required' : 'prohibited', 'uuid', $this->tenantExists('warehouses')]`
    - `source_bin_id`: `[$suggesting ? 'prohibited' : 'required', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `destination_bin_id`: `[$suggesting ? 'prohibited' : 'nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:50']`
    - `temperature_control`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:ambient,chilled,frozen,hazmat']`
    - `packaging_unit`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:pallet,box,unit']`
    - `abc_class`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:A,B,C']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockMovementResource`
  - `id`: `$this->id`
  - `movement_number`: `$this->movement_number ?? substr((string) $this->id, 0, 8)`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$source`
  - `destination_bin_id`: `$destination`
  - `movement_type`: `$this->movement_type`
  - `quantity`: `$quantity`
  - `signed_quantity`: `$source !== null && $destination === null ? -abs($quantity) : abs($quantity)`
  - `unit_cost`: `(float) $this->unit_cost`
  - `total_valuation`: `(float) $this->total_valuation`
  - `stock_lot_id`: `$this->lot_id`
  - `stock_serial_number_id`: `$this->serial_number_id`
  - `reference_type`: `$this->origin_document_type`
  - `reference_id`: `$this->origin_document_id`
  - `created_by`: `$this->executed_by_user_id`
  - `notes`: `$this->notes`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `source_bin`: `new WarehouseBinResource($this->whenLoaded('sourceBin'))`
  - `destination_bin`: `new WarehouseBinResource($this->whenLoaded('destinationBin'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `id`: `$this->id`
    - `category_id`: `$this->category_id`
    - `sku`: `$this->sku`
    - `name`: `$this->name`
    - `uom`: `$this->uom`
    - `description`: `$this->description`
    - `barcode_ean13`: `$this->barcode_ean13`
    - `barcode_custom`: `$this->barcode_custom`
    - `tracking_type`: `$this->tracking_type`
    - `standard_cost`: `(float) $this->standard_cost`
    - `moving_average_cost`: `(float) $this->current_moving_average_cost`
    - `weight_kg`: `(float) $this->weight_kg`
    - `product_id`: `$this->product_id`
    - `picking_strategy`: `$this->picking_strategy`
    - `shelf_life_days`: `$this->shelf_life_days`
    - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
    - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
    - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
    - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
    - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `volume_m3`: `$this->volume_m3`
    - `units_per_carton`: `$this->units_per_carton`
    - `cartons_per_pallet`: `$this->cartons_per_pallet`
    - `carton_tare_kg`: `$this->carton_tare_kg`
    - `pallet_tare_kg`: `$this->pallet_tare_kg`
    - `is_active`: `(bool) $this->is_active`
    - `category`: `$this->whenLoaded('category')`
    - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
    - `lots`: `$this->whenLoaded('lots')`
    - `reorder_rules`: `$this->whenLoaded('reorderRules')`
    - `total_on_hand`: `$this->totalOnHand()`
    - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseBinResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `warehouse_rack_id`: `$this->warehouse_rack_id`
    - `code`: `$this->code`
    - `barcode`: `$this->barcode`
    - `bin_type`: `$this->bin_type`
    - `max_weight_kg`: `(float) $this->max_weight_kg`
    - `max_volume_cbm`: `(float) $this->max_volume_cbm`
    - `is_quarantine`: `(bool) $this->is_quarantine`
    - `is_active`: `(bool) $this->is_active`
    - `rack`: `$this->whenLoaded('rack')`
    - `quants`: `$this->whenLoaded('quants')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`, `['item', 'sourceBin', 'destinationBin']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/putaway-rules`

- **Route Name**: `inventory.putaway-rules.index`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rules->map(static fn(PutawayRule $rule): array => self::rule($rule))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/putaway-rules`

- **Route Name**: `inventory.putaway-rules.store`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PutawayRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `target_zone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `target_bin_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `bin_type`: `['sometimes', 'nullable', 'string', Rule::in(WarehouseBin::PUTAWAY_BIN_TYPES)]`
    - `strategy`: `[$presence, 'string', Rule::in(PutawayRule::STRATEGIES)]`
    - `abc_class`: `['sometimes', 'nullable', 'string', Rule::in(['A', 'B', 'C'])]`
    - `temperature_control`: `['sometimes', 'nullable', 'string', Rule::in(['ambient', 'chilled', 'frozen', 'hazmat'])]`
    - `packaging_unit`: `['sometimes', 'nullable', 'string', Rule::in(['pallet', 'box', 'unit'])]`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(self::rule($rule->fresh() ?? $rule), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/putaway-rules/{id}`

- **Route Name**: `inventory.putaway-rules.update`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PutawayRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `category_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `target_zone_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_zones')]`
    - `target_bin_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `bin_type`: `['sometimes', 'nullable', 'string', Rule::in(WarehouseBin::PUTAWAY_BIN_TYPES)]`
    - `strategy`: `[$presence, 'string', Rule::in(PutawayRule::STRATEGIES)]`
    - `abc_class`: `['sometimes', 'nullable', 'string', Rule::in(['A', 'B', 'C'])]`
    - `temperature_control`: `['sometimes', 'nullable', 'string', Rule::in(['ambient', 'chilled', 'frozen', 'hazmat'])]`
    - `packaging_unit`: `['sometimes', 'nullable', 'string', Rule::in(['pallet', 'box', 'unit'])]`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::rule($rule->fresh() ?? $rule))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/putaway-rules/{id}`

- **Route Name**: `inventory.putaway-rules.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/inventory/putaway/suggest`

- **Route Name**: `inventory.putaway.suggest`
- **Action**: `Modules\Inventory\Http\Controllers\PutawayController@suggest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`
  - `quantity`
  - `limit` (default: `5`)
  - `lot_id`
  - `temperature_control`
  - `packaging_unit`
  - `abc_class`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PutawayRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$suggesting ? 'required' : 'prohibited', 'uuid', $this->tenantExists('warehouses')]`
    - `source_bin_id`: `[$suggesting ? 'prohibited' : 'required', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `destination_bin_id`: `[$suggesting ? 'prohibited' : 'nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:50']`
    - `temperature_control`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:ambient,chilled,frozen,hazmat']`
    - `packaging_unit`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:pallet,box,unit']`
    - `abc_class`: `[$suggesting ? 'nullable' : 'prohibited', 'string', 'in:A,B,C']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $putaway->suggest($warehouse, $item, Quantity::of((string) $request->input('quantity')), (int) $request->input('limit', 5), ['lot_id' => $request->input('lot_id'), 'temperature_control' => $request->input('temperature_control'), 'packaging_unit' => $request->input('packaging_unit'), 'abc_class' => $request->input('abc_class')])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/quants`

- **Route Name**: `inventory.quants.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockQuantController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `warehouse_id`
  - `warehouse_bin_id`
  - `stock_item_id`
  - `lot_id`
  - `available_only`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockQuantResource`
  - `id`: `$this->id`
  - `warehouse_bin_id`: `$this->warehouse_bin_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `(float) $this->quantity_on_hand`
  - `reserved_quantity`: `(float) $this->quantity_reserved`
  - `available_quantity`: `$this->quantity_available`
  - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `lot`: `$this->whenLoaded('lot')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseBinResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `warehouse_rack_id`: `$this->warehouse_rack_id`
    - `code`: `$this->code`
    - `barcode`: `$this->barcode`
    - `bin_type`: `$this->bin_type`
    - `max_weight_kg`: `(float) $this->max_weight_kg`
    - `max_volume_cbm`: `(float) $this->max_volume_cbm`
    - `is_quarantine`: `(bool) $this->is_quarantine`
    - `is_active`: `(bool) $this->is_active`
    - `rack`: `$this->whenLoaded('rack')`
    - `quants`: `$this->whenLoaded('quants')`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `__circular__`: `Modules\Inventory\Http\Resources\StockItemResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('warehouse_bin_id'))`
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('lot_id'))`
  - Branch: `if ($request->boolean('available_only'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/quants/as-of`

- **Route Name**: `inventory.quants.as-of`
- **Action**: `Modules\Inventory\Http\Controllers\StockQuantController@asOf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['required', 'uuid']`
  - `at`: `['required', 'date', 'before_or_equal:now']`
  - `stock_item_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $balances->balances($warehouse->id, Carbon::parse($validated['at']), $validated['stock_item_id'] ?? null)->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/quants/{id}`

- **Route Name**: `inventory.quants.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockQuantController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockQuantResource`
  - `id`: `$this->id`
  - `warehouse_bin_id`: `$this->warehouse_bin_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `(float) $this->quantity_on_hand`
  - `reserved_quantity`: `(float) $this->quantity_reserved`
  - `available_quantity`: `$this->quantity_available`
  - `bin`: `new WarehouseBinResource($this->whenLoaded('bin'))`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `lot`: `$this->whenLoaded('lot')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseBinResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `warehouse_rack_id`: `$this->warehouse_rack_id`
    - `code`: `$this->code`
    - `barcode`: `$this->barcode`
    - `bin_type`: `$this->bin_type`
    - `max_weight_kg`: `(float) $this->max_weight_kg`
    - `max_volume_cbm`: `(float) $this->max_volume_cbm`
    - `is_quarantine`: `(bool) $this->is_quarantine`
    - `is_active`: `(bool) $this->is_active`
    - `rack`: `$this->whenLoaded('rack')`
    - `quants`: `$this->whenLoaded('quants')`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `__circular__`: `Modules\Inventory\Http\Resources\StockItemResource`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/reorder-rules`

- **Route Name**: `inventory.reorder-rules.index`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rules->map(static fn(StockReorderRule $rule): array => self::rule($rule))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/reorder-rules`

- **Route Name**: `inventory.reorder-rules.store`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReorderRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `[$presence, 'uuid', $this->tenantExists('stock_items'), $creating ? Rule::unique('stock_reorder_rules', 'stock_item_id')->where('warehouse_id', $this->input('warehouse_id'))->whereNull('deleted_at') : 'prohibited']`
    - `min_stock_level`: `[$presence, 'numeric', 'min:0']`
    - `reorder_point`: `[$presence, 'numeric', 'min:0']`
    - `max_stock_level`: `[$presence, 'numeric', 'min:0']`
    - `economic_order_quantity`: `[$presence, 'numeric', 'gt:0']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `preferred_supplier_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('contacts')]`
    - `auto_trigger_requisition`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(self::rule($rule->fresh() ?? $rule), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/reorder-rules/{id}`

- **Route Name**: `inventory.reorder-rules.update`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReorderRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `[$presence, 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `[$presence, 'uuid', $this->tenantExists('stock_items'), $creating ? Rule::unique('stock_reorder_rules', 'stock_item_id')->where('warehouse_id', $this->input('warehouse_id'))->whereNull('deleted_at') : 'prohibited']`
    - `min_stock_level`: `[$presence, 'numeric', 'min:0']`
    - `reorder_point`: `[$presence, 'numeric', 'min:0']`
    - `max_stock_level`: `[$presence, 'numeric', 'min:0']`
    - `economic_order_quantity`: `[$presence, 'numeric', 'gt:0']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `preferred_supplier_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('contacts')]`
    - `auto_trigger_requisition`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::rule($rule->fresh() ?? $rule))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/reorder-rules/{id}`

- **Route Name**: `inventory.reorder-rules.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/repair-orders`

- **Route Name**: `inventory.repair-orders.index`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->gridPaginate(RequestedPerPage::resolve(25)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/repair-orders`

- **Route Name**: `inventory.repair-orders.store`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `stock_serial_number_id`: `['required', 'uuid', $this->tenantExists('stock_serial_numbers')]`
  - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
  - `fault_description`: `['required', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($repairs->open(StockSerialNumber::findOrFail($validated['stock_serial_number_id']), $validated, (string) auth()->id()), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/repair-orders/{id}`

- **Route Name**: `inventory.repair-orders.show`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(RepairOrder::with(['lines', 'serial'])->findOrFail($id))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/repair-orders/{id}/invoice`

- **Route Name**: `inventory.repair-orders.invoice`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
  - `date`: `['nullable', 'date_format:Y-m-d']`
  - `currency`: `['nullable', 'string', 'size:3']`
  - `parts`: `['sometimes', 'array']`
  - `parts.*.line_id`: `['required', 'uuid', Rule::exists('repair_order_lines', 'id')->where('repair_order_id', $repair->id)]`
  - `parts.*.unit_price`: `['nullable', 'numeric', 'min:0']`
  - `parts.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['repair_order' => $result['repair'], 'invoice_id' => $result['invoice']->id, 'invoice_number' => $result['invoice']->invoice_number, 'total_gross' => (string) $result['invoice']->total_gross], $result['created'] ? 201 : 200)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/repair-orders/{id}/parts`

- **Route Name**: `inventory.repair-orders.parts`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@addPart`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
  - `quantity`: `['required', 'numeric', 'gt:0']`
  - `source_bin_id`: `['required', 'uuid', $this->tenantExists('warehouse_bins')]`
  - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($repairs->addPart(RepairOrder::findOrFail($id), $validated, (string) auth()->id()), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/repair-orders/{id}/status`

- **Route Name**: `inventory.repair-orders.status`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@advance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['required', 'string', 'in:diagnosing,waiting_parts,repairing,ready,delivered,cancelled']`
  - `diagnosis`: `['nullable', 'string', 'max:5000']`
  - `resolution`: `['nullable', 'string', 'max:5000']`
  - `labour_amount`: `['nullable', 'decimal:0,2', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($repairs->advance(RepairOrder::findOrFail($id), $validated))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/replenishment/hand-off`

- **Route Name**: `inventory.replenishment.hand-off`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@handOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['created' => count($created), 'data' => array_map(static fn(array $suggestion): array => ['id' => $suggestion['id'], 'source' => $suggestion['source'], 'source_id' => $suggestion['source_id'], 'quantity' => Quantity::of($suggestion['quantity']), 'supplier_id' => $suggestion['supplier_id'], 'status' => $suggestion['status']], $created)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/replenishment/suggestions`

- **Route Name**: `inventory.replenishment.suggestions`
- **Action**: `Modules\Inventory\Http\Controllers\ReplenishmentController@suggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `only_needed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $rows->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'item'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('only_needed'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/reservations`

- **Route Name**: `inventory.reservations.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockReservationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `warehouse_id`
  - `stock_item_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockReservationResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `source_document_type`: `$this->reserved_for_type`
  - `source_document_id`: `$this->reserved_for_id`
  - `quantity_reserved`: `(float) $this->quantity_reserved`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `allocated_by`: `$this->created_by`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn($allocation): array => ['stock_quant_id' => $allocation->stock_quant_id, 'warehouse_bin_id' => $allocation->warehouse_bin_id, 'lot_id' => $allocation->lot_id, 'lot_number' => $allocation->lot?->lot_number, 'expiration_date' => $allocation->lot?->expiration_date?->toDateString(), 'quantity' => (string) $allocation->quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `id`: `$this->id`
    - `category_id`: `$this->category_id`
    - `sku`: `$this->sku`
    - `name`: `$this->name`
    - `uom`: `$this->uom`
    - `description`: `$this->description`
    - `barcode_ean13`: `$this->barcode_ean13`
    - `barcode_custom`: `$this->barcode_custom`
    - `tracking_type`: `$this->tracking_type`
    - `standard_cost`: `(float) $this->standard_cost`
    - `moving_average_cost`: `(float) $this->current_moving_average_cost`
    - `weight_kg`: `(float) $this->weight_kg`
    - `product_id`: `$this->product_id`
    - `picking_strategy`: `$this->picking_strategy`
    - `shelf_life_days`: `$this->shelf_life_days`
    - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
    - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
    - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
    - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
    - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `volume_m3`: `$this->volume_m3`
    - `units_per_carton`: `$this->units_per_carton`
    - `cartons_per_pallet`: `$this->cartons_per_pallet`
    - `carton_tare_kg`: `$this->carton_tare_kg`
    - `pallet_tare_kg`: `$this->pallet_tare_kg`
    - `is_active`: `(bool) $this->is_active`
    - `category`: `$this->whenLoaded('category')`
    - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
    - `lots`: `$this->whenLoaded('lots')`
    - `reorder_rules`: `$this->whenLoaded('reorderRules')`
    - `total_on_hand`: `$this->totalOnHand()`
    - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', StockReservation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/reservations`

- **Route Name**: `inventory.reservations.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockReservationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`
  - `warehouse_id`
  - `source_type`
  - `source_id`
  - `quantity`
  - `expires_at`
  - `lot_id`
  - `warehouse_bin_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\AllocateStockReservationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `quantity`: `['required', 'numeric', 'min:0.0001']`
    - `source_type`: `['required', 'string', 'max:100']`
    - `source_id`: `['required', 'uuid']`
    - `warehouse_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockReservationResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `source_document_type`: `$this->reserved_for_type`
  - `source_document_id`: `$this->reserved_for_id`
  - `quantity_reserved`: `(float) $this->quantity_reserved`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `allocated_by`: `$this->created_by`
  - `item`: `new StockItemResource($this->whenLoaded('item'))`
  - `warehouse`: `new WarehouseResource($this->whenLoaded('warehouse'))`
  - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn($allocation): array => ['stock_quant_id' => $allocation->stock_quant_id, 'warehouse_bin_id' => $allocation->warehouse_bin_id, 'lot_id' => $allocation->lot_id, 'lot_number' => $allocation->lot?->lot_number, 'expiration_date' => $allocation->lot?->expiration_date?->toDateString(), 'quantity' => (string) $allocation->quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\StockItemResource`**:
    - `id`: `$this->id`
    - `category_id`: `$this->category_id`
    - `sku`: `$this->sku`
    - `name`: `$this->name`
    - `uom`: `$this->uom`
    - `description`: `$this->description`
    - `barcode_ean13`: `$this->barcode_ean13`
    - `barcode_custom`: `$this->barcode_custom`
    - `tracking_type`: `$this->tracking_type`
    - `standard_cost`: `(float) $this->standard_cost`
    - `moving_average_cost`: `(float) $this->current_moving_average_cost`
    - `weight_kg`: `(float) $this->weight_kg`
    - `product_id`: `$this->product_id`
    - `picking_strategy`: `$this->picking_strategy`
    - `shelf_life_days`: `$this->shelf_life_days`
    - `min_remaining_shelf_life_days`: `$this->min_remaining_shelf_life_days`
    - `shelf_life_tracking_mode`: `$this->resource->getAttribute('shelf_life_tracking_mode')`
    - `default_min_residual_percent`: `$this->resource->getAttribute('default_min_residual_percent')`
    - `alert_lead_days`: `$this->resource->getAttribute('alert_lead_days')`
    - `expiry_basis`: `$this->resource->getAttribute('expiry_basis')`
    - `net_weight_kg`: `$this->net_weight_kg`
    - `volume_m3`: `$this->volume_m3`
    - `units_per_carton`: `$this->units_per_carton`
    - `cartons_per_pallet`: `$this->cartons_per_pallet`
    - `carton_tare_kg`: `$this->carton_tare_kg`
    - `pallet_tare_kg`: `$this->pallet_tare_kg`
    - `is_active`: `(bool) $this->is_active`
    - `category`: `$this->whenLoaded('category')`
    - `quants`: `StockQuantResource::collection($this->whenLoaded('quants'))`
    - `lots`: `$this->whenLoaded('lots')`
    - `reorder_rules`: `$this->whenLoaded('reorderRules')`
    - `total_on_hand`: `$this->totalOnHand()`
    - `total_available`: `$this->totalOnHand() - $this->totalReserved()`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Inventory\Http\Resources\WarehouseResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `type`: `$this->warehouse_type`
    - `picking_strategy`: `$this->picking_strategy`
    - `is_virtual`: `(bool) $this->is_virtual`
    - `owner_contact_id`: `$this->owner_contact_id`
    - `address`: `$this->address`
    - `city`: `$this->city`
    - `postal_code`: `$this->postal_code`
    - `country`: `$this->country`
    - `is_active`: `(bool) $this->is_active`
    - `manager_user_id`: `$this->manager_user_id`
    - `is_locked`: `(bool) $this->is_locked`
    - `warehouse_type`: `$this->warehouse_type`
    - `legal_owner_type`: `$this->legal_owner_type`
    - `linked_partner_id`: `$this->linked_partner_id`
    - `company_entity_id`: `$this->company_entity_id`
    - `zones`: `$this->whenLoaded('zones')`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', StockReservation::class`
- **Eager Loading (`with`/`load`)**: `['item', 'warehouse', 'allocations.lot']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/reservations/{id}/release`

- **Route Name**: `inventory.reservations.release`
- **Action**: `Modules\Inventory\Http\Controllers\StockReservationController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Reservation released successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'release', $reservation`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/safety-sheets`

- **Route Name**: `inventory.safety-sheets.index`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `product_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $sheets])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'currentVersion'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/safety-sheets`

- **Route Name**: `inventory.safety-sheets.store`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `product_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
  - `language`: `['required', 'string', 'max:5', Rule::unique('safety_data_sheets', 'language')->where('tenant_id', $tenantId)->where('product_id', $request->input('product_id'))]`
  - `title`: `['required', 'string', 'max:200']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(SafetyDataSheet::create($validated), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/safety-sheets/deliveries/{deliveryNoteId}`

- **Route Name**: `inventory.safety-sheets.deliveries`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@deliveries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `deliveryNoteId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => SafetyDataSheetDelivery::query()->where('delivery_note_id', $deliveryNoteId)->with('version')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'version'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/safety-sheets/deliveries/{deliveryNoteId}/send`

- **Route Name**: `inventory.safety-sheets.deliveries.send`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `deliveryNoteId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($sheets->sendForDelivery($deliveryNoteId))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/safety-sheets/versions/{versionId}/file`

- **Route Name**: `inventory.safety-sheets.versions.file`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `versionId`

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

### `GET|HEAD /api/v1/inventory/safety-sheets/{id}/versions`

- **Route Name**: `inventory.safety-sheets.versions.index`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@versions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => SafetyDataSheet::findOrFail($id)->versions()->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/safety-sheets/{id}/versions`

- **Route Name**: `inventory.safety-sheets.versions.store`
- **Action**: `Modules\Inventory\Http\Controllers\SafetyDataSheetController@addVersion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `file`: `['required', 'file', 'mimes:pdf', 'max:20480']`
  - `revision_date`: `['required', 'date']`
  - `hazard_classes`: `['present', 'array']`
  - `hazard_classes.*`: `['string', 'max:100']`
  - `signal_word`: `['nullable', 'string', 'max:50']`
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($sheets->addVersion($sheet, $request->file('file'), $validated, (string) auth()->id()), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/sales-order-auto-reservations`

- **Route Name**: `inventory.sales-order-auto-reservations.index`
- **Action**: `Modules\Inventory\Http\Controllers\SalesOrderAutoReservationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ListPeriodClosingsRequest`
  - `authorize()`: `return $this->user()?->can('viewAny', InventoryPeriodClosing::class) ?? false;`
  - **Regole**:
    - `period`: `['sometimes', 'string', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'in:' . implode(',', [InventoryPeriodClosing::CLOSED, InventoryPeriodClosing::REOPENED, ...SalesOrderAutoReservation::FINAL, SalesOrderAutoReservation::PENDING, SalesOrderAutoReservation::FAILED])]`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\SalesOrderAutoReservationResource`
  - `id`: `$record->id`
  - `sales_order_id`: `$record->sales_order_id`
  - `warehouse_id`: `$record->warehouse_id`
  - `status`: `$record->status`
  - `reserved_lines`: `$record->reserved_lines`
  - `short_lines`: `$record->short_lines`
  - `short_quantity`: `(string) $record->short_quantity`
  - `lines`: `$record->lines ?? []`
  - `failure_reason`: `$record->failure_reason`
  - `attempts`: `$record->attempts`
  - `processed_at`: `$record->processed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/sales-orders/{id}/release-reservations`

- **Route Name**: `inventory.sales-orders.release-reservations`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@releaseReservations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['released' => $reservations->release(SalesOrder::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/sales-orders/{id}/reserve`

- **Route Name**: `inventory.sales-orders.reserve`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@reserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `warehouse_id`
  - `expires_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReserveSalesOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $reservations->reserve($order, $warehouse, (string) auth()->id(), $request->input('expires_at'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/serials`

- **Route Name**: `inventory.serials.index`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `stock_item_id`
  - `lot_id`
  - `status`
  - `compliance_status`
  - `warehouse_id`
  - `customer_id`
  - `warranty_active`
  - `search`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('stock_item_id'))`
  - Branch: `if ($request->filled('lot_id'))`
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('compliance_status'))`
  - Branch: `if ($request->filled('warehouse_id'))`
  - Branch: `if ($request->filled('customer_id'))`
  - Branch: `if ($request->has('warranty_active'))`
  - Branch: `if ($request->boolean('warranty_active'))`
  - Branch: `else (ramo negativo di `$request->boolean('warranty_active')`)`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/serials`

- **Route Name**: `inventory.serials.store`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreStockSerialRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `stock_lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `serial_number`: `['required', 'string', 'max:120']`
    - `status`: `['nullable', Rule::enum(SerialLifecycleStatus::class)]`
    - `compliance_status`: `['nullable', Rule::enum(LotComplianceStatus::class)]`
    - `current_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `current_warehouse_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `current_location_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `warranty_months`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `warranty_start_date`: `['nullable', 'date']`
    - `warranty_end_date`: `['nullable', 'date', 'after_or_equal:warranty_start_date']`
    - `warranty_terms`: `['nullable', 'string', 'max:2000']`
    - `purchase_date`: `['nullable', 'date']`
    - `purchase_value`: `['nullable', 'numeric', 'min:0']`
    - `purchase_currency`: `['nullable', 'string', 'size:3']`
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `sales_ddt_id`: `['nullable', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($exists)`
  - Branch: `if (!empty($attributes['warranty_start_date']) && empty($attributes['warranty_end_date']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/serials/warranty-lookup`

- **Route Name**: `inventory.serials.warranty-lookup`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@warrantyLookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `serial_number` (default: `''`)
  - `id` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($serialId !== '')`
  - Branch: `elseif ($serialNumber !== '')`
  - Branch: `else (ramo negativo di `$serialId !== ''`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/serials/{id}`

- **Route Name**: `inventory.serials.show`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/inventory/serials/{id}`

- **Route Name**: `inventory.serials.update`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateStockSerialRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `stock_lot_id`: `['nullable', 'uuid', $this->tenantExists('stock_lots')]`
    - `status`: `['sometimes', Rule::enum(SerialLifecycleStatus::class)]`
    - `compliance_status`: `['sometimes', Rule::enum(LotComplianceStatus::class)]`
    - `current_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `current_warehouse_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `current_location_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `warranty_months`: `['nullable', 'integer', 'min:0', 'max:240']`
    - `warranty_start_date`: `['nullable', 'date']`
    - `warranty_end_date`: `['nullable', 'date']`
    - `warranty_terms`: `['nullable', 'string', 'max:2000']`
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `sales_ddt_id`: `['nullable', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/serials/{id}/block`

- **Route Name**: `inventory.serials.block`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@block`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`
  - `compliance_status` (default: `'blocked'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\PrecautionaryBlockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`
    - `compliance_status`: `['nullable', 'string', Rule::in([LotComplianceStatus::Quarantine->value, LotComplianceStatus::Blocked->value])]`
    - `cascade_downstream`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/serials/{id}/graph`

- **Route Name**: `inventory.serials.graph`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@graph`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `direction` (default: `'both'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($traceability->bidirectionalGraph($serial, $direction))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/serials/{id}/quarantine`

- **Route Name**: `inventory.serials.quarantine`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@quarantine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`
  - `compliance_status` (default: `'quarantine'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/serials/{id}/recall`

- **Route Name**: `inventory.serials.recall-report`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@recallReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Forbidden'], 403)`
- **Inline Response**: `response()->json($recall->serialRecallReport(StockSerialNumber::findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::LOTS_RECALL))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/serials/{id}/release`

- **Route Name**: `inventory.serials.release`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user !== null && !$permissions->allowsOrDefaultMember($user, InventoryPermissionChecker::SERIALS_BLOCK))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/serials/{id}/warranty`

- **Route Name**: `inventory.serials.warranty`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@recordWarranty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `contact_id`: `['required', 'uuid', $this->tenantExists('contacts')]`
  - `purchase_date`: `['nullable', 'date']`
  - `purchase_value`: `['nullable', 'decimal:0,2', 'min:0']`
  - `purchase_currency`: `['nullable', 'required_with:purchase_value', 'string', 'size:3']`
  - `warranty_start_date`: `['required', 'date']`
  - `warranty_end_date`: `['required', 'date', 'after_or_equal:warranty_start_date']`
  - `warranty_terms`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->warrantyOf($serial, $repairs))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'item'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/inventory/serials/{id}/warranty`

- **Route Name**: `inventory.serials.warranty.update`
- **Action**: `Modules\Inventory\Http\Controllers\StockSerialController@updateWarranty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warranty_months`: `['nullable', 'integer', 'min:1', 'max:240']`
  - `warranty_start_date`: `['nullable', 'date']`
  - `warranty_end_date`: `['nullable', 'date']`
  - `warranty_terms`: `['nullable', 'string', 'max:2000']`
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\StockSerialResource`
  - `id`: `$this->id`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `lot_id`: `$this->lot_id`
  - `stock_lot_id`: `$this->stock_lot_id ?? $this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `status`: `$this->status`
  - `compliance_status`: `$this->compliance_status ?: 'released'`
  - `is_restricted`: `$this->isRestricted()`
  - `block_reason`: `$this->block_reason`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `blocked_by`: `$this->blocked_by`
  - `current_warehouse_id`: `$this->current_warehouse_id`
  - `current_warehouse_bin_id`: `$this->current_warehouse_bin_id`
  - `current_location_id`: `$this->current_location_id ?? $this->current_warehouse_bin_id`
  - `warranty_months`: `$this->warranty_months ?? 24`
  - `warranty_start_date`: `$this->warranty_start_date?->toDateString()`
  - `warranty_end_date`: `$this->warranty_end_date?->toDateString()`
  - `warranty_active`: `$warrantyActive`
  - `warranty_days_remaining`: `$daysRemaining`
  - `warranty_terms`: `$this->warranty_terms`
  - `customer_id`: `$this->customer_id ?? $this->contact_id`
  - `sales_ddt_id`: `$this->sales_ddt_id`
  - `invoice_id`: `$this->invoice_id`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `purchase_value`: `$this->purchase_value`
  - `purchase_currency`: `$this->purchase_currency`
  - `notes`: `$this->notes`
  - `sku`: `$this->whenLoaded('item', fn(): ?string => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn(): ?string => $this->item?->name)`
  - `lot_number`: `$this->whenLoaded('lot', fn(): ?string => $this->lot?->lot_number)`
  - `warehouse_name`: `$this->whenLoaded('warehouse', fn(): ?string => $this->warehouse?->name)`
  - `bin_code`: `$this->whenLoaded('bin', fn(): ?string => $this->bin->code ?? $this->bin?->barcode)`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer->company_name ?: (trim($this->customer->first_name . ' ' . $this->customer->last_name) ?: null))`
  - `ddt_number`: `$this->whenLoaded('salesDdt', fn(): ?string => $this->salesDdt?->ddt_number)`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice->invoice_number ?? null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'warehouse', 'bin', 'customer', 'salesDdt', 'invoice']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($validated['warranty_start_date']) && empty($validated['warranty_end_date']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/shelf-life/dashboard`

- **Route Name**: `inventory.shelf-life.dashboard`
- **Action**: `Modules\Inventory\Http\Controllers\ShelfLifeController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ShelfLifeDashboardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `traffic_light`: `['nullable', Rule::enum(ShelfLifeTrafficLight::class)]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `status`: `['nullable', Rule::enum(LotComplianceStatus::class)]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['kpis' => $result['kpis'], 'data' => $page->items(), 'meta' => ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/shelf-life/override-logs`

- **Route Name**: `inventory.shelf-life.override-logs`
- **Action**: `Modules\Inventory\Http\Controllers\ShelfLifeController@overrideLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\OverrideLogIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `override_reason_code`: `['nullable', Rule::enum(OverrideReasonCode::class)]`
    - `violation_type`: `['nullable', Rule::in(['shelf_life', 'fefo_sequence'])]`
    - `authorized_by_user_id`: `['nullable', 'uuid']`
    - `sales_order_id`: `['nullable', 'uuid']`
    - `pick_list_id`: `['nullable', 'uuid']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\AllocationOverrideLogResource`
  - `id`: `$this->id`
  - `authorized_at`: `$this->authorized_at->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `sales_order_line_id`: `$this->sales_order_line_id`
  - `pick_list_id`: `$this->pick_list_id`
  - `pick_list_number`: `$this->whenLoaded('pickList', fn() => $this->pickList?->pick_list_number)`
  - `pick_line_id`: `$this->pick_line_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `sku`: `$this->whenLoaded('item', fn() => $this->item?->sku)`
  - `item_name`: `$this->whenLoaded('item', fn() => $this->item?->name)`
  - `selected_lot_id`: `$this->selected_lot_id`
  - `selected_lot_number`: `$this->whenLoaded('selectedLot', fn() => $this->selectedLot?->lot_number)`
  - `recommended_fefo_lot_id`: `$this->recommended_fefo_lot_id`
  - `recommended_lot_number`: `$this->whenLoaded('recommendedLot', fn() => $this->recommendedLot?->lot_number)`
  - `violation_type`: `$this->violation_type`
  - `enforcement_mode`: `$this->enforcement_mode`
  - `override_reason_code`: `$this->override_reason_code`
  - `justification_notes`: `$this->justification_notes`
  - `calculated_residual_days`: `$this->calculated_residual_days`
  - `calculated_residual_percent`: `$this->calculated_residual_percent === null ? null : (float) $this->calculated_residual_percent`
  - `required_residual_days`: `$this->required_residual_days`
  - `required_residual_percent`: `$this->required_residual_percent === null ? null : (float) $this->required_residual_percent`
  - `residual_percent_delta`: `$percentDelta`
  - `requested_by_user_id`: `$this->requested_by_user_id`
  - `requested_by_name`: `$this->whenLoaded('requestedBy', fn() => $this->requestedBy?->name)`
  - `authorized_by_user_id`: `$this->authorized_by_user_id`
  - `authorized_by_name`: `$this->whenLoaded('authorizedBy', fn() => $this->authorizedBy?->name)`
  - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'selectedLot', 'recommendedLot', 'pickList', 'requestedBy', 'authorizedBy']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Branch: `if ($request->filled('from'))`
  - Branch: `if ($request->filled('to'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/shelf-life/run-quarantine-check`

- **Route Name**: `inventory.shelf-life.run-quarantine-check`
- **Action**: `Modules\Inventory\Http\Controllers\ShelfLifeController@runQuarantineCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `as_of_date`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\RunQuarantineCheckRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `as_of_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($quarantine->sweepCurrentTenant($asOf))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/shipments`

- **Route Name**: `inventory.shipments.store`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@storeShipment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `shipping_carrier_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\BookShipmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `shipping_carrier_id`: `['required', 'uuid', $this->tenantExists('shipping_carriers')]`
    - `stock_packing_list_id`: `['nullable', 'uuid', $this->tenantExists('stock_packing_lists')]`
    - `delivery_note_id`: `['nullable', 'uuid', $this->tenantExists('delivery_notes')]`
    - `label_format`: `['nullable', 'string', Rule::in(AbstractCarrierDriver::LABEL_FORMATS)]`
    - `service_code`: `['nullable', 'string', 'max:50', 'alpha_dash']`
    - `packages_count`: `['nullable', 'integer', 'min:1']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `recipient`: `['required', 'array']`
    - `recipient.name`: `['required', 'string', 'max:150']`
    - `recipient.address`: `['required', 'string', 'max:255']`
    - `recipient.city`: `['required', 'string', 'max:100']`
    - `recipient.postal_code`: `['required', 'string', 'max:20']`
    - `recipient.country`: `['required', 'string', 'size:2']`
    - `recipient.phone`: `['nullable', 'string', 'max:50']`
    - `recipient.email`: `['nullable', 'email']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($shipment->load(['carrier', 'trackingEvents'])), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['carrier', 'trackingEvents']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/shipments/{id}`

- **Route Name**: `inventory.shipments.show`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@showShipment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->present(Shipment::with(['carrier', 'trackingEvents'])->findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/shipments/{id}/cancel`

- **Route Name**: `inventory.shipments.cancel`
- **Action**: `Modules\Inventory\Http\Controllers\CarrierIntegrationController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\ShipmentResource`
  - `id`: `$this->id`
  - `shipment_number`: `$this->shipment_number`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `stock_packing_list_id`: `$this->stock_packing_list_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `status`: `$this->status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null ? str_replace('{tracking_number}', rawurlencode((string) $this->tracking_number), $template) : null`
  - `recipient`: `$this->recipient`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `label_format`: `$this->label_format`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `tracking_events`: `$this->trackingEvents->map(static fn($event): array => ['status' => $event->status, 'description' => $event->description, 'location' => $event->location, 'occurred_at' => $event->occurred_at?->toIso8601String(), 'source' => $event->source])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'carrier'`, `['carrier', 'trackingEvents']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/shipments/{id}/label`

- **Route Name**: `inventory.shipments.label`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($binary[(string) $shipment->label_format]))`
  - Branch: `if ($shipment->label_format === 'zpl')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/shipments/{id}/refresh`

- **Route Name**: `inventory.shipments.refresh`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->present($shipping->refresh($shipment)->load(['carrier', 'trackingEvents'])))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['carrier', 'trackingEvents']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/shipments/{id}/tracking`

- **Route Name**: `inventory.shipments.tracking`
- **Action**: `Modules\Inventory\Http\Controllers\ShippingController@addTrackingEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['required', 'string', Rule::in(ShippingManager::STATUSES)]`
  - `occurred_at`: `['nullable', 'date']`
  - `description`: `['nullable', 'string', 'max:255']`
  - `location`: `['nullable', 'string', 'max:150']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->present($shipment->load(['carrier', 'trackingEvents'])), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['carrier', 'trackingEvents']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/terminal/count`

- **Route Name**: `inventory.terminal.count`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseTerminalController@count`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TerminalScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:100']`
    - `client_scan_id`: `['required', 'string', 'max:100']`
    - `item_code`: `['required', 'string', 'max:500']`
    - `bin_code`: `[$needsTwoBins ? 'nullable' : 'required', 'string', 'max:100']`
    - `from_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `to_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `destination_bin_code`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', $operation === 'receipt' || $needsTwoBins ? 'gt:0' : 'min:0']`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `expiration_date`: `['nullable', 'date']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `pick_line_id`: `[$operation === 'pick' ? 'required' : 'nullable', 'uuid', $this->tenantExists('stock_pick_lines')]`
    - `session_id`: `[$operation === 'count' ? 'required' : 'nullable', 'uuid', $this->tenantExists('inventory_count_sessions')]`
    - `purchase_receipt_id`: `['nullable', 'uuid', $this->tenantExists('purchase_receipts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->terminal->count($this->tenantId(), (string) auth()->id(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terminal->count()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/terminal/pick`

- **Route Name**: `inventory.terminal.pick`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseTerminalController@pick`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TerminalScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:100']`
    - `client_scan_id`: `['required', 'string', 'max:100']`
    - `item_code`: `['required', 'string', 'max:500']`
    - `bin_code`: `[$needsTwoBins ? 'nullable' : 'required', 'string', 'max:100']`
    - `from_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `to_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `destination_bin_code`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', $operation === 'receipt' || $needsTwoBins ? 'gt:0' : 'min:0']`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `expiration_date`: `['nullable', 'date']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `pick_line_id`: `[$operation === 'pick' ? 'required' : 'nullable', 'uuid', $this->tenantExists('stock_pick_lines')]`
    - `session_id`: `[$operation === 'count' ? 'required' : 'nullable', 'uuid', $this->tenantExists('inventory_count_sessions')]`
    - `purchase_receipt_id`: `['nullable', 'uuid', $this->tenantExists('purchase_receipts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->terminal->pick($this->tenantId(), (string) auth()->id(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terminal->pick()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/terminal/receipt`

- **Route Name**: `inventory.terminal.receipt`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseTerminalController@receipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TerminalScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:100']`
    - `client_scan_id`: `['required', 'string', 'max:100']`
    - `item_code`: `['required', 'string', 'max:500']`
    - `bin_code`: `[$needsTwoBins ? 'nullable' : 'required', 'string', 'max:100']`
    - `from_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `to_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `destination_bin_code`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', $operation === 'receipt' || $needsTwoBins ? 'gt:0' : 'min:0']`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `expiration_date`: `['nullable', 'date']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `pick_line_id`: `[$operation === 'pick' ? 'required' : 'nullable', 'uuid', $this->tenantExists('stock_pick_lines')]`
    - `session_id`: `[$operation === 'count' ? 'required' : 'nullable', 'uuid', $this->tenantExists('inventory_count_sessions')]`
    - `purchase_receipt_id`: `['nullable', 'uuid', $this->tenantExists('purchase_receipts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->terminal->receive($this->tenantId(), (string) auth()->id(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terminal->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/terminal/transfer`

- **Route Name**: `inventory.terminal.transfer`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseTerminalController@transfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TerminalScanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:100']`
    - `client_scan_id`: `['required', 'string', 'max:100']`
    - `item_code`: `['required', 'string', 'max:500']`
    - `bin_code`: `[$needsTwoBins ? 'nullable' : 'required', 'string', 'max:100']`
    - `from_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `to_bin_code`: `[$needsTwoBins ? 'required' : 'nullable', 'string', 'max:100']`
    - `destination_bin_code`: `['nullable', 'string', 'max:100']`
    - `quantity`: `['required', 'numeric', $operation === 'receipt' || $needsTwoBins ? 'gt:0' : 'min:0']`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `expiration_date`: `['nullable', 'date']`
    - `serial_number`: `['nullable', 'string', 'max:100']`
    - `pick_line_id`: `[$operation === 'pick' ? 'required' : 'nullable', 'uuid', $this->tenantExists('stock_pick_lines')]`
    - `session_id`: `[$operation === 'count' ? 'required' : 'nullable', 'uuid', $this->tenantExists('inventory_count_sessions')]`
    - `purchase_receipt_id`: `['nullable', 'uuid', $this->tenantExists('purchase_receipts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->terminal->transfer($this->tenantId(), (string) auth()->id(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terminal->transfer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/traceability/ddt/{deliveryNoteId}/graph`

- **Route Name**: `inventory.traceability.ddt.graph`
- **Action**: `Modules\Inventory\Http\Controllers\StockLotController@ddtGraph`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `deliveryNoteId`
- **Query/Input Estratti**:
  - `direction` (default: `'backward'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($traceability->graphFromDeliveryNote($tenantId, $deliveryNoteId, (string) $request->query('direction', 'backward')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/transfer-orders`

- **Route Name**: `inventory.transfer-orders.index`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $orders->map(static fn(TransferOrder $order): array => self::order($order))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.shippedLots'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders`

- **Route Name**: `inventory.transfer-orders.store`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source_warehouse_id`
  - `destination_warehouse_id`
  - `lines`
  - `requested_date`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'max:500']`
    - `lines.*.line_id`: `['required', 'uuid', 'distinct', $this->tenantExists('transfer_order_lines')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.destination_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::order($order), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/transfer-orders/{id}`

- **Route Name**: `inventory.transfer-orders.show`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::order(TransferOrder::query()->with('lines.shippedLots')->findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.shippedLots'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders/{id}/approve`

- **Route Name**: `inventory.transfer-orders.approve`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::order($transfers->approve(TransferOrder::query()->findOrFail($id), (string) auth()->id())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders/{id}/cancel`

- **Route Name**: `inventory.transfer-orders.cancel`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::order($transfers->cancel(TransferOrder::query()->findOrFail($id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders/{id}/close`

- **Route Name**: `inventory.transfer-orders.close`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::order($transfers->close(TransferOrder::query()->findOrFail($id))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders/{id}/receive`

- **Route Name**: `inventory.transfer-orders.receive`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `lines` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\TransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'max:500']`
    - `lines.*.line_id`: `['required', 'uuid', 'distinct', $this->tenantExists('transfer_order_lines')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.destination_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::order($transfers->receive($order, array_values((array) $request->input('lines', [])), (string) auth()->id())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/transfer-orders/{id}/ship`

- **Route Name**: `inventory.transfer-orders.ship`
- **Action**: `Modules\Inventory\Http\Controllers\TransferOrderController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::order($transfers->ship(TransferOrder::query()->findOrFail($id), (string) auth()->id())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/valuation/at-date`

- **Route Name**: `inventory.valuation.at-date`
- **Action**: `Modules\Inventory\Http\Controllers\StockValuationController@atDate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `date`
  - `warehouse_id`
  - `valuation_method`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WmsQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$warehouse = ['nullable', 'uuid', $this->tenantExists('warehouses')];
return match (true) {
    $this->routeIs('inventory.valuation.at-date') => ['date' => ['required', 'date_format:Y-m-d', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'valuation_method' => ['nullable', 'string', 'in:fifo,moving_average,standard_cost']],
    $this->routeIs('inventory.kpis') => ['from' => ['required', 'date_format:Y-m-d'], 'to' => ['required', 'date_format:Y-m-d', 'after_or_equal:from', 'before_or_equal:today'], 'warehouse_id' => $warehouse, 'dead_stock_days' => ['required', 'integer', 'min:1', 'max:3650']],
    $this->routeIs('inventory.barcode.lookup') => ['code' => ['required', 'string', 'max:200'], 'warehouse_id' => $warehouse],
    $this->routeIs('inventory.abc-classification.run') => ['period_days' => ['required', 'integer', 'min:1', 'max:3650'], 'a_share' => ['sometimes', 'numeric', 'gt:0', 'lt:100'], 'b_share' => ['sometimes', 'numeric', 'gt:0', 'lte:100']],
    $this->routeIs('inventory.counts.recount') => ['line_ids' => ['required', 'array', 'min:1', 'max:1000'], 'line_ids.*' => ['required', 'uuid', 'distinct']],
    $this->routeIs('inventory.lots.recall') => ['quarantine' => ['sometimes', 'boolean']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($report->report($endOfDay, $request->input('warehouse_id'), $request->input('valuation_method')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/valuation/categories/{id}`

- **Route Name**: `inventory.valuation.categories.update`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@updateCategory`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateCategoryValuationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_method`: `['required', 'string', Rule::in(ValuationMethod::acceptedInputValues())]`
    - `inventory_account_id`: `$account()`
    - `cogs_account_id`: `$account()`
    - `ppv_account_id`: `$account()`
    - `landed_cost_clearing_account_id`: `$account()`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\ValuationCategoryResource`
  - `id`: `$category->id`
  - `code`: `$category->code`
  - `name`: `$category->name`
  - `valuation_method`: `(ValuationMethod::fromStorage($category->valuation_method) ?? ValuationMethod::WeightedAverage)->value`
  - `inventory_account_id`: `$category->inventory_account_id`
  - `cogs_account_id`: `$category->cogs_account_id`
  - `ppv_account_id`: `$category->ppv_account_id`
  - `landed_cost_clearing_account_id`: `$category->landed_cost_clearing_account_id`
  - `updated_at`: `$category->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.valuation.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/valuation/config`

- **Route Name**: `inventory.valuation.config`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `item_id`
  - `category_id`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `item_id`: `['sometimes', 'uuid']`
  - `category_id`: `['sometimes', 'uuid']`
  - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\ValuationConfigResource`
  - `item_id`: `(string) $item->id`
  - `sku`: `(string) $item->sku`
  - `category_id`: `(string) $item->category_id`
  - `category_method`: `$method['category_method']`
  - `item_method`: `$method['item_method']`
  - `effective_method`: `$method['effective_method']`
  - `source`: `$method['source']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.valuation.view'`
- **Eager Loading (`with`/`load`)**: `'category'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('item_id'))`
  - Branch: `if ($request->filled('category_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/valuation/cost-layers`

- **Route Name**: `inventory.valuation.cost-layers.index`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryCostLayerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `open_only`
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `item_id`: `['sometimes', 'uuid']`
  - `warehouse_id`: `['sometimes', 'uuid']`
  - `lot_id`: `['sometimes', 'uuid']`
  - `open_only`: `['sometimes', 'in:0,1,true,false']`
  - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\InventoryCostLayerResource`
  - `id`: `$layer->id`
  - `item_id`: `$layer->stock_item_id`
  - `warehouse_id`: `$layer->warehouse_id`
  - `lot_id`: `$layer->lot_id`
  - `source_type`: `$layer->source_type`
  - `received_at`: `$layer->received_at->toIso8601String()`
  - `original_quantity`: `Decimal::quantity((string) $layer->original_quantity)`
  - `remaining_quantity`: `Decimal::quantity((string) $layer->remaining_quantity)`
  - `unit_cost`: `Decimal::unitCost((string) $layer->unit_cost)`
  - `landed_cost_unit`: `Decimal::unitCost((string) $layer->landed_cost_unit)`
  - `effective_unit_cost`: `$layer->effectiveUnitCost()`
  - `currency`: `$layer->currency`
  - `receipt_id`: `$layer->receipt_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.valuation.view'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($param))`
  - Branch: `if ($request->boolean('open_only'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/valuation/items/{id}`

- **Route Name**: `inventory.valuation.items.update`
- **Action**: `Modules\Inventory\Http\Controllers\InventoryValuationConfigController@updateItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateItemValuationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `valuation_method`: `['sometimes', 'nullable', 'string', Rule::in(ValuationMethod::acceptedInputValues())]`
    - `standard_cost`: `['sometimes', 'numeric', 'min:0']`
    - `weight_kg`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `volume_m3`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `revalue_on_change`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\ValuationItemResource`
  - `id`: `$item->id`
  - `sku`: `$item->sku`
  - `name`: `$item->name`
  - `category_id`: `$item->category_id`
  - `valuation_method`: `$method['item_method']`
  - `category_method`: `$method['category_method']`
  - `effective_method`: `$method['effective_method']`
  - `source`: `$method['source']`
  - `standard_cost`: `Decimal::unitCost((string) $item->standard_cost)`
  - `moving_average_cost`: `Decimal::unitCost((string) $item->current_moving_average_cost)`
  - `weight_kg`: `$item->weight_kg !== null ? Decimal::round((string) $item->weight_kg, 3) : null`
  - `volume_m3`: `$item->volume_m3 !== null ? Decimal::round((string) $item->volume_m3, 4) : null`
  - `revaluation`: `$this->revaluation !== null ? ['id' => $this->revaluation->id, 'source_type' => $this->revaluation->source_type, 'total_inventory_delta' => Decimal::money((string) $this->revaluation->total_inventory_delta), 'total_cogs_delta' => Decimal::money((string) $this->revaluation->total_cogs_delta), 'journal_entry_id' => $this->revaluation->journal_entry_id, 'posting_date' => $this->revaluation->posting_date->toDateString()] : null`
  - `updated_at`: `$item->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.valuation.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/valuation/snapshot`

- **Route Name**: `inventory.valuation.snapshot`
- **Action**: `Modules\Inventory\Http\Controllers\StockValuationController@captureSnapshot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `stock_item_id`: `['required', 'uuid', $this->tenantExists('stock_items')]`
  - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
  - `valuation_method`: `['nullable', 'string', 'in:' . implode(',', ValuationMethod::acceptedInputValues())]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($snapshot, 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/valuation/summary`

- **Route Name**: `inventory.valuation.summary`
- **Action**: `Modules\Inventory\Http\Controllers\StockValuationController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `valuation_method`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('warehouses')]`
  - `valuation_method`: `['sometimes', 'nullable', 'string', 'in:' . implode(',', ValuationMethod::acceptedInputValues())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['valuation_method' => $requested ?? 'effective', 'warehouse_id' => $warehouseId, 'total_valuation' => (float) Decimal::money($totalValuation), 'items_count' => count($details), 'items' => $details])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses`

- **Route Name**: `inventory.warehouses.index`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `type`
  - `is_active`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\WarehouseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->warehouse_type`
  - `picking_strategy`: `$this->picking_strategy`
  - `is_virtual`: `(bool) $this->is_virtual`
  - `owner_contact_id`: `$this->owner_contact_id`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`
  - `manager_user_id`: `$this->manager_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `warehouse_type`: `$this->warehouse_type`
  - `legal_owner_type`: `$this->legal_owner_type`
  - `linked_partner_id`: `$this->linked_partner_id`
  - `company_entity_id`: `$this->company_entity_id`
  - `zones`: `$this->whenLoaded('zones')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Warehouse::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('type'))`
  - Branch: `if ($request->filled('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/warehouses`

- **Route Name**: `inventory.warehouses.store`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:50']`
    - `name`: `['required', 'string', 'max:255']`
    - `type`: `['required', 'string', 'in:standard,van,transit,quarantine,consignment,virtual']`
    - `picking_strategy`: `['nullable', Rule::enum(PickingStrategy::class)]`
    - `is_virtual`: `['nullable', 'boolean']`
    - `owner_contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `address`: `['nullable', 'string', 'max:255']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['nullable', 'string', 'max:2']`
    - `is_active`: `['nullable', 'boolean']`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `warehouse_type`: `['nullable', 'string', 'in:standard,transit,mobile_van,customer_consignment,vendor_consignment,subcontractor']`
    - `legal_owner_type`: `['nullable', 'string', 'in:company,vendor,customer']`
    - `linked_partner_id`: `['nullable', 'uuid']`
    - `company_entity_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\WarehouseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->warehouse_type`
  - `picking_strategy`: `$this->picking_strategy`
  - `is_virtual`: `(bool) $this->is_virtual`
  - `owner_contact_id`: `$this->owner_contact_id`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`
  - `manager_user_id`: `$this->manager_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `warehouse_type`: `$this->warehouse_type`
  - `legal_owner_type`: `$this->legal_owner_type`
  - `linked_partner_id`: `$this->linked_partner_id`
  - `company_entity_id`: `$this->company_entity_id`
  - `zones`: `$this->whenLoaded('zones')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Warehouse::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses/{id}/bins`

- **Route Name**: `inventory.warehouses.bins.index`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseStructureController@bins`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `zone_id`
  - `bin_type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $capacity->describe($bins)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses/{id}/capacity-summary`

- **Route Name**: `inventory.warehouses.capacity-summary`
- **Action**: `Modules\Inventory\Http\Controllers\LocationTopologyController@capacitySummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $topology->capacitySummary(Warehouse::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/warehouses/{id}/locations`

- **Route Name**: `inventory.warehouses.locations.store`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseLocationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreWarehouseLocationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `zone_code`: `['required', 'string', 'max:50']`
    - `zone_name`: `['nullable', 'string', 'max:100']`
    - `zone_type`: `['nullable', 'string', 'in:receiving,storage,picking,packing,shipping,quarantine,transit']`
    - `aisle_code`: `['required', 'string', 'max:50']`
    - `rack_code`: `['required', 'string', 'max:50']`
    - `bin_code`: `['required', 'string', 'max:50']`
    - `barcode`: `['required', 'string', 'max:100', Rule::unique('warehouse_bins', 'barcode')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `pick_sequence`: `['nullable', 'integer', 'min:0']`
    - `max_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `max_volume_cbm`: `['nullable', 'numeric', 'min:0']`
    - `max_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `bin_type`: `['nullable', 'string', Rule::in(WarehouseBin::BIN_TYPES)]`
    - `shelf_code`: `['nullable', 'string', 'max:50']`
    - `coord_x`: `['nullable', 'numeric']`
    - `coord_y`: `['nullable', 'numeric']`
    - `coord_z`: `['nullable', 'numeric']`
    - `length_cm`: `['nullable', 'numeric', 'gt:0']`
    - `width_cm`: `['nullable', 'numeric', 'gt:0']`
    - `height_cm`: `['nullable', 'numeric', 'gt:0']`
    - `allow_mixed_skus`: `['nullable', 'boolean']`
    - `allow_mixed_lots`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['id' => $bin->id, 'warehouse_id' => $warehouse->id, 'code' => $bin->code, 'barcode' => $bin->barcode, 'pick_sequence' => $bin->pick_sequence, 'bin_type' => $bin->bin_type, 'max_quantity' => $bin->max_quantity], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/warehouses/{id}/locations/bulk`

- **Route Name**: `inventory.warehouses.locations.bulk`
- **Action**: `Modules\Inventory\Http\Controllers\LocationTopologyController@bulk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\BulkGenerateLocationsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `zone_code`: `['required', 'string', 'max:50']`
    - `zone_name`: `['nullable', 'string', 'max:100']`
    - `zone_type`: `['nullable', 'string', 'in:receiving,storage,picking,packing,shipping,quarantine,transit,bulk,cold,hazmat,high_value']`
    - `aisles`: `['required', 'integer', 'min:1', 'max:' . LocationTopologyService::MAX_BULK_BINS]`
    - `racks`: `['required', 'integer', 'min:1', 'max:' . LocationTopologyService::MAX_BULK_BINS]`
    - `shelves`: `['required', 'integer', 'min:1', 'max:' . LocationTopologyService::MAX_BULK_BINS]`
    - `bins`: `['required', 'integer', 'min:1', 'max:' . LocationTopologyService::MAX_BULK_BINS]`
    - `max_weight_kg`: `['nullable', 'numeric', 'gt:0']`
    - `max_volume_cbm`: `['nullable', 'numeric', 'gt:0']`
    - `max_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `length_cm`: `['nullable', 'numeric', 'gt:0']`
    - `width_cm`: `['nullable', 'numeric', 'gt:0']`
    - `height_cm`: `['nullable', 'numeric', 'gt:0']`
    - `spacing`: `['nullable', 'numeric', 'gt:0']`
    - `storage_type`: `['nullable', 'string', 'in:' . implode(',', WarehouseBin::STORAGE_TYPES)]`
    - `min_temp_c`: `['nullable', 'numeric', 'between:-80,80']`
    - `max_temp_c`: `['nullable', 'numeric', 'between:-80,80', 'gte:min_temp_c']`
    - `is_hazmat_allowed`: `['nullable', 'boolean']`
    - `abc_velocity_class`: `['nullable', 'string', 'in:A,B,C']`
    - `max_handling_units`: `['nullable', 'integer', 'min:1', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => $e->getMessage(), 'errors' => ['aisles' => [$e->getMessage()]]], Response::HTTP_UNPROCESSABLE_ENTITY)`
- **Inline Response**: `response()->json(['created' => count($bins), 'data' => array_map(static fn(WarehouseBin $bin): array => ['id' => (string) $bin->id, 'full_path_code' => $bin->full_path_code, 'barcode' => $bin->barcode], array_slice($bins, 0, 50))], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'inventory.manage'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (StockRuleViolation)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses/{id}/tree`

- **Route Name**: `inventory.warehouses.tree`
- **Action**: `Modules\Inventory\Http\Controllers\LocationTopologyController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $topology->tree(Warehouse::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses/{id}/zones`

- **Route Name**: `inventory.warehouses.zones.index`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseStructureController@zones`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $zones->values()->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warehouses/{warehouse}`

- **Route Name**: `inventory.warehouses.show`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `warehouse`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\WarehouseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->warehouse_type`
  - `picking_strategy`: `$this->picking_strategy`
  - `is_virtual`: `(bool) $this->is_virtual`
  - `owner_contact_id`: `$this->owner_contact_id`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`
  - `manager_user_id`: `$this->manager_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `warehouse_type`: `$this->warehouse_type`
  - `legal_owner_type`: `$this->legal_owner_type`
  - `linked_partner_id`: `$this->linked_partner_id`
  - `company_entity_id`: `$this->company_entity_id`
  - `zones`: `$this->whenLoaded('zones')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $warehouse`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/inventory/warehouses/{warehouse}`

- **Route Name**: `inventory.warehouses.update`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `warehouse`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['sometimes', 'string', 'max:50']`
    - `name`: `['sometimes', 'string', 'max:255']`
    - `type`: `['sometimes', 'string', 'in:standard,van,transit,quarantine,consignment,virtual']`
    - `picking_strategy`: `['nullable', Rule::enum(PickingStrategy::class)]`
    - `is_virtual`: `['nullable', 'boolean']`
    - `owner_contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `address`: `['nullable', 'string', 'max:255']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `postal_code`: `['nullable', 'string', 'max:20']`
    - `country`: `['nullable', 'string', 'max:2']`
    - `is_active`: `['sometimes', 'boolean']`
    - `manager_user_id`: `['nullable', 'uuid']`
    - `warehouse_type`: `['sometimes', 'string', 'in:standard,transit,mobile_van,customer_consignment,vendor_consignment,subcontractor']`
    - `legal_owner_type`: `['sometimes', 'string', 'in:company,vendor,customer']`
    - `linked_partner_id`: `['nullable', 'uuid']`
    - `company_entity_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\WarehouseResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `type`: `$this->warehouse_type`
  - `picking_strategy`: `$this->picking_strategy`
  - `is_virtual`: `(bool) $this->is_virtual`
  - `owner_contact_id`: `$this->owner_contact_id`
  - `address`: `$this->address`
  - `city`: `$this->city`
  - `postal_code`: `$this->postal_code`
  - `country`: `$this->country`
  - `is_active`: `(bool) $this->is_active`
  - `manager_user_id`: `$this->manager_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `warehouse_type`: `$this->warehouse_type`
  - `legal_owner_type`: `$this->legal_owner_type`
  - `linked_partner_id`: `$this->linked_partner_id`
  - `company_entity_id`: `$this->company_entity_id`
  - `zones`: `$this->whenLoaded('zones')`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $warehouse`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/warehouses/{warehouse}`

- **Route Name**: `inventory.warehouses.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `warehouse`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $warehouse`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/warranties/lookup`

- **Route Name**: `inventory.warranties.lookup`
- **Action**: `Modules\Inventory\Http\Controllers\RepairOrderController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `serial_number`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->warrantyOf($serial, $repairs))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'item'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/waves`

- **Route Name**: `inventory.waves.index`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@waves`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $waves->map(static fn(PickWave $wave): array => self::wave($wave, false))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'pickLists'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/waves`

- **Route Name**: `inventory.waves.store`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@releaseWave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`
  - `staging_bin_id`
  - `sales_order_ids`
  - `assigned_picker_user_id`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ReleasePickWaveRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `staging_bin_id`: `['required', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `sales_order_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `sales_order_ids.*`: `['required', 'uuid', 'distinct', $this->tenantExists('sales_orders')]`
    - `assigned_picker_user_id`: `['nullable', 'uuid', 'exists:tenant_user,user_id']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::wave($wave, true), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/waves/{id}`

- **Route Name**: `inventory.waves.show`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@showWave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::wave(PickWave::query()->with('pickLists.lines')->findOrFail($id), true))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'pickLists.lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/waves/{id}/cancel`

- **Route Name**: `inventory.waves.cancel`
- **Action**: `Modules\Inventory\Http\Controllers\OutboundController@cancelWave`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(self::wave($waves->cancel(PickWave::query()->findOrFail($id)), true))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/weighbridge/readings`

- **Route Name**: `inventory.weighbridge.readings.store`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@storeReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `device_code`: `['required', 'string', 'max:50']`
  - `weight_kg`: `['required', 'numeric', 'min:0']`
  - `is_stable`: `['nullable', 'boolean']`
  - `read_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(WeighbridgeReading::create($validated + ['read_at' => now(), 'is_stable' => true]), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/weighbridge/readings/latest`

- **Route Name**: `inventory.weighbridge.readings.latest`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@latestReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `device_code`: `['required', 'string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(WeighbridgeReading::query()->where('device_code', $validated['device_code'])->orderByDesc('read_at')->firstOrFail())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/weighbridge/tickets`

- **Route Name**: `inventory.weighbridge.tickets.index`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@tickets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(WeighbridgeTicket::query()->when($request->filled('status'), static fn($query) => $query->where('status', $request->query('status')))->orderByDesc('first_weighed_at')->gridPaginate((int) $request->query('per_page', 25)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/weighbridge/tickets`

- **Route Name**: `inventory.weighbridge.tickets.store`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@open`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `weighbridge_vehicle_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WeighbridgeTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `weighbridge_vehicle_id`: `[$opening ? 'required' : 'nullable', 'uuid', $this->tenantExists('weighbridge_vehicles')]`
    - `direction`: `[$opening ? 'required' : 'nullable', 'string', 'in:inbound,outbound']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `weight_kg`: `['nullable', 'numeric', 'gt:0']`
    - `reading_id`: `['nullable', 'uuid', $this->tenantExists('weighbridge_readings')]`
    - `use_stored_tare`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($weighbridge->open($vehicle, $request->validated(), (string) auth()->id()), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/weighbridge/tickets/{id}/bill`

- **Route Name**: `inventory.weighbridge.tickets.bill`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@bill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\BillWeighbridgeTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_item_id`: `['required', 'uuid', $this->tenantExists('delivery_note_items')]`
    - `billing_uom`: `['required', 'string', 'in:kg,t,m3']`
    - `density_kg_m3`: `['required_if:billing_uom,m3', 'nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($weighbridge->bill(WeighbridgeTicket::findOrFail($id), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/weighbridge/tickets/{id}/second-weighing`

- **Route Name**: `inventory.weighbridge.tickets.second-weighing`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@secondWeighing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\WeighbridgeTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `weighbridge_vehicle_id`: `[$opening ? 'required' : 'nullable', 'uuid', $this->tenantExists('weighbridge_vehicles')]`
    - `direction`: `[$opening ? 'required' : 'nullable', 'string', 'in:inbound,outbound']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `weight_kg`: `['nullable', 'numeric', 'gt:0']`
    - `reading_id`: `['nullable', 'uuid', $this->tenantExists('weighbridge_readings')]`
    - `use_stored_tare`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($weighbridge->close(WeighbridgeTicket::findOrFail($id), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/weighbridge/vehicles`

- **Route Name**: `inventory.weighbridge.vehicles.index`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@vehicles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => WeighbridgeVehicle::query()->orderBy('license_plate')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/weighbridge/vehicles`

- **Route Name**: `inventory.weighbridge.vehicles.store`
- **Action**: `Modules\Inventory\Http\Controllers\WeighbridgeController@storeVehicle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `license_plate`: `['required', 'string', 'max:30', Rule::unique('weighbridge_vehicles', 'license_plate')->where('tenant_id', $tenantId)]`
  - `card_number`: `['nullable', 'string', 'max:50']`
  - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
  - `stored_tare_kg`: `['nullable', 'numeric', 'gt:0']`
  - `tare_recorded_on`: `['nullable', 'date']`
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(WeighbridgeVehicle::create($validated), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/inventory/zones/{id}`

- **Route Name**: `inventory.zones.update`
- **Action**: `Modules\Inventory\Http\Controllers\WarehouseStructureController@updateZone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\UpdateWarehouseZoneRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:100']`
    - `zone_type`: `['sometimes', 'string', Rule::in(self::ZONE_TYPES)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(self::zone($zone->fresh() ?? $zone))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/product-charges`

- **Route Name**: `invoicing.product-charges.index`
- **Action**: `Modules\Inventory\Http\Controllers\ProductChargeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ProductChargeType::query()->with('rates')->orderBy('code')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rates'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/product-charges`

- **Route Name**: `invoicing.product-charges.store`
- **Action**: `Modules\Inventory\Http\Controllers\ProductChargeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:50', Rule::unique('product_charge_types', 'code')->where('tenant_id', $this->tenantContext->getTenantId())]`
  - `name`: `['required', 'string', 'max:150']`
  - `calculation_basis`: `['required', Rule::in(ProductChargeType::BASES)]`
  - `revenue_account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(ProductChargeType::create($validated), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/product-charges/preview`

- **Route Name**: `invoicing.product-charges.preview`
- **Action**: `Modules\Inventory\Http\Controllers\ProductChargeController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['required', 'date']`
  - `currency`: `['required', 'string', 'size:3']`
  - `lines`: `['required', 'array', 'min:1']`
  - `lines.*.product_id`: `['nullable', 'uuid']`
  - `lines.*.quantity`: `['required', 'numeric']`
  - `lines.*.unit_price`: `['required', 'numeric']`
  - `lines.*.tax_rate`: `['required', 'numeric']`
  - `lines.*.discount_percentage`: `['nullable', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['lines' => $calculator->linesFor($validated['lines'], $validated['date'], $validated['currency'], (string) $this->tenantContext->getTenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/product-charges/{id}/products`

- **Route Name**: `invoicing.product-charges.products.store`
- **Action**: `Modules\Inventory\Http\Controllers\ProductChargeController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `product_id`: `['required', 'uuid', $this->tenantExists('products')]`
  - `quantity_per_unit`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($assignment, 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/product-charges/{id}/rates`

- **Route Name**: `invoicing.product-charges.rates.store`
- **Action**: `Modules\Inventory\Http\Controllers\ProductChargeController@storeRate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `rate`: `['required', 'numeric', 'min:0']`
  - `currency`: `['required', 'string', 'size:3']`
  - `valid_from`: `['required', 'date']`
  - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'The period overlaps another rate of this charge.'], 422)`
- **Inline Response**: `response()->json(ProductChargeRate::create($validated + ['product_charge_type_id' => $type->id]), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($overlaps)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/movement-requests/{token}`

- **Route Name**: `portal.movement-requests.index`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerPortalStockController@requests`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => PortalMovementRequest::query()->where('contact_id', $access->contact_id)->orderByDesc('created_at')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/movement-requests/{token}`

- **Route Name**: `portal.movement-requests.store`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerPortalStockController@storeRequest`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `stock_item_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->where('owner_contact_id', $access->contact_id)]`
  - `stock_item_id`: `['required', 'uuid', Rule::exists('stock_items', 'id')->where('tenant_id', $tenantId)]`
  - `lot_id`: `['nullable', 'uuid', Rule::exists('stock_lots', 'id')->where('tenant_id', $tenantId)->where('stock_item_id', $request->input('stock_item_id'))]`
  - `request_type`: `['required', 'string', 'in:withdrawal,return,transfer']`
  - `quantity`: `['required', 'numeric', 'gt:0']`
  - `requested_date`: `['nullable', 'date', 'after_or_equal:today']`
  - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json($movementRequest, 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/stock-movements/{token}`

- **Route Name**: `portal.stock-movements`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerPortalStockController@movements`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => collect($movements->items())->map(static fn(StockMovement $movement): array => ['id' => $movement->id, 'executed_at' => $movement->executed_at?->toIso8601String(), 'direction' => in_array($movement->destination_location_id, $bins, true) ? in_array($movement->source_location_id, $bins, true) ? 'internal' : 'in' : 'out', 'sku' => $movement->item?->sku, 'name' => $movement->item?->name, 'lot_number' => $movement->lot?->lot_number, 'quantity' => (string) $movement->quantity]), 'meta' => ['current_page' => $movements->currentPage(), 'last_page' => $movements->lastPage()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/stock/{token}`

- **Route Name**: `portal.stock`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerPortalStockController@stock`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['data' => $lines])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['item', 'lot', 'bin.rack.aisle.zone']`
- **Service / Action Calls**: `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/shelf-life-rules`

- **Route Name**: `sales.shelf-life-rules.index`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `is_active`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Inventory\Http\Resources\CustomerShelfLifeRuleResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer->company_name ?? trim($this->customer->first_name . ' ' . $this->customer->last_name))`
  - `sales_channel`: `$this->sales_channel`
  - `stock_item_id`: `$this->stock_item_id`
  - `stock_item_name`: `$this->whenLoaded('item', fn() => $this->item?->name)`
  - `stock_item_category_id`: `$this->stock_item_category_id`
  - `stock_item_category_name`: `$this->whenLoaded('category', fn() => $this->category?->name)`
  - `min_residual_days`: `$this->min_residual_days`
  - `min_residual_percent`: `$this->min_residual_percent === null ? null : (float) $this->min_residual_percent`
  - `enforcement_mode`: `$this->enforcement_mode`
  - `reference_date_type`: `$this->reference_date_type`
  - `priority`: `$this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `specificity_tier`: `$this->tier()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Branch: `if ($request->filled('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/shelf-life-rules`

- **Route Name**: `sales.shelf-life-rules.store`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreCustomerShelfLifeRuleRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts'), 'required_without:sales_channel']`
    - `sales_channel`: `['nullable', Rule::enum(ShelfLifeSalesChannel::class), 'required_without:customer_id']`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `stock_item_category_id`: `['nullable', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `min_residual_days`: `['nullable', 'integer', 'min:0', 'max:36500', 'required_without:min_residual_percent']`
    - `min_residual_percent`: `['nullable', 'numeric', 'between:0,100', 'required_without:min_residual_days']`
    - `enforcement_mode`: `[$presence, Rule::enum(ShelfLifeEnforcementMode::class)]`
    - `reference_date_type`: `[$presence, Rule::enum(ShelfLifeReferenceDate::class)]`
    - `priority`: `['nullable', 'integer', 'between:-1000,1000']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\CustomerShelfLifeRuleResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer->company_name ?? trim($this->customer->first_name . ' ' . $this->customer->last_name))`
  - `sales_channel`: `$this->sales_channel`
  - `stock_item_id`: `$this->stock_item_id`
  - `stock_item_name`: `$this->whenLoaded('item', fn() => $this->item?->name)`
  - `stock_item_category_id`: `$this->stock_item_category_id`
  - `stock_item_category_name`: `$this->whenLoaded('category', fn() => $this->category?->name)`
  - `min_residual_days`: `$this->min_residual_days`
  - `min_residual_percent`: `$this->min_residual_percent === null ? null : (float) $this->min_residual_percent`
  - `enforcement_mode`: `$this->enforcement_mode`
  - `reference_date_type`: `$this->reference_date_type`
  - `priority`: `$this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `specificity_tier`: `$this->tier()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/shelf-life-rules/{id}`

- **Route Name**: `sales.shelf-life-rules.show`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Inventory\Http\Resources\CustomerShelfLifeRuleResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer->company_name ?? trim($this->customer->first_name . ' ' . $this->customer->last_name))`
  - `sales_channel`: `$this->sales_channel`
  - `stock_item_id`: `$this->stock_item_id`
  - `stock_item_name`: `$this->whenLoaded('item', fn() => $this->item?->name)`
  - `stock_item_category_id`: `$this->stock_item_category_id`
  - `stock_item_category_name`: `$this->whenLoaded('category', fn() => $this->category?->name)`
  - `min_residual_days`: `$this->min_residual_days`
  - `min_residual_percent`: `$this->min_residual_percent === null ? null : (float) $this->min_residual_percent`
  - `enforcement_mode`: `$this->enforcement_mode`
  - `reference_date_type`: `$this->reference_date_type`
  - `priority`: `$this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `specificity_tier`: `$this->tier()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/sales/shelf-life-rules/{id}`

- **Route Name**: `sales.shelf-life-rules.update`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\StoreCustomerShelfLifeRuleRequest`
  - `authorize()`: `return Gate::allows('inventory.manage');`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts'), 'required_without:sales_channel']`
    - `sales_channel`: `['nullable', Rule::enum(ShelfLifeSalesChannel::class), 'required_without:customer_id']`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantExists('stock_items')]`
    - `stock_item_category_id`: `['nullable', 'uuid', $this->tenantExists('stock_item_categories')]`
    - `min_residual_days`: `['nullable', 'integer', 'min:0', 'max:36500', 'required_without:min_residual_percent']`
    - `min_residual_percent`: `['nullable', 'numeric', 'between:0,100', 'required_without:min_residual_days']`
    - `enforcement_mode`: `[$presence, Rule::enum(ShelfLifeEnforcementMode::class)]`
    - `reference_date_type`: `[$presence, Rule::enum(ShelfLifeReferenceDate::class)]`
    - `priority`: `['nullable', 'integer', 'between:-1000,1000']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Inventory\Http\Resources\CustomerShelfLifeRuleResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$this->whenLoaded('customer', fn() => $this->customer->company_name ?? trim($this->customer->first_name . ' ' . $this->customer->last_name))`
  - `sales_channel`: `$this->sales_channel`
  - `stock_item_id`: `$this->stock_item_id`
  - `stock_item_name`: `$this->whenLoaded('item', fn() => $this->item?->name)`
  - `stock_item_category_id`: `$this->stock_item_category_id`
  - `stock_item_category_name`: `$this->whenLoaded('category', fn() => $this->category?->name)`
  - `min_residual_days`: `$this->min_residual_days`
  - `min_residual_percent`: `$this->min_residual_percent === null ? null : (float) $this->min_residual_percent`
  - `enforcement_mode`: `$this->enforcement_mode`
  - `reference_date_type`: `$this->reference_date_type`
  - `priority`: `$this->priority`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `specificity_tier`: `$this->tier()`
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

### `DELETE /api/v1/sales/shelf-life-rules/{id}`

- **Route Name**: `sales.shelf-life-rules.destroy`
- **Action**: `Modules\Inventory\Http\Controllers\CustomerShelfLifeRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/warehouse/picking/allocate-fefo`

- **Route Name**: `warehouse.picking.allocate-fefo`
- **Action**: `Modules\Inventory\Http\Controllers\FefoPickingController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\AllocateFefoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `mode`: `['nullable', Rule::in(['simulate', 'execute'])]`
    - `sales_order_id`: `['nullable', 'uuid', $this->tenantExists('sales_orders'), 'required_without_all:pick_list_id,items']`
    - `pick_list_id`: `['nullable', 'uuid', $this->tenantExists('stock_pick_lists'), 'required_without_all:sales_order_id,items']`
    - `items`: `['nullable', 'array', 'min:1', 'required_without_all:sales_order_id,pick_list_id']`
    - `items.*.stock_item_id`: `['required_with:items', 'uuid', $this->tenantExists('stock_items')]`
    - `items.*.quantity`: `['required_with:items', 'numeric', 'gt:0']`
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `sales_channel`: `['nullable', Rule::enum(ShelfLifeSalesChannel::class)]`
    - `reference_date`: `['nullable', 'date']`
    - `assigned_picker_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($allocation->allocate($request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/warehouse/picking/{pickList}/lines/{line}/confirm`

- **Route Name**: `warehouse.picking.lines.confirm`
- **Action**: `Modules\Inventory\Http\Controllers\FefoPickingController@confirmLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `pickList`, `line`
- **Query/Input Estratti**:
  - `quantity`
  - `destination_bin_id`
  - `override`
  - `sales_channel`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Inventory\Http\Requests\ConfirmFefoPickLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'min:0']`
    - `destination_bin_id`: `['nullable', 'uuid', $this->tenantExists('warehouse_bins')]`
    - `sales_channel`: `['nullable', Rule::enum(ShelfLifeSalesChannel::class)]`
    - `override`: `['nullable', 'array']`
    - `override.reason_code`: `['required_with:override', Rule::enum(OverrideReasonCode::class)]`
    - `override.justification_notes`: `['required_with:override', 'string', 'min:5', 'max:2000']`
    - `override.authorizer_id`: `['nullable', 'uuid']`
    - `override.authorizer_password`: `['nullable', 'string', 'max:255', 'required_with:override.authorizer_id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($confirmed->fresh())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

