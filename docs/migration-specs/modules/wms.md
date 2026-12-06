# Modulo: WMS

Totale endpoint: **203**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/wms/carrier-services` | `api.v1.wms.carrier-services.index` | `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/carrier-services` | `api.v1.wms.carrier-services.store` | `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/carrier-services/{id}` | `api.v1.wms.carrier-services.show` | `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/carrier-services/{id}` | `api.v1.wms.carrier-services.update` | `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/carrier-services/{id}` | `api.v1.wms.carrier-services.destroy` | `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/cross-dock-orders` | `api.v1.wms.cross-dock-orders.index` | `Modules\Wms\Http\Controllers\CrossDockController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders` | `api.v1.wms.cross-dock-orders.store` | `Modules\Wms\Http\Controllers\CrossDockController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/cross-dock-orders/{id}` | `api.v1.wms.cross-dock-orders.show` | `Modules\Wms\Http\Controllers\CrossDockController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/cross-dock-orders/{id}` | `api.v1.wms.cross-dock-orders.update` | `Modules\Wms\Http\Controllers\CrossDockController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/cross-dock-orders/{id}` | `api.v1.wms.cross-dock-orders.destroy` | `Modules\Wms\Http\Controllers\CrossDockController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders/{id}/adr-check` | `api.v1.wms.cross-dock-orders.adr-check` | `Modules\Wms\Http\Controllers\CrossDockController@adrCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders/{id}/allocate` | `api.v1.wms.cross-dock-orders.allocate` | `Modules\Wms\Http\Controllers\CrossDockController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders/{id}/cancel` | `api.v1.wms.cross-dock-orders.cancel` | `Modules\Wms\Http\Controllers\CrossDockController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders/{id}/receive` | `api.v1.wms.cross-dock-orders.receive` | `Modules\Wms\Http\Controllers\CrossDockController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/cross-dock-orders/{id}/ship` | `api.v1.wms.cross-dock-orders.ship` | `Modules\Wms\Http\Controllers\CrossDockController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/dashboard` | `api.v1.wms.dashboard` | `Modules\Wms\Http\Controllers\DashboardController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/devices` | `api.v1.wms.scanning.devices.index` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/devices/register` | `api.v1.wms.scanning.devices.register` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/devices/{id}` | `api.v1.wms.scanning.devices.show` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/devices/{id}` | `api.v1.wms.scanning.devices.update` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/devices/{id}` | `api.v1.wms.scanning.devices.destroy` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/devices/{id}/heartbeat` | `api.v1.wms.scanning.devices.heartbeat` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@heartbeat` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/devices/{id}/provisioning` | `api.v1.wms.scanning.devices.provisioning` | `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@provisioning` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/dock-appointments` | `api.v1.wms.dock-appointments.index` | `Modules\Wms\Http\Controllers\DockAppointmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-appointments` | `api.v1.wms.dock-appointments.store` | `Modules\Wms\Http\Controllers\DockAppointmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/dock-appointments/{id}` | `api.v1.wms.dock-appointments.show` | `Modules\Wms\Http\Controllers\DockAppointmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/dock-appointments/{id}` | `api.v1.wms.dock-appointments.update` | `Modules\Wms\Http\Controllers\DockAppointmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/dock-appointments/{id}` | `api.v1.wms.dock-appointments.destroy` | `Modules\Wms\Http\Controllers\DockAppointmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-appointments/{id}/cancel` | `api.v1.wms.dock-appointments.cancel` | `Modules\Wms\Http\Controllers\DockAppointmentActionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-appointments/{id}/check-in` | `api.v1.wms.dock-appointments.check-in` | `Modules\Wms\Http\Controllers\DockAppointmentActionController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-appointments/{id}/complete` | `api.v1.wms.dock-appointments.complete` | `Modules\Wms\Http\Controllers\DockAppointmentActionController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-appointments/{id}/no-show` | `api.v1.wms.dock-appointments.no-show` | `Modules\Wms\Http\Controllers\DockAppointmentActionController@noShow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/dock-doors` | `api.v1.wms.dock-doors.index` | `Modules\Wms\Http\Controllers\DockDoorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/dock-doors` | `api.v1.wms.dock-doors.store` | `Modules\Wms\Http\Controllers\DockDoorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/dock-doors/{id}` | `api.v1.wms.dock-doors.show` | `Modules\Wms\Http\Controllers\DockDoorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/dock-doors/{id}` | `api.v1.wms.dock-doors.update` | `Modules\Wms\Http\Controllers\DockDoorController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/dock-doors/{id}` | `api.v1.wms.dock-doors.destroy` | `Modules\Wms\Http\Controllers\DockDoorController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/enterprise/overview` | `api.v1.wms.enterprise.overview` | `Modules\Wms\Http\Controllers\Enterprise\CommandCenterController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/inventory-counts/{id}/reconcile` | `api.v1.wms.scanning.counts.reconcile` | `Modules\Wms\Http\Controllers\Scanning\ScanCountController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/inventory-counts/{id}/scan-burst` | `api.v1.wms.scanning.counts.burst` | `Modules\Wms\Http\Controllers\Scanning\ScanCountController@burst` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/inventory-counts/{id}/summary` | `api.v1.wms.scanning.counts.summary` | `Modules\Wms\Http\Controllers\Scanning\ScanCountController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/load-units` | `api.v1.wms.load-units.index` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units` | `api.v1.wms.load-units.store` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/load-units/{id}` | `api.v1.wms.load-units.show` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/load-units/{id}` | `api.v1.wms.load-units.destroy` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/damage` | `api.v1.wms.load-units.damage` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@damage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/load-units/{id}/label` | `api.v1.wms.load-units.label` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/merge` | `api.v1.wms.load-units.merge` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@merge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/move` | `api.v1.wms.load-units.move` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/nest` | `api.v1.wms.load-units.nest` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@nest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/pack` | `api.v1.wms.load-units.pack` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@pack` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/load-units/{id}/putaway-suggestions` | `api.v1.wms.load-units.putaway-suggestions` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@putawaySuggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/reopen` | `api.v1.wms.load-units.reopen` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/seal` | `api.v1.wms.load-units.seal` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@seal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/split` | `api.v1.wms.load-units.split` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@split` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/load-units/{id}/tree` | `api.v1.wms.load-units.tree` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/unnest` | `api.v1.wms.load-units.unnest` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@unnest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/load-units/{id}/unpack` | `api.v1.wms.load-units.unpack` | `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@unpack` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/manifests` | `api.v1.wms.manifests.index` | `Modules\Wms\Http\Controllers\Enterprise\ManifestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/manifests/close` | `api.v1.wms.manifests.close` | `Modules\Wms\Http\Controllers\Enterprise\ManifestController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/manifests/{id}` | `api.v1.wms.manifests.show` | `Modules\Wms\Http\Controllers\Enterprise\ManifestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/manifests/{id}/dispatch` | `api.v1.wms.manifests.dispatch` | `Modules\Wms\Http\Controllers\Enterprise\ManifestController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/manifests/{id}/document` | `api.v1.wms.manifests.document` | `Modules\Wms\Http\Controllers\Enterprise\ManifestController@document` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/carton-types` | `api.v1.wms.packing.carton-types.index` | `Modules\Wms\Http\Controllers\Picking\CartonTypeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/carton-types` | `api.v1.wms.packing.carton-types.store` | `Modules\Wms\Http\Controllers\Picking\CartonTypeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/carton-types/{id}` | `api.v1.wms.packing.carton-types.show` | `Modules\Wms\Http\Controllers\Picking\CartonTypeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/packing/carton-types/{id}` | `api.v1.wms.packing.carton-types.update` | `Modules\Wms\Http\Controllers\Picking\CartonTypeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/packing/carton-types/{id}` | `api.v1.wms.packing.carton-types.destroy` | `Modules\Wms\Http\Controllers\Picking\CartonTypeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/item-profiles` | `api.v1.wms.packing.item-profiles.index` | `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/packing/item-profiles/{id}` | `api.v1.wms.packing.item-profiles.update` | `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/packing/item-profiles/{id}` | `api.v1.wms.packing.item-profiles.destroy` | `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/packing/parcels/{id}` | `api.v1.wms.packing.parcels.update` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@updateParcel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/packing/parcels/{id}` | `api.v1.wms.packing.parcels.destroy` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@deleteParcel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/parcels/{id}/close` | `api.v1.wms.packing.parcels.close` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@closeParcel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/parcels/{id}/label` | `api.v1.wms.packing.parcels.label` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/parcels/{id}/weight` | `api.v1.wms.packing.parcels.weight` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@recordWeight` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/scan` | `api.v1.wms.packing.scan` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/sessions` | `api.v1.wms.packing.sessions.index` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/sessions/{id}` | `api.v1.wms.packing.sessions.show` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/sessions/{id}/cancel` | `api.v1.wms.packing.sessions.cancel` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/sessions/{id}/cartonize` | `api.v1.wms.packing.sessions.cartonize` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@cartonize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/sessions/{id}/close` | `api.v1.wms.packing.sessions.close` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/sessions/{id}/packing-list` | `api.v1.wms.packing.sessions.packing-list` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@packingList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/sessions/{id}/parcels` | `api.v1.wms.packing.sessions.parcels.store` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@addParcel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/stations` | `api.v1.wms.packing.stations.index` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/stations` | `api.v1.wms.packing.stations.store` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/stations/{id}` | `api.v1.wms.packing.stations.show` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/packing/stations/{id}` | `api.v1.wms.packing.stations.update` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/packing/stations/{id}` | `api.v1.wms.packing.stations.destroy` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/packing/stations/{id}/scale` | `api.v1.wms.packing.stations.scale` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@scale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/stations/{id}/scale-reading` | `api.v1.wms.packing.stations.scale-reading` | `Modules\Wms\Http\Controllers\Picking\PackingStationController@pushScale` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/packing/ventilation` | `api.v1.wms.packing.ventilation` | `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@ventilation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/pallet-builds` | `api.v1.wms.pallet-builds.index` | `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/pallet-builds` | `api.v1.wms.pallet-builds.store` | `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/pallet-builds/plan` | `api.v1.wms.pallet-builds.plan` | `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@plan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/pallet-builds/{id}` | `api.v1.wms.pallet-builds.show` | `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/pallet-builds/{id}/dissolve` | `api.v1.wms.pallet-builds.dissolve` | `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@dissolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/carts` | `api.v1.wms.picking.carts.index` | `Modules\Wms\Http\Controllers\Picking\PickingCartController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/carts` | `api.v1.wms.picking.carts.store` | `Modules\Wms\Http\Controllers\Picking\PickingCartController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/carts/{id}` | `api.v1.wms.picking.carts.show` | `Modules\Wms\Http\Controllers\Picking\PickingCartController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/picking/carts/{id}` | `api.v1.wms.picking.carts.update` | `Modules\Wms\Http\Controllers\Picking\PickingCartController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/picking/carts/{id}` | `api.v1.wms.picking.carts.destroy` | `Modules\Wms\Http\Controllers\Picking\PickingCartController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/lookups` | `api.v1.wms.picking.lookups` | `Modules\Wms\Http\Controllers\Picking\PickingLookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/task-lines/{id}/confirm` | `api.v1.wms.picking.task-lines.confirm` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/task-lines/{id}/scan` | `api.v1.wms.picking.task-lines.scan` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/task-lines/{id}/short` | `api.v1.wms.picking.task-lines.short` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@short` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/task-lines/{id}/short/preview` | `api.v1.wms.picking.task-lines.short.preview` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@shortPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/task-lines/{id}/skip` | `api.v1.wms.picking.task-lines.skip` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@skip` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/tasks` | `api.v1.wms.picking.tasks.index` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/tasks/{id}` | `api.v1.wms.picking.tasks.show` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/tasks/{id}/confirm-batch` | `api.v1.wms.picking.tasks.confirm-batch` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@confirmBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/tasks/{id}/start` | `api.v1.wms.picking.tasks.start` | `Modules\Wms\Http\Controllers\Picking\PickingTaskController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/wave-rules` | `api.v1.wms.picking.wave-rules.index` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/wave-rules` | `api.v1.wms.picking.wave-rules.store` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/wave-rules/{id}` | `api.v1.wms.picking.wave-rules.show` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/picking/wave-rules/{id}` | `api.v1.wms.picking.wave-rules.update` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/picking/wave-rules/{id}` | `api.v1.wms.picking.wave-rules.destroy` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/wave-rules/{id}/preview` | `api.v1.wms.picking.wave-rules.preview` | `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/waves` | `api.v1.wms.picking.waves.index` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves` | `api.v1.wms.picking.waves.store` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves/preview` | `api.v1.wms.picking.waves.preview` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/waves/{id}` | `api.v1.wms.picking.waves.show` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/picking/waves/{id}` | `api.v1.wms.picking.waves.update` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/picking/waves/{id}` | `api.v1.wms.picking.waves.destroy` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves/{id}/assign` | `api.v1.wms.picking.waves.assign` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves/{id}/cancel` | `api.v1.wms.picking.waves.cancel` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/picking/waves/{id}/pick-list` | `api.v1.wms.picking.waves.pick-list` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@pickList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves/{id}/recalculate-route` | `api.v1.wms.picking.waves.recalculate-route` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@recalculateRoute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/picking/waves/{id}/release` | `api.v1.wms.picking.waves.release` | `Modules\Wms\Http\Controllers\Picking\PickingWaveController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/scanner-profiles` | `api.v1.wms.scanning.profiles.index` | `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/scanner-profiles` | `api.v1.wms.scanning.profiles.store` | `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/scanner-profiles/{id}` | `api.v1.wms.scanning.profiles.show` | `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/scanner-profiles/{id}` | `api.v1.wms.scanning.profiles.update` | `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/scanner-profiles/{id}` | `api.v1.wms.scanning.profiles.destroy` | `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/scanning/decode` | `api.v1.wms.scanning.decode` | `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@decode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/scanning/events` | `api.v1.wms.scanning.events.index` | `Modules\Wms\Http\Controllers\Scanning\ScanEventController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/scanning/overview` | `api.v1.wms.scanning.overview` | `Modules\Wms\Http\Controllers\Scanning\ScanEventController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/scanning/reference` | `api.v1.wms.scanning.reference` | `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@reference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/scanning/resolve` | `api.v1.wms.scanning.resolve` | `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/scanning/workflows/{workflow}/commit` | `api.v1.wms.scanning.workflows.commit` | `Modules\Wms\Http\Controllers\Scanning\ScanWorkflowController@commit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/scanning/workflows/{workflow}/verify` | `api.v1.wms.scanning.workflows.verify` | `Modules\Wms\Http\Controllers\Scanning\ScanWorkflowController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/shipments` | `api.v1.wms.shipments.index` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/shipments` | `api.v1.wms.shipments.store` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/shipments/{id}` | `api.v1.wms.shipments.show` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/shipments/{id}/cancel` | `api.v1.wms.shipments.cancel` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/shipments/{id}/dispatch` | `api.v1.wms.shipments.dispatch` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/shipments/{id}/label` | `api.v1.wms.shipments.label` | `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@label` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/slotting-recommendations` | `api.v1.wms.slotting-recommendations.index` | `Modules\Wms\Http\Controllers\SlottingRecommendationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/slotting-recommendations/generate` | `api.v1.wms.slotting-recommendations.generate` | `Modules\Wms\Http\Controllers\SlottingActionController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/slotting-recommendations/{id}` | `api.v1.wms.slotting-recommendations.show` | `Modules\Wms\Http\Controllers\SlottingRecommendationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/slotting-recommendations/{id}/accept` | `api.v1.wms.slotting-recommendations.accept` | `Modules\Wms\Http\Controllers\SlottingActionController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/slotting-recommendations/{id}/reject` | `api.v1.wms.slotting-recommendations.reject` | `Modules\Wms\Http\Controllers\SlottingActionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/slotting-rules` | `api.v1.wms.slotting-rules.index` | `Modules\Wms\Http\Controllers\SlottingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/slotting-rules` | `api.v1.wms.slotting-rules.store` | `Modules\Wms\Http\Controllers\SlottingRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/slotting-rules/{id}` | `api.v1.wms.slotting-rules.show` | `Modules\Wms\Http\Controllers\SlottingRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/slotting-rules/{id}` | `api.v1.wms.slotting-rules.update` | `Modules\Wms\Http\Controllers\SlottingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/slotting-rules/{id}` | `api.v1.wms.slotting-rules.destroy` | `Modules\Wms\Http\Controllers\SlottingRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/sync/conflicts` | `api.v1.wms.scanning.sync.conflicts` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@conflicts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/sync/conflicts/{id}/resolve` | `api.v1.wms.scanning.sync.conflicts.resolve` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/sync/logs` | `api.v1.wms.scanning.sync.logs` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/sync/pull` | `api.v1.wms.scanning.sync.pull` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@pull` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/sync/push` | `api.v1.wms.scanning.sync.push` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@push` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/sync/settings` | `api.v1.wms.scanning.sync.settings.show` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/sync/settings` | `api.v1.wms.scanning.sync.settings.update` | `Modules\Wms\Http\Controllers\Scanning\ScanSyncSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/tasks` | `api.v1.wms.tasks.index` | `Modules\Wms\Http\Controllers\TaskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks` | `api.v1.wms.tasks.store` | `Modules\Wms\Http\Controllers\TaskController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/claim-next` | `api.v1.wms.tasks.claim-next` | `Modules\Wms\Http\Controllers\TaskActionController@claimNext` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/tasks/{id}` | `api.v1.wms.tasks.show` | `Modules\Wms\Http\Controllers\TaskController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/tasks/{id}` | `api.v1.wms.tasks.update` | `Modules\Wms\Http\Controllers\TaskController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/tasks/{id}` | `api.v1.wms.tasks.destroy` | `Modules\Wms\Http\Controllers\TaskController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/assign` | `api.v1.wms.tasks.assign` | `Modules\Wms\Http\Controllers\TaskActionController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/cancel` | `api.v1.wms.tasks.cancel` | `Modules\Wms\Http\Controllers\TaskActionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/confirm` | `api.v1.wms.tasks.confirm` | `Modules\Wms\Http\Controllers\TaskActionController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/short` | `api.v1.wms.tasks.short` | `Modules\Wms\Http\Controllers\TaskActionController@short` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/skip` | `api.v1.wms.tasks.skip` | `Modules\Wms\Http\Controllers\TaskActionController@skip` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/tasks/{id}/start` | `api.v1.wms.tasks.start` | `Modules\Wms\Http\Controllers\TaskActionController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/callbacks/{deviceId}` | `api.v1.wms.vlm.callback` | `Modules\Wms\Http\Controllers\Vlm\VlmCallbackController@receive` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1` |
| `GET|HEAD` | `/api/v1/wms/vlm/devices` | `api.v1.wms.vlm.devices.index` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/devices` | `api.v1.wms.vlm.devices.store` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/vlm/devices/{id}` | `api.v1.wms.vlm.devices.show` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/vlm/devices/{id}` | `api.v1.wms.vlm.devices.update` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/vlm/devices/{id}` | `api.v1.wms.vlm.devices.destroy` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/devices/{id}/ping` | `api.v1.wms.vlm.devices.ping` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@ping` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/devices/{id}/requests` | `api.v1.wms.vlm.devices.requests.store` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/devices/{id}/rotate-secret` | `api.v1.wms.vlm.devices.rotate-secret` | `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@rotateSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/picking-tasks/{taskId}/dispatch` | `api.v1.wms.vlm.picking-tasks.dispatch` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@dispatchTask` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/vlm/requests` | `api.v1.wms.vlm.requests.index` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/vlm/requests/{id}` | `api.v1.wms.vlm.requests.show` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/requests/{id}/cancel` | `api.v1.wms.vlm.requests.cancel` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/requests/{id}/poll` | `api.v1.wms.vlm.requests.poll` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@poll` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/vlm/requests/{id}/retry` | `api.v1.wms.vlm.requests.retry` | `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/warehouses/{id}/map` | `api.v1.wms.warehouses.map` | `Modules\Wms\Http\Controllers\Enterprise\CommandCenterController@map` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/wave-rules` | `api.v1.wms.wave-rules.index` | `Modules\Wms\Http\Controllers\WaveRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/wave-rules` | `api.v1.wms.wave-rules.store` | `Modules\Wms\Http\Controllers\WaveRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/wave-rules/{id}` | `api.v1.wms.wave-rules.show` | `Modules\Wms\Http\Controllers\WaveRuleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `PUT` | `/api/v1/wms/wave-rules/{id}` | `api.v1.wms.wave-rules.update` | `Modules\Wms\Http\Controllers\WaveRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `DELETE` | `/api/v1/wms/wave-rules/{id}` | `api.v1.wms.wave-rules.destroy` | `Modules\Wms\Http\Controllers\WaveRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/waves` | `api.v1.wms.waves.index` | `Modules\Wms\Http\Controllers\WaveController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/waves/plan` | `api.v1.wms.waves.plan` | `Modules\Wms\Http\Controllers\WaveActionController@plan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `GET|HEAD` | `/api/v1/wms/waves/{id}` | `api.v1.wms.waves.show` | `Modules\Wms\Http\Controllers\WaveController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/waves/{id}/cancel` | `api.v1.wms.waves.cancel` | `Modules\Wms\Http\Controllers\WaveActionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/waves/{id}/complete` | `api.v1.wms.waves.complete` | `Modules\Wms\Http\Controllers\WaveActionController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |
| `POST` | `/api/v1/wms/waves/{id}/release` | `api.v1.wms.waves.release` | `Modules\Wms\Http\Controllers\WaveActionController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/wms/carrier-services`

- **Route Name**: `api.v1.wms.carrier-services.index`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\CarrierServiceResource`
  - `id`: `$this->id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `volumetric_divisor`: `$this->volumetric_divisor`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `transit_days`: `$this->transit_days`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `is_active`: `$this->is_active`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsCarrierService::class`
- **Eager Loading (`with`/`load`)**: `'carrier:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/carrier-services`

- **Route Name**: `api.v1.wms.carrier-services.store`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\CarrierServiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carrier_services', 'code')], 'name' => ['required', 'string', 'max:120'], 'cutoff_time' => ['nullable', 'date_format:H:i'], 'volumetric_divisor' => ['required', 'integer', 'min:1000', 'max:20000'], 'max_weight_kg' => ['nullable', 'numeric', 'gt:0'], 'transit_days' => ['nullable', 'integer', 'min:0', 'max:60'], 'tracking_url_template' => ['nullable', 'string', 'max:255'], 'currency' => ['required', 'string', 'size:3'], 'rate_card' => ['nullable', 'array', 'max:500'], 'rate_card.*.zone' => ['required', 'string', 'max:40'], 'rate_card.*.max_weight_kg' => ['required', 'numeric', 'gt:0'], 'rate_card.*.price' => ['required', 'numeric', 'min:0'], 'is_active' => ['boolean']]);
return $this->isMethod('POST') ? ['shipping_carrier_id' => ['required', 'uuid', $this->ownRow('shipping_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\CarrierServiceResource`
  - `id`: `$this->id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `volumetric_divisor`: `$this->volumetric_divisor`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `transit_days`: `$this->transit_days`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `is_active`: `$this->is_active`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsCarrierService::class`
- **Eager Loading (`with`/`load`)**: `'carrier:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/carrier-services/{id}`

- **Route Name**: `api.v1.wms.carrier-services.show`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\CarrierServiceResource`
  - `id`: `$this->id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `volumetric_divisor`: `$this->volumetric_divisor`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `transit_days`: `$this->transit_days`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `is_active`: `$this->is_active`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $service`
- **Eager Loading (`with`/`load`)**: `'carrier:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/carrier-services/{id}`

- **Route Name**: `api.v1.wms.carrier-services.update`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\CarrierServiceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carrier_services', 'code')], 'name' => ['required', 'string', 'max:120'], 'cutoff_time' => ['nullable', 'date_format:H:i'], 'volumetric_divisor' => ['required', 'integer', 'min:1000', 'max:20000'], 'max_weight_kg' => ['nullable', 'numeric', 'gt:0'], 'transit_days' => ['nullable', 'integer', 'min:0', 'max:60'], 'tracking_url_template' => ['nullable', 'string', 'max:255'], 'currency' => ['required', 'string', 'size:3'], 'rate_card' => ['nullable', 'array', 'max:500'], 'rate_card.*.zone' => ['required', 'string', 'max:40'], 'rate_card.*.max_weight_kg' => ['required', 'numeric', 'gt:0'], 'rate_card.*.price' => ['required', 'numeric', 'min:0'], 'is_active' => ['boolean']]);
return $this->isMethod('POST') ? ['shipping_carrier_id' => ['required', 'uuid', $this->ownRow('shipping_carriers')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\CarrierServiceResource`
  - `id`: `$this->id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `volumetric_divisor`: `$this->volumetric_divisor`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `transit_days`: `$this->transit_days`
  - `tracking_url_template`: `$this->tracking_url_template`
  - `currency`: `$this->currency`
  - `rate_card`: `$this->rate_card ?? []`
  - `is_active`: `$this->is_active`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $service`
- **Eager Loading (`with`/`load`)**: `'carrier:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/carrier-services/{id}`

- **Route Name**: `api.v1.wms.carrier-services.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CarrierServiceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $service`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (WmsShipment::query()->where('carrier_service_id', $service->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/cross-dock-orders`

- **Route Name**: `api.v1.wms.cross-dock-orders.index`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(WmsCrossDockOrder::Statuses)]`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsCrossDockOrder::class`
- **Eager Loading (`with`/`load`)**: `['lines.stockItem:id,sku,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders`

- **Route Name**: `api.v1.wms.cross-dock-orders.store`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\CrossDockOrderRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['inbound_reference' => ['required', 'string', 'max:100'], 'outbound_reference' => ['required', 'string', 'max:100'], 'inbound_door_id' => ['nullable', 'uuid', $this->ownRow('wms_dock_doors')], 'outbound_door_id' => ['nullable', 'uuid', $this->ownRow('wms_dock_doors')], 'planned_inbound_at' => ['nullable', 'date'], 'planned_outbound_at' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:5000']]);
$lines = ['lines' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:200'], 'lines.*.stock_item_id' => ['required', 'uuid', $this->ownRow('stock_items')], 'lines.*.inbound_quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'lines.*.outbound_quantity' => ['nullable', 'numeric', 'min:0', 'max:9999999999']];
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules, ...$lines] : [...$rules, ...$lines];`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsCrossDockOrder::class`
- **Service / Action Calls**: `$this->orders->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/cross-dock-orders/{id}`

- **Route Name**: `api.v1.wms.cross-dock-orders.show`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['lines.stockItem:id,sku,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/cross-dock-orders/{id}`

- **Route Name**: `api.v1.wms.cross-dock-orders.update`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\CrossDockOrderRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['inbound_reference' => ['required', 'string', 'max:100'], 'outbound_reference' => ['required', 'string', 'max:100'], 'inbound_door_id' => ['nullable', 'uuid', $this->ownRow('wms_dock_doors')], 'outbound_door_id' => ['nullable', 'uuid', $this->ownRow('wms_dock_doors')], 'planned_inbound_at' => ['nullable', 'date'], 'planned_outbound_at' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:5000']]);
$lines = ['lines' => [$this->isMethod('POST') ? 'required' : 'sometimes', 'array', 'min:1', 'max:200'], 'lines.*.stock_item_id' => ['required', 'uuid', $this->ownRow('stock_items')], 'lines.*.inbound_quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'lines.*.outbound_quantity' => ['nullable', 'numeric', 'min:0', 'max:9999999999']];
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules, ...$lines] : [...$rules, ...$lines];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/cross-dock-orders/{id}`

- **Route Name**: `api.v1.wms.cross-dock-orders.destroy`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->orders->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders/{id}/adr-check`

- **Route Name**: `api.v1.wms.cross-dock-orders.adr-check`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@adrCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->checkAdr()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders/{id}/allocate`

- **Route Name**: `api.v1.wms.cross-dock-orders.allocate`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `lines`: `['required', 'array', 'min:1']`
  - `lines.*.line_id`: `['required', 'uuid']`
  - `lines.*.outbound_quantity`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->allocate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders/{id}/cancel`

- **Route Name**: `api.v1.wms.cross-dock-orders.cancel`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders/{id}/receive`

- **Route Name**: `api.v1.wms.cross-dock-orders.receive`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `lines`: `['nullable', 'array']`
  - `lines.*.line_id`: `['required', 'uuid']`
  - `lines.*.quantity`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/cross-dock-orders/{id}/ship`

- **Route Name**: `api.v1.wms.cross-dock-orders.ship`
- **Action**: `Modules\Wms\Http\Controllers\CrossDockController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\CrossDockOrderResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `number`: `$this->number`
  - `inbound_reference`: `$this->inbound_reference`
  - `outbound_reference`: `$this->outbound_reference`
  - `inbound_door_id`: `$this->inbound_door_id`
  - `outbound_door_id`: `$this->outbound_door_id`
  - `status`: `$this->status`
  - `planned_inbound_at`: `$this->planned_inbound_at?->toIso8601String()`
  - `planned_outbound_at`: `$this->planned_outbound_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `lines`: `CrossDockLineResource::collection($this->whenLoaded('lines'))`
  - `match_status`: `$this->matchStatus()`
  - `adr`: `[...AdrAssessment::fromStored($this->adr_assessment)->toArray(), 'checked_at' => $this->adr_checked_at?->toIso8601String()]`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Wms\Http\Resources\CrossDockLineResource`**:
    - `id`: `$this->id`
    - `cross_dock_order_id`: `$this->cross_dock_order_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `inbound_quantity`: `$this->inbound_quantity`
    - `received_quantity`: `$this->received_quantity`
    - `outbound_quantity`: `$this->outbound_quantity`
    - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
    - `created_at`: `$this->created_at?->toIso8601String()`
    - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->orders->ship()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/dashboard`

- **Route Name**: `api.v1.wms.dashboard`
- **Action**: `Modules\Wms\Http\Controllers\DashboardController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `days`: `['nullable', 'integer', 'min:1', 'max:90']`
  - `warehouse_id`: `['nullable', 'uuid']`
  - `operating_hours`: `['nullable', 'integer', 'min:1', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->summary($this->tenantId(), (int) ($data['days'] ?? 14), $data['warehouse_id'] ?? null, (int) ($data['operating_hours'] ?? 16))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsTask::class`
- **Service / Action Calls**: `$this->dashboard->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/devices`

- **Route Name**: `api.v1.wms.scanning.devices.index`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource`
  - `id`: `$this->id`
  - `device_uid`: `$this->device_uid`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `model`: `$this->model`
  - `os_version`: `$this->os_version`
  - `app_version`: `$this->app_version`
  - `status`: `$this->status`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `profile_id`: `$this->profile_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `battery_level`: `$this->battery_level`
  - `is_charging`: `$this->is_charging`
  - `connectivity`: `$this->connectivity`
  - `is_online`: `$this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5))`
  - `last_ip`: `$this->last_ip`
  - `registered_at`: `$this->registered_at?->toIso8601String()`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `telemetry`: `$this->telemetry ?? (object) []`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScannerDevice::class`
- **Eager Loading (`with`/`load`)**: `['profile:id,code,name', 'warehouse:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/devices/register`

- **Route Name**: `api.v1.wms.scanning.devices.register`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScannerDeviceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'vendor_driver' => ['required', Rule::in(ScannerDriver::values())], 'model' => ['nullable', 'string', 'max:80'], 'os_version' => ['nullable', 'string', 'max:40'], 'app_version' => ['nullable', 'string', 'max:40'], 'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')], 'warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones')], 'profile_id' => ['nullable', 'uuid', $this->ownRow('wms_scanner_profiles')], 'assigned_user_id' => ['nullable', 'uuid']]);
if ($this->isMethod('PUT')) {
    return $rules + ['status' => ['sometimes', Rule::in(['active', 'inactive', 'retired'])]];
}
return ['device_uid' => ['required', 'string', 'max:80', 'regex:/^[A-Za-z0-9._:-]+$/'], ...$rules, 'name' => ['nullable', 'string', 'max:120']];`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource`
  - `id`: `$this->id`
  - `device_uid`: `$this->device_uid`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `model`: `$this->model`
  - `os_version`: `$this->os_version`
  - `app_version`: `$this->app_version`
  - `status`: `$this->status`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `profile_id`: `$this->profile_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `battery_level`: `$this->battery_level`
  - `is_charging`: `$this->is_charging`
  - `connectivity`: `$this->connectivity`
  - `is_online`: `$this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5))`
  - `last_ip`: `$this->last_ip`
  - `registered_at`: `$this->registered_at?->toIso8601String()`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `telemetry`: `$this->telemetry ?? (object) []`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsScannerDevice::class`
- **Eager Loading (`with`/`load`)**: `['profile:id,code,name', 'warehouse:id,name']`
- **Service / Action Calls**: `$this->devices->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/devices/{id}`

- **Route Name**: `api.v1.wms.scanning.devices.show`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource`
  - `id`: `$this->id`
  - `device_uid`: `$this->device_uid`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `model`: `$this->model`
  - `os_version`: `$this->os_version`
  - `app_version`: `$this->app_version`
  - `status`: `$this->status`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `profile_id`: `$this->profile_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `battery_level`: `$this->battery_level`
  - `is_charging`: `$this->is_charging`
  - `connectivity`: `$this->connectivity`
  - `is_online`: `$this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5))`
  - `last_ip`: `$this->last_ip`
  - `registered_at`: `$this->registered_at?->toIso8601String()`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `telemetry`: `$this->telemetry ?? (object) []`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $device`
- **Eager Loading (`with`/`load`)**: `['profile:id,code,name', 'warehouse:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/devices/{id}`

- **Route Name**: `api.v1.wms.scanning.devices.update`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScannerDeviceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'vendor_driver' => ['required', Rule::in(ScannerDriver::values())], 'model' => ['nullable', 'string', 'max:80'], 'os_version' => ['nullable', 'string', 'max:40'], 'app_version' => ['nullable', 'string', 'max:40'], 'warehouse_id' => ['nullable', 'uuid', $this->ownRow('warehouses')], 'warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones')], 'profile_id' => ['nullable', 'uuid', $this->ownRow('wms_scanner_profiles')], 'assigned_user_id' => ['nullable', 'uuid']]);
if ($this->isMethod('PUT')) {
    return $rules + ['status' => ['sometimes', Rule::in(['active', 'inactive', 'retired'])]];
}
return ['device_uid' => ['required', 'string', 'max:80', 'regex:/^[A-Za-z0-9._:-]+$/'], ...$rules, 'name' => ['nullable', 'string', 'max:120']];`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource`
  - `id`: `$this->id`
  - `device_uid`: `$this->device_uid`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `model`: `$this->model`
  - `os_version`: `$this->os_version`
  - `app_version`: `$this->app_version`
  - `status`: `$this->status`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `profile_id`: `$this->profile_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `battery_level`: `$this->battery_level`
  - `is_charging`: `$this->is_charging`
  - `connectivity`: `$this->connectivity`
  - `is_online`: `$this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5))`
  - `last_ip`: `$this->last_ip`
  - `registered_at`: `$this->registered_at?->toIso8601String()`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `telemetry`: `$this->telemetry ?? (object) []`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Eager Loading (`with`/`load`)**: `['profile:id,code,name', 'warehouse:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/devices/{id}`

- **Route Name**: `api.v1.wms.scanning.devices.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/devices/{id}/heartbeat`

- **Route Name**: `api.v1.wms.scanning.devices.heartbeat`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@heartbeat`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScannerHeartbeatRequest`
  - **Regole**:
    - `battery_level`: `['nullable', 'integer', 'min:0', 'max:100']`
    - `is_charging`: `['nullable', 'boolean']`
    - `connectivity`: `['nullable', Rule::in(['wifi', 'cellular', 'ethernet', 'offline'])]`
    - `app_version`: `['nullable', 'string', 'max:40']`
    - `telemetry`: `['nullable', 'array']`
    - `telemetry.signal_dbm`: `['nullable', 'integer', 'min:-140', 'max:0']`
    - `telemetry.queued_events`: `['nullable', 'integer', 'min:0']`
    - `telemetry.free_storage_mb`: `['nullable', 'integer', 'min:0']`
    - `telemetry.scanner_status`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerDeviceResource`
  - `id`: `$this->id`
  - `device_uid`: `$this->device_uid`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `model`: `$this->model`
  - `os_version`: `$this->os_version`
  - `app_version`: `$this->app_version`
  - `status`: `$this->status`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `profile_id`: `$this->profile_id`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `battery_level`: `$this->battery_level`
  - `is_charging`: `$this->is_charging`
  - `connectivity`: `$this->connectivity`
  - `is_online`: `$this->isOnline((int) config('wms_scanning.heartbeat_stale_minutes', 5))`
  - `last_ip`: `$this->last_ip`
  - `registered_at`: `$this->registered_at?->toIso8601String()`
  - `last_heartbeat_at`: `$this->last_heartbeat_at?->toIso8601String()`
  - `telemetry`: `$this->telemetry ?? (object) []`
  - `profile`: `$this->whenLoaded('profile', fn(): ?array => $this->profile !== null ? ['id' => $this->profile->id, 'code' => $this->profile->code, 'name' => $this->profile->name] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'name' => $this->warehouse->name] : null)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Service / Action Calls**: `$this->devices->heartbeat()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/devices/{id}/provisioning`

- **Route Name**: `api.v1.wms.scanning.devices.provisioning`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerDeviceController@provisioning`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `download`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($profile)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $device`
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('download'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/dock-appointments`

- **Route Name**: `api.v1.wms.dock-appointments.index`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `dock_door_id`: `['nullable', 'uuid']`
  - `direction`: `['nullable', Rule::in(WmsDockAppointment::Directions)]`
  - `status`: `['nullable', Rule::in(WmsDockAppointment::Statuses)]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsDockAppointment::class`
- **Eager Loading (`with`/`load`)**: `['door:id,code,name,warehouse_id']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-appointments`

- **Route Name**: `api.v1.wms.dock-appointments.store`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\DockAppointmentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['carrier_name' => ['required', 'string', 'max:160'], 'reference' => ['nullable', 'string', 'max:100'], 'direction' => ['required', Rule::in(WmsDockAppointment::Directions)], 'starts_at' => ['required', 'date'], 'ends_at' => ['required', 'date'], 'cross_dock_order_id' => ['nullable', 'uuid', $this->ownRow('wms_cross_dock_orders')], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['dock_door_id' => ['required', 'uuid', $this->ownRow('wms_dock_doors')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsDockAppointment::class`
- **Eager Loading (`with`/`load`)**: `['door:id,code,name,warehouse_id']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/dock-appointments/{id}`

- **Route Name**: `api.v1.wms.dock-appointments.show`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['door:id,code,name,warehouse_id']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/dock-appointments/{id}`

- **Route Name**: `api.v1.wms.dock-appointments.update`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\DockAppointmentRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['carrier_name' => ['required', 'string', 'max:160'], 'reference' => ['nullable', 'string', 'max:100'], 'direction' => ['required', Rule::in(WmsDockAppointment::Directions)], 'starts_at' => ['required', 'date'], 'ends_at' => ['required', 'date'], 'cross_dock_order_id' => ['nullable', 'uuid', $this->ownRow('wms_cross_dock_orders')], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['dock_door_id' => ['required', 'uuid', $this->ownRow('wms_dock_doors')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['door:id,code,name,warehouse_id']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/dock-appointments/{id}`

- **Route Name**: `api.v1.wms.dock-appointments.destroy`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-appointments/{id}/cancel`

- **Route Name**: `api.v1.wms.dock-appointments.cancel`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentActionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->appointments->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-appointments/{id}/check-in`

- **Route Name**: `api.v1.wms.dock-appointments.check-in`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentActionController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->appointments->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-appointments/{id}/complete`

- **Route Name**: `api.v1.wms.dock-appointments.complete`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentActionController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->appointments->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-appointments/{id}/no-show`

- **Route Name**: `api.v1.wms.dock-appointments.no-show`
- **Action**: `Modules\Wms\Http\Controllers\DockAppointmentActionController@noShow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockAppointmentResource`
  - `id`: `$this->id`
  - `dock_door_id`: `$this->dock_door_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_name`: `$this->carrier_name`
  - `reference`: `$this->reference`
  - `direction`: `$this->direction`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `cross_dock_order_id`: `$this->cross_dock_order_id`
  - `notes`: `$this->notes`
  - `door`: `$this->whenLoaded('door', fn(): ?array => $this->door !== null ? ['id' => $this->door->id, 'code' => $this->door->code, 'name' => $this->door->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->appointments->noShow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/dock-doors`

- **Route Name**: `api.v1.wms.dock-doors.index`
- **Action**: `Modules\Wms\Http\Controllers\DockDoorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `direction`: `['nullable', Rule::in(WmsDockDoor::Directions)]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockDoorResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsDockDoor::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/dock-doors`

- **Route Name**: `api.v1.wms.dock-doors.store`
- **Action**: `Modules\Wms\Http\Controllers\DockDoorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\DockDoorRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:30', $this->uniqueIn('wms_dock_doors', 'code', ['warehouse_id'])], 'name' => ['nullable', 'string', 'max:120'], 'direction' => ['sometimes', Rule::in(WmsDockDoor::Directions)], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockDoorResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsDockDoor::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/dock-doors/{id}`

- **Route Name**: `api.v1.wms.dock-doors.show`
- **Action**: `Modules\Wms\Http\Controllers\DockDoorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\DockDoorResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/dock-doors/{id}`

- **Route Name**: `api.v1.wms.dock-doors.update`
- **Action**: `Modules\Wms\Http\Controllers\DockDoorController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\DockDoorRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:30', $this->uniqueIn('wms_dock_doors', 'code', ['warehouse_id'])], 'name' => ['nullable', 'string', 'max:120'], 'direction' => ['sometimes', Rule::in(WmsDockDoor::Directions)], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\DockDoorResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `direction`: `$this->direction`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/dock-doors/{id}`

- **Route Name**: `api.v1.wms.dock-doors.destroy`
- **Action**: `Modules\Wms\Http\Controllers\DockDoorController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/enterprise/overview`

- **Route Name**: `api.v1.wms.enterprise.overview`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CommandCenterController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->overview->summary($this->tenantId(), $filters['warehouse_id'] ?? null, (int) ($filters['days'] ?? 7))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsLoadUnit::class`
- **Service / Action Calls**: `$this->overview->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/inventory-counts/{id}/reconcile`

- **Route Name**: `api.v1.wms.scanning.counts.reconcile`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanCountController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanReconcileRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['adjustment_id' => (string) $adjustment->id, 'session_id' => (string) $session->id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reconcile', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/inventory-counts/{id}/scan-burst`

- **Route Name**: `api.v1.wms.scanning.counts.burst`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanCountController@burst`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanBurstRequest`
  - **Regole**:
    - `device_uid`: `['required', 'string', 'max:80']`
    - `client_event_uuid`: `['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/']`
    - `sequence_number`: `['nullable', 'integer', 'min:0']`
    - `scanned_at`: `['nullable', 'date']`
    - `bin_code`: `['nullable', 'string', 'max:120']`
    - `mode`: `['nullable', Rule::in(['add', 'set'])]`
    - `blind`: `['nullable', 'boolean']`
    - `scans`: `['required', 'array', 'min:1', 'max:2000']`
    - `scans.*.scan`: `['required', 'string', 'max:1000']`
    - `scans.*.quantity`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => false, 'message' => (string) ($result['conflict']['message'] ?? ''), 'data' => $result, 'meta' => (object) []], Response::HTTP_UNPROCESSABLE_ENTITY)`
- **Inline Response**: `successResponse($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', InventoryCountSession::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result['status'] === 'conflict' && !$result['already_processed'])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/inventory-counts/{id}/summary`

- **Route Name**: `api.v1.wms.scanning.counts.summary`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanCountController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reveal`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($workflow->summary($session, $reveal))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`; `'viewVariance', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($reveal)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/load-units`

- **Route Name**: `api.v1.wms.load-units.index`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\LoadUnitResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `bin_id`: `$this->bin_id`
  - `parent_load_unit_id`: `$this->parent_load_unit_id`
  - `lpn`: `$this->lpn`
  - `sscc`: `$this->sscc`
  - `container_type`: `$this->container_type`
  - `status`: `$this->status`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `seal_number`: `$this->seal_number`
  - `is_hazmat`: `$this->is_hazmat`
  - `notes`: `$this->notes`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `bin`: `$this->whenLoaded('bin', fn(): ?array => $this->bin !== null ? ['id' => $this->bin->id, 'code' => $this->bin->code, 'barcode' => $this->bin->barcode] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `metrics`: `$this->when($this->resource->getAttribute('metrics') !== null, fn(): mixed => $this->resource->getAttribute('metrics'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsLoadUnit::class`
- **Eager Loading (`with`/`load`)**: `['bin:id,code,barcode', 'warehouse:id,code,name']`
- **Service / Action Calls**: `$this->metrics->rollup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units`

- **Route Name**: `api.v1.wms.load-units.store`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitRequest`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->ownRow('warehouses')]`
    - `bin_id`: `['nullable', 'uuid', $this->ownRow('warehouse_bins')]`
    - `container_type`: `['required', 'string', Rule::enum(ContainerType::class)]`
    - `lpn`: `['nullable', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_load_units', 'lpn')]`
    - `tare_weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `max_weight_kg`: `['nullable', 'numeric', 'gt:0']`
    - `length_cm`: `['nullable', 'numeric', 'gt:0']`
    - `width_cm`: `['nullable', 'numeric', 'gt:0']`
    - `height_cm`: `['nullable', 'numeric', 'gt:0']`
    - `is_hazmat`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\LoadUnitResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `bin_id`: `$this->bin_id`
  - `parent_load_unit_id`: `$this->parent_load_unit_id`
  - `lpn`: `$this->lpn`
  - `sscc`: `$this->sscc`
  - `container_type`: `$this->container_type`
  - `status`: `$this->status`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `seal_number`: `$this->seal_number`
  - `is_hazmat`: `$this->is_hazmat`
  - `notes`: `$this->notes`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `bin`: `$this->whenLoaded('bin', fn(): ?array => $this->bin !== null ? ['id' => $this->bin->id, 'code' => $this->bin->code, 'barcode' => $this->bin->barcode] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `metrics`: `$this->when($this->resource->getAttribute('metrics') !== null, fn(): mixed => $this->resource->getAttribute('metrics'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsLoadUnit::class`
- **Eager Loading (`with`/`load`)**: `['bin:id,code,barcode', 'warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`, `$this->metrics->rollup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/load-units/{id}`

- **Route Name**: `api.v1.wms.load-units.show`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\LoadUnitResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `bin_id`: `$this->bin_id`
  - `parent_load_unit_id`: `$this->parent_load_unit_id`
  - `lpn`: `$this->lpn`
  - `sscc`: `$this->sscc`
  - `container_type`: `$this->container_type`
  - `status`: `$this->status`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `seal_number`: `$this->seal_number`
  - `is_hazmat`: `$this->is_hazmat`
  - `notes`: `$this->notes`
  - `sealed_at`: `$this->sealed_at?->toIso8601String()`
  - `shipped_at`: `$this->shipped_at?->toIso8601String()`
  - `bin`: `$this->whenLoaded('bin', fn(): ?array => $this->bin !== null ? ['id' => $this->bin->id, 'code' => $this->bin->code, 'barcode' => $this->bin->barcode] : null)`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `metrics`: `$this->when($this->resource->getAttribute('metrics') !== null, fn(): mixed => $this->resource->getAttribute('metrics'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $unit`
- **Eager Loading (`with`/`load`)**: `['bin:id,code,barcode', 'warehouse:id,code,name']`
- **Service / Action Calls**: `$this->metrics->rollup()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/load-units/{id}`

- **Route Name**: `api.v1.wms.load-units.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $unit`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/damage`

- **Route Name**: `api.v1.wms.load-units.damage`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@damage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitSealRequest`
  - **Regole**:
    - `seal_number`: `['nullable', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->markDamaged()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/load-units/{id}/label`

- **Route Name**: `api.v1.wms.load-units.label`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['payload' => $this->labels->payload($unit), 'html' => $this->labels->html($unit), 'zpl' => $this->labels->zpl($unit)]]), default => response($this->labels->zpl($unit)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $unit`
- **Service / Action Calls**: `$this->labels->pdf()`, `$this->labels->payload()`, `$this->labels->html()`, `$this->labels->zpl()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'pdf'`
  - Branch: `match ($format) => 'html'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/merge`

- **Route Name**: `api.v1.wms.load-units.merge`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@merge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitLinkRequest`
  - **Regole**:
    - `target_load_unit_id`: `['required', 'uuid', $this->ownRow('wms_load_units')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->merge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/move`

- **Route Name**: `api.v1.wms.load-units.move`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitMoveRequest`
  - **Regole**:
    - `destination_bin_id`: `['required', 'uuid', $this->ownRow('warehouse_bins')]`
    - `scanned_source_barcode`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rack.aisle.zone'`
- **Service / Action Calls**: `$this->service->move()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['scanned_source_barcode']) && ($source === null || strcasecmp((string) $source->barcode, (string) $data['scanned_source_barcode']) !== 0))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/nest`

- **Route Name**: `api.v1.wms.load-units.nest`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@nest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitLinkRequest`
  - **Regole**:
    - `target_load_unit_id`: `['required', 'uuid', $this->ownRow('wms_load_units')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->nest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/pack`

- **Route Name**: `api.v1.wms.load-units.pack`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@pack`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitContentRequest`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->ownRow('stock_items')]`
    - `lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->pack()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/load-units/{id}/putaway-suggestions`

- **Route Name**: `api.v1.wms.load-units.putaway-suggestions`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@putawaySuggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->putaway->suggest($unit, (int) ($request->validated('limit') ?? 5)), 'meta' => ['weights' => LoadUnitPutawayService::WEIGHTS]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $unit`
- **Service / Action Calls**: `$this->putaway->suggest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/reopen`

- **Route Name**: `api.v1.wms.load-units.reopen`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/seal`

- **Route Name**: `api.v1.wms.load-units.seal`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@seal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitSealRequest`
  - **Regole**:
    - `seal_number`: `['nullable', 'string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->seal()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/split`

- **Route Name**: `api.v1.wms.load-units.split`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@split`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitSplitRequest`
  - **Regole**:
    - `container_type`: `['nullable', 'string', Rule::enum(ContainerType::class)]`
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.stock_item_id`: `['required', 'uuid', $this->ownRow('stock_items')]`
    - `lines.*.lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->split()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/load-units/{id}/tree`

- **Route Name**: `api.v1.wms.load-units.tree`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->service->tree($unit)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $unit`
- **Service / Action Calls**: `$this->service->tree()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/unnest`

- **Route Name**: `api.v1.wms.load-units.unnest`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@unnest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->unnest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/load-units/{id}/unpack`

- **Route Name**: `api.v1.wms.load-units.unpack`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\LoadUnitActionController@unpack`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\LoadUnitContentRequest`
  - **Regole**:
    - `stock_item_id`: `['required', 'uuid', $this->ownRow('stock_items')]`
    - `lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`
    - `quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->unpack()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/manifests`

- **Route Name**: `api.v1.wms.manifests.index`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ManifestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ManifestResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `manifest_number`: `$this->manifest_number`
  - `manifest_date`: `$this->manifest_date->toDateString()`
  - `status`: `$this->status`
  - `shipments_count`: `$this->shipments_count`
  - `parcels_count`: `$this->parcels_count`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `shipments`: `ShipmentResource::collection($this->whenLoaded('shipments'))`
  - **Nested Resource `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `carrier_service_id`: `$this->carrier_service_id`
    - `dock_door_id`: `$this->dock_door_id`
    - `manifest_id`: `$this->manifest_id`
    - `shipment_number`: `$this->shipment_number`
    - `status`: `$this->status`
    - `recipient`: `$this->recipient`
    - `destination_country`: `$this->destination_country`
    - `rate_zone`: `$this->rate_zone`
    - `tracking_number`: `$this->tracking_number`
    - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
    - `parcels_count`: `$this->parcels_count`
    - `pallets_count`: `$this->pallets_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `estimated_cost`: `$this->estimated_cost`
    - `waybill_data`: `$this->waybill_data`
    - `planned_at`: `$this->planned_at?->toIso8601String()`
    - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
    - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
    - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
    - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsCarrierManifest::class`
- **Eager Loading (`with`/`load`)**: `'carrier:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/manifests/close`

- **Route Name**: `api.v1.wms.manifests.close`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ManifestController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\ManifestCloseRequest`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->ownRow('warehouses')]`
    - `shipping_carrier_id`: `['required', 'uuid', $this->ownRow('shipping_carriers')]`
    - `manifest_date`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ManifestResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `manifest_number`: `$this->manifest_number`
  - `manifest_date`: `$this->manifest_date->toDateString()`
  - `status`: `$this->status`
  - `shipments_count`: `$this->shipments_count`
  - `parcels_count`: `$this->parcels_count`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `shipments`: `ShipmentResource::collection($this->whenLoaded('shipments'))`
  - **Nested Resource `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `carrier_service_id`: `$this->carrier_service_id`
    - `dock_door_id`: `$this->dock_door_id`
    - `manifest_id`: `$this->manifest_id`
    - `shipment_number`: `$this->shipment_number`
    - `status`: `$this->status`
    - `recipient`: `$this->recipient`
    - `destination_country`: `$this->destination_country`
    - `rate_zone`: `$this->rate_zone`
    - `tracking_number`: `$this->tracking_number`
    - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
    - `parcels_count`: `$this->parcels_count`
    - `pallets_count`: `$this->pallets_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `estimated_cost`: `$this->estimated_cost`
    - `waybill_data`: `$this->waybill_data`
    - `planned_at`: `$this->planned_at?->toIso8601String()`
    - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
    - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
    - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
    - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsCarrierManifest::class`
- **Service / Action Calls**: `$this->service->closeManifest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/manifests/{id}`

- **Route Name**: `api.v1.wms.manifests.show`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ManifestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ManifestResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `manifest_number`: `$this->manifest_number`
  - `manifest_date`: `$this->manifest_date->toDateString()`
  - `status`: `$this->status`
  - `shipments_count`: `$this->shipments_count`
  - `parcels_count`: `$this->parcels_count`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `shipments`: `ShipmentResource::collection($this->whenLoaded('shipments'))`
  - **Nested Resource `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `carrier_service_id`: `$this->carrier_service_id`
    - `dock_door_id`: `$this->dock_door_id`
    - `manifest_id`: `$this->manifest_id`
    - `shipment_number`: `$this->shipment_number`
    - `status`: `$this->status`
    - `recipient`: `$this->recipient`
    - `destination_country`: `$this->destination_country`
    - `rate_zone`: `$this->rate_zone`
    - `tracking_number`: `$this->tracking_number`
    - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
    - `parcels_count`: `$this->parcels_count`
    - `pallets_count`: `$this->pallets_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `estimated_cost`: `$this->estimated_cost`
    - `waybill_data`: `$this->waybill_data`
    - `planned_at`: `$this->planned_at?->toIso8601String()`
    - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
    - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
    - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
    - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $manifest`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/manifests/{id}/dispatch`

- **Route Name**: `api.v1.wms.manifests.dispatch`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ManifestController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ManifestResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `shipping_carrier_id`: `$this->shipping_carrier_id`
  - `manifest_number`: `$this->manifest_number`
  - `manifest_date`: `$this->manifest_date->toDateString()`
  - `status`: `$this->status`
  - `shipments_count`: `$this->shipments_count`
  - `parcels_count`: `$this->parcels_count`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `carrier`: `$this->whenLoaded('carrier', fn(): ?array => $this->carrier !== null ? ['id' => $this->carrier->id, 'code' => $this->carrier->code, 'name' => $this->carrier->name] : null)`
  - `shipments`: `ShipmentResource::collection($this->whenLoaded('shipments'))`
  - **Nested Resource `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`**:
    - `id`: `$this->id`
    - `warehouse_id`: `$this->warehouse_id`
    - `carrier_service_id`: `$this->carrier_service_id`
    - `dock_door_id`: `$this->dock_door_id`
    - `manifest_id`: `$this->manifest_id`
    - `shipment_number`: `$this->shipment_number`
    - `status`: `$this->status`
    - `recipient`: `$this->recipient`
    - `destination_country`: `$this->destination_country`
    - `rate_zone`: `$this->rate_zone`
    - `tracking_number`: `$this->tracking_number`
    - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
    - `parcels_count`: `$this->parcels_count`
    - `pallets_count`: `$this->pallets_count`
    - `gross_weight_kg`: `$this->gross_weight_kg`
    - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
    - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
    - `estimated_cost`: `$this->estimated_cost`
    - `waybill_data`: `$this->waybill_data`
    - `planned_at`: `$this->planned_at?->toIso8601String()`
    - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
    - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
    - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
    - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $manifest`
- **Service / Action Calls**: `$this->service->dispatchManifest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/manifests/{id}/document`

- **Route Name**: `api.v1.wms.manifests.document`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ManifestController@document`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['html' => $html]]) : response($this->documents->pdf($html)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $manifest`
- **Service / Action Calls**: `$this->documents->manifestHtml()`, `$this->documents->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/carton-types`

- **Route Name**: `api.v1.wms.packing.carton-types.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\CartonTypeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\CartonTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `unit_cost`: `$this->unit_cost`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsCartonType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/carton-types`

- **Route Name**: `api.v1.wms.packing.carton-types.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\CartonTypeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\CartonTypeRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carton_types', 'code')], 'name' => ['required', 'string', 'max:120'], 'length_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'width_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'height_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'tare_weight_kg' => ['required', 'numeric', 'min:0', 'max:99999'], 'max_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:99999'], 'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:999999'], 'is_active' => ['boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\CartonTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `unit_cost`: `$this->unit_cost`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsCartonType::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/carton-types/{id}`

- **Route Name**: `api.v1.wms.packing.carton-types.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\CartonTypeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\CartonTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `unit_cost`: `$this->unit_cost`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $type`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/packing/carton-types/{id}`

- **Route Name**: `api.v1.wms.packing.carton-types.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\CartonTypeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\CartonTypeRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_carton_types', 'code')], 'name' => ['required', 'string', 'max:120'], 'length_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'width_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'height_cm' => ['required', 'numeric', 'gt:0', 'max:9999'], 'tare_weight_kg' => ['required', 'numeric', 'min:0', 'max:99999'], 'max_weight_kg' => ['nullable', 'numeric', 'gt:0', 'max:99999'], 'unit_cost' => ['nullable', 'numeric', 'min:0', 'max:999999'], 'is_active' => ['boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\CartonTypeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `tare_weight_kg`: `$this->tare_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `unit_cost`: `$this->unit_cost`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $type`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/packing/carton-types/{id}`

- **Route Name**: `api.v1.wms.packing.carton-types.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\CartonTypeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $type`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/item-profiles`

- **Route Name**: `api.v1.wms.packing.item-profiles.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `missing`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ItemLogisticsProfileResource`
  - `stock_item_id`: `$item->id`
  - `sku`: `$item->sku`
  - `name`: `$item->name`
  - `weight_kg`: `$item->weight_kg`
  - `volume_m3`: `$item->volume_m3`
  - `length_cm`: `$profile?->length_cm`
  - `width_cm`: `$profile?->width_cm`
  - `height_cm`: `$profile?->height_cm`
  - `is_stackable`: `$profile->is_stackable ?? true`
  - `has_dimensions`: `$profile?->length_cm !== null && $profile->width_cm !== null && $profile->height_cm !== null`
  - `has_profile`: `$profile !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsItemLogisticsProfile::class`
- **Service / Action Calls**: `$this->service->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/packing/item-profiles/{id}`

- **Route Name**: `api.v1.wms.packing.item-profiles.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\ItemLogisticsProfileRequest`
  - **Regole**:
    - `length_cm`: `['nullable', 'numeric', 'gt:0', 'max:9999']`
    - `width_cm`: `['nullable', 'numeric', 'gt:0', 'max:9999']`
    - `height_cm`: `['nullable', 'numeric', 'gt:0', 'max:9999']`
    - `is_stackable`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ItemLogisticsProfileResource`
  - `stock_item_id`: `$item->id`
  - `sku`: `$item->sku`
  - `name`: `$item->name`
  - `weight_kg`: `$item->weight_kg`
  - `volume_m3`: `$item->volume_m3`
  - `length_cm`: `$profile?->length_cm`
  - `width_cm`: `$profile?->width_cm`
  - `height_cm`: `$profile?->height_cm`
  - `is_stackable`: `$profile->is_stackable ?? true`
  - `has_dimensions`: `$profile?->length_cm !== null && $profile->width_cm !== null && $profile->height_cm !== null`
  - `has_profile`: `$profile !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', new WmsItemLogisticsProfile(['tenant_id' => $item->tenant_id]`
- **Service / Action Calls**: `$this->service->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/packing/item-profiles/{id}`

- **Route Name**: `api.v1.wms.packing.item-profiles.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\ItemLogisticsProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', new WmsItemLogisticsProfile(['tenant_id' => $item->tenant_id]`
- **Service / Action Calls**: `$this->service->reset()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `PUT /api/v1/wms/packing/parcels/{id}`

- **Route Name**: `api.v1.wms.packing.parcels.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@updateParcel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingParcelRequest`
  - **Regole**:
    - `packaging_type_code`: `['sometimes', 'nullable', 'string', Rule::in(app(PackagingCatalog::class)->codes((string) app(TenantContext::class)->getTenantId()))]`
    - `length_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `width_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `height_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `items`: `['sometimes', 'array', 'max:500']`
    - `items.*.sales_order_line_id`: `['required', 'uuid']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `items.*.lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`
  - `id`: `$this->id`
  - `packing_session_id`: `$this->packing_session_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `parcel_number`: `$this->parcel_number`
  - `sscc_code`: `$this->sscc_code`
  - `tracking_number`: `$this->tracking_number`
  - `packaging_type_code`: `$this->packaging_type_code`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
  - `actual_weight_kg`: `$this->actual_weight_kg`
  - `weight_source`: `$this->weight_source`
  - `carrier_label_format`: `$this->carrier_label_format`
  - `has_label`: `$this->carrier_label_payload !== null`
  - `status`: `$this->status`
  - `packed_at`: `$this->packed_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $parcel`
- **Service / Action Calls**: `$this->packing->updateParcel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/packing/parcels/{id}`

- **Route Name**: `api.v1.wms.packing.parcels.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@deleteParcel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $parcel`
- **Service / Action Calls**: `$this->packing->deleteParcel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/parcels/{id}/close`

- **Route Name**: `api.v1.wms.packing.parcels.close`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@closeParcel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingCloseRequest`
  - **Regole**:
    - `label_format`: `['nullable', 'string', Rule::in(['ZPL', 'PDF', 'zpl', 'pdf'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`
  - `id`: `$this->id`
  - `packing_session_id`: `$this->packing_session_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `parcel_number`: `$this->parcel_number`
  - `sscc_code`: `$this->sscc_code`
  - `tracking_number`: `$this->tracking_number`
  - `packaging_type_code`: `$this->packaging_type_code`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
  - `actual_weight_kg`: `$this->actual_weight_kg`
  - `weight_source`: `$this->weight_source`
  - `carrier_label_format`: `$this->carrier_label_format`
  - `has_label`: `$this->carrier_label_payload !== null`
  - `status`: `$this->status`
  - `packed_at`: `$this->packed_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $parcel`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->packing->closeParcel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/parcels/{id}/label`

- **Route Name**: `api.v1.wms.packing.parcels.label`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'zpl'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $parcel`
- **Service / Action Calls**: `$this->packing->label()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/parcels/{id}/weight`

- **Route Name**: `api.v1.wms.packing.parcels.weight`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@recordWeight`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingWeightRequest`
  - **Regole**:
    - `source`: `['required', 'string', Rule::enum(WeightSource::class)]`
    - `weight_kg`: `['required_unless:source,theoretical', 'nullable', 'numeric', 'gt:0', 'max:99999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`
  - `id`: `$this->id`
  - `packing_session_id`: `$this->packing_session_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `parcel_number`: `$this->parcel_number`
  - `sscc_code`: `$this->sscc_code`
  - `tracking_number`: `$this->tracking_number`
  - `packaging_type_code`: `$this->packaging_type_code`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
  - `actual_weight_kg`: `$this->actual_weight_kg`
  - `weight_source`: `$this->weight_source`
  - `carrier_label_format`: `$this->carrier_label_format`
  - `has_label`: `$this->carrier_label_payload !== null`
  - `status`: `$this->status`
  - `packed_at`: `$this->packed_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $parcel`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->packing->recordWeight()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/scan`

- **Route Name**: `api.v1.wms.packing.scan`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingScanRequest`
  - **Regole**:
    - `station_id`: `['required', 'uuid', $this->ownRow('packing_stations')]`
    - `barcode`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PackingSession::class`
- **Service / Action Calls**: `$this->packing->scan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/sessions`

- **Route Name**: `api.v1.wms.packing.sessions.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingSessionResource`
  - `id`: `$session->id`
  - `picking_wave_id`: `$session->picking_wave_id`
  - `sales_order_id`: `$session->sales_order_id`
  - `packing_station_id`: `$session->packing_station_id`
  - `operator_user_id`: `$session->operator_user_id`
  - `status`: `$session->status`
  - `delivery_note_id`: `$session->delivery_note_id`
  - `delivery_note_number`: `$session->delivery_note_number`
  - `started_at`: `$session->started_at?->toIso8601String()`
  - `closed_at`: `$session->closed_at?->toIso8601String()`
  - `order`: `$this->context['order'] ?? null`
  - `wave_order`: `isset($this->context['wave_order']) ? ['id' => $this->context['wave_order']->id, 'tote_barcode' => $this->context['wave_order']->tote_barcode, 'cart_slot_code' => $this->context['wave_order']->cart_slot_code, 'status' => $this->context['wave_order']->status] : null`
  - `lines`: `$this->context['lines'] ?? []`
  - `packaging_types`: `$this->context['packaging_types'] ?? []`
  - `next_order`: `$this->context['next_order'] ?? null`
  - `parcels`: `$session->relationLoaded('parcels') ? $session->parcels->map(fn(ShipmentParcel $parcel): array => (new ShipmentParcelResource($parcel))->toArray($request))->all() : []`
  - **Nested Resource `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`**:
    - `id`: `$this->id`
    - `packing_session_id`: `$this->packing_session_id`
    - `sales_order_id`: `$this->sales_order_id`
    - `delivery_note_id`: `$this->delivery_note_id`
    - `parcel_number`: `$this->parcel_number`
    - `sscc_code`: `$this->sscc_code`
    - `tracking_number`: `$this->tracking_number`
    - `packaging_type_code`: `$this->packaging_type_code`
    - `length_cm`: `$this->length_cm`
    - `width_cm`: `$this->width_cm`
    - `height_cm`: `$this->height_cm`
    - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
    - `actual_weight_kg`: `$this->actual_weight_kg`
    - `weight_source`: `$this->weight_source`
    - `carrier_label_format`: `$this->carrier_label_format`
    - `has_label`: `$this->carrier_label_payload !== null`
    - `status`: `$this->status`
    - `packed_at`: `$this->packed_at?->toIso8601String()`
    - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PackingSession::class`
- **Eager Loading (`with`/`load`)**: `['parcels']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/sessions/{id}`

- **Route Name**: `api.v1.wms.packing.sessions.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/sessions/{id}/cancel`

- **Route Name**: `api.v1.wms.packing.sessions.cancel`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingSessionResource`
  - `id`: `$session->id`
  - `picking_wave_id`: `$session->picking_wave_id`
  - `sales_order_id`: `$session->sales_order_id`
  - `packing_station_id`: `$session->packing_station_id`
  - `operator_user_id`: `$session->operator_user_id`
  - `status`: `$session->status`
  - `delivery_note_id`: `$session->delivery_note_id`
  - `delivery_note_number`: `$session->delivery_note_number`
  - `started_at`: `$session->started_at?->toIso8601String()`
  - `closed_at`: `$session->closed_at?->toIso8601String()`
  - `order`: `$this->context['order'] ?? null`
  - `wave_order`: `isset($this->context['wave_order']) ? ['id' => $this->context['wave_order']->id, 'tote_barcode' => $this->context['wave_order']->tote_barcode, 'cart_slot_code' => $this->context['wave_order']->cart_slot_code, 'status' => $this->context['wave_order']->status] : null`
  - `lines`: `$this->context['lines'] ?? []`
  - `packaging_types`: `$this->context['packaging_types'] ?? []`
  - `next_order`: `$this->context['next_order'] ?? null`
  - `parcels`: `$session->relationLoaded('parcels') ? $session->parcels->map(fn(ShipmentParcel $parcel): array => (new ShipmentParcelResource($parcel))->toArray($request))->all() : []`
  - **Nested Resource `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`**:
    - `id`: `$this->id`
    - `packing_session_id`: `$this->packing_session_id`
    - `sales_order_id`: `$this->sales_order_id`
    - `delivery_note_id`: `$this->delivery_note_id`
    - `parcel_number`: `$this->parcel_number`
    - `sscc_code`: `$this->sscc_code`
    - `tracking_number`: `$this->tracking_number`
    - `packaging_type_code`: `$this->packaging_type_code`
    - `length_cm`: `$this->length_cm`
    - `width_cm`: `$this->width_cm`
    - `height_cm`: `$this->height_cm`
    - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
    - `actual_weight_kg`: `$this->actual_weight_kg`
    - `weight_source`: `$this->weight_source`
    - `carrier_label_format`: `$this->carrier_label_format`
    - `has_label`: `$this->carrier_label_payload !== null`
    - `status`: `$this->status`
    - `packed_at`: `$this->packed_at?->toIso8601String()`
    - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Service / Action Calls**: `$this->packing->cancelSession()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/sessions/{id}/cartonize`

- **Route Name**: `api.v1.wms.packing.sessions.cartonize`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@cartonize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingCartonizeRequest`
  - **Regole**:
    - `apply`: `['sometimes', 'boolean']`
    - `replace_open`: `['sometimes', 'boolean']`
    - `carton_codes`: `['sometimes', 'nullable', 'array', 'max:50']`
    - `carton_codes.*`: `['string', 'distinct', Rule::in(app(PackagingCatalog::class)->codes((string) app(TenantContext::class)->getTenantId()))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`
  - `id`: `$this->id`
  - `packing_session_id`: `$this->packing_session_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `parcel_number`: `$this->parcel_number`
  - `sscc_code`: `$this->sscc_code`
  - `tracking_number`: `$this->tracking_number`
  - `packaging_type_code`: `$this->packaging_type_code`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
  - `actual_weight_kg`: `$this->actual_weight_kg`
  - `weight_source`: `$this->weight_source`
  - `carrier_label_format`: `$this->carrier_label_format`
  - `has_label`: `$this->carrier_label_payload !== null`
  - `status`: `$this->status`
  - `packed_at`: `$this->packed_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->packing->cartonize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/sessions/{id}/close`

- **Route Name**: `api.v1.wms.packing.sessions.close`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingCloseRequest`
  - **Regole**:
    - `label_format`: `['nullable', 'string', Rule::in(['ZPL', 'PDF', 'zpl', 'pdf'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingSessionResource`
  - `id`: `$session->id`
  - `picking_wave_id`: `$session->picking_wave_id`
  - `sales_order_id`: `$session->sales_order_id`
  - `packing_station_id`: `$session->packing_station_id`
  - `operator_user_id`: `$session->operator_user_id`
  - `status`: `$session->status`
  - `delivery_note_id`: `$session->delivery_note_id`
  - `delivery_note_number`: `$session->delivery_note_number`
  - `started_at`: `$session->started_at?->toIso8601String()`
  - `closed_at`: `$session->closed_at?->toIso8601String()`
  - `order`: `$this->context['order'] ?? null`
  - `wave_order`: `isset($this->context['wave_order']) ? ['id' => $this->context['wave_order']->id, 'tote_barcode' => $this->context['wave_order']->tote_barcode, 'cart_slot_code' => $this->context['wave_order']->cart_slot_code, 'status' => $this->context['wave_order']->status] : null`
  - `lines`: `$this->context['lines'] ?? []`
  - `packaging_types`: `$this->context['packaging_types'] ?? []`
  - `next_order`: `$this->context['next_order'] ?? null`
  - `parcels`: `$session->relationLoaded('parcels') ? $session->parcels->map(fn(ShipmentParcel $parcel): array => (new ShipmentParcelResource($parcel))->toArray($request))->all() : []`
  - **Nested Resource `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`**:
    - `id`: `$this->id`
    - `packing_session_id`: `$this->packing_session_id`
    - `sales_order_id`: `$this->sales_order_id`
    - `delivery_note_id`: `$this->delivery_note_id`
    - `parcel_number`: `$this->parcel_number`
    - `sscc_code`: `$this->sscc_code`
    - `tracking_number`: `$this->tracking_number`
    - `packaging_type_code`: `$this->packaging_type_code`
    - `length_cm`: `$this->length_cm`
    - `width_cm`: `$this->width_cm`
    - `height_cm`: `$this->height_cm`
    - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
    - `actual_weight_kg`: `$this->actual_weight_kg`
    - `weight_source`: `$this->weight_source`
    - `carrier_label_format`: `$this->carrier_label_format`
    - `has_label`: `$this->carrier_label_payload !== null`
    - `status`: `$this->status`
    - `packed_at`: `$this->packed_at?->toIso8601String()`
    - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Eager Loading (`with`/`load`)**: `'parcels.items'`
- **Service / Action Calls**: `$this->packing->closeOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/sessions/{id}/packing-list`

- **Route Name**: `api.v1.wms.packing.sessions.packing-list`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@packingList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'json'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $session`
- **Service / Action Calls**: `$this->packing->packingListData()`, `$this->documents->packingListHtml()`, `$this->documents->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ((string) $request->query('format', 'json')) => 'html'`
  - Branch: `match ((string) $request->query('format', 'json')) => 'pdf'`
  - Branch: `match ((string) $request->query('format', 'json')) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/sessions/{id}/parcels`

- **Route Name**: `api.v1.wms.packing.sessions.parcels.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@addParcel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingParcelRequest`
  - **Regole**:
    - `packaging_type_code`: `['sometimes', 'nullable', 'string', Rule::in(app(PackagingCatalog::class)->codes((string) app(TenantContext::class)->getTenantId()))]`
    - `length_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `width_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `height_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:9999']`
    - `items`: `['sometimes', 'array', 'max:500']`
    - `items.*.sales_order_line_id`: `['required', 'uuid']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0', 'max:999999999']`
    - `items.*.lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\ShipmentParcelResource`
  - `id`: `$this->id`
  - `packing_session_id`: `$this->packing_session_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `parcel_number`: `$this->parcel_number`
  - `sscc_code`: `$this->sscc_code`
  - `tracking_number`: `$this->tracking_number`
  - `packaging_type_code`: `$this->packaging_type_code`
  - `length_cm`: `$this->length_cm`
  - `width_cm`: `$this->width_cm`
  - `height_cm`: `$this->height_cm`
  - `theoretical_weight_kg`: `$this->theoretical_weight_kg`
  - `actual_weight_kg`: `$this->actual_weight_kg`
  - `weight_source`: `$this->weight_source`
  - `carrier_label_format`: `$this->carrier_label_format`
  - `has_label`: `$this->carrier_label_payload !== null`
  - `status`: `$this->status`
  - `packed_at`: `$this->packed_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ShipmentParcelItem $item): array => ['id' => $item->id, 'sales_order_line_id' => $item->sales_order_line_id, 'product_id' => $item->product_id, 'lot_id' => $item->lot_id, 'quantity' => $item->quantity])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->packing->addParcel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/stations`

- **Route Name**: `api.v1.wms.packing.stations.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingStationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `scale_mode`: `$this->scale_mode`
  - `scale_endpoint`: `$this->scale_endpoint`
  - `last_scale_weight_kg`: `$this->last_scale_weight_kg`
  - `last_scale_at`: `$this->last_scale_at?->toIso8601String()`
  - `label_printer_name`: `$this->label_printer_name`
  - `doc_printer_name`: `$this->doc_printer_name`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PackingStation::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/stations`

- **Route Name**: `api.v1.wms.packing.stations.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingStationRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('packing_stations', 'code')], 'name' => ['required', 'string', 'max:120'], 'scale_mode' => ['string', Rule::enum(ScaleMode::class)], 'scale_endpoint' => ['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9.\-]+:\d{2,5}$/'], 'label_printer_name' => ['nullable', 'string', 'max:120'], 'doc_printer_name' => ['nullable', 'string', 'max:120'], 'is_active' => ['boolean']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingStationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `scale_mode`: `$this->scale_mode`
  - `scale_endpoint`: `$this->scale_endpoint`
  - `last_scale_weight_kg`: `$this->last_scale_weight_kg`
  - `last_scale_at`: `$this->last_scale_at?->toIso8601String()`
  - `label_printer_name`: `$this->label_printer_name`
  - `doc_printer_name`: `$this->doc_printer_name`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PackingStation::class`
- **Eager Loading (`with`/`load`)**: `'warehouse:id,code,name'`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/stations/{id}`

- **Route Name**: `api.v1.wms.packing.stations.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingStationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `scale_mode`: `$this->scale_mode`
  - `scale_endpoint`: `$this->scale_endpoint`
  - `last_scale_weight_kg`: `$this->last_scale_weight_kg`
  - `last_scale_at`: `$this->last_scale_at?->toIso8601String()`
  - `label_printer_name`: `$this->label_printer_name`
  - `doc_printer_name`: `$this->doc_printer_name`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $station`
- **Eager Loading (`with`/`load`)**: `'warehouse:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/packing/stations/{id}`

- **Route Name**: `api.v1.wms.packing.stations.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingStationRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('packing_stations', 'code')], 'name' => ['required', 'string', 'max:120'], 'scale_mode' => ['string', Rule::enum(ScaleMode::class)], 'scale_endpoint' => ['nullable', 'string', 'max:255', 'regex:/^[A-Za-z0-9.\-]+:\d{2,5}$/'], 'label_printer_name' => ['nullable', 'string', 'max:120'], 'doc_printer_name' => ['nullable', 'string', 'max:120'], 'is_active' => ['boolean']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PackingStationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `scale_mode`: `$this->scale_mode`
  - `scale_endpoint`: `$this->scale_endpoint`
  - `last_scale_weight_kg`: `$this->last_scale_weight_kg`
  - `last_scale_at`: `$this->last_scale_at?->toIso8601String()`
  - `label_printer_name`: `$this->label_printer_name`
  - `doc_printer_name`: `$this->doc_printer_name`
  - `is_active`: `$this->is_active`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $station`
- **Eager Loading (`with`/`load`)**: `'warehouse:id,code,name'`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/packing/stations/{id}`

- **Route Name**: `api.v1.wms.packing.stations.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $station`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/packing/stations/{id}/scale`

- **Route Name**: `api.v1.wms.packing.stations.scale`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@scale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->scales->read($station)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $station`
- **Service / Action Calls**: `$this->scales->read()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/stations/{id}/scale-reading`

- **Route Name**: `api.v1.wms.packing.stations.scale-reading`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingStationController@pushScale`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingScaleReadingRequest`
  - **Regole**:
    - `weight_kg`: `['required', 'numeric', 'gt:0', 'max:99999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->scales->read($station->refresh())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $station`
- **Service / Action Calls**: `$this->scales->push()`, `$this->scales->read()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/packing/ventilation`

- **Route Name**: `api.v1.wms.packing.ventilation`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PackingWorkbenchController@ventilation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PackingVentilationRequest`
  - **Regole**:
    - `wave_id`: `['required', 'uuid', $this->ownRow('picking_waves')]`
    - `barcode`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->packing->ventilation($this->tenantId(), (string) $data['wave_id'], (string) $data['barcode'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PackingSession::class`
- **Service / Action Calls**: `$this->packing->ventilation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/pallet-builds`

- **Route Name**: `api.v1.wms.pallet-builds.index`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\PalletBuildResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `load_unit_id`: `$this->load_unit_id`
  - `lpn`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->lpn)`
  - `sscc`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->sscc)`
  - `container_type`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->container_type)`
  - `unit_status`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->status)`
  - `destination_key`: `$this->destination_key`
  - `destination_country`: `$this->destination_country`
  - `destination_postal_code`: `$this->destination_postal_code`
  - `carrier`: `$this->carrier`
  - `parcels_count`: `$this->parcels_count`
  - `orders_count`: `$this->orders_count`
  - `parcels_weight_kg`: `$this->parcels_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `stack_height_cm`: `$this->stack_height_cm`
  - `status`: `$this->status`
  - `parcels`: `$this->whenLoaded('parcels', fn(): array => $this->parcels->map(static fn(WmsPalletBuildParcel $row): array => ['id' => $row->id, 'shipment_parcel_id' => $row->shipment_parcel_id, 'parcel_number' => $row->parcel?->parcel_number, 'sscc_code' => $row->parcel?->sscc_code, 'sales_order_id' => $row->sales_order_id, 'order_number' => $row->salesOrder?->order_number, 'layer_number' => $row->layer_number, 'position' => $row->position, 'weight_kg' => $row->weight_kg, 'volume_m3' => $row->volume_m3, 'is_stackable' => $row->is_stackable])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsPalletBuild::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/pallet-builds`

- **Route Name**: `api.v1.wms.pallet-builds.store`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\PalletConsolidationRequest`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->ownRow('warehouses')]`
    - `sales_order_ids`: `['sometimes', 'nullable', 'array', 'max:500']`
    - `sales_order_ids.*`: `['uuid', 'distinct', $this->ownRow('sales_orders')]`
    - `destination_keys`: `['sometimes', 'nullable', 'array', 'max:200']`
    - `destination_keys.*`: `['string', 'max:190']`
    - `carrier`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `group_by`: `['sometimes', 'nullable', 'string', Rule::in([PalletConsolidationService::GroupByPostalCode, PalletConsolidationService::GroupByAddress])]`
    - `container_type`: `['sometimes', 'nullable', 'string', Rule::in(['euro_pallet', 'industrial_pallet', 'roll_cage'])]`
    - `max_weight_kg`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:100000']`
    - `max_height_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:1000']`
    - `bin_id`: `['sometimes', 'nullable', 'uuid', $this->ownRow('warehouse_bins')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\PalletBuildResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `load_unit_id`: `$this->load_unit_id`
  - `lpn`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->lpn)`
  - `sscc`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->sscc)`
  - `container_type`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->container_type)`
  - `unit_status`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->status)`
  - `destination_key`: `$this->destination_key`
  - `destination_country`: `$this->destination_country`
  - `destination_postal_code`: `$this->destination_postal_code`
  - `carrier`: `$this->carrier`
  - `parcels_count`: `$this->parcels_count`
  - `orders_count`: `$this->orders_count`
  - `parcels_weight_kg`: `$this->parcels_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `stack_height_cm`: `$this->stack_height_cm`
  - `status`: `$this->status`
  - `parcels`: `$this->whenLoaded('parcels', fn(): array => $this->parcels->map(static fn(WmsPalletBuildParcel $row): array => ['id' => $row->id, 'shipment_parcel_id' => $row->shipment_parcel_id, 'parcel_number' => $row->parcel?->parcel_number, 'sscc_code' => $row->parcel?->sscc_code, 'sales_order_id' => $row->sales_order_id, 'order_number' => $row->salesOrder?->order_number, 'layer_number' => $row->layer_number, 'position' => $row->position, 'weight_kg' => $row->weight_kg, 'volume_m3' => $row->volume_m3, 'is_stackable' => $row->is_stackable])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsPalletBuild::class`
- **Service / Action Calls**: `$this->service->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/wms/pallet-builds/plan`

- **Route Name**: `api.v1.wms.pallet-builds.plan`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@plan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\PalletConsolidationRequest`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->ownRow('warehouses')]`
    - `sales_order_ids`: `['sometimes', 'nullable', 'array', 'max:500']`
    - `sales_order_ids.*`: `['uuid', 'distinct', $this->ownRow('sales_orders')]`
    - `destination_keys`: `['sometimes', 'nullable', 'array', 'max:200']`
    - `destination_keys.*`: `['string', 'max:190']`
    - `carrier`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `group_by`: `['sometimes', 'nullable', 'string', Rule::in([PalletConsolidationService::GroupByPostalCode, PalletConsolidationService::GroupByAddress])]`
    - `container_type`: `['sometimes', 'nullable', 'string', Rule::in(['euro_pallet', 'industrial_pallet', 'roll_cage'])]`
    - `max_weight_kg`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:100000']`
    - `max_height_cm`: `['sometimes', 'nullable', 'numeric', 'gt:0', 'max:1000']`
    - `bin_id`: `['sometimes', 'nullable', 'uuid', $this->ownRow('warehouse_bins')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->plan($this->tenantId(), $this->criteria($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsPalletBuild::class`
- **Service / Action Calls**: `$this->service->plan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/pallet-builds/{id}`

- **Route Name**: `api.v1.wms.pallet-builds.show`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\PalletBuildResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `load_unit_id`: `$this->load_unit_id`
  - `lpn`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->lpn)`
  - `sscc`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->sscc)`
  - `container_type`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->container_type)`
  - `unit_status`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->status)`
  - `destination_key`: `$this->destination_key`
  - `destination_country`: `$this->destination_country`
  - `destination_postal_code`: `$this->destination_postal_code`
  - `carrier`: `$this->carrier`
  - `parcels_count`: `$this->parcels_count`
  - `orders_count`: `$this->orders_count`
  - `parcels_weight_kg`: `$this->parcels_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `stack_height_cm`: `$this->stack_height_cm`
  - `status`: `$this->status`
  - `parcels`: `$this->whenLoaded('parcels', fn(): array => $this->parcels->map(static fn(WmsPalletBuildParcel $row): array => ['id' => $row->id, 'shipment_parcel_id' => $row->shipment_parcel_id, 'parcel_number' => $row->parcel?->parcel_number, 'sscc_code' => $row->parcel?->sscc_code, 'sales_order_id' => $row->sales_order_id, 'order_number' => $row->salesOrder?->order_number, 'layer_number' => $row->layer_number, 'position' => $row->position, 'weight_kg' => $row->weight_kg, 'volume_m3' => $row->volume_m3, 'is_stackable' => $row->is_stackable])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $build`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/pallet-builds/{id}/dissolve`

- **Route Name**: `api.v1.wms.pallet-builds.dissolve`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\PalletBuildController@dissolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\PalletBuildResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `load_unit_id`: `$this->load_unit_id`
  - `lpn`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->lpn)`
  - `sscc`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->sscc)`
  - `container_type`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->container_type)`
  - `unit_status`: `$this->whenLoaded('loadUnit', fn(): ?string => $this->loadUnit?->status)`
  - `destination_key`: `$this->destination_key`
  - `destination_country`: `$this->destination_country`
  - `destination_postal_code`: `$this->destination_postal_code`
  - `carrier`: `$this->carrier`
  - `parcels_count`: `$this->parcels_count`
  - `orders_count`: `$this->orders_count`
  - `parcels_weight_kg`: `$this->parcels_weight_kg`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volume_m3`: `$this->volume_m3`
  - `stack_height_cm`: `$this->stack_height_cm`
  - `status`: `$this->status`
  - `parcels`: `$this->whenLoaded('parcels', fn(): array => $this->parcels->map(static fn(WmsPalletBuildParcel $row): array => ['id' => $row->id, 'shipment_parcel_id' => $row->shipment_parcel_id, 'parcel_number' => $row->parcel?->parcel_number, 'sscc_code' => $row->parcel?->sscc_code, 'sales_order_id' => $row->sales_order_id, 'order_number' => $row->salesOrder?->order_number, 'layer_number' => $row->layer_number, 'position' => $row->position, 'weight_kg' => $row->weight_kg, 'volume_m3' => $row->volume_m3, 'is_stackable' => $row->is_stackable])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $build`
- **Service / Action Calls**: `$this->service->dissolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/carts`

- **Route Name**: `api.v1.wms.picking.carts.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingCartController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingCartResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `barcode`: `$this->barcode`
  - `slot_count`: `$this->slot_count`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `slots`: `$this->whenLoaded('slots', fn(): array => $this->slots->map(static fn(PickingCartSlot $slot): array => ['id' => $slot->id, 'slot_number' => $slot->slot_number, 'slot_code' => $slot->slot_code, 'barcode' => $slot->barcode, 'current_wave_order_id' => $slot->current_wave_order_id])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingCart::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'slots']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/carts`

- **Route Name**: `api.v1.wms.picking.carts.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingCartController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingCartRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_carts', 'code')], 'barcode' => ['nullable', 'string', 'max:80', $this->uniqueIn('picking_carts', 'barcode')], 'slot_count' => ['required', 'integer', 'min:1', 'max:60'], 'status' => ['string', Rule::enum(CartStatus::class)], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingCartResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `barcode`: `$this->barcode`
  - `slot_count`: `$this->slot_count`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `slots`: `$this->whenLoaded('slots', fn(): array => $this->slots->map(static fn(PickingCartSlot $slot): array => ['id' => $slot->id, 'slot_number' => $slot->slot_number, 'slot_code' => $slot->slot_code, 'barcode' => $slot->barcode, 'current_wave_order_id' => $slot->current_wave_order_id])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PickingCart::class`
- **Eager Loading (`with`/`load`)**: `'warehouse:id,code,name'`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/carts/{id}`

- **Route Name**: `api.v1.wms.picking.carts.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingCartController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingCartResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `barcode`: `$this->barcode`
  - `slot_count`: `$this->slot_count`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `slots`: `$this->whenLoaded('slots', fn(): array => $this->slots->map(static fn(PickingCartSlot $slot): array => ['id' => $slot->id, 'slot_number' => $slot->slot_number, 'slot_code' => $slot->slot_code, 'barcode' => $slot->barcode, 'current_wave_order_id' => $slot->current_wave_order_id])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $cart`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'slots']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/picking/carts/{id}`

- **Route Name**: `api.v1.wms.picking.carts.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingCartController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingCartRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_carts', 'code')], 'barcode' => ['nullable', 'string', 'max:80', $this->uniqueIn('picking_carts', 'barcode')], 'slot_count' => ['required', 'integer', 'min:1', 'max:60'], 'status' => ['string', Rule::enum(CartStatus::class)], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingCartResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `code`: `$this->code`
  - `barcode`: `$this->barcode`
  - `slot_count`: `$this->slot_count`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `slots`: `$this->whenLoaded('slots', fn(): array => $this->slots->map(static fn(PickingCartSlot $slot): array => ['id' => $slot->id, 'slot_number' => $slot->slot_number, 'slot_code' => $slot->slot_code, 'barcode' => $slot->barcode, 'current_wave_order_id' => $slot->current_wave_order_id])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $cart`
- **Eager Loading (`with`/`load`)**: `'warehouse:id,code,name'`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/picking/carts/{id}`

- **Route Name**: `api.v1.wms.picking.carts.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingCartController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $cart`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/lookups`

- **Route Name**: `api.v1.wms.picking.lookups`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingLookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['carriers' => ShippingCarrier::query()->where('tenant_id', $tenantId)->where('is_active', true)->orderBy('name')->get(['id', 'code', 'name'])->map(static fn(ShippingCarrier $carrier): array => ['id' => (string) $carrier->id, 'code' => (string) $carrier->code, 'name' => (string) $carrier->name])->all(), 'categories' => StockItemCategory::query()->where('tenant_id', $tenantId)->orderBy('name')->get(['id', 'code', 'name'])->map(static fn(StockItemCategory $category): array => ['id' => (string) $category->id, 'code' => (string) $category->code, 'name' => (string) $category->name])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingWave::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/task-lines/{id}/confirm`

- **Route Name**: `api.v1.wms.picking.task-lines.confirm`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingConfirmRequest`
  - **Regole**:
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingTaskLineResource`
  - `id`: `$this->id`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_wave_id`: `$this->picking_wave_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sales_order_item_id`: `$this->sales_order_item_id`
  - `product_id`: `$this->product_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `source_location_id`: `$this->source_location_id`
  - `target_cart_slot_id`: `$this->target_cart_slot_id`
  - `route_sequence`: `$this->route_sequence`
  - `step_distance_meters`: `$this->step_distance_meters`
  - `quantity_requested`: `$this->quantity_requested`
  - `quantity_picked`: `$this->quantity_picked`
  - `quantity_short`: `$this->quantity_short`
  - `short_reason`: `$this->short_reason`
  - `status`: `$this->status`
  - `picked_by_user_id`: `$this->picked_by_user_id`
  - `picked_at`: `$this->picked_at?->toIso8601String()`
  - `adjustment_reference`: `$this->adjustment_reference`
  - `location`: `$this->location`
  - `bin`: `$this->whenLoaded('sourceLocation', fn(): ?array => $this->sourceLocation !== null ? ['id' => $this->sourceLocation->id, 'code' => $this->sourceLocation->code, 'barcode' => $this->sourceLocation->barcode] : null)`
  - `item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name, 'barcode' => $this->stockItem->barcode_ean13 ?? $this->stockItem->barcode_custom] : null)`
  - `target_slot`: `$this->whenLoaded('targetSlot', fn(): ?array => $this->targetSlot !== null ? ['id' => $this->targetSlot->id, 'slot_code' => $this->targetSlot->slot_code, 'barcode' => $this->targetSlot->barcode] : null)`
  - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn(PickingTaskLineAllocation $allocation): array => ['id' => $allocation->id, 'sales_order_id' => $allocation->sales_order_id, 'sales_order_line_id' => $allocation->sales_order_line_id, 'picking_wave_order_id' => $allocation->picking_wave_order_id, 'target_cart_slot_id' => $allocation->target_cart_slot_id, 'quantity' => $allocation->quantity, 'quantity_picked' => $allocation->quantity_picked])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $line`
- **Service / Action Calls**: `$this->execution->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/task-lines/{id}/scan`

- **Route Name**: `api.v1.wms.picking.task-lines.scan`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingScanRequest`
  - **Regole**:
    - `step`: `['required', 'string', Rule::in(['location', 'item', 'slot'])]`
    - `barcode`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->execution->scan($line, (string) $data['step'], (string) $data['barcode'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $line`
- **Service / Action Calls**: `$this->execution->scan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/task-lines/{id}/short`

- **Route Name**: `api.v1.wms.picking.task-lines.short`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@short`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingShortRequest`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `reason`: `[$this->routeIs('*.preview') ? 'nullable' : 'required', 'string', Rule::enum(ShortReason::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingTaskLineResource`
  - `id`: `$this->id`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_wave_id`: `$this->picking_wave_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sales_order_item_id`: `$this->sales_order_item_id`
  - `product_id`: `$this->product_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `source_location_id`: `$this->source_location_id`
  - `target_cart_slot_id`: `$this->target_cart_slot_id`
  - `route_sequence`: `$this->route_sequence`
  - `step_distance_meters`: `$this->step_distance_meters`
  - `quantity_requested`: `$this->quantity_requested`
  - `quantity_picked`: `$this->quantity_picked`
  - `quantity_short`: `$this->quantity_short`
  - `short_reason`: `$this->short_reason`
  - `status`: `$this->status`
  - `picked_by_user_id`: `$this->picked_by_user_id`
  - `picked_at`: `$this->picked_at?->toIso8601String()`
  - `adjustment_reference`: `$this->adjustment_reference`
  - `location`: `$this->location`
  - `bin`: `$this->whenLoaded('sourceLocation', fn(): ?array => $this->sourceLocation !== null ? ['id' => $this->sourceLocation->id, 'code' => $this->sourceLocation->code, 'barcode' => $this->sourceLocation->barcode] : null)`
  - `item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name, 'barcode' => $this->stockItem->barcode_ean13 ?? $this->stockItem->barcode_custom] : null)`
  - `target_slot`: `$this->whenLoaded('targetSlot', fn(): ?array => $this->targetSlot !== null ? ['id' => $this->targetSlot->id, 'slot_code' => $this->targetSlot->slot_code, 'barcode' => $this->targetSlot->barcode] : null)`
  - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn(PickingTaskLineAllocation $allocation): array => ['id' => $allocation->id, 'sales_order_id' => $allocation->sales_order_id, 'sales_order_line_id' => $allocation->sales_order_line_id, 'picking_wave_order_id' => $allocation->picking_wave_order_id, 'target_cart_slot_id' => $allocation->target_cart_slot_id, 'quantity' => $allocation->quantity, 'quantity_picked' => $allocation->quantity_picked])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $line`
- **Service / Action Calls**: `$this->execution->short()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/task-lines/{id}/short/preview`

- **Route Name**: `api.v1.wms.picking.task-lines.short.preview`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@shortPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingShortRequest`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'min:0', 'max:999999999']`
    - `reason`: `[$this->routeIs('*.preview') ? 'nullable' : 'required', 'string', Rule::enum(ShortReason::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->execution->previewShort($line, (string) $request->validated('quantity'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $line`
- **Service / Action Calls**: `$this->execution->previewShort()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/task-lines/{id}/skip`

- **Route Name**: `api.v1.wms.picking.task-lines.skip`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@skip`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingConfirmRequest`
  - **Regole**:
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingTaskLineResource`
  - `id`: `$this->id`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_wave_id`: `$this->picking_wave_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `sales_order_item_id`: `$this->sales_order_item_id`
  - `product_id`: `$this->product_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `serial_number`: `$this->serial_number`
  - `source_location_id`: `$this->source_location_id`
  - `target_cart_slot_id`: `$this->target_cart_slot_id`
  - `route_sequence`: `$this->route_sequence`
  - `step_distance_meters`: `$this->step_distance_meters`
  - `quantity_requested`: `$this->quantity_requested`
  - `quantity_picked`: `$this->quantity_picked`
  - `quantity_short`: `$this->quantity_short`
  - `short_reason`: `$this->short_reason`
  - `status`: `$this->status`
  - `picked_by_user_id`: `$this->picked_by_user_id`
  - `picked_at`: `$this->picked_at?->toIso8601String()`
  - `adjustment_reference`: `$this->adjustment_reference`
  - `location`: `$this->location`
  - `bin`: `$this->whenLoaded('sourceLocation', fn(): ?array => $this->sourceLocation !== null ? ['id' => $this->sourceLocation->id, 'code' => $this->sourceLocation->code, 'barcode' => $this->sourceLocation->barcode] : null)`
  - `item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name, 'barcode' => $this->stockItem->barcode_ean13 ?? $this->stockItem->barcode_custom] : null)`
  - `target_slot`: `$this->whenLoaded('targetSlot', fn(): ?array => $this->targetSlot !== null ? ['id' => $this->targetSlot->id, 'slot_code' => $this->targetSlot->slot_code, 'barcode' => $this->targetSlot->barcode] : null)`
  - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn(PickingTaskLineAllocation $allocation): array => ['id' => $allocation->id, 'sales_order_id' => $allocation->sales_order_id, 'sales_order_line_id' => $allocation->sales_order_line_id, 'picking_wave_order_id' => $allocation->picking_wave_order_id, 'target_cart_slot_id' => $allocation->target_cart_slot_id, 'quantity' => $allocation->quantity, 'quantity_picked' => $allocation->quantity_picked])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $line`
- **Service / Action Calls**: `$this->execution->skip()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/tasks`

- **Route Name**: `api.v1.wms.picking.tasks.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingTaskResource`
  - `id`: `$this->id`
  - `picking_wave_id`: `$this->picking_wave_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `zone_id`: `$this->zone_id`
  - `handoff_sequence`: `$this->handoff_sequence`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `status`: `$this->status`
  - `total_lines`: `$this->total_lines`
  - `estimated_walk_distance_meters`: `$this->estimated_walk_distance_meters`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `wave`: `$this->whenLoaded('wave', fn(): ?array => $this->wave !== null ? ['id' => $this->wave->id, 'wave_number' => $this->wave->wave_number, 'strategy' => $this->wave->strategy, 'status' => $this->wave->status] : null)`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => (new PickingTaskLineResource($line))->withLocation($this->locations[(string) $line->source_location_id] ?? null)->toArray($request))->all())`
  - **Nested Resource `Modules\Wms\Http\Resources\Picking\PickingTaskLineResource`**:
    - `id`: `$this->id`
    - `picking_task_id`: `$this->picking_task_id`
    - `picking_wave_id`: `$this->picking_wave_id`
    - `sales_order_id`: `$this->sales_order_id`
    - `sales_order_item_id`: `$this->sales_order_item_id`
    - `product_id`: `$this->product_id`
    - `stock_item_id`: `$this->stock_item_id`
    - `lot_id`: `$this->lot_id`
    - `serial_number`: `$this->serial_number`
    - `source_location_id`: `$this->source_location_id`
    - `target_cart_slot_id`: `$this->target_cart_slot_id`
    - `route_sequence`: `$this->route_sequence`
    - `step_distance_meters`: `$this->step_distance_meters`
    - `quantity_requested`: `$this->quantity_requested`
    - `quantity_picked`: `$this->quantity_picked`
    - `quantity_short`: `$this->quantity_short`
    - `short_reason`: `$this->short_reason`
    - `status`: `$this->status`
    - `picked_by_user_id`: `$this->picked_by_user_id`
    - `picked_at`: `$this->picked_at?->toIso8601String()`
    - `adjustment_reference`: `$this->adjustment_reference`
    - `location`: `$this->location`
    - `bin`: `$this->whenLoaded('sourceLocation', fn(): ?array => $this->sourceLocation !== null ? ['id' => $this->sourceLocation->id, 'code' => $this->sourceLocation->code, 'barcode' => $this->sourceLocation->barcode] : null)`
    - `item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name, 'barcode' => $this->stockItem->barcode_ean13 ?? $this->stockItem->barcode_custom] : null)`
    - `target_slot`: `$this->whenLoaded('targetSlot', fn(): ?array => $this->targetSlot !== null ? ['id' => $this->targetSlot->id, 'slot_code' => $this->targetSlot->slot_code, 'barcode' => $this->targetSlot->barcode] : null)`
    - `allocations`: `$this->whenLoaded('allocations', fn(): array => $this->allocations->map(static fn(PickingTaskLineAllocation $allocation): array => ['id' => $allocation->id, 'sales_order_id' => $allocation->sales_order_id, 'sales_order_line_id' => $allocation->sales_order_line_id, 'picking_wave_order_id' => $allocation->picking_wave_order_id, 'target_cart_slot_id' => $allocation->target_cart_slot_id, 'quantity' => $allocation->quantity, 'quantity_picked' => $allocation->quantity_picked])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingTask::class`
- **Eager Loading (`with`/`load`)**: `['wave:id,wave_number,strategy,status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/tasks/{id}`

- **Route Name**: `api.v1.wms.picking.tasks.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $task`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/tasks/{id}/confirm-batch`

- **Route Name**: `api.v1.wms.picking.tasks.confirm-batch`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@confirmBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingConfirmBatchRequest`
  - **Regole**:
    - `line_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `line_ids.*`: `['uuid', $this->ownRow('picking_task_lines')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $task`
- **Service / Action Calls**: `$this->execution->confirmBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/tasks/{id}/start`

- **Route Name**: `api.v1.wms.picking.tasks.start`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingTaskController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingConfirmRequest`
  - **Regole**:
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $task`
- **Service / Action Calls**: `$this->execution->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/wave-rules`

- **Route Name**: `api.v1.wms.picking.wave-rules.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingWaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `is_active`: `$this->is_active`
  - `priority`: `$this->priority`
  - `carrier_ids`: `$this->carrier_ids ?? []`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `delivery_priority`: `$this->delivery_priority`
  - `shipping_zone`: `$this->shipping_zone`
  - `country_codes`: `$this->country_codes ?? []`
  - `postal_code_prefixes`: `$this->postal_code_prefixes ?? []`
  - `single_line_only`: `$this->single_line_only`
  - `max_orders_per_wave`: `$this->max_orders_per_wave`
  - `max_lines_per_wave`: `$this->max_lines_per_wave`
  - `max_total_weight_kg`: `$this->max_total_weight_kg`
  - `default_picking_strategy`: `$this->default_picking_strategy`
  - `auto_release`: `$this->auto_release`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingWaveRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/wave-rules`

- **Route Name**: `api.v1.wms.picking.wave-rules.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_wave_rules', 'code')], 'is_active' => ['boolean'], 'priority' => ['integer', 'min:0', 'max:1000'], 'carrier_ids' => ['nullable', 'array', 'max:50'], 'carrier_ids.*' => ['uuid', $this->ownRow('shipping_carriers')], 'cutoff_time' => ['nullable', 'date_format:H:i'], 'delivery_priority' => ['string', Rule::enum(DeliveryPriority::class)], 'shipping_zone' => ['nullable', 'string', 'max:60'], 'country_codes' => ['nullable', 'array', 'max:60'], 'country_codes.*' => ['string', 'size:2', 'alpha'], 'postal_code_prefixes' => ['nullable', 'array', 'max:100'], 'postal_code_prefixes.*' => ['string', 'max:10'], 'single_line_only' => ['boolean'], 'max_orders_per_wave' => ['nullable', 'integer', 'min:1', 'max:5000'], 'max_lines_per_wave' => ['nullable', 'integer', 'min:1', 'max:50000'], 'max_total_weight_kg' => ['nullable', 'numeric', 'min:0.001', 'max:999999999'], 'default_picking_strategy' => ['string', Rule::enum(PickingStrategy::class)], 'auto_release' => ['boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingWaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `is_active`: `$this->is_active`
  - `priority`: `$this->priority`
  - `carrier_ids`: `$this->carrier_ids ?? []`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `delivery_priority`: `$this->delivery_priority`
  - `shipping_zone`: `$this->shipping_zone`
  - `country_codes`: `$this->country_codes ?? []`
  - `postal_code_prefixes`: `$this->postal_code_prefixes ?? []`
  - `single_line_only`: `$this->single_line_only`
  - `max_orders_per_wave`: `$this->max_orders_per_wave`
  - `max_lines_per_wave`: `$this->max_lines_per_wave`
  - `max_total_weight_kg`: `$this->max_total_weight_kg`
  - `default_picking_strategy`: `$this->default_picking_strategy`
  - `auto_release`: `$this->auto_release`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PickingWaveRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/wave-rules/{id}`

- **Route Name**: `api.v1.wms.picking.wave-rules.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingWaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `is_active`: `$this->is_active`
  - `priority`: `$this->priority`
  - `carrier_ids`: `$this->carrier_ids ?? []`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `delivery_priority`: `$this->delivery_priority`
  - `shipping_zone`: `$this->shipping_zone`
  - `country_codes`: `$this->country_codes ?? []`
  - `postal_code_prefixes`: `$this->postal_code_prefixes ?? []`
  - `single_line_only`: `$this->single_line_only`
  - `max_orders_per_wave`: `$this->max_orders_per_wave`
  - `max_lines_per_wave`: `$this->max_lines_per_wave`
  - `max_total_weight_kg`: `$this->max_total_weight_kg`
  - `default_picking_strategy`: `$this->default_picking_strategy`
  - `auto_release`: `$this->auto_release`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/picking/wave-rules/{id}`

- **Route Name**: `api.v1.wms.picking.wave-rules.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('picking_wave_rules', 'code')], 'is_active' => ['boolean'], 'priority' => ['integer', 'min:0', 'max:1000'], 'carrier_ids' => ['nullable', 'array', 'max:50'], 'carrier_ids.*' => ['uuid', $this->ownRow('shipping_carriers')], 'cutoff_time' => ['nullable', 'date_format:H:i'], 'delivery_priority' => ['string', Rule::enum(DeliveryPriority::class)], 'shipping_zone' => ['nullable', 'string', 'max:60'], 'country_codes' => ['nullable', 'array', 'max:60'], 'country_codes.*' => ['string', 'size:2', 'alpha'], 'postal_code_prefixes' => ['nullable', 'array', 'max:100'], 'postal_code_prefixes.*' => ['string', 'max:10'], 'single_line_only' => ['boolean'], 'max_orders_per_wave' => ['nullable', 'integer', 'min:1', 'max:5000'], 'max_lines_per_wave' => ['nullable', 'integer', 'min:1', 'max:50000'], 'max_total_weight_kg' => ['nullable', 'numeric', 'min:0.001', 'max:999999999'], 'default_picking_strategy' => ['string', Rule::enum(PickingStrategy::class)], 'auto_release' => ['boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingWaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `code`: `$this->code`
  - `is_active`: `$this->is_active`
  - `priority`: `$this->priority`
  - `carrier_ids`: `$this->carrier_ids ?? []`
  - `cutoff_time`: `$this->cutoff_time !== null ? substr((string) $this->cutoff_time, 0, 5) : null`
  - `delivery_priority`: `$this->delivery_priority`
  - `shipping_zone`: `$this->shipping_zone`
  - `country_codes`: `$this->country_codes ?? []`
  - `postal_code_prefixes`: `$this->postal_code_prefixes ?? []`
  - `single_line_only`: `$this->single_line_only`
  - `max_orders_per_wave`: `$this->max_orders_per_wave`
  - `max_lines_per_wave`: `$this->max_lines_per_wave`
  - `max_total_weight_kg`: `$this->max_total_weight_kg`
  - `default_picking_strategy`: `$this->default_picking_strategy`
  - `auto_release`: `$this->auto_release`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/picking/wave-rules/{id}`

- **Route Name**: `api.v1.wms.picking.wave-rules.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/wave-rules/{id}/preview`

- **Route Name**: `api.v1.wms.picking.wave-rules.preview`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveRuleController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveGenerateRequest`
  - `prepareForValidation()`: `if ($this->route('id') !== null && !$this->has('rule_id')) {
    $this->merge(['rule_id' => (string) $this->route('id')]);
}`
  - **Regole**:
    - `rule_id`: `['nullable', 'uuid', $this->ownRow('picking_wave_rules')]`
    - `warehouse_id`: `['required_without:rule_id', 'nullable', 'uuid', $this->ownRow('warehouses')]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `customer_id`: `['nullable', 'uuid', $this->ownRow('contacts')]`
    - `carrier_ids`: `['nullable', 'array', 'max:50']`
    - `carrier_ids.*`: `['uuid', $this->ownRow('shipping_carriers')]`
    - `delivery_date_from`: `['nullable', 'date']`
    - `delivery_date_to`: `['nullable', 'date', 'after_or_equal:delivery_date_from']`
    - `cutoff_time`: `['nullable', 'date_format:H:i']`
    - `product_category_id`: `['nullable', 'uuid', $this->ownRow('stock_item_categories')]`
    - `single_line_only`: `['nullable', 'boolean']`
    - `shipping_zone`: `['nullable', 'string', 'max:60']`
    - `country_codes`: `['nullable', 'array', 'max:60']`
    - `country_codes.*`: `['string', 'size:2', 'alpha']`
    - `postal_code_prefixes`: `['nullable', 'array', 'max:100']`
    - `postal_code_prefixes.*`: `['string', 'max:10']`
    - `delivery_priority`: `['nullable', 'string', Rule::enum(DeliveryPriority::class)]`
    - `max_orders`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `max_lines`: `['nullable', 'integer', 'min:1', 'max:50000']`
    - `max_weight_kg`: `['nullable', 'numeric', 'min:0.001', 'max:999999999']`
    - `sales_order_ids`: `['nullable', 'array', 'max:5000']`
    - `sales_order_ids.*`: `['uuid', $this->ownRow('sales_orders')]`
    - `cart_id`: `['nullable', 'uuid', $this->ownRow('picking_carts')]`
    - `staging_bin_id`: `['nullable', 'uuid', $this->ownRow('warehouse_bins')]`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `planned_start_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `auto_release`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->planning->preview($this->tenantId(), $request->validated())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingWave::class`
- **Service / Action Calls**: `$this->planning->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/waves`

- **Route Name**: `api.v1.wms.picking.waves.index`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Picking\PickingWaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_number`: `$this->wave_number`
  - `rule_id`: `$this->rule_id`
  - `strategy`: `$this->strategy`
  - `status`: `$this->status`
  - `carrier_id`: `$this->carrier_id`
  - `cart_id`: `$this->cart_id`
  - `staging_bin_id`: `$this->staging_bin_id`
  - `cutoff_at`: `$this->cutoff_at?->toIso8601String()`
  - `planned_start_at`: `$this->planned_start_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `total_orders`: `$this->total_orders`
  - `total_lines`: `$this->total_lines`
  - `total_units`: `$this->total_units`
  - `total_weight_kg`: `$this->total_weight_kg`
  - `units_picked`: `$this->when(isset($this->resource->units_picked), fn(): string => number_format((float) $this->resource->units_picked, 4, '.', ''))`
  - `estimated_walk_distance_meters`: `$this->estimated_walk_distance_meters`
  - `baseline_walk_distance_meters`: `$this->baseline_walk_distance_meters`
  - `distance_saved_percent`: `$this->distance_saved_percent`
  - `assigned_user_id`: `$this->assigned_user_id`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `cart`: `$this->whenLoaded('cart', fn(): ?array => $this->cart !== null ? ['id' => $this->cart->id, 'code' => $this->cart->code, 'barcode' => $this->cart->barcode] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingWave::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'cart:id,code,barcode']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves`

- **Route Name**: `api.v1.wms.picking.waves.store`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveGenerateRequest`
  - `prepareForValidation()`: `if ($this->route('id') !== null && !$this->has('rule_id')) {
    $this->merge(['rule_id' => (string) $this->route('id')]);
}`
  - **Regole**:
    - `rule_id`: `['nullable', 'uuid', $this->ownRow('picking_wave_rules')]`
    - `warehouse_id`: `['required_without:rule_id', 'nullable', 'uuid', $this->ownRow('warehouses')]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `customer_id`: `['nullable', 'uuid', $this->ownRow('contacts')]`
    - `carrier_ids`: `['nullable', 'array', 'max:50']`
    - `carrier_ids.*`: `['uuid', $this->ownRow('shipping_carriers')]`
    - `delivery_date_from`: `['nullable', 'date']`
    - `delivery_date_to`: `['nullable', 'date', 'after_or_equal:delivery_date_from']`
    - `cutoff_time`: `['nullable', 'date_format:H:i']`
    - `product_category_id`: `['nullable', 'uuid', $this->ownRow('stock_item_categories')]`
    - `single_line_only`: `['nullable', 'boolean']`
    - `shipping_zone`: `['nullable', 'string', 'max:60']`
    - `country_codes`: `['nullable', 'array', 'max:60']`
    - `country_codes.*`: `['string', 'size:2', 'alpha']`
    - `postal_code_prefixes`: `['nullable', 'array', 'max:100']`
    - `postal_code_prefixes.*`: `['string', 'max:10']`
    - `delivery_priority`: `['nullable', 'string', Rule::enum(DeliveryPriority::class)]`
    - `max_orders`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `max_lines`: `['nullable', 'integer', 'min:1', 'max:50000']`
    - `max_weight_kg`: `['nullable', 'numeric', 'min:0.001', 'max:999999999']`
    - `sales_order_ids`: `['nullable', 'array', 'max:5000']`
    - `sales_order_ids.*`: `['uuid', $this->ownRow('sales_orders')]`
    - `cart_id`: `['nullable', 'uuid', $this->ownRow('picking_carts')]`
    - `staging_bin_id`: `['nullable', 'uuid', $this->ownRow('warehouse_bins')]`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `planned_start_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `auto_release`: `['nullable', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PickingWave::class`
- **Service / Action Calls**: `$this->planning->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves/preview`

- **Route Name**: `api.v1.wms.picking.waves.preview`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveGenerateRequest`
  - `prepareForValidation()`: `if ($this->route('id') !== null && !$this->has('rule_id')) {
    $this->merge(['rule_id' => (string) $this->route('id')]);
}`
  - **Regole**:
    - `rule_id`: `['nullable', 'uuid', $this->ownRow('picking_wave_rules')]`
    - `warehouse_id`: `['required_without:rule_id', 'nullable', 'uuid', $this->ownRow('warehouses')]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `customer_id`: `['nullable', 'uuid', $this->ownRow('contacts')]`
    - `carrier_ids`: `['nullable', 'array', 'max:50']`
    - `carrier_ids.*`: `['uuid', $this->ownRow('shipping_carriers')]`
    - `delivery_date_from`: `['nullable', 'date']`
    - `delivery_date_to`: `['nullable', 'date', 'after_or_equal:delivery_date_from']`
    - `cutoff_time`: `['nullable', 'date_format:H:i']`
    - `product_category_id`: `['nullable', 'uuid', $this->ownRow('stock_item_categories')]`
    - `single_line_only`: `['nullable', 'boolean']`
    - `shipping_zone`: `['nullable', 'string', 'max:60']`
    - `country_codes`: `['nullable', 'array', 'max:60']`
    - `country_codes.*`: `['string', 'size:2', 'alpha']`
    - `postal_code_prefixes`: `['nullable', 'array', 'max:100']`
    - `postal_code_prefixes.*`: `['string', 'max:10']`
    - `delivery_priority`: `['nullable', 'string', Rule::enum(DeliveryPriority::class)]`
    - `max_orders`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `max_lines`: `['nullable', 'integer', 'min:1', 'max:50000']`
    - `max_weight_kg`: `['nullable', 'numeric', 'min:0.001', 'max:999999999']`
    - `sales_order_ids`: `['nullable', 'array', 'max:5000']`
    - `sales_order_ids.*`: `['uuid', $this->ownRow('sales_orders')]`
    - `cart_id`: `['nullable', 'uuid', $this->ownRow('picking_carts')]`
    - `staging_bin_id`: `['nullable', 'uuid', $this->ownRow('warehouse_bins')]`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `planned_start_at`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `auto_release`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->planning->preview($this->tenantId(), $request->validated())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PickingWave::class`
- **Service / Action Calls**: `$this->planning->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/waves/{id}`

- **Route Name**: `api.v1.wms.picking.waves.show`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $wave`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/picking/waves/{id}`

- **Route Name**: `api.v1.wms.picking.waves.update`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveUpdateRequest`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:5000']`
    - `planned_start_at`: `['sometimes', 'nullable', 'date']`
    - `assigned_user_id`: `['sometimes', 'nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wave`
- **Service / Action Calls**: `$this->waves->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/picking/waves/{id}`

- **Route Name**: `api.v1.wms.picking.waves.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $wave`
- **Service / Action Calls**: `$this->waves->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves/{id}/assign`

- **Route Name**: `api.v1.wms.picking.waves.assign`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingWaveAssignRequest`
  - **Regole**:
    - `user_id`: `['required_without:cart_id', 'nullable', 'uuid']`
    - `cart_id`: `['required_without:user_id', 'nullable', 'uuid', $this->ownRow('picking_carts')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wave`
- **Service / Action Calls**: `$this->waves->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves/{id}/cancel`

- **Route Name**: `api.v1.wms.picking.waves.cancel`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wave`
- **Service / Action Calls**: `$this->waves->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/picking/waves/{id}/pick-list`

- **Route Name**: `api.v1.wms.picking.waves.pick-list`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@pickList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `format` (default: `'json'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingFilterRequest`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid']`
    - `is_active`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `status`: `['nullable', 'string', 'max:30']`
    - `wave_status`: `['nullable', 'string', Rule::enum(WaveStatus::class)]`
    - `strategy`: `['nullable', 'string', Rule::enum(PickingStrategy::class)]`
    - `wave_id`: `['nullable', 'uuid']`
    - `assigned_user_id`: `['nullable', 'uuid']`
    - `mine`: `['nullable', 'boolean']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $wave`
- **Service / Action Calls**: `$this->waves->pickList()`, `$this->documents->pickListHtml()`, `$this->documents->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'html'`
  - Branch: `match ($format) => 'pdf'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves/{id}/recalculate-route`

- **Route Name**: `api.v1.wms.picking.waves.recalculate-route`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@recalculateRoute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wave`
- **Service / Action Calls**: `$this->waves->recalculateRoute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/picking/waves/{id}/release`

- **Route Name**: `api.v1.wms.picking.waves.release`
- **Action**: `Modules\Wms\Http\Controllers\Picking\PickingWaveController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Picking\PickingActionRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $wave`
- **Service / Action Calls**: `$this->waves->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/scanner-profiles`

- **Route Name**: `api.v1.wms.scanning.profiles.index`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `description`: `$this->description`
  - `config`: `$this->config ?? (object) []`
  - `symbologies`: `$this->symbologies ?? []`
  - `feedback_rules`: `$this->feedback_rules ?? (object) []`
  - `wedge`: `$this->wedge ?? (object) []`
  - `conflict_policy`: `$this->conflict_policy`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `devices_count`: `$this->whenCounted('devices')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScannerProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/scanner-profiles`

- **Route Name**: `api.v1.wms.scanning.profiles.store`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScannerProfileRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_scanner_profiles', 'code')], 'name' => ['required', 'string', 'max:120'], 'vendor_driver' => ['required', Rule::in(ScannerDriver::values())], 'description' => ['nullable', 'string', 'max:1000'], 'config' => ['nullable', 'array'], 'config.action' => ['nullable', 'string', 'max:200'], 'config.category' => ['nullable', 'string', 'max:200'], 'config.data_extra' => ['nullable', 'string', 'max:200'], 'config.intent_delivery' => ['nullable', 'integer', 'between:0,2'], 'config.scanner_selection' => ['nullable', 'string', 'max:40'], 'config.antenna_power_dbm' => ['nullable', 'integer', 'between:0,33'], 'config.session' => ['nullable', Rule::in(['S0', 'S1', 'S2', 'S3'])], 'config.rssi_threshold_dbm' => ['nullable', 'integer', 'between:-100,0'], 'config.dedup_window_ms' => ['nullable', 'integer', 'between:0,60000'], 'config.torch' => ['nullable', 'boolean'], 'config.scan_interval_ms' => ['nullable', 'integer', 'between:50,5000'], 'symbologies' => ['nullable', 'array', 'max:30'], 'symbologies.*' => ['string', Rule::in([...array_keys(ScannerProvisioningBuilder::DATAWEDGE_DECODERS), 'code39', 'code93'])], 'feedback_rules' => ['nullable', 'array'], 'feedback_rules.*.beep' => ['nullable', 'string', 'max:40'], 'feedback_rules.*.vibrate_ms' => ['nullable', 'array', 'max:10'], 'feedback_rules.*.vibrate_ms.*' => ['integer', 'min:10', 'max:2000'], 'feedback_rules.*.led' => ['nullable', Rule::in(['green', 'amber', 'red', 'off'])], 'feedback_rules.*.duration_ms' => ['nullable', 'integer', 'between:0,5000'], 'wedge' => ['nullable', 'array'], 'wedge.prefix' => ['nullable', 'string', 'max:10'], 'wedge.suffix' => ['nullable', 'string', 'max:10'], 'wedge.inter_char_ms' => ['nullable', 'integer', 'between:5,500'], 'wedge.min_length' => ['nullable', 'integer', 'between:1,50'], 'conflict_policy' => ['nullable', 'string', Rule::in(ConflictPolicy::values())], 'is_default' => ['boolean'], 'is_active' => ['boolean']]);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `description`: `$this->description`
  - `config`: `$this->config ?? (object) []`
  - `symbologies`: `$this->symbologies ?? []`
  - `feedback_rules`: `$this->feedback_rules ?? (object) []`
  - `wedge`: `$this->wedge ?? (object) []`
  - `conflict_policy`: `$this->conflict_policy`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `devices_count`: `$this->whenCounted('devices')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsScannerProfile::class`
- **Service / Action Calls**: `$this->profiles->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/scanner-profiles/{id}`

- **Route Name**: `api.v1.wms.scanning.profiles.show`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `description`: `$this->description`
  - `config`: `$this->config ?? (object) []`
  - `symbologies`: `$this->symbologies ?? []`
  - `feedback_rules`: `$this->feedback_rules ?? (object) []`
  - `wedge`: `$this->wedge ?? (object) []`
  - `conflict_policy`: `$this->conflict_policy`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `devices_count`: `$this->whenCounted('devices')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $profile`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/scanner-profiles/{id}`

- **Route Name**: `api.v1.wms.scanning.profiles.update`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScannerProfileRequest`
  - **Regole**:
    - `__raw__`: `return $this->forMethod(['code' => ['required', 'string', 'max:40', 'regex:/^[A-Za-z0-9._-]+$/', $this->uniqueIn('wms_scanner_profiles', 'code')], 'name' => ['required', 'string', 'max:120'], 'vendor_driver' => ['required', Rule::in(ScannerDriver::values())], 'description' => ['nullable', 'string', 'max:1000'], 'config' => ['nullable', 'array'], 'config.action' => ['nullable', 'string', 'max:200'], 'config.category' => ['nullable', 'string', 'max:200'], 'config.data_extra' => ['nullable', 'string', 'max:200'], 'config.intent_delivery' => ['nullable', 'integer', 'between:0,2'], 'config.scanner_selection' => ['nullable', 'string', 'max:40'], 'config.antenna_power_dbm' => ['nullable', 'integer', 'between:0,33'], 'config.session' => ['nullable', Rule::in(['S0', 'S1', 'S2', 'S3'])], 'config.rssi_threshold_dbm' => ['nullable', 'integer', 'between:-100,0'], 'config.dedup_window_ms' => ['nullable', 'integer', 'between:0,60000'], 'config.torch' => ['nullable', 'boolean'], 'config.scan_interval_ms' => ['nullable', 'integer', 'between:50,5000'], 'symbologies' => ['nullable', 'array', 'max:30'], 'symbologies.*' => ['string', Rule::in([...array_keys(ScannerProvisioningBuilder::DATAWEDGE_DECODERS), 'code39', 'code93'])], 'feedback_rules' => ['nullable', 'array'], 'feedback_rules.*.beep' => ['nullable', 'string', 'max:40'], 'feedback_rules.*.vibrate_ms' => ['nullable', 'array', 'max:10'], 'feedback_rules.*.vibrate_ms.*' => ['integer', 'min:10', 'max:2000'], 'feedback_rules.*.led' => ['nullable', Rule::in(['green', 'amber', 'red', 'off'])], 'feedback_rules.*.duration_ms' => ['nullable', 'integer', 'between:0,5000'], 'wedge' => ['nullable', 'array'], 'wedge.prefix' => ['nullable', 'string', 'max:10'], 'wedge.suffix' => ['nullable', 'string', 'max:10'], 'wedge.inter_char_ms' => ['nullable', 'integer', 'between:5,500'], 'wedge.min_length' => ['nullable', 'integer', 'between:1,50'], 'conflict_policy' => ['nullable', 'string', Rule::in(ConflictPolicy::values())], 'is_default' => ['boolean'], 'is_active' => ['boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScannerProfileResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor_driver`: `$this->vendor_driver`
  - `description`: `$this->description`
  - `config`: `$this->config ?? (object) []`
  - `symbologies`: `$this->symbologies ?? []`
  - `feedback_rules`: `$this->feedback_rules ?? (object) []`
  - `wedge`: `$this->wedge ?? (object) []`
  - `conflict_policy`: `$this->conflict_policy`
  - `is_default`: `$this->is_default`
  - `is_active`: `$this->is_active`
  - `devices_count`: `$this->whenCounted('devices')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $profile`
- **Service / Action Calls**: `$this->profiles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/scanner-profiles/{id}`

- **Route Name**: `api.v1.wms.scanning.profiles.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScannerProfileController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $profile`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($profile->devices()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/scanning/decode`

- **Route Name**: `api.v1.wms.scanning.decode`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@decode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanDecodeRequest`
  - **Regole**:
    - `scan`: `['required', 'string', 'max:1000']`
    - `device_uid`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid', $this->ownRow('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->workflows->decode($this->tenantId(), $this->userId(), (string) $data['scan'], $data))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflows->decode()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/scanning/events`

- **Route Name**: `api.v1.wms.scanning.events.index`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanEventController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanEventResource`
  - `id`: `$this->id`
  - `device_id`: `$this->device_id`
  - `device_name`: `$this->whenLoaded('device', fn(): ?string => $this->device?->name)`
  - `warehouse_id`: `$this->warehouse_id`
  - `user_id`: `$this->user_id`
  - `workflow`: `$this->workflow`
  - `step`: `$this->step`
  - `operation`: `$this->operation`
  - `raw_scan`: `$this->raw_scan`
  - `symbology`: `$this->symbology`
  - `scan_kind`: `$this->scan_kind`
  - `resolved_type`: `$this->resolved_type`
  - `parsed`: `$this->parsed ?? (object) []`
  - `signal`: `$this->signal`
  - `error_code`: `$this->error_code`
  - `message`: `$this->message`
  - `latency_ms`: `$this->latency_ms`
  - `client_event_uuid`: `$this->client_event_uuid`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScanEvent::class`
- **Eager Loading (`with`/`load`)**: `'device:id,name,device_uid'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/scanning/overview`

- **Route Name**: `api.v1.wms.scanning.overview`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanEventController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($overview->overview($this->tenantId(), $request->validated('warehouse_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScanEvent::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/scanning/reference`

- **Route Name**: `api.v1.wms.scanning.reference`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@reference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['drivers' => $drivers, 'symbologies' => [...array_keys(ScannerProvisioningBuilder::DATAWEDGE_DECODERS), 'code39', 'code93'], 'default_symbologies' => ScannerProvisioningBuilder::DEFAULT_SYMBOLOGIES, 'feedback_defaults' => $builder->defaultFeedback(), 'near_expiry_days' => (int) config('wms_scanning.near_expiry_days', 30), 'heartbeat_stale_minutes' => (int) config('wms_scanning.heartbeat_stale_minutes', 5), 'application_identifiers' => collect(Gs1Catalog::all())->map(static fn(array $definition, string $ai)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/scanning/resolve`

- **Route Name**: `api.v1.wms.scanning.resolve`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanLookupController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanDecodeRequest`
  - **Regole**:
    - `scan`: `['required', 'string', 'max:1000']`
    - `device_uid`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid', $this->ownRow('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->workflows->resolve($this->tenantId(), $this->userId(), (string) $data['scan'], $data))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflows->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/scanning/workflows/{workflow}/commit`

- **Route Name**: `api.v1.wms.scanning.workflows.commit`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanWorkflowController@commit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `workflow`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanCommitRequest`
  - **Regole**:
    - `scan`: `['required_unless:context.leg,ship,receive', 'nullable', 'string', 'max:1000']`
    - `device_uid`: `['required', 'string', 'max:80']`
    - `client_event_uuid`: `['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/']`
    - `sequence_number`: `['nullable', 'integer', 'min:0']`
    - `scanned_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['success' => false, 'message' => (string) ($result['conflict']['message'] ?? ''), 'data' => $result, 'meta' => (object) []], Response::HTTP_UNPROCESSABLE_ENTITY)`
- **Inline Response**: `successResponse($result, '', Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ledger->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result['status'] === 'conflict' && !$result['already_processed'])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/scanning/workflows/{workflow}/verify`

- **Route Name**: `api.v1.wms.scanning.workflows.verify`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanWorkflowController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `workflow`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanVerifyRequest`
  - **Regole**:
    - `__raw__`: `return $this->sharedRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->workflows->verify($this->tenantId(), $this->userId(), ScanWorkflow::from($workflow), $request->flowPayload()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflows->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/shipments`

- **Route Name**: `api.v1.wms.shipments.index`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_service_id`: `$this->carrier_service_id`
  - `dock_door_id`: `$this->dock_door_id`
  - `manifest_id`: `$this->manifest_id`
  - `shipment_number`: `$this->shipment_number`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `destination_country`: `$this->destination_country`
  - `rate_zone`: `$this->rate_zone`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
  - `parcels_count`: `$this->parcels_count`
  - `pallets_count`: `$this->pallets_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
  - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
  - `estimated_cost`: `$this->estimated_cost`
  - `waybill_data`: `$this->waybill_data`
  - `planned_at`: `$this->planned_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
  - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
  - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsShipment::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/shipments`

- **Route Name**: `api.v1.wms.shipments.store`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\ShipmentRequest`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid', $this->ownRow('warehouses')]`
    - `carrier_service_id`: `['required', 'uuid', $this->ownRow('wms_carrier_services')]`
    - `dock_door_id`: `['nullable', 'uuid', $this->ownRow('wms_dock_doors')]`
    - `load_unit_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `load_unit_ids.*`: `['uuid', $this->ownRow('wms_load_units')]`
    - `recipient`: `['required', 'array']`
    - `recipient.name`: `['required', 'string', 'max:150']`
    - `recipient.address`: `['required', 'string', 'max:255']`
    - `recipient.postal_code`: `['required', 'string', 'max:20']`
    - `recipient.city`: `['required', 'string', 'max:100']`
    - `recipient.phone`: `['nullable', 'string', 'max:40']`
    - `destination_country`: `['required', 'string', 'size:2']`
    - `rate_zone`: `['nullable', 'string', 'max:40']`
    - `planned_at`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_service_id`: `$this->carrier_service_id`
  - `dock_door_id`: `$this->dock_door_id`
  - `manifest_id`: `$this->manifest_id`
  - `shipment_number`: `$this->shipment_number`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `destination_country`: `$this->destination_country`
  - `rate_zone`: `$this->rate_zone`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
  - `parcels_count`: `$this->parcels_count`
  - `pallets_count`: `$this->pallets_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
  - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
  - `estimated_cost`: `$this->estimated_cost`
  - `waybill_data`: `$this->waybill_data`
  - `planned_at`: `$this->planned_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
  - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
  - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsShipment::class`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/shipments/{id}`

- **Route Name**: `api.v1.wms.shipments.show`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_service_id`: `$this->carrier_service_id`
  - `dock_door_id`: `$this->dock_door_id`
  - `manifest_id`: `$this->manifest_id`
  - `shipment_number`: `$this->shipment_number`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `destination_country`: `$this->destination_country`
  - `rate_zone`: `$this->rate_zone`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
  - `parcels_count`: `$this->parcels_count`
  - `pallets_count`: `$this->pallets_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
  - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
  - `estimated_cost`: `$this->estimated_cost`
  - `waybill_data`: `$this->waybill_data`
  - `planned_at`: `$this->planned_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
  - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
  - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $shipment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/shipments/{id}/cancel`

- **Route Name**: `api.v1.wms.shipments.cancel`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_service_id`: `$this->carrier_service_id`
  - `dock_door_id`: `$this->dock_door_id`
  - `manifest_id`: `$this->manifest_id`
  - `shipment_number`: `$this->shipment_number`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `destination_country`: `$this->destination_country`
  - `rate_zone`: `$this->rate_zone`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
  - `parcels_count`: `$this->parcels_count`
  - `pallets_count`: `$this->pallets_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
  - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
  - `estimated_cost`: `$this->estimated_cost`
  - `waybill_data`: `$this->waybill_data`
  - `planned_at`: `$this->planned_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
  - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
  - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $shipment`
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/shipments/{id}/dispatch`

- **Route Name**: `api.v1.wms.shipments.dispatch`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Enterprise\ShipmentResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `carrier_service_id`: `$this->carrier_service_id`
  - `dock_door_id`: `$this->dock_door_id`
  - `manifest_id`: `$this->manifest_id`
  - `shipment_number`: `$this->shipment_number`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `destination_country`: `$this->destination_country`
  - `rate_zone`: `$this->rate_zone`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_url`: `$template !== null && $this->tracking_number !== null ? str_replace('{tracking_number}', (string) $this->tracking_number, $template) : null`
  - `parcels_count`: `$this->parcels_count`
  - `pallets_count`: `$this->pallets_count`
  - `gross_weight_kg`: `$this->gross_weight_kg`
  - `volumetric_weight_kg`: `$this->volumetric_weight_kg`
  - `chargeable_weight_kg`: `$this->chargeable_weight_kg`
  - `estimated_cost`: `$this->estimated_cost`
  - `waybill_data`: `$this->waybill_data`
  - `planned_at`: `$this->planned_at?->toIso8601String()`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `service`: `$this->whenLoaded('service', fn(): ?array => $this->service !== null ? ['id' => $this->service->id, 'code' => $this->service->code, 'name' => $this->service->name, 'currency' => $this->service->currency, 'carrier' => $this->service->relationLoaded('carrier') && $this->service->carrier !== null ? ['id' => $this->service->carrier->id, 'name' => $this->service->carrier->name] : null] : null)`
  - `dock_door`: `$this->whenLoaded('dockDoor', fn(): ?array => $this->dockDoor !== null ? ['id' => $this->dockDoor->id, 'code' => $this->dockDoor->code] : null)`
  - `packages`: `$this->whenLoaded('packages', fn(): array => $this->packages->map(static fn(WmsShipmentLoadUnit $package): array => ['load_unit_id' => $package->load_unit_id, 'lpn' => $package->loadUnit?->lpn, 'sscc' => $package->loadUnit?->sscc, 'weight_kg' => $package->weight_kg, 'volumetric_weight_kg' => $package->volumetric_weight_kg])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $shipment`
- **Service / Action Calls**: `$this->service->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/shipments/{id}/label`

- **Route Name**: `api.v1.wms.shipments.label`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\ShipmentController@label`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $shipment`
- **Service / Action Calls**: `$this->service->label()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/slotting-recommendations`

- **Route Name**: `api.v1.wms.slotting-recommendations.index`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRecommendationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(WmsSlottingRecommendation::Statuses)]`
  - `abc_class`: `['nullable', Rule::in(WmsSlottingRecommendation::AbcClasses)]`
  - `stock_item_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRecommendationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `slotting_rule_id`: `$this->slotting_rule_id`
  - `abc_class`: `$this->abc_class`
  - `velocity`: `$this->velocity`
  - `period_days`: `$this->period_days`
  - `from_bin_id`: `$this->from_bin_id`
  - `to_bin_id`: `$this->to_bin_id`
  - `target_bin_type`: `$this->target_bin_type`
  - `status`: `$this->status`
  - `task_id`: `$this->task_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `reason`: `$this->reason`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `from_bin`: `$this->whenLoaded('fromBin', fn(): ?array => $this->fromBin !== null ? ['id' => $this->fromBin->id, 'code' => $this->fromBin->code] : null)`
  - `to_bin`: `$this->whenLoaded('toBin', fn(): ?array => $this->toBin !== null ? ['id' => $this->toBin->id, 'code' => $this->toBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsSlottingRecommendation::class`
- **Eager Loading (`with`/`load`)**: `['stockItem:id,sku,name', 'fromBin:id,code', 'toBin:id,code']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/slotting-recommendations/generate`

- **Route Name**: `api.v1.wms.slotting-recommendations.generate`
- **Action**: `Modules\Wms\Http\Controllers\SlottingActionController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['required', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`
  - `period_days`: `['nullable', 'integer', 'min:7', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRecommendationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `slotting_rule_id`: `$this->slotting_rule_id`
  - `abc_class`: `$this->abc_class`
  - `velocity`: `$this->velocity`
  - `period_days`: `$this->period_days`
  - `from_bin_id`: `$this->from_bin_id`
  - `to_bin_id`: `$this->to_bin_id`
  - `target_bin_type`: `$this->target_bin_type`
  - `status`: `$this->status`
  - `task_id`: `$this->task_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `reason`: `$this->reason`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `from_bin`: `$this->whenLoaded('fromBin', fn(): ?array => $this->fromBin !== null ? ['id' => $this->fromBin->id, 'code' => $this->fromBin->code] : null)`
  - `to_bin`: `$this->whenLoaded('toBin', fn(): ?array => $this->toBin !== null ? ['id' => $this->toBin->id, 'code' => $this->toBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsSlottingRecommendation::class`
- **Service / Action Calls**: `$this->slotting->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/slotting-recommendations/{id}`

- **Route Name**: `api.v1.wms.slotting-recommendations.show`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRecommendationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRecommendationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `slotting_rule_id`: `$this->slotting_rule_id`
  - `abc_class`: `$this->abc_class`
  - `velocity`: `$this->velocity`
  - `period_days`: `$this->period_days`
  - `from_bin_id`: `$this->from_bin_id`
  - `to_bin_id`: `$this->to_bin_id`
  - `target_bin_type`: `$this->target_bin_type`
  - `status`: `$this->status`
  - `task_id`: `$this->task_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `reason`: `$this->reason`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `from_bin`: `$this->whenLoaded('fromBin', fn(): ?array => $this->fromBin !== null ? ['id' => $this->fromBin->id, 'code' => $this->fromBin->code] : null)`
  - `to_bin`: `$this->whenLoaded('toBin', fn(): ?array => $this->toBin !== null ? ['id' => $this->toBin->id, 'code' => $this->toBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['stockItem:id,sku,name', 'fromBin:id,code', 'toBin:id,code']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/slotting-recommendations/{id}/accept`

- **Route Name**: `api.v1.wms.slotting-recommendations.accept`
- **Action**: `Modules\Wms\Http\Controllers\SlottingActionController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRecommendationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `slotting_rule_id`: `$this->slotting_rule_id`
  - `abc_class`: `$this->abc_class`
  - `velocity`: `$this->velocity`
  - `period_days`: `$this->period_days`
  - `from_bin_id`: `$this->from_bin_id`
  - `to_bin_id`: `$this->to_bin_id`
  - `target_bin_type`: `$this->target_bin_type`
  - `status`: `$this->status`
  - `task_id`: `$this->task_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `reason`: `$this->reason`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `from_bin`: `$this->whenLoaded('fromBin', fn(): ?array => $this->fromBin !== null ? ['id' => $this->fromBin->id, 'code' => $this->fromBin->code] : null)`
  - `to_bin`: `$this->whenLoaded('toBin', fn(): ?array => $this->toBin !== null ? ['id' => $this->toBin->id, 'code' => $this->toBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->slotting->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/slotting-recommendations/{id}/reject`

- **Route Name**: `api.v1.wms.slotting-recommendations.reject`
- **Action**: `Modules\Wms\Http\Controllers\SlottingActionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRecommendationResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `slotting_rule_id`: `$this->slotting_rule_id`
  - `abc_class`: `$this->abc_class`
  - `velocity`: `$this->velocity`
  - `period_days`: `$this->period_days`
  - `from_bin_id`: `$this->from_bin_id`
  - `to_bin_id`: `$this->to_bin_id`
  - `target_bin_type`: `$this->target_bin_type`
  - `status`: `$this->status`
  - `task_id`: `$this->task_id`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `reason`: `$this->reason`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `from_bin`: `$this->whenLoaded('fromBin', fn(): ?array => $this->fromBin !== null ? ['id' => $this->fromBin->id, 'code' => $this->fromBin->code] : null)`
  - `to_bin`: `$this->whenLoaded('toBin', fn(): ?array => $this->toBin !== null ? ['id' => $this->toBin->id, 'code' => $this->toBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->slotting->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/slotting-rules`

- **Route Name**: `api.v1.wms.slotting-rules.index`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `abc_class`: `['nullable', Rule::in(WmsSlottingRule::AbcClasses)]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `abc_class`: `$this->abc_class`
  - `min_velocity`: `$this->min_velocity`
  - `max_velocity`: `$this->max_velocity`
  - `target_bin_type`: `$this->target_bin_type`
  - `target_zone_id`: `$this->target_zone_id`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsSlottingRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/slotting-rules`

- **Route Name**: `api.v1.wms.slotting-rules.store`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\SlottingRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'abc_class' => ['nullable', Rule::in(WmsSlottingRule::AbcClasses)], 'min_velocity' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'max_velocity' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'target_bin_type' => ['required', Rule::in(WmsSlottingRule::TargetBinTypes)], 'target_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones')], 'priority' => ['sometimes', 'integer', 'min:0', 'max:1000'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `abc_class`: `$this->abc_class`
  - `min_velocity`: `$this->min_velocity`
  - `max_velocity`: `$this->max_velocity`
  - `target_bin_type`: `$this->target_bin_type`
  - `target_zone_id`: `$this->target_zone_id`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsSlottingRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/slotting-rules/{id}`

- **Route Name**: `api.v1.wms.slotting-rules.show`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `abc_class`: `$this->abc_class`
  - `min_velocity`: `$this->min_velocity`
  - `max_velocity`: `$this->max_velocity`
  - `target_bin_type`: `$this->target_bin_type`
  - `target_zone_id`: `$this->target_zone_id`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/slotting-rules/{id}`

- **Route Name**: `api.v1.wms.slotting-rules.update`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\SlottingRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'abc_class' => ['nullable', Rule::in(WmsSlottingRule::AbcClasses)], 'min_velocity' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'max_velocity' => ['nullable', 'numeric', 'min:0', 'max:9999999999'], 'target_bin_type' => ['required', Rule::in(WmsSlottingRule::TargetBinTypes)], 'target_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones')], 'priority' => ['sometimes', 'integer', 'min:0', 'max:1000'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\SlottingRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `abc_class`: `$this->abc_class`
  - `min_velocity`: `$this->min_velocity`
  - `max_velocity`: `$this->max_velocity`
  - `target_bin_type`: `$this->target_bin_type`
  - `target_zone_id`: `$this->target_zone_id`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/slotting-rules/{id}`

- **Route Name**: `api.v1.wms.slotting-rules.destroy`
- **Action**: `Modules\Wms\Http\Controllers\SlottingRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/sync/conflicts`

- **Route Name**: `api.v1.wms.scanning.sync.conflicts`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@conflicts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanSyncLogResource`
  - `id`: `$this->id`
  - `device_id`: `$this->device_id`
  - `device_uid`: `$this->device_uid`
  - `user_id`: `$this->user_id`
  - `client_event_uuid`: `$this->client_event_uuid`
  - `sequence_number`: `$this->sequence_number`
  - `workflow`: `$this->workflow`
  - `operation`: `$this->operation`
  - `payload`: `$this->payload`
  - `result`: `$this->result`
  - `status`: `$this->status`
  - `conflict_code`: `$this->conflict_code`
  - `conflict_message`: `$this->conflict_message`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution`: `$this->resolution`
  - `resolution_note`: `$this->resolution_note`
  - `auto_resolution_policy`: `$this->auto_resolution_policy`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScanSyncLog::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/sync/conflicts/{id}/resolve`

- **Route Name**: `api.v1.wms.scanning.sync.conflicts.resolve`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ConflictResolveRequest`
  - **Regole**:
    - `action`: `['required', Rule::in(['retry', 'accept', 'discard'])]`
    - `note`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanSyncLogResource`
  - `id`: `$this->id`
  - `device_id`: `$this->device_id`
  - `device_uid`: `$this->device_uid`
  - `user_id`: `$this->user_id`
  - `client_event_uuid`: `$this->client_event_uuid`
  - `sequence_number`: `$this->sequence_number`
  - `workflow`: `$this->workflow`
  - `operation`: `$this->operation`
  - `payload`: `$this->payload`
  - `result`: `$this->result`
  - `status`: `$this->status`
  - `conflict_code`: `$this->conflict_code`
  - `conflict_message`: `$this->conflict_message`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution`: `$this->resolution`
  - `resolution_note`: `$this->resolution_note`
  - `auto_resolution_policy`: `$this->auto_resolution_policy`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $log`
- **Service / Action Calls**: `$this->sync->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/sync/logs`

- **Route Name**: `api.v1.wms.scanning.sync.logs`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanEventFilterRequest`
  - **Regole**:
    - `device_id`: `['nullable', 'uuid']`
    - `warehouse_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `workflow`: `['nullable', Rule::in(ScanWorkflow::values())]`
    - `signal`: `['nullable', Rule::in(array_map(static fn(FeedbackSignal $signal): string => $signal->value, FeedbackSignal::cases()))]`
    - `vendor_driver`: `['nullable', Rule::in(ScannerDriver::values())]`
    - `status`: `['nullable', 'string', 'max:20']`
    - `sync_status`: `['nullable', Rule::in(SyncStatus::values())]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanSyncLogResource`
  - `id`: `$this->id`
  - `device_id`: `$this->device_id`
  - `device_uid`: `$this->device_uid`
  - `user_id`: `$this->user_id`
  - `client_event_uuid`: `$this->client_event_uuid`
  - `sequence_number`: `$this->sequence_number`
  - `workflow`: `$this->workflow`
  - `operation`: `$this->operation`
  - `payload`: `$this->payload`
  - `result`: `$this->result`
  - `status`: `$this->status`
  - `conflict_code`: `$this->conflict_code`
  - `conflict_message`: `$this->conflict_message`
  - `scanned_at`: `$this->scanned_at->toIso8601String()`
  - `processed_at`: `$this->processed_at?->toIso8601String()`
  - `resolved_by`: `$this->resolved_by`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolution`: `$this->resolution`
  - `resolution_note`: `$this->resolution_note`
  - `auto_resolution_policy`: `$this->auto_resolution_policy`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScanSyncLog::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/sync/pull`

- **Route Name**: `api.v1.wms.scanning.sync.pull`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@pull`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\SyncPullRequest`
  - **Regole**:
    - `device_uid`: `['nullable', 'string', 'max:80']`
    - `warehouse_id`: `['nullable', 'uuid', $this->ownRow('warehouses')]`
    - `since`: `['nullable', 'date']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:5000']`
    - `offset`: `['nullable', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->snapshot->pull($this->tenantId(), $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->snapshot->pull()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/sync/push`

- **Route Name**: `api.v1.wms.scanning.sync.push`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncController@push`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\SyncPushRequest`
  - **Regole**:
    - `events`: `['required', 'array', 'min:1', 'max:500']`
    - `events.*.client_event_uuid`: `['required', 'string', 'max:64', 'regex:/^[A-Za-z0-9._:-]+$/', 'distinct']`
    - `events.*.device_uid`: `['required', 'string', 'max:80']`
    - `events.*.sequence_number`: `['required', 'integer', 'min:0']`
    - `events.*.scanned_at`: `['required', 'date']`
    - `events.*.workflow`: `['required', Rule::in(ScanWorkflow::guided())]`
    - `events.*.operation`: `['nullable', Rule::in(['commit', 'burst'])]`
    - `events.*.payload`: `['required', 'array']`
    - `events.*.payload.scan`: `['nullable', 'string', 'max:1000']`
    - `events.*.payload.step`: `['nullable', 'string', 'max:30']`
    - `events.*.payload.quantity`: `['nullable', 'numeric', 'min:0']`
    - `events.*.payload.purchase_order_id`: `['nullable', 'uuid']`
    - `events.*.payload.pick_line_id`: `['nullable', 'uuid']`
    - `events.*.payload.session_id`: `['nullable', 'uuid']`
    - `events.*.payload.load_unit_id`: `['nullable', 'uuid']`
    - `events.*.payload.stock_item_id`: `['nullable', 'uuid']`
    - `events.*.payload.lot_id`: `['nullable', 'uuid']`
    - `events.*.payload.bin_code`: `['nullable', 'string', 'max:120']`
    - `events.*.payload.source_bin_code`: `['nullable', 'string', 'max:120']`
    - `events.*.payload.destination_bin_code`: `['nullable', 'string', 'max:120']`
    - `events.*.payload.allow_over_receipt`: `['nullable', 'boolean']`
    - `events.*.payload.allow_override`: `['nullable', 'boolean']`
    - `events.*.payload.create_load_unit`: `['nullable', 'boolean']`
    - `events.*.payload.container_type`: `['nullable', Rule::in(array_map(static fn(ContainerType $type): string => $type->value, ContainerType::cases()))]`
    - `events.*.payload.action`: `['nullable', Rule::in(['open', 'pack', 'seal'])]`
    - `events.*.payload.gross_weight_kg`: `['nullable', 'numeric', 'gt:0']`
    - `events.*.payload.seal_number`: `['nullable', 'string', 'max:60']`
    - `events.*.payload.short_reason`: `['nullable', Rule::in(ShortReason::values())]`
    - `events.*.payload.lot_number`: `['nullable', 'string', 'max:60']`
    - `events.*.payload.expiration_date`: `['nullable', 'date']`
    - `events.*.payload.serial_number`: `['nullable', 'string', 'max:60']`
    - `events.*.payload.delivery_note_ref`: `['nullable', 'string', 'max:80']`
    - `events.*.payload.mode`: `['nullable', Rule::in(['add', 'set'])]`
    - `events.*.payload.blind`: `['nullable', 'boolean']`
    - `events.*.payload.leg`: `['nullable', Rule::in(TransferWorkflow::LEGS)]`
    - `events.*.payload.transfer_order_id`: `['nullable', 'uuid']`
    - `events.*.payload.final`: `['nullable', 'boolean']`
    - `events.*.payload.damaged_qty`: `['nullable', 'numeric', 'min:0']`
    - `events.*.payload.lines`: `['nullable', 'array', 'max:500']`
    - `events.*.payload.lines.*.stock_item_id`: `['required_with:events.*.payload.lines', 'uuid']`
    - `events.*.payload.lines.*.lot_id`: `['nullable', 'uuid']`
    - `events.*.payload.lines.*.quantity`: `['nullable', 'numeric', 'min:0']`
    - `events.*.payload.lines.*.damaged_qty`: `['nullable', 'numeric', 'min:0']`
    - `events.*.payload.scans`: `['nullable', 'array', 'max:2000']`
    - `events.*.payload.scans.*.scan`: `['required_with:events.*.payload.scans', 'string', 'max:1000']`
    - `events.*.payload.scans.*.quantity`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->sync->push($this->tenantId(), (string) $this->userId(), $request->events()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->push()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/sync/settings`

- **Route Name**: `api.v1.wms.scanning.sync.settings.show`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanSyncSettingResource`
  - `conflict_policy`: `$this->conflict_policy`
  - `policies`: `ConflictPolicy::values()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsScanSyncSetting::class`
- **Service / Action Calls**: `$this->policies->setting()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/sync/settings`

- **Route Name**: `api.v1.wms.scanning.sync.settings.update`
- **Action**: `Modules\Wms\Http\Controllers\Scanning\ScanSyncSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Scanning\ScanSyncSettingRequest`
  - **Regole**:
    - `conflict_policy`: `['required', 'string', Rule::in(ConflictPolicy::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Scanning\ScanSyncSettingResource`
  - `conflict_policy`: `$this->conflict_policy`
  - `policies`: `ConflictPolicy::values()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsScanSyncSetting::class`
- **Service / Action Calls**: `$this->policies->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/tasks`

- **Route Name**: `api.v1.wms.tasks.index`
- **Action**: `Modules\Wms\Http\Controllers\TaskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `task_type`: `['nullable', Rule::in(WmsTask::TaskTypes)]`
  - `status`: `['nullable', Rule::in(WmsTask::Statuses)]`
  - `assigned_to`: `['nullable', 'uuid']`
  - `wave_id`: `['nullable', 'uuid']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsTask::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'stockItem:id,sku,name', 'sourceBin:id,code', 'destinationBin:id,code']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks`

- **Route Name**: `api.v1.wms.tasks.store`
- **Action**: `Modules\Wms\Http\Controllers\TaskController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\TaskRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['priority' => ['sometimes', 'integer', 'min:0', 'max:100'], 'stock_item_id' => ['nullable', 'uuid', $this->ownRow('stock_items')], 'source_bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')], 'destination_bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')], 'planned_quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'assigned_to' => ['nullable', 'uuid'], 'reference' => ['nullable', 'string', 'max:100'], 'due_at' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], 'task_type' => ['required', Rule::in(WmsTask::TaskTypes)], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsTask::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'stockItem:id,sku,name', 'sourceBin:id,code', 'destinationBin:id,code']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/claim-next`

- **Route Name**: `api.v1.wms.tasks.claim-next`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@claimNext`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsTask::class`
- **Service / Action Calls**: `$this->tasks->claimNext()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/tasks/{id}`

- **Route Name**: `api.v1.wms.tasks.show`
- **Action**: `Modules\Wms\Http\Controllers\TaskController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'stockItem:id,sku,name', 'sourceBin:id,code', 'destinationBin:id,code']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/tasks/{id}`

- **Route Name**: `api.v1.wms.tasks.update`
- **Action**: `Modules\Wms\Http\Controllers\TaskController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\TaskRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['priority' => ['sometimes', 'integer', 'min:0', 'max:100'], 'stock_item_id' => ['nullable', 'uuid', $this->ownRow('stock_items')], 'source_bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')], 'destination_bin_id' => ['nullable', 'uuid', $this->ownRow('warehouse_bins')], 'planned_quantity' => ['required', 'numeric', 'gt:0', 'max:9999999999'], 'assigned_to' => ['nullable', 'uuid'], 'reference' => ['nullable', 'string', 'max:100'], 'due_at' => ['nullable', 'date'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], 'task_type' => ['required', Rule::in(WmsTask::TaskTypes)], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'stockItem:id,sku,name', 'sourceBin:id,code', 'destinationBin:id,code']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/tasks/{id}`

- **Route Name**: `api.v1.wms.tasks.destroy`
- **Action**: `Modules\Wms\Http\Controllers\TaskController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/assign`

- **Route Name**: `api.v1.wms.tasks.assign`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `user_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/cancel`

- **Route Name**: `api.v1.wms.tasks.cancel`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/confirm`

- **Route Name**: `api.v1.wms.tasks.confirm`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `quantity`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/short`

- **Route Name**: `api.v1.wms.tasks.short`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@short`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `quantity`: `['required', 'numeric', 'min:0']`
  - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->short()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/skip`

- **Route Name**: `api.v1.wms.tasks.skip`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@skip`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->skip()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/tasks/{id}/start`

- **Route Name**: `api.v1.wms.tasks.start`
- **Action**: `Modules\Wms\Http\Controllers\TaskActionController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\TaskResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `task_type`: `$this->task_type`
  - `status`: `$this->status`
  - `priority`: `$this->priority`
  - `stock_item_id`: `$this->stock_item_id`
  - `source_bin_id`: `$this->source_bin_id`
  - `destination_bin_id`: `$this->destination_bin_id`
  - `planned_quantity`: `$this->planned_quantity`
  - `confirmed_quantity`: `$this->confirmed_quantity`
  - `assigned_to`: `$this->assigned_to`
  - `wave_id`: `$this->wave_id`
  - `reference`: `$this->reference`
  - `due_at`: `$this->due_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `short_reason`: `$this->short_reason`
  - `skip_reason`: `$this->skip_reason`
  - `skip_count`: `$this->skip_count`
  - `notes`: `$this->notes`
  - `stock_movement_id`: `$this->stock_movement_id`
  - `stock_posted_at`: `$this->stock_posted_at?->toIso8601String()`
  - `remaining_quantity`: `$this->remainingQuantity()`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku, 'name' => $this->stockItem->name] : null)`
  - `source_bin`: `$this->whenLoaded('sourceBin', fn(): ?array => $this->sourceBin !== null ? ['id' => $this->sourceBin->id, 'code' => $this->sourceBin->code] : null)`
  - `destination_bin`: `$this->whenLoaded('destinationBin', fn(): ?array => $this->destinationBin !== null ? ['id' => $this->destinationBin->id, 'code' => $this->destinationBin->code] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->tasks->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/callbacks/{deviceId}`

- **Route Name**: `api.v1.wms.vlm.callback`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmCallbackController@receive`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`

#### Parametri di Route e Query String
- **Route Params**: `deviceId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Vlm\VlmCallbackRequest`
  - `authorize()`: `$device = $this->device();
return $device !== null && $device->is_active && VlmSignature::verify($this->getContent(), $this->header(VlmSignature::Header), $device->callback_secret);`
  - **Regole**:
    - `correlation_id`: `['required', 'string', 'max:36']`
    - `status`: `['required', Rule::in(['in_progress', 'completed', 'failed', 'cancelled'])]`
    - `quantity`: `['nullable', 'numeric', 'min:0']`
    - `error`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->runWithTenant()`, `$this->service->handleCallback()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/vlm/devices`

- **Route Name**: `api.v1.wms.vlm.devices.index`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `vendor`: `['nullable', Rule::in(VlmVendor::values())]`
  - `status`: `['nullable', Rule::in(VlmDeviceStatus::values())]`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmDeviceResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor`: `$this->vendor`
  - `endpoint_url`: `$this->endpoint_url`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `settings`: `$this->settings`
  - `has_auth_token`: `$this->auth_token !== null && $this->auth_token !== ''`
  - `has_callback_secret`: `$this->callback_secret !== null && $this->callback_secret !== ''`
  - `callback_url`: `route('api.v1.wms.vlm.callback', ['deviceId' => $this->id])`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsVlmDevice::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'zone:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/devices`

- **Route Name**: `api.v1.wms.vlm.devices.store`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Vlm\VlmDeviceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones'), $this->zoneInWarehouse()], 'code' => ['required', 'string', 'max:40', $this->uniqueIn('wms_vlm_devices', 'code', ['warehouse_id'])], 'name' => ['required', 'string', 'max:120'], 'vendor' => ['required', Rule::in(VlmVendor::values())], 'endpoint_url' => ['nullable', 'url:http,https', 'max:255'], 'auth_token' => ['nullable', 'string', 'max:500'], 'is_active' => ['sometimes', 'boolean'], 'settings' => ['nullable', 'array'], 'settings.dispatch_path' => ['nullable', 'string', 'max:200'], 'settings.status_path' => ['nullable', 'string', 'max:200'], 'settings.cancel_path' => ['nullable', 'string', 'max:200'], 'settings.ping_path' => ['nullable', 'string', 'max:200'], 'settings.operations' => ['nullable', 'array'], 'settings.operations.*' => ['string', 'max:40'], 'settings.statuses' => ['nullable', 'array'], 'settings.statuses.*' => ['string', Rule::in(['dispatched', 'in_progress', 'completed', 'failed', 'cancelled'])], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmDeviceResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor`: `$this->vendor`
  - `endpoint_url`: `$this->endpoint_url`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `settings`: `$this->settings`
  - `has_auth_token`: `$this->auth_token !== null && $this->auth_token !== ''`
  - `has_callback_secret`: `$this->callback_secret !== null && $this->callback_secret !== ''`
  - `callback_url`: `route('api.v1.wms.vlm.callback', ['deviceId' => $this->id])`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsVlmDevice::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'zone:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/vlm/devices/{id}`

- **Route Name**: `api.v1.wms.vlm.devices.show`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmDeviceResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor`: `$this->vendor`
  - `endpoint_url`: `$this->endpoint_url`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `settings`: `$this->settings`
  - `has_auth_token`: `$this->auth_token !== null && $this->auth_token !== ''`
  - `has_callback_secret`: `$this->callback_secret !== null && $this->callback_secret !== ''`
  - `callback_url`: `route('api.v1.wms.vlm.callback', ['deviceId' => $this->id])`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'zone:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/vlm/devices/{id}`

- **Route Name**: `api.v1.wms.vlm.devices.update`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Vlm\VlmDeviceRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['warehouse_zone_id' => ['nullable', 'uuid', $this->ownRow('warehouse_zones'), $this->zoneInWarehouse()], 'code' => ['required', 'string', 'max:40', $this->uniqueIn('wms_vlm_devices', 'code', ['warehouse_id'])], 'name' => ['required', 'string', 'max:120'], 'vendor' => ['required', Rule::in(VlmVendor::values())], 'endpoint_url' => ['nullable', 'url:http,https', 'max:255'], 'auth_token' => ['nullable', 'string', 'max:500'], 'is_active' => ['sometimes', 'boolean'], 'settings' => ['nullable', 'array'], 'settings.dispatch_path' => ['nullable', 'string', 'max:200'], 'settings.status_path' => ['nullable', 'string', 'max:200'], 'settings.cancel_path' => ['nullable', 'string', 'max:200'], 'settings.ping_path' => ['nullable', 'string', 'max:200'], 'settings.operations' => ['nullable', 'array'], 'settings.operations.*' => ['string', 'max:40'], 'settings.statuses' => ['nullable', 'array'], 'settings.statuses.*' => ['string', Rule::in(['dispatched', 'in_progress', 'completed', 'failed', 'cancelled'])], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmDeviceResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor`: `$this->vendor`
  - `endpoint_url`: `$this->endpoint_url`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `settings`: `$this->settings`
  - `has_auth_token`: `$this->auth_token !== null && $this->auth_token !== ''`
  - `has_callback_secret`: `$this->callback_secret !== null && $this->callback_secret !== ''`
  - `callback_url`: `route('api.v1.wms.vlm.callback', ['deviceId' => $this->id])`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name', 'zone:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/vlm/devices/{id}`

- **Route Name**: `api.v1.wms.vlm.devices.destroy`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/devices/{id}/ping`

- **Route Name**: `api.v1.wms.vlm.devices.ping`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@ping`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmDeviceResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `warehouse_zone_id`: `$this->warehouse_zone_id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `vendor`: `$this->vendor`
  - `endpoint_url`: `$this->endpoint_url`
  - `status`: `$this->status`
  - `is_active`: `$this->is_active`
  - `settings`: `$this->settings`
  - `has_auth_token`: `$this->auth_token !== null && $this->auth_token !== ''`
  - `has_callback_secret`: `$this->callback_secret !== null && $this->callback_secret !== ''`
  - `callback_url`: `route('api.v1.wms.vlm.callback', ['deviceId' => $this->id])`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `last_error`: `$this->last_error`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `zone`: `$this->whenLoaded('zone', fn(): ?array => $this->zone !== null ? ['id' => $this->zone->id, 'code' => $this->zone->code, 'name' => $this->zone->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->ping()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/devices/{id}/requests`

- **Route Name**: `api.v1.wms.vlm.devices.requests.store`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Vlm\VlmSubmitRequest`
  - **Regole**:
    - `request_type`: `['required', Rule::in(VlmRequestType::values())]`
    - `tray_code`: `['required', 'string', 'max:60']`
    - `bay`: `['sometimes', 'integer', 'min:1', 'max:99']`
    - `position_code`: `['nullable', 'string', 'max:60']`
    - `stock_item_id`: `['nullable', 'uuid', $this->ownRow('stock_items')]`
    - `lot_id`: `['nullable', 'uuid', $this->ownRow('stock_lots')]`
    - `quantity`: `['nullable', 'numeric', 'gt:0', 'required_if:request_type,pick,put_away', 'required_with:stock_item_id']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Eager Loading (`with`/`load`)**: `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Service / Action Calls**: `$this->service->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/devices/{id}/rotate-secret`

- **Route Name**: `api.v1.wms.vlm.devices.rotate-secret`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmDeviceController@rotateSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['callback_secret' => $secret, 'callback_url' => route('api.v1.wms.vlm.callback', ['deviceId' => $record->id])]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->service->rotateSecret()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/picking-tasks/{taskId}/dispatch`

- **Route Name**: `api.v1.wms.vlm.picking-tasks.dispatch`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@dispatchTask`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `taskId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $task`
- **Eager Loading (`with`/`load`)**: `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Service / Action Calls**: `$this->dispatcher->dispatchTask()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/vlm/requests`

- **Route Name**: `api.v1.wms.vlm.requests.index`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `vlm_device_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(VlmRequestStatus::values())]`
  - `request_type`: `['nullable', Rule::in(VlmRequestType::values())]`
  - `picking_task_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsVlmRequest::class`
- **Eager Loading (`with`/`load`)**: `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/vlm/requests/{id}`

- **Route Name**: `api.v1.wms.vlm.requests.show`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/requests/{id}/cancel`

- **Route Name**: `api.v1.wms.vlm.requests.cancel`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'device'`, `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/requests/{id}/poll`

- **Route Name**: `api.v1.wms.vlm.requests.poll`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@poll`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'device'`, `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Service / Action Calls**: `$this->service->poll()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/vlm/requests/{id}/retry`

- **Route Name**: `api.v1.wms.vlm.requests.retry`
- **Action**: `Modules\Wms\Http\Controllers\Vlm\VlmRequestController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\Vlm\VlmRequestResource`
  - `id`: `$this->id`
  - `vlm_device_id`: `$this->vlm_device_id`
  - `correlation_id`: `$this->correlation_id`
  - `request_type`: `$this->request_type`
  - `status`: `$this->status`
  - `tray_code`: `$this->tray_code`
  - `bay`: `$this->bay`
  - `position_code`: `$this->position_code`
  - `stock_item_id`: `$this->stock_item_id`
  - `lot_id`: `$this->lot_id`
  - `quantity`: `$this->quantity`
  - `quantity_confirmed`: `$this->quantity_confirmed`
  - `picking_task_id`: `$this->picking_task_id`
  - `picking_task_line_id`: `$this->picking_task_line_id`
  - `external_reference`: `$this->external_reference`
  - `attempts`: `$this->attempts`
  - `error_message`: `$this->error_message`
  - `dispatched_at`: `$this->dispatched_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `device`: `$this->whenLoaded('device', fn(): ?array => $this->device !== null ? ['id' => $this->device->id, 'code' => $this->device->code, 'name' => $this->device->name, 'vendor' => $this->device->vendor] : null)`
  - `stock_item`: `$this->whenLoaded('stockItem', fn(): ?array => $this->stockItem !== null ? ['id' => $this->stockItem->id, 'sku' => $this->stockItem->sku] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `'device'`, `['device:id,code,name,vendor', 'stockItem:id,sku']`
- **Service / Action Calls**: `$this->service->retry()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/warehouses/{id}/map`

- **Route Name**: `api.v1.wms.warehouses.map`
- **Action**: `Modules\Wms\Http\Controllers\Enterprise\CommandCenterController@map`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\Enterprise\EnterpriseFilterRequest`
  - **Regole**:
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:100']`
    - `warehouse_id`: `['sometimes', 'uuid']`
    - `bin_id`: `['sometimes', 'uuid']`
    - `status`: `['sometimes', 'string', 'max:20']`
    - `container_type`: `['sometimes', 'string', 'max:30']`
    - `shipping_carrier_id`: `['sometimes', 'uuid']`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `metric`: `['sometimes', 'string', Rule::in(WarehouseMapService::METRICS)]`
    - `days`: `['sometimes', 'integer', 'min:1', 'max:31']`
    - `limit`: `['sometimes', 'integer', 'min:1', 'max:20']`
    - `format`: `['sometimes', 'string', Rule::in(['zpl', 'pdf', 'html'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->map->map($warehouse, (string) ($request->validated('metric') ?? 'occupancy'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsLoadUnit::class`
- **Service / Action Calls**: `$this->map->map()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/wave-rules`

- **Route Name**: `api.v1.wms.wave-rules.index`
- **Action**: `Modules\Wms\Http\Controllers\WaveRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `is_active`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `min_priority`: `$this->min_priority`
  - `due_within_hours`: `$this->due_within_hours`
  - `reference_prefix`: `$this->reference_prefix`
  - `min_tasks`: `$this->min_tasks`
  - `max_tasks`: `$this->max_tasks`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsWaveRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/wave-rules`

- **Route Name**: `api.v1.wms.wave-rules.store`
- **Action**: `Modules\Wms\Http\Controllers\WaveRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\WaveRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'min_priority' => ['nullable', 'integer', 'min:0', 'max:100'], 'due_within_hours' => ['nullable', 'integer', 'min:0', 'max:720'], 'reference_prefix' => ['nullable', 'string', 'max:60'], 'min_tasks' => ['sometimes', 'integer', 'min:1', 'max:1000'], 'max_tasks' => ['sometimes', 'integer', 'min:1', 'max:1000'], 'priority' => ['sometimes', 'integer', 'min:0', 'max:1000'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `min_priority`: `$this->min_priority`
  - `due_within_hours`: `$this->due_within_hours`
  - `reference_prefix`: `$this->reference_prefix`
  - `min_tasks`: `$this->min_tasks`
  - `max_tasks`: `$this->max_tasks`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsWaveRule::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/wave-rules/{id}`

- **Route Name**: `api.v1.wms.wave-rules.show`
- **Action**: `Modules\Wms\Http\Controllers\WaveRuleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `min_priority`: `$this->min_priority`
  - `due_within_hours`: `$this->due_within_hours`
  - `reference_prefix`: `$this->reference_prefix`
  - `min_tasks`: `$this->min_tasks`
  - `max_tasks`: `$this->max_tasks`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/wms/wave-rules/{id}`

- **Route Name**: `api.v1.wms.wave-rules.update`
- **Action**: `Modules\Wms\Http\Controllers\WaveRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Wms\Http\Requests\WaveRuleRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'min_priority' => ['nullable', 'integer', 'min:0', 'max:100'], 'due_within_hours' => ['nullable', 'integer', 'min:0', 'max:720'], 'reference_prefix' => ['nullable', 'string', 'max:60'], 'min_tasks' => ['sometimes', 'integer', 'min:1', 'max:1000'], 'max_tasks' => ['sometimes', 'integer', 'min:1', 'max:1000'], 'priority' => ['sometimes', 'integer', 'min:0', 'max:1000'], 'is_active' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']]);
return $this->isMethod('POST') ? ['warehouse_id' => ['required', 'uuid', $this->ownRow('warehouses')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveRuleResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `name`: `$this->name`
  - `min_priority`: `$this->min_priority`
  - `due_within_hours`: `$this->due_within_hours`
  - `reference_prefix`: `$this->reference_prefix`
  - `min_tasks`: `$this->min_tasks`
  - `max_tasks`: `$this->max_tasks`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/wms/wave-rules/{id}`

- **Route Name**: `api.v1.wms.wave-rules.destroy`
- **Action**: `Modules\Wms\Http\Controllers\WaveRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $record`
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/waves`

- **Route Name**: `api.v1.wms.waves.index`
- **Action**: `Modules\Wms\Http\Controllers\WaveController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(WmsWave::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', WmsWave::class`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/waves/plan`

- **Route Name**: `api.v1.wms.waves.plan`
- **Action**: `Modules\Wms\Http\Controllers\WaveActionController@plan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `wave_rule_id`: `['required', 'uuid', Rule::exists('wms_wave_rules', 'id')->where('tenant_id', $this->tenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', WmsWave::class`
- **Service / Action Calls**: `$this->waves->plan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/waves/{id}`

- **Route Name**: `api.v1.wms.waves.show`
- **Action**: `Modules\Wms\Http\Controllers\WaveController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $record`
- **Eager Loading (`with`/`load`)**: `['warehouse:id,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/waves/{id}/cancel`

- **Route Name**: `api.v1.wms.waves.cancel`
- **Action**: `Modules\Wms\Http\Controllers\WaveActionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->waves->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/waves/{id}/complete`

- **Route Name**: `api.v1.wms.waves.complete`
- **Action**: `Modules\Wms\Http\Controllers\WaveActionController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->waves->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/waves/{id}/release`

- **Route Name**: `api.v1.wms.waves.release`
- **Action**: `Modules\Wms\Http\Controllers\WaveActionController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:wms`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Wms\Http\Resources\WaveResource`
  - `id`: `$this->id`
  - `warehouse_id`: `$this->warehouse_id`
  - `wave_rule_id`: `$this->wave_rule_id`
  - `number`: `$this->number`
  - `status`: `$this->status`
  - `task_count`: `$this->task_count`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `notes`: `$this->notes`
  - `warehouse`: `$this->whenLoaded('warehouse', fn(): ?array => $this->warehouse !== null ? ['id' => $this->warehouse->id, 'code' => $this->warehouse->code, 'name' => $this->warehouse->name] : null)`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $record`
- **Service / Action Calls**: `$this->waves->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

