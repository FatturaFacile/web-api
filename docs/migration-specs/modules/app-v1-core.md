# Modulo: APP V1 CORE

Totale endpoint: **352**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/accounting/chart-of-accounts` | `accounting.chart-of-accounts` | `App\Http\Controllers\Api\V1\AccountingController@chartOfAccounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger, App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/accounts` |
| `GET|HEAD` | `/api/v1/accounting/ledger-entries` | `accounting.ledger-entries` | `App\Http\Controllers\Api\V1\AccountingController@ledgerEntries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger, App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/journals` |
| `POST` | `/api/v1/accounting/ledger-entries` | `accounting.ledger-entries.store` | `App\Http\Controllers\Api\V1\AccountingController@storeLedgerEntry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger, App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/journals` |
| `GET|HEAD` | `/api/v1/accounting/vat-settlements` | `accounting.vat-settlements` | `App\Http\Controllers\Api\V1\AccountingController@vatSettlements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger, App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/tax-settlements` |
| `PUT` | `/api/v1/admin/tenants/{id}/document-quota` | `admin.tenants.document-quota` | `App\Http\Controllers\Api\V1\DocumentQuotaController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/alerts` | `alerts.index` | `App\Http\Controllers\Api\V1\AlertController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/alerts` | `alerts.store` | `App\Http\Controllers\Api\V1\AlertController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/alerts/active` | `alerts.active` | `App\Http\Controllers\Api\V1\AlertController@active` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/alerts/{id}` | `alerts.show` | `App\Http\Controllers\Api\V1\AlertController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/alerts/{id}` | `alerts.update` | `App\Http\Controllers\Api\V1\AlertController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/alerts/{id}` | `alerts.destroy` | `App\Http\Controllers\Api\V1\AlertController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/appointments` | `appointments.index` | `App\Http\Controllers\Api\V1\AppointmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/appointments` | `appointments.store` | `App\Http\Controllers\Api\V1\AppointmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/appointments/calendar` | `appointments.calendar` | `App\Http\Controllers\Api\V1\AppointmentController@calendar` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/appointments/check-conflicts` | `appointments.check-conflicts` | `App\Http\Controllers\Api\V1\AppointmentController@checkConflicts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/appointments/{id}` | `appointments.show` | `App\Http\Controllers\Api\V1\AppointmentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/appointments/{id}` | `appointments.update` | `App\Http\Controllers\Api\V1\AppointmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/appointments/{id}` | `appointments.patch` | `App\Http\Controllers\Api\V1\AppointmentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/appointments/{id}` | `appointments.destroy` | `App\Http\Controllers\Api\V1\AppointmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/appointments/{id}/cancel` | `appointments.cancel` | `App\Http\Controllers\Api\V1\AppointmentController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/appointments/{id}/convert-to-service-report` | `appointments.convert-to-service-report` | `App\Http\Controllers\Api\V1\AppointmentController@convertToServiceReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/attachments` | `attachments.index` | `App\Http\Controllers\Api\V1\AttachmentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/attachments` | `attachments.store` | `App\Http\Controllers\Api\V1\AttachmentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/attachments/{id}` | `attachments.destroy` | `App\Http\Controllers\Api\V1\AttachmentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/attachments/{id}/download` | `attachments.download` | `App\Http\Controllers\Api\V1\AttachmentController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/audit-logs` | `audit-logs.index` | `App\Http\Controllers\Api\V1\AuditLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.view` |
| `GET|HEAD` | `/api/v1/audit-logs/entity/{type}/{id}` | `audit-logs.entity` | `App\Http\Controllers\Api\V1\AuditLogController@entity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.view` |
| `GET|HEAD` | `/api/v1/audit-logs/export` | `audit-logs.export` | `App\Http\Controllers\Api\V1\AuditLogController@export` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.export` |
| `POST` | `/api/v1/audit-logs/verify-integrity` | `audit-logs.verify` | `App\Http\Controllers\Api\V1\AuditLogController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:20,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.verify` |
| `GET|HEAD` | `/api/v1/audit-logs/worm-batches` | `audit-logs.worm-batches.index` | `App\Http\Controllers\Api\V1\AuditLogController@wormBatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.view` |
| `POST` | `/api/v1/audit-logs/worm-batches/seal` | `audit-logs.worm-batches.seal` | `App\Http\Controllers\Api\V1\AuditLogController@seal` | `api, Illuminate\Routing\Middleware\ThrottleRequests:10,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.worm.manage` |
| `GET|HEAD` | `/api/v1/audit-logs/{id}` | `audit-logs.show` | `App\Http\Controllers\Api\V1\AuditLogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail, App\Http\Middleware\EnsureAuditPermission:audit.view` |
| `POST` | `/api/v1/audit/offline-batches` | `audit.offline-batches.store` | `App\Http\Controllers\Api\V1\OfflineAuditBatchController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail` |
| `GET|HEAD` | `/api/v1/automotive/inspections/due-list` | `automotive.inspections.due-list` | `App\Http\Controllers\Api\V1\AutomotiveController@inspectionsDueList` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/automotive/inspections/{id}/complete` | `automotive.inspections.complete` | `App\Http\Controllers\Api\V1\AutomotiveController@completeInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/automotive/tire-hotel/check-in` | `automotive.tire-hotel.check-in` | `App\Http\Controllers\Api\V1\AutomotiveController@tireHotelCheckIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/automotive/tire-hotel/seasonal-switch-plan` | `automotive.tire-hotel.seasonal-switch-plan` | `App\Http\Controllers\Api\V1\AutomotiveController@seasonalSwitchPlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/automotive/tire-hotel/{id}/check-out` | `automotive.tire-hotel.check-out` | `App\Http\Controllers\Api\V1\AutomotiveController@tireHotelCheckOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/automotive/vehicles` | `automotive.vehicles` | `App\Http\Controllers\Api\V1\AutomotiveController@vehicles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/catalog/brands` | `catalog.brands.index` | `App\Http\Controllers\Api\V1\ProductBrandController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/catalog/brands` | `catalog.brands.store` | `App\Http\Controllers\Api\V1\ProductBrandController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/brands/{id}` | `catalog.brands.show` | `App\Http\Controllers\Api\V1\ProductBrandController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/catalog/brands/{id}` | `catalog.brands.update` | `App\Http\Controllers\Api\V1\ProductBrandController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/catalog/brands/{id}` | `catalog.brands.destroy` | `App\Http\Controllers\Api\V1\ProductBrandController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/categories` | `catalog.categories.index` | `App\Http\Controllers\Api\V1\ProductCategoryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/catalog/categories` | `catalog.categories.store` | `App\Http\Controllers\Api\V1\ProductCategoryController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/categories/{id}` | `catalog.categories.show` | `App\Http\Controllers\Api\V1\ProductCategoryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/catalog/categories/{id}` | `catalog.categories.update` | `App\Http\Controllers\Api\V1\ProductCategoryController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/catalog/categories/{id}` | `catalog.categories.destroy` | `App\Http\Controllers\Api\V1\ProductCategoryController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/customs-taric-codes` | `catalog.customs-taric-codes.index` | `App\Http\Controllers\Api\V1\CustomsTaricCodeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/catalog/customs-taric-codes` | `catalog.customs-taric-codes.store` | `App\Http\Controllers\Api\V1\CustomsTaricCodeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/catalog/customs-taric-codes/{id}` | `catalog.customs-taric-codes.show` | `App\Http\Controllers\Api\V1\CustomsTaricCodeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT|PATCH` | `/api/v1/catalog/customs-taric-codes/{id}` | `catalog.customs-taric-codes.update` | `App\Http\Controllers\Api\V1\CustomsTaricCodeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/catalog/customs-taric-codes/{id}` | `catalog.customs-taric-codes.destroy` | `App\Http\Controllers\Api\V1\CustomsTaricCodeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/catalog/free-trade-agreements` | `catalog.free-trade-agreements.index` | `App\Http\Controllers\Api\V1\FreeTradeAgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/catalog/free-trade-agreements` | `catalog.free-trade-agreements.store` | `App\Http\Controllers\Api\V1\FreeTradeAgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/catalog/free-trade-agreements/{id}` | `catalog.free-trade-agreements.show` | `App\Http\Controllers\Api\V1\FreeTradeAgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT|PATCH` | `/api/v1/catalog/free-trade-agreements/{id}` | `catalog.free-trade-agreements.update` | `App\Http\Controllers\Api\V1\FreeTradeAgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/catalog/free-trade-agreements/{id}` | `catalog.free-trade-agreements.destroy` | `App\Http\Controllers\Api\V1\FreeTradeAgreementController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/catalog/payment-terms` | `catalog.payment-terms.index` | `App\Http\Controllers\Api\V1\PaymentTermController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/catalog/payment-terms` | `catalog.payment-terms.store` | `App\Http\Controllers\Api\V1\PaymentTermController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/payment-terms/{id}` | `catalog.payment-terms.show` | `App\Http\Controllers\Api\V1\PaymentTermController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/catalog/payment-terms/{id}` | `catalog.payment-terms.update` | `App\Http\Controllers\Api\V1\PaymentTermController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/catalog/payment-terms/{id}` | `catalog.payment-terms.destroy` | `App\Http\Controllers\Api\V1\PaymentTermController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/payment-terms/{id}/schedule` | `catalog.payment-terms.schedule` | `App\Http\Controllers\Api\V1\PaymentTermController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/price-lists` | `catalog.price-lists.index` | `App\Http\Controllers\Api\V1\PriceListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/catalog/price-lists` | `catalog.price-lists.store` | `App\Http\Controllers\Api\V1\PriceListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/price-lists/resolve-price` | `catalog.price-lists.resolve-price` | `App\Http\Controllers\Api\V1\PriceListController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/price-lists/{id}` | `catalog.price-lists.show` | `App\Http\Controllers\Api\V1\PriceListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/catalog/price-lists/{id}` | `catalog.price-lists.update` | `App\Http\Controllers\Api\V1\PriceListController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/catalog/price-lists/{id}` | `catalog.price-lists.destroy` | `App\Http\Controllers\Api\V1\PriceListController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/units` | `catalog.units.index` | `App\Http\Controllers\Api\V1\UnitOfMeasureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/catalog/units` | `catalog.units.store` | `App\Http\Controllers\Api\V1\UnitOfMeasureController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/catalog/units/{id}` | `catalog.units.show` | `App\Http\Controllers\Api\V1\UnitOfMeasureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/catalog/units/{id}` | `catalog.units.update` | `App\Http\Controllers\Api\V1\UnitOfMeasureController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/catalog/units/{id}` | `catalog.units.destroy` | `App\Http\Controllers\Api\V1\UnitOfMeasureController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/construction/conformity-certificates` | `construction.conformity-certificates` | `App\Http\Controllers\Api\V1\ConstructionController@conformityCertificates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `GET|HEAD` | `/api/v1/construction/sal` | `construction.sal` | `App\Http\Controllers\Api\V1\ConstructionController@sal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `POST` | `/api/v1/construction/sal` | `construction.sal.store` | `App\Http\Controllers\Api\V1\ConstructionController@storeSal` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `GET|HEAD` | `/api/v1/construction/sites` | `construction.sites` | `App\Http\Controllers\Api\V1\ConstructionController@sites` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction` |
| `GET|HEAD` | `/api/v1/crm/clients` | `crm.clients` | `App\Http\Controllers\Api\V1\CrmController@clients` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts` | `crm.contacts.index` | `App\Http\Controllers\Api\V1\CrmController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts` | `crm.contacts.store` | `App\Http\Controllers\Api\V1\CrmController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}` | `crm.contacts.show` | `App\Http\Controllers\Api\V1\CrmController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm, App\Http\Middleware\AuditSensitiveAccess:Contact,VIEWED` |
| `PUT|PATCH` | `/api/v1/crm/contacts/{id}` | `crm.contacts.update` | `App\Http\Controllers\Api\V1\CrmController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/contacts/{id}` | `crm.contacts.destroy` | `App\Http\Controllers\Api\V1\CrmController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/addresses` | `crm.contacts.addresses.index` | `App\Http\Controllers\Api\V1\ContactRegistryController@addresses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/addresses` | `crm.contacts.addresses.store` | `App\Http\Controllers\Api\V1\ContactRegistryController@storeAddress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/contacts/{id}/addresses/{addressId}` | `crm.contacts.addresses.update` | `App\Http\Controllers\Api\V1\ContactRegistryController@updateAddress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/contacts/{id}/addresses/{addressId}` | `crm.contacts.addresses.destroy` | `App\Http\Controllers\Api\V1\ContactRegistryController@destroyAddress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/addresses/{addressId}/default` | `crm.contacts.addresses.default` | `App\Http\Controllers\Api\V1\ContactRegistryController@setDefaultAddress` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/fiscal/verify` | `crm.contacts.fiscal.verify` | `App\Http\Controllers\Api\V1\ContactFiscalController@verify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/hierarchy` | `crm.contacts.hierarchy` | `App\Http\Controllers\Api\V1\ContactRegistryController@hierarchy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/overview` | `crm.contacts.overview` | `App\Http\Controllers\Api\V1\ContactInsightsController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm, App\Http\Middleware\AuditSensitiveAccess:Contact,VIEWED` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/persons` | `crm.contacts.persons.index` | `App\Http\Controllers\Api\V1\ContactRegistryController@persons` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/persons` | `crm.contacts.persons.store` | `App\Http\Controllers\Api\V1\ContactRegistryController@storePerson` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/contacts/{id}/persons/{personId}` | `crm.contacts.persons.update` | `App\Http\Controllers\Api\V1\ContactRegistryController@updatePerson` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `DELETE` | `/api/v1/crm/contacts/{id}/persons/{personId}` | `crm.contacts.persons.destroy` | `App\Http\Controllers\Api\V1\ContactRegistryController@destroyPerson` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/statement` | `crm.contacts.statement` | `App\Http\Controllers\Api\V1\ContactInsightsController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/contacts/{id}/statement/email` | `crm.contacts.statement.email` | `App\Http\Controllers\Api\V1\ContactInsightsController@emailStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/contacts/{id}/statistics` | `crm.contacts.statistics` | `App\Http\Controllers\Api\V1\ContactInsightsController@statistics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/crm/fiscal/lookup` | `crm.fiscal.lookup` | `App\Http\Controllers\Api\V1\ContactFiscalController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/portal-settings` | `crm.portal-settings.show` | `App\Http\Controllers\Api\V1\PortalSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `PUT` | `/api/v1/crm/portal-settings` | `crm.portal-settings.update` | `App\Http\Controllers\Api\V1\PortalSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/crm/suppliers` | `crm.suppliers` | `App\Http\Controllers\Api\V1\CrmController@suppliers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `GET|HEAD` | `/api/v1/dashboard/cash-flow-forecast` | `dashboard.cash-flow-forecast` | `App\Http\Controllers\Api\V1\DashboardController@cashFlowForecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/dashboard/kpi-summary` | `dashboard.kpi-summary` | `App\Http\Controllers\Api\V1\DashboardController@kpiSummary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/dashboard/tax-deadlines` | `dashboard.tax-deadlines` | `App\Http\Controllers\Api\V1\DashboardController@taxDeadlines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/documents/{type}/{id}/email` | `documents.email.store` | `App\Http\Controllers\Api\V1\DocumentEmailController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/documents/{type}/{id}/emails` | `documents.email.index` | `App\Http\Controllers\Api\V1\DocumentEmailController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/documents/{type}/{id}/pdf` | `documents.pdf` | `App\Http\Controllers\Api\V1\DocumentPdfController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\AuditSensitiveAccess:{type},EXPORTED,pdf` |
| `GET|HEAD` | `/api/v1/expenses` | `expenses.index` | `App\Http\Controllers\Api\V1\ExpenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/expenses` | `expenses.store` | `App\Http\Controllers\Api\V1\ExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/expenses/export` | `expenses.export` | `App\Http\Controllers\Api\V1\ExpenseController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/expenses/reports/summary` | `expenses.summary` | `App\Http\Controllers\Api\V1\ExpenseController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/expenses/{id}` | `expenses.show` | `App\Http\Controllers\Api\V1\ExpenseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT|PATCH` | `/api/v1/expenses/{id}` | `expenses.update` | `App\Http\Controllers\Api\V1\ExpenseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/expenses/{id}` | `expenses.destroy` | `App\Http\Controllers\Api\V1\ExpenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/expenses/{id}/attachments` | `expenses.attachments.store` | `App\Http\Controllers\Api\V1\ExpenseController@uploadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/expenses/{id}/attachments/{attachmentId}/download` | `expenses.attachments.download` | `App\Http\Controllers\Api\V1\ExpenseController@downloadAttachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/field-service/tickets` | `field-service.tickets` | `App\Http\Controllers\Api\V1\FieldServiceController@tickets` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/field-service/work-orders` | `field-service.work-orders` | `App\Http\Controllers\Api\V1\FieldServiceController@workOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/field-service/work-orders` | `field-service.work-orders.store` | `App\Http\Controllers\Api\V1\WorkOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/field-service/work-orders/{id}` | `field-service.work-orders.show` | `App\Http\Controllers\Api\V1\WorkOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/field-service/work-orders/{id}` | `field-service.work-orders.update` | `App\Http\Controllers\Api\V1\WorkOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/field-service/work-orders/{id}/complete` | `field-service.work-orders.complete` | `App\Http\Controllers\Api\V1\WorkOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/field-service/work-orders/{id}/invoice` | `field-service.work-orders.invoice` | `App\Http\Controllers\Api\V1\WorkOrderController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/field-service/work-orders/{id}/sign` | `field-service.work-orders.sign` | `App\Http\Controllers\Api\V1\FieldServiceController@signWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service, App\Http\Middleware\MarkDeprecated:/api/v1/field-service/work-orders/{id}/signature` |
| `POST` | `/api/v1/field-service/work-orders/{id}/signature` | `field-service.work-orders.signature` | `App\Http\Controllers\Api\V1\WorkOrderController@signature` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/fiscal/vies/logs` | `fiscal.vies.logs` | `App\Http\Controllers\Api\V1\ViesValidationController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/fiscal/vies/validate` | `fiscal.vies.validate` | `App\Http\Controllers\Api\V1\ViesValidationController@validate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm` |
| `POST` | `/api/v1/foreign-trade/customs-value` | `foreign-trade.customs-value` | `App\Http\Controllers\Api\V1\ForeignTradeController@customsValue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `POST` | `/api/v1/foreign-trade/vat-regime` | `foreign-trade.vat-regime` | `App\Http\Controllers\Api\V1\ForeignTradeController@vatRegime` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs` |
| `GET|HEAD` | `/api/v1/health/ready` | `health.ready` | `App\Http\Controllers\Api\V1\HealthController@ready` | `api, Illuminate\Routing\Middleware\ThrottleRequests:health` |
| `GET|HEAD` | `/api/v1/hr/frontalieri` | `hr.frontalieri` | `App\Http\Controllers\Api\V1\HrController@frontalieri` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/hr/withholding-taxes` | `hr.withholding-taxes` | `App\Http\Controllers\Api\V1\HrController@withholdingTaxes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr` |
| `GET|HEAD` | `/api/v1/inventory/delivery-notes` | `inventory.delivery-notes` | `App\Http\Controllers\Api\V1\InventoryController@deliveryNotes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/products` | `inventory.products` | `App\Http\Controllers\Api\V1\InventoryController@products` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/products` | `inventory.products.store` | `App\Http\Controllers\Api\V1\InventoryController@storeProduct` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `GET|HEAD` | `/api/v1/inventory/products/{id}` | `inventory.products.show` | `App\Http\Controllers\Api\V1\InventoryController@showProduct` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `PUT` | `/api/v1/inventory/products/{id}` | `inventory.products.update` | `App\Http\Controllers\Api\V1\InventoryController@updateProduct` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `DELETE` | `/api/v1/inventory/products/{id}` | `inventory.products.destroy` | `App\Http\Controllers\Api\V1\InventoryController@destroyProduct` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/inventory/stock-adjustments` | `inventory.stock-adjustments.store` | `App\Http\Controllers\Api\V1\StockController@adjust` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory, App\Http\Middleware\MarkDeprecated:/api/v1/inventory/adjustments` |
| `GET|HEAD` | `/api/v1/inventory/stock-levels` | `inventory.stock-levels` | `App\Http\Controllers\Api\V1\StockController@levels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory` |
| `POST` | `/api/v1/lookups/translations` | `lookups.saveTranslation` | `App\Http\Controllers\Api\LookupController@saveTranslation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/lookups/{category_code}` | `lookups.getByCategory` | `App\Http\Controllers\Api\LookupController@getByCategory` | `api` |
| `GET|HEAD` | `/api/v1/loyalty-cards` | `loyalty-cards.index` | `App\Http\Controllers\Api\V1\LoyaltyCardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/loyalty-cards` | `loyalty-cards.store` | `App\Http\Controllers\Api\V1\LoyaltyCardController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/loyalty-cards/{id}` | `loyalty-cards.show` | `App\Http\Controllers\Api\V1\LoyaltyCardController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/loyalty-cards/{id}` | `loyalty-cards.update` | `App\Http\Controllers\Api\V1\LoyaltyCardController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/loyalty-cards/{id}` | `loyalty-cards.destroy` | `App\Http\Controllers\Api\V1\LoyaltyCardController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/loyalty-cards/{id}/transactions` | `loyalty-cards.transactions.index` | `App\Http\Controllers\Api\V1\LoyaltyCardController@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/loyalty-cards/{id}/transactions` | `loyalty-cards.transactions.store` | `App\Http\Controllers\Api\V1\LoyaltyCardController@storeTransaction` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/professionals/cases` | `professionals.cases` | `App\Http\Controllers\Api\V1\ProfessionalsController@cases` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals` |
| `GET|HEAD` | `/api/v1/professionals/fee-notes` | `professionals.fee-notes` | `App\Http\Controllers\Api\V1\ProfessionalsController@feeNotes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals` |
| `POST` | `/api/v1/professionals/fee-notes` | `professionals.fee-notes.store` | `App\Http\Controllers\Api\V1\ProfessionalsController@storeFeeNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals` |
| `GET|HEAD` | `/api/v1/professionals/time-logs` | `professionals.time-logs` | `App\Http\Controllers\Api\V1\ProfessionalsController@timeLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals` |
| `POST` | `/api/v1/professionals/time-logs` | `professionals.time-logs.store` | `App\Http\Controllers\Api\V1\ProfessionalsController@logActivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals` |
| `GET|HEAD` | `/api/v1/purchases/cost-rules` | `purchases.cost-rules.index` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/purchases/cost-rules` | `purchases.cost-rules.store` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/purchases/cost-rules/{id}` | `purchases.cost-rules.destroy` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/purchases/export-pain001` | `purchases.export-pain001` | `App\Http\Controllers\Api\V1\PurchasesController@exportPain001` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/purchases/goods-receipts` | `purchases.goods-receipts.index` | `App\Http\Controllers\Api\V1\PurchaseOrderController@receipts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/goods-receipts/{id}` | `purchases.goods-receipts.show` | `App\Http\Controllers\Api\V1\PurchaseOrderController@showReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/orders` | `purchases.orders` | `App\Http\Controllers\Api\V1\PurchasesController@orders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/purchases/orders` | `purchases.orders.store` | `App\Http\Controllers\Api\V1\PurchaseOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/orders/{id}` | `purchases.orders.show` | `App\Http\Controllers\Api\V1\PurchaseOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/purchases/orders/{id}` | `purchases.orders.update` | `App\Http\Controllers\Api\V1\PurchaseOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/purchases/orders/{id}/confirm` | `purchases.orders.confirm` | `App\Http\Controllers\Api\V1\PurchaseOrderController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/purchases/orders/{id}/receive` | `purchases.orders.receive` | `App\Http\Controllers\Api\V1\PurchaseOrderController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/passive-invoices` | `purchases.passive-invoices` | `App\Http\Controllers\Api\V1\PurchasesController@passiveInvoices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, App\Http\Middleware\AuditSensitiveAccess:PassiveInvoice,VIEWED` |
| `POST` | `/api/v1/purchases/passive-invoices/import-sdi` | `purchases.passive-invoices.import-sdi` | `App\Http\Controllers\Api\V1\PurchasesController@importSdi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, App\Http\Middleware\MarkDeprecated:/api/v1/purchases/passive-invoices/receive-xml` |
| `POST` | `/api/v1/purchases/passive-invoices/receive-xml` | `purchases.passive-invoices.receive-xml` | `App\Http\Controllers\Api\V1\SupplierInvoiceController@receiveXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/purchases/passive-invoices/scan-qr-bill` | `purchases.passive-invoices.scan-qr-bill` | `App\Http\Controllers\Api\V1\PurchasesController@scanQrBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/purchases/passive-invoices/{id}/self-invoice` | `purchases.passive-invoices.self-invoice` | `App\Http\Controllers\Api\V1\SupplierInvoiceController@selfInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/requests` | `purchases.requests` | `App\Http\Controllers\Api\V1\PurchasesController@requests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/supplier-invoices` | `purchases.supplier-invoices.index` | `App\Http\Controllers\Api\V1\SupplierInvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/purchases/supplier-invoices/{id}` | `purchases.supplier-invoices.show` | `App\Http\Controllers\Api\V1\SupplierInvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/purchases/supplier-invoices/{id}/cost-account` | `purchases.supplier-invoices.cost-account` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@overrideCostAccount` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/purchases/supplier-invoices/{id}/lines` | `purchases.supplier-invoices.lines` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/purchases/supplier-invoices/{id}/lines/{lineId}/competence` | `purchases.supplier-invoices.lines.competence` | `App\Http\Controllers\Api\V1\SupplierCostRuleController@updateLineCompetence` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/purchases/supplier-invoices/{id}/mark-paid` | `purchases.supplier-invoices.mark-paid` | `App\Http\Controllers\Api\V1\SupplierInvoiceController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/rent/bookings` | `rent.bookings` | `App\Http\Controllers\Api\V1\FleetRentalController@bookings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/rent/check-in-inspection` | `rent.check-in-inspection` | `App\Http\Controllers\Api\V1\FleetRentalController@checkInInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/rent/check-out-inspection` | `rent.check-out-inspection` | `App\Http\Controllers\Api\V1\FleetRentalController@checkOutInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `GET|HEAD` | `/api/v1/rent/vehicles` | `rent.vehicles` | `App\Http\Controllers\Api\V1\FleetRentalController@vehicles` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive` |
| `POST` | `/api/v1/retail/pos/sales` | `retail.pos.sales.store` | `App\Http\Controllers\Api\V1\PosSaleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/retail/pos/sales/{id}` | `retail.pos.sales.show` | `App\Http\Controllers\Api\V1\PosSaleController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/retail/pos/sales/{id}/refund` | `retail.pos.sales.refund` | `App\Http\Controllers\Api\V1\PosSaleController@refund` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/retail/pos/sales/{id}/rt-transmit` | `retail.pos.sales.rt-transmit` | `App\Http\Controllers\Api\V1\PosSaleController@rtTransmit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/retail/pos/sessions` | `retail.pos.sessions` | `App\Http\Controllers\Api\V1\PosSessionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/retail/pos/sessions` | `retail.pos.sessions.store` | `App\Http\Controllers\Api\V1\PosSessionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/retail/pos/sessions/{id}/close` | `retail.pos.sessions.close` | `App\Http\Controllers\Api\V1\PosSessionController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/retail/pos/sessions/{id}/report` | `retail.pos.sessions.report` | `App\Http\Controllers\Api\V1\PosSessionController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/retail/pos/terminals` | `retail.pos.terminals.index` | `App\Http\Controllers\Api\V1\PosTerminalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `POST` | `/api/v1/retail/pos/terminals` | `retail.pos.terminals.store` | `App\Http\Controllers\Api\V1\PosTerminalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail` |
| `GET|HEAD` | `/api/v1/sales/backorders` | `sales.backorders.index` | `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@backorders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/delivery-notes` | `sales.delivery-notes.index` | `App\Http\Controllers\Api\V1\DeliveryNoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/delivery-notes/{id}` | `sales.delivery-notes.show` | `App\Http\Controllers\Api\V1\DeliveryNoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/delivery-notes/{id}` | `sales.delivery-notes.destroy` | `App\Http\Controllers\Api\V1\DeliveryNoteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/delivery-notes/{id}/invoice` | `sales.delivery-notes.invoice` | `App\Http\Controllers\Api\V1\DeliveryNoteController@createInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/discount-policies` | `sales.discount-policies.index` | `App\Http\Controllers\Api\V1\SalesPricingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/discount-policies` | `sales.discount-policies.store` | `App\Http\Controllers\Api\V1\SalesPricingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/discount-policies/{id}` | `sales.discount-policies.show` | `App\Http\Controllers\Api\V1\SalesPricingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/sales/discount-policies/{id}` | `sales.discount-policies.update` | `App\Http\Controllers\Api\V1\SalesPricingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/discount-policies/{id}` | `sales.discount-policies.destroy` | `App\Http\Controllers\Api\V1\SalesPricingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices` | `sales.invoices.index` | `App\Http\Controllers\Api\V1\InvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices` | `sales.invoices.store` | `App\Http\Controllers\Api\V1\InvoiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/send-sdi-bulk` | `sales.invoices.send-sdi-bulk` | `App\Http\Controllers\Api\V1\InvoiceSdiController@sendBulk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}` | `sales.invoices.show` | `App\Http\Controllers\Api\V1\InvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, App\Http\Middleware\AuditSensitiveAccess:Invoice,VIEWED` |
| `PUT|PATCH` | `/api/v1/sales/invoices/{id}` | `sales.invoices.update` | `App\Http\Controllers\Api\V1\InvoiceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/invoices/{id}` | `sales.invoices.destroy` | `App\Http\Controllers\Api\V1\InvoiceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/{id}/convert-proforma` | `sales.invoices.convert-proforma` | `App\Http\Controllers\Api\V1\InvoicePaymentController@convertProforma` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/cross-border-readiness` | `sales.invoices.cross-border-readiness` | `App\Http\Controllers\Api\V1\ForeignTradeController@readiness` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/download-qr-bill` | `sales.invoices.download-qr-bill` | `App\Http\Controllers\Api\V1\InvoiceController@downloadQrBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, App\Http\Middleware\MarkDeprecated:/api/v1/sales/invoices/{id}/qr-bill, App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,swiss-qr-bill` |
| `POST` | `/api/v1/sales/invoices/{id}/evaluate-customs-origin` | `sales.invoices.evaluate-customs-origin` | `App\Http\Controllers\Api\V1\InvoiceCustomsOriginController@evaluate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/{id}/generate-qr-bill` | `sales.invoices.generate-qr-bill` | `App\Http\Controllers\Api\V1\InvoiceController@generateQrBill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, App\Http\Middleware\MarkDeprecated:/api/v1/sales/invoices/{id}/qr-bill` |
| `POST` | `/api/v1/sales/invoices/{id}/generate-sdi-xml` | `sales.invoices.generate-sdi-xml` | `App\Http\Controllers\Api\V1\InvoiceController@generateSdiXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,fatturapa-xml` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/payments` | `sales.invoices.payments.index` | `App\Http\Controllers\Api\V1\InvoicePaymentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/{id}/payments` | `sales.invoices.payments.store` | `App\Http\Controllers\Api\V1\InvoicePaymentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/qr-bill` | `sales.invoices.qr-bill` | `App\Http\Controllers\Api\V1\InvoiceQrBillController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,swiss-qr-bill` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/reminders` | `sales.invoices.reminders.index` | `App\Http\Controllers\Api\V1\PaymentReminderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/{id}/reminders` | `sales.invoices.reminders.store` | `App\Http\Controllers\Api\V1\PaymentReminderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/invoices/{id}/sdi-logs` | `sales.invoices.sdi-logs` | `App\Http\Controllers\Api\V1\InvoiceSdiController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/invoices/{id}/send-sdi` | `sales.invoices.send-sdi` | `App\Http\Controllers\Api\V1\InvoiceSdiController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/kpis` | `sales.kpis` | `App\Http\Controllers\Api\V1\SalesKpiController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/order-lines` | `sales.order-lines.index` | `App\Http\Controllers\Api\V1\SalesOrderLineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/orders` | `sales.orders.index` | `App\Http\Controllers\Api\V1\SalesOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders` | `sales.orders.store` | `App\Http\Controllers\Api\V1\SalesOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/orders/{id}` | `sales.orders.show` | `App\Http\Controllers\Api\V1\SalesOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/sales/orders/{id}` | `sales.orders.update` | `App\Http\Controllers\Api\V1\SalesOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/orders/{id}` | `sales.orders.destroy` | `App\Http\Controllers\Api\V1\SalesOrderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/orders/{id}/availability` | `sales.orders.availability` | `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/cancel` | `sales.orders.cancel` | `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/confirm` | `sales.orders.confirm` | `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/delivery-notes` | `sales.orders.delivery-notes.store` | `App\Http\Controllers\Api\V1\SalesOrderController@createDeliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/deposit-invoice` | `sales.orders.deposit-invoice` | `App\Http\Controllers\Api\V1\SalesOrderController@createDepositInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/invoice` | `sales.orders.invoice` | `App\Http\Controllers\Api\V1\SalesOrderController@createInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/orders/{id}/reserve` | `sales.orders.reserve` | `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@reserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/payment-imports` | `sales.payment-imports.index` | `App\Http\Controllers\Api\V1\PaymentImportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/payment-imports` | `sales.payment-imports.store` | `App\Http\Controllers\Api\V1\PaymentImportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/payment-imports/{id}` | `sales.payment-imports.show` | `App\Http\Controllers\Api\V1\PaymentImportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/payment-imports/{id}/lines/{lineId}/match` | `sales.payment-imports.lines.match` | `App\Http\Controllers\Api\V1\PaymentImportController@matchLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/pricing/price` | `sales.pricing.price` | `App\Http\Controllers\Api\V1\SalesPricingController@price` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes` | `sales.quotes.index` | `App\Http\Controllers\Api\V1\QuoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes` | `sales.quotes.store` | `App\Http\Controllers\Api\V1\QuoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/expire` | `sales.quotes.expire` | `App\Http\Controllers\Api\V1\QuoteRevisionController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}` | `sales.quotes.show` | `App\Http\Controllers\Api\V1\QuoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT|PATCH` | `/api/v1/sales/quotes/{id}` | `sales.quotes.update` | `App\Http\Controllers\Api\V1\QuoteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/quotes/{id}` | `sales.quotes.destroy` | `App\Http\Controllers\Api\V1\QuoteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/convert-to-order` | `sales.quotes.convert-to-order` | `App\Http\Controllers\Api\V1\QuoteController@convertToOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/delivery-note` | `sales.quotes.delivery-note` | `App\Http\Controllers\Api\V1\QuoteController@createDeliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/invoice` | `sales.quotes.invoice` | `App\Http\Controllers\Api\V1\QuoteController@createInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/revise` | `sales.quotes.revise` | `App\Http\Controllers\Api\V1\QuoteRevisionController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/signature` | `sales.quotes.signature` | `App\Http\Controllers\Api\V1\QuoteController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/returns` | `sales.returns.index` | `App\Http\Controllers\Api\V1\SalesReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns` | `sales.returns.store` | `App\Http\Controllers\Api\V1\SalesReturnController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/returns/{id}` | `sales.returns.show` | `App\Http\Controllers\Api\V1\SalesReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns/{id}/approve` | `sales.returns.approve` | `App\Http\Controllers\Api\V1\SalesReturnController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns/{id}/cancel` | `sales.returns.cancel` | `App\Http\Controllers\Api\V1\SalesReturnController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns/{id}/credit-note` | `sales.returns.credit-note` | `App\Http\Controllers\Api\V1\SalesReturnController@credit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns/{id}/receive` | `sales.returns.receive` | `App\Http\Controllers\Api\V1\SalesReturnController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/returns/{id}/reject` | `sales.returns.reject` | `App\Http\Controllers\Api\V1\SalesReturnController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sdi/invoices/{id}/notifications` | `sdi.invoices.notifications` | `App\Http\Controllers\Api\V1\InvoiceSdiController@logs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sdi/invoices/{id}/send` | `sdi.invoices.send` | `App\Http\Controllers\Api\V1\InvoiceSdiController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sdi/webhook` | `sdi.webhook` | `App\Http\Controllers\Api\V1\SdiWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `GET|HEAD` | `/api/v1/service-reports` | `service-reports.index` | `App\Http\Controllers\Api\V1\ServiceReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/service-reports` | `service-reports.store` | `App\Http\Controllers\Api\V1\ServiceReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/service-reports/generate-consolidated-invoice` | `service-reports.generate-consolidated-invoice` | `App\Http\Controllers\Api\V1\ServiceReportController@generateConsolidatedInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/service-reports/{id}` | `service-reports.show` | `App\Http\Controllers\Api\V1\ServiceReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PUT` | `/api/v1/service-reports/{id}` | `service-reports.update` | `App\Http\Controllers\Api\V1\ServiceReportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `PATCH` | `/api/v1/service-reports/{id}` | `service-reports.patch` | `App\Http\Controllers\Api\V1\ServiceReportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `DELETE` | `/api/v1/service-reports/{id}` | `service-reports.destroy` | `App\Http\Controllers\Api\V1\ServiceReportController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/service-reports/{id}/generate-invoice` | `service-reports.generate-invoice` | `App\Http\Controllers\Api\V1\ServiceReportController@generateInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/service-reports/{id}/pdf` | `service-reports.pdf` | `App\Http\Controllers\Api\V1\ServiceReportController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/service-reports/{id}/sign` | `service-reports.sign` | `App\Http\Controllers\Api\V1\ServiceReportController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `POST` | `/api/v1/service-reports/{id}/upload-photo` | `service-reports.upload-photo` | `App\Http\Controllers\Api\V1\ServiceReportController@uploadPhoto` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service` |
| `GET|HEAD` | `/api/v1/settings/branches` | `settings.branches` | `App\Http\Controllers\Api\V1\SettingsController@branches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/document-quota` | `settings.document-quota` | `App\Http\Controllers\Api\V1\DocumentQuotaController@usage` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/settings/document-templates` | `settings.document-templates.index` | `App\Http\Controllers\Api\V1\DocumentTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT` | `/api/v1/settings/document-templates/{type}` | `settings.document-templates.update` | `App\Http\Controllers\Api\V1\DocumentTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `DELETE` | `/api/v1/settings/document-templates/{type}` | `settings.document-templates.destroy` | `App\Http\Controllers\Api\V1\DocumentTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/settings/exchange-rates/sync` | `settings.exchange-rates.sync` | `App\Http\Controllers\Api\V1\SettingsController@syncExchangeRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\EnsurePlatformAdmin` |
| `GET|HEAD` | `/api/v1/settings/preferences` | `settings.preferences` | `App\Http\Controllers\Api\V1\TenantPreferencesController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/settings/preferences/{group}` | `settings.preferences.update` | `App\Http\Controllers\Api\V1\TenantPreferencesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/breaches` | `settings.privacy.breaches.index` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@breaches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches` | `settings.privacy.breaches.store` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeBreach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/breaches/{id}` | `settings.privacy.breaches.show` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@showBreach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches/{id}/close` | `settings.privacy.breaches.close` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@closeBreach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches/{id}/contain` | `settings.privacy.breaches.contain` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@containBreach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches/{id}/notification-not-required` | `settings.privacy.breaches.notification-not-required` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@notificationNotRequired` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches/{id}/notify-authority` | `settings.privacy.breaches.notify-authority` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@notifyAuthority` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/breaches/{id}/notify-subjects` | `settings.privacy.breaches.notify-subjects` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@notifySubjects` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/data-map` | `settings.privacy.data-map` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@dataMap` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/data-subject-requests` | `settings.privacy.dsr.index` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@dataSubjectRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests` | `settings.privacy.dsr.store` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeDataSubjectRequest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/data-subject-requests/{id}` | `settings.privacy.dsr.show` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@showRequest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/complete` | `settings.privacy.dsr.complete` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/execute-erasure` | `settings.privacy.dsr.execute-erasure` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@executeErasure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports` |
| `GET|HEAD` | `/api/v1/settings/privacy/data-subject-requests/{id}/export` | `settings.privacy.dsr.export` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\AuditSensitiveAccess:DataSubjectRequest,EXPORTED,dsar` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/extend` | `settings.privacy.dsr.extend` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@extend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/reject` | `settings.privacy.dsr.reject` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/start` | `settings.privacy.dsr.start` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/data-subject-requests/{id}/verify-identity` | `settings.privacy.dsr.verify-identity` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@verifyIdentity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/portability/{subjectType}/{subjectId}` | `settings.privacy.portability.export` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@exportSubjectDossier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system, App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports, App\Http\Middleware\AuditSensitiveAccess:DataSubjectDossier,EXPORTED,portability,subjectId` |
| `GET|HEAD` | `/api/v1/settings/privacy/processing-activities` | `settings.privacy.processing-activities.index` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@processingActivities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/processing-activities` | `settings.privacy.processing-activities.store` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeProcessingActivity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/retention-policies` | `settings.privacy.retention-policies.index` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionPolicies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/privacy/retention-policies/{entryKey}` | `settings.privacy.retention-policies.save` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@savePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/privacy/retention-policies/{entryKey}` | `settings.privacy.retention-policies.destroy` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@deletePolicy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/retention-runs` | `settings.privacy.retention-runs.index` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/retention-runs` | `settings.privacy.retention-runs.store` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@runRetention` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/retention-suggestions` | `settings.privacy.retention-suggestions.index` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionSuggestions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/retention-suggestions/{entryKey}/adopt` | `settings.privacy.retention-suggestions.adopt` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@adoptSuggestion` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/sensitive-access-logs` | `settings.privacy.sensitive-access-logs.index` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@sensitiveAccessLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/settings` | `settings.privacy.settings.show` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/privacy/settings` | `settings.privacy.settings.update` | `App\Http\Controllers\Api\V1\PrivacyOperationsController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/privacy/subprocessors` | `settings.privacy.subprocessors.index` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@subprocessors` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/privacy/subprocessors` | `settings.privacy.subprocessors.store` | `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeSubprocessor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/tenant` | `settings.tenant` | `App\Http\Controllers\Api\V1\SettingsController@tenant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/settings/tenant` | `settings.tenant.update` | `App\Http\Controllers\Api\V1\SettingsController@updateTenant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/users` | `settings.users` | `App\Http\Controllers\Api\V1\SettingsController@users` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/subscriptions` | `subscriptions.index` | `App\Http\Controllers\Api\V1\SubscriptionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/subscriptions` | `subscriptions.store` | `App\Http\Controllers\Api\V1\SubscriptionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `GET|HEAD` | `/api/v1/subscriptions/{id}` | `subscriptions.show` | `App\Http\Controllers\Api\V1\SubscriptionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `PUT|PATCH` | `/api/v1/subscriptions/{id}` | `subscriptions.update` | `App\Http\Controllers\Api\V1\SubscriptionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `DELETE` | `/api/v1/subscriptions/{id}` | `subscriptions.destroy` | `App\Http\Controllers\Api\V1\SubscriptionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/subscriptions/{id}/bill` | `subscriptions.bill` | `App\Http\Controllers\Api\V1\SubscriptionController@bill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/subscriptions/{id}/cancel` | `subscriptions.cancel` | `App\Http\Controllers\Api\V1\SubscriptionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/subscriptions/{id}/pause` | `subscriptions.pause` | `App\Http\Controllers\Api\V1\SubscriptionController@pause` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/subscriptions/{id}/resume` | `subscriptions.resume` | `App\Http\Controllers\Api\V1\SubscriptionController@resume` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `GET|HEAD` | `/api/v1/subscriptions/{id}/runs` | `subscriptions.runs` | `App\Http\Controllers\Api\V1\SubscriptionController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions, App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts` |
| `POST` | `/api/v1/swiss-qr-bill/generate-pdf` | `swiss-qr-bill.generate-pdf` | `App\Http\Controllers\Api\V1\SwissQrBillController@generatePdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/swiss-qr-bill/parse` | `swiss-qr-bill.parse` | `App\Http\Controllers\Api\V1\SwissQrBillController@parse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/swiss-qr-bill/validate-reference` | `swiss-qr-bill.validate-reference` | `App\Http\Controllers\Api\V1\SwissQrBillController@validateReference` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/tenant/branding` | `tenant.branding` | `App\Http\Controllers\Api\V1\TenantBrandingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PATCH` | `/api/v1/tenant/branding` | `tenant.branding.update` | `App\Http\Controllers\Api\V1\TenantBrandingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/time-attendance/clock-in` | `time-attendance.clock-in` | `App\Http\Controllers\Api\V1\TimeAttendanceController@clockIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events` |
| `POST` | `/api/v1/time-attendance/clock-out` | `time-attendance.clock-out` | `App\Http\Controllers\Api\V1\TimeAttendanceController@clockOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events` |
| `GET|HEAD` | `/api/v1/time-attendance/compliance-check` | `time-attendance.compliance-check` | `App\Http\Controllers\Api\V1\TimeAttendanceController@complianceCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events` |
| `GET|HEAD` | `/api/v1/time-attendance/entries` | `time-attendance.entries` | `App\Http\Controllers\Api\V1\TimeAttendanceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events` |
| `GET|HEAD` | `/api/v1/time-attendance/monthly-report` | `time-attendance.monthly-report` | `App\Http\Controllers\Api\V1\TimeAttendanceController@monthlyReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events` |
| `POST` | `/api/v1/translations` | `translations.storeOrUpdate` | `App\Http\Controllers\Api\TranslationController@storeOrUpdate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/translations/{locale}` | `translations.index` | `App\Http\Controllers\Api\TranslationController@index` | `api` |
| `POST` | `/api/v1/treasury/import-camt` | `treasury.import-camt` | `App\Http\Controllers\Api\V1\TreasuryController@importCamt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury, App\Http\Middleware\MarkDeprecated:/api/v1/sales/payment-imports` |
| `POST` | `/api/v1/treasury/import-cbi` | `treasury.import-cbi` | `App\Http\Controllers\Api\V1\TreasuryController@importCbi` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/treasury/reconciliation/auto-match` | `treasury.reconciliation.auto-match` | `App\Http\Controllers\Api\V1\TreasuryController@autoMatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/treasury/transactions` | `treasury.transactions` | `App\Http\Controllers\Api\V1\TreasuryController@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/user/preferences` | `user.preferences` | `App\Http\Controllers\Api\V1\UserPreferencesController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PATCH` | `/api/v1/user/preferences` | `user.preferences.update` | `App\Http\Controllers\Api\V1\UserPreferencesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/webhooks/sdi` | `webhooks.sdi` | `App\Http\Controllers\Api\V1\SdiWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `POST` | `/api/v1/webhooks/sdi/incoming-invoice` | `webhooks.sdi.incoming-invoice` | `App\Http\Controllers\Api\V1\IncomingInvoiceWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/accounting/chart-of-accounts`

- **Route Name**: `accounting.chart-of-accounts`
- **Action**: `App\Http\Controllers\Api\V1\AccountingController@chartOfAccounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`, `App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/accounts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $accounts, message: 'Chart of accounts retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/ledger-entries`

- **Route Name**: `accounting.ledger-entries`
- **Action**: `App\Http\Controllers\Api\V1\AccountingController@ledgerEntries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`, `App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/journals`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $entries, message: 'General ledger entries retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/ledger-entries`

- **Route Name**: `accounting.ledger-entries.store`
- **Action**: `App\Http\Controllers\Api\V1\AccountingController@storeLedgerEntry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`, `App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/journals`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `entry_number`: `['required', 'string', 'max:50', Rule::unique('journal_entries', 'entry_number')->where('tenant_id', $tenantId)]`
  - `date`: `['required', 'date']`
  - `description`: `['required', 'string']`
  - `lines`: `['required', 'array', 'min:2']`
  - `lines.*.account_id`: `['required', 'uuid', $this->tenantExists('chart_of_accounts')]`
  - `lines.*.debit`: `['required', 'numeric', 'min:0']`
  - `lines.*.credit`: `['required', 'numeric', 'min:0']`
  - `lines.*.description`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\GeneralLedger\Http\Resources\JournalEntryResource`
  - `id`: `(string) $this->id`
  - `tenant_id`: `(string) $this->tenant_id`
  - `fiscal_period_id`: `(string) $this->fiscal_period_id`
  - `batch_id`: `$this->batch_id ? (string) $this->batch_id : null`
  - `entry_number`: `$this->entry_number`
  - `journal_number`: `$this->journal_number`
  - `fiscal_year_id`: `$this->fiscal_year_id`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `document_date`: `$this->document_date?->toDateString()`
  - `ledger_type`: `$this->ledger_type`
  - `journal_type`: `$this->journal_type`
  - `description`: `$this->description`
  - `source_document_type`: `$this->source_document_type`
  - `source_document_id`: `$this->source_document_id ? (string) $this->source_document_id : null`
  - `status`: `$this->status`
  - `total_amount`: `(string) ($this->total_amount ?? '0.0000')`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id ? (string) $this->reversal_journal_entry_id : null`
  - `auto_reverse_on`: `LedgerDateFormat::day($this->resource->getAttribute('auto_reverse_on'))`
  - `created_by`: `$this->resource->getAttribute('created_by')`
  - `submitted_by`: `$this->resource->getAttribute('submitted_by')`
  - `submitted_at`: `LedgerDateFormat::instant($this->resource->getAttribute('submitted_at'))`
  - `approved_by`: `$this->resource->getAttribute('approved_by')`
  - `approved_at`: `LedgerDateFormat::instant($this->resource->getAttribute('approved_at'))`
  - `rejected_by`: `$this->resource->getAttribute('rejected_by')`
  - `rejected_at`: `LedgerDateFormat::instant($this->resource->getAttribute('rejected_at'))`
  - `rejection_reason`: `$this->resource->getAttribute('rejection_reason')`
  - `recurring_journal_id`: `$this->resource->getAttribute('recurring_journal_id')`
  - `fiduciary_verified`: `(bool) ($this->resource->getAttribute('fiduciary_verified') ?? false)`
  - `fiduciary_verified_at`: `LedgerDateFormat::instant($this->resource->getAttribute('fiduciary_verified_at'))`
  - `fiduciary_verified_by`: `$this->resource->getAttribute('fiduciary_verified_by')`
  - `fiduciary_verification_note`: `$this->resource->getAttribute('fiduciary_verification_note')`
  - `open_notes_count`: `$this->whenCounted('fiduciaryNotes')`
  - `lines`: `JournalLineResource::collection($this->whenLoaded('lines'))`
  - **Nested Resource `Modules\GeneralLedger\Http\Resources\JournalLineResource`**:
    - `id`: `(string) $this->id`
    - `line_number`: `(int) $this->line_number`
    - `account_id`: `(string) $this->account_id`
    - `cost_center_id`: `$this->cost_center_id ? (string) $this->cost_center_id : null`
    - `profit_center_id`: `$this->profit_center_id ? (string) $this->profit_center_id : null`
    - `project_id`: `$this->project_id ? (string) $this->project_id : null`
    - `partner_type`: `$this->partner_type`
    - `partner_id`: `$this->partner_id ? (string) $this->partner_id : null`
    - `description`: `$this->description`
    - `debit_amount`: `(float) $this->debit_amount`
    - `credit_amount`: `(float) $this->credit_amount`
    - `currency`: `$this->currency`
    - `exchange_rate`: `(float) $this->exchange_rate`
    - `amount_in_functional_currency`: `(float) $this->amount_in_functional_currency`
    - `functional_debit`: `$this->functional_debit !== null ? (float) $this->functional_debit : null`
    - `functional_credit`: `$this->functional_credit !== null ? (float) $this->functional_credit : null`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$ledger->isBalanced($journalLines))`
  - Branch: `catch (InvalidArgumentException)`
  - Branch: `catch (FiscalPeriodException|LedgerPostingException)`
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/vat-settlements`

- **Route Name**: `accounting.vat-settlements`
- **Action**: `App\Http\Controllers\Api\V1\AccountingController@vatSettlements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`, `App\Http\Middleware\MarkDeprecated:/api/v1/general-ledger/tax-settlements`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $settlements, message: 'VAT settlements retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/tenants/{id}/document-quota`

- **Route Name**: `admin.tenants.document-quota`
- **Action**: `App\Http\Controllers\Api\V1\DocumentQuotaController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_quota_points`: `['present', 'nullable', 'numeric', 'min:0', 'max:99999999']`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse($quota->usage($tenant), 'Document quota saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/alerts`

- **Route Name**: `alerts.index`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `15`)
  - `search` (default: `''`)
  - `severity` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/alerts`

- **Route Name**: `alerts.store`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Operations\StoreAlertRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:255']`
    - `message`: `['nullable', 'string', 'max:2000']`
    - `severity`: `['sometimes', Rule::in(['info', 'warning', 'critical'])]`
    - `alertable_type`: `['nullable', 'required_with:alertable_id', Rule::in(array_keys(Alert::TARGET_TYPES))]`
    - `alertable_id`: `['nullable', 'required_with:alertable_type', 'uuid']`
    - `starts_at`: `['nullable', 'date']`
    - `ends_at`: `['nullable', 'date', 'after:starts_at']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/alerts/active`

- **Route Name**: `alerts.active`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@active`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `alertable_type`
  - `alertable_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($targetClass !== null && $request->filled('alertable_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/alerts/{id}`

- **Route Name**: `alerts.show`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/alerts/{id}`

- **Route Name**: `alerts.update`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Operations\StoreAlertRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:255']`
    - `message`: `['nullable', 'string', 'max:2000']`
    - `severity`: `['sometimes', Rule::in(['info', 'warning', 'critical'])]`
    - `alertable_type`: `['nullable', 'required_with:alertable_id', Rule::in(array_keys(Alert::TARGET_TYPES))]`
    - `alertable_id`: `['nullable', 'required_with:alertable_type', 'uuid']`
    - `starts_at`: `['nullable', 'date']`
    - `ends_at`: `['nullable', 'date', 'after:starts_at']`
    - `is_active`: `['nullable', 'boolean']`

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

### `DELETE /api/v1/alerts/{id}`

- **Route Name**: `alerts.destroy`
- **Action**: `App\Http\Controllers\Api\V1\AlertController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/appointments`

- **Route Name**: `appointments.index`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `technician_id`
  - `contact_id`
  - `ticket_id`
  - `status_id`
  - `date`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Appointment::class`
- **Eager Loading (`with`/`load`)**: `['contact', 'ticket', 'attendees.user', 'status']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('technician_id'))`
  - Branch: `if ($request->filled('contact_id'))`
  - Branch: `if ($request->filled('ticket_id'))`
  - Branch: `if ($request->filled('status_id'))`
  - Branch: `if ($request->filled('date'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/appointments`

- **Route Name**: `appointments.store`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\StoreAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `status_id`: `['nullable', 'uuid', $this->tenantExists('lookup_items')]`
    - `title`: `['required', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `all_day`: `['nullable', 'boolean']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `estimated_travel_minutes`: `['nullable', 'integer', 'min:0', 'max:1440']`
    - `estimated_duration_minutes`: `['nullable', 'integer', 'min:1']`
    - `technician_notes`: `['nullable', 'string']`
    - `customer_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `allow_conflicts`: `['nullable', 'boolean']`
    - `attendees`: `['nullable', 'array']`
    - `attendees.*.user_id`: `['required_with:attendees', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `attendees.*.role`: `['nullable', 'string', Rule::in(['lead', 'technician', 'assistant'])]`
    - `attendees.*.is_organizer`: `['nullable', 'boolean']`
    - `attendees.*.status`: `['nullable', 'string', Rule::in(['accepted', 'pending', 'declined'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Appointment::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/appointments/calendar`

- **Route Name**: `appointments.calendar`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@calendar`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `start`
  - `end`
  - `technician_id`
  - `contact_id`
  - `status_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\CalendarQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `start`: `['required', 'date']`
    - `end`: `['required', 'date', 'after:start']`
    - `technician_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `status_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Appointment::class`
- **Service / Action Calls**: `$this->schedulingService->getCalendarEvents()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/appointments/check-conflicts`

- **Route Name**: `appointments.check-conflicts`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@checkConflicts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `starts_at`
  - `ends_at`
  - `user_ids`
  - `ignore_appointment_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\ConflictCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `user_ids`: `['required', 'array', 'min:1']`
    - `user_ids.*`: `['required', 'uuid']`
    - `ignore_appointment_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Appointment::class`
- **Service / Action Calls**: `$this->conflictService->detectConflicts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/appointments/{id}`

- **Route Name**: `appointments.show`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $appointment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/appointments/{id}`

- **Route Name**: `appointments.update`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\UpdateAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['sometimes', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `status_id`: `['sometimes', 'uuid', $this->tenantExists('lookup_items')]`
    - `title`: `['sometimes', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `starts_at`: `['sometimes', 'date']`
    - `ends_at`: `['sometimes', 'date', 'after:starts_at']`
    - `all_day`: `['nullable', 'boolean']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `estimated_travel_minutes`: `['nullable', 'integer', 'min:0', 'max:1440']`
    - `estimated_duration_minutes`: `['nullable', 'integer', 'min:1']`
    - `technician_notes`: `['nullable', 'string']`
    - `customer_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `allow_conflicts`: `['nullable', 'boolean']`
    - `attendees`: `['nullable', 'array']`
    - `attendees.*.user_id`: `['required_with:attendees', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `attendees.*.role`: `['nullable', 'string', Rule::in(['lead', 'technician', 'assistant'])]`
    - `attendees.*.is_organizer`: `['nullable', 'boolean']`
    - `attendees.*.status`: `['nullable', 'string', Rule::in(['accepted', 'pending', 'declined'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $appointment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/appointments/{id}`

- **Route Name**: `appointments.patch`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\UpdateAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['sometimes', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `status_id`: `['sometimes', 'uuid', $this->tenantExists('lookup_items')]`
    - `title`: `['sometimes', 'string', 'max:255']`
    - `description`: `['nullable', 'string']`
    - `starts_at`: `['sometimes', 'date']`
    - `ends_at`: `['sometimes', 'date', 'after:starts_at']`
    - `all_day`: `['nullable', 'boolean']`
    - `address`: `['nullable', 'string', 'max:255']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `estimated_travel_minutes`: `['nullable', 'integer', 'min:0', 'max:1440']`
    - `estimated_duration_minutes`: `['nullable', 'integer', 'min:1']`
    - `technician_notes`: `['nullable', 'string']`
    - `customer_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `allow_conflicts`: `['nullable', 'boolean']`
    - `attendees`: `['nullable', 'array']`
    - `attendees.*.user_id`: `['required_with:attendees', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `attendees.*.role`: `['nullable', 'string', Rule::in(['lead', 'technician', 'assistant'])]`
    - `attendees.*.is_organizer`: `['nullable', 'boolean']`
    - `attendees.*.status`: `['nullable', 'string', Rule::in(['accepted', 'pending', 'declined'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $appointment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/appointments/{id}`

- **Route Name**: `appointments.destroy`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Appointment deleted successfully.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $appointment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/appointments/{id}/cancel`

- **Route Name**: `appointments.cancel`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Appointments\CancelAppointmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\AppointmentResource`
  - `id`: `$this->id`
  - `appointment_number`: `$this->appointment_number`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->status->translations->firstWhere('locale', 'en')?->label ?? $this->status->code])`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'priority' => $this->ticket->priority, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`
  - `all_day`: `$this->all_day`
  - `address`: `$this->address`
  - `latitude`: `$this->latitude`
  - `longitude`: `$this->longitude`
  - `estimated_travel_minutes`: `$this->estimated_travel_minutes`
  - `estimated_duration_minutes`: `$this->estimated_duration_minutes`
  - `technician_notes`: `$this->technician_notes`
  - `customer_notes`: `$this->customer_notes`
  - `is_portal_visible`: `$this->is_portal_visible`
  - `reminder_sent_at`: `$this->reminder_sent_at?->toIso8601String()`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `attendees`: `AppointmentAttendeeResource::collection($this->whenLoaded('attendees'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\AppointmentAttendeeResource`**:
    - `id`: `$this->id`
    - `user_id`: `$this->user_id`
    - `role`: `$this->role`
    - `is_organizer`: `$this->is_organizer`
    - `status`: `$this->status`
    - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $appointment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/appointments/{id}/convert-to-service-report`

- **Route Name**: `appointments.convert-to-service-report`
- **Action**: `App\Http\Controllers\Api\V1\AppointmentController@convertToServiceReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'convert', $appointment`
- **Eager Loading (`with`/`load`)**: `['lines', 'technician', 'contact', 'status']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attachments`

- **Route Name**: `attachments.index`
- **Action**: `App\Http\Controllers\Api\V1\AttachmentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `attachable_type`
  - `attachable_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `attachable_type`: `['required', 'in:' . implode(',', array_keys(Attachment::TARGET_TYPES))]`
  - `attachable_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/attachments`

- **Route Name**: `attachments.store`
- **Action**: `App\Http\Controllers\Api\V1\AttachmentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Documents\StoreAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `attachable_type`: `['required', Rule::in(array_keys(Attachment::TARGET_TYPES))]`
    - `attachable_id`: `['required', 'uuid']`
    - `file`: `['required', 'file', 'max:25600', 'mimes:pdf,jpg,jpeg,png,gif,doc,docx,xls,xlsx,csv,txt,xml,zip']`
  - **Messaggi Custom**: `file.mimes => __('documents.file_types')`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/attachments/{id}`

- **Route Name**: `attachments.destroy`
- **Action**: `App\Http\Controllers\Api\V1\AttachmentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('documents.messages.attachment_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (DmsDocumentVersion::query()->where('attachment_id', $attachment->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/attachments/{id}/download`

- **Route Name**: `attachments.download`
- **Action**: `App\Http\Controllers\Api\V1\AttachmentController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->recordAccess->authorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/audit-logs`

- **Route Name**: `audit-logs.index`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\ListAuditLogsRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `event_type`: `['sometimes', 'nullable']`
    - `event_type.*`: `['string', 'in:' . implode(',', AuditEventType::values())]`
    - `auditable_type`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `auditable_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `actor_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `ip_address`: `['sometimes', 'nullable', 'string', 'max:45']`
    - `changed_field`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `date_from`: `['sometimes', 'nullable', 'date']`
    - `date_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:date_from']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditLogResource`
  - `id`: `$this->id`
  - `sequence_number`: `$this->sequence_number`
  - `event_type`: `$this->event_type`
  - `auditable_type`: `$this->auditable_type`
  - `auditable_id`: `$this->auditable_id`
  - `actor`: `['type' => $this->actor_type, 'id' => $this->actor_id, 'email' => $this->actor_email, 'role' => $this->actor_role]`
  - `ip_address`: `$this->ip_address`
  - `route_name`: `$this->route_name`
  - `request_id`: `$this->request_id`
  - `changed_fields`: `$this->changed_fields ?? []`
  - `context_metadata`: `$this->context_metadata`
  - `occurred_at`: `$crypto->normaliseTimestamp($this->occurred_at)`
  - `worm_sealed`: `$this->relationLoaded('wormEntry') ? $this->wormEntry !== null : null`
  - `has_payload`: `$this->old_values_encrypted !== null || $this->new_values_encrypted !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/audit-logs/entity/{type}/{id}`

- **Route Name**: `audit-logs.entity`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@entity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.view`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Audit\AuditLogResource`
  - `id`: `$this->id`
  - `sequence_number`: `$this->sequence_number`
  - `event_type`: `$this->event_type`
  - `auditable_type`: `$this->auditable_type`
  - `auditable_id`: `$this->auditable_id`
  - `actor`: `['type' => $this->actor_type, 'id' => $this->actor_id, 'email' => $this->actor_email, 'role' => $this->actor_role]`
  - `ip_address`: `$this->ip_address`
  - `route_name`: `$this->route_name`
  - `request_id`: `$this->request_id`
  - `changed_fields`: `$this->changed_fields ?? []`
  - `context_metadata`: `$this->context_metadata`
  - `occurred_at`: `$crypto->normaliseTimestamp($this->occurred_at)`
  - `worm_sealed`: `$this->relationLoaded('wormEntry') ? $this->wormEntry !== null : null`
  - `has_payload`: `$this->old_values_encrypted !== null || $this->new_values_encrypted !== null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->timeline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/audit-logs/export`

- **Route Name**: `audit-logs.export`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@export`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.export`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\ListAuditLogsRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `event_type`: `['sometimes', 'nullable']`
    - `event_type.*`: `['string', 'in:' . implode(',', AuditEventType::values())]`
    - `auditable_type`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `auditable_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `actor_id`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `ip_address`: `['sometimes', 'nullable', 'string', 'max:45']`
    - `changed_field`: `['sometimes', 'nullable', 'string', 'max:255']`
    - `date_from`: `['sometimes', 'nullable', 'date']`
    - `date_to`: `['sometimes', 'nullable', 'date', 'after_or_equal:date_from']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:200']`
    - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->filtered()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/audit-logs/verify-integrity`

- **Route Name**: `audit-logs.verify`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:20,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.verify`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from_sequence`
  - `to_sequence`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\VerifyAuditIntegrityRequest`
  - `authorize()`: `return $this->user() instanceof User;`
  - **Regole**:
    - `from_sequence`: `['sometimes', 'nullable', 'integer', 'min:1']`
    - `to_sequence`: `['sometimes', 'nullable', 'integer', 'min:1', 'gte:from_sequence']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($certificate, $certificate['isValid'] ? 'The audit chain is intact' : 'The audit chain is broken')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/audit-logs/worm-batches`

- **Route Name**: `audit-logs.worm-batches.index`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@wormBatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Audit\AuditWormBatchResource`
  - `id`: `$this->id`
  - `from_sequence`: `$this->from_sequence`
  - `to_sequence`: `$this->to_sequence`
  - `record_count`: `$this->record_count`
  - `merkle_root_hash`: `$this->merkle_root_hash`
  - `storage_disk`: `$this->storage_disk`
  - `storage_path`: `$this->storage_path`
  - `manifest_path`: `$this->manifest_path`
  - `retention_until`: `$this->retention_until->toIso8601String()`
  - `sealed_at`: `$this->sealed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/audit-logs/worm-batches/seal`

- **Route Name**: `audit-logs.worm-batches.seal`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@seal`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.worm.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\SealWormBatchRequest`
  - `authorize()`: `return $this->user() instanceof User;`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Audit\AuditWormBatchResource`
  - `id`: `$this->id`
  - `from_sequence`: `$this->from_sequence`
  - `to_sequence`: `$this->to_sequence`
  - `record_count`: `$this->record_count`
  - `merkle_root_hash`: `$this->merkle_root_hash`
  - `storage_disk`: `$this->storage_disk`
  - `storage_path`: `$this->storage_path`
  - `manifest_path`: `$this->manifest_path`
  - `retention_until`: `$this->retention_until->toIso8601String()`
  - `sealed_at`: `$this->sealed_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/audit-logs/{id}`

- **Route Name**: `audit-logs.show`
- **Action**: `App\Http\Controllers\Api\V1\AuditLogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`, `App\Http\Middleware\EnsureAuditPermission:audit.view`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Audit\AuditLogDetailResource`
  - `__raw__`: `array_merge(parent::toArray($request), ['user_agent' => $this->user_agent, 'old_values' => $this->values['old'], 'new_values' => $this->values['new'], 'proof' => ['sequence_number' => $this->sequence_number, 'previous_hash' => $this->previous_hash, 'current_hash' => $this->current_hash, 'hmac_signature' => $this->hmac_signature, 'request_id' => $this->request_id, 'worm_batch' => $this->batch === null ? null : (new AuditWormBatchResource($this->batch))->toArray($request)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->find()`, `$this->reader->wormBatchOf()`, `$this->reader->inspect()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($log === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/audit/offline-batches`

- **Route Name**: `audit.offline-batches.store`
- **Action**: `App\Http\Controllers\Api\V1\OfflineAuditBatchController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:audit_trail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Audit\StoreOfflineAuditBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `device_id`: `['required', 'string', 'max:128']`
    - `batch_id`: `['sometimes', 'nullable', 'string', 'max:128']`
    - `origin`: `['required', 'string', 'max:40']`
    - `entries`: `['required', 'array', 'min:1', 'max:500']`
    - `entries.*.sequence_number`: `['required', 'integer', 'min:1']`
    - `entries.*.previous_hash`: `['required', 'string', 'size:64', 'regex:/^[0-9a-fA-F]{64}$/']`
    - `entries.*.payload_hash`: `['required', 'string', 'size:64', 'regex:/^[0-9a-fA-F]{64}$/']`
    - `entries.*.record_hash`: `['required', 'string', 'size:64', 'regex:/^[0-9a-fA-F]{64}$/']`
    - `entries.*.occurred_at`: `['required', 'string', 'max:40']`
    - `entries.*.entity_type`: `['required', 'string', 'max:191']`
    - `entries.*.entity_id`: `['sometimes', 'nullable', 'string', 'max:191']`
    - `entries.*.action`: `['required', 'string', 'max:80']`
    - `entries.*.payload`: `['sometimes', 'nullable']`
    - `entries.*.payload_json`: `['sometimes', 'nullable', 'string']`
    - `entries.*.metadata`: `['sometimes', 'nullable']`
    - `entries.*.metadata_json`: `['sometimes', 'nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['batch_id' => is_string($batchId) ? $batchId : null, 'received_at' => Carbon::now('UTC')->toIso8601String(), 'entries' => $acks])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/automotive/inspections/due-list`

- **Route Name**: `automotive.inspections.due-list`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@inspectionsDueList`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $inspections, message: 'Inspections due list')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/automotive/inspections/{id}/complete`

- **Route Name**: `automotive.inspections.complete`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@completeInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Automotive\CompleteInspectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `result`: `['required', 'in:passed,failed,conditional']`
    - `certificate_number`: `['nullable', 'string']`
    - `inspector_notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(message: 'Inspection completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/automotive/tire-hotel/check-in`

- **Route Name**: `automotive.tire-hotel.check-in`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@tireHotelCheckIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Automotive\TireHotelCheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vehicle_id`: `['required', 'uuid', $this->ofTenant('vehicles')]`
    - `season`: `['required', 'in:summer,winter,all_season']`
    - `brand`: `['required', 'string']`
    - `model`: `['nullable', 'string']`
    - `size`: `['required', 'string']`
    - `dot`: `['nullable', 'string']`
    - `front_left_tread_mm`: `['required', 'numeric', 'between:0,15']`
    - `front_right_tread_mm`: `['required', 'numeric', 'between:0,15']`
    - `rear_left_tread_mm`: `['required', 'numeric', 'between:0,15']`
    - `rear_right_tread_mm`: `['required', 'numeric', 'between:0,15']`
    - `warehouse_shelf_location`: `['required', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $record->id, 'status' => 'stored'], message: 'Tire set checked into hotel', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/automotive/tire-hotel/seasonal-switch-plan`

- **Route Name**: `automotive.tire-hotel.seasonal-switch-plan`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@seasonalSwitchPlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $plan, message: 'Seasonal switch plan generated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'vehicle'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/automotive/tire-hotel/{id}/check-out`

- **Route Name**: `automotive.tire-hotel.check-out`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@tireHotelCheckOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Tire set checked out and fitted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/automotive/vehicles`

- **Route Name**: `automotive.vehicles`
- **Action**: `App\Http\Controllers\Api\V1\AutomotiveController@vehicles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $vehicles, message: 'Vehicles retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/brands`

- **Route Name**: `catalog.brands.index`
- **Action**: `App\Http\Controllers\Api\V1\ProductBrandController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/brands`

- **Route Name**: `catalog.brands.store`
- **Action**: `App\Http\Controllers\Api\V1\ProductBrandController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreProductBrandRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('product_brands', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/brands/{id}`

- **Route Name**: `catalog.brands.show`
- **Action**: `App\Http\Controllers\Api\V1\ProductBrandController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/catalog/brands/{id}`

- **Route Name**: `catalog.brands.update`
- **Action**: `App\Http\Controllers\Api\V1\ProductBrandController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreProductBrandRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('product_brands', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`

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

### `DELETE /api/v1/catalog/brands/{id}`

- **Route Name**: `catalog.brands.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ProductBrandController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/catalog/categories`

- **Route Name**: `catalog.categories.index`
- **Action**: `App\Http\Controllers\Api\V1\ProductCategoryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/categories`

- **Route Name**: `catalog.categories.store`
- **Action**: `App\Http\Controllers\Api\V1\ProductCategoryController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreProductCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('product_categories', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `parent_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id')), Rule::notIn([$ignore])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/categories/{id}`

- **Route Name**: `catalog.categories.show`
- **Action**: `App\Http\Controllers\Api\V1\ProductCategoryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/catalog/categories/{id}`

- **Route Name**: `catalog.categories.update`
- **Action**: `App\Http\Controllers\Api\V1\ProductCategoryController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreProductCategoryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('product_categories', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `parent_id`: `['nullable', 'uuid', Rule::exists('product_categories', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id')), Rule::notIn([$ignore])]`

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

### `DELETE /api/v1/catalog/categories/{id}`

- **Route Name**: `catalog.categories.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ProductCategoryController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/catalog/customs-taric-codes`

- **Route Name**: `catalog.customs-taric-codes.index`
- **Action**: `App\Http\Controllers\Api\V1\CustomsTaricCodeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `15`)
  - `search`
  - `level`
  - `is_active`
  - `valid_on`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CustomsTaricCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `level`: `$this->level->value`
  - `chapter`: `$this->chapter`
  - `description`: `$this->description`
  - `supplementary_unit`: `$this->supplementary_unit`
  - `duty_rate_notes`: `$this->duty_rate_notes`
  - `is_active`: `(bool) $this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `duty_specific_amount`: `$this->duty_specific_amount`
  - `duty_specific_currency`: `$this->duty_specific_currency`
  - `duty_specific_unit`: `$this->duty_specific_unit`
  - `measures`: `$this->measures_json ?? []`
  - `source`: `$this->source`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (is_string($request->query('search')) && trim($request->query('search')) !== '')`
  - Branch: `if (is_string($request->query('level')) && $request->query('level') !== '')`
  - Branch: `if ($request->has('is_active'))`
  - Branch: `if (is_string($request->query('valid_on')) && preg_match('/^\d{4}-\d{2}-\d{2}$/', $request->query('valid_on')) === 1)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/customs-taric-codes`

- **Route Name**: `catalog.customs-taric-codes.store`
- **Action**: `App\Http\Controllers\Api\V1\CustomsTaricCodeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\StoreCustomsTaricCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'regex:/^\d{6}(\d{2}(\d{2})?)?$/', Rule::unique('customs_taric_codes', 'code')->ignore($this->route('id'))]`
    - `level`: `['sometimes', Rule::enum(TaricCodeLevel::class)]`
    - `chapter`: `['sometimes', 'string', 'size:2', 'regex:/^\d{2}$/']`
    - `description`: `[$presence, 'array']`
    - `description.*`: `['nullable', 'string']`
    - `supplementary_unit`: `['nullable', 'string', 'max:255']`
    - `duty_rate_notes`: `['nullable', 'string']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `duty_specific_amount`: `['nullable', 'numeric', 'min:0']`
    - `duty_specific_currency`: `['nullable', 'string', 'size:3', 'required_with:duty_specific_amount']`
    - `duty_specific_unit`: `['nullable', 'string', 'max:20']`
    - `measures`: `['nullable', 'array']`
    - `measures.*.type`: `['required_with:measures', 'string', 'max:60']`
    - `measures.*.geographical_area`: `['nullable', 'string', 'max:20']`
    - `measures.*.rate_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `measures.*.valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `measures.*.valid_to`: `['nullable', 'date_format:Y-m-d']`
    - `measures.*.legal_base`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CustomsTaricCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `level`: `$this->level->value`
  - `chapter`: `$this->chapter`
  - `description`: `$this->description`
  - `supplementary_unit`: `$this->supplementary_unit`
  - `duty_rate_notes`: `$this->duty_rate_notes`
  - `is_active`: `(bool) $this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `duty_specific_amount`: `$this->duty_specific_amount`
  - `duty_specific_currency`: `$this->duty_specific_currency`
  - `duty_specific_unit`: `$this->duty_specific_unit`
  - `measures`: `$this->measures_json ?? []`
  - `source`: `$this->source`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/customs-taric-codes/{id}`

- **Route Name**: `catalog.customs-taric-codes.show`
- **Action**: `App\Http\Controllers\Api\V1\CustomsTaricCodeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CustomsTaricCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `level`: `$this->level->value`
  - `chapter`: `$this->chapter`
  - `description`: `$this->description`
  - `supplementary_unit`: `$this->supplementary_unit`
  - `duty_rate_notes`: `$this->duty_rate_notes`
  - `is_active`: `(bool) $this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `duty_specific_amount`: `$this->duty_specific_amount`
  - `duty_specific_currency`: `$this->duty_specific_currency`
  - `duty_specific_unit`: `$this->duty_specific_unit`
  - `measures`: `$this->measures_json ?? []`
  - `source`: `$this->source`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/catalog/customs-taric-codes/{id}`

- **Route Name**: `catalog.customs-taric-codes.update`
- **Action**: `App\Http\Controllers\Api\V1\CustomsTaricCodeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\StoreCustomsTaricCodeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'regex:/^\d{6}(\d{2}(\d{2})?)?$/', Rule::unique('customs_taric_codes', 'code')->ignore($this->route('id'))]`
    - `level`: `['sometimes', Rule::enum(TaricCodeLevel::class)]`
    - `chapter`: `['sometimes', 'string', 'size:2', 'regex:/^\d{2}$/']`
    - `description`: `[$presence, 'array']`
    - `description.*`: `['nullable', 'string']`
    - `supplementary_unit`: `['nullable', 'string', 'max:255']`
    - `duty_rate_notes`: `['nullable', 'string']`
    - `is_active`: `['sometimes', 'boolean']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `duty_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `duty_specific_amount`: `['nullable', 'numeric', 'min:0']`
    - `duty_specific_currency`: `['nullable', 'string', 'size:3', 'required_with:duty_specific_amount']`
    - `duty_specific_unit`: `['nullable', 'string', 'max:20']`
    - `measures`: `['nullable', 'array']`
    - `measures.*.type`: `['required_with:measures', 'string', 'max:60']`
    - `measures.*.geographical_area`: `['nullable', 'string', 'max:20']`
    - `measures.*.rate_percent`: `['nullable', 'numeric', 'min:0', 'max:1000']`
    - `measures.*.valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `measures.*.valid_to`: `['nullable', 'date_format:Y-m-d']`
    - `measures.*.legal_base`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CustomsTaricCodeResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `level`: `$this->level->value`
  - `chapter`: `$this->chapter`
  - `description`: `$this->description`
  - `supplementary_unit`: `$this->supplementary_unit`
  - `duty_rate_notes`: `$this->duty_rate_notes`
  - `is_active`: `(bool) $this->is_active`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `duty_rate_percent`: `$this->duty_rate_percent`
  - `duty_specific_amount`: `$this->duty_specific_amount`
  - `duty_specific_currency`: `$this->duty_specific_currency`
  - `duty_specific_unit`: `$this->duty_specific_unit`
  - `measures`: `$this->measures_json ?? []`
  - `source`: `$this->source`
  - `imported_at`: `$this->imported_at?->toIso8601String()`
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

### `DELETE /api/v1/catalog/customs-taric-codes/{id}`

- **Route Name**: `catalog.customs-taric-codes.destroy`
- **Action**: `App\Http\Controllers\Api\V1\CustomsTaricCodeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('api.deleted', ['resource' => __('api.labels.customs_taric_code')]))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/free-trade-agreements`

- **Route Name**: `catalog.free-trade-agreements.index`
- **Action**: `App\Http\Controllers\Api\V1\FreeTradeAgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `15`)
  - `is_active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\FreeTradeAgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `partner_countries`: `$this->partner_countries`
  - `value_threshold_eur`: `$this->value_threshold_eur !== null ? (float) $this->value_threshold_eur : null`
  - `value_threshold_chf`: `$this->value_threshold_chf !== null ? (float) $this->value_threshold_chf : null`
  - `proof_types`: `$this->proof_types`
  - `supports_approved_exporter`: `(bool) $this->supports_approved_exporter`
  - `supports_rex`: `(bool) $this->supports_rex`
  - `declaration_templates`: `$this->declaration_templates`
  - `declaration_templates_no_auth`: `$this->declaration_templates_no_auth`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('is_active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/free-trade-agreements`

- **Route Name**: `catalog.free-trade-agreements.store`
- **Action**: `App\Http\Controllers\Api\V1\FreeTradeAgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\StoreFreeTradeAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:255', Rule::unique('free_trade_agreements', 'code')->ignore($this->route('id'))]`
    - `name`: `[$presence, 'array']`
    - `name.*`: `['nullable', 'string']`
    - `partner_countries`: `[$presence, 'array', 'min:2']`
    - `partner_countries.*`: `['string', 'size:2', 'regex:/^[A-Z]{2}$/']`
    - `value_threshold_eur`: `['nullable', 'numeric', 'min:0']`
    - `value_threshold_chf`: `['nullable', 'numeric', 'min:0']`
    - `proof_types`: `[$presence, 'array']`
    - `proof_types.*`: `['string', 'max:50']`
    - `supports_approved_exporter`: `['sometimes', 'boolean']`
    - `supports_rex`: `['sometimes', 'boolean']`
    - `declaration_templates`: `[$presence, 'array']`
    - `declaration_templates.*`: `['nullable', 'string']`
    - `declaration_templates_no_auth`: `[$presence, 'array']`
    - `declaration_templates_no_auth.*`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\FreeTradeAgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `partner_countries`: `$this->partner_countries`
  - `value_threshold_eur`: `$this->value_threshold_eur !== null ? (float) $this->value_threshold_eur : null`
  - `value_threshold_chf`: `$this->value_threshold_chf !== null ? (float) $this->value_threshold_chf : null`
  - `proof_types`: `$this->proof_types`
  - `supports_approved_exporter`: `(bool) $this->supports_approved_exporter`
  - `supports_rex`: `(bool) $this->supports_rex`
  - `declaration_templates`: `$this->declaration_templates`
  - `declaration_templates_no_auth`: `$this->declaration_templates_no_auth`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/free-trade-agreements/{id}`

- **Route Name**: `catalog.free-trade-agreements.show`
- **Action**: `App\Http\Controllers\Api\V1\FreeTradeAgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\FreeTradeAgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `partner_countries`: `$this->partner_countries`
  - `value_threshold_eur`: `$this->value_threshold_eur !== null ? (float) $this->value_threshold_eur : null`
  - `value_threshold_chf`: `$this->value_threshold_chf !== null ? (float) $this->value_threshold_chf : null`
  - `proof_types`: `$this->proof_types`
  - `supports_approved_exporter`: `(bool) $this->supports_approved_exporter`
  - `supports_rex`: `(bool) $this->supports_rex`
  - `declaration_templates`: `$this->declaration_templates`
  - `declaration_templates_no_auth`: `$this->declaration_templates_no_auth`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/catalog/free-trade-agreements/{id}`

- **Route Name**: `catalog.free-trade-agreements.update`
- **Action**: `App\Http\Controllers\Api\V1\FreeTradeAgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\StoreFreeTradeAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:255', Rule::unique('free_trade_agreements', 'code')->ignore($this->route('id'))]`
    - `name`: `[$presence, 'array']`
    - `name.*`: `['nullable', 'string']`
    - `partner_countries`: `[$presence, 'array', 'min:2']`
    - `partner_countries.*`: `['string', 'size:2', 'regex:/^[A-Z]{2}$/']`
    - `value_threshold_eur`: `['nullable', 'numeric', 'min:0']`
    - `value_threshold_chf`: `['nullable', 'numeric', 'min:0']`
    - `proof_types`: `[$presence, 'array']`
    - `proof_types.*`: `['string', 'max:50']`
    - `supports_approved_exporter`: `['sometimes', 'boolean']`
    - `supports_rex`: `['sometimes', 'boolean']`
    - `declaration_templates`: `[$presence, 'array']`
    - `declaration_templates.*`: `['nullable', 'string']`
    - `declaration_templates_no_auth`: `[$presence, 'array']`
    - `declaration_templates_no_auth.*`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\FreeTradeAgreementResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `partner_countries`: `$this->partner_countries`
  - `value_threshold_eur`: `$this->value_threshold_eur !== null ? (float) $this->value_threshold_eur : null`
  - `value_threshold_chf`: `$this->value_threshold_chf !== null ? (float) $this->value_threshold_chf : null`
  - `proof_types`: `$this->proof_types`
  - `supports_approved_exporter`: `(bool) $this->supports_approved_exporter`
  - `supports_rex`: `(bool) $this->supports_rex`
  - `declaration_templates`: `$this->declaration_templates`
  - `declaration_templates_no_auth`: `$this->declaration_templates_no_auth`
  - `notes`: `$this->notes`
  - `is_active`: `(bool) $this->is_active`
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

### `DELETE /api/v1/catalog/free-trade-agreements/{id}`

- **Route Name**: `catalog.free-trade-agreements.destroy`
- **Action**: `App\Http\Controllers\Api\V1\FreeTradeAgreementController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('api.deleted', ['resource' => __('api.labels.free_trade_agreement')]))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/payment-terms`

- **Route Name**: `catalog.payment-terms.index`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/payment-terms`

- **Route Name**: `catalog.payment-terms.store`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StorePaymentTermRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:20', Rule::unique('payment_terms', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `name`: `[$presence, 'string', 'max:100']`
    - `days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `end_of_month`: `['nullable', 'boolean']`
    - `discount_percent`: `['nullable', 'numeric', 'gt:0', 'max:100', 'required_with:discount_days']`
    - `discount_days`: `['nullable', 'integer', 'min:0', 'required_with:discount_percent']`
    - `sdi_terms_code`: `['nullable', Rule::in(['TP01', 'TP02', 'TP03'])]`
    - `installments`: `['nullable', 'array']`
    - `installments.*.percent`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `installments.*.days`: `['required', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/payment-terms/{id}`

- **Route Name**: `catalog.payment-terms.show`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/catalog/payment-terms/{id}`

- **Route Name**: `catalog.payment-terms.update`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StorePaymentTermRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:20', Rule::unique('payment_terms', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `name`: `[$presence, 'string', 'max:100']`
    - `days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `end_of_month`: `['nullable', 'boolean']`
    - `discount_percent`: `['nullable', 'numeric', 'gt:0', 'max:100', 'required_with:discount_days']`
    - `discount_days`: `['nullable', 'integer', 'min:0', 'required_with:discount_percent']`
    - `sdi_terms_code`: `['nullable', Rule::in(['TP01', 'TP02', 'TP03'])]`
    - `installments`: `['nullable', 'array']`
    - `installments.*.percent`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `installments.*.days`: `['required', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/catalog/payment-terms/{id}`

- **Route Name**: `catalog.payment-terms.destroy`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/catalog/payment-terms/{id}/schedule`

- **Route Name**: `catalog.payment-terms.schedule`
- **Action**: `App\Http\Controllers\Api\V1\PaymentTermController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\PaymentScheduleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($schedule, __('catalog.messages.schedule_computed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->scheduler->schedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/price-lists`

- **Route Name**: `catalog.price-lists.index`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/price-lists`

- **Route Name**: `catalog.price-lists.store`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StorePriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('price_lists', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `parent_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id')), function (string $attribute, mixed $value, Closure $fail) use ($ignore): void {
    if ($ignore !== null && app(PriceResolver::class)->wouldLoop((string) $ignore, (string) $value)) {
        $fail(__('catalog.validation.price_list_loop'));
    }
}]`
    - `price_adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`
    - `code`: `['nullable', 'string', 'max:40', Rule::unique('price_lists', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `channel`: `['nullable', Rule::in(['DEFAULT', 'B2B', 'RETAIL', 'ECOMMERCE'])]`
    - `rounding_mode`: `['nullable', Rule::in(['NONE', 'SWISS_005', 'HALF_UP_001'])]`
    - `priority`: `['nullable', 'integer', 'min:-1000', 'max:1000']`
    - `items`: `['nullable', 'array']`
    - `items.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.price`: `['required', 'numeric', 'min:0']`
    - `items.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.max_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.discount_cascade`: `['nullable', 'string', 'max:120', 'regex:/^\s*\d+(\.\d+)?(\s*\+\s*\d+(\.\d+)?)*\s*$/']`
    - `items.*.discount_mode`: `['nullable', Rule::in(['MULTIPLICATIVE', 'ADDITIVE'])]`
    - `items.*.valid_from`: `['nullable', 'date']`
    - `items.*.valid_to`: `['nullable', 'date', 'after_or_equal:items.*.valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/price-lists/resolve-price`

- **Route Name**: `catalog.price-lists.resolve-price`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\ResolvePriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `quantity`: `['nullable', 'numeric', 'gt:0']`
    - `date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, __('catalog.messages.price_resolved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->priceResolver->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/price-lists/{id}`

- **Route Name**: `catalog.price-lists.show`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/catalog/price-lists/{id}`

- **Route Name**: `catalog.price-lists.update`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StorePriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('price_lists', 'name')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `is_default`: `['nullable', 'boolean']`
    - `is_active`: `['nullable', 'boolean']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `parent_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id')), function (string $attribute, mixed $value, Closure $fail) use ($ignore): void {
    if ($ignore !== null && app(PriceResolver::class)->wouldLoop((string) $ignore, (string) $value)) {
        $fail(__('catalog.validation.price_list_loop'));
    }
}]`
    - `price_adjustment_percent`: `['nullable', 'numeric', 'min:-100', 'max:1000']`
    - `code`: `['nullable', 'string', 'max:40', Rule::unique('price_lists', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `channel`: `['nullable', Rule::in(['DEFAULT', 'B2B', 'RETAIL', 'ECOMMERCE'])]`
    - `rounding_mode`: `['nullable', Rule::in(['NONE', 'SWISS_005', 'HALF_UP_001'])]`
    - `priority`: `['nullable', 'integer', 'min:-1000', 'max:1000']`
    - `items`: `['nullable', 'array']`
    - `items.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.price`: `['required', 'numeric', 'min:0']`
    - `items.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.max_quantity`: `['nullable', 'numeric', 'gt:0']`
    - `items.*.discount_cascade`: `['nullable', 'string', 'max:120', 'regex:/^\s*\d+(\.\d+)?(\s*\+\s*\d+(\.\d+)?)*\s*$/']`
    - `items.*.discount_mode`: `['nullable', Rule::in(['MULTIPLICATIVE', 'ADDITIVE'])]`
    - `items.*.valid_from`: `['nullable', 'date']`
    - `items.*.valid_to`: `['nullable', 'date', 'after_or_equal:items.*.valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/catalog/price-lists/{id}`

- **Route Name**: `catalog.price-lists.destroy`
- **Action**: `App\Http\Controllers\Api\V1\PriceListController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/catalog/units`

- **Route Name**: `catalog.units.index`
- **Action**: `App\Http\Controllers\Api\V1\UnitOfMeasureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/catalog/units`

- **Route Name**: `catalog.units.store`
- **Action**: `App\Http\Controllers\Api\V1\UnitOfMeasureController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreUnitOfMeasureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:10', Rule::unique('units_of_measure', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `name`: `[$presence, 'string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/catalog/units/{id}`

- **Route Name**: `catalog.units.show`
- **Action**: `App\Http\Controllers\Api\V1\UnitOfMeasureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/catalog/units/{id}`

- **Route Name**: `catalog.units.update`
- **Action**: `App\Http\Controllers\Api\V1\UnitOfMeasureController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Catalog\StoreUnitOfMeasureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:10', Rule::unique('units_of_measure', 'code')->where('tenant_id', $tenantId)->ignore($ignore)]`
    - `name`: `[$presence, 'string', 'max:50']`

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

### `DELETE /api/v1/catalog/units/{id}`

- **Route Name**: `catalog.units.destroy`
- **Action**: `App\Http\Controllers\Api\V1\UnitOfMeasureController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/construction/conformity-certificates`

- **Route Name**: `construction.conformity-certificates`
- **Action**: `App\Http\Controllers\Api\V1\ConstructionController@conformityCertificates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $certs, message: 'Conformity certificates (DICO) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction/sal`

- **Route Name**: `construction.sal`
- **Action**: `App\Http\Controllers\Api\V1\ConstructionController@sal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $sals, message: 'Progress billings (SAL) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/construction/sal`

- **Route Name**: `construction.sal.store`
- **Action**: `App\Http\Controllers\Api\V1\ConstructionController@storeSal`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Construction\StoreSalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `construction_site_id`: `['required', 'uuid', $this->ofTenant('construction_sites')]`
    - `sal_number`: `['required', 'string']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date']`
    - `gross_certified_amount`: `['required', 'numeric', 'min:0']`
    - `retention_percentage`: `['nullable', 'numeric', 'min:0', 'max:50']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $billing->id, 'gross' => (float) $gross, 'retention' => (float) $retention, 'net_payable' => (float) $net], message: 'SAL progress billing created successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/construction/sites`

- **Route Name**: `construction.sites`
- **Action**: `App\Http\Controllers\Api\V1\ConstructionController@sites`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:construction`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $sites, message: 'Construction sites (Cantieri) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/clients`

- **Route Name**: `crm.clients`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@clients`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $clients, message: 'Clients retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Contact::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts`

- **Route Name**: `crm.contacts.index`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `type`
  - `country`
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $query->gridPaginate(RequestedPerPage::resolve(25)), message: 'Contacts retrieved successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Contact::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('type'))`
  - Branch: `if ($type === 'customer' || $type === 'client')`
  - Branch: `else (ramo negativo di `$type === 'customer' || $type === 'client'`)`
  - Branch: `if ($request->filled('country'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts`

- **Route Name**: `crm.contacts.store`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\StoreContactRequest`
  - `authorize()`: `return $this->user()?->can('create', Contact::class) ?? true;`
  - `prepareForValidation()`: `$this->normalizeFiscalInput();`
  - **Regole**:
    - `type`: `['required', 'string', 'in:client,customer,supplier,both,lead']`
    - `country`: `['required', 'string', 'regex:/^[A-Z]{2}$/']`
    - `legal_type`: `['nullable', 'string', 'in:company,person']`
    - `company_name`: `['required_if:legal_type,company', 'nullable', 'string', 'max:255']`
    - `first_name`: `['nullable', 'string', 'max:100']`
    - `last_name`: `['required_if:legal_type,person', 'nullable', 'string', 'max:100']`
    - `email`: `['nullable', 'email']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `document_language`: `['nullable', 'string', 'in:it,en,de,fr']`
    - `iban`: `['nullable', 'string', 'max:34']`
    - `qr_iban`: `['nullable', 'string', 'max:34']`
    - `registry_source`: `['nullable', 'string', 'in:SwissZefixUidBfs,ItalianBusinessRegisterCciaa,EuViesVat']`
    - `rea_number_province`: `['nullable', 'string', 'max:40']`
    - `share_capital`: `['nullable', 'numeric', 'min:0']`
    - `legal_form`: `['nullable', 'string', 'in:SA_AG,Sagl_GmbH,SRL,SPA,DittaIndividuale,Other']`
    - `vat_active_status`: `['nullable', 'string', 'in:Active,Inactive,Liquidation,Ceased,Unknown']`
    - `registry_last_verified_at`: `['nullable', 'date']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0']`
    - `address`: `['nullable', 'array']`
    - `address.street`: `['required_with:address', 'string']`
    - `address.house_number`: `['nullable', 'string']`
    - `address.postal_code`: `['required_with:address', 'string']`
    - `address.city`: `['required_with:address', 'string']`
    - `address.state_canton`: `['nullable', 'string']`
    - `address.country`: `['required_with:address', 'string', 'size:2']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\ContactResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Customer, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `type`: `$this->type`
  - `legal_type`: `$this->legal_type`
  - `country`: `$this->country`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `uid_number`: `$this->uid_number`
  - `eori_number`: `$this->eori_number`
  - `default_incoterm`: `$this->default_incoterm`
  - `sdi_code`: `$this->sdi_code`
  - `pec`: `$this->pec`
  - `is_public_administration`: `(bool) $this->is_public_administration`
  - `is_healthcare_entity`: `(bool) $this->is_healthcare_entity`
  - `ipa_office_name`: `$this->ipa_office_name`
  - `ipa_administration_name`: `$this->ipa_administration_name`
  - `ipa_status`: `$this->ipa_status`
  - `ipa_verified_at`: `$this->ipa_verified_at?->toIso8601String()`
  - `nso_endpoint_id`: `$this->nso_endpoint_id`
  - `document_language`: `$this->document_language`
  - `iban`: `$this->maskedFor($request, $this->iban)`
  - `qr_iban`: `$this->maskedFor($request, $this->qr_iban)`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `parent_id`: `$this->parent_id`
  - `hierarchy_type`: `$this->hierarchy_type`
  - `ebill_recipient_id`: `$this->ebill_recipient_id`
  - `ebill_status`: `$this->ebill_status ?? 'unknown'`
  - `ebill_channel_type`: `$this->ebill_channel_type`
  - `ebill_verified_at`: `$this->ebill_verified_at?->toISOString()`
  - `ebill_opt_in_preferred`: `(bool) $this->ebill_opt_in_preferred`
  - `fiscal_verified_at`: `$this->fiscal_verified_at?->toISOString()`
  - `fiscal_verification_source`: `$this->fiscal_verification_source`
  - `registry_source`: `$this->registry_source`
  - `rea_number_province`: `$this->rea_number_province`
  - `share_capital`: `$this->share_capital`
  - `legal_form`: `$this->legal_form`
  - `vat_active_status`: `$this->vat_active_status`
  - `registry_last_verified_at`: `$this->registry_last_verified_at?->toISOString()`
  - `addresses`: `ContactAddressResource::collection($this->whenLoaded('addresses'))`
  - `persons`: `ContactPersonResource::collection($this->whenLoaded('persons'))`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactAddressResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `type`: `$this->type`
    - `label`: `$this->label`
    - `recipient_name`: `$this->recipient_name`
    - `is_default`: `(bool) $this->is_default`
    - `notes`: `$this->notes`
    - `street`: `$this->street`
    - `house_number`: `$this->house_number`
    - `postal_code`: `$this->postal_code`
    - `city`: `$this->city`
    - `state_canton`: `$this->state_canton`
    - `country`: `$this->country`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactPersonResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `job_title`: `$this->job_title`
    - `role`: `$this->role`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `mobile`: `$this->mobile`
    - `language`: `$this->language`
    - `is_primary`: `(bool) $this->is_primary`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saveContact->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}`

- **Route Name**: `crm.contacts.show`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`, `App\Http\Middleware\AuditSensitiveAccess:Contact,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ContactResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Customer, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `type`: `$this->type`
  - `legal_type`: `$this->legal_type`
  - `country`: `$this->country`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `uid_number`: `$this->uid_number`
  - `eori_number`: `$this->eori_number`
  - `default_incoterm`: `$this->default_incoterm`
  - `sdi_code`: `$this->sdi_code`
  - `pec`: `$this->pec`
  - `is_public_administration`: `(bool) $this->is_public_administration`
  - `is_healthcare_entity`: `(bool) $this->is_healthcare_entity`
  - `ipa_office_name`: `$this->ipa_office_name`
  - `ipa_administration_name`: `$this->ipa_administration_name`
  - `ipa_status`: `$this->ipa_status`
  - `ipa_verified_at`: `$this->ipa_verified_at?->toIso8601String()`
  - `nso_endpoint_id`: `$this->nso_endpoint_id`
  - `document_language`: `$this->document_language`
  - `iban`: `$this->maskedFor($request, $this->iban)`
  - `qr_iban`: `$this->maskedFor($request, $this->qr_iban)`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `parent_id`: `$this->parent_id`
  - `hierarchy_type`: `$this->hierarchy_type`
  - `ebill_recipient_id`: `$this->ebill_recipient_id`
  - `ebill_status`: `$this->ebill_status ?? 'unknown'`
  - `ebill_channel_type`: `$this->ebill_channel_type`
  - `ebill_verified_at`: `$this->ebill_verified_at?->toISOString()`
  - `ebill_opt_in_preferred`: `(bool) $this->ebill_opt_in_preferred`
  - `fiscal_verified_at`: `$this->fiscal_verified_at?->toISOString()`
  - `fiscal_verification_source`: `$this->fiscal_verification_source`
  - `registry_source`: `$this->registry_source`
  - `rea_number_province`: `$this->rea_number_province`
  - `share_capital`: `$this->share_capital`
  - `legal_form`: `$this->legal_form`
  - `vat_active_status`: `$this->vat_active_status`
  - `registry_last_verified_at`: `$this->registry_last_verified_at?->toISOString()`
  - `addresses`: `ContactAddressResource::collection($this->whenLoaded('addresses'))`
  - `persons`: `ContactPersonResource::collection($this->whenLoaded('persons'))`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactAddressResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `type`: `$this->type`
    - `label`: `$this->label`
    - `recipient_name`: `$this->recipient_name`
    - `is_default`: `(bool) $this->is_default`
    - `notes`: `$this->notes`
    - `street`: `$this->street`
    - `house_number`: `$this->house_number`
    - `postal_code`: `$this->postal_code`
    - `city`: `$this->city`
    - `state_canton`: `$this->state_canton`
    - `country`: `$this->country`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactPersonResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `job_title`: `$this->job_title`
    - `role`: `$this->role`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `mobile`: `$this->mobile`
    - `language`: `$this->language`
    - `is_primary`: `(bool) $this->is_primary`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contact`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/crm/contacts/{id}`

- **Route Name**: `crm.contacts.update`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\UpdateContactRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->normalizeFiscalInput();`
  - **Regole**:
    - `type`: `['sometimes', 'string', 'in:client,customer,supplier,both,lead']`
    - `country`: `['sometimes', 'string', 'regex:/^[A-Z]{2}$/']`
    - `legal_type`: `['nullable', 'string', 'in:company,person']`
    - `company_name`: `['required_if:legal_type,company', 'nullable', 'string', 'max:255']`
    - `first_name`: `['nullable', 'string', 'max:100']`
    - `last_name`: `['required_if:legal_type,person', 'nullable', 'string', 'max:100']`
    - `email`: `['nullable', 'email']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `document_language`: `['nullable', 'string', 'in:it,en,de,fr']`
    - `iban`: `['nullable', 'string', 'max:34']`
    - `qr_iban`: `['nullable', 'string', 'max:34']`
    - `registry_source`: `['nullable', 'string', 'in:SwissZefixUidBfs,ItalianBusinessRegisterCciaa,EuViesVat']`
    - `rea_number_province`: `['nullable', 'string', 'max:40']`
    - `share_capital`: `['nullable', 'numeric', 'min:0']`
    - `legal_form`: `['nullable', 'string', 'in:SA_AG,Sagl_GmbH,SRL,SPA,DittaIndividuale,Other']`
    - `vat_active_status`: `['nullable', 'string', 'in:Active,Inactive,Liquidation,Ceased,Unknown']`
    - `registry_last_verified_at`: `['nullable', 'date']`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0']`
    - `address`: `['nullable', 'array']`
    - `address.street`: `['required_with:address', 'string']`
    - `address.house_number`: `['nullable', 'string']`
    - `address.postal_code`: `['required_with:address', 'string']`
    - `address.city`: `['required_with:address', 'string']`
    - `address.state_canton`: `['nullable', 'string']`
    - `address.country`: `['required_with:address', 'string', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ContactResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Customer, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `type`: `$this->type`
  - `legal_type`: `$this->legal_type`
  - `country`: `$this->country`
  - `company_name`: `$this->company_name`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `uid_number`: `$this->uid_number`
  - `eori_number`: `$this->eori_number`
  - `default_incoterm`: `$this->default_incoterm`
  - `sdi_code`: `$this->sdi_code`
  - `pec`: `$this->pec`
  - `is_public_administration`: `(bool) $this->is_public_administration`
  - `is_healthcare_entity`: `(bool) $this->is_healthcare_entity`
  - `ipa_office_name`: `$this->ipa_office_name`
  - `ipa_administration_name`: `$this->ipa_administration_name`
  - `ipa_status`: `$this->ipa_status`
  - `ipa_verified_at`: `$this->ipa_verified_at?->toIso8601String()`
  - `nso_endpoint_id`: `$this->nso_endpoint_id`
  - `document_language`: `$this->document_language`
  - `iban`: `$this->maskedFor($request, $this->iban)`
  - `qr_iban`: `$this->maskedFor($request, $this->qr_iban)`
  - `payment_terms_days`: `$this->payment_terms_days`
  - `parent_id`: `$this->parent_id`
  - `hierarchy_type`: `$this->hierarchy_type`
  - `ebill_recipient_id`: `$this->ebill_recipient_id`
  - `ebill_status`: `$this->ebill_status ?? 'unknown'`
  - `ebill_channel_type`: `$this->ebill_channel_type`
  - `ebill_verified_at`: `$this->ebill_verified_at?->toISOString()`
  - `ebill_opt_in_preferred`: `(bool) $this->ebill_opt_in_preferred`
  - `fiscal_verified_at`: `$this->fiscal_verified_at?->toISOString()`
  - `fiscal_verification_source`: `$this->fiscal_verification_source`
  - `registry_source`: `$this->registry_source`
  - `rea_number_province`: `$this->rea_number_province`
  - `share_capital`: `$this->share_capital`
  - `legal_form`: `$this->legal_form`
  - `vat_active_status`: `$this->vat_active_status`
  - `registry_last_verified_at`: `$this->registry_last_verified_at?->toISOString()`
  - `addresses`: `ContactAddressResource::collection($this->whenLoaded('addresses'))`
  - `persons`: `ContactPersonResource::collection($this->whenLoaded('persons'))`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactAddressResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `type`: `$this->type`
    - `label`: `$this->label`
    - `recipient_name`: `$this->recipient_name`
    - `is_default`: `(bool) $this->is_default`
    - `notes`: `$this->notes`
    - `street`: `$this->street`
    - `house_number`: `$this->house_number`
    - `postal_code`: `$this->postal_code`
    - `city`: `$this->city`
    - `state_canton`: `$this->state_canton`
    - `country`: `$this->country`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ContactPersonResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `job_title`: `$this->job_title`
    - `role`: `$this->role`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `mobile`: `$this->mobile`
    - `language`: `$this->language`
    - `is_primary`: `(bool) $this->is_primary`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contact`
- **Service / Action Calls**: `$this->saveContact->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/contacts/{id}`

- **Route Name**: `crm.contacts.destroy`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Contact deleted successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $contact`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/addresses`

- **Route Name**: `crm.contacts.addresses.index`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@addresses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ContactAddressResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `type`: `$this->type`
  - `label`: `$this->label`
  - `recipient_name`: `$this->recipient_name`
  - `is_default`: `(bool) $this->is_default`
  - `notes`: `$this->notes`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `state_canton`: `$this->state_canton`
  - `country`: `$this->country`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('type'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/addresses`

- **Route Name**: `crm.contacts.addresses.store`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@storeAddress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\ContactAddressRequest`
  - `authorize()`: `$contact = Contact::find($this->route('id'));
return $contact === null || ($this->user()?->can('update', $contact) ?? true);`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper(trim($this->input('country')))]);
}`
  - **Regole**:
    - `type`: `[$presence, 'string', Rule::in(ContactAddress::TYPES)]`
    - `label`: `['nullable', 'string', 'max:100']`
    - `recipient_name`: `['nullable', 'string', 'max:255']`
    - `street`: `[$presence, 'string', 'max:255']`
    - `house_number`: `['nullable', 'string', 'max:20']`
    - `postal_code`: `[$presence, 'string', 'max:20']`
    - `city`: `[$presence, 'string', 'max:255']`
    - `state_canton`: `['nullable', 'string', 'max:50']`
    - `country`: `[$presence, 'string', 'size:2']`
    - `is_default`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ContactAddressResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `type`: `$this->type`
  - `label`: `$this->label`
  - `recipient_name`: `$this->recipient_name`
  - `is_default`: `(bool) $this->is_default`
  - `notes`: `$this->notes`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `state_canton`: `$this->state_canton`
  - `country`: `$this->country`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->addresses->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/contacts/{id}/addresses/{addressId}`

- **Route Name**: `crm.contacts.addresses.update`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@updateAddress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `addressId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\ContactAddressRequest`
  - `authorize()`: `$contact = Contact::find($this->route('id'));
return $contact === null || ($this->user()?->can('update', $contact) ?? true);`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper(trim($this->input('country')))]);
}`
  - **Regole**:
    - `type`: `[$presence, 'string', Rule::in(ContactAddress::TYPES)]`
    - `label`: `['nullable', 'string', 'max:100']`
    - `recipient_name`: `['nullable', 'string', 'max:255']`
    - `street`: `[$presence, 'string', 'max:255']`
    - `house_number`: `['nullable', 'string', 'max:20']`
    - `postal_code`: `[$presence, 'string', 'max:20']`
    - `city`: `[$presence, 'string', 'max:255']`
    - `state_canton`: `['nullable', 'string', 'max:50']`
    - `country`: `[$presence, 'string', 'size:2']`
    - `is_default`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ContactAddressResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `type`: `$this->type`
  - `label`: `$this->label`
  - `recipient_name`: `$this->recipient_name`
  - `is_default`: `(bool) $this->is_default`
  - `notes`: `$this->notes`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `state_canton`: `$this->state_canton`
  - `country`: `$this->country`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->addresses->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/contacts/{id}/addresses/{addressId}`

- **Route Name**: `crm.contacts.addresses.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@destroyAddress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `addressId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Contact address deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->addresses->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/addresses/{addressId}/default`

- **Route Name**: `crm.contacts.addresses.default`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@setDefaultAddress`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `addressId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ContactAddressResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `type`: `$this->type`
  - `label`: `$this->label`
  - `recipient_name`: `$this->recipient_name`
  - `is_default`: `(bool) $this->is_default`
  - `notes`: `$this->notes`
  - `street`: `$this->street`
  - `house_number`: `$this->house_number`
  - `postal_code`: `$this->postal_code`
  - `city`: `$this->city`
  - `state_canton`: `$this->state_canton`
  - `country`: `$this->country`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->addresses->setDefault()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/fiscal/verify`

- **Route Name**: `crm.contacts.fiscal.verify`
- **Action**: `App\Http\Controllers\Api\V1\ContactFiscalController@verify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($result, 'Fiscal data verified')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contact`
- **Service / Action Calls**: `$this->lookup->lookup()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($contact->country, ['IT', 'CH'], true))`
  - Branch: `if (empty($identifier))`
  - Branch: `if (!$result['valid_format'])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/hierarchy`

- **Route Name**: `crm.contacts.hierarchy`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@hierarchy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['ancestors' => $this->hierarchy->ancestors($contact), 'tree' => $this->hierarchy->tree($contact)], 'Contact hierarchy retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->hierarchy->ancestors()`, `$this->hierarchy->tree()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/overview`

- **Route Name**: `crm.contacts.overview`
- **Action**: `App\Http\Controllers\Api\V1\ContactInsightsController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`, `App\Http\Middleware\AuditSensitiveAccess:Contact,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `group`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->customer360->overview($contact, $request->boolean('group')), 'Customer overview retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contact`
- **Service / Action Calls**: `$this->customer360->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/persons`

- **Route Name**: `crm.contacts.persons.index`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@persons`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ContactPersonResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `job_title`: `$this->job_title`
  - `role`: `$this->role`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mobile`: `$this->mobile`
  - `language`: `$this->language`
  - `is_primary`: `(bool) $this->is_primary`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('role'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/persons`

- **Route Name**: `crm.contacts.persons.store`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@storePerson`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\ContactPersonRequest`
  - `authorize()`: `$contact = Contact::find($this->route('id'));
return $contact === null || ($this->user()?->can('update', $contact) ?? true);`
  - **Regole**:
    - `first_name`: `['nullable', 'string', 'max:100']`
    - `last_name`: `[$presence, 'string', 'max:100']`
    - `job_title`: `['nullable', 'string', 'max:100']`
    - `role`: `['nullable', 'string', Rule::in(ContactPerson::ROLES)]`
    - `email`: `['nullable', 'email']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `mobile`: `['nullable', 'string', 'max:50']`
    - `language`: `['nullable', 'string', 'max:5']`
    - `is_primary`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ContactPersonResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `job_title`: `$this->job_title`
  - `role`: `$this->role`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mobile`: `$this->mobile`
  - `language`: `$this->language`
  - `is_primary`: `(bool) $this->is_primary`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($primary)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/contacts/{id}/persons/{personId}`

- **Route Name**: `crm.contacts.persons.update`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@updatePerson`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `personId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\ContactPersonRequest`
  - `authorize()`: `$contact = Contact::find($this->route('id'));
return $contact === null || ($this->user()?->can('update', $contact) ?? true);`
  - **Regole**:
    - `first_name`: `['nullable', 'string', 'max:100']`
    - `last_name`: `[$presence, 'string', 'max:100']`
    - `job_title`: `['nullable', 'string', 'max:100']`
    - `role`: `['nullable', 'string', Rule::in(ContactPerson::ROLES)]`
    - `email`: `['nullable', 'email']`
    - `phone`: `['nullable', 'string', 'max:50']`
    - `mobile`: `['nullable', 'string', 'max:50']`
    - `language`: `['nullable', 'string', 'max:5']`
    - `is_primary`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ContactPersonResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `job_title`: `$this->job_title`
  - `role`: `$this->role`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `mobile`: `$this->mobile`
  - `language`: `$this->language`
  - `is_primary`: `(bool) $this->is_primary`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($data['is_primary'] ?? false) === true)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crm/contacts/{id}/persons/{personId}`

- **Route Name**: `crm.contacts.persons.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ContactRegistryController@destroyPerson`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`, `personId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Contact person deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($wasPrimary)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/statement`

- **Route Name**: `crm.contacts.statement`
- **Action**: `App\Http\Controllers\Api\V1\ContactInsightsController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\StatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `to`: `['nullable', 'email', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->insights->statement(Contact::findOrFail($id), $asOf), __('contacts.messages.statement'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->insights->statement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/contacts/{id}/statement/email`

- **Route Name**: `crm.contacts.statement.email`
- **Action**: `App\Http\Controllers\Api\V1\ContactInsightsController@emailStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\StatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `to`: `['nullable', 'email', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/contacts/{id}/statistics`

- **Route Name**: `crm.contacts.statistics`
- **Action**: `App\Http\Controllers\Api\V1\ContactInsightsController@statistics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->insights->statistics(Contact::findOrFail($id)), __('contacts.messages.statistics'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->insights->statistics()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crm/fiscal/lookup`

- **Route Name**: `crm.fiscal.lookup`
- **Action**: `App\Http\Controllers\Api\V1\ContactFiscalController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Crm\FiscalLookupRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if (is_string($this->input('country'))) {
    $this->merge(['country' => strtoupper(trim($this->input('country')))]);
}`
  - **Regole**:
    - `country`: `['required', 'string', 'in:IT,CH']`
    - `vat_number`: `['required_without:uid_number', 'nullable', 'string', 'max:30']`
    - `uid_number`: `['required_without:vat_number', 'nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, 'Fiscal lookup completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lookup->lookup()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$result['valid_format'])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/portal-settings`

- **Route Name**: `crm.portal-settings.show`
- **Action**: `App\Http\Controllers\Api\V1\PortalSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->present(PortalSetting::query()->first()), message: 'Portal settings retrieved successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crm/portal-settings`

- **Route Name**: `crm.portal-settings.update`
- **Action**: `App\Http\Controllers\Api\V1\PortalSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\UpdatePortalSettingRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `foreach (['portal_slug', 'custom_domain'] as $field) {
    if (is_string($this->input($field))) {
        $this->merge([$field => mb_strtolower(trim($this->input($field)))]);
    }
}`
  - **Regole**:
    - `portal_slug`: `['nullable', 'string', 'max:63', 'regex:/^[a-z0-9](?:[a-z0-9-]*[a-z0-9])?$/', Rule::unique('portal_settings', 'portal_slug')->ignore($ownId)]`
    - `custom_domain`: `['nullable', 'string', 'max:253', 'regex:/^(?=.{1,253}$)([a-z0-9]([a-z0-9-]{0,61}[a-z0-9])?\.)+[a-z]{2,}$/', Rule::unique('portal_settings', 'custom_domain')->ignore($ownId)]`
    - `logo_url`: `['nullable', 'url:https', 'max:500']`
    - `favicon_url`: `['nullable', 'url:https', 'max:500']`
    - `primary_color`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `secondary_color`: `['nullable', 'regex:/^#[0-9a-fA-F]{6}$/']`
    - `support_email`: `['nullable', 'email:rfc', 'max:254']`
    - `privacy_policy_url`: `['nullable', 'url:https', 'max:500']`
    - `require_otp`: `['sometimes', 'boolean']`
    - `allow_partial_payments`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->present($setting), message: 'Portal settings saved successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crm/suppliers`

- **Route Name**: `crm.suppliers`
- **Action**: `App\Http\Controllers\Api\V1\CrmController@suppliers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $suppliers, message: 'Suppliers retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Contact::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dashboard/cash-flow-forecast`

- **Route Name**: `dashboard.cash-flow-forecast`
- **Action**: `App\Http\Controllers\Api\V1\DashboardController@cashFlowForecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['currency' => $currency, 'forecast' => ['next_30_days' => $days30, 'days_31_to_60' => $days60, 'days_61_to_90' => $days90, 'total_projected_inflow' => $days30 + $days60 + $days90]], message: 'Cash flow forecast generated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dashboard/kpi-summary`

- **Route Name**: `dashboard.kpi-summary`
- **Action**: `App\Http\Controllers\Api\V1\DashboardController@kpiSummary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['tenant' => ['id' => $tenant?->id, 'name' => $tenant?->name, 'country' => $tenant?->country, 'currency' => $currency], 'kpis' => ['total_revenue' => $totalRevenue, 'total_unpaid' => $totalUnpaid, 'invoices_count' => $invoicesCount, 'active_currency' => $currency], 'metrics_timestamp' => now()->toIso8601String()], message: 'Dashboard KPI summary retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/dashboard/tax-deadlines`

- **Route Name**: `dashboard.tax-deadlines`
- **Action**: `App\Http\Controllers\Api\V1\DashboardController@taxDeadlines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['jurisdiction' => $country, 'deadlines' => $deadlines], message: 'Fiscal deadlines retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/documents/{type}/{id}/email`

- **Route Name**: `documents.email.store`
- **Action**: `App\Http\Controllers\Api\V1\DocumentEmailController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Documents\SendDocumentEmailRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `to`: `['nullable', 'email', 'max:255']`
    - `message`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/documents/{type}/{id}/emails`

- **Route Name**: `documents.email.index`
- **Action**: `App\Http\Controllers\Api\V1\DocumentEmailController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/documents/{type}/{id}/pdf`

- **Route Name**: `documents.pdf`
- **Action**: `App\Http\Controllers\Api\V1\DocumentPdfController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\AuditSensitiveAccess:{type},EXPORTED,pdf`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`
- **Query/Input Estratti**:
  - `inline`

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

### `GET|HEAD /api/v1/expenses`

- **Route Name**: `expenses.index`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `date_from`
  - `date_to`
  - `category_id`
  - `project_id`
  - `ticket_id`
  - `service_report_id`
  - `contact_id`
  - `user_id`
  - `status`
  - `search`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `expense_number`: `$this->expense_number`
  - `date`: `$this->date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn() => ['id' => $this->category->id, 'code' => $this->category->code, 'name' => $this->category->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->category->translations->firstWhere('locale', 'en')?->label ?? $this->category->code])`
  - `amount_net`: `(float) $this->amount_net`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `amount_gross`: `(float) $this->amount_gross`
  - `currency`: `$this->currency`
  - `merchant_name`: `$this->merchant_name`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `is_billable`: `$this->is_billable`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `notes`: `$this->notes`
  - `accounting_exported_at`: `$this->accounting_exported_at?->toISOString()`
  - `is_exported`: `$this->isExported()`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? $this->contact->first_name . ' ' . $this->contact->last_name, 'email' => $this->contact->email, 'vat_number' => $this->contact->vat_number])`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `project_id`: `$this->project_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `service_report`: `$this->whenLoaded('serviceReport', fn() => ['id' => $this->serviceReport->id, 'report_number' => $this->serviceReport->report_number, 'status' => $this->serviceReport->status])`
  - `attachments`: `ExpenseAttachmentResource::collection($this->whenLoaded('expenseAttachments'))`
  - `attachments_count`: `$this->whenCounted('expenseAttachments', $this->expense_attachments_count)`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ExpenseAttachmentResource`**:
    - `id`: `$this->id`
    - `expense_id`: `$this->expense_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `$this->size`
    - `is_receipt`: `$this->is_receipt`
    - `ocr_raw_text`: `$this->ocr_raw_text`
    - `download_url`: `route('expenses.attachments.download', ['id' => $this->expense_id, 'attachmentId' => $this->id])`
    - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Expense::class`
- **Eager Loading (`with`/`load`)**: `['category.translations', 'contact', 'user', 'expenseAttachments']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expenses`

- **Route Name**: `expenses.store`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Expenses\StoreExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category_id`: `['required', 'uuid', Rule::exists('lookup_items', 'id')->where(function ($query) use ($expenseCategoryIds, $tenantId): void {
    $query->whereIn('category_id', $expenseCategoryIds)->where(fn($scope) => $scope->where('tenant_id', $tenantId)->orWhereNull('tenant_id'));
})]`
    - `date`: `['nullable', 'date']`
    - `amount_gross`: `['required_without:amount_net', 'nullable', 'numeric', 'min:0.01']`
    - `amount_net`: `['required_without:amount_gross', 'nullable', 'numeric', 'min:0']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `merchant_name`: `['nullable', 'string', 'max:255']`
    - `payment_method`: `['nullable', 'string', 'in:cash,credit_card,company_card,bank_transfer,reimbursement,other']`
    - `status`: `['nullable', 'string', 'in:draft,submitted,approved,rejected']`
    - `is_billable`: `['nullable', 'boolean']`
    - `is_reimbursable`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`
    - `user_id`: `[
    'nullable',
    'uuid',
    // A member of the active tenant, never a user of another company.
    Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId),
]`
    - `project_id`: `['nullable', 'uuid']`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`
    - `service_report_id`: `['nullable', 'uuid', Rule::exists('service_reports', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`
    - `receipt`: `['nullable', 'file', 'mimes:jpeg,png,jpg,webp,heic,pdf', 'max:20480']`
    - `receipts`: `['nullable', 'array', 'max:10']`
    - `receipts.*`: `['file', 'mimes:jpeg,png,jpg,webp,heic,pdf', 'max:20480']`
  - **Messaggi Custom**: `category_id.exists => __('expenses_errors_2.category.invalid')`, `contact_id.exists => __('expenses_errors_2.contact.not_in_tenant')`, `ticket_id.exists => __('expenses_errors_2.ticket.not_in_tenant')`, `service_report_id.exists => __('expenses_errors_2.service_report.not_in_tenant')`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `expense_number`: `$this->expense_number`
  - `date`: `$this->date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn() => ['id' => $this->category->id, 'code' => $this->category->code, 'name' => $this->category->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->category->translations->firstWhere('locale', 'en')?->label ?? $this->category->code])`
  - `amount_net`: `(float) $this->amount_net`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `amount_gross`: `(float) $this->amount_gross`
  - `currency`: `$this->currency`
  - `merchant_name`: `$this->merchant_name`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `is_billable`: `$this->is_billable`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `notes`: `$this->notes`
  - `accounting_exported_at`: `$this->accounting_exported_at?->toISOString()`
  - `is_exported`: `$this->isExported()`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? $this->contact->first_name . ' ' . $this->contact->last_name, 'email' => $this->contact->email, 'vat_number' => $this->contact->vat_number])`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `project_id`: `$this->project_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `service_report`: `$this->whenLoaded('serviceReport', fn() => ['id' => $this->serviceReport->id, 'report_number' => $this->serviceReport->report_number, 'status' => $this->serviceReport->status])`
  - `attachments`: `ExpenseAttachmentResource::collection($this->whenLoaded('expenseAttachments'))`
  - `attachments_count`: `$this->whenCounted('expenseAttachments', $this->expense_attachments_count)`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ExpenseAttachmentResource`**:
    - `id`: `$this->id`
    - `expense_id`: `$this->expense_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `$this->size`
    - `is_receipt`: `$this->is_receipt`
    - `ocr_raw_text`: `$this->ocr_raw_text`
    - `download_url`: `route('expenses.attachments.download', ['id' => $this->expense_id, 'attachmentId' => $this->id])`
    - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Expense::class`
- **Service / Action Calls**: `$this->createExpense->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expenses/export`

- **Route Name**: `expenses.export`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Expenses\ExportExpensesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date', 'after_or_equal:date_from']`
    - `category_id`: `['nullable', 'uuid']`
    - `project_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `user_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', 'in:draft,submitted,approved,rejected,all']`
    - `format`: `['nullable', 'string', 'in:csv,json']`
    - `mark_as_exported`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, 'Expenses exported successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'export', Expense::class`
- **Service / Action Calls**: `$this->exportExpenses->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->query('format') === 'json')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expenses/reports/summary`

- **Route Name**: `expenses.summary`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `year`
  - `date_from`
  - `date_to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($report, 'Expense summary report generated successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Expense::class`
- **Service / Action Calls**: `$this->reportingService->getSummaryReport()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expenses/{id}`

- **Route Name**: `expenses.show`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `expense_number`: `$this->expense_number`
  - `date`: `$this->date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn() => ['id' => $this->category->id, 'code' => $this->category->code, 'name' => $this->category->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->category->translations->firstWhere('locale', 'en')?->label ?? $this->category->code])`
  - `amount_net`: `(float) $this->amount_net`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `amount_gross`: `(float) $this->amount_gross`
  - `currency`: `$this->currency`
  - `merchant_name`: `$this->merchant_name`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `is_billable`: `$this->is_billable`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `notes`: `$this->notes`
  - `accounting_exported_at`: `$this->accounting_exported_at?->toISOString()`
  - `is_exported`: `$this->isExported()`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? $this->contact->first_name . ' ' . $this->contact->last_name, 'email' => $this->contact->email, 'vat_number' => $this->contact->vat_number])`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `project_id`: `$this->project_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `service_report`: `$this->whenLoaded('serviceReport', fn() => ['id' => $this->serviceReport->id, 'report_number' => $this->serviceReport->report_number, 'status' => $this->serviceReport->status])`
  - `attachments`: `ExpenseAttachmentResource::collection($this->whenLoaded('expenseAttachments'))`
  - `attachments_count`: `$this->whenCounted('expenseAttachments', $this->expense_attachments_count)`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ExpenseAttachmentResource`**:
    - `id`: `$this->id`
    - `expense_id`: `$this->expense_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `$this->size`
    - `is_receipt`: `$this->is_receipt`
    - `ocr_raw_text`: `$this->ocr_raw_text`
    - `download_url`: `route('expenses.attachments.download', ['id' => $this->expense_id, 'attachmentId' => $this->id])`
    - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/expenses/{id}`

- **Route Name**: `expenses.update`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Expenses\UpdateExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category_id`: `['sometimes', 'required', 'uuid', Rule::exists('lookup_items', 'id')->where(function ($query) use ($expenseCategoryIds, $tenantId): void {
    $query->whereIn('category_id', $expenseCategoryIds)->where(fn($scope) => $scope->where('tenant_id', $tenantId)->orWhereNull('tenant_id'));
})]`
    - `date`: `['sometimes', 'required', 'date']`
    - `amount_gross`: `['sometimes', 'nullable', 'numeric', 'min:0.01']`
    - `amount_net`: `['sometimes', 'nullable', 'numeric', 'min:0']`
    - `tax_rate`: `['sometimes', 'nullable', 'numeric', 'min:0', 'max:100']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `merchant_name`: `['nullable', 'string', 'max:255']`
    - `payment_method`: `['sometimes', 'string', 'in:cash,credit_card,company_card,bank_transfer,reimbursement,other']`
    - `status`: `['sometimes', 'string', 'in:draft,submitted,approved,rejected']`
    - `is_billable`: `['sometimes', 'boolean']`
    - `is_reimbursable`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`
    - `user_id`: `[
    'nullable',
    'uuid',
    // A member of the active tenant, never a user of another company.
    Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId),
]`
    - `project_id`: `['nullable', 'uuid']`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`
    - `service_report_id`: `['nullable', 'uuid', Rule::exists('service_reports', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ExpenseResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `expense_number`: `$this->expense_number`
  - `date`: `$this->date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn() => ['id' => $this->category->id, 'code' => $this->category->code, 'name' => $this->category->translations->firstWhere('locale', app()->getLocale())?->label ?? $this->category->translations->firstWhere('locale', 'en')?->label ?? $this->category->code])`
  - `amount_net`: `(float) $this->amount_net`
  - `tax_rate`: `(float) $this->tax_rate`
  - `tax_amount`: `(float) $this->tax_amount`
  - `amount_gross`: `(float) $this->amount_gross`
  - `currency`: `$this->currency`
  - `merchant_name`: `$this->merchant_name`
  - `payment_method`: `$this->payment_method`
  - `status`: `$this->status`
  - `is_billable`: `$this->is_billable`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `notes`: `$this->notes`
  - `accounting_exported_at`: `$this->accounting_exported_at?->toISOString()`
  - `is_exported`: `$this->isExported()`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?? $this->contact->first_name . ' ' . $this->contact->last_name, 'email' => $this->contact->email, 'vat_number' => $this->contact->vat_number])`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `project_id`: `$this->project_id`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `service_report_id`: `$this->service_report_id`
  - `service_report`: `$this->whenLoaded('serviceReport', fn() => ['id' => $this->serviceReport->id, 'report_number' => $this->serviceReport->report_number, 'status' => $this->serviceReport->status])`
  - `attachments`: `ExpenseAttachmentResource::collection($this->whenLoaded('expenseAttachments'))`
  - `attachments_count`: `$this->whenCounted('expenseAttachments', $this->expense_attachments_count)`
  - `created_by`: `$this->created_by`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ExpenseAttachmentResource`**:
    - `id`: `$this->id`
    - `expense_id`: `$this->expense_id`
    - `original_name`: `$this->original_name`
    - `mime_type`: `$this->mime_type`
    - `size`: `$this->size`
    - `is_receipt`: `$this->is_receipt`
    - `ocr_raw_text`: `$this->ocr_raw_text`
    - `download_url`: `route('expenses.attachments.download', ['id' => $this->expense_id, 'attachmentId' => $this->id])`
    - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Service / Action Calls**: `$this->updateExpense->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/expenses/{id}`

- **Route Name**: `expenses.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: null, message: 'Expense deleted successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expenses/{id}/attachments`

- **Route Name**: `expenses.attachments.store`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@uploadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `is_receipt` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Expenses\UploadExpenseAttachmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required_without:files', 'file', 'mimes:jpeg,png,jpg,webp,heic,pdf', 'max:20480']`
    - `files`: `['required_without:file', 'array', 'max:10']`
    - `files.*`: `['file', 'mimes:jpeg,png,jpg,webp,heic,pdf', 'max:20480']`
    - `is_receipt`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ExpenseAttachmentResource`
  - `id`: `$this->id`
  - `expense_id`: `$this->expense_id`
  - `original_name`: `$this->original_name`
  - `mime_type`: `$this->mime_type`
  - `size`: `$this->size`
  - `is_receipt`: `$this->is_receipt`
  - `ocr_raw_text`: `$this->ocr_raw_text`
  - `download_url`: `route('expenses.attachments.download', ['id' => $this->expense_id, 'attachmentId' => $this->id])`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'uploadAttachment', $expense`
- **Service / Action Calls**: `$this->attachReceipt->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($file)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expenses/{id}/attachments/{attachmentId}/download`

- **Route Name**: `expenses.attachments.download`
- **Action**: `App\Http\Controllers\Api\V1\ExpenseController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`, `attachmentId`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/field-service/tickets`

- **Route Name**: `field-service.tickets`
- **Action**: `App\Http\Controllers\Api\V1\FieldServiceController@tickets`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $tickets, message: 'Tickets retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/field-service/work-orders`

- **Route Name**: `field-service.work-orders`
- **Action**: `App\Http\Controllers\Api\V1\FieldServiceController@workOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $orders, message: 'Work orders (Rapportini) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/field-service/work-orders`

- **Route Name**: `field-service.work-orders.store`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\FieldService\StoreWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `technician_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `date`: `[$presence, 'date']`
    - `started_at`: `['nullable', 'date']`
    - `ended_at`: `['nullable', 'date', 'after_or_equal:started_at']`
    - `intervention_address`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `lines`: `[$presence, 'array', 'min:1']`
    - `lines.*.type`: `['nullable', Rule::in(['labor', 'material', 'travel'])]`
    - `lines.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.description`: `['required', 'string', 'max:1000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\WorkOrderResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at', 'client_signature_path'])->all(), ['has_signature' => $this->client_signature_path !== null, 'client' => $this->whenLoaded('client', fn() => ['id' => $this->client->id, 'name' => $this->client->company_name ?: trim($this->client->first_name . ' ' . $this->client->last_name)]), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => $line->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/field-service/work-orders/{id}`

- **Route Name**: `field-service.work-orders.show`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\WorkOrderResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at', 'client_signature_path'])->all(), ['has_signature' => $this->client_signature_path !== null, 'client' => $this->whenLoaded('client', fn() => ['id' => $this->client->id, 'name' => $this->client->company_name ?: trim($this->client->first_name . ' ' . $this->client->last_name)]), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => $line->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/field-service/work-orders/{id}`

- **Route Name**: `field-service.work-orders.update`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\FieldService\StoreWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `technician_user_id`: `['nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `date`: `[$presence, 'date']`
    - `started_at`: `['nullable', 'date']`
    - `ended_at`: `['nullable', 'date', 'after_or_equal:started_at']`
    - `intervention_address`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:5000']`
    - `lines`: `[$presence, 'array', 'min:1']`
    - `lines.*.type`: `['nullable', Rule::in(['labor', 'material', 'travel'])]`
    - `lines.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.description`: `['required', 'string', 'max:1000']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\WorkOrderResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at', 'client_signature_path'])->all(), ['has_signature' => $this->client_signature_path !== null, 'client' => $this->whenLoaded('client', fn() => ['id' => $this->client->id, 'name' => $this->client->company_name ?: trim($this->client->first_name . ' ' . $this->client->last_name)]), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => $line->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/field-service/work-orders/{id}/complete`

- **Route Name**: `field-service.work-orders.complete`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\WorkOrderResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at', 'client_signature_path'])->all(), ['has_signature' => $this->client_signature_path !== null, 'client' => $this->whenLoaded('client', fn() => ['id' => $this->client->id, 'name' => $this->client->company_name ?: trim($this->client->first_name . ' ' . $this->client->last_name)]), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => $line->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/field-service/work-orders/{id}/invoice`

- **Route Name**: `field-service.work-orders.invoice`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->toInvoice->fromWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/field-service/work-orders/{id}/sign`

- **Route Name**: `field-service.work-orders.sign`
- **Action**: `App\Http\Controllers\Api\V1\FieldServiceController@signWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`, `App\Http\Middleware\MarkDeprecated:/api/v1/field-service/work-orders/{id}/signature`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `client_signed_by`: `['required', 'string', 'max:100']`
  - `signature_base64`: `['required', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: ['id' => $id, 'status' => 'signed'], message: 'Work order signed successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$order)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/field-service/work-orders/{id}/signature`

- **Route Name**: `field-service.work-orders.signature`
- **Action**: `App\Http\Controllers\Api\V1\WorkOrderController@signature`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\FieldService\SignWorkOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signed_by`: `['required', 'string', 'max:100']`
    - `signature_base64`: `['required', 'string', new PngSignature()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\WorkOrderResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at', 'client_signature_path'])->all(), ['has_signature' => $this->client_signature_path !== null, 'client' => $this->whenLoaded('client', fn() => ['id' => $this->client->id, 'name' => $this->client->company_name ?: trim($this->client->first_name . ' ' . $this->client->last_name)]), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => $line->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sign->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/vies/logs`

- **Route Name**: `fiscal.vies.logs`
- **Action**: `App\Http\Controllers\Api\V1\ViesValidationController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($logs, 'VIES log')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/vies/validate`

- **Route Name**: `fiscal.vies.validate`
- **Action**: `App\Http\Controllers\Api\V1\ViesValidationController@validate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crm`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Fiscal\ViesValidateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vat_number`: `['required', 'string', 'max:30']`
    - `country_code`: `['nullable', 'string', 'size:2']`
    - `contact_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result->toArray(), 'VIES validation completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contact`
- **Service / Action Calls**: `$this->vies->validate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('contact_id'))`
  - Branch: `if ($contact !== null && $result->status === VatValidationResult::STATUS_VALID)`
  - Branch: `catch (InvalidVatFormatException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-trade/customs-value`

- **Route Name**: `foreign-trade.customs-value`
- **Action**: `App\Http\Controllers\Api\V1\ForeignTradeController@customsValue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\CustomsValueRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `incoterm`: `['required', Rule::enum(Incoterm::class)]`
    - `goods_value`: `['required', 'numeric', 'min:0']`
    - `freight`: `['nullable', 'numeric', 'min:0']`
    - `insurance`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $value->toArray(), message: __('api.customs_origin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->customsValue->calculate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/foreign-trade/vat-regime`

- **Route Name**: `foreign-trade.vat-regime`
- **Action**: `App\Http\Controllers\Api\V1\ForeignTradeController@vatRegime`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:customs`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\VatRegimeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `tenant_country`: `['required', 'string', 'size:2']`
    - `counterparty_country`: `['required', 'string', 'size:2']`
    - `counterparty_vat_taxable`: `['sometimes', 'boolean']`
    - `is_purchase`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->regimes->resolve((string) $data['tenant_country'], (string) $data['counterparty_country'], (bool) ($data['counterparty_vat_taxable'] ?? true), (bool) ($data['is_purchase'] ?? false)), message: __('api.customs_origin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->regimes->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/health/ready`

- **Route Name**: `health.ready`
- **Action**: `App\Http\Controllers\Api\V1\HealthController@ready`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:health`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json(['status' => $ready ? 'ok' : 'degraded', 'checks' => $checks], $ready ? Response::HTTP_OK : Response::HTTP_SERVICE_UNAVAILABLE)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/frontalieri`

- **Route Name**: `hr.frontalieri`
- **Action**: `App\Http\Controllers\Api\V1\HrController@frontalieri`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $frontalieri, message: 'Cross-border commuters (Frontalieri IT-CH) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/hr/withholding-taxes`

- **Route Name**: `hr.withholding-taxes`
- **Action**: `App\Http\Controllers\Api\V1\HrController@withholdingTaxes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:hr`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $rates, message: 'Withholding tax rates and cross-border parameters')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match (strtoupper((string) $tenant?->country)) => 'CH'`
  - Branch: `match (strtoupper((string) $tenant?->country)) => 'IT'`
  - Branch: `match (strtoupper((string) $tenant?->country)) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/delivery-notes`

- **Route Name**: `inventory.delivery-notes`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@deliveryNotes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $ddts, message: 'Delivery notes (DDT) retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/products`

- **Route Name**: `inventory.products`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@products`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $products, message: 'Products retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/products`

- **Route Name**: `inventory.products.store`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@storeProduct`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\StoreProductRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sku`: `['required', 'string', 'max:50']`
    - `barcode`: `['nullable', 'string', 'max:50']`
    - `name`: `['required', 'string']`
    - `description`: `['nullable', 'string']`
    - `unit_measure`: `['required', 'string', 'max:10']`
    - `cost_price`: `['required', 'numeric', 'min:0']`
    - `sale_price`: `['required', 'numeric', 'min:0']`
    - `tax_rate`: `['required', 'numeric', 'min:0']`
    - `hs_code`: `['nullable', 'string']`
    - `min_stock`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: $product, message: 'Product created successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/products/{id}`

- **Route Name**: `inventory.products.show`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@showProduct`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: $product, message: 'Product retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/inventory/products/{id}`

- **Route Name**: `inventory.products.update`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@updateProduct`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Inventory\UpdateProductRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sku`: `['sometimes', 'string', 'max:50', Rule::unique('products', 'sku')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))]`
    - `barcode`: `['nullable', 'string', 'max:50']`
    - `name`: `['sometimes', 'string']`
    - `description`: `['nullable', 'string']`
    - `unit_measure`: `['sometimes', 'string', 'max:10']`
    - `cost_price`: `['sometimes', 'numeric', 'min:0']`
    - `sale_price`: `['sometimes', 'numeric', 'min:0']`
    - `tax_rate`: `['sometimes', 'numeric', 'min:0']`
    - `hs_code`: `['nullable', 'string']`
    - `track_inventory`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `min_stock`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: $product->refresh(), message: __('inventory.messages.product_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/inventory/products/{id}`

- **Route Name**: `inventory.products.destroy`
- **Action**: `App\Http\Controllers\Api\V1\InventoryController@destroyProduct`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: null, message: 'Product deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/inventory/stock-adjustments`

- **Route Name**: `inventory.stock-adjustments.store`
- **Action**: `App\Http\Controllers\Api\V1\StockController@adjust`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`, `App\Http\Middleware\MarkDeprecated:/api/v1/inventory/adjustments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Retail\StockAdjustmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `quantity`: `['required', 'numeric', 'not_in:0']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stock->assertReceivable()`, `$this->stock->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$product->track_inventory)`
  - Branch: `if ((float) $data['quantity'] > 0)`
  - Branch: `if ($movement === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/inventory/stock-levels`

- **Route Name**: `inventory.stock-levels`
- **Action**: `App\Http\Controllers\Api\V1\StockController@levels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:inventory`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->stock->levels($request->query('warehouse_id'))->all(), __('stock.messages.levels'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->stock->levels()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/lookups/translations`

- **Route Name**: `lookups.saveTranslation`
- **Action**: `App\Http\Controllers\Api\LookupController@saveTranslation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Lookups\SaveLookupTranslationRequest`
  - `authorize()`: `return $this->mayTargetRequestedScope();`
  - **Regole**:
    - `lookup_item_id`: `['required', 'uuid', $this->tenantExists('lookup_items')]`
    - `locale`: `['required', 'string', 'max:5']`
    - `label`: `['required', 'string', 'max:255']`
    - `short_label`: `['nullable', 'string', 'max:15']`
    - `description`: `['nullable', 'string']`
    - `tenant_id`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Lookup translation saved successfully.', 'data' => $translation], Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($item && $item->category)`
  - Branch: `if ($tenantId)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/lookups/{category_code}`

- **Route Name**: `lookups.getByCategory`
- **Action**: `App\Http\Controllers\Api\LookupController@getByCategory`
- **Middleware**: `api`

#### Parametri di Route e Query String
- **Route Params**: `category_code`
- **Query/Input Estratti**:
  - `locale` (default: `Translation::DEFAULT_LOCALE`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['message' => "Lookup category '{$category_code}' not found."], Response::HTTP_NOT_FOUND)`
- **Inline Response**: `response()->json($items)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'translations'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$category)`
  - Branch: `if ($tenantId)`
  - Branch: `if (!$translation)`
  - Branch: `if (!$translation)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/loyalty-cards`

- **Route Name**: `loyalty-cards.index`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/loyalty-cards`

- **Route Name**: `loyalty-cards.store`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Operations\StoreLoyaltyCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `card_number`: `['nullable', 'string', 'max:50', Rule::unique('loyalty_cards', 'card_number')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `type`: `[$creating ? 'required' : 'sometimes', Rule::in(['loyalty', 'voucher', 'prepaid'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['sometimes', Rule::in(['active', 'blocked'])]`
    - `expires_at`: `['nullable', 'date']`
    - `initial_balance`: `[Rule::prohibitedIf(!$creating), 'nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->numbering->next()`, `$this->applyTransaction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($initial > 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/loyalty-cards/{id}`

- **Route Name**: `loyalty-cards.show`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `PUT|PATCH /api/v1/loyalty-cards/{id}`

- **Route Name**: `loyalty-cards.update`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Operations\StoreLoyaltyCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `card_number`: `['nullable', 'string', 'max:50', Rule::unique('loyalty_cards', 'card_number')->where('tenant_id', $tenantId)->ignore($this->route('id'))]`
    - `type`: `[$creating ? 'required' : 'sometimes', Rule::in(['loyalty', 'voucher', 'prepaid'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['sometimes', Rule::in(['active', 'blocked'])]`
    - `expires_at`: `['nullable', 'date']`
    - `initial_balance`: `[Rule::prohibitedIf(!$creating), 'nullable', 'numeric', 'min:0']`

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

### `DELETE /api/v1/loyalty-cards/{id}`

- **Route Name**: `loyalty-cards.destroy`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/loyalty-cards/{id}/transactions`

- **Route Name**: `loyalty-cards.transactions.index`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/loyalty-cards/{id}/transactions`

- **Route Name**: `loyalty-cards.transactions.store`
- **Action**: `App\Http\Controllers\Api\V1\LoyaltyCardController@storeTransaction`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Operations\StoreLoyaltyTransactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `type`: `['required', Rule::in(['earn', 'redeem', 'topup', 'adjust'])]`
    - `amount`: `['required', 'numeric', $this->input('type') === 'adjust' ? 'not_in:0' : 'gt:0']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `invoice_id`: `['nullable', 'uuid', Rule::exists('invoices', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->applyTransaction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/professionals/cases`

- **Route Name**: `professionals.cases`
- **Action**: `App\Http\Controllers\Api\V1\ProfessionalsController@cases`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/professionals/fee-notes`

- **Route Name**: `professionals.fee-notes`
- **Action**: `App\Http\Controllers\Api\V1\ProfessionalsController@feeNotes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/professionals/fee-notes`

- **Route Name**: `professionals.fee-notes.store`
- **Action**: `App\Http\Controllers\Api\V1\ProfessionalsController@storeFeeNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Professionals\StoreFeeNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_case_id`: `['nullable', 'uuid', $this->ofTenant('legal_cases')]`
    - `client_id`: `['required', 'uuid', $this->ofTenant('contacts')]`
    - `note_number`: `['required', 'string']`
    - `date`: `['required', 'date']`
    - `taxable_fees`: `['required', 'numeric', 'min:0']`
    - `cpa_rate`: `['nullable', 'numeric', 'min:0', 'max:10']`
    - `ritenuta_rate`: `['nullable', 'numeric', 'min:0', 'max:30']`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:25']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $feeNote->id, 'taxable_fees' => (float) $taxable, 'cassa_previdenza' => (float) $cpa, 'vat' => (float) $vat, 'ritenuta_acconto' => (float) $ritenuta, 'net_payable' => (float) $netPayable], message: 'Fee note (Parcella) created', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/professionals/time-logs`

- **Route Name**: `professionals.time-logs`
- **Action**: `App\Http\Controllers\Api\V1\ProfessionalsController@timeLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `from`
  - `to`
  - `is_billed`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/professionals/time-logs`

- **Route Name**: `professionals.time-logs.store`
- **Action**: `App\Http\Controllers\Api\V1\ProfessionalsController@logActivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:professionals`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Professionals\LogBillableActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_case_id`: `['required', 'uuid', $this->ofTenant('legal_cases')]`
    - `date`: `['required', 'date']`
    - `duration_minutes`: `['required', 'integer', 'min:1']`
    - `hourly_rate`: `['required', 'numeric', 'min:0']`
    - `description`: `['required', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $activity->id, 'fee_amount' => (float) $fee], message: 'Billable time logged successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/cost-rules`

- **Route Name**: `purchases.cost-rules.index`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(SupplierCostRule::query()->orderBy('supplier_id')->get(), 'Cost rules retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/cost-rules`

- **Route Name**: `purchases.cost-rules.store`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `supplier_id`: `['required', 'uuid', $this->inTenant('contacts')]`
  - `keyword`: `['nullable', 'string', 'min:2', 'max:100']`
  - `cost_account_id`: `['required', 'uuid', $this->inTenant('chart_of_accounts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(SupplierCostRule::create($data), 'Cost rule created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/purchases/cost-rules/{id}`

- **Route Name**: `purchases.cost-rules.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Cost rule deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/export-pain001`

- **Route Name**: `purchases.export-pain001`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@exportPain001`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `invoice_ids`: `['required', 'array', 'min:1']`
  - `format`: `['required', 'in:sepa_pain_001_it,iso_pain_001_ch']`
  - `execution_date`: `['nullable', 'date']`
  - `bank_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->paymentFiles->export($validated, (string) $request->user()?->id, $request->ip()), message: 'ISO 20022 pain.001 XML generated successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->paymentFiles->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/goods-receipts`

- **Route Name**: `purchases.goods-receipts.index`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@receipts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/goods-receipts/{id}`

- **Route Name**: `purchases.goods-receipts.show`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@showReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/orders`

- **Route Name**: `purchases.orders`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@orders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $orders, message: 'Purchase orders retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/orders`

- **Route Name**: `purchases.orders.store`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\StorePurchaseOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))->whereIn('type', ['supplier', 'both'])]`
    - `date`: `[$presence, 'date']`
    - `delivery_due_date`: `['nullable', 'date', 'after_or_equal:date']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `[$presence, 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/orders/{id}`

- **Route Name**: `purchases.orders.show`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/purchases/orders/{id}`

- **Route Name**: `purchases.orders.update`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\StorePurchaseOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))->whereIn('type', ['supplier', 'both'])]`
    - `date`: `[$presence, 'date']`
    - `delivery_due_date`: `['nullable', 'date', 'after_or_equal:date']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `[$presence, 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/orders/{id}/confirm`

- **Route Name**: `purchases.orders.confirm`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->save->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/orders/{id}/receive`

- **Route Name**: `purchases.orders.receive`
- **Action**: `App\Http\Controllers\Api\V1\PurchaseOrderController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\ReceiveGoodsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array']`
    - `lines.*`: `['numeric', 'gt:0']`
    - `date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receiveGoods->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/passive-invoices`

- **Route Name**: `purchases.passive-invoices`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@passiveInvoices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `App\Http\Middleware\AuditSensitiveAccess:PassiveInvoice,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $invoices, message: 'Passive invoices retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/passive-invoices/import-sdi`

- **Route Name**: `purchases.passive-invoices.import-sdi`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@importSdi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `App\Http\Middleware\MarkDeprecated:/api/v1/purchases/passive-invoices/receive-xml`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `xml_file`: `['required', 'file', 'mimes:xml,txt', 'max:10240']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $first->id, 'invoice_number' => $first->invoice_number, 'date' => $first->date->toDateString(), 'total_amount' => $first->total_amount, 'supplier' => $first->supplier?->company_name, 'duplicate' => !$created, 'documents' => count($results)], message: 'Italian FatturaPA XML parsed and registered successfully', statusCode: $created ? Response::HTTP_CREATED : Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/passive-invoices/receive-xml`

- **Route Name**: `purchases.passive-invoices.receive-xml`
- **Action**: `App\Http\Controllers\Api\V1\SupplierInvoiceController@receiveXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\UploadPassiveInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:xml,p7m,txt', 'extensions:xml,p7m,txt']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->receive->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/passive-invoices/scan-qr-bill`

- **Route Name**: `purchases.passive-invoices.scan-qr-bill`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@scanQrBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `qr_payload`: `['required', 'string']`
  - `total_tax`: `['nullable', 'numeric', 'min:0']`
  - `exchange_rate`: `['nullable', 'numeric', 'min:0.000001']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['id' => $existing->id, 'creditor' => $creditorName, 'qr_iban' => $qrIban, 'is_qr_iban' => $bill->isQrIban, 'reference_type' => $referenceType, 'reference' => $scorRef, 'scor_reference' => $scorRef, 'amount' => $amount, 'currency' => $currency, 'duplicate' => true], message: 'Swiss QR-Bill already recorded')`
- **Inline Response**: `successResponse(data: ['id' => $passiveInvoice->id, 'creditor' => $creditorName, 'qr_iban' => $qrIban, 'is_qr_iban' => $bill->isQrIban, 'reference_type' => $referenceType, 'reference' => $scorRef, 'scor_reference' => $scorRef, 'amount' => $amount, 'currency' => $currency, 'duplicate' => false], message: 'Swiss QR-Bill scanned and recorded', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->passiveInvoices->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$bill->valid)`
  - Branch: `if ($existing !== null)`
  - Branch: `catch (QrBillParseException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/passive-invoices/{id}/self-invoice`

- **Route Name**: `purchases.passive-invoices.self-invoice`
- **Action**: `App\Http\Controllers\Api\V1\SupplierInvoiceController@selfInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\StoreSelfInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', Rule::enum(TipoDocumento::class)]`
    - `date`: `['required', 'date']`
    - `tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `vat_nature`: `['nullable', Rule::in(NaturaIva::issuable()), 'required_if:tax_rate,0']`
    - `description`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/requests`

- **Route Name**: `purchases.requests`
- **Action**: `App\Http\Controllers\Api\V1\PurchasesController@requests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $requests, message: 'Purchase requests retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/supplier-invoices`

- **Route Name**: `purchases.supplier-invoices.index`
- **Action**: `App\Http\Controllers\Api\V1\SupplierInvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `document_type`
  - `payment_status`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/supplier-invoices/{id}`

- **Route Name**: `purchases.supplier-invoices.show`
- **Action**: `App\Http\Controllers\Api\V1\SupplierInvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'supplier'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/purchases/supplier-invoices/{id}/cost-account`

- **Route Name**: `purchases.supplier-invoices.cost-account`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@overrideCostAccount`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cost_account_id`: `['required', 'uuid', $this->inTenant('chart_of_accounts')]`
  - `line_ids`: `['nullable', 'array']`
  - `line_ids.*`: `['uuid', Rule::exists('passive_invoice_lines', 'id')->where('passive_invoice_id', $invoice->id)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($reclassify->execute($invoice, $data['cost_account_id'], $data['line_ids'] ?? []), 'Cost account updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/purchases/supplier-invoices/{id}/lines`

- **Route Name**: `purchases.supplier-invoices.lines`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(PassiveInvoice::findOrFail($id)->lines()->get(), 'Supplier invoice lines retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/purchases/supplier-invoices/{id}/lines/{lineId}/competence`

- **Route Name**: `purchases.supplier-invoices.lines.competence`
- **Action**: `App\Http\Controllers\Api\V1\SupplierCostRuleController@updateLineCompetence`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Purchases\UpdatePassiveInvoiceLineCompetenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->competenceDateRules();`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($line->refresh(), 'Competence dates updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/purchases/supplier-invoices/{id}/mark-paid`

- **Route Name**: `purchases.supplier-invoices.mark-paid`
- **Action**: `App\Http\Controllers\Api\V1\SupplierInvoiceController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->events->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($invoice->document_type === 'TD04')`
  - Branch: `if ($invoice->payment_status === 'paid')`
  - Branch: `if ($invoice->isPaymentBlocked())`
  - Branch: `if ($open > 0)`
  - Branch: `else (ramo negativo di `$open > 0`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rent/bookings`

- **Route Name**: `rent.bookings`
- **Action**: `App\Http\Controllers\Api\V1\FleetRentalController@bookings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $rows, message: 'Rental bookings retrieved', meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['rentalVehicle.vehicle', 'client']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rent/check-in-inspection`

- **Route Name**: `rent.check-in-inspection`
- **Action**: `App\Http\Controllers\Api\V1\FleetRentalController@checkInInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\FleetRental\DamageInspectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rental_booking_id`: `['required', 'uuid']`
    - `mileage`: `['required', 'integer', 'min:0']`
    - `fuel_level`: `['required', 'string']`
    - `damage_markers`: `['nullable', 'array']`
    - `photos`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['inspection_id' => $inspection->id, 'type' => 'check_in'], message: 'Check-in inspection recorded', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/rent/check-out-inspection`

- **Route Name**: `rent.check-out-inspection`
- **Action**: `App\Http\Controllers\Api\V1\FleetRentalController@checkOutInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\FleetRental\DamageInspectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rental_booking_id`: `['required', 'uuid']`
    - `mileage`: `['required', 'integer', 'min:0']`
    - `fuel_level`: `['required', 'string']`
    - `damage_markers`: `['nullable', 'array']`
    - `photos`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['inspection_id' => $inspection->id, 'type' => 'check_out'], message: 'Check-out inspection recorded', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/rent/vehicles`

- **Route Name**: `rent.vehicles`
- **Action**: `App\Http\Controllers\Api\V1\FleetRentalController@vehicles`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:automotive`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $rows, message: 'Rental fleet vehicles retrieved', meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['vehicle', 'bookings' => fn($query) => $query->where('status', 'active')->with('client')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/sales`

- **Route Name**: `retail.pos.sales.store`
- **Action**: `App\Http\Controllers\Api\V1\PosSaleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Retail\StorePosSaleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pos_session_id`: `['required', 'uuid', Rule::exists('pos_sessions', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `loyalty_card_id`: `['nullable', 'required_if:payment_method,prepaid', 'uuid', Rule::exists('loyalty_cards', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `payment_method`: `['required', Rule::in(['cash', 'card', 'mixed', 'prepaid'])]`
    - `cash_amount`: `['nullable', 'required_if:payment_method,mixed', 'numeric', 'gt:0']`
    - `cash_tendered`: `['nullable', 'numeric', 'min:0']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required_without:items.*.product_id', 'nullable', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required_without:items.*.product_id', 'nullable', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required_without:items.*.product_id', 'nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['cash_tendered']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/retail/pos/sales/{id}`

- **Route Name**: `retail.pos.sales.show`
- **Action**: `App\Http\Controllers\Api\V1\PosSaleController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/sales/{id}/refund`

- **Route Name**: `retail.pos.sales.refund`
- **Action**: `App\Http\Controllers\Api\V1\PosSaleController@refund`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/sales/{id}/rt-transmit`

- **Route Name**: `retail.pos.sales.rt-transmit`
- **Action**: `App\Http\Controllers\Api\V1\PosSaleController@rtTransmit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\RtFiscalReceiptResource`
  - `__spread_0__`: `$this->resource->attributesToArray()`
  - `simulated`: `$this->isSimulated()`
  - `reached_tax_authority`: `$this->reachedTaxAuthority()`
  - `notice`: `$this->isSimulated() ? __('pos.rt_simulated_notice') : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($receipt->rt_status) => RtFiscalReceipt::StatusSimulated`
  - Branch: `match ($receipt->rt_status) => RtFiscalReceipt::StatusTransmitted`
  - Branch: `match ($receipt->rt_status) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/retail/pos/sessions`

- **Route Name**: `retail.pos.sessions`
- **Action**: `App\Http\Controllers\Api\V1\PosSessionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $sessions, message: 'POS sessions retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/sessions`

- **Route Name**: `retail.pos.sessions.store`
- **Action**: `App\Http\Controllers\Api\V1\PosSessionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Retail\OpenPosSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `pos_terminal_id`: `['required', 'uuid', Rule::exists('pos_terminals', 'id')->where(fn($query) => $query->where('tenant_id', app(TenantContext::class)->getTenantId())->orWhereNull('tenant_id'))]`
    - `opening_float`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/sessions/{id}/close`

- **Route Name**: `retail.pos.sessions.close`
- **Action**: `App\Http\Controllers\Api\V1\PosSessionController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Retail\ClosePosSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `closing_cash`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/retail/pos/sessions/{id}/report`

- **Route Name**: `retail.pos.sessions.report`
- **Action**: `App\Http\Controllers\Api\V1\PosSessionController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($report->build(PosSession::findOrFail($id)), __('pos.messages.session_report'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/retail/pos/terminals`

- **Route Name**: `retail.pos.terminals.index`
- **Action**: `App\Http\Controllers\Api\V1\PosTerminalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/retail/pos/terminals`

- **Route Name**: `retail.pos.terminals.store`
- **Action**: `App\Http\Controllers\Api\V1\PosTerminalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_retail`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Retail\StorePosTerminalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `terminal_code`: `['required', 'string', 'max:50', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `name`: `['required', 'string', 'max:255']`
    - `hardware_serial`: `['nullable', 'string', 'max:100']`
    - `rt_serial_number`: `['nullable', 'string', 'max:50']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/backorders`

- **Route Name**: `sales.backorders.index`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@backorders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\BackorderIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($lines, __('sales.messages.backorders_list'), meta: ['current_page' => $page->currentPage(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/delivery-notes`

- **Route Name**: `sales.delivery-notes.index`
- **Action**: `App\Http\Controllers\Api\V1\DeliveryNoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `15`)
  - `billable`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\DeliveryNoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::DeliveryNote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->show_prices ? $item->toArray() : collect($item->toArray())->except(['unit_price', 'tax_rate'])->all())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DeliveryNote::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/delivery-notes/{id}`

- **Route Name**: `sales.delivery-notes.show`
- **Action**: `App\Http\Controllers\Api\V1\DeliveryNoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\DeliveryNoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::DeliveryNote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->show_prices ? $item->toArray() : collect($item->toArray())->except(['unit_price', 'tax_rate'])->all())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $note`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/delivery-notes/{id}`

- **Route Name**: `sales.delivery-notes.destroy`
- **Action**: `App\Http\Controllers\Api\V1\DeliveryNoteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('sales.messages.delivery_note_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $note`
- **Service / Action Calls**: `$this->fulfillment->deleteDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/delivery-notes/{id}/invoice`

- **Route Name**: `sales.delivery-notes.invoice`
- **Action**: `App\Http\Controllers\Api\V1\DeliveryNoteController@createInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'invoice', $note`
- **Service / Action Calls**: `$this->toInvoice->fromDeliveryNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/discount-policies`

- **Route Name**: `sales.discount-policies.index`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\DiscountPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `value`: `(string) $this->value`
  - `min_order_amount`: `self::decimalOrNull($this->resource->getAttribute('min_order_amount'))`
  - `min_quantity`: `self::decimalOrNull($this->resource->getAttribute('min_quantity'))`
  - `valid_from`: `self::dateOrNull($this->resource->getRawOriginal('valid_from'))`
  - `valid_to`: `self::dateOrNull($this->resource->getRawOriginal('valid_to'))`
  - `is_active`: `(bool) $this->is_active`
  - `priority`: `(int) $this->priority`
  - `is_stackable`: `(bool) $this->is_stackable`
  - `auto_apply`: `(bool) $this->auto_apply`
  - `contact_id`: `$this->contact_id`
  - `rules`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(DiscountPolicyRule $rule): array => ['id' => $rule->id, 'product_id' => $rule->product_id, 'customer_group_id' => $rule->customer_group_id, 'contact_id' => $rule->contact_id, 'min_threshold' => self::decimalOrNull($rule->getAttribute('min_threshold')), 'discount_percent' => self::decimalOrNull($rule->getAttribute('discount_percent')), 'discount_fixed_amount' => self::decimalOrNull($rule->getAttribute('discount_fixed_amount'))])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/discount-policies`

- **Route Name**: `sales.discount-policies.store`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreDiscountPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:50', Rule::unique('discount_policies', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($policyId)]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `discount_type`: `[$presence, Rule::in(['percentage', 'fixed_amount'])]`
    - `value`: `[$presence, 'numeric', 'min:0', 'max:999999999', 'decimal:0,4']`
    - `min_order_amount`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `min_quantity`: `['nullable', 'numeric', 'min:0', 'decimal:0,4']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_stackable`: `['sometimes', 'boolean']`
    - `auto_apply`: `['sometimes', 'boolean']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `rules`: `['sometimes', 'array', 'max:200']`
    - `rules.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `rules.*.customer_group_id`: `['nullable', 'uuid', $this->tenantOwns('customer_groups')]`
    - `rules.*.contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `rules.*.min_threshold`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `rules.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,2']`
    - `rules.*.discount_fixed_amount`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\DiscountPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `value`: `(string) $this->value`
  - `min_order_amount`: `self::decimalOrNull($this->resource->getAttribute('min_order_amount'))`
  - `min_quantity`: `self::decimalOrNull($this->resource->getAttribute('min_quantity'))`
  - `valid_from`: `self::dateOrNull($this->resource->getRawOriginal('valid_from'))`
  - `valid_to`: `self::dateOrNull($this->resource->getRawOriginal('valid_to'))`
  - `is_active`: `(bool) $this->is_active`
  - `priority`: `(int) $this->priority`
  - `is_stackable`: `(bool) $this->is_stackable`
  - `auto_apply`: `(bool) $this->auto_apply`
  - `contact_id`: `$this->contact_id`
  - `rules`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(DiscountPolicyRule $rule): array => ['id' => $rule->id, 'product_id' => $rule->product_id, 'customer_group_id' => $rule->customer_group_id, 'contact_id' => $rule->contact_id, 'min_threshold' => self::decimalOrNull($rule->getAttribute('min_threshold')), 'discount_percent' => self::decimalOrNull($rule->getAttribute('discount_percent')), 'discount_fixed_amount' => self::decimalOrNull($rule->getAttribute('discount_fixed_amount'))])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', DiscountPolicy::class`
- **Service / Action Calls**: `$this->policies->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/discount-policies/{id}`

- **Route Name**: `sales.discount-policies.show`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\DiscountPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `value`: `(string) $this->value`
  - `min_order_amount`: `self::decimalOrNull($this->resource->getAttribute('min_order_amount'))`
  - `min_quantity`: `self::decimalOrNull($this->resource->getAttribute('min_quantity'))`
  - `valid_from`: `self::dateOrNull($this->resource->getRawOriginal('valid_from'))`
  - `valid_to`: `self::dateOrNull($this->resource->getRawOriginal('valid_to'))`
  - `is_active`: `(bool) $this->is_active`
  - `priority`: `(int) $this->priority`
  - `is_stackable`: `(bool) $this->is_stackable`
  - `auto_apply`: `(bool) $this->auto_apply`
  - `contact_id`: `$this->contact_id`
  - `rules`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(DiscountPolicyRule $rule): array => ['id' => $rule->id, 'product_id' => $rule->product_id, 'customer_group_id' => $rule->customer_group_id, 'contact_id' => $rule->contact_id, 'min_threshold' => self::decimalOrNull($rule->getAttribute('min_threshold')), 'discount_percent' => self::decimalOrNull($rule->getAttribute('discount_percent')), 'discount_fixed_amount' => self::decimalOrNull($rule->getAttribute('discount_fixed_amount'))])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'rules'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/sales/discount-policies/{id}`

- **Route Name**: `sales.discount-policies.update`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreDiscountPolicyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$presence, 'string', 'max:50', Rule::unique('discount_policies', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($policyId)]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `discount_type`: `[$presence, Rule::in(['percentage', 'fixed_amount'])]`
    - `value`: `[$presence, 'numeric', 'min:0', 'max:999999999', 'decimal:0,4']`
    - `min_order_amount`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `min_quantity`: `['nullable', 'numeric', 'min:0', 'decimal:0,4']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['sometimes', 'boolean']`
    - `priority`: `['sometimes', 'integer', 'min:0', 'max:100000']`
    - `is_stackable`: `['sometimes', 'boolean']`
    - `auto_apply`: `['sometimes', 'boolean']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `rules`: `['sometimes', 'array', 'max:200']`
    - `rules.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `rules.*.customer_group_id`: `['nullable', 'uuid', $this->tenantOwns('customer_groups')]`
    - `rules.*.contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `rules.*.min_threshold`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `rules.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100', 'decimal:0,2']`
    - `rules.*.discount_fixed_amount`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\DiscountPolicyResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `discount_type`: `$this->discount_type`
  - `value`: `(string) $this->value`
  - `min_order_amount`: `self::decimalOrNull($this->resource->getAttribute('min_order_amount'))`
  - `min_quantity`: `self::decimalOrNull($this->resource->getAttribute('min_quantity'))`
  - `valid_from`: `self::dateOrNull($this->resource->getRawOriginal('valid_from'))`
  - `valid_to`: `self::dateOrNull($this->resource->getRawOriginal('valid_to'))`
  - `is_active`: `(bool) $this->is_active`
  - `priority`: `(int) $this->priority`
  - `is_stackable`: `(bool) $this->is_stackable`
  - `auto_apply`: `(bool) $this->auto_apply`
  - `contact_id`: `$this->contact_id`
  - `rules`: `$this->whenLoaded('rules', fn(): array => $this->rules->map(static fn(DiscountPolicyRule $rule): array => ['id' => $rule->id, 'product_id' => $rule->product_id, 'customer_group_id' => $rule->customer_group_id, 'contact_id' => $rule->contact_id, 'min_threshold' => self::decimalOrNull($rule->getAttribute('min_threshold')), 'discount_percent' => self::decimalOrNull($rule->getAttribute('discount_percent')), 'discount_fixed_amount' => self::decimalOrNull($rule->getAttribute('discount_fixed_amount'))])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', DiscountPolicy::class`
- **Service / Action Calls**: `$this->policies->save()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/discount-policies/{id}`

- **Route Name**: `sales.discount-policies.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('sales.messages.discount_policy_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', DiscountPolicy::class`
- **Service / Action Calls**: `$this->policies->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices`

- **Route Name**: `sales.invoices.index`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `payment_status`
  - `jurisdiction`
  - `search`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Invoice::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('payment_status'))`
  - Branch: `if ($request->filled('jurisdiction'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices`

- **Route Name**: `sales.invoices.store`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\StoreInvoiceRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `$this->normalizePublicAdministrationInput();`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `invoice_type`: `['required', Rule::in(['standard', 'sdi_electronic', 'ch_qr_bill', 'credit_note', 'proforma'])]`
    - `invoice_number`: `['exclude']`
    - `related_invoice_id`: `['nullable', 'uuid', Rule::exists('invoices', 'id')->where('tenant_id', $tenantId)]`
    - `date`: `['required', 'date']`
    - `due_date`: `['nullable', 'date', 'after_or_equal:date']`
    - `currency`: `['required', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'min:0.000001']`
    - `payment_term_id`: `['nullable', 'uuid', Rule::exists('payment_terms', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `jurisdiction`: `['required', Rule::in(['IT', 'CH'])]`
    - `split_payment`: `['nullable', 'boolean']`
    - `reverse_charge`: `['nullable', 'boolean']`
    - `sdi_simplified`: `['nullable', 'boolean']`
    - `sdi_vehicle`: `['nullable', 'array']`
    - `sdi_vehicle.date`: `['required_with:sdi_vehicle', 'date']`
    - `sdi_vehicle.mileage`: `['nullable', 'string', 'max:15']`
    - `sdi_extra`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `locale`: `['nullable', 'string', 'in:it-CH,de-CH,fr-CH,it-IT,en']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.sdi_data`: `['nullable', 'array']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.taric_code`: `['nullable', 'string', 'regex:/^\d{6}(\d{2}(\d{2})?)?$/']`
    - `items.*.country_of_origin`: `['nullable', 'string', 'size:2']`
    - `items.*.origin_type`: `['nullable', Rule::enum(CustomsOriginType::class)]`
    - `items.*.made_in_label`: `['nullable', 'string', 'max:255']`
    - `free_trade_agreement_id`: `['nullable', 'uuid', Rule::exists('free_trade_agreements', 'id')]`
    - `origin_declaration_text`: `['nullable', 'string', 'max:2000']`
    - `duty_exemption_eligible`: `['nullable', 'boolean']`
    - `incoterm`: `['nullable', Rule::enum(Incoterm::class)]`
    - `incoterm_place`: `['nullable', 'string', 'max:100']`
    - `freight_amount`: `['nullable', 'numeric', 'min:0']`
    - `insurance_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Invoice::class`
- **Service / Action Calls**: `$this->invoiceService->createInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/send-sdi-bulk`

- **Route Name**: `sales.invoices.send-sdi-bulk`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceSdiController@sendBulk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `invoice_ids`: `['required', 'array', 'min:1', 'max:100']`
  - `invoice_ids.*`: `['required', 'uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['sent' => $sent, 'failed' => count($results) - $sent, 'results' => $results], __('sdi.messages.bulk_sent'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}`

- **Route Name**: `sales.invoices.show`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `App\Http\Middleware\AuditSensitiveAccess:Invoice,VIEWED`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/sales/invoices/{id}`

- **Route Name**: `sales.invoices.update`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\UpdateInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`
    - `locale`: `['sometimes', 'string', 'in:it-CH,de-CH,fr-CH,it-IT,en']`
    - `due_date`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('due_date', $changes))`
  - Branch: `if ($invoice->status === InvoiceStatus::Posted->value)`
  - Branch: `if ($changes['due_date'] !== null && $invoiceDate->gt(Carbon::parse((string) $changes['due_date'])))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/invoices/{id}`

- **Route Name**: `sales.invoices.destroy`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Invoice deleted successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/convert-proforma`

- **Route Name**: `sales.invoices.convert-proforma`
- **Action**: `App\Http\Controllers\Api\V1\InvoicePaymentController@convertProforma`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $invoice`
- **Service / Action Calls**: `$this->toInvoice->fromProforma()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/cross-border-readiness`

- **Route Name**: `sales.invoices.cross-border-readiness`
- **Action**: `App\Http\Controllers\Api\V1\ForeignTradeController@readiness`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: $this->readiness->checkInvoice($invoice), message: __('api.customs_origin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->readiness->checkInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/download-qr-bill`

- **Route Name**: `sales.invoices.download-qr-bill`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@downloadQrBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `App\Http\Middleware\MarkDeprecated:/api/v1/sales/invoices/{id}/qr-bill`, `App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,swiss-qr-bill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'download', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (QrBillGenerationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/evaluate-customs-origin`

- **Route Name**: `sales.invoices.evaluate-customs-origin`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceCustomsOriginController@evaluate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `apply`
  - `locale`
  - `customs_auth_number`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Customs\EvaluateCustomsOriginRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `customs_auth_number`: `['nullable', 'string', 'max:50']`
    - `apply`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: [...$result['evaluation']->toArray(), 'locale' => $result['locale'], 'declaration_text' => $result['declaration_text'], 'applied' => $apply], message: __('api.customs_origin_evaluated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `$apply ? 'update' : 'view', $invoice`
- **Service / Action Calls**: `$this->generate->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/generate-qr-bill`

- **Route Name**: `sales.invoices.generate-qr-bill`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@generateQrBill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `App\Http\Middleware\MarkDeprecated:/api/v1/sales/invoices/{id}/qr-bill`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `POST /api/v1/sales/invoices/{id}/generate-sdi-xml`

- **Route Name**: `sales.invoices.generate-sdi-xml`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceController@generateSdiXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,fatturapa-xml`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: ['invoice_id' => $invoice->id, 'file_name' => $fileName, 'sdi_status' => $metadata->sdi_status, 'xml_preview' => $xml], message: 'FatturaPA electronic XML invoice generated successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $invoice`
- **Service / Action Calls**: `$this->preflight->assertMasterData()`, `$this->fatturaPaBuilder->buildFatturaPaXml()`, `$this->fatturaPaBuilder->transmissionFormat()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/payments`

- **Route Name**: `sales.invoices.payments.index`
- **Action**: `App\Http\Controllers\Api\V1\InvoicePaymentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\PaymentResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['invoice_id' => $this->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/payments`

- **Route Name**: `sales.invoices.payments.store`
- **Action**: `App\Http\Controllers\Api\V1\InvoicePaymentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StorePaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'gt:0']`
    - `paid_at`: `['required', 'date']`
    - `payment_method`: `['nullable', 'string', 'regex:/^MP(0[1-9]|1[0-9]|2[0-3])$/']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\PaymentResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['invoice_id' => $this->invoice_id])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'recordPayment', $invoice`
- **Service / Action Calls**: `$this->recordPayment->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/qr-bill`

- **Route Name**: `sales.invoices.qr-bill`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceQrBillController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `App\Http\Middleware\AuditSensitiveAccess:Invoice,EXPORTED,swiss-qr-bill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['payload' => $bill->payload, 'svg' => $bill->svg, 'png' => $bill->pngDataUri, 'reference_type' => $bill->referenceType, 'reference' => $bill->reference, 'iban' => $bill->iban, 'currency' => $bill->currency, 'amount' => $bill->amount, 'formatted_iban' => $bill->formattedIban, 'formatted_reference' => $bill->formattedReference, 'formatted_amount' => $bill->formattedAmount, 'creditor_lines' => $bill->creditorLines, 'debtor_lines' => $bill->debtorLines, 'message' => $bill->message], __('qr_bill.messages.retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'generateQrBill', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (QrBillGenerationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/reminders`

- **Route Name**: `sales.invoices.reminders.index`
- **Action**: `App\Http\Controllers\Api\V1\PaymentReminderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/reminders`

- **Route Name**: `sales.invoices.reminders.store`
- **Action**: `App\Http\Controllers\Api\V1\PaymentReminderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sendReminder->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/invoices/{id}/sdi-logs`

- **Route Name**: `sales.invoices.sdi-logs`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceSdiController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/invoices/{id}/send-sdi`

- **Route Name**: `sales.invoices.send-sdi`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceSdiController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(collect($metadata->attributesToArray())->except(['xml_content'])->all(), __('sdi.messages.sent'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $invoice`
- **Service / Action Calls**: `$this->sendToSdi->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SdiProviderException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/kpis`

- **Route Name**: `sales.kpis`
- **Action**: `App\Http\Controllers\Api\V1\SalesKpiController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\SalesKpiRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($kpis->compute((string) $request->validated('from'), (string) $request->validated('to')), __('sales.messages.kpis'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/order-lines`

- **Route Name**: `sales.order-lines.index`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderLineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `contact_id`
  - `product_id`
  - `open`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $lines->getCollection()->map(fn(SalesOrderItem $line): array => ['id' => $line->id, 'sales_order_id' => $line->sales_order_id, 'order_number' => $line->salesOrder->order_number, 'order_date' => $line->salesOrder->date->toDateString(), 'contact' => $line->salesOrder->contact?->company_name ?: trim($line->salesOrder->contact?->first_name . ' ' . $line->salesOrder->contact?->last_name), 'product_id' => $line->product_id, 'description' => $line->description, 'quantity' => (float) $line->quantity, 'quantity_delivered' => (float) $line->quantity_delivered, 'open_quantity' => round((float)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['salesOrder:id,order_number,contact_id,date,status', 'salesOrder.contact:id,company_name,first_name,last_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('contact_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/orders`

- **Route Name**: `sales.orders.index`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders`

- **Route Name**: `sales.orders.store`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreSalesOrderRequest`
  - **Regole**:
    - `__raw__`: `return array_merge($this->commonRules(), ['due_date' => ['nullable', 'date', 'after_or_equal:date'], 'incoterm' => ['nullable', Rule::enum(Incoterm::class)], 'incoterm_place' => ['nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(SalesOrderStatus::manualValues())]]);`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saveDocument->createOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/orders/{id}`

- **Route Name**: `sales.orders.show`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/sales/orders/{id}`

- **Route Name**: `sales.orders.update`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreSalesOrderRequest`
  - **Regole**:
    - `__raw__`: `return array_merge($this->commonRules(), ['due_date' => ['nullable', 'date', 'after_or_equal:date'], 'incoterm' => ['nullable', Rule::enum(Incoterm::class)], 'incoterm_place' => ['nullable', 'string', 'max:100'], 'status' => ['sometimes', Rule::in(SalesOrderStatus::manualValues())]]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->saveDocument->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/orders/{id}`

- **Route Name**: `sales.orders.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('sales.messages.order_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($order->items->contains(static fn($item): bool => Decimal::isPositive(DocumentTotalsCalculator::decimal($item->quantity_delivered)) || Decimal::isPositive(DocumentTotalsCalculator::decimal($item->getAttribute('quantity_invoiced')))))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/orders/{id}/availability`

- **Route Name**: `sales.orders.availability`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\SalesOrderWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['sales_order_id' => (string) $order->id, 'warehouse_id' => $warehouse?->id, 'fully_available' => collect($lines)->every(static fn(array $line): bool => $line['fully_available']), 'lines' => $lines], __('sales.messages.order_availability'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/cancel`

- **Route Name**: `sales.orders.cancel`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\CancelSalesOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'contact']`
- **Service / Action Calls**: `$this->orders->cancelOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/confirm`

- **Route Name**: `sales.orders.confirm`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'contact']`
- **Service / Action Calls**: `$this->orders->submitOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/delivery-notes`

- **Route Name**: `sales.orders.delivery-notes.store`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@createDeliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\ConvertToDeliveryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array']`
    - `lines.*`: `['numeric', 'gt:0', 'decimal:0,4']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `transport_reason`: `['nullable', 'string', 'max:100']`
    - `goods_appearance`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:1']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:99999999', 'decimal:0,2']`
    - `net_weight_kg`: `['nullable', 'numeric', 'min:0', 'decimal:0,3']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `carrier_license_plate`: `['nullable', 'string', 'max:30']`
    - `departure_time`: `['nullable', 'date']`
    - `shipping_terms`: `['nullable', 'string', 'max:100']`
    - `transport_by`: `['nullable', Rule::in(DeliveryFulfillmentService::TransportBy)]`
    - `courier`: `['nullable', 'string', 'max:255']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`
    - `shipping_address`: `['nullable', 'string', 'max:1000']`
    - `show_prices`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\DeliveryNoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::DeliveryNote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->show_prices ? $item->toArray() : collect($item->toArray())->except(['unit_price', 'tax_rate'])->all())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->toDeliveryNote->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/deposit-invoice`

- **Route Name**: `sales.orders.deposit-invoice`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@createDepositInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\DepositInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `percentage`: `['required', 'numeric', 'gt:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->toInvoice->depositFromOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/invoice`

- **Route Name**: `sales.orders.invoice`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderController@createInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->toInvoice->fromOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/orders/{id}/reserve`

- **Route Name**: `sales.orders.reserve`
- **Action**: `App\Http\Controllers\Api\V1\SalesOrderFulfillmentController@reserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\SalesOrderWarehouseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'contact']`
- **Service / Action Calls**: `$this->orders->reserveInventoryIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/payment-imports`

- **Route Name**: `sales.payment-imports.index`
- **Action**: `App\Http\Controllers\Api\V1\PaymentImportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/payment-imports`

- **Route Name**: `sales.payment-imports.store`
- **Action**: `App\Http\Controllers\Api\V1\PaymentImportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\ImportPaymentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'mimes:xml,txt', 'extensions:xml,txt']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->importPayments->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/payment-imports/{id}`

- **Route Name**: `sales.payment-imports.show`
- **Action**: `App\Http\Controllers\Api\V1\PaymentImportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/payment-imports/{id}/lines/{lineId}/match`

- **Route Name**: `sales.payment-imports.lines.match`
- **Action**: `App\Http\Controllers\Api\V1\PaymentImportController@matchLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\MatchImportLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', Rule::exists('invoices', 'id')->where(fn($query) => $query->where('tenant_id', app(TenantContext::class)->getTenantId())->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->importPayments->matchManually()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/pricing/price`

- **Route Name**: `sales.pricing.price`
- **Action**: `App\Http\Controllers\Api\V1\SalesPricingController@price`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\SalesPriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid', $this->tenantExists('products')]`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `quantity`: `['nullable', 'numeric', 'gt:0']`
    - `date`: `['nullable', 'date']`
    - `price_list_id`: `['nullable', 'uuid', $this->tenantOwns('price_lists')]`
    - `discount_policy_id`: `['nullable', 'uuid', $this->tenantOwns('discount_policies')]`
    - `order_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($price, __('sales.messages.price_determined'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes`

- **Route Name**: `sales.quotes.index`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Quote::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes`

- **Route Name**: `sales.quotes.store`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreQuoteRequest`
  - **Regole**:
    - `__raw__`: `return array_merge($this->commonRules(), $this->customFieldRules(CustomFieldEntity::Quote), ['valid_until' => ['nullable', 'date', 'after_or_equal:date'], 'status' => ['sometimes', Rule::in(QuoteStatus::manualValues())], 'custom_text' => ['nullable', 'string', 'max:5000'], 'revision_notes' => ['nullable', 'string', 'max:2000'], 'allow_optional_selection' => ['sometimes', 'boolean'], 'items.*.cost_price' => ['nullable', 'numeric', 'min:0'], 'items.*.labor_cost' => ['nullable', 'numeric', 'min:0'], 'items.*.configuration_snapshot' => ['nullable', 'array'], 'items.*.is_optional' => ['sometimes', 'boolean'], 'items.*.is_selected' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Quote::class`
- **Service / Action Calls**: `$this->saveDocument->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/expire`

- **Route Name**: `sales.quotes.expire`
- **Action**: `App\Http\Controllers\Api\V1\QuoteRevisionController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['expired' => $this->lifecycle->expireDue((string) $tenantContext->getTenantId())], __('sales.messages.quotes_expired'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->expireDue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}`

- **Route Name**: `sales.quotes.show`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/sales/quotes/{id}`

- **Route Name**: `sales.quotes.update`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreQuoteRequest`
  - **Regole**:
    - `__raw__`: `return array_merge($this->commonRules(), $this->customFieldRules(CustomFieldEntity::Quote), ['valid_until' => ['nullable', 'date', 'after_or_equal:date'], 'status' => ['sometimes', Rule::in(QuoteStatus::manualValues())], 'custom_text' => ['nullable', 'string', 'max:5000'], 'revision_notes' => ['nullable', 'string', 'max:2000'], 'allow_optional_selection' => ['sometimes', 'boolean'], 'items.*.cost_price' => ['nullable', 'numeric', 'min:0'], 'items.*.labor_cost' => ['nullable', 'numeric', 'min:0'], 'items.*.configuration_snapshot' => ['nullable', 'array'], 'items.*.is_optional' => ['sometimes', 'boolean'], 'items.*.is_selected' => ['sometimes', 'boolean']]);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->saveDocument->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/quotes/{id}`

- **Route Name**: `sales.quotes.destroy`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('sales.messages.quote_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/convert-to-order`

- **Route Name**: `sales.quotes.convert-to-order`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@convertToOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesOrderResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'credit_hold_id' => $activeHolds->first()?->id, 'holds' => $activeHolds->map(static fn(SalesOrderHold $hold): array => ['id' => (string) $hold->id, 'status' => $hold->status, 'reason' => $hold->hold_reason, 'created_at' => $hold->created_at?->toISOString()])->values()->all(), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'items_count' => $this->whenCounted('items')])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'convert', $quote`
- **Service / Action Calls**: `$this->quoteToOrder->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/delivery-note`

- **Route Name**: `sales.quotes.delivery-note`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@createDeliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\ConvertToDeliveryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array']`
    - `lines.*`: `['numeric', 'gt:0', 'decimal:0,4']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `transport_reason`: `['nullable', 'string', 'max:100']`
    - `goods_appearance`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:1']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0', 'max:99999999', 'decimal:0,2']`
    - `net_weight_kg`: `['nullable', 'numeric', 'min:0', 'decimal:0,3']`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `carrier_license_plate`: `['nullable', 'string', 'max:30']`
    - `departure_time`: `['nullable', 'date']`
    - `shipping_terms`: `['nullable', 'string', 'max:100']`
    - `transport_by`: `['nullable', Rule::in(DeliveryFulfillmentService::TransportBy)]`
    - `courier`: `['nullable', 'string', 'max:255']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`
    - `shipping_address`: `['nullable', 'string', 'max:1000']`
    - `show_prices`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\DeliveryNoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::DeliveryNote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->show_prices ? $item->toArray() : collect($item->toArray())->except(['unit_price', 'tax_rate'])->all())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'convert', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/invoice`

- **Route Name**: `sales.quotes.invoice`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@createInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'convert', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/revise`

- **Route Name**: `sales.quotes.revise`
- **Action**: `App\Http\Controllers\Api\V1\QuoteRevisionController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\ReviseQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date', 'after_or_equal:date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `custom_text`: `['nullable', 'string', 'max:5000']`
    - `revision_notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `['sometimes', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required_with:items', 'string', 'max:1000']`
    - `items.*.quantity`: `['required_with:items', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required_with:items', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required_with:items', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.cost_price`: `['nullable', 'numeric', 'min:0']`
    - `items.*.labor_cost`: `['nullable', 'numeric', 'min:0']`
    - `items.*.configuration_snapshot`: `['nullable', 'array']`
    - `items.*.is_optional`: `['sometimes', 'boolean']`
    - `items.*.is_selected`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->lifecycle->revise()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/signature`

- **Route Name**: `sales.quotes.signature`
- **Action**: `App\Http\Controllers\Api\V1\QuoteController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\SignQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signed_by`: `['required', 'string', 'max:100']`
    - `signature_base64`: `['required', 'string', new PngSignature()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\QuoteResource`
  - `__raw__`: `array_merge(collect($this->attributesWithDecimals())->except(['deleted_at', 'signature_data'])->all(), app(CustomFieldPresenter::class)->present(CustomFieldEntity::Quote, $this->resource), ['contact_id' => $this->contact_id, 'contact' => $this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)]), 'items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $this->lineFor($request, $item->toArray()))->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sign', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/returns`

- **Route Name**: `sales.returns.index`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `contact_id`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'contact'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns`

- **Route Name**: `sales.returns.store`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\StoreSalesReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_id`: `['required_without:invoice_id', 'nullable', 'uuid', $this->tenantOwns('delivery_notes')]`
    - `invoice_id`: `['required_without:delivery_note_id', 'nullable', 'uuid', $this->tenantOwns('invoices')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `date`: `['nullable', 'date']`
    - `reason`: `['required', 'string', 'max:500']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `['required', 'array', 'min:1', 'max:500']`
    - `items.*.delivery_note_item_id`: `['nullable', 'uuid', 'required_without:items.*.invoice_item_id']`
    - `items.*.invoice_item_id`: `['nullable', 'uuid', 'required_without:items.*.delivery_note_item_id']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0', 'decimal:0,4']`
    - `items.*.condition`: `['nullable', Rule::in(SalesReturnItem::Conditions)]`
    - `items.*.restock`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/returns/{id}`

- **Route Name**: `sales.returns.show`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns/{id}/approve`

- **Route Name**: `sales.returns.approve`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $return`
- **Service / Action Calls**: `$this->returns->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns/{id}/cancel`

- **Route Name**: `sales.returns.cancel`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns/{id}/credit-note`

- **Route Name**: `sales.returns.credit-note`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@credit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->credit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns/{id}/receive`

- **Route Name**: `sales.returns.receive`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\ReceiveSalesReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `items`: `['sometimes', 'array', 'max:500']`
    - `items.*.id`: `['required', 'uuid', 'distinct']`
    - `items.*.quantity_received`: `['required', 'numeric', 'min:0', 'decimal:0,4']`
    - `items.*.condition`: `['nullable', Rule::in(SalesReturnItem::Conditions)]`
    - `items.*.restock`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/returns/{id}/reject`

- **Route Name**: `sales.returns.reject`
- **Action**: `App\Http\Controllers\Api\V1\SalesReturnController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sales\RejectSalesReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\SalesReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `date`: `$this->date->toDateString()`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn(): array => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name)])`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `invoice_id`: `$this->invoice_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `credit_note_id`: `$this->credit_note_id`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `received_at`: `$this->received_at?->toIso8601String()`
  - `credited_at`: `$this->credited_at?->toIso8601String()`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesReturnItem $item): array => ['id' => $item->id, 'delivery_note_item_id' => $item->delivery_note_item_id, 'invoice_item_id' => $item->invoice_item_id, 'sales_order_item_id' => $item->sales_order_item_id, 'product_id' => $item->product_id, 'description' => $item->description, 'quantity' => (string) $item->quantity, 'quantity_received' => (string) $item->quantity_received, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'condition' => $item->condition, 'restock' => $item->restock])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $return`
- **Service / Action Calls**: `$this->returns->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sdi/invoices/{id}/notifications`

- **Route Name**: `sdi.invoices.notifications`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceSdiController@logs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\CatalogResource`
  - `__raw__`: `array_merge(collect($this->resource->attributesToArray())->except(['deleted_at'])->all(), ['items' => $this->whenLoaded('items', fn() => $this->items->map(fn($item): array => $item->toArray())->all()), 'transactions' => $this->whenLoaded('transactions', fn() => $this->transactions->map(fn($row): array => $row->toArray())->all()), 'lines' => $this->whenLoaded('lines', fn() => $this->lines->map(fn($row): array => $row->toArray())->all()), 'installments' => $this->whenLoaded('installments', fn() => $this->installments->map(fn($row): array => $row->toArray())->all())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $invoice`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/invoices/{id}/send`

- **Route Name**: `sdi.invoices.send`
- **Action**: `App\Http\Controllers\Api\V1\InvoiceSdiController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(collect($metadata->attributesToArray())->except(['xml_content'])->all(), __('sdi.messages.sent'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sendSdi', $invoice`
- **Service / Action Calls**: `$this->sendToSdi->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SdiProviderException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sdi/webhook`

- **Route Name**: `sdi.webhook`
- **Action**: `App\Http\Controllers\Api\V1\SdiWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sdi\SdiNotificationRequest`
  - `authorize()`: `$expected = (string) config('services.sdi.webhook_secret');
$given = (string) $this->header('X-Webhook-Secret');
return $expected !== '' && hash_equals($expected, $given);`
  - **Regole**:
    - `provider`: `['required', 'string', 'max:30']`
    - `uuid`: `['required', 'string', 'max:64']`
    - `event_type`: `['required', 'string', 'max:20']`
    - `message`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['status' => $log->status, 'invoice_id' => $log->invoice_id], __('sdi.messages.notification_received'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->processNotification->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/service-reports`

- **Route Name**: `service-reports.index`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `contact_id`
  - `technician_id`
  - `from_date`
  - `to_date`
  - `uninvoiced`
  - `portal_visible`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ServiceReport::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('contact_id'))`
  - Branch: `if ($request->filled('technician_id'))`
  - Branch: `if ($request->filled('from_date'))`
  - Branch: `if ($request->filled('to_date'))`
  - Branch: `if ($request->boolean('uninvoiced'))`
  - Branch: `if ($request->boolean('portal_visible'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/service-reports`

- **Route Name**: `service-reports.store`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\StoreServiceReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `technician_id`: `['required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `project_id`: `['nullable', 'uuid']`
    - `report_date`: `['required', 'date']`
    - `status_id`: `['nullable', 'uuid', $this->tenantExists('lookup_items')]`
    - `time_start`: `['nullable', 'date_format:H:i']`
    - `time_end`: `['nullable', 'date_format:H:i']`
    - `travel_distance_km`: `['nullable', 'numeric', 'min:0']`
    - `site_address`: `['nullable', 'string', 'max:255']`
    - `customer_notes`: `['nullable', 'string']`
    - `internal_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.line_type_id`: `['required_with:lines', 'uuid', $this->tenantExists('lookup_items')]`
    - `lines.*.item_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'min:0.0001']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.vat_code_id`: `['nullable', 'uuid', Rule::exists('vat_codes', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.is_billable`: `['nullable', 'boolean']`
    - `lines.*.notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ServiceReport::class`
- **Service / Action Calls**: `$this->saveReport->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/service-reports/generate-consolidated-invoice`

- **Route Name**: `service-reports.generate-consolidated-invoice`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@generateConsolidatedInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\GenerateConsolidatedInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `report_ids`: `['required', 'array', 'min:2']`
    - `report_ids.*`: `['required', 'uuid', Rule::exists('service_reports', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'generateInvoice', $report`
- **Service / Action Calls**: `$this->consolidatedInvoiceAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/service-reports/{id}`

- **Route Name**: `service-reports.show`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $report`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/service-reports/{id}`

- **Route Name**: `service-reports.update`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\UpdateServiceReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['sometimes', 'required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `technician_id`: `['sometimes', 'required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `project_id`: `['nullable', 'uuid']`
    - `report_date`: `['sometimes', 'required', 'date']`
    - `status_id`: `['nullable', 'uuid', $this->tenantExists('lookup_items')]`
    - `time_start`: `['nullable', 'date_format:H:i']`
    - `time_end`: `['nullable', 'date_format:H:i']`
    - `travel_distance_km`: `['nullable', 'numeric', 'min:0']`
    - `site_address`: `['nullable', 'string', 'max:255']`
    - `customer_notes`: `['nullable', 'string']`
    - `internal_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.line_type_id`: `['required_with:lines', 'uuid', $this->tenantExists('lookup_items')]`
    - `lines.*.item_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'min:0.0001']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.vat_code_id`: `['nullable', 'uuid', Rule::exists('vat_codes', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.is_billable`: `['nullable', 'boolean']`
    - `lines.*.notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $report`
- **Service / Action Calls**: `$this->saveReport->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/service-reports/{id}`

- **Route Name**: `service-reports.patch`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\UpdateServiceReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['sometimes', 'required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `technician_id`: `['sometimes', 'required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $tenantId)]`
    - `ticket_id`: `['nullable', 'uuid', Rule::exists('tickets', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `project_id`: `['nullable', 'uuid']`
    - `report_date`: `['sometimes', 'required', 'date']`
    - `status_id`: `['nullable', 'uuid', $this->tenantExists('lookup_items')]`
    - `time_start`: `['nullable', 'date_format:H:i']`
    - `time_end`: `['nullable', 'date_format:H:i']`
    - `travel_distance_km`: `['nullable', 'numeric', 'min:0']`
    - `site_address`: `['nullable', 'string', 'max:255']`
    - `customer_notes`: `['nullable', 'string']`
    - `internal_notes`: `['nullable', 'string']`
    - `is_portal_visible`: `['nullable', 'boolean']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.line_type_id`: `['required_with:lines', 'uuid', $this->tenantExists('lookup_items')]`
    - `lines.*.item_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'min:0.0001']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.vat_code_id`: `['nullable', 'uuid', Rule::exists('vat_codes', 'id')->where(fn($q) => $q->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.is_billable`: `['nullable', 'boolean']`
    - `lines.*.notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $report`
- **Service / Action Calls**: `$this->saveReport->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/service-reports/{id}`

- **Route Name**: `service-reports.destroy`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: null, message: 'Service report deleted successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $report`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($report->signed_at !== null || $report->invoiced_at !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/service-reports/{id}/generate-invoice`

- **Route Name**: `service-reports.generate-invoice`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@generateInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\InvoiceResource`
  - `__spread_0__`: `app(CustomFieldPresenter::class)->present(CustomFieldEntity::Invoice, $this->resource)`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: $this->contact->first_name . ' ' . $this->contact->last_name, 'country' => $this->contact->country, 'vat_number' => $this->contact->vat_number, 'fiscal_code' => $this->contact->fiscal_code, 'uid_number' => $this->contact->uid_number, 'sdi_code' => $this->contact->sdi_code, 'pec' => $this->contact->pec])`
  - `invoice_type`: `$this->invoice_type`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `rounding_amount`: `(float) $this->rounding_amount`
  - `status`: `$this->status`
  - `locale`: `$this->locale`
  - `payment_status`: `$this->payment_status`
  - `ebill_status`: `$this->ebill_status`
  - `ebill_transmission_id`: `$this->ebill_transmission_id`
  - `ebill_last_event_at`: `$this->ebill_last_event_at?->toISOString()`
  - `total_paid`: `(float) $this->total_paid`
  - `proforma_id`: `$this->proforma_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `pa_cig`: `$this->pa_cig`
  - `pa_cup`: `$this->pa_cup`
  - `pa_cig_exemption_reason`: `$this->pa_cig_exemption_reason`
  - `pa_split_payment_exemption`: `$this->pa_split_payment_exemption`
  - `pa_reference_block`: `$this->pa_reference_block`
  - `pa_reference_id`: `$this->pa_reference_id`
  - `pa_reference_date`: `$this->pa_reference_date?->toDateString()`
  - `nso_order_id`: `$this->nso_order_id`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `free_trade_agreement_id`: `$this->free_trade_agreement_id`
  - `origin_declaration_text`: `$this->origin_declaration_text`
  - `duty_exemption_eligible`: `(bool) $this->duty_exemption_eligible`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `freight_amount`: `$this->freight_amount`
  - `insurance_amount`: `$this->insurance_amount`
  - `items`: `InvoiceItemResource::collection($this->whenLoaded('items'))`
  - `sdi_metadata`: `$this->whenLoaded('sdiMetadata', fn() => ['transmission_format' => $this->sdiMetadata->transmission_format, 'sdi_identifier' => $this->sdiMetadata->sdi_identifier, 'sdi_status' => $this->sdiMetadata->sdi_status, 'file_name' => $this->sdiMetadata->file_name, 'sent_at' => $this->sdiMetadata->sent_at?->toIso8601String(), 'delivered_at' => $this->sdiMetadata->delivered_at?->toIso8601String()])`
  - `qr_bill_data`: `$this->whenLoaded('qrBillData', fn() => ['qr_iban' => $this->qrBillData->qr_iban, 'scor_reference' => $this->qrBillData->scor_reference, 'creditor_info' => $this->qrBillData->creditor_info, 'debtor_info' => $this->qrBillData->debtor_info])`
  - `__spread_51__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\InvoiceItemResource`**:
    - `id`: `$this->id`
    - `product_id`: `$this->product_id`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_price`: `(float) $this->unit_price`
    - `tax_rate`: `(float) $this->tax_rate`
    - `pa_cig`: `$this->pa_cig`
    - `pa_cup`: `$this->pa_cup`
    - `nso_order_line_id`: `$this->nso_order_line_id`
    - `discount_percentage`: `(float) $this->discount_percentage`
    - `line_total`: `(float) $this->line_total`
    - `taric_code`: `$this->taric_code`
    - `country_of_origin`: `$this->country_of_origin`
    - `origin_type`: `$this->origin_type`
    - `made_in_label`: `$this->made_in_label`
    - `competence_start_date`: `$this->competence_start_date?->toDateString()`
    - `competence_end_date`: `$this->competence_end_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'generateInvoice', $report`
- **Service / Action Calls**: `$this->invoiceAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/service-reports/{id}/pdf`

- **Route Name**: `service-reports.pdf`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'pdf', $report`
- **Service / Action Calls**: `$this->pdfService->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/service-reports/{id}/sign`

- **Route Name**: `service-reports.sign`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\SignServiceReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signature_base64`: `['required', 'string', new PngSignature()]`
    - `signer_name`: `['required', 'string', 'max:150']`
    - `signer_role`: `['nullable', 'string', 'max:100']`
    - `signer_email`: `['nullable', 'email', 'max:150']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\ServiceReportResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `status_id`: `$this->status_id`
  - `status`: `$this->whenLoaded('status', fn() => ['id' => $this->status->id, 'code' => $this->status->code, 'label' => $this->status->translation?->label ?? $this->status->code])`
  - `contact_id`: `$this->contact_id`
  - `contact`: `$this->whenLoaded('contact', fn() => ['id' => $this->contact->id, 'name' => $this->contact->company_name ?: trim($this->contact->first_name . ' ' . $this->contact->last_name), 'email' => $this->contact->email, 'phone' => $this->contact->phone])`
  - `ticket_id`: `$this->ticket_id`
  - `ticket`: `$this->whenLoaded('ticket', fn() => ['id' => $this->ticket->id, 'subject' => $this->ticket->subject, 'status' => $this->ticket->status])`
  - `project_id`: `$this->project_id`
  - `technician_id`: `$this->technician_id`
  - `technician`: `$this->whenLoaded('technician', fn() => ['id' => $this->technician->id, 'name' => $this->technician->name, 'email' => $this->technician->email])`
  - `time_start`: `$this->time_start`
  - `time_end`: `$this->time_end`
  - `total_hours`: `(float) $this->total_hours`
  - `travel_distance_km`: `(float) $this->travel_distance_km`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `internal_notes`: `$this->internal_notes`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `is_portal_visible`: `(bool) $this->is_portal_visible`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `invoiced_at`: `$this->invoiced_at?->toISOString()`
  - `is_signed`: `$this->signed_at !== null`
  - `is_invoiced`: `$this->invoiced_at !== null`
  - `invoice_id`: `$this->invoiceLink?->invoice_id`
  - `lines`: `ServiceReportLineResource::collection($this->whenLoaded('lines'))`
  - `signatures`: `ServiceReportSignatureResource::collection($this->whenLoaded('signatures'))`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size, 'created_at' => $att->created_at?->toISOString()])->all())`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportLineResource`**:
    - `id`: `$this->id`
    - `service_report_id`: `$this->service_report_id`
    - `line_type_id`: `$this->line_type_id`
    - `line_type`: `$this->whenLoaded('lineType', fn() => ['id' => $this->lineType->id, 'code' => $this->lineType->code, 'label' => $this->lineType->translation?->label ?? $this->lineType->code])`
    - `item_id`: `$this->item_id`
    - `item`: `$this->whenLoaded('item', fn() => ['id' => $this->item->id, 'code' => $this->item->code, 'name' => $this->item->name])`
    - `description`: `$this->description`
    - `quantity`: `(float) $this->quantity`
    - `unit_of_measure`: `$this->unit_of_measure`
    - `unit_price`: `(float) $this->unit_price`
    - `discount_percent`: `(float) $this->discount_percent`
    - `vat_code_id`: `$this->vat_code_id`
    - `tax_rate`: `(float) $this->tax_rate`
    - `line_net`: `(float) $this->line_net`
    - `line_tax`: `(float) $this->line_tax`
    - `line_total`: `(float) $this->line_total`
    - `is_billable`: `$this->is_billable`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toISOString()`
    - `updated_at`: `$this->updated_at?->toISOString()`
  - **Nested Resource `App\Http\Resources\ServiceReportSignatureResource`**:
    - `id`: `$this->id`
    - `signer_type`: `$this->signer_type`
    - `signer_name`: `$this->signer_name`
    - `signer_role`: `$this->signer_role`
    - `signer_email`: `$this->signer_email`
    - `signature_hash`: `$this->signature_hash`
    - `signed_at`: `$this->signed_at?->toISOString()`
    - `ip_address`: `$this->ip_address`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'sign', $report`
- **Service / Action Calls**: `$this->signReport->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/service-reports/{id}/upload-photo`

- **Route Name**: `service-reports.upload-photo`
- **Action**: `App\Http\Controllers\Api\V1\ServiceReportController@uploadPhoto`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:service`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `stage` (default: `'general'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ServiceReports\UploadServiceReportPhotoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `photo`: `['required', 'file', 'image', 'mimes:jpeg,png,jpg,webp', 'max:10240']`
    - `stage`: `['nullable', 'string', 'in:before,after,general,receipt']`
    - `caption`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: ['id' => $attachment->id, 'original_name' => $attachment->original_name, 'stage' => $stage, 'size' => $attachment->size, 'created_at' => $attachment->created_at?->toISOString()], message: 'Photo uploaded successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'uploadPhoto', $report`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/branches`

- **Route Name**: `settings.branches`
- **Action**: `App\Http\Controllers\Api\V1\SettingsController@branches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `1000`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $branches->getCollection(), message: 'Branches and operational locations', meta: ['current_page' => $branches->currentPage(), 'last_page' => $branches->lastPage(), 'per_page' => $branches->perPage(), 'total' => $branches->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/document-quota`

- **Route Name**: `settings.document-quota`
- **Action**: `App\Http\Controllers\Api\V1\DocumentQuotaController@usage`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($quota->usage($tenantContext->getTenant()), 'Document quota retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/document-templates`

- **Route Name**: `settings.document-templates.index`
- **Action**: `App\Http\Controllers\Api\V1\DocumentTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(DocumentTemplate::query()->orderBy('document_type')->get(), 'Document templates retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/document-templates/{type}`

- **Route Name**: `settings.document-templates.update`
- **Action**: `App\Http\Controllers\Api\V1\DocumentTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `type`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `logo_base64`: `['nullable', 'string', 'max:800000']`
  - `primary_color`: `$hexColor`
  - `secondary_color`: `$hexColor`
  - `footer_text`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($template, 'Document template saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists($field, $data))`
  - Branch: `if (array_key_exists('footer_text', $data))`
  - Branch: `if (array_key_exists('logo_base64', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/document-templates/{type}`

- **Route Name**: `settings.document-templates.destroy`
- **Action**: `App\Http\Controllers\Api\V1\DocumentTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `type`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Document template removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/exchange-rates/sync`

- **Route Name**: `settings.exchange-rates.sync`
- **Action**: `App\Http\Controllers\Api\V1\SettingsController@syncExchangeRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\EnsurePlatformAdmin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['effective_date' => $today, 'synced_pairs' => count($rates)], message: 'Exchange rates synchronized successfully with central bank references')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RateProviderException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/preferences`

- **Route Name**: `settings.preferences`
- **Action**: `App\Http\Controllers\Api\V1\TenantPreferencesController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->preferences->all(), __('settings.messages.preferences_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/preferences/{group}`

- **Route Name**: `settings.preferences.update`
- **Action**: `App\Http\Controllers\Api\V1\TenantPreferencesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `group`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\UpdateTenantPreferencesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return app(TenantPreferences::class)->rules((string) $this->route('group'));`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->preferences->update($group, $request->validated()), __('settings.messages.preferences_updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->preferences->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/breaches`

- **Route Name**: `settings.privacy.breaches.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@breaches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $breaches])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches`

- **Route Name**: `settings.privacy.breaches.store`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeBreach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `title`: `['required', 'string', 'max:190']`
  - `severity`: `['required', Rule::in(['low', 'medium', 'high', 'critical'])]`
  - `discovered_at`: `['nullable', 'date']`
  - `affected_records_count`: `['nullable', 'integer', 'min:0']`
  - `affected_subjects_count`: `['nullable', 'integer', 'min:0']`
  - `description`: `['nullable', 'string', 'max:4000']`
  - `data_categories`: `['required', 'array', 'min:1']`
  - `data_categories.*`: `['string', 'max:80']`
  - `likely_consequences`: `['nullable', 'string', 'max:2000']`
  - `mitigation_measures`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Data breach logged with 72-hour FDPIC/GDPR notification deadline', 'data' => $breach], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->reportDataBreach()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/breaches/{id}`

- **Route Name**: `settings.privacy.breaches.show`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@showBreach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->breaches->find($this->tenantId($request), $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches/{id}/close`

- **Route Name**: `settings.privacy.breaches.close`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@closeBreach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`, `$this->breaches->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches/{id}/contain`

- **Route Name**: `settings.privacy.breaches.contain`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@containBreach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `mitigation_measures`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`, `$this->breaches->contain()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches/{id}/notification-not-required`

- **Route Name**: `settings.privacy.breaches.notification-not-required`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@notificationNotRequired`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`, `$this->breaches->markAuthorityNotificationNotRequired()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches/{id}/notify-authority`

- **Route Name**: `settings.privacy.breaches.notify-authority`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@notifyAuthority`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `regulation`: `['required', Rule::in(['nLPD', 'GDPR'])]`
  - `notified_at`: `['nullable', 'date']`
  - `delay_reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`, `$this->breaches->notifyAuthority()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/breaches/{id}/notify-subjects`

- **Route Name**: `settings.privacy.breaches.notify-subjects`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@notifySubjects`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `notified_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->breaches->find()`, `$this->breaches->notifySubjects()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/data-map`

- **Route Name**: `settings.privacy.data-map`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@dataMap`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `scan`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->dataMap->build($this->tenantId($request), $request->boolean('scan'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dataMap->build()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/data-subject-requests`

- **Route Name**: `settings.privacy.dsr.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@dataSubjectRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `overdue`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $requests])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('overdue'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests`

- **Route Name**: `settings.privacy.dsr.store`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeDataSubjectRequest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `request_type`: `['required', Rule::in(PrivacyDataSubjectRequest::RequestTypes)]`
  - `regulation`: `['nullable', Rule::in(['nLPD', 'GDPR', 'both'])]`
  - `subject_type`: `['required', Rule::in(PersonalDataRegistry::subjectTypes())]`
  - `subject_id`: `['required', 'uuid']`
  - `requester_reference`: `['nullable', 'string', 'max:120']`
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Data subject request registered', 'data' => $dsr], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->createDataSubjectRequest()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/data-subject-requests/{id}`

- **Route Name**: `settings.privacy.dsr.show`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@showRequest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $dsr])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Service / Action Calls**: `$this->workflow->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/complete`

- **Route Name**: `settings.privacy.dsr.complete`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `response_summary`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/execute-erasure`

- **Route Name**: `settings.privacy.dsr.execute-erasure`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@executeErasure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Erasure / restriction executed with statutory retention verification', 'data' => $updated])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->executeErasureOrRestriction()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($dsr->isClosed())`
  - Branch: `if ($dsr->request_type !== 'erasure')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/data-subject-requests/{id}/export`

- **Route Name**: `settings.privacy.dsr.export`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\AuditSensitiveAccess:DataSubjectRequest,EXPORTED,dsar`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->export()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (RuntimeException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/extend`

- **Route Name**: `settings.privacy.dsr.extend`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@extend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `days`: `['required', 'integer', 'min:1', 'max:' . PrivacySettings::MaxExtensionDays]`
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->extend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/reject`

- **Route Name**: `settings.privacy.dsr.reject`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/start`

- **Route Name**: `settings.privacy.dsr.start`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/data-subject-requests/{id}/verify-identity`

- **Route Name**: `settings.privacy.dsr.verify-identity`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@verifyIdentity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `method`: `['required', 'string', 'max:60']`
  - `note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->workflow->find()`, `$this->workflow->verifyIdentity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/portability/{subjectType}/{subjectId}`

- **Route Name**: `settings.privacy.portability.export`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@exportSubjectDossier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`, `App\Http\Middleware\LogSensitiveDataReadAccess:gdpr_exports`, `App\Http\Middleware\AuditSensitiveAccess:DataSubjectDossier,EXPORTED,portability,subjectId`

#### Parametri di Route e Query String
- **Route Params**: `subjectType`, `subjectId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $dossier])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->exportSubjectDossier()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($subjectType, ['contact', 'employee'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/processing-activities`

- **Route Name**: `settings.privacy.processing-activities.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@processingActivities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->privacyService->listProcessingActivities($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->listProcessingActivities()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/processing-activities`

- **Route Name**: `settings.privacy.processing-activities.store`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeProcessingActivity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `title`: `['required', 'string', 'max:190']`
  - `purpose`: `['required', 'string', 'max:2000']`
  - `legal_basis`: `['required', 'string', 'max:60']`
  - `data_categories`: `['required', 'array', 'min:1']`
  - `data_categories.*`: `['string', 'max:80']`
  - `subject_categories`: `['required', 'array', 'min:1']`
  - `subject_categories.*`: `['string', 'max:80']`
  - `recipients`: `['nullable', 'array']`
  - `cross_border_countries`: `['nullable', 'array']`
  - `transfer_safeguards`: `['nullable', 'string', 'max:80']`
  - `retention_period`: `['required', 'string', 'max:120']`
  - `security_measures`: `['nullable', 'string', 'max:2000']`
  - `status`: `['nullable', Rule::in(['active', 'archived'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Processing activity registered in Art. 30 GDPR / Art. 12 nLPD RoPA', 'data' => $activity], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->storeProcessingActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/retention-policies`

- **Route Name**: `settings.privacy.retention-policies.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionPolicies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $policies, 'available_tables' => $available])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->entries()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($entry->supportsRetentionPolicy())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/privacy/retention-policies/{entryKey}`

- **Route Name**: `settings.privacy.retention-policies.save`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@savePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `entryKey`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `retention_days`: `['required', 'integer', 'min:1', 'max:36500']`
  - `is_active`: `['nullable', 'boolean']`
  - `legal_basis_note`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Retention policy saved', 'data' => $policy])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retention->savePolicy()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/privacy/retention-policies/{entryKey}`

- **Route Name**: `settings.privacy.retention-policies.destroy`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@deletePolicy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `entryKey`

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

### `GET|HEAD /api/v1/settings/privacy/retention-runs`

- **Route Name**: `settings.privacy.retention-runs.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $runs])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/retention-runs`

- **Route Name**: `settings.privacy.retention-runs.store`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@runRetention`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `dry_run`: `['nullable', 'boolean']`
  - `entry_key`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $runs])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retention->runForTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/retention-suggestions`

- **Route Name**: `settings.privacy.retention-suggestions.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@retentionSuggestions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->suggestions->list($this->tenantId($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->suggestions->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/retention-suggestions/{entryKey}/adopt`

- **Route Name**: `settings.privacy.retention-suggestions.adopt`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@adoptSuggestion`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `entryKey`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `confirm`: `['required', 'accepted']`
  - `retention_days`: `['nullable', 'integer', 'min:1', 'max:36500']`
  - `activate`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Retention policy created from the suggestion', 'data' => $policy], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->suggestions->adopt()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/sensitive-access-logs`

- **Route Name**: `settings.privacy.sensitive-access-logs.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@sensitiveAccessLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $logs])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/settings`

- **Route Name**: `settings.privacy.settings.show`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->settings->toArray($this->tenantId($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->toArray()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/privacy/settings`

- **Route Name**: `settings.privacy.settings.update`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyOperationsController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `dsr_deadline_days`: `['required', 'integer', 'min:' . PrivacySettings::MinDeadlineDays, 'max:' . PrivacySettings::MaxDeadlineDays]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Privacy settings updated', 'data' => $this->settings->toArray($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->setDeadlineDays()`, `$this->settings->toArray()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/privacy/subprocessors`

- **Route Name**: `settings.privacy.subprocessors.index`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@subprocessors`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->privacyService->listSubprocessors($tenantId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->listSubprocessors()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/privacy/subprocessors`

- **Route Name**: `settings.privacy.subprocessors.store`
- **Action**: `App\Http\Controllers\Api\V1\PrivacyComplianceController@storeSubprocessor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:190']`
  - `service_type`: `['required', 'string', 'max:120']`
  - `country_code`: `['required', 'string', 'size:2']`
  - `safeguard_mechanism`: `['nullable', 'string', 'max:80']`
  - `dpa_signed_at`: `['nullable', 'date']`
  - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Subprocessor registered with Swiss nLPD Art. 16 cross-border adequacy check', 'data' => $subprocessor], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->privacyService->storeSubprocessor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/tenant`

- **Route Name**: `settings.tenant`
- **Action**: `App\Http\Controllers\Api\V1\SettingsController@tenant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $tenant, message: 'Tenant settings retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/tenant`

- **Route Name**: `settings.tenant.update`
- **Action**: `App\Http\Controllers\Api\V1\SettingsController@updateTenant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['nullable', 'string', 'max:255']`
  - `legal_name`: `['nullable', 'string', 'max:255']`
  - `fiscal_code`: `['nullable', 'string', 'max:16']`
  - `vat_number`: `['nullable', 'string', 'max:30', function (string $attribute, mixed $value, Closure $fail) use ($tenant): void {
    if (is_string($value) && TaxIdentifier::vatNumberTaken($value, (string) $tenant->id)) {
        $fail(__('validation.unique', ['attribute' => $attribute]));
    }
}]`
  - `uid_number`: `['nullable', 'string', 'max:20']`
  - `country`: `['sometimes', 'required', 'string', Rule::enum(SupportedCountry::class)]`
  - `default_currency`: `['nullable', 'string', 'size:3']`
  - `iban`: `['nullable', 'string', 'max:34']`
  - `qr_iban`: `['nullable', 'string', 'max:34', function (string $attribute, mixed $value, Closure $fail): void {
    if (is_string($value) && $value !== '' && !app(QrBillGeneratorService::class)->isValidQrIban($value)) {
        $fail(__('qr_bill.errors.invalid_qr_iban'));
    }
}]`
  - `qrr_prefix`: `['nullable', 'string', 'regex:/^\d{1,6}$/']`
  - `default_reference_type`: `['nullable', Rule::in(['QRR', 'SCOR', 'NON'])]`
  - `qr_bill_perforation`: `['nullable', Rule::in(['NONE', 'DASHED_LINE', 'DASHED_LINE_WITH_SCISSORS'])]`
  - `sdi_code`: `['nullable', 'string', 'size:7']`
  - `pec_email`: `['nullable', 'email']`
  - `customs_approved_exporter_number`: `['nullable', 'string', 'max:50']`
  - `rex_exporter_number`: `['nullable', 'string', 'max:50']`
  - `eori_number`: `['nullable', 'string', 'max:17', new ValidFiscalIdentifier('eori')]`
  - `settings`: `['nullable', 'array']`
  - `settings.regime_fiscale`: `['nullable', Rule::enum(RegimeFiscale::class)]`
  - `settings.enasarco_agent_type`: `['nullable', Rule::in(EnasarcoParameter::AGENT_TYPES)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $tenant, message: 'Tenant settings updated successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (is_string($value) && TaxIdentifier::vatNumberTaken($value, (string) $tenant->id))`
  - Branch: `if (is_string($value) && $value !== '' && !app(QrBillGeneratorService::class)->isValidQrIban($value))`
  - Branch: `if (isset($validated['country']) && $validated['country'] !== $tenant->country && $this->hasPostedAccountingData())`
  - Branch: `if (array_key_exists('settings', $validated))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/users`

- **Route Name**: `settings.users`
- **Action**: `App\Http\Controllers\Api\V1\SettingsController@users`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $memberships->members($this->tenantContext->getTenant()), message: 'Tenant users retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions`

- **Route Name**: `subscriptions.index`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: collect($subscriptions->items())->map(fn(Subscription $subscription): array => $this->bridge->present($subscription))->all(), message: __('subscriptions.messages.list'), meta: ['current_page' => $subscriptions->currentPage(), 'last_page' => $subscriptions->lastPage(), 'per_page' => $subscriptions->perPage(), 'total' => $subscriptions->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->paginate()`, `$this->bridge->present()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions`

- **Route Name**: `subscriptions.store`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Subscriptions\StoreSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `interval`: `[$presence, Rule::enum(SubscriptionInterval::class)]`
    - `interval_count`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `start_date`: `[$presence, 'date']`
    - `end_date`: `['nullable', 'date', 'after:start_date']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `notify_days_before`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `[$presence, 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->bridge->present($subscription, true), __('subscriptions.messages.created'), Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->create()`, `$this->bridge->present()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/subscriptions/{id}`

- **Route Name**: `subscriptions.show`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->bridge->present(Subscription::query()->findOrFail($id), true), __('subscriptions.messages.retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->present()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/subscriptions/{id}`

- **Route Name**: `subscriptions.update`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Subscriptions\StoreSubscriptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[$presence, 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `name`: `[$presence, 'string', 'max:255']`
    - `interval`: `[$presence, Rule::enum(SubscriptionInterval::class)]`
    - `interval_count`: `['nullable', 'integer', 'min:1', 'max:12']`
    - `currency`: `[$presence, 'string', 'size:3']`
    - `start_date`: `[$presence, 'date']`
    - `end_date`: `['nullable', 'date', 'after:start_date']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `notify_days_before`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `[$presence, 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', Rule::exists('products', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->bridge->present($subscription, true), __('subscriptions.messages.updated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->update()`, `$this->bridge->present()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/subscriptions/{id}`

- **Route Name**: `subscriptions.destroy`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('subscriptions.messages.deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/{id}/bill`

- **Route Name**: `subscriptions.bill`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@bill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($result, trans_choice('subscriptions.messages.billed', $result['invoices_created']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->bill()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/subscriptions/{id}/cancel`

- **Route Name**: `subscriptions.cancel`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `POST /api/v1/subscriptions/{id}/pause`

- **Route Name**: `subscriptions.pause`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@pause`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `POST /api/v1/subscriptions/{id}/resume`

- **Route Name**: `subscriptions.resume`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@resume`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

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

### `GET|HEAD /api/v1/subscriptions/{id}/runs`

- **Route Name**: `subscriptions.runs`
- **Action**: `App\Http\Controllers\Api\V1\SubscriptionController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:subscriptions`, `App\Http\Middleware\MarkDeprecated:/api/v1/sub/contracts`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->bridge->runs(Subscription::query()->findOrFail($id)), __('subscriptions.messages.runs'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bridge->runs()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-qr-bill/generate-pdf`

- **Route Name**: `swiss-qr-bill.generate-pdf`
- **Action**: `App\Http\Controllers\Api\V1\SwissQrBillController@generatePdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\SwissQrBill\GenerateQrBillPdfRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', $this->tenantExists('invoices')]`
    - `mode`: `['nullable', Rule::in(QrBillPdfOptions::MODES)]`
    - `perforation`: `['nullable', Rule::in(QrBillPdfOptions::PERFORATIONS)]`
    - `language`: `['nullable', Rule::in(QrBillPdfOptions::LANGUAGES)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'generateQrBill', $invoice`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (QrBillGenerationException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-qr-bill/parse`

- **Route Name**: `swiss-qr-bill.parse`
- **Action**: `App\Http\Controllers\Api\V1\SwissQrBillController@parse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\SwissQrBill\ParseQrBillRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required_without:payload', 'file', 'mimes:pdf,png,jpg,jpeg,webp', 'max:10240']`
    - `payload`: `['required_without:file', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($parsed->toArray(), __('qr_bill.messages.parsed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (QrBillParseException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-qr-bill/validate-reference`

- **Route Name**: `swiss-qr-bill.validate-reference`
- **Action**: `App\Http\Controllers\Api\V1\SwissQrBillController@validateReference`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\SwissQrBill\ValidateQrReferenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `iban`: `['required', 'string', 'max:40']`
    - `reference`: `['nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['valid' => $result['valid'], 'reference_type' => $result['type'], 'reference' => $result['normalized'], 'formatted_reference' => $result['type'] === 'QRR' && $result['normalized'] !== null ? $validator->formatScorReference($result['normalized']) : $result['normalized'], 'is_qr_iban' => $validator->isValidQrIban($iban), 'errors' => array_map(fn(string $reason): string => __("qr_bill.errors.{$reason}"), $result['errors']), 'error_codes' => $result['errors']], __('qr_bill.messages.reference_checked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tenant/branding`

- **Route Name**: `tenant.branding`
- **Action**: `App\Http\Controllers\Api\V1\TenantBrandingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\TenantBrandingResource`
  - `brand_primary_color`: `$branding['brand_primary_color'] ?? null`
  - `brand_secondary_color`: `$branding['brand_secondary_color'] ?? null`
  - `brand_logo_url`: `$branding['brand_logo_url'] ?? null`
  - `default_theme`: `$branding['default_theme'] ?? 'system'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/tenant/branding`

- **Route Name**: `tenant.branding.update`
- **Action**: `App\Http\Controllers\Api\V1\TenantBrandingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Ui\UpdateTenantBrandingRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `brand_primary_color`: `['sometimes', 'nullable', 'string', 'regex:' . self::HEX_COLOR]`
    - `brand_secondary_color`: `['sometimes', 'nullable', 'string', 'regex:' . self::HEX_COLOR]`
    - `brand_logo_url`: `['sometimes', 'nullable', 'string', 'max:2048', 'regex:#^(https://[^\s]+|[A-Za-z0-9_][A-Za-z0-9_./-]*)$#']`
    - `default_theme`: `['sometimes', 'required', Rule::enum(ThemePreference::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\TenantBrandingResource`
  - `brand_primary_color`: `$branding['brand_primary_color'] ?? null`
  - `brand_secondary_color`: `$branding['brand_secondary_color'] ?? null`
  - `brand_logo_url`: `$branding['brand_logo_url'] ?? null`
  - `default_theme`: `$branding['default_theme'] ?? 'system'`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->tenantContext->setTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/time-attendance/clock-in`

- **Route Name**: `time-attendance.clock-in`
- **Action**: `App\Http\Controllers\Api\V1\TimeAttendanceController@clockIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ClockInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `clock_in`: `['nullable', 'date']`
    - `latitude`: `['nullable', 'numeric', 'between:-90,90']`
    - `longitude`: `['nullable', 'numeric', 'between:-180,180']`
    - `is_simplified_record`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\TimeEntryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `clock_in`: `$this->clock_in?->toIso8601String()`
  - `clock_out`: `$this->clock_out?->toIso8601String()`
  - `duration_hours`: `$this->clock_out ? round(max(0, ($this->clock_out->diffInMinutes($this->clock_in) - ($this->break_minutes ?? 0)) / 60.0), 2) : null`
  - `clock_in_lat`: `(float) $this->clock_in_lat`
  - `clock_in_lng`: `(float) $this->clock_in_lng`
  - `is_simplified_record`: `(bool) $this->is_simplified_record`
  - `break_minutes`: `(int) $this->break_minutes`
  - `approved_by`: `$this->approved_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Service / Action Calls**: `$this->legacyBridge->clockIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($activeEntry !== null)`
  - Branch: `if (!$geofence['allowed'])`
  - Branch: `if ($entry === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/time-attendance/clock-out`

- **Route Name**: `time-attendance.clock-out`
- **Action**: `App\Http\Controllers\Api\V1\TimeAttendanceController@clockOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\ClockOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `clock_out`: `['nullable', 'date']`
    - `break_minutes`: `['nullable', 'integer', 'min:0', 'max:720']`
    - `notes`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\TimeEntryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `clock_in`: `$this->clock_in?->toIso8601String()`
  - `clock_out`: `$this->clock_out?->toIso8601String()`
  - `duration_hours`: `$this->clock_out ? round(max(0, ($this->clock_out->diffInMinutes($this->clock_in) - ($this->break_minutes ?? 0)) / 60.0), 2) : null`
  - `clock_in_lat`: `(float) $this->clock_in_lat`
  - `clock_in_lng`: `(float) $this->clock_in_lng`
  - `is_simplified_record`: `(bool) $this->is_simplified_record`
  - `break_minutes`: `(int) $this->break_minutes`
  - `approved_by`: `$this->approved_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Service / Action Calls**: `$this->legacyBridge->clockOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($activeEntry === null)`
  - Branch: `if ($clockOutTime->isBefore($activeEntry->clock_in))`
  - Branch: `if ($activeEntry === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/time-attendance/compliance-check`

- **Route Name**: `time-attendance.compliance-check`
- **Action**: `App\Http\Controllers\Api\V1\TimeAttendanceController@complianceCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `start_date`
  - `end_date`
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['jurisdiction' => $jurisdiction, 'date_range' => ['start' => $startDate->toDateString(), 'end' => $endDate->toDateString()], 'audit' => $audit], message: 'Compliance verification completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->complianceService->checkSwissArGCompliance()`, `$this->complianceService->checkItalianCompliance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/time-attendance/entries`

- **Route Name**: `time-attendance.entries`
- **Action**: `App\Http\Controllers\Api\V1\TimeAttendanceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `from_date`
  - `to_date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\TimeEntryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `clock_in`: `$this->clock_in?->toIso8601String()`
  - `clock_out`: `$this->clock_out?->toIso8601String()`
  - `duration_hours`: `$this->clock_out ? round(max(0, ($this->clock_out->diffInMinutes($this->clock_in) - ($this->break_minutes ?? 0)) / 60.0), 2) : null`
  - `clock_in_lat`: `(float) $this->clock_in_lat`
  - `clock_in_lng`: `(float) $this->clock_in_lng`
  - `is_simplified_record`: `(bool) $this->is_simplified_record`
  - `break_minutes`: `(int) $this->break_minutes`
  - `approved_by`: `$this->approved_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$request->filled('all_users') || !$user->can('view-all-attendance'))`
  - Branch: `if ($request->filled('from_date'))`
  - Branch: `if ($request->filled('to_date'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/time-attendance/monthly-report`

- **Route Name**: `time-attendance.monthly-report`
- **Action**: `App\Http\Controllers\Api\V1\TimeAttendanceController@monthlyReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `App\Http\Middleware\MarkDeprecated:/api/v1/hr/time/events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `user_id` (default: `$currentUser->id`)
  - `year` (default: `now(`)
  - `month` (default: `now(`)
  - `jurisdiction`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\AttendanceReportRequest`
  - `authorize()`: `/** @var User $actor */
$actor = $this->user();
$targetUserId = $this->input('user_id');
if ($targetUserId === null || (string) $targetUserId === (string) $actor->getKey()) {
    return true;
}
return $gate->allows($actor, $tenantContext->getTenantId(), 'hr', 'read');`
  - **Regole**:
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `month`: `['nullable', 'integer', 'between:1,12']`
    - `user_id`: `['nullable', 'uuid']`
    - `jurisdiction`: `['nullable', 'in:IT,CH']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\TimeEntryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn() => ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email])`
  - `clock_in`: `$this->clock_in?->toIso8601String()`
  - `clock_out`: `$this->clock_out?->toIso8601String()`
  - `duration_hours`: `$this->clock_out ? round(max(0, ($this->clock_out->diffInMinutes($this->clock_in) - ($this->break_minutes ?? 0)) / 60.0), 2) : null`
  - `clock_in_lat`: `(float) $this->clock_in_lat`
  - `clock_in_lng`: `(float) $this->clock_in_lng`
  - `is_simplified_record`: `(bool) $this->is_simplified_record`
  - `break_minutes`: `(int) $this->break_minutes`
  - `approved_by`: `$this->approved_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->tenantContext->getTenant()`, `$this->complianceService->checkSwissArGCompliance()`, `$this->complianceService->checkItalianCompliance()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($entry->clock_out)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/translations`

- **Route Name**: `translations.storeOrUpdate`
- **Action**: `App\Http\Controllers\Api\TranslationController@storeOrUpdate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Translations\StoreTranslationRequest`
  - `authorize()`: `return $this->mayTargetRequestedScope();`
  - **Regole**:
    - `tenant_id`: `['nullable', 'string']`
    - `locale`: `['required', 'string', 'max:5']`
    - `key`: `['required', 'string', 'max:255']`
    - `value`: `['required', 'string']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['message' => 'Translation saved successfully', 'data' => $translation], Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($tenantId)`
  - Branch: `else (ramo negativo di `$tenantId`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/translations/{locale}`

- **Route Name**: `translations.index`
- **Action**: `App\Http\Controllers\Api\TranslationController@index`
- **Middleware**: `api`

#### Parametri di Route e Query String
- **Route Params**: `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['locale' => $locale, 'tenant_id' => $tenantId, 'translations' => (object) $translations])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($base !== $locale)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/import-camt`

- **Route Name**: `treasury.import-camt`
- **Action**: `App\Http\Controllers\Api\V1\TreasuryController@importCamt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`, `App\Http\Middleware\MarkDeprecated:/api/v1/sales/payment-imports`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bank_account_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `camt_file`: `['required', 'file', 'mimes:xml,txt', 'max:10240']`
  - `bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['imported_records' => $imported], message: "CAMT file parsed successfully: {$imported} transactions recorded")`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$loaded)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/import-cbi`

- **Route Name**: `treasury.import-cbi`
- **Action**: `App\Http\Controllers\Api\V1\TreasuryController@importCbi`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cbi_file`: `['required', 'file', 'max:10240']`
  - `bank_account_id`: `['required', 'uuid', $this->tenantOwns('bank_accounts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['status' => 'parsed', 'records' => 5], message: 'Italian CBI statement records parsed successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/treasury/reconciliation/auto-match`

- **Route Name**: `treasury.reconciliation.auto-match`
- **Action**: `App\Http\Controllers\Api\V1\TreasuryController@autoMatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['processed_transactions' => $unmatched->count(), 'matched_invoices' => $matchedCount], message: "Reconciliation complete: {$matchedCount} transactions matched.")`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($tx->reference))`
  - Branch: `if ($qrMatch)`
  - Branch: `if (!$matchedInvoice && !empty($tx->reference))`
  - Branch: `if ($matchedInvoice !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/treasury/transactions`

- **Route Name**: `treasury.transactions`
- **Action**: `App\Http\Controllers\Api\V1\TreasuryController@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search` (default: `''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $transactions, message: 'Transactions retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'bankAccount:id,bank_name,iban'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/user/preferences`

- **Route Name**: `user.preferences`
- **Action**: `App\Http\Controllers\Api\V1\UserPreferencesController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->preferencesOf($user), message: 'Preferences retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/user/preferences`

- **Route Name**: `user.preferences.update`
- **Action**: `App\Http\Controllers\Api\V1\UserPreferencesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\User\UpdateUserPreferencesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `theme_preference`: `['sometimes', 'string', Rule::in(['light', 'dark', 'system'])]`
    - `ui_density`: `['sometimes', 'string', Rule::in(['compact', 'comfortable', 'spacious'])]`
    - `reduced_motion`: `['sometimes', 'nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $this->preferencesOf($user), message: 'Preferences saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/sdi`

- **Route Name**: `webhooks.sdi`
- **Action**: `App\Http\Controllers\Api\V1\SdiWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sdi\SdiNotificationRequest`
  - `authorize()`: `$expected = (string) config('services.sdi.webhook_secret');
$given = (string) $this->header('X-Webhook-Secret');
return $expected !== '' && hash_equals($expected, $given);`
  - **Regole**:
    - `provider`: `['required', 'string', 'max:30']`
    - `uuid`: `['required', 'string', 'max:64']`
    - `event_type`: `['required', 'string', 'max:20']`
    - `message`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['status' => $log->status, 'invoice_id' => $log->invoice_id], __('sdi.messages.notification_received'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->processNotification->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/sdi/incoming-invoice`

- **Route Name**: `webhooks.sdi.incoming-invoice`
- **Action**: `App\Http\Controllers\Api\V1\IncomingInvoiceWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Sdi\ReceiveIncomingInvoiceRequest`
  - **Regole**:
    - `provider`: `['nullable', 'string', 'max:30']`
    - `file_name`: `['nullable', 'string', 'max:255']`
    - `xml`: `['required', 'string', 'max:10485760']`

#### Response Schema (Status: 200, 201, 422)
- **Inline Response**: `successResponse(['status' => $existing->status, 'duplicate' => true], __('purchases.messages.webhook_received'))`
- **Inline Response**: `successResponse(['status' => $existing->status, 'duplicate' => true], __('purchases.messages.webhook_received'))`
- **Inline Response**: `successResponse(['status' => 'processed', 'duplicate' => false, 'documents' => count($results)], __('purchases.messages.webhook_received'), Response::HTTP_CREATED)`
- **Inline Response**: `successResponse(['status' => $existing?->status ?? 'processed', 'duplicate' => true], __('purchases.messages.webhook_received'))`
- **Inline Response**: `successResponse(['status' => $existing->status, 'duplicate' => true], __('purchases.messages.webhook_received'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->parser->recipientVat()`, `$this->processWebhook->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($existing !== null)`
  - Branch: `if ($candidates->count() > 1)`
  - Branch: `if ($tenant === null)`
  - Branch: `if ($existing !== null)`
  - Branch: `if ($existing !== null)`
  - Branch: `catch (InvalidArgumentException)`
  - Branch: `catch (LockTimeoutException)`
  - Branch: `catch (UniqueConstraintViolationException)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

