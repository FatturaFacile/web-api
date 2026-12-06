# Modulo: MANUFACTURING

Totale endpoint: **131**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/manufacturing/boms` | `mfg.boms.index` | `Modules\Manufacturing\Http\Controllers\BomController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms` | `mfg.boms.store` | `Modules\Manufacturing\Http\Controllers\BomController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms/import` | `mfg.boms.import` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms/mass-replace` | `mfg.boms.mass_replace` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@massReplace` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms/revisions` | `mfg.boms.revisions` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@createOrRevise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}` | `mfg.boms.show` | `Modules\Manufacturing\Http\Controllers\BomController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/boms/{id}` | `mfg.boms.update` | `Modules\Manufacturing\Http\Controllers\BomController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms/{id}/activate` | `mfg.boms.activate` | `Modules\Manufacturing\Http\Controllers\BomController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/boms/{id}/co-products` | `mfg.boms.co_products` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@replaceCoProducts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}/cost-allocation` | `mfg.boms.cost_allocation` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@costAllocation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}/diff/{otherId}` | `mfg.boms.diff` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@diff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}/explode` | `mfg.boms.explode` | `Modules\Manufacturing\Http\Controllers\BomController@explode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}/explosion` | `mfg.boms.explosion` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@explosion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/boms/{id}/preferential-origin` | `mfg.boms.preferential_origin` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@preferentialOrigin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/boms/{id}/revise` | `mfg.boms.revise` | `Modules\Manufacturing\Http\Controllers\BomController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/cockpit` | `mfg.cockpit` | `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@cockpit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/edge/gateway-messages` | `mfg.edge.gateway_messages` | `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@ingestMessages` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1` |
| `GET|HEAD` | `/api/v1/manufacturing/edge/gateways` | `mfg.edge.gateways` | `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@gateways` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/edge/gateways` | `mfg.edge.gateways.store` | `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@storeGateway` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/edge/telemetry` | `mfg.edge.telemetry` | `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@ingest` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1` |
| `GET|HEAD` | `/api/v1/manufacturing/engineering-changes` | `mfg.ecos.index` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/engineering-changes` | `mfg.ecos.store` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/engineering-changes/{id}` | `mfg.ecos.show` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/engineering-changes/{id}/approve` | `mfg.ecos.approve` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/engineering-changes/{id}/implement` | `mfg.ecos.implement` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@implement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/engineering-changes/{id}/reject` | `mfg.ecos.reject` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/engineering-changes/{id}/submit` | `mfg.ecos.submit` | `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/items` | `mfg.items.index` | `Modules\Manufacturing\Http\Controllers\ItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/items` | `mfg.items.store` | `Modules\Manufacturing\Http\Controllers\ItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/items/{id}` | `mfg.items.show` | `Modules\Manufacturing\Http\Controllers\ItemController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/items/{id}` | `mfg.items.update` | `Modules\Manufacturing\Http\Controllers\ItemController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/items/{id}/cost-rollup` | `mfg.items.cost_rollup` | `Modules\Manufacturing\Http\Controllers\ItemController@costRollup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/items/{id}/implosion` | `mfg.items.implosion` | `Modules\Manufacturing\Http\Controllers\BomEngineeringController@implosion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/items/{id}/where-used` | `mfg.items.where_used` | `Modules\Manufacturing\Http\Controllers\ItemController@whereUsed` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/kpis` | `mfg.kpis` | `Modules\Manufacturing\Http\Controllers\ManufacturingKpiController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/machine-signal-maps` | `mfg.machine_signal_maps.index` | `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/machine-signal-maps` | `mfg.machine_signal_maps.store` | `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/machine-signal-maps/{id}` | `mfg.machine_signal_maps.update` | `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/machine-signal-maps/{id}` | `mfg.machine_signal_maps.destroy` | `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/machines` | `mfg.machines.index` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/machines` | `mfg.machines.store` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/machines/stream` | `mfg.machines.stream` | `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@machineStream` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/machines/{id}` | `mfg.machines.show` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/machines/{id}` | `mfg.machines.update` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/machines/{id}` | `mfg.machines.destroy` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/machines/{id}/telemetry-ping` | `mfg.machines.telemetry_ping` | `Modules\Manufacturing\Http\Controllers\MachineCenterController@telemetryPing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes-events` | `mfg.mes_events.store` | `Modules\Manufacturing\Http\Controllers\MesEventsController@store` | `api, Modules\Manufacturing\Http\Middleware\VerifyMesSignature` |
| `POST` | `/api/v1/manufacturing/mes-feedback/events` | `mfg.mes_feedback.events` | `Modules\Manufacturing\Http\Controllers\MesFeedbackController@store` | `api, Modules\Manufacturing\Http\Middleware\VerifyMesSignature` |
| `GET|HEAD` | `/api/v1/manufacturing/mes-sync/{resource}` | `mfg.mes_sync.index` | `Modules\Manufacturing\Http\Controllers\MesSyncController@index` | `api, Modules\Manufacturing\Http\Middleware\VerifyMesSignature` |
| `GET|HEAD` | `/api/v1/manufacturing/mes-sync/{resource}/manifest` | `mfg.mes_sync.manifest` | `Modules\Manufacturing\Http\Controllers\MesSyncController@manifest` | `api, Modules\Manufacturing\Http\Middleware\VerifyMesSignature` |
| `GET|HEAD` | `/api/v1/manufacturing/mes/board` | `mfg.mes.board` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/take-over` | `mfg.mes.take_over` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@takeOver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/close` | `mfg.mes.close` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/declarations` | `mfg.mes.declarations` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@declareProduction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/material-consumptions` | `mfg.mes.consumptions` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@consumeMaterial` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/resume` | `mfg.mes.resume` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@resume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/start-production` | `mfg.mes.start_production` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@startProduction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/start-setup` | `mfg.mes.start_setup` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@startSetup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mes/phases/{id}/suspend` | `mfg.mes.suspend` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mes/phases/{id}/traceability` | `mfg.mes.traceability` | `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@traceability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/forecasts` | `mfg.mrp.forecasts.index` | `Modules\Manufacturing\Http\Controllers\MrpController@forecasts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mrp/forecasts` | `mfg.mrp.forecasts.store` | `Modules\Manufacturing\Http\Controllers\MrpController@storeForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/mrp/forecasts/{id}` | `mfg.mrp.forecasts.destroy` | `Modules\Manufacturing\Http\Controllers\MrpController@destroyForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/planned-orders` | `mfg.mrp.planned_orders` | `Modules\Manufacturing\Http\Controllers\MrpController@plannedOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mrp/planned-orders/{id}/convert` | `mfg.mrp.planned_orders.convert` | `Modules\Manufacturing\Http\Controllers\MrpController@convertPlannedOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mrp/planned-orders/{id}/procurement-link` | `mfg.mrp.planned_orders.procurement_link` | `Modules\Manufacturing\Http\Controllers\MrpController@linkProcurement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mrp/planned-orders/{id}/reschedule` | `mfg.mrp.planned_orders.reschedule` | `Modules\Manufacturing\Http\Controllers\MrpController@reschedulePlannedOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/purchase-suggestions` | `mfg.mrp.purchase_suggestions` | `Modules\Manufacturing\Http\Controllers\MrpController@purchaseSuggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/runs` | `mfg.mrp.runs.index` | `Modules\Manufacturing\Http\Controllers\MrpController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/mrp/runs` | `mfg.mrp.runs.store` | `Modules\Manufacturing\Http\Controllers\MrpController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/runs/{id}` | `mfg.mrp.runs.show` | `Modules\Manufacturing\Http\Controllers\MrpController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/mrp/shortages` | `mfg.mrp.shortages` | `Modules\Manufacturing\Http\Controllers\MrpController@shortages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/oee/logs` | `mfg.oee.logs.store` | `Modules\Manufacturing\Http\Controllers\OeeController@storeLog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/oee/summary` | `mfg.oee.summary` | `Modules\Manufacturing\Http\Controllers\OeeController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/oee/timeseries` | `mfg.oee.timeseries` | `Modules\Manufacturing\Http\Controllers\OeeController@timeseries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders` | `mfg.production_orders.index` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders` | `mfg.production_orders.store` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders/{id}` | `mfg.production_orders.show` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/cancel` | `mfg.production_orders.cancel` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/close` | `mfg.production_orders.close` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/complete` | `mfg.production_orders.complete` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders/{id}/cost-rollup` | `mfg.production_orders.cost_rollup` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@costs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders/{id}/genealogy` | `mfg.production_orders.genealogy` | `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@genealogy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/issues` | `mfg.production_orders.issues` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/operations/{operationId}/confirmations` | `mfg.production_orders.confirmations` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders/{id}/output-label` | `mfg.production_orders.output_label` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@outputLabel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/receipts` | `mfg.production_orders.receipts` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/release` | `mfg.production_orders.release` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/reschedule` | `mfg.production_orders.reschedule` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@reschedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/start` | `mfg.production_orders.start` | `Modules\Manufacturing\Http\Controllers\ProductionOrderController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/production-orders/{id}/subcontract-orders` | `mfg.production_orders.subcontract` | `Modules\Manufacturing\Http\Controllers\SubcontractController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/production-orders/{id}/transactions` | `mfg.production_orders.transactions` | `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/quality/inspections` | `mfg.quality.inspections` | `Modules\Manufacturing\Http\Controllers\QualityController@inspections` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/quality/inspections` | `mfg.quality.record_inspection` | `Modules\Manufacturing\Http\Controllers\QualityController@recordInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/quality/non-conformances` | `mfg.quality.non_conformances` | `Modules\Manufacturing\Http\Controllers\QualityController@nonConformances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/quality/non-conformances` | `mfg.quality.non_conformances.store` | `Modules\Manufacturing\Http\Controllers\QualityController@storeNonConformance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/quality/non-conformances/{id}/resolve` | `mfg.quality.non_conformances.resolve` | `Modules\Manufacturing\Http\Controllers\QualityController@resolveNonConformance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/quality/plans` | `mfg.quality.plans` | `Modules\Manufacturing\Http\Controllers\QualityController@plans` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/quality/plans` | `mfg.quality.plans.store` | `Modules\Manufacturing\Http\Controllers\QualityController@storePlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/routings` | `mfg.routings.index` | `Modules\Manufacturing\Http\Controllers\RoutingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/routings` | `mfg.routings.store` | `Modules\Manufacturing\Http\Controllers\RoutingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/routings/{id}` | `mfg.routings.show` | `Modules\Manufacturing\Http\Controllers\RoutingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/routings/{id}` | `mfg.routings.update` | `Modules\Manufacturing\Http\Controllers\RoutingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/routings/{id}` | `mfg.routings.destroy` | `Modules\Manufacturing\Http\Controllers\RoutingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/routings/{id}/calculate-lead-time-and-cost` | `mfg.routings.calculate` | `Modules\Manufacturing\Http\Controllers\RoutingController@calculate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/routings/{id}/clone-revision` | `mfg.routings.clone_revision` | `Modules\Manufacturing\Http\Controllers\RoutingController@cloneRevision` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/settings/accounting` | `mfg.settings.accounting` | `Modules\Manufacturing\Http\Controllers\ManufacturingSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/settings/accounting` | `mfg.settings.accounting.update` | `Modules\Manufacturing\Http\Controllers\ManufacturingSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/shop-floor/executions` | `mfg.shop_floor.executions` | `Modules\Manufacturing\Http\Controllers\ShopFloorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/shop-floor/executions` | `mfg.shop_floor.record_execution` | `Modules\Manufacturing\Http\Controllers\ShopFloorController@recordExecution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/shop-floor/executions/{id}/complete` | `mfg.shop_floor.complete_execution` | `Modules\Manufacturing\Http\Controllers\ShopFloorController@completeExecution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/shop-floor/executions/{id}/downtime` | `mfg.shop_floor.record_downtime` | `Modules\Manufacturing\Http\Controllers\ShopFloorController@recordDowntime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/subcontract-orders` | `mfg.subcontract_orders.index` | `Modules\Manufacturing\Http\Controllers\SubcontractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/subcontract-orders/{id}` | `mfg.subcontract_orders.show` | `Modules\Manufacturing\Http\Controllers\SubcontractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/subcontract-orders/{id}/cancel` | `mfg.subcontract_orders.cancel` | `Modules\Manufacturing\Http\Controllers\SubcontractController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/subcontract-orders/{id}/receive` | `mfg.subcontract_orders.receive` | `Modules\Manufacturing\Http\Controllers\SubcontractController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/work-centers` | `mfg.work_centers.index` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/work-centers` | `mfg.work_centers.store` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/work-centers/{id}` | `mfg.work_centers.show` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/work-centers/{id}` | `mfg.work_centers.update` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/work-centers/{id}` | `mfg.work_centers.destroy` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/work-centers/{id}/calendar` | `mfg.work_centers.calendar` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@setCalendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/work-centers/{id}/calendar-exceptions` | `mfg.work_centers.exceptions.store` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@storeException` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/work-centers/{id}/capacity` | `mfg.work_centers.capacity` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@capacity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/work-centers/{id}/hierarchy` | `mfg.work_centers.hierarchy` | `Modules\Manufacturing\Http\Controllers\WorkCenterController@hierarchy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/working-calendars` | `mfg.working_calendars.index` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `POST` | `/api/v1/manufacturing/working-calendars` | `mfg.working_calendars.store` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/working-calendars/{id}` | `mfg.working_calendars.show` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `PUT` | `/api/v1/manufacturing/working-calendars/{id}` | `mfg.working_calendars.update` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `DELETE` | `/api/v1/manufacturing/working-calendars/{id}` | `mfg.working_calendars.destroy` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |
| `GET|HEAD` | `/api/v1/manufacturing/working-calendars/{id}/preview-days` | `mfg.working_calendars.preview_days` | `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@previewDays` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/manufacturing/boms`

- **Route Name**: `mfg.boms.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mfg_item_id`
  - `status`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('mfg_item_id'))`
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms`

- **Route Name**: `mfg.boms.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateBomRequest`
  - **Regole**:
    - `mfg_item_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('mfg_items')]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:200']`
    - `bom_number`: `[$creating ? 'nullable' : 'prohibited', 'string', 'max:50']`
    - `revision`: `[$creating ? 'nullable' : 'prohibited', 'string', 'max:20']`
    - `bom_type`: `['nullable', 'string', 'in:standard,phantom,engineering,process_formula,disassembly']`
    - `base_quantity`: `['nullable', ...self::PositiveQuantity]`
    - `uom`: `['nullable', 'string', 'max:20']`
    - `effective_from`: `['nullable', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `components`: `[$creating ? 'required' : 'sometimes', 'array', 'min:1', 'max:500']`
    - `components.*.component_item_id`: `['required', 'uuid', 'distinct', $this->tenantOwns('mfg_items')]`
    - `components.*.quantity_per`: `['required', ...self::PositiveQuantity]`
    - `components.*.sequence`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `components.*.scrap_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:999']`
    - `components.*.yield_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'max:100']`
    - `components.*.is_phantom`: `['nullable', 'boolean']`
    - `components.*.issue_method`: `['nullable', 'string', 'in:manual,backflush,backflush_order_close']`
    - `components.*.operation_sequence`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `components.*.fixed_scrap_quantity`: `['nullable', ...self::Quantity]`
    - `components.*.substitute_item_ids`: `['nullable', 'array', 'max:10']`
    - `components.*.substitute_item_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_items')]`
    - `components.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->boms->createBom()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms/import`

- **Route Name**: `mfg.boms.import`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ImportBomRequest`
  - **Regole**:
    - `product_code`: `['required', 'string', 'max:50']`
    - `name`: `['required_if:dry_run,false', 'nullable', 'string', 'max:200']`
    - `dry_run`: `['required', 'boolean']`
    - `rows`: `['required', 'array', 'min:1', 'max:2000']`
    - `rows.*.item_code`: `['nullable', 'string', 'max:50']`
    - `rows.*.quantity_per`: `['nullable', 'string', 'max:30']`
    - `rows.*.uom`: `['nullable', 'string', 'max:20']`
    - `rows.*.scrap_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:999']`
    - `rows.*.yield_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'max:100']`
    - `rows.*.fixed_scrap_quantity`: `['nullable', ...self::Quantity]`
    - `rows.*.operation_sequence`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `rows.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->imports->dryRun()`, `$this->revisions->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((bool) $data['dry_run'])`
  - Branch: `if (!$report['valid'] || $report['product_item_id'] === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms/mass-replace`

- **Route Name**: `mfg.boms.mass_replace`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@massReplace`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MassReplaceComponentRequest`
  - **Regole**:
    - `obsolete_item_id`: `['required', 'uuid', $this->tenantOwns('mfg_items')]`
    - `substitute_item_id`: `['required', 'uuid', 'different:obsolete_item_id', $this->tenantOwns('mfg_items')]`
    - `reason`: `['required', 'string', 'max:1000']`
    - `effective_from`: `['nullable', 'date']`
    - `dry_run`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->massReplace->replace($this->tenantId(), (string) $data['obsolete_item_id'], (string) $data['substitute_item_id'], (string) $data['reason'], $data['effective_from'] ?? null, (bool) ($data['dry_run'] ?? false), $this->actor($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->massReplace->affected()`, `$this->massReplace->replace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms/revisions`

- **Route Name**: `mfg.boms.revisions`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@createOrRevise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateOrReviseBomWithEcoRequest`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $source`
- **Service / Action Calls**: `$this->revisions->revise()`, `$this->revisions->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['source_bom_id']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}`

- **Route Name**: `mfg.boms.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'components.componentItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/boms/{id}`

- **Route Name**: `mfg.boms.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateBomRequest`
  - **Regole**:
    - `mfg_item_id`: `[$creating ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('mfg_items')]`
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'max:200']`
    - `bom_number`: `[$creating ? 'nullable' : 'prohibited', 'string', 'max:50']`
    - `revision`: `[$creating ? 'nullable' : 'prohibited', 'string', 'max:20']`
    - `bom_type`: `['nullable', 'string', 'in:standard,phantom,engineering,process_formula,disassembly']`
    - `base_quantity`: `['nullable', ...self::PositiveQuantity]`
    - `uom`: `['nullable', 'string', 'max:20']`
    - `effective_from`: `['nullable', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `components`: `[$creating ? 'required' : 'sometimes', 'array', 'min:1', 'max:500']`
    - `components.*.component_item_id`: `['required', 'uuid', 'distinct', $this->tenantOwns('mfg_items')]`
    - `components.*.quantity_per`: `['required', ...self::PositiveQuantity]`
    - `components.*.sequence`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `components.*.scrap_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:999']`
    - `components.*.yield_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'max:100']`
    - `components.*.is_phantom`: `['nullable', 'boolean']`
    - `components.*.issue_method`: `['nullable', 'string', 'in:manual,backflush,backflush_order_close']`
    - `components.*.operation_sequence`: `['nullable', 'integer', 'min:1', 'max:99999']`
    - `components.*.fixed_scrap_quantity`: `['nullable', ...self::Quantity]`
    - `components.*.substitute_item_ids`: `['nullable', 'array', 'max:10']`
    - `components.*.substitute_item_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_items')]`
    - `components.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $bom`
- **Service / Action Calls**: `$this->boms->updateDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms/{id}/activate`

- **Route Name**: `mfg.boms.activate`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'activate', $bom`
- **Service / Action Calls**: `$this->boms->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/boms/{id}/co-products`

- **Route Name**: `mfg.boms.co_products`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@replaceCoProducts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReplaceCoProductsRequest`
  - **Regole**:
    - `co_products`: `['present', 'array', 'max:20']`
    - `co_products.*.product_item_id`: `['required', 'uuid', 'distinct', $this->tenantOwns('mfg_items')]`
    - `co_products.*.product_type`: `['nullable', 'string', 'in:co_product,by_product']`
    - `co_products.*.output_ratio_qty`: `['required', ...self::PositiveQuantity]`
    - `co_products.*.cost_allocation_percentage`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $bom`
- **Service / Action Calls**: `$this->coProducts->replace()`, `$this->coProducts->allocation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}/cost-allocation`

- **Route Name**: `mfg.boms.cost_allocation`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@costAllocation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->coProducts->allocation($this->owned(MfgBom::class, $id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->coProducts->allocation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}/diff/{otherId}`

- **Route Name**: `mfg.boms.diff`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@diff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `otherId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json($this->diffs->between($this->owned(MfgBom::class, $id), $this->owned(MfgBom::class, $otherId)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->diffs->between()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}/explode`

- **Route Name**: `mfg.boms.explode`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@explode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `quantity`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:99999999999']`
  - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['bom_id' => $bom->id, 'quantity' => $quantity, 'data' => $this->boms->explodeBom($bom, $quantity, $input['date'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->boms->explodeBom()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}/explosion`

- **Route Name**: `mfg.boms.explosion`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@explosion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\BomAnalysisRequest`
  - **Regole**:
    - `quantity`: `['nullable', ...self::PositiveQuantity]`
    - `date`: `['nullable', 'date']`
    - `multi_level`: `['nullable', 'boolean']`
    - `flatten_phantoms`: `['nullable', 'boolean']`
    - `threshold_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->explosion->explode($bom, (string) ($input['quantity'] ?? '1'), $input['date'] ?? null, (bool) ($input['multi_level'] ?? true), (bool) ($input['flatten_phantoms'] ?? true)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->explosion->explode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/boms/{id}/preferential-origin`

- **Route Name**: `mfg.boms.preferential_origin`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@preferentialOrigin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\BomAnalysisRequest`
  - **Regole**:
    - `quantity`: `['nullable', ...self::PositiveQuantity]`
    - `date`: `['nullable', 'date']`
    - `multi_level`: `['nullable', 'boolean']`
    - `flatten_phantoms`: `['nullable', 'boolean']`
    - `threshold_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->origin->evaluate($this->owned(MfgBom::class, $id), $input['date'] ?? null, isset($input['threshold_percentage']) ? (string) $input['threshold_percentage'] : null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->origin->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/boms/{id}/revise`

- **Route Name**: `mfg.boms.revise`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReviseBomRequest`
  - **Regole**:
    - `new_revision`: `['nullable', 'string', 'max:20']`
    - `reason`: `['required', 'string', 'max:1000']`
    - `effective_from`: `['nullable', 'date']`
    - `components`: `['nullable', 'array', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $bom`
- **Service / Action Calls**: `$this->boms->reviseBom()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/cockpit`

- **Route Name**: `mfg.cockpit`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@cockpit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `window_days` (default: `'30'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->cockpit->overview($this->tenantId(), $days)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cockpit->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/edge/gateway-messages`

- **Route Name**: `mfg.edge.gateway_messages`
- **Action**: `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@ingestMessages`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\IngestGatewayMessagesRequest`
  - `authorize()`: `$this->gateway = app(EdgeTelemetryService::class)->authenticate($this->header('X-Gateway-Id'), $this->header('X-Signature'), $this->getContent());
return $this->gateway instanceof MfgEdgeGateway;`
  - **Regole**:
    - `protocol`: `['required', 'string', Rule::in(MfgMachineSignalMap::Protocols)]`
    - `messages`: `['required', 'array', 'min:1', 'max:500']`
    - `messages.*`: `['required', 'array']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->context->runWithTenant()`, `$this->messages->ingest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/edge/gateways`

- **Route Name**: `mfg.edge.gateways`
- **Action**: `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@gateways`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => MfgEdgeGateway::query()->where('tenant_id', $this->tenantId())->orderBy('name')->get(['id', 'name', 'is_active', 'last_seen_at'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/edge/gateways`

- **Route Name**: `mfg.edge.gateways.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@storeGateway`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreEdgeGatewayRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['id' => $gateway->id, 'name' => $gateway->name, 'secret' => $secret]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/edge/telemetry`

- **Route Name**: `mfg.edge.telemetry`
- **Action**: `Modules\Manufacturing\Http\Controllers\EdgeTelemetryController@ingest`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\IngestEdgeTelemetryRequest`
  - `authorize()`: `$this->gateway = app(EdgeTelemetryService::class)->authenticate($this->header('X-Gateway-Id'), $this->header('X-Signature'), $this->getContent());
return $this->gateway instanceof MfgEdgeGateway;`
  - **Regole**:
    - `events`: `['required', 'array', 'min:1', 'max:500']`
    - `events.*.event_uuid`: `['required', 'uuid']`
    - `events.*.machine_id`: `['required', 'uuid']`
    - `events.*.state`: `['required', 'string', 'in:' . implode(',', MfgMachineStateEvent::States)]`
    - `events.*.occurred_at`: `['required', 'date']`
    - `events.*.payload`: `['nullable', 'array']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->context->runWithTenant()`, `$this->telemetry->ingest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/engineering-changes`

- **Route Name**: `mfg.ecos.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/engineering-changes`

- **Route Name**: `mfg.ecos.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateEcoRequest`
  - **Regole**:
    - `bom_id`: `['required', 'uuid', $this->tenantOwns('mfg_boms')]`
    - `title`: `['required', 'string', 'max:200']`
    - `reason`: `['required', 'string', 'max:5000']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `change_type`: `['nullable', 'string', 'in:bom_change,component_substitution,quantity_change']`
    - `effective_date`: `['nullable', 'date', 'after_or_equal:today']`
    - `new_revision`: `['nullable', 'string', 'max:20']`
    - `components`: `['required', 'array', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->changes->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/engineering-changes/{id}`

- **Route Name**: `mfg.ecos.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/engineering-changes/{id}/approve`

- **Route Name**: `mfg.ecos.approve`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $eco`
- **Service / Action Calls**: `$this->changes->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/engineering-changes/{id}/implement`

- **Route Name**: `mfg.ecos.implement`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@implement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'implement', $eco`
- **Service / Action Calls**: `$this->changes->implement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/engineering-changes/{id}/reject`

- **Route Name**: `mfg.ecos.reject`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decide', $eco`
- **Service / Action Calls**: `$this->changes->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/engineering-changes/{id}/submit`

- **Route Name**: `mfg.ecos.submit`
- **Action**: `Modules\Manufacturing\Http\Controllers\EngineeringChangeController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgEngineeringChangeOrderResource`
  - `id`: `$this->id`
  - `eco_number`: `$this->eco_number`
  - `title`: `$this->title`
  - `reason`: `$this->reason`
  - `description`: `$this->description`
  - `change_type`: `$this->change_type`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `resulting_bom_id`: `$this->resulting_bom_id`
  - `effective_date`: `$this->effective_date?->toDateString()`
  - `requested_by`: `$this->requested_by`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejected_by`: `$this->rejected_by`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `implemented_at`: `$this->implemented_at?->toIso8601String()`
  - `change_payload`: `$this->change_payload`
  - `diff_payload`: `$this->diff_payload`
  - `approval_workflow_id`: `$this->approval_workflow_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'submit', $eco`
- **Service / Action Calls**: `$this->changes->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/items`

- **Route Name**: `mfg.items.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`
  - `item_type`
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgItemResource`
  - `id`: `$this->id`
  - `item_code`: `$this->item_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `item_type`: `$this->item_type`
  - `procurement_type`: `$this->procurementType()`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `default_bom_id`: `$this->default_bom_id`
  - `default_routing_id`: `$this->default_routing_id`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `uom`: `$this->uom`
  - `standard_cost`: `$this->standard_cost`
  - `standard_material_cost`: `$this->standard_material_cost`
  - `standard_labor_cost`: `$this->standard_labor_cost`
  - `standard_overhead_cost`: `$this->standard_overhead_cost`
  - `standard_subcontract_cost`: `$this->standard_subcontract_cost`
  - `standard_cost_rolled_up_at`: `$this->standard_cost_rolled_up_at?->toIso8601String()`
  - `safety_stock`: `$this->safety_stock`
  - `min_lot_size`: `$this->min_lot_size`
  - `max_lot_size`: `$this->max_lot_size`
  - `lot_size_multiple`: `$this->lot_size_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `origin_status`: `$this->origin_status`
  - `exw_price`: `$this->exw_price`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('search'))`
  - Branch: `if ($request->filled('item_type'))`
  - Branch: `if ($request->has('active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/items`

- **Route Name**: `mfg.items.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreItemRequest`
  - **Regole**:
    - `item_code`: `['required', 'string', 'max:50', Rule::unique('mfg_items', 'item_code')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `item_type`: `['required', 'string', 'in:raw_material,subassembly,finished_good,phantom']`
    - `procurement_type`: `['nullable', 'string', 'in:make,buy,subcontract']`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantOwns('stock_items')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantOwns('products')]`
    - `default_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `uom`: `['nullable', 'string', 'max:20']`
    - `standard_cost`: `['nullable', ...self::Amount]`
    - `safety_stock`: `['nullable', ...self::Quantity]`
    - `min_lot_size`: `['nullable', ...self::Quantity]`
    - `max_lot_size`: `['nullable', ...self::PositiveQuantity, 'gte:min_lot_size']`
    - `lot_size_multiple`: `['nullable', ...self::Quantity]`
    - `lead_time_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `origin_status`: `['nullable', 'string', 'in:originating,non_originating']`
    - `exw_price`: `['sometimes', ...self::Amount]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgItemResource`
  - `id`: `$this->id`
  - `item_code`: `$this->item_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `item_type`: `$this->item_type`
  - `procurement_type`: `$this->procurementType()`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `default_bom_id`: `$this->default_bom_id`
  - `default_routing_id`: `$this->default_routing_id`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `uom`: `$this->uom`
  - `standard_cost`: `$this->standard_cost`
  - `standard_material_cost`: `$this->standard_material_cost`
  - `standard_labor_cost`: `$this->standard_labor_cost`
  - `standard_overhead_cost`: `$this->standard_overhead_cost`
  - `standard_subcontract_cost`: `$this->standard_subcontract_cost`
  - `standard_cost_rolled_up_at`: `$this->standard_cost_rolled_up_at?->toIso8601String()`
  - `safety_stock`: `$this->safety_stock`
  - `min_lot_size`: `$this->min_lot_size`
  - `max_lot_size`: `$this->max_lot_size`
  - `lot_size_multiple`: `$this->lot_size_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `origin_status`: `$this->origin_status`
  - `exw_price`: `$this->exw_price`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->masterData->createItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/items/{id}`

- **Route Name**: `mfg.items.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgItemResource`
  - `id`: `$this->id`
  - `item_code`: `$this->item_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `item_type`: `$this->item_type`
  - `procurement_type`: `$this->procurementType()`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `default_bom_id`: `$this->default_bom_id`
  - `default_routing_id`: `$this->default_routing_id`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `uom`: `$this->uom`
  - `standard_cost`: `$this->standard_cost`
  - `standard_material_cost`: `$this->standard_material_cost`
  - `standard_labor_cost`: `$this->standard_labor_cost`
  - `standard_overhead_cost`: `$this->standard_overhead_cost`
  - `standard_subcontract_cost`: `$this->standard_subcontract_cost`
  - `standard_cost_rolled_up_at`: `$this->standard_cost_rolled_up_at?->toIso8601String()`
  - `safety_stock`: `$this->safety_stock`
  - `min_lot_size`: `$this->min_lot_size`
  - `max_lot_size`: `$this->max_lot_size`
  - `lot_size_multiple`: `$this->lot_size_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `origin_status`: `$this->origin_status`
  - `exw_price`: `$this->exw_price`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/items/{id}`

- **Route Name**: `mfg.items.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\UpdateItemRequest`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `item_type`: `['sometimes', 'string', 'in:raw_material,subassembly,finished_good,phantom']`
    - `procurement_type`: `['nullable', 'string', 'in:make,buy,subcontract']`
    - `stock_item_id`: `['nullable', 'uuid', $this->tenantOwns('stock_items')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantOwns('products')]`
    - `default_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `standard_cost`: `['sometimes', ...self::Amount]`
    - `safety_stock`: `['sometimes', ...self::Quantity]`
    - `min_lot_size`: `['sometimes', ...self::Quantity]`
    - `max_lot_size`: `['nullable', ...self::PositiveQuantity]`
    - `lot_size_multiple`: `['nullable', ...self::Quantity]`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `origin_status`: `['sometimes', 'string', 'in:originating,non_originating']`
    - `exw_price`: `['sometimes', ...self::Amount]`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgItemResource`
  - `id`: `$this->id`
  - `item_code`: `$this->item_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `item_type`: `$this->item_type`
  - `procurement_type`: `$this->procurementType()`
  - `stock_item_id`: `$this->stock_item_id`
  - `product_id`: `$this->product_id`
  - `default_bom_id`: `$this->default_bom_id`
  - `default_routing_id`: `$this->default_routing_id`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `uom`: `$this->uom`
  - `standard_cost`: `$this->standard_cost`
  - `standard_material_cost`: `$this->standard_material_cost`
  - `standard_labor_cost`: `$this->standard_labor_cost`
  - `standard_overhead_cost`: `$this->standard_overhead_cost`
  - `standard_subcontract_cost`: `$this->standard_subcontract_cost`
  - `standard_cost_rolled_up_at`: `$this->standard_cost_rolled_up_at?->toIso8601String()`
  - `safety_stock`: `$this->safety_stock`
  - `min_lot_size`: `$this->min_lot_size`
  - `max_lot_size`: `$this->max_lot_size`
  - `lot_size_multiple`: `$this->lot_size_multiple`
  - `lead_time_days`: `$this->lead_time_days`
  - `origin_status`: `$this->origin_status`
  - `exw_price`: `$this->exw_price`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->masterData->updateItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/items/{id}/cost-rollup`

- **Route Name**: `mfg.items.cost_rollup`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@costRollup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->costs->rollup($this->owned(MfgItem::class, $id), $date)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->costs->rollup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/items/{id}/implosion`

- **Route Name**: `mfg.items.implosion`
- **Action**: `Modules\Manufacturing\Http\Controllers\BomEngineeringController@implosion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\BomAnalysisRequest`
  - **Regole**:
    - `quantity`: `['nullable', ...self::PositiveQuantity]`
    - `date`: `['nullable', 'date']`
    - `multi_level`: `['nullable', 'boolean']`
    - `flatten_phantoms`: `['nullable', 'boolean']`
    - `threshold_percentage`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($this->whereUsed->implode($item, $request->validated()['date'] ?? null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->whereUsed->implode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/items/{id}/where-used`

- **Route Name**: `mfg.items.where_used`
- **Action**: `Modules\Manufacturing\Http\Controllers\ItemController@whereUsed`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgBomResource`
  - `id`: `$this->id`
  - `bom_number`: `$this->bom_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `version`: `$this->version`
  - `bom_type`: `$this->bom_type`
  - `status`: `$this->status`
  - `base_quantity`: `$this->base_quantity`
  - `uom`: `$this->uom`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `supersedes_bom_id`: `$this->supersedes_bom_id`
  - `engineering_change_order_id`: `$this->engineering_change_order_id`
  - `notes`: `$this->notes`
  - `components_count`: `$this->whenCounted('components')`
  - `components`: `$this->whenLoaded('components', fn() => $this->components->map(static fn(MfgBomComponent $component): array => ['id' => $component->id, 'component_item_id' => $component->component_item_id, 'component_item_code' => $component->componentItem?->item_code, 'sequence' => $component->sequence, 'quantity_per' => $component->quantity_per, 'uom' => $component->uom, 'scrap_percentage' => $component->scrap_percentage, 'yield_percentage' => $component->yield_percentage, 'is_phantom' => $component->is_phantom, 'issue_method' => $component->issue_method, 'operation_sequence' => $component->operation_sequence, 'fixed_scrap_quantity' => $component->fixed_scrap_quantity, 'substitute_item_ids' => $component->substitute_item_ids ?? [], 'notes' => $component->notes])->values()->all())`
  - `co_products`: `$this->whenLoaded('coProducts', fn() => $this->coProducts->map(static fn(MfgBomCoProduct $line): array => ['id' => $line->id, 'product_item_id' => $line->product_item_id, 'product_type' => $line->product_type, 'output_ratio_qty' => $line->output_ratio_qty, 'cost_allocation_percentage' => $line->cost_allocation_percentage])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->boms->whereUsed()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/kpis`

- **Route Name**: `mfg.kpis`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingKpiController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\DateRangeRequest`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->kpis->summary($this->tenantId(), (string) $data['from'], (string) $data['to'], $data['work_center_id'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->kpis->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/machine-signal-maps`

- **Route Name**: `mfg.machine_signal_maps.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `machine_id`
  - `protocol`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineSignalMapResource`
  - `id`: `$this->id`
  - `machine_id`: `$this->machine_id`
  - `gateway_id`: `$this->gateway_id`
  - `protocol`: `$this->protocol`
  - `source_key`: `$this->source_key`
  - `signal`: `$this->signal`
  - `data_type`: `$this->data_type`
  - `word_order`: `$this->word_order`
  - `scale_factor`: `$this->scale_factor`
  - `offset_value`: `$this->offset_value`
  - `value_path`: `$this->value_path`
  - `state_map`: `$this->state_map ? (object) $this->state_map : null`
  - `unit`: `$this->unit`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('machine_id'))`
  - Branch: `if ($request->filled('protocol'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/machine-signal-maps`

- **Route Name**: `mfg.machine_signal_maps.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SaveMachineSignalMapRequest`
  - **Regole**:
    - `machine_id`: `['required', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `gateway_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_edge_gateways')]`
    - `protocol`: `['required', 'string', Rule::in(MfgMachineSignalMap::Protocols)]`
    - `source_key`: `['required', 'string', 'max:255']`
    - `signal`: `['required', 'string', Rule::in(MfgMachineSignalMap::signals())]`
    - `data_type`: `['nullable', 'string', Rule::in(MfgMachineSignalMap::DataTypes)]`
    - `word_order`: `['sometimes', 'string', 'in:big,little']`
    - `scale_factor`: `['sometimes', 'numeric', 'decimal:0,6', 'between:-1000000000,1000000000']`
    - `offset_value`: `['sometimes', 'numeric', 'decimal:0,6', 'between:-1000000000,1000000000']`
    - `value_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_-]+(\.[A-Za-z0-9_-]+)*$/']`
    - `state_map`: `['nullable', 'array', 'max:50']`
    - `state_map.*`: `['string', Rule::in(MfgMachineStateEvent::States)]`
    - `unit`: `['nullable', 'string', 'max:12']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineSignalMapResource`
  - `id`: `$this->id`
  - `machine_id`: `$this->machine_id`
  - `gateway_id`: `$this->gateway_id`
  - `protocol`: `$this->protocol`
  - `source_key`: `$this->source_key`
  - `signal`: `$this->signal`
  - `data_type`: `$this->data_type`
  - `word_order`: `$this->word_order`
  - `scale_factor`: `$this->scale_factor`
  - `offset_value`: `$this->offset_value`
  - `value_path`: `$this->value_path`
  - `state_map`: `$this->state_map ? (object) $this->state_map : null`
  - `unit`: `$this->unit`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/machine-signal-maps/{id}`

- **Route Name**: `mfg.machine_signal_maps.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SaveMachineSignalMapRequest`
  - **Regole**:
    - `machine_id`: `['required', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `gateway_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_edge_gateways')]`
    - `protocol`: `['required', 'string', Rule::in(MfgMachineSignalMap::Protocols)]`
    - `source_key`: `['required', 'string', 'max:255']`
    - `signal`: `['required', 'string', Rule::in(MfgMachineSignalMap::signals())]`
    - `data_type`: `['nullable', 'string', Rule::in(MfgMachineSignalMap::DataTypes)]`
    - `word_order`: `['sometimes', 'string', 'in:big,little']`
    - `scale_factor`: `['sometimes', 'numeric', 'decimal:0,6', 'between:-1000000000,1000000000']`
    - `offset_value`: `['sometimes', 'numeric', 'decimal:0,6', 'between:-1000000000,1000000000']`
    - `value_path`: `['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9_-]+(\.[A-Za-z0-9_-]+)*$/']`
    - `state_map`: `['nullable', 'array', 'max:50']`
    - `state_map.*`: `['string', Rule::in(MfgMachineStateEvent::States)]`
    - `unit`: `['nullable', 'string', 'max:12']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineSignalMapResource`
  - `id`: `$this->id`
  - `machine_id`: `$this->machine_id`
  - `gateway_id`: `$this->gateway_id`
  - `protocol`: `$this->protocol`
  - `source_key`: `$this->source_key`
  - `signal`: `$this->signal`
  - `data_type`: `$this->data_type`
  - `word_order`: `$this->word_order`
  - `scale_factor`: `$this->scale_factor`
  - `offset_value`: `$this->offset_value`
  - `value_path`: `$this->value_path`
  - `state_map`: `$this->state_map ? (object) $this->state_map : null`
  - `unit`: `$this->unit`
  - `is_active`: `$this->is_active`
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

### `DELETE /api/v1/manufacturing/machine-signal-maps/{id}`

- **Route Name**: `mfg.machine_signal_maps.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineSignalMapController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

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

### `GET|HEAD /api/v1/manufacturing/machines`

- **Route Name**: `mfg.machines.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `work_center_id`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineCenterResource`
  - `id`: `$this->id`
  - `machine_code`: `$this->machine_code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `fixed_asset_id`: `$this->asset_id`
  - `maintenance_schedule_id`: `$this->maintenance_schedule_id`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `is_industria_40_enabled`: `$this->is_industria_40_enabled`
  - `is_transizione_50_enabled`: `$this->is_transizione_50_enabled`
  - `telemetry_device_id`: `$this->telemetry_device_id`
  - `has_telemetry_endpoint_key`: `$this->telemetry_endpoint_key !== null`
  - `telemetry_status`: `$this->telemetry_status`
  - `telemetry_last_seen_at`: `$this->telemetry_last_seen_at?->toIso8601String()`
  - `ideal_cycle_time_seconds_per_unit`: `$this->ideal_cycle_time_seconds_per_unit`
  - `mes_profile`: `$this->mes_profile`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `efficiency_factor_percent`: `$this->efficiency_factor_percent`
  - `hourly_machine_run_cost_rate_override`: `$this->hourly_machine_run_cost_rate_override`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('work_center_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/machines`

- **Route Name**: `mfg.machines.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SaveMachineCenterRequest`
  - **Regole**:
    - `machine_code`: `[$required, 'string', 'max:50', Rule::unique('mfg_machine_centers', 'machine_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `work_center_id`: `[$required, 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `maintenance_schedule_id`: `['nullable', 'uuid', $this->tenantOwns('eam_maintenance_plans')]`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `is_industria_40_enabled`: `['sometimes', 'boolean']`
    - `is_transizione_50_enabled`: `['sometimes', 'boolean']`
    - `telemetry_device_id`: `['nullable', 'string', 'max:120']`
    - `telemetry_endpoint_key`: `['nullable', 'string', 'max:120']`
    - `ideal_cycle_time_seconds_per_unit`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:99999']`
    - `parallel_capacity_units`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `efficiency_factor_percent`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'max:200']`
    - `hourly_machine_run_cost_rate_override`: `['nullable', ...self::Amount]`
    - `power_kw`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:999999']`
    - `hourly_rate`: `['sometimes', ...self::Amount]`
    - `status`: `['sometimes', 'string', Rule::in(WorkCenterStatus::values())]`
    - `mes_profile`: `['nullable', 'array:tag_roles,debounce_ms,stale_after_s,counter,oee_policy']`
    - `mes_profile.tag_roles`: `['sometimes', 'array', 'max:100']`
    - `mes_profile.tag_roles.*`: `['string', Rule::in(['Running', 'Alarm', 'Setup', 'Speed', 'TotalCounter', 'GoodCounter', 'Power', 'EnergyCumulative'])]`
    - `mes_profile.debounce_ms`: `['sometimes', 'integer', 'min:0', 'max:600000']`
    - `mes_profile.stale_after_s`: `['sometimes', 'integer', 'min:1', 'max:86400']`
    - `mes_profile.counter`: `['sometimes', 'array:rollover_modulus,max_delta_per_sample']`
    - `mes_profile.counter.rollover_modulus`: `['nullable', 'integer', 'min:2']`
    - `mes_profile.counter.max_delta_per_sample`: `['sometimes', 'integer', 'min:1']`
    - `mes_profile.oee_policy`: `['sometimes', 'array:version,setup,gap']`
    - `mes_profile.oee_policy.version`: `['sometimes', 'integer', 'min:1']`
    - `mes_profile.oee_policy.setup`: `['sometimes', 'string', Rule::in(['AvailabilityLoss', 'PlannedExcluded'])]`
    - `mes_profile.oee_policy.gap`: `['sometimes', 'string', Rule::in(['ExcludeFromPlanned', 'CountAsDowntime'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineCenterResource`
  - `id`: `$this->id`
  - `machine_code`: `$this->machine_code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `fixed_asset_id`: `$this->asset_id`
  - `maintenance_schedule_id`: `$this->maintenance_schedule_id`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `is_industria_40_enabled`: `$this->is_industria_40_enabled`
  - `is_transizione_50_enabled`: `$this->is_transizione_50_enabled`
  - `telemetry_device_id`: `$this->telemetry_device_id`
  - `has_telemetry_endpoint_key`: `$this->telemetry_endpoint_key !== null`
  - `telemetry_status`: `$this->telemetry_status`
  - `telemetry_last_seen_at`: `$this->telemetry_last_seen_at?->toIso8601String()`
  - `ideal_cycle_time_seconds_per_unit`: `$this->ideal_cycle_time_seconds_per_unit`
  - `mes_profile`: `$this->mes_profile`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `efficiency_factor_percent`: `$this->efficiency_factor_percent`
  - `hourly_machine_run_cost_rate_override`: `$this->hourly_machine_run_cost_rate_override`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->saveMachine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/machines/stream`

- **Route Name**: `mfg.machines.stream`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@machineStream`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `seconds` (default: `'50'`)
  - `interval` (default: `'3'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->cockpit->machines()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($payload !== $last)`
  - Branch: `else (ramo negativo di `$payload !== $last`)`
  - Branch: `if (ob_get_level() > 0)`
  - Branch: `if (connection_aborted() !== 0 || microtime(true) + $interval > $deadline)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/machines/{id}`

- **Route Name**: `mfg.machines.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineCenterResource`
  - `id`: `$this->id`
  - `machine_code`: `$this->machine_code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `fixed_asset_id`: `$this->asset_id`
  - `maintenance_schedule_id`: `$this->maintenance_schedule_id`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `is_industria_40_enabled`: `$this->is_industria_40_enabled`
  - `is_transizione_50_enabled`: `$this->is_transizione_50_enabled`
  - `telemetry_device_id`: `$this->telemetry_device_id`
  - `has_telemetry_endpoint_key`: `$this->telemetry_endpoint_key !== null`
  - `telemetry_status`: `$this->telemetry_status`
  - `telemetry_last_seen_at`: `$this->telemetry_last_seen_at?->toIso8601String()`
  - `ideal_cycle_time_seconds_per_unit`: `$this->ideal_cycle_time_seconds_per_unit`
  - `mes_profile`: `$this->mes_profile`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `efficiency_factor_percent`: `$this->efficiency_factor_percent`
  - `hourly_machine_run_cost_rate_override`: `$this->hourly_machine_run_cost_rate_override`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/machines/{id}`

- **Route Name**: `mfg.machines.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SaveMachineCenterRequest`
  - **Regole**:
    - `machine_code`: `[$required, 'string', 'max:50', Rule::unique('mfg_machine_centers', 'machine_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `work_center_id`: `[$required, 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `maintenance_schedule_id`: `['nullable', 'uuid', $this->tenantOwns('eam_maintenance_plans')]`
    - `manufacturer`: `['nullable', 'string', 'max:120']`
    - `model`: `['nullable', 'string', 'max:120']`
    - `serial_number`: `['nullable', 'string', 'max:120']`
    - `is_industria_40_enabled`: `['sometimes', 'boolean']`
    - `is_transizione_50_enabled`: `['sometimes', 'boolean']`
    - `telemetry_device_id`: `['nullable', 'string', 'max:120']`
    - `telemetry_endpoint_key`: `['nullable', 'string', 'max:120']`
    - `ideal_cycle_time_seconds_per_unit`: `['nullable', 'numeric', 'decimal:0,4', 'gt:0', 'max:99999']`
    - `parallel_capacity_units`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `efficiency_factor_percent`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'max:200']`
    - `hourly_machine_run_cost_rate_override`: `['nullable', ...self::Amount]`
    - `power_kw`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:999999']`
    - `hourly_rate`: `['sometimes', ...self::Amount]`
    - `status`: `['sometimes', 'string', Rule::in(WorkCenterStatus::values())]`
    - `mes_profile`: `['nullable', 'array:tag_roles,debounce_ms,stale_after_s,counter,oee_policy']`
    - `mes_profile.tag_roles`: `['sometimes', 'array', 'max:100']`
    - `mes_profile.tag_roles.*`: `['string', Rule::in(['Running', 'Alarm', 'Setup', 'Speed', 'TotalCounter', 'GoodCounter', 'Power', 'EnergyCumulative'])]`
    - `mes_profile.debounce_ms`: `['sometimes', 'integer', 'min:0', 'max:600000']`
    - `mes_profile.stale_after_s`: `['sometimes', 'integer', 'min:1', 'max:86400']`
    - `mes_profile.counter`: `['sometimes', 'array:rollover_modulus,max_delta_per_sample']`
    - `mes_profile.counter.rollover_modulus`: `['nullable', 'integer', 'min:2']`
    - `mes_profile.counter.max_delta_per_sample`: `['sometimes', 'integer', 'min:1']`
    - `mes_profile.oee_policy`: `['sometimes', 'array:version,setup,gap']`
    - `mes_profile.oee_policy.version`: `['sometimes', 'integer', 'min:1']`
    - `mes_profile.oee_policy.setup`: `['sometimes', 'string', Rule::in(['AvailabilityLoss', 'PlannedExcluded'])]`
    - `mes_profile.oee_policy.gap`: `['sometimes', 'string', Rule::in(['ExcludeFromPlanned', 'CountAsDowntime'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineCenterResource`
  - `id`: `$this->id`
  - `machine_code`: `$this->machine_code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `fixed_asset_id`: `$this->asset_id`
  - `maintenance_schedule_id`: `$this->maintenance_schedule_id`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `is_industria_40_enabled`: `$this->is_industria_40_enabled`
  - `is_transizione_50_enabled`: `$this->is_transizione_50_enabled`
  - `telemetry_device_id`: `$this->telemetry_device_id`
  - `has_telemetry_endpoint_key`: `$this->telemetry_endpoint_key !== null`
  - `telemetry_status`: `$this->telemetry_status`
  - `telemetry_last_seen_at`: `$this->telemetry_last_seen_at?->toIso8601String()`
  - `ideal_cycle_time_seconds_per_unit`: `$this->ideal_cycle_time_seconds_per_unit`
  - `mes_profile`: `$this->mes_profile`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `efficiency_factor_percent`: `$this->efficiency_factor_percent`
  - `hourly_machine_run_cost_rate_override`: `$this->hourly_machine_run_cost_rate_override`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->saveMachine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/machines/{id}`

- **Route Name**: `mfg.machines.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => 'The machine is used by a routing operation.', 'errors' => ['machine' => ['The machine is used by a routing operation.']]], 409)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (MfgOperation::query()->where('tenant_id', $this->tenantId())->where('machine_center_id', $machine->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/machines/{id}/telemetry-ping`

- **Route Name**: `mfg.machines.telemetry_ping`
- **Action**: `Modules\Manufacturing\Http\Controllers\MachineCenterController@telemetryPing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\TelemetryPingRequest`
  - **Regole**:
    - `telemetry_endpoint_key`: `['required', 'string', 'max:120']`
    - `status`: `['nullable', 'string', 'in:online,idle,fault']`
    - `recorded_at`: `['nullable', 'date']`
    - `period_start`: `['required_with:period_end', 'date']`
    - `period_end`: `['required_with:period_start', 'date', 'after:period_start']`
    - `unplanned_downtime_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `loss_category`: `['nullable', 'string', Rule::in(OeeLossCategory::values())]`
    - `good_units`: `['nullable', ...self::Quantity]`
    - `scrap_units`: `['nullable', ...self::Quantity]`
    - `rework_units`: `['nullable', ...self::Quantity]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMachineCenterResource`
  - `id`: `$this->id`
  - `machine_code`: `$this->machine_code`
  - `name`: `$this->name`
  - `work_center_id`: `$this->work_center_id`
  - `fixed_asset_id`: `$this->asset_id`
  - `maintenance_schedule_id`: `$this->maintenance_schedule_id`
  - `manufacturer`: `$this->manufacturer`
  - `model`: `$this->model`
  - `serial_number`: `$this->serial_number`
  - `is_industria_40_enabled`: `$this->is_industria_40_enabled`
  - `is_transizione_50_enabled`: `$this->is_transizione_50_enabled`
  - `telemetry_device_id`: `$this->telemetry_device_id`
  - `has_telemetry_endpoint_key`: `$this->telemetry_endpoint_key !== null`
  - `telemetry_status`: `$this->telemetry_status`
  - `telemetry_last_seen_at`: `$this->telemetry_last_seen_at?->toIso8601String()`
  - `ideal_cycle_time_seconds_per_unit`: `$this->ideal_cycle_time_seconds_per_unit`
  - `mes_profile`: `$this->mes_profile`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `efficiency_factor_percent`: `$this->efficiency_factor_percent`
  - `hourly_machine_run_cost_rate_override`: `$this->hourly_machine_run_cost_rate_override`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->telemetryPing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes-events`

- **Route Name**: `mfg.mes_events.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesEventsController@store`
- **Middleware**: `api`, `Modules\Manufacturing\Http\Middleware\VerifyMesSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MesEventsRequest`
  - **Regole**:
    - `events`: `['required', 'array', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesEventsResultResource`
  - `results`: `$results`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes-feedback/events`

- **Route Name**: `mfg.mes_feedback.events`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesFeedbackController@store`
- **Middleware**: `api`, `Modules\Manufacturing\Http\Middleware\VerifyMesSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MesFeedbackEventsRequest`
  - **Regole**:
    - `events`: `['required', 'array', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesFeedbackResultResource`
  - `results`: `$results`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mes-sync/{resource}`

- **Route Name**: `mfg.mes_sync.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesSyncController@index`
- **Middleware**: `api`, `Modules\Manufacturing\Http\Middleware\VerifyMesSignature`

#### Parametri di Route e Query String
- **Route Params**: `resource`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MesSyncIndexRequest`
  - **Regole**:
    - `after_seq`: `['nullable', 'integer', 'min:0']`
    - `updated_since`: `['nullable', 'date']`
    - `limit`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesSyncPageResource`
  - `__raw__`: `$page`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->query->page()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mes-sync/{resource}/manifest`

- **Route Name**: `mfg.mes_sync.manifest`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesSyncController@manifest`
- **Middleware**: `api`, `Modules\Manufacturing\Http\Middleware\VerifyMesSignature`

#### Parametri di Route e Query String
- **Route Params**: `resource`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MesSyncManifestRequest`
  - **Regole**:
    - `cursor`: `['nullable', 'string', 'max:255']`
    - `limit`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesSyncPageResource`
  - `__raw__`: `$page`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->query->manifest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mes/board`

- **Route Name**: `mfg.mes.board`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\OperatorBoardRequest`
  - **Regole**:
    - `work_center_id`: `['required', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `operator_id`: `['nullable', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetOperatorBoardQuery($this->tenantId(), (string) $data['work_center_id'], $data['operator_id'] ?? null))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/take-over`

- **Route Name**: `mfg.mes.take_over`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@takeOver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\TakeOverPhaseRequest`
  - **Regole**:
    - `production_order_operation_id`: `['required', 'uuid', $this->tenantOwns('mfg_production_order_operations')]`
    - `operator_id`: `['required', 'uuid', $this->tenantMember()]`
    - `machine_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'execute', $this->owned(MfgProductionOrder::class, (string`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/close`

- **Route Name**: `mfg.mes.close`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ClosePhaseRequest`
  - **Regole**:
    - `posting_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/declarations`

- **Route Name**: `mfg.mes.declarations`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@declareProduction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\DeclareProductionRequest`
  - **Regole**:
    - `good_quantity`: `['required', ...self::Quantity]`
    - `scrap_quantity`: `['nullable', ...self::Quantity]`
    - `defect_reason`: `[Rule::requiredIf(fn(): bool => (float) $this->input('scrap_quantity', 0) > 0), 'nullable', Rule::enum(DefectReason::class)]`
    - `note`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/material-consumptions`

- **Route Name**: `mfg.mes.consumptions`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@consumeMaterial`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ConsumeMaterialLotRequest`
  - **Regole**:
    - `mfg_item_id`: `['required', 'uuid', $this->tenantOwns('mfg_items')]`
    - `lot_code`: `['nullable', 'string', 'max:64']`
    - `quantity`: `['required', ...self::PositiveQuantity]`
    - `over_consumption_confirmed`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/resume`

- **Route Name**: `mfg.mes.resume`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@resume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\PhaseTransitionRequest`
  - **Regole**:
    - `__raw__`: `return $this->commandRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/start-production`

- **Route Name**: `mfg.mes.start_production`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@startProduction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StartProductionPhaseRequest`
  - **Regole**:
    - `machine_mode`: `['nullable', Rule::enum(MachineMode::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/start-setup`

- **Route Name**: `mfg.mes.start_setup`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@startSetup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\PhaseTransitionRequest`
  - **Regole**:
    - `__raw__`: `return $this->commandRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mes/phases/{id}/suspend`

- **Route Name**: `mfg.mes.suspend`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SuspendPhaseRequest`
  - **Regole**:
    - `reason`: `['required', Rule::enum(SuspensionReason::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MesPhaseResource`
  - `__raw__`: `app(PhaseViewFactory::class)->forPhases(collect([$phase]), CarbonImmutable::now())[0]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mes/phases/{id}/traceability`

- **Route Name**: `mfg.mes.traceability`
- **Action**: `Modules\Manufacturing\Http\Controllers\MesOperatorBoardController@traceability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $handler->handle(new GetPhaseTraceabilityQuery($this->tenantId(), $id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mrp/forecasts`

- **Route Name**: `mfg.mrp.forecasts.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@forecasts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mfg_item_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgForecastResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `forecast_date`: `$this->forecast_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('mfg_item_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mrp/forecasts`

- **Route Name**: `mfg.mrp.forecasts.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@storeForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreForecastRequest`
  - **Regole**:
    - `mfg_item_id`: `['required', 'uuid', $this->tenantOwns('mfg_items')]`
    - `forecast_date`: `['required', 'date']`
    - `quantity`: `['required', ...self::PositiveQuantity]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgForecastResource`
  - `id`: `$this->id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `forecast_date`: `$this->forecast_date->toDateString()`
  - `quantity`: `$this->quantity`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/mrp/forecasts/{id}`

- **Route Name**: `mfg.mrp.forecasts.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@destroyForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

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

### `GET|HEAD /api/v1/manufacturing/mrp/planned-orders`

- **Route Name**: `mfg.mrp.planned_orders`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@plannedOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`
  - `id`: `$this->id`
  - `planned_order_number`: `$this->planned_order_number`
  - `mrp_run_id`: `$this->mrp_run_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `order_type`: `$this->order_type`
  - `quantity`: `$this->quantity`
  - `net_requirement`: `$this->net_requirement`
  - `bom_level`: `$this->bom_level`
  - `uom`: `$this->uom`
  - `start_date`: `$this->start_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `converted_order_id`: `$this->converted_order_id`
  - `procurement_document_type`: `$this->procurement_document_type`
  - `procurement_document_id`: `$this->procurement_document_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mrp/planned-orders/{id}/convert`

- **Route Name**: `mfg.mrp.planned_orders.convert`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@convertPlannedOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mrp->convertPlannedOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mrp/planned-orders/{id}/procurement-link`

- **Route Name**: `mfg.mrp.planned_orders.procurement_link`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@linkProcurement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\MarkSuggestionConvertedRequest`
  - **Regole**:
    - `procurement_document_type`: `['required', 'string', 'in:purchase_requisition,purchase_order']`
    - `procurement_document_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`
  - `id`: `$this->id`
  - `planned_order_number`: `$this->planned_order_number`
  - `mrp_run_id`: `$this->mrp_run_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `order_type`: `$this->order_type`
  - `quantity`: `$this->quantity`
  - `net_requirement`: `$this->net_requirement`
  - `bom_level`: `$this->bom_level`
  - `uom`: `$this->uom`
  - `start_date`: `$this->start_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `converted_order_id`: `$this->converted_order_id`
  - `procurement_document_type`: `$this->procurement_document_type`
  - `procurement_document_id`: `$this->procurement_document_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mrp->markPurchaseSuggestionConverted()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mrp/planned-orders/{id}/reschedule`

- **Route Name**: `mfg.mrp.planned_orders.reschedule`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@reschedulePlannedOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReschedulePlannedOrderRequest`
  - **Regole**:
    - `start_date`: `['required', 'date']`
    - `due_date`: `['required', 'date', 'after_or_equal:start_date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`
  - `id`: `$this->id`
  - `planned_order_number`: `$this->planned_order_number`
  - `mrp_run_id`: `$this->mrp_run_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `order_type`: `$this->order_type`
  - `quantity`: `$this->quantity`
  - `net_requirement`: `$this->net_requirement`
  - `bom_level`: `$this->bom_level`
  - `uom`: `$this->uom`
  - `start_date`: `$this->start_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `converted_order_id`: `$this->converted_order_id`
  - `procurement_document_type`: `$this->procurement_document_type`
  - `procurement_document_id`: `$this->procurement_document_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mrp->reschedulePlannedOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mrp/purchase-suggestions`

- **Route Name**: `mfg.mrp.purchase_suggestions`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@purchaseSuggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`
  - `id`: `$this->id`
  - `planned_order_number`: `$this->planned_order_number`
  - `mrp_run_id`: `$this->mrp_run_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `order_type`: `$this->order_type`
  - `quantity`: `$this->quantity`
  - `net_requirement`: `$this->net_requirement`
  - `bom_level`: `$this->bom_level`
  - `uom`: `$this->uom`
  - `start_date`: `$this->start_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `converted_order_id`: `$this->converted_order_id`
  - `procurement_document_type`: `$this->procurement_document_type`
  - `procurement_document_id`: `$this->procurement_document_id`
  - `converted_at`: `$this->converted_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mrp/runs`

- **Route Name**: `mfg.mrp.runs.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `run_type`: `$this->run_type`
  - `status`: `$this->status`
  - `horizon_start_date`: `$this->horizon_start_date->toDateString()`
  - `horizon_end_date`: `$this->horizon_end_date->toDateString()`
  - `total_items_processed`: `$this->total_items_processed`
  - `total_planned_orders`: `$this->total_planned_orders`
  - `total_shortages`: `$this->total_shortages`
  - `executed_by`: `$this->executed_by`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `planned_orders`: `MfgPlannedOrderResource::collection($this->whenLoaded('plannedOrders'))`
  - `shortages`: `MfgShortageResource::collection($this->whenLoaded('shortages'))`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`**:
    - `id`: `$this->id`
    - `planned_order_number`: `$this->planned_order_number`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `order_type`: `$this->order_type`
    - `quantity`: `$this->quantity`
    - `net_requirement`: `$this->net_requirement`
    - `bom_level`: `$this->bom_level`
    - `uom`: `$this->uom`
    - `start_date`: `$this->start_date->toDateString()`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `bom_id`: `$this->bom_id`
    - `routing_id`: `$this->routing_id`
    - `converted_order_id`: `$this->converted_order_id`
    - `procurement_document_type`: `$this->procurement_document_type`
    - `procurement_document_id`: `$this->procurement_document_id`
    - `converted_at`: `$this->converted_at?->toIso8601String()`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgShortageResource`**:
    - `id`: `$this->id`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `required_date`: `$this->required_date->toDateString()`
    - `gross_requirement`: `$this->gross_requirement`
    - `available_inventory`: `$this->available_inventory`
    - `scheduled_receipts`: `$this->scheduled_receipts`
    - `safety_stock`: `$this->safety_stock`
    - `net_shortage`: `$this->net_shortage`
    - `recommended_action`: `$this->recommended_action`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/mrp/runs`

- **Route Name**: `mfg.mrp.runs.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\RunMrpRequest`
  - **Regole**:
    - `horizon_start_date`: `['required', 'date']`
    - `horizon_end_date`: `['required', 'date', 'after_or_equal:horizon_start_date', 'before_or_equal:' . $this->latestEnd()]`
    - `run_type`: `['nullable', 'string', 'in:regenerative,net_change']`
    - `item_ids`: `['nullable', 'array', 'max:5000']`
    - `item_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_items')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `run_type`: `$this->run_type`
  - `status`: `$this->status`
  - `horizon_start_date`: `$this->horizon_start_date->toDateString()`
  - `horizon_end_date`: `$this->horizon_end_date->toDateString()`
  - `total_items_processed`: `$this->total_items_processed`
  - `total_planned_orders`: `$this->total_planned_orders`
  - `total_shortages`: `$this->total_shortages`
  - `executed_by`: `$this->executed_by`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `planned_orders`: `MfgPlannedOrderResource::collection($this->whenLoaded('plannedOrders'))`
  - `shortages`: `MfgShortageResource::collection($this->whenLoaded('shortages'))`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`**:
    - `id`: `$this->id`
    - `planned_order_number`: `$this->planned_order_number`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `order_type`: `$this->order_type`
    - `quantity`: `$this->quantity`
    - `net_requirement`: `$this->net_requirement`
    - `bom_level`: `$this->bom_level`
    - `uom`: `$this->uom`
    - `start_date`: `$this->start_date->toDateString()`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `bom_id`: `$this->bom_id`
    - `routing_id`: `$this->routing_id`
    - `converted_order_id`: `$this->converted_order_id`
    - `procurement_document_type`: `$this->procurement_document_type`
    - `procurement_document_id`: `$this->procurement_document_id`
    - `converted_at`: `$this->converted_at?->toIso8601String()`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgShortageResource`**:
    - `id`: `$this->id`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `required_date`: `$this->required_date->toDateString()`
    - `gross_requirement`: `$this->gross_requirement`
    - `available_inventory`: `$this->available_inventory`
    - `scheduled_receipts`: `$this->scheduled_receipts`
    - `safety_stock`: `$this->safety_stock`
    - `net_shortage`: `$this->net_shortage`
    - `recommended_action`: `$this->recommended_action`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->mrp->executeMrpRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mrp/runs/{id}`

- **Route Name**: `mfg.mrp.runs.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMrpRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `run_type`: `$this->run_type`
  - `status`: `$this->status`
  - `horizon_start_date`: `$this->horizon_start_date->toDateString()`
  - `horizon_end_date`: `$this->horizon_end_date->toDateString()`
  - `total_items_processed`: `$this->total_items_processed`
  - `total_planned_orders`: `$this->total_planned_orders`
  - `total_shortages`: `$this->total_shortages`
  - `executed_by`: `$this->executed_by`
  - `executed_at`: `$this->executed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `planned_orders`: `MfgPlannedOrderResource::collection($this->whenLoaded('plannedOrders'))`
  - `shortages`: `MfgShortageResource::collection($this->whenLoaded('shortages'))`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgPlannedOrderResource`**:
    - `id`: `$this->id`
    - `planned_order_number`: `$this->planned_order_number`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `order_type`: `$this->order_type`
    - `quantity`: `$this->quantity`
    - `net_requirement`: `$this->net_requirement`
    - `bom_level`: `$this->bom_level`
    - `uom`: `$this->uom`
    - `start_date`: `$this->start_date->toDateString()`
    - `due_date`: `$this->due_date->toDateString()`
    - `status`: `$this->status`
    - `bom_id`: `$this->bom_id`
    - `routing_id`: `$this->routing_id`
    - `converted_order_id`: `$this->converted_order_id`
    - `procurement_document_type`: `$this->procurement_document_type`
    - `procurement_document_id`: `$this->procurement_document_id`
    - `converted_at`: `$this->converted_at?->toIso8601String()`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgShortageResource`**:
    - `id`: `$this->id`
    - `mrp_run_id`: `$this->mrp_run_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
    - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
    - `required_date`: `$this->required_date->toDateString()`
    - `gross_requirement`: `$this->gross_requirement`
    - `available_inventory`: `$this->available_inventory`
    - `scheduled_receipts`: `$this->scheduled_receipts`
    - `safety_stock`: `$this->safety_stock`
    - `net_shortage`: `$this->net_shortage`
    - `recommended_action`: `$this->recommended_action`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['plannedOrders', 'shortages']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/mrp/shortages`

- **Route Name**: `mfg.mrp.shortages`
- **Action**: `Modules\Manufacturing\Http\Controllers\MrpController@shortages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mrp_run_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgShortageResource`
  - `id`: `$this->id`
  - `mrp_run_id`: `$this->mrp_run_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `required_date`: `$this->required_date->toDateString()`
  - `gross_requirement`: `$this->gross_requirement`
  - `available_inventory`: `$this->available_inventory`
  - `scheduled_receipts`: `$this->scheduled_receipts`
  - `safety_stock`: `$this->safety_stock`
  - `net_shortage`: `$this->net_shortage`
  - `recommended_action`: `$this->recommended_action`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('mrp_run_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/oee/logs`

- **Route Name**: `mfg.oee.logs.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\OeeController@storeLog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\RecordOeeLogRequest`
  - **Regole**:
    - `work_center_id`: `['required', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `machine_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `source`: `['nullable', 'string', 'in:manual,mes,telemetry']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after:period_start']`
    - `planned_downtime_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `unplanned_downtime_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `loss_category`: `['nullable', 'string', Rule::in(OeeLossCategory::values())]`
    - `good_units`: `['nullable', ...self::Quantity]`
    - `scrap_units`: `['nullable', ...self::Quantity]`
    - `rework_units`: `['nullable', ...self::Quantity]`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgOeeLogResource`
  - `id`: `$this->id`
  - `work_center_id`: `$this->work_center_id`
  - `machine_center_id`: `$this->machine_center_id`
  - `source`: `$this->source`
  - `period_start`: `$this->period_start->toIso8601String()`
  - `period_end`: `$this->period_end->toIso8601String()`
  - `planned_downtime_minutes`: `$this->planned_downtime_minutes`
  - `unplanned_downtime_minutes`: `$this->unplanned_downtime_minutes`
  - `loss_category`: `$this->loss_category`
  - `good_units`: `$this->good_units`
  - `scrap_units`: `$this->scrap_units`
  - `rework_units`: `$this->rework_units`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->recordLog()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/oee/summary`

- **Route Name**: `mfg.oee.summary`
- **Action**: `Modules\Manufacturing\Http\Controllers\OeeController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\OeeQueryRequest`
  - **Regole**:
    - `work_center_id`: `['required_without:machine_center_id', 'nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `machine_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `from_datetime`: `['required', 'date']`
    - `to_datetime`: `['required', 'date', 'after:from_datetime']`
    - `granularity`: `['nullable', 'string', Rule::in(OeeCalculationGranularity::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/oee/timeseries`

- **Route Name**: `mfg.oee.timeseries`
- **Action**: `Modules\Manufacturing\Http\Controllers\OeeController@timeseries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\OeeQueryRequest`
  - **Regole**:
    - `work_center_id`: `['required_without:machine_center_id', 'nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `machine_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `from_datetime`: `['required', 'date']`
    - `to_datetime`: `['required', 'date', 'after:from_datetime']`
    - `granularity`: `['nullable', 'string', Rule::in(OeeCalculationGranularity::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->compute($request, OeeCalculationGranularity::Daily)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders`

- **Route Name**: `mfg.production_orders.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `mfg_item_id`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'mfgItem'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('mfg_item_id'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders`

- **Route Name**: `mfg.production_orders.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateProductionOrderRequest`
  - **Regole**:
    - `mfg_item_id`: `['required', 'uuid', $this->tenantOwns('mfg_items')]`
    - `target_quantity`: `['required', ...self::PositiveQuantity]`
    - `planned_start_date`: `['required', 'date']`
    - `planned_end_date`: `['required', 'date', 'after_or_equal:planned_start_date']`
    - `bom_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_boms')]`
    - `routing_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_routings')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `sales_order_id`: `['nullable', 'uuid', $this->tenantOwns('sales_orders')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `receipt_warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->planning->planOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders/{id}`

- **Route Name**: `mfg.production_orders.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'operations']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/cancel`

- **Route Name**: `mfg.production_orders.cancel`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->cancelOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/close`

- **Route Name**: `mfg.production_orders.close`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\PostingDateRequest`
  - **Regole**:
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'close', $order`
- **Service / Action Calls**: `$this->execution->closeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/complete`

- **Route Name**: `mfg.production_orders.complete`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->completeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders/{id}/cost-rollup`

- **Route Name**: `mfg.production_orders.cost_rollup`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@costs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->costing->costReport($this->owned(MfgProductionOrder::class, $id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->costing->costReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders/{id}/genealogy`

- **Route Name**: `mfg.production_orders.genealogy`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingCockpitController@genealogy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->genealogy->forOrder($order)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->genealogy->forOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/issues`

- **Route Name**: `mfg.production_orders.issues`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\IssueMaterialsRequest`
  - **Regole**:
    - `posting_date`: `['nullable', 'date']`
    - `allow_over_issue`: `['nullable', 'boolean']`
    - `lines`: `['required', 'array', 'min:1', 'max:500']`
    - `lines.*.line_id`: `['required', 'uuid', 'distinct']`
    - `lines.*.quantity`: `['required', ...self::PositiveQuantity]`
    - `lines.*.lot_id`: `['nullable', 'uuid', $this->tenantOwns('stock_lots')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMaterialMovementResource`
  - `id`: `$this->id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_line_id`: `$this->production_order_line_id`
  - `subcontract_order_id`: `$this->subcontract_order_id`
  - `movement_type`: `$this->movement_type`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number_ids`: `$this->serial_number_ids`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->issueMaterials()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/operations/{operationId}/confirmations`

- **Route Name**: `mfg.production_orders.confirmations`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `operationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ConfirmOperationRequest`
  - **Regole**:
    - `setup_minutes`: `['nullable', ...self::Minutes]`
    - `run_minutes`: `['nullable', ...self::Minutes]`
    - `labor_minutes`: `['nullable', ...self::Minutes]`
    - `downtime_minutes`: `['nullable', ...self::Minutes]`
    - `good_quantity`: `['nullable', ...self::Quantity]`
    - `scrap_quantity`: `['nullable', ...self::Quantity]`
    - `scrap_reason`: `['nullable', 'required_with:scrap_quantity', 'string', 'max:255']`
    - `is_final`: `['nullable', 'boolean']`
    - `posting_date`: `['nullable', 'date']`
    - `operation_posting_uuid`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgOperationConfirmationResource`
  - `id`: `$this->id`
  - `confirmation_number`: `$this->confirmation_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `shop_floor_execution_id`: `$this->shop_floor_execution_id`
  - `subcontract_order_id`: `$this->subcontract_order_id`
  - `setup_minutes`: `$this->setup_minutes`
  - `run_minutes`: `$this->run_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `good_quantity`: `$this->good_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `scrap_reason`: `$this->scrap_reason`
  - `is_final`: `$this->is_final`
  - `labor_cost`: `$this->labor_cost`
  - `overhead_cost`: `$this->overhead_cost`
  - `subcontract_cost`: `$this->subcontract_cost`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `confirmed_by`: `$this->confirmed_by`
  - `confirmed_at`: `$this->confirmed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->confirmOperation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders/{id}/output-label`

- **Route Name**: `mfg.production_orders.output_label`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@outputLabel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\OutputLabelRequest`
  - **Regole**:
    - `format`: `['nullable', 'string', Rule::in(['svg', 'png'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->labels->render($order, (string) ($request->validated()['format'] ?? 'svg'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->labels->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/receipts`

- **Route Name**: `mfg.production_orders.receipts`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReceiveOutputRequest`
  - **Regole**:
    - `quantity`: `['required', ...self::PositiveQuantity]`
    - `lot_number`: `['nullable', 'string', 'max:100']`
    - `generate_lot`: `['nullable', 'boolean']`
    - `serial_numbers`: `['nullable', 'array', 'max:1000']`
    - `serial_numbers.*`: `['required', 'string', 'max:100', 'distinct']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMaterialMovementResource`
  - `id`: `$this->id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_line_id`: `$this->production_order_line_id`
  - `subcontract_order_id`: `$this->subcontract_order_id`
  - `movement_type`: `$this->movement_type`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number_ids`: `$this->serial_number_ids`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->receiveOutput()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/release`

- **Route Name**: `mfg.production_orders.release`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->releaseOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/reschedule`

- **Route Name**: `mfg.production_orders.reschedule`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@reschedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\RescheduleRequest`
  - **Regole**:
    - `planned_start_date`: `['required', 'date']`
    - `planned_end_date`: `['required', 'date', 'after_or_equal:planned_start_date']`
    - `allow_overload`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->planning->scheduleOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/start`

- **Route Name**: `mfg.production_orders.start`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionOrderController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgProductionOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `bom_id`: `$this->bom_id`
  - `routing_id`: `$this->routing_id`
  - `project_id`: `$this->project_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `planned_order_id`: `$this->planned_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `receipt_warehouse_id`: `$this->receipt_warehouse_id`
  - `status`: `$this->status`
  - `target_quantity`: `$this->target_quantity`
  - `completed_quantity`: `$this->completed_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `uom`: `$this->uom`
  - `planned_start_date`: `$this->planned_start_date->toDateString()`
  - `planned_end_date`: `$this->planned_end_date->toDateString()`
  - `actual_start_date`: `$this->actual_start_date?->toIso8601String()`
  - `actual_end_date`: `$this->actual_end_date?->toIso8601String()`
  - `standard_unit_cost`: `Money::round($this->resource->standardUnitCost(), 6)`
  - `standard_cost_total`: `$this->standard_cost_total`
  - `actual_material_cost`: `$this->actual_material_cost`
  - `actual_labor_cost`: `$this->actual_labor_cost`
  - `actual_overhead_cost`: `$this->actual_overhead_cost`
  - `actual_subcontract_cost`: `$this->actual_subcontract_cost`
  - `received_value`: `$this->received_value`
  - `wip_balance`: `$this->status === 'closed' ? '0.00' : Money::round($this->resource->wipBalance())`
  - `actual_cost_total`: `$this->actual_cost_total`
  - `variance_total`: `$this->variance_total`
  - `material_variance`: `$this->material_variance`
  - `labor_variance`: `$this->labor_variance`
  - `overhead_variance`: `$this->overhead_variance`
  - `subcontract_variance`: `$this->subcontract_variance`
  - `variance_journal_entry_id`: `$this->variance_journal_entry_id`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgProductionOrderLine $line): array => ['id' => $line->id, 'mfg_item_id' => $line->mfg_item_id, 'issue_method' => $line->issue_method, 'operation_sequence' => $line->operation_sequence, 'quantity_per_unit' => $line->quantity_per_unit, 'required_quantity' => $line->required_quantity, 'reserved_quantity' => $line->allocated_quantity, 'issued_quantity' => $line->consumed_quantity, 'open_quantity' => Money::qty($line->openQuantity()), 'uom' => $line->uom, 'standard_unit_cost' => $line->unit_cost, 'issued_cost' => $line->issued_cost, 'warehouse_id' => $line->warehouse_id])->values()->all())`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgProductionOrderOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'status' => $operation->status, 'is_subcontracted' => $operation->is_subcontracted, 'scheduled_date' => $operation->scheduled_date?->toDateString(), 'planned_setup_minutes' => $operation->planned_setup_minutes, 'planned_run_minutes' => $operation->planned_run_minutes, 'planned_labor_minutes' => $operation->planned_labor_minutes, 'actual_setup_minutes' => $operation->actual_setup_minutes, 'actual_run_minutes' => $operation->actual_run_minutes, 'actual_labor_minutes' => $operation->actual_labor_minutes, 'labor_rate' => $operation->labor_rate, 'overhead_rate' => $operation->overhead_rate, 'actual_labor_cost' => $operation->actual_labor_cost, 'actual_overhead_cost' => $operation->actual_overhead_cost, 'completed_quantity' => $operation->completed_quantity, 'scrapped_quantity' => $operation->scrapped_quantity])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->execution->startOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/production-orders/{id}/subcontract-orders`

- **Route Name**: `mfg.production_orders.subcontract`
- **Action**: `Modules\Manufacturing\Http\Controllers\SubcontractController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SendSubcontractRequest`
  - **Regole**:
    - `production_order_operation_id`: `['required', 'uuid', $this->tenantOwns('mfg_production_order_operations')]`
    - `subcontractor_contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `subcontract_warehouse_id`: `['required', 'uuid', $this->tenantExists('warehouses')]`
    - `source_warehouse_id`: `['nullable', 'uuid', 'different:subcontract_warehouse_id', $this->tenantExists('warehouses')]`
    - `quantity`: `['required', ...self::PositiveQuantity]`
    - `unit_cost`: `['nullable', ...self::Amount]`
    - `posting_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `components`: `['nullable', 'array', 'max:500']`
    - `components.*.line_id`: `['required', 'uuid', 'distinct']`
    - `components.*.quantity`: `['required', ...self::PositiveQuantity]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgSubcontractOrderResource`
  - `id`: `$this->id`
  - `subcontract_number`: `$this->subcontract_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontract_warehouse_id`: `$this->subcontract_warehouse_id`
  - `status`: `$this->status`
  - `quantity`: `$this->quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgSubcontractOrderLine $line): array => ['id' => $line->id, 'production_order_line_id' => $line->production_order_line_id, 'mfg_item_id' => $line->mfg_item_id, 'quantity_sent' => $line->quantity_sent, 'quantity_consumed' => $line->quantity_consumed, 'quantity_returned' => $line->quantity_returned])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'execute', $order`
- **Service / Action Calls**: `$this->subcontracting->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/production-orders/{id}/transactions`

- **Route Name**: `mfg.production_orders.transactions`
- **Action**: `Modules\Manufacturing\Http\Controllers\ProductionExecutionController@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgMaterialMovementResource`
  - `id`: `$this->id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_line_id`: `$this->production_order_line_id`
  - `subcontract_order_id`: `$this->subcontract_order_id`
  - `movement_type`: `$this->movement_type`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `quantity`: `$this->quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number_ids`: `$this->serial_number_ids`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgOperationConfirmationResource`
  - `id`: `$this->id`
  - `confirmation_number`: `$this->confirmation_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `shop_floor_execution_id`: `$this->shop_floor_execution_id`
  - `subcontract_order_id`: `$this->subcontract_order_id`
  - `setup_minutes`: `$this->setup_minutes`
  - `run_minutes`: `$this->run_minutes`
  - `labor_minutes`: `$this->labor_minutes`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `good_quantity`: `$this->good_quantity`
  - `scrap_quantity`: `$this->scrap_quantity`
  - `scrap_reason`: `$this->scrap_reason`
  - `is_final`: `$this->is_final`
  - `labor_cost`: `$this->labor_cost`
  - `overhead_cost`: `$this->overhead_cost`
  - `subcontract_cost`: `$this->subcontract_cost`
  - `posting_date`: `$this->posting_date->toDateString()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `confirmed_by`: `$this->confirmed_by`
  - `confirmed_at`: `$this->confirmed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/quality/inspections`

- **Route Name**: `mfg.quality.inspections`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@inspections`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgQualityInspectionResource`
  - `id`: `$this->id`
  - `inspection_number`: `$this->inspection_number`
  - `quality_plan_id`: `$this->quality_plan_id`
  - `inspection_point`: `$this->inspection_point`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `material_movement_id`: `$this->material_movement_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `inspector_id`: `$this->inspector_id`
  - `sample_size`: `$this->sample_size`
  - `defect_count`: `$this->defect_count`
  - `quantity_inspected`: `$this->quantity_inspected`
  - `quantity_accepted`: `$this->quantity_accepted`
  - `quantity_rejected`: `$this->quantity_rejected`
  - `status`: `$this->status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `characteristic_results`: `$this->characteristic_results`
  - `non_conformances`: `MfgNonConformanceResource::collection($this->whenLoaded('nonConformances'))`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgNonConformanceResource`**:
    - `id`: `$this->id`
    - `nc_number`: `$this->nc_number`
    - `quality_inspection_id`: `$this->quality_inspection_id`
    - `production_order_id`: `$this->production_order_id`
    - `production_order_operation_id`: `$this->production_order_operation_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `severity`: `$this->severity`
    - `defect_type`: `$this->defect_type`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `disposition`: `$this->disposition`
    - `corrective_action`: `$this->corrective_action`
    - `status`: `$this->status`
    - `reported_by`: `$this->reported_by`
    - `resolved_by`: `$this->resolved_by`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/quality/inspections`

- **Route Name**: `mfg.quality.record_inspection`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@recordInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\RecordQualityInspectionRequest`
  - **Regole**:
    - `quality_plan_id`: `['required', 'uuid', $this->tenantOwns('mfg_quality_plans')]`
    - `inspection_point`: `['required', 'string', 'in:receipt,operation,final']`
    - `production_order_id`: `['nullable', 'required_if:inspection_point,receipt,operation', 'uuid', $this->tenantOwns('mfg_production_orders')]`
    - `production_order_operation_id`: `['nullable', 'required_if:inspection_point,operation', 'uuid']`
    - `material_movement_id`: `['nullable', 'uuid']`
    - `sample_size`: `['nullable', 'integer', 'min:1', 'max:1000000']`
    - `defect_count`: `['nullable', 'integer', 'min:0', 'max:1000000']`
    - `quantity_inspected`: `['nullable', ...self::Quantity]`
    - `quantity_rejected`: `['nullable', ...self::Quantity]`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `characteristic_results`: `['nullable', 'array', 'max:200']`
    - `characteristic_results.*.characteristic_id`: `['required', 'uuid', 'distinct']`
    - `characteristic_results.*.measured_value`: `['required', 'numeric', 'decimal:0,4']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgQualityInspectionResource`
  - `id`: `$this->id`
  - `inspection_number`: `$this->inspection_number`
  - `quality_plan_id`: `$this->quality_plan_id`
  - `inspection_point`: `$this->inspection_point`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `material_movement_id`: `$this->material_movement_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `inspector_id`: `$this->inspector_id`
  - `sample_size`: `$this->sample_size`
  - `defect_count`: `$this->defect_count`
  - `quantity_inspected`: `$this->quantity_inspected`
  - `quantity_accepted`: `$this->quantity_accepted`
  - `quantity_rejected`: `$this->quantity_rejected`
  - `status`: `$this->status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `characteristic_results`: `$this->characteristic_results`
  - `non_conformances`: `MfgNonConformanceResource::collection($this->whenLoaded('nonConformances'))`
  - **Nested Resource `Modules\Manufacturing\Http\Resources\MfgNonConformanceResource`**:
    - `id`: `$this->id`
    - `nc_number`: `$this->nc_number`
    - `quality_inspection_id`: `$this->quality_inspection_id`
    - `production_order_id`: `$this->production_order_id`
    - `production_order_operation_id`: `$this->production_order_operation_id`
    - `mfg_item_id`: `$this->mfg_item_id`
    - `severity`: `$this->severity`
    - `defect_type`: `$this->defect_type`
    - `description`: `$this->description`
    - `quantity`: `$this->quantity`
    - `disposition`: `$this->disposition`
    - `corrective_action`: `$this->corrective_action`
    - `status`: `$this->status`
    - `reported_by`: `$this->reported_by`
    - `resolved_by`: `$this->resolved_by`
    - `resolved_at`: `$this->resolved_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quality->executeInspection()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/quality/non-conformances`

- **Route Name**: `mfg.quality.non_conformances`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@nonConformances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgNonConformanceResource`
  - `id`: `$this->id`
  - `nc_number`: `$this->nc_number`
  - `quality_inspection_id`: `$this->quality_inspection_id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `severity`: `$this->severity`
  - `defect_type`: `$this->defect_type`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `disposition`: `$this->disposition`
  - `corrective_action`: `$this->corrective_action`
  - `status`: `$this->status`
  - `reported_by`: `$this->reported_by`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled($filter))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/quality/non-conformances`

- **Route Name**: `mfg.quality.non_conformances.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@storeNonConformance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreNonConformanceRequest`
  - **Regole**:
    - `production_order_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_production_orders')]`
    - `mfg_item_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_items')]`
    - `severity`: `['required', 'string', 'in:minor,major,critical']`
    - `defect_type`: `['required', 'string', 'max:100']`
    - `description`: `['required', 'string', 'max:5000']`
    - `quantity`: `['nullable', ...self::Quantity]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgNonConformanceResource`
  - `id`: `$this->id`
  - `nc_number`: `$this->nc_number`
  - `quality_inspection_id`: `$this->quality_inspection_id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `severity`: `$this->severity`
  - `defect_type`: `$this->defect_type`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `disposition`: `$this->disposition`
  - `corrective_action`: `$this->corrective_action`
  - `status`: `$this->status`
  - `reported_by`: `$this->reported_by`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quality->recordNonConformance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/quality/non-conformances/{id}/resolve`

- **Route Name**: `mfg.quality.non_conformances.resolve`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@resolveNonConformance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ResolveNonConformanceRequest`
  - **Regole**:
    - `disposition`: `['required', 'string', 'in:' . implode(',', QualityManagementService::FinalDispositions)]`
    - `corrective_action`: `['required', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgNonConformanceResource`
  - `id`: `$this->id`
  - `nc_number`: `$this->nc_number`
  - `quality_inspection_id`: `$this->quality_inspection_id`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `severity`: `$this->severity`
  - `defect_type`: `$this->defect_type`
  - `description`: `$this->description`
  - `quantity`: `$this->quantity`
  - `disposition`: `$this->disposition`
  - `corrective_action`: `$this->corrective_action`
  - `status`: `$this->status`
  - `reported_by`: `$this->reported_by`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quality->resolveNonConformance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/quality/plans`

- **Route Name**: `mfg.quality.plans`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@plans`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgQualityPlanResource`
  - `id`: `$this->id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `inspection_type`: `$this->inspection_type`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `description`: `$this->description`
  - `acceptance_defect_limit`: `$this->acceptance_defect_limit`
  - `is_active`: `$this->is_active`
  - `characteristics`: `$this->whenLoaded('characteristics', fn() => $this->characteristics->map(static fn(MfgQualityCharacteristic $characteristic): array => ['id' => $characteristic->id, 'characteristic_name' => $characteristic->characteristic_name, 'target_value' => $characteristic->target_value, 'min_tolerance' => $characteristic->min_tolerance, 'max_tolerance' => $characteristic->max_tolerance, 'uom' => $characteristic->uom, 'inspection_method' => $characteristic->inspection_method, 'is_critical' => $characteristic->is_critical])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'characteristics'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/quality/plans`

- **Route Name**: `mfg.quality.plans.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\QualityController@storePlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreQualityPlanRequest`
  - **Regole**:
    - `plan_code`: `['required', 'string', 'max:50', Rule::unique('mfg_quality_plans', 'plan_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `name`: `['required', 'string', 'max:200']`
    - `inspection_type`: `['required', 'string', 'in:receipt,in_process,final']`
    - `mfg_item_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_items')]`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `acceptance_defect_limit`: `['nullable', 'integer', 'min:0', 'max:100000']`
    - `is_active`: `['nullable', 'boolean']`
    - `characteristics`: `['nullable', 'array', 'max:200']`
    - `characteristics.*.characteristic_name`: `['required', 'string', 'max:100']`
    - `characteristics.*.target_value`: `['nullable', 'numeric', 'decimal:0,4']`
    - `characteristics.*.min_tolerance`: `['nullable', 'numeric', 'decimal:0,4']`
    - `characteristics.*.max_tolerance`: `['nullable', 'numeric', 'decimal:0,4']`
    - `characteristics.*.uom`: `['nullable', 'string', 'max:20']`
    - `characteristics.*.inspection_method`: `['nullable', 'string', 'max:100']`
    - `characteristics.*.is_critical`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgQualityPlanResource`
  - `id`: `$this->id`
  - `plan_code`: `$this->plan_code`
  - `name`: `$this->name`
  - `inspection_type`: `$this->inspection_type`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `description`: `$this->description`
  - `acceptance_defect_limit`: `$this->acceptance_defect_limit`
  - `is_active`: `$this->is_active`
  - `characteristics`: `$this->whenLoaded('characteristics', fn() => $this->characteristics->map(static fn(MfgQualityCharacteristic $characteristic): array => ['id' => $characteristic->id, 'characteristic_name' => $characteristic->characteristic_name, 'target_value' => $characteristic->target_value, 'min_tolerance' => $characteristic->min_tolerance, 'max_tolerance' => $characteristic->max_tolerance, 'uom' => $characteristic->uom, 'inspection_method' => $characteristic->inspection_method, 'is_critical' => $characteristic->is_critical])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->quality->createPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/routings`

- **Route Name**: `mfg.routings.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mfg_item_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgRoutingResource`
  - `id`: `$this->id`
  - `routing_number`: `$this->routing_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `is_default`: `$this->is_default`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `notes`: `$this->notes`
  - `bom_id`: `$this->bom_id`
  - `operations_count`: `$this->whenCounted('operations')`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'machine_center_id' => $operation->machine_center_id, 'setup_time_minutes' => $operation->setup_time_minutes, 'run_time_minutes_per_unit' => $operation->run_time_minutes_per_unit, 'labor_time_minutes_per_unit' => $operation->labor_time_minutes_per_unit, 'is_subcontracted' => $operation->is_subcontracted, 'subcontractor_contact_id' => $operation->subcontractor_contact_id, 'subcontract_unit_cost' => $operation->subcontract_unit_cost, 'quality_plan_id' => $operation->quality_plan_id, 'operation_type' => $operation->operation_type, 'queue_time_minutes' => $operation->queue_time_minutes, 'post_operation_wait_minutes' => $operation->post_operation_wait_minutes, 'move_time_minutes' => $operation->move_time_minutes, 'overlap_transfer_batch_qty' => $operation->overlap_transfer_batch_qty, 'required_operators' => $operation->required_operators, 'alternate_work_center_ids' => $operation->alternate_work_center_ids ?? [], 'linked_quality_control_point_id' => $operation->linked_quality_control_point_id, 'work_instruction_doc_id' => $operation->work_instruction_doc_id, 'bom_components' => $operation->relationLoaded('bomComponents') ? $operation->bomComponents->map(static fn($link): array => ['bom_component_id' => $link->bom_component_id, 'backflush_on_completion' => $link->backflush_on_completion, 'notes' => $link->notes])->values()->all() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['mfgItem', 'operations']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('mfg_item_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/routings`

- **Route Name**: `mfg.routings.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateRoutingRequest`
  - **Regole**:
    - `mfg_item_id`: `[$required, 'uuid', $this->tenantOwns('mfg_items')]`
    - `bom_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_boms')]`
    - `status`: `['sometimes', 'string', 'in:draft,active,obsolete']`
    - `name`: `[$required, 'string', 'max:200']`
    - `revision`: `['nullable', 'string', 'max:20']`
    - `is_default`: `['nullable', 'boolean']`
    - `effective_from`: `['nullable', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `operations`: `[$required, 'array', 'min:1', 'max:200']`
    - `operations.*.sequence`: `['nullable', 'integer', 'min:1', 'max:99999', 'distinct']`
    - `operations.*.operation_code`: `['required', 'string', 'max:50']`
    - `operations.*.name`: `['required', 'string', 'max:200']`
    - `operations.*.description`: `['nullable', 'string', 'max:5000']`
    - `operations.*.work_center_id`: `['required', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `operations.*.machine_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `operations.*.setup_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.run_time_minutes_per_unit`: `['nullable', 'numeric', 'decimal:0,5', 'min:0', 'max:9999999']`
    - `operations.*.labor_time_minutes_per_unit`: `['nullable', ...self::Minutes]`
    - `operations.*.queue_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.wait_time_minutes`: `['nullable', ...self::Minutes]`
    - `operations.*.teardown_time_minutes`: `['nullable', ...self::Minutes]`
    - `operations.*.is_subcontracted`: `['nullable', 'boolean']`
    - `operations.*.subcontractor_contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `operations.*.subcontract_unit_cost`: `['nullable', ...self::Amount]`
    - `operations.*.quality_plan_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_quality_plans')]`
    - `operations.*.operation_type`: `['nullable', 'string', Rule::in(OperationType::values())]`
    - `operations.*.post_operation_wait_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.move_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.overlap_transfer_batch_qty`: `['nullable', ...self::Quantity]`
    - `operations.*.required_operators`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `operations.*.alternate_work_center_ids`: `['nullable', 'array', 'max:20']`
    - `operations.*.alternate_work_center_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_work_centers')]`
    - `operations.*.linked_quality_control_point_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_quality_plans')]`
    - `operations.*.work_instruction_doc_id`: `['nullable', 'uuid', $this->tenantOwns('dms_documents')]`
    - `operations.*.bom_components`: `['nullable', 'array', 'max:200']`
    - `operations.*.bom_components.*.bom_component_id`: `['required', 'uuid', 'distinct', $this->tenantOwns('mfg_bom_components')]`
    - `operations.*.bom_components.*.backflush_on_completion`: `['nullable', 'boolean']`
    - `operations.*.bom_components.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgRoutingResource`
  - `id`: `$this->id`
  - `routing_number`: `$this->routing_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `is_default`: `$this->is_default`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `notes`: `$this->notes`
  - `bom_id`: `$this->bom_id`
  - `operations_count`: `$this->whenCounted('operations')`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'machine_center_id' => $operation->machine_center_id, 'setup_time_minutes' => $operation->setup_time_minutes, 'run_time_minutes_per_unit' => $operation->run_time_minutes_per_unit, 'labor_time_minutes_per_unit' => $operation->labor_time_minutes_per_unit, 'is_subcontracted' => $operation->is_subcontracted, 'subcontractor_contact_id' => $operation->subcontractor_contact_id, 'subcontract_unit_cost' => $operation->subcontract_unit_cost, 'quality_plan_id' => $operation->quality_plan_id, 'operation_type' => $operation->operation_type, 'queue_time_minutes' => $operation->queue_time_minutes, 'post_operation_wait_minutes' => $operation->post_operation_wait_minutes, 'move_time_minutes' => $operation->move_time_minutes, 'overlap_transfer_batch_qty' => $operation->overlap_transfer_batch_qty, 'required_operators' => $operation->required_operators, 'alternate_work_center_ids' => $operation->alternate_work_center_ids ?? [], 'linked_quality_control_point_id' => $operation->linked_quality_control_point_id, 'work_instruction_doc_id' => $operation->work_instruction_doc_id, 'bom_components' => $operation->relationLoaded('bomComponents') ? $operation->bomComponents->map(static fn($link): array => ['bom_component_id' => $link->bom_component_id, 'backflush_on_completion' => $link->backflush_on_completion, 'notes' => $link->notes])->values()->all() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->routings->createRouting()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/routings/{id}`

- **Route Name**: `mfg.routings.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgRoutingResource`
  - `id`: `$this->id`
  - `routing_number`: `$this->routing_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `is_default`: `$this->is_default`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `notes`: `$this->notes`
  - `bom_id`: `$this->bom_id`
  - `operations_count`: `$this->whenCounted('operations')`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'machine_center_id' => $operation->machine_center_id, 'setup_time_minutes' => $operation->setup_time_minutes, 'run_time_minutes_per_unit' => $operation->run_time_minutes_per_unit, 'labor_time_minutes_per_unit' => $operation->labor_time_minutes_per_unit, 'is_subcontracted' => $operation->is_subcontracted, 'subcontractor_contact_id' => $operation->subcontractor_contact_id, 'subcontract_unit_cost' => $operation->subcontract_unit_cost, 'quality_plan_id' => $operation->quality_plan_id, 'operation_type' => $operation->operation_type, 'queue_time_minutes' => $operation->queue_time_minutes, 'post_operation_wait_minutes' => $operation->post_operation_wait_minutes, 'move_time_minutes' => $operation->move_time_minutes, 'overlap_transfer_batch_qty' => $operation->overlap_transfer_batch_qty, 'required_operators' => $operation->required_operators, 'alternate_work_center_ids' => $operation->alternate_work_center_ids ?? [], 'linked_quality_control_point_id' => $operation->linked_quality_control_point_id, 'work_instruction_doc_id' => $operation->work_instruction_doc_id, 'bom_components' => $operation->relationLoaded('bomComponents') ? $operation->bomComponents->map(static fn($link): array => ['bom_component_id' => $link->bom_component_id, 'backflush_on_completion' => $link->backflush_on_completion, 'notes' => $link->notes])->values()->all() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['operations.bomComponents']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/routings/{id}`

- **Route Name**: `mfg.routings.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CreateRoutingRequest`
  - **Regole**:
    - `mfg_item_id`: `[$required, 'uuid', $this->tenantOwns('mfg_items')]`
    - `bom_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_boms')]`
    - `status`: `['sometimes', 'string', 'in:draft,active,obsolete']`
    - `name`: `[$required, 'string', 'max:200']`
    - `revision`: `['nullable', 'string', 'max:20']`
    - `is_default`: `['nullable', 'boolean']`
    - `effective_from`: `['nullable', 'date']`
    - `effective_to`: `['nullable', 'date', 'after_or_equal:effective_from']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `operations`: `[$required, 'array', 'min:1', 'max:200']`
    - `operations.*.sequence`: `['nullable', 'integer', 'min:1', 'max:99999', 'distinct']`
    - `operations.*.operation_code`: `['required', 'string', 'max:50']`
    - `operations.*.name`: `['required', 'string', 'max:200']`
    - `operations.*.description`: `['nullable', 'string', 'max:5000']`
    - `operations.*.work_center_id`: `['required', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `operations.*.machine_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`
    - `operations.*.setup_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.run_time_minutes_per_unit`: `['nullable', 'numeric', 'decimal:0,5', 'min:0', 'max:9999999']`
    - `operations.*.labor_time_minutes_per_unit`: `['nullable', ...self::Minutes]`
    - `operations.*.queue_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.wait_time_minutes`: `['nullable', ...self::Minutes]`
    - `operations.*.teardown_time_minutes`: `['nullable', ...self::Minutes]`
    - `operations.*.is_subcontracted`: `['nullable', 'boolean']`
    - `operations.*.subcontractor_contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `operations.*.subcontract_unit_cost`: `['nullable', ...self::Amount]`
    - `operations.*.quality_plan_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_quality_plans')]`
    - `operations.*.operation_type`: `['nullable', 'string', Rule::in(OperationType::values())]`
    - `operations.*.post_operation_wait_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.move_time_minutes`: `['nullable', 'numeric', 'decimal:0,3', 'min:0', 'max:9999999']`
    - `operations.*.overlap_transfer_batch_qty`: `['nullable', ...self::Quantity]`
    - `operations.*.required_operators`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `operations.*.alternate_work_center_ids`: `['nullable', 'array', 'max:20']`
    - `operations.*.alternate_work_center_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_work_centers')]`
    - `operations.*.linked_quality_control_point_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_quality_plans')]`
    - `operations.*.work_instruction_doc_id`: `['nullable', 'uuid', $this->tenantOwns('dms_documents')]`
    - `operations.*.bom_components`: `['nullable', 'array', 'max:200']`
    - `operations.*.bom_components.*.bom_component_id`: `['required', 'uuid', 'distinct', $this->tenantOwns('mfg_bom_components')]`
    - `operations.*.bom_components.*.backflush_on_completion`: `['nullable', 'boolean']`
    - `operations.*.bom_components.*.notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgRoutingResource`
  - `id`: `$this->id`
  - `routing_number`: `$this->routing_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `is_default`: `$this->is_default`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `notes`: `$this->notes`
  - `bom_id`: `$this->bom_id`
  - `operations_count`: `$this->whenCounted('operations')`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'machine_center_id' => $operation->machine_center_id, 'setup_time_minutes' => $operation->setup_time_minutes, 'run_time_minutes_per_unit' => $operation->run_time_minutes_per_unit, 'labor_time_minutes_per_unit' => $operation->labor_time_minutes_per_unit, 'is_subcontracted' => $operation->is_subcontracted, 'subcontractor_contact_id' => $operation->subcontractor_contact_id, 'subcontract_unit_cost' => $operation->subcontract_unit_cost, 'quality_plan_id' => $operation->quality_plan_id, 'operation_type' => $operation->operation_type, 'queue_time_minutes' => $operation->queue_time_minutes, 'post_operation_wait_minutes' => $operation->post_operation_wait_minutes, 'move_time_minutes' => $operation->move_time_minutes, 'overlap_transfer_batch_qty' => $operation->overlap_transfer_batch_qty, 'required_operators' => $operation->required_operators, 'alternate_work_center_ids' => $operation->alternate_work_center_ids ?? [], 'linked_quality_control_point_id' => $operation->linked_quality_control_point_id, 'work_instruction_doc_id' => $operation->work_instruction_doc_id, 'bom_components' => $operation->relationLoaded('bomComponents') ? $operation->bomComponents->map(static fn($link): array => ['bom_component_id' => $link->bom_component_id, 'backflush_on_completion' => $link->backflush_on_completion, 'notes' => $link->notes])->values()->all() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'operations.bomComponents'`
- **Service / Action Calls**: `$this->engineering->redefineRouting()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/routings/{id}`

- **Route Name**: `mfg.routings.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => 'The routing is used by a production version.', 'errors' => ['routing' => ['The routing is used by a production version.']]], 409)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($routing->productionVersions()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/routings/{id}/calculate-lead-time-and-cost`

- **Route Name**: `mfg.routings.calculate`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@calculate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CalculateRoutingRequest`
  - **Regole**:
    - `quantity`: `['nullable', ...self::PositiveQuantity]`
    - `include_overlap`: `['nullable', 'boolean']`
    - `start_datetime`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $result])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calculator->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/routings/{id}/clone-revision`

- **Route Name**: `mfg.routings.clone_revision`
- **Action**: `Modules\Manufacturing\Http\Controllers\RoutingController@cloneRevision`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CloneRoutingRevisionRequest`
  - **Regole**:
    - `revision`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgRoutingResource`
  - `id`: `$this->id`
  - `routing_number`: `$this->routing_number`
  - `mfg_item_id`: `$this->mfg_item_id`
  - `item_code`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->item_code)`
  - `item_name`: `$this->whenLoaded('mfgItem', fn() => $this->mfgItem?->name)`
  - `name`: `$this->name`
  - `revision`: `$this->revision`
  - `status`: `$this->status`
  - `is_default`: `$this->is_default`
  - `effective_from`: `$this->effective_from?->toDateString()`
  - `effective_to`: `$this->effective_to?->toDateString()`
  - `notes`: `$this->notes`
  - `bom_id`: `$this->bom_id`
  - `operations_count`: `$this->whenCounted('operations')`
  - `operations`: `$this->whenLoaded('operations', fn() => $this->operations->map(static fn(MfgOperation $operation): array => ['id' => $operation->id, 'sequence' => $operation->sequence, 'operation_code' => $operation->operation_code, 'name' => $operation->name, 'work_center_id' => $operation->work_center_id, 'machine_center_id' => $operation->machine_center_id, 'setup_time_minutes' => $operation->setup_time_minutes, 'run_time_minutes_per_unit' => $operation->run_time_minutes_per_unit, 'labor_time_minutes_per_unit' => $operation->labor_time_minutes_per_unit, 'is_subcontracted' => $operation->is_subcontracted, 'subcontractor_contact_id' => $operation->subcontractor_contact_id, 'subcontract_unit_cost' => $operation->subcontract_unit_cost, 'quality_plan_id' => $operation->quality_plan_id, 'operation_type' => $operation->operation_type, 'queue_time_minutes' => $operation->queue_time_minutes, 'post_operation_wait_minutes' => $operation->post_operation_wait_minutes, 'move_time_minutes' => $operation->move_time_minutes, 'overlap_transfer_batch_qty' => $operation->overlap_transfer_batch_qty, 'required_operators' => $operation->required_operators, 'alternate_work_center_ids' => $operation->alternate_work_center_ids ?? [], 'linked_quality_control_point_id' => $operation->linked_quality_control_point_id, 'work_instruction_doc_id' => $operation->work_instruction_doc_id, 'bom_components' => $operation->relationLoaded('bomComponents') ? $operation->bomComponents->map(static fn($link): array => ['bom_component_id' => $link->bom_component_id, 'backflush_on_completion' => $link->backflush_on_completion, 'notes' => $link->notes])->values()->all() : []])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'operations.bomComponents'`
- **Service / Action Calls**: `$this->engineering->cloneRevision()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/settings/accounting`

- **Route Name**: `mfg.settings.accounting`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->codes()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/settings/accounting`

- **Route Name**: `mfg.settings.accounting.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\ManufacturingSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\UpdateAccountingSettingsRequest`
  - **Regole**:
    - `__raw__`: `$rules = [];
foreach (MfgAccountingSetting::AccountRoles as $role) {
    $rules[$role . '_account_code'] = ['sometimes', 'nullable', 'string', 'max:50', 'regex:/^[A-Za-z0-9.\-_]+$/'];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->codes()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $settings`
- **Service / Action Calls**: `$this->masterData->accountingSettings()`, `$this->masterData->updateAccountingSettings()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/shop-floor/executions`

- **Route Name**: `mfg.shop_floor.executions`
- **Action**: `Modules\Manufacturing\Http\Controllers\ShopFloorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `production_order_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgShopFloorExecutionResource`
  - `id`: `$this->id`
  - `execution_number`: `$this->execution_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `work_center_id`: `$this->work_center_id`
  - `operator_id`: `$this->operator_id`
  - `machine_id`: `$this->machine_id`
  - `status`: `$this->status`
  - `good_units`: `$this->good_units`
  - `scrap_units`: `$this->scrap_units`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `downtime_reason`: `$this->downtime_reason`
  - `confirmation_id`: `$this->confirmation_id`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('production_order_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/shop-floor/executions`

- **Route Name**: `mfg.shop_floor.record_execution`
- **Action**: `Modules\Manufacturing\Http\Controllers\ShopFloorController@recordExecution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StartExecutionRequest`
  - **Regole**:
    - `production_order_operation_id`: `['required', 'uuid', $this->tenantOwns('mfg_production_order_operations')]`
    - `operator_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `machine_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_machine_centers')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgShopFloorExecutionResource`
  - `id`: `$this->id`
  - `execution_number`: `$this->execution_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `work_center_id`: `$this->work_center_id`
  - `operator_id`: `$this->operator_id`
  - `machine_id`: `$this->machine_id`
  - `status`: `$this->status`
  - `good_units`: `$this->good_units`
  - `scrap_units`: `$this->scrap_units`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `downtime_reason`: `$this->downtime_reason`
  - `confirmation_id`: `$this->confirmation_id`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'execute', $this->owned(MfgProductionOrder::class, (string`
- **Service / Action Calls**: `$this->shopFloor->startExecution()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/shop-floor/executions/{id}/complete`

- **Route Name**: `mfg.shop_floor.complete_execution`
- **Action**: `Modules\Manufacturing\Http\Controllers\ShopFloorController@completeExecution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\CompleteExecutionRequest`
  - **Regole**:
    - `good_units`: `['required', ...self::Quantity]`
    - `scrap_units`: `['nullable', ...self::Quantity]`
    - `scrap_reason`: `['nullable', 'string', 'max:255']`
    - `setup_minutes`: `['nullable', ...self::Minutes]`
    - `labor_minutes`: `['nullable', ...self::Minutes]`
    - `is_final`: `['nullable', 'boolean']`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgShopFloorExecutionResource`
  - `id`: `$this->id`
  - `execution_number`: `$this->execution_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `work_center_id`: `$this->work_center_id`
  - `operator_id`: `$this->operator_id`
  - `machine_id`: `$this->machine_id`
  - `status`: `$this->status`
  - `good_units`: `$this->good_units`
  - `scrap_units`: `$this->scrap_units`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `downtime_reason`: `$this->downtime_reason`
  - `confirmation_id`: `$this->confirmation_id`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shopFloor->completeExecution()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/shop-floor/executions/{id}/downtime`

- **Route Name**: `mfg.shop_floor.record_downtime`
- **Action**: `Modules\Manufacturing\Http\Controllers\ShopFloorController@recordDowntime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\RecordDowntimeRequest`
  - **Regole**:
    - `downtime_minutes`: `['required', 'numeric', 'decimal:0,2', 'gt:0', 'max:100000']`
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgShopFloorExecutionResource`
  - `id`: `$this->id`
  - `execution_number`: `$this->execution_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `work_center_id`: `$this->work_center_id`
  - `operator_id`: `$this->operator_id`
  - `machine_id`: `$this->machine_id`
  - `status`: `$this->status`
  - `good_units`: `$this->good_units`
  - `scrap_units`: `$this->scrap_units`
  - `downtime_minutes`: `$this->downtime_minutes`
  - `downtime_reason`: `$this->downtime_reason`
  - `confirmation_id`: `$this->confirmation_id`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->shopFloor->recordDowntime()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/subcontract-orders`

- **Route Name**: `mfg.subcontract_orders.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\SubcontractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `production_order_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgSubcontractOrderResource`
  - `id`: `$this->id`
  - `subcontract_number`: `$this->subcontract_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontract_warehouse_id`: `$this->subcontract_warehouse_id`
  - `status`: `$this->status`
  - `quantity`: `$this->quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgSubcontractOrderLine $line): array => ['id' => $line->id, 'production_order_line_id' => $line->production_order_line_id, 'mfg_item_id' => $line->mfg_item_id, 'quantity_sent' => $line->quantity_sent, 'quantity_consumed' => $line->quantity_consumed, 'quantity_returned' => $line->quantity_returned])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('production_order_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/subcontract-orders/{id}`

- **Route Name**: `mfg.subcontract_orders.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\SubcontractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgSubcontractOrderResource`
  - `id`: `$this->id`
  - `subcontract_number`: `$this->subcontract_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontract_warehouse_id`: `$this->subcontract_warehouse_id`
  - `status`: `$this->status`
  - `quantity`: `$this->quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgSubcontractOrderLine $line): array => ['id' => $line->id, 'production_order_line_id' => $line->production_order_line_id, 'mfg_item_id' => $line->mfg_item_id, 'quantity_sent' => $line->quantity_sent, 'quantity_consumed' => $line->quantity_consumed, 'quantity_returned' => $line->quantity_returned])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/subcontract-orders/{id}/cancel`

- **Route Name**: `mfg.subcontract_orders.cancel`
- **Action**: `Modules\Manufacturing\Http\Controllers\SubcontractController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgSubcontractOrderResource`
  - `id`: `$this->id`
  - `subcontract_number`: `$this->subcontract_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontract_warehouse_id`: `$this->subcontract_warehouse_id`
  - `status`: `$this->status`
  - `quantity`: `$this->quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgSubcontractOrderLine $line): array => ['id' => $line->id, 'production_order_line_id' => $line->production_order_line_id, 'mfg_item_id' => $line->mfg_item_id, 'quantity_sent' => $line->quantity_sent, 'quantity_consumed' => $line->quantity_consumed, 'quantity_returned' => $line->quantity_returned])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->subcontracting->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/subcontract-orders/{id}/receive`

- **Route Name**: `mfg.subcontract_orders.receive`
- **Action**: `Modules\Manufacturing\Http\Controllers\SubcontractController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ReceiveSubcontractRequest`
  - **Regole**:
    - `good_quantity`: `['required', ...self::Quantity]`
    - `scrap_quantity`: `['nullable', ...self::Quantity]`
    - `posting_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgSubcontractOrderResource`
  - `id`: `$this->id`
  - `subcontract_number`: `$this->subcontract_number`
  - `production_order_id`: `$this->production_order_id`
  - `production_order_operation_id`: `$this->production_order_operation_id`
  - `subcontractor_contact_id`: `$this->subcontractor_contact_id`
  - `source_warehouse_id`: `$this->source_warehouse_id`
  - `subcontract_warehouse_id`: `$this->subcontract_warehouse_id`
  - `status`: `$this->status`
  - `quantity`: `$this->quantity`
  - `received_quantity`: `$this->received_quantity`
  - `scrapped_quantity`: `$this->scrapped_quantity`
  - `unit_cost`: `$this->unit_cost`
  - `total_cost`: `$this->total_cost`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(MfgSubcontractOrderLine $line): array => ['id' => $line->id, 'production_order_line_id' => $line->production_order_line_id, 'mfg_item_id' => $line->mfg_item_id, 'quantity_sent' => $line->quantity_sent, 'quantity_consumed' => $line->quantity_consumed, 'quantity_returned' => $line->quantity_returned])->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->subcontracting->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/work-centers`

- **Route Name**: `mfg.work_centers.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkCenterResource`
  - `id`: `$this->id`
  - `work_center_code`: `$this->work_center_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `department_code`: `$this->department_code`
  - `capacity_hours_per_day`: `$this->capacity_hours_per_day`
  - `efficiency_rate`: `$this->efficiency_rate`
  - `availability_rate`: `$this->availability_rate`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `hourly_overhead_rate`: `$this->hourly_overhead_rate`
  - `status`: `$this->status`
  - `efficiency_factor_percent`: `$this->efficiency_rate`
  - `hourly_labor_cost_rate`: `$this->hourly_cost_rate`
  - `warehouse_id`: `$this->warehouse_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `parent_work_center_id`: `$this->parent_work_center_id`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `oee_target_percent`: `$this->oee_target_percent`
  - `availability_target_percent`: `$this->availability_target_percent`
  - `performance_target_percent`: `$this->performance_target_percent`
  - `quality_target_percent`: `$this->quality_target_percent`
  - `hourly_setup_cost_rate`: `$this->hourly_setup_cost_rate`
  - `hourly_machine_run_cost_rate`: `$this->hourly_machine_run_cost_rate`
  - `currency_code`: `$this->currency_code`
  - `default_queue_wait_minutes`: `$this->default_queue_wait_minutes`
  - `default_move_time_minutes`: `$this->default_move_time_minutes`
  - `alternate_work_center_ids`: `$this->alternate_work_center_ids ?? []`
  - `calendar`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkCenterShift $shift): array => ['weekday' => $shift->weekday, 'available_hours' => $shift->available_hours])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'shifts'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/work-centers`

- **Route Name**: `mfg.work_centers.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreWorkCenterRequest`
  - **Regole**:
    - `work_center_code`: `[$required, 'string', 'max:50', Rule::unique('mfg_work_centers', 'work_center_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `department_code`: `['nullable', 'string', 'max:50']`
    - `capacity_hours_per_day`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:24']`
    - `efficiency_rate`: `['sometimes', 'numeric', 'decimal:0,2', 'gt:0', 'max:200']`
    - `availability_rate`: `['sometimes', 'numeric', 'decimal:0,2', 'gt:0', 'max:100']`
    - `hourly_cost_rate`: `['sometimes', ...self::Amount]`
    - `hourly_overhead_rate`: `['sometimes', ...self::Amount]`
    - `status`: `['sometimes', 'string', Rule::in(WorkCenterStatus::values())]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `working_calendar_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_working_calendars')]`
    - `parent_work_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `parallel_capacity_units`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `oee_target_percent`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `availability_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `performance_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `quality_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `hourly_setup_cost_rate`: `['sometimes', ...self::Amount]`
    - `hourly_machine_run_cost_rate`: `['sometimes', ...self::Amount]`
    - `currency_code`: `['sometimes', 'string', 'size:3', 'alpha']`
    - `default_queue_wait_minutes`: `['sometimes', 'integer', 'min:0', 'max:9999999']`
    - `default_move_time_minutes`: `['sometimes', 'integer', 'min:0', 'max:9999999']`
    - `alternate_work_center_ids`: `['nullable', 'array', 'max:20']`
    - `alternate_work_center_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_work_centers')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkCenterResource`
  - `id`: `$this->id`
  - `work_center_code`: `$this->work_center_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `department_code`: `$this->department_code`
  - `capacity_hours_per_day`: `$this->capacity_hours_per_day`
  - `efficiency_rate`: `$this->efficiency_rate`
  - `availability_rate`: `$this->availability_rate`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `hourly_overhead_rate`: `$this->hourly_overhead_rate`
  - `status`: `$this->status`
  - `efficiency_factor_percent`: `$this->efficiency_rate`
  - `hourly_labor_cost_rate`: `$this->hourly_cost_rate`
  - `warehouse_id`: `$this->warehouse_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `parent_work_center_id`: `$this->parent_work_center_id`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `oee_target_percent`: `$this->oee_target_percent`
  - `availability_target_percent`: `$this->availability_target_percent`
  - `performance_target_percent`: `$this->performance_target_percent`
  - `quality_target_percent`: `$this->quality_target_percent`
  - `hourly_setup_cost_rate`: `$this->hourly_setup_cost_rate`
  - `hourly_machine_run_cost_rate`: `$this->hourly_machine_run_cost_rate`
  - `currency_code`: `$this->currency_code`
  - `default_queue_wait_minutes`: `$this->default_queue_wait_minutes`
  - `default_move_time_minutes`: `$this->default_move_time_minutes`
  - `alternate_work_center_ids`: `$this->alternate_work_center_ids ?? []`
  - `calendar`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkCenterShift $shift): array => ['weekday' => $shift->weekday, 'available_hours' => $shift->available_hours])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->assertWorkCenterReferences()`, `$this->masterData->createWorkCenter()`, `$this->engineering->workCenterSaved()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/work-centers/{id}`

- **Route Name**: `mfg.work_centers.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkCenterResource`
  - `id`: `$this->id`
  - `work_center_code`: `$this->work_center_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `department_code`: `$this->department_code`
  - `capacity_hours_per_day`: `$this->capacity_hours_per_day`
  - `efficiency_rate`: `$this->efficiency_rate`
  - `availability_rate`: `$this->availability_rate`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `hourly_overhead_rate`: `$this->hourly_overhead_rate`
  - `status`: `$this->status`
  - `efficiency_factor_percent`: `$this->efficiency_rate`
  - `hourly_labor_cost_rate`: `$this->hourly_cost_rate`
  - `warehouse_id`: `$this->warehouse_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `parent_work_center_id`: `$this->parent_work_center_id`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `oee_target_percent`: `$this->oee_target_percent`
  - `availability_target_percent`: `$this->availability_target_percent`
  - `performance_target_percent`: `$this->performance_target_percent`
  - `quality_target_percent`: `$this->quality_target_percent`
  - `hourly_setup_cost_rate`: `$this->hourly_setup_cost_rate`
  - `hourly_machine_run_cost_rate`: `$this->hourly_machine_run_cost_rate`
  - `currency_code`: `$this->currency_code`
  - `default_queue_wait_minutes`: `$this->default_queue_wait_minutes`
  - `default_move_time_minutes`: `$this->default_move_time_minutes`
  - `alternate_work_center_ids`: `$this->alternate_work_center_ids ?? []`
  - `calendar`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkCenterShift $shift): array => ['weekday' => $shift->weekday, 'available_hours' => $shift->available_hours])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'shifts'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/work-centers/{id}`

- **Route Name**: `mfg.work_centers.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreWorkCenterRequest`
  - **Regole**:
    - `work_center_code`: `[$required, 'string', 'max:50', Rule::unique('mfg_work_centers', 'work_center_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `description`: `['nullable', 'string', 'max:5000']`
    - `department_code`: `['nullable', 'string', 'max:50']`
    - `capacity_hours_per_day`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:24']`
    - `efficiency_rate`: `['sometimes', 'numeric', 'decimal:0,2', 'gt:0', 'max:200']`
    - `availability_rate`: `['sometimes', 'numeric', 'decimal:0,2', 'gt:0', 'max:100']`
    - `hourly_cost_rate`: `['sometimes', ...self::Amount]`
    - `hourly_overhead_rate`: `['sometimes', ...self::Amount]`
    - `status`: `['sometimes', 'string', Rule::in(WorkCenterStatus::values())]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantOwns('cost_centers')]`
    - `working_calendar_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_working_calendars')]`
    - `parent_work_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`
    - `parallel_capacity_units`: `['sometimes', 'integer', 'min:1', 'max:1000']`
    - `oee_target_percent`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `availability_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `performance_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `quality_target_percent`: `['nullable', 'numeric', 'decimal:0,2', 'min:0', 'max:100']`
    - `hourly_setup_cost_rate`: `['sometimes', ...self::Amount]`
    - `hourly_machine_run_cost_rate`: `['sometimes', ...self::Amount]`
    - `currency_code`: `['sometimes', 'string', 'size:3', 'alpha']`
    - `default_queue_wait_minutes`: `['sometimes', 'integer', 'min:0', 'max:9999999']`
    - `default_move_time_minutes`: `['sometimes', 'integer', 'min:0', 'max:9999999']`
    - `alternate_work_center_ids`: `['nullable', 'array', 'max:20']`
    - `alternate_work_center_ids.*`: `['uuid', 'distinct', $this->tenantOwns('mfg_work_centers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkCenterResource`
  - `id`: `$this->id`
  - `work_center_code`: `$this->work_center_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `department_code`: `$this->department_code`
  - `capacity_hours_per_day`: `$this->capacity_hours_per_day`
  - `efficiency_rate`: `$this->efficiency_rate`
  - `availability_rate`: `$this->availability_rate`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `hourly_overhead_rate`: `$this->hourly_overhead_rate`
  - `status`: `$this->status`
  - `efficiency_factor_percent`: `$this->efficiency_rate`
  - `hourly_labor_cost_rate`: `$this->hourly_cost_rate`
  - `warehouse_id`: `$this->warehouse_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `parent_work_center_id`: `$this->parent_work_center_id`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `oee_target_percent`: `$this->oee_target_percent`
  - `availability_target_percent`: `$this->availability_target_percent`
  - `performance_target_percent`: `$this->performance_target_percent`
  - `quality_target_percent`: `$this->quality_target_percent`
  - `hourly_setup_cost_rate`: `$this->hourly_setup_cost_rate`
  - `hourly_machine_run_cost_rate`: `$this->hourly_machine_run_cost_rate`
  - `currency_code`: `$this->currency_code`
  - `default_queue_wait_minutes`: `$this->default_queue_wait_minutes`
  - `default_move_time_minutes`: `$this->default_move_time_minutes`
  - `alternate_work_center_ids`: `$this->alternate_work_center_ids ?? []`
  - `calendar`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkCenterShift $shift): array => ['weekday' => $shift->weekday, 'available_hours' => $shift->available_hours])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'shifts'`
- **Service / Action Calls**: `$this->engineering->assertWorkCenterReferences()`, `$this->masterData->updateWorkCenter()`, `$this->engineering->workCenterSaved()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/work-centers/{id}`

- **Route Name**: `mfg.work_centers.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => 'The work centre has sub work centres or routing operations.', 'errors' => ['work_center' => ['The work centre has sub work centres or routing operations.']]], 409)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($inUse)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/work-centers/{id}/calendar`

- **Route Name**: `mfg.work_centers.calendar`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@setCalendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\SetWorkCenterCalendarRequest`
  - **Regole**:
    - `days`: `['required', 'array', 'min:1', 'max:7']`
    - `days.*.weekday`: `['required', 'integer', 'between:1,7', 'distinct']`
    - `days.*.available_hours`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkCenterResource`
  - `id`: `$this->id`
  - `work_center_code`: `$this->work_center_code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `department_code`: `$this->department_code`
  - `capacity_hours_per_day`: `$this->capacity_hours_per_day`
  - `efficiency_rate`: `$this->efficiency_rate`
  - `availability_rate`: `$this->availability_rate`
  - `hourly_cost_rate`: `$this->hourly_cost_rate`
  - `hourly_overhead_rate`: `$this->hourly_overhead_rate`
  - `status`: `$this->status`
  - `efficiency_factor_percent`: `$this->efficiency_rate`
  - `hourly_labor_cost_rate`: `$this->hourly_cost_rate`
  - `warehouse_id`: `$this->warehouse_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `working_calendar_id`: `$this->working_calendar_id`
  - `parent_work_center_id`: `$this->parent_work_center_id`
  - `parallel_capacity_units`: `$this->parallel_capacity_units`
  - `oee_target_percent`: `$this->oee_target_percent`
  - `availability_target_percent`: `$this->availability_target_percent`
  - `performance_target_percent`: `$this->performance_target_percent`
  - `quality_target_percent`: `$this->quality_target_percent`
  - `hourly_setup_cost_rate`: `$this->hourly_setup_cost_rate`
  - `hourly_machine_run_cost_rate`: `$this->hourly_machine_run_cost_rate`
  - `currency_code`: `$this->currency_code`
  - `default_queue_wait_minutes`: `$this->default_queue_wait_minutes`
  - `default_move_time_minutes`: `$this->default_move_time_minutes`
  - `alternate_work_center_ids`: `$this->alternate_work_center_ids ?? []`
  - `calendar`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkCenterShift $shift): array => ['weekday' => $shift->weekday, 'available_hours' => $shift->available_hours])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workCenters->setCalendar()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/work-centers/{id}/calendar-exceptions`

- **Route Name**: `mfg.work_centers.exceptions.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@storeException`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\StoreCalendarExceptionRequest`
  - **Regole**:
    - `calendar_date`: `['required', 'date']`
    - `available_hours`: `['required', 'numeric', 'decimal:0,2', 'min:0', 'max:24']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $day], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workCenters->setException()`, `$this->workCenters->capacity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/work-centers/{id}/capacity`

- **Route Name**: `mfg.work_centers.capacity`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@capacity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\DateRangeRequest`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->workCenters->capacity($this->owned(MfgWorkCenter::class, $id), (string) $data['from'], (string) $data['to'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workCenters->capacity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/work-centers/{id}/hierarchy`

- **Route Name**: `mfg.work_centers.hierarchy`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkCenterController@hierarchy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->engineering->hierarchy($this->owned(MfgWorkCenter::class, $id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->hierarchy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/working-calendars`

- **Route Name**: `mfg.working_calendars.index`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkingCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `country_code`: `$this->country_code`
  - `region_code`: `$this->region_code`
  - `inherit_holiday_calendar_id`: `$this->inherit_holiday_calendar_id`
  - `is_default`: `$this->is_default`
  - `shifts`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkingCalendarShift $shift): array => ['day_of_week' => $shift->day_of_week, 'shift_code' => $shift->shift_code, 'start_time' => $shift->start_time, 'end_time' => $shift->end_time, 'crosses_midnight' => $shift->crosses_midnight, 'break_minutes' => $shift->break_minutes, 'net_available_minutes' => $shift->net_available_minutes, 'labor_multiplier' => $shift->labor_multiplier])->values()->all())`
  - `closures`: `$this->whenLoaded('closures', fn() => $this->closures->map(static fn(MfgWorkingCalendarClosure $closure): array => ['starts_on' => $closure->starts_on->toDateString(), 'ends_on' => $closure->ends_on->toDateString(), 'reason' => $closure->reason])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['shifts', 'closures']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/manufacturing/working-calendars`

- **Route Name**: `mfg.working_calendars.store`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ConfigureWorkingCalendarRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique('mfg_working_calendars', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `timezone`: `['sometimes', 'timezone']`
    - `country_code`: `['sometimes', 'string', 'in:CH,IT,ch,it']`
    - `region_code`: `['nullable', 'string', 'alpha', 'min:2', 'max:3']`
    - `inherit_holiday_calendar_id`: `['nullable', 'uuid', $this->tenantOwns('hr_holiday_calendars')]`
    - `is_default`: `['sometimes', 'boolean']`
    - `shifts`: `['sometimes', 'array', 'max:60']`
    - `shifts.*.day_of_week`: `['required', 'integer', 'between:1,7']`
    - `shifts.*.shift_code`: `['required', 'string', 'max:30']`
    - `shifts.*.start_time`: `$time`
    - `shifts.*.end_time`: `$time`
    - `shifts.*.break_minutes`: `['nullable', 'integer', 'min:0', 'max:720']`
    - `shifts.*.labor_multiplier`: `['nullable', 'numeric', 'decimal:0,4', 'min:0', 'max:10']`
    - `closures`: `['sometimes', 'array', 'max:200']`
    - `closures.*.starts_on`: `['required', 'date']`
    - `closures.*.ends_on`: `['required', 'date', 'after_or_equal:closures.*.starts_on']`
    - `closures.*.reason`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkingCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `country_code`: `$this->country_code`
  - `region_code`: `$this->region_code`
  - `inherit_holiday_calendar_id`: `$this->inherit_holiday_calendar_id`
  - `is_default`: `$this->is_default`
  - `shifts`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkingCalendarShift $shift): array => ['day_of_week' => $shift->day_of_week, 'shift_code' => $shift->shift_code, 'start_time' => $shift->start_time, 'end_time' => $shift->end_time, 'crosses_midnight' => $shift->crosses_midnight, 'break_minutes' => $shift->break_minutes, 'net_available_minutes' => $shift->net_available_minutes, 'labor_multiplier' => $shift->labor_multiplier])->values()->all())`
  - `closures`: `$this->whenLoaded('closures', fn() => $this->closures->map(static fn(MfgWorkingCalendarClosure $closure): array => ['starts_on' => $closure->starts_on->toDateString(), 'ends_on' => $closure->ends_on->toDateString(), 'reason' => $closure->reason])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->configureCalendar()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/working-calendars/{id}`

- **Route Name**: `mfg.working_calendars.show`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkingCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `country_code`: `$this->country_code`
  - `region_code`: `$this->region_code`
  - `inherit_holiday_calendar_id`: `$this->inherit_holiday_calendar_id`
  - `is_default`: `$this->is_default`
  - `shifts`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkingCalendarShift $shift): array => ['day_of_week' => $shift->day_of_week, 'shift_code' => $shift->shift_code, 'start_time' => $shift->start_time, 'end_time' => $shift->end_time, 'crosses_midnight' => $shift->crosses_midnight, 'break_minutes' => $shift->break_minutes, 'net_available_minutes' => $shift->net_available_minutes, 'labor_multiplier' => $shift->labor_multiplier])->values()->all())`
  - `closures`: `$this->whenLoaded('closures', fn() => $this->closures->map(static fn(MfgWorkingCalendarClosure $closure): array => ['starts_on' => $closure->starts_on->toDateString(), 'ends_on' => $closure->ends_on->toDateString(), 'reason' => $closure->reason])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['shifts', 'closures']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/manufacturing/working-calendars/{id}`

- **Route Name**: `mfg.working_calendars.update`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\ConfigureWorkingCalendarRequest`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:50', Rule::unique('mfg_working_calendars', 'code')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `timezone`: `['sometimes', 'timezone']`
    - `country_code`: `['sometimes', 'string', 'in:CH,IT,ch,it']`
    - `region_code`: `['nullable', 'string', 'alpha', 'min:2', 'max:3']`
    - `inherit_holiday_calendar_id`: `['nullable', 'uuid', $this->tenantOwns('hr_holiday_calendars')]`
    - `is_default`: `['sometimes', 'boolean']`
    - `shifts`: `['sometimes', 'array', 'max:60']`
    - `shifts.*.day_of_week`: `['required', 'integer', 'between:1,7']`
    - `shifts.*.shift_code`: `['required', 'string', 'max:30']`
    - `shifts.*.start_time`: `$time`
    - `shifts.*.end_time`: `$time`
    - `shifts.*.break_minutes`: `['nullable', 'integer', 'min:0', 'max:720']`
    - `shifts.*.labor_multiplier`: `['nullable', 'numeric', 'decimal:0,4', 'min:0', 'max:10']`
    - `closures`: `['sometimes', 'array', 'max:200']`
    - `closures.*.starts_on`: `['required', 'date']`
    - `closures.*.ends_on`: `['required', 'date', 'after_or_equal:closures.*.starts_on']`
    - `closures.*.reason`: `['nullable', 'string', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Manufacturing\Http\Resources\MfgWorkingCalendarResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `timezone`: `$this->timezone`
  - `country_code`: `$this->country_code`
  - `region_code`: `$this->region_code`
  - `inherit_holiday_calendar_id`: `$this->inherit_holiday_calendar_id`
  - `is_default`: `$this->is_default`
  - `shifts`: `$this->whenLoaded('shifts', fn() => $this->shifts->map(static fn(MfgWorkingCalendarShift $shift): array => ['day_of_week' => $shift->day_of_week, 'shift_code' => $shift->shift_code, 'start_time' => $shift->start_time, 'end_time' => $shift->end_time, 'crosses_midnight' => $shift->crosses_midnight, 'break_minutes' => $shift->break_minutes, 'net_available_minutes' => $shift->net_available_minutes, 'labor_multiplier' => $shift->labor_multiplier])->values()->all())`
  - `closures`: `$this->whenLoaded('closures', fn() => $this->closures->map(static fn(MfgWorkingCalendarClosure $closure): array => ['starts_on' => $closure->starts_on->toDateString(), 'ends_on' => $closure->ends_on->toDateString(), 'reason' => $closure->reason])->values()->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->engineering->configureCalendar()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/manufacturing/working-calendars/{id}`

- **Route Name**: `mfg.working_calendars.destroy`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 409)
- **Inline Response**: `response()->json(['message' => 'The calendar is used by a work centre.', 'errors' => ['working_calendar_id' => ['The calendar is used by a work centre.']]], 409)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (MfgWorkCenter::query()->where('tenant_id', $this->tenantId())->where('working_calendar_id', $calendar->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/manufacturing/working-calendars/{id}/preview-days`

- **Route Name**: `mfg.working_calendars.preview_days`
- **Action**: `Modules\Manufacturing\Http\Controllers\WorkingCalendarController@previewDays`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:manufacturing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Manufacturing\Http\Requests\DateRangeRequest`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `work_center_id`: `['nullable', 'uuid', $this->tenantOwns('mfg_work_centers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $days])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolver->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($from->diffInDays($to, true) > 365)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

