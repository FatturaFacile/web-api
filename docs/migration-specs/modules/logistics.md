# Modulo: LOGISTICS

Totale endpoint: **68**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/logistics/consignment/agreements` | `logistics.legacy.consignment.agreements` | `Modules\Logistics\Http\Controllers\ConsignmentController@agreements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/logistics/consignment/agreements` | `logistics.legacy.consignment.agreements.store` | `Modules\Logistics\Http\Controllers\ConsignmentController@storeAgreement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `POST` | `/api/v1/logistics/consignment/agreements/{id}/terminate` | `logistics.legacy.consignment.agreements.terminate` | `Modules\Logistics\Http\Controllers\ConsignmentController@terminateAgreement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/logistics/consignment/consumption-reports` | `logistics.legacy.consignment.reports` | `Modules\Logistics\Http\Controllers\ConsignmentController@declarations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/logistics/consignment/consumption-reports` | `logistics.legacy.consignment.declare-legacy` | `Modules\Logistics\Http\Controllers\ConsignmentController@declare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/logistics/consignment/declarations` | `logistics.legacy.consignment.declarations` | `Modules\Logistics\Http\Controllers\ConsignmentController@declarations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/logistics/consignment/declarations` | `logistics.legacy.consignment.declare` | `Modules\Logistics\Http\Controllers\ConsignmentController@declare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/logistics/consignment/ledger` | `logistics.legacy.consignment.ledger` | `Modules\Logistics\Http\Controllers\ConsignmentController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/consignment/valuation` | `logistics.legacy.consignment.valuation` | `Modules\Logistics\Http\Controllers\ConsignmentController@valuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/logistics/consignment/vendor-receipts` | `logistics.legacy.consignment.vendor-receipts` | `Modules\Logistics\Http\Controllers\ConsignmentController@vendorReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/logistics/delivery-notes` | `logistics.ddt.index` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/logistics/delivery-notes` | `logistics.ddt.store` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create` |
| `POST` | `/api/v1/logistics/delivery-notes/deferred-invoice` | `logistics.ddt.deferred-invoice` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@deferredInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice` |
| `POST` | `/api/v1/logistics/delivery-notes/deferred-invoicing/run` | `logistics.ddt.deferred-invoicing.run` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@runDeferredInvoicing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice` |
| `POST` | `/api/v1/logistics/delivery-notes/from-orders` | `logistics.ddt.from-orders` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@fromOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create` |
| `GET|HEAD` | `/api/v1/logistics/delivery-notes/unbilled` | `logistics.ddt.unbilled` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@unbilled` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice` |
| `GET|HEAD` | `/api/v1/logistics/delivery-notes/{id}` | `logistics.ddt.show` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `PUT` | `/api/v1/logistics/delivery-notes/{id}` | `logistics.ddt.update` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.update` |
| `DELETE` | `/api/v1/logistics/delivery-notes/{id}` | `logistics.ddt.destroy` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.delete` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/accept-approval` | `logistics.ddt.accept-approval` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@acceptApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/awb` | `logistics.ddt.awb` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@assignAwb` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/cancel` | `logistics.ddt.cancel` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.cancel` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/deliver` | `logistics.ddt.deliver` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@deliver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/dispatch` | `logistics.ddt.dispatch` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `POST` | `/api/v1/logistics/delivery-notes/{id}/issue` | `logistics.ddt.issue` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@issue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `GET|HEAD` | `/api/v1/logistics/delivery-notes/{id}/pdf` | `logistics.ddt.pdf` | `Modules\Logistics\Http\Controllers\DeliveryNoteController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.pdf` |
| `GET|HEAD` | `/api/v1/logistics/lookups/open-orders` | `logistics.lookups.open-orders` | `Modules\Logistics\Http\Controllers\LogisticsLookupController@openOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create` |
| `GET|HEAD` | `/api/v1/logistics/lookups/partners` | `logistics.lookups.partners` | `Modules\Logistics\Http\Controllers\LogisticsLookupController@partners` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/lookups/products` | `logistics.lookups.products` | `Modules\Logistics\Http\Controllers\LogisticsLookupController@products` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/lookups/warehouses` | `logistics.lookups.warehouses` | `Modules\Logistics\Http\Controllers\LogisticsLookupController@warehouses` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/reports/inventory-valuation` | `logistics.legacy.reports.inventory-valuation` | `Modules\Logistics\Http\Controllers\ConsignmentController@valuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/reports/third-party-register` | `logistics.legacy.reports.third-party-register` | `Modules\Logistics\Http\Controllers\ConsignmentController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/logistics/transfer-discrepancies` | `logistics.legacy.discrepancies.index` | `Modules\Logistics\Http\Controllers\StockTransferController@discrepancies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfer-discrepancies/{id}/resolve` | `logistics.legacy.discrepancies.resolve` | `Modules\Logistics\Http\Controllers\StockTransferController@resolveDiscrepancy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `GET|HEAD` | `/api/v1/logistics/transfers` | `logistics.legacy.transfers.index` | `Modules\Logistics\Http\Controllers\StockTransferController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfers` | `logistics.legacy.transfers.store` | `Modules\Logistics\Http\Controllers\StockTransferController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `GET|HEAD` | `/api/v1/logistics/transfers/{id}` | `logistics.legacy.transfers.show` | `Modules\Logistics\Http\Controllers\StockTransferController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfers/{id}/approve` | `logistics.legacy.transfers.approve` | `Modules\Logistics\Http\Controllers\StockTransferController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/logistics/transfers/{id}/cancel` | `logistics.legacy.transfers.cancel` | `Modules\Logistics\Http\Controllers\StockTransferController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfers/{id}/close` | `logistics.legacy.transfers.close` | `Modules\Logistics\Http\Controllers\StockTransferController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/logistics/transfers/{id}/discrepancies/{discrepancyId}/resolve` | `logistics.legacy.transfers.discrepancies.resolve` | `Modules\Logistics\Http\Controllers\StockTransferController@resolveTransferDiscrepancy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/logistics/transfers/{id}/receive` | `logistics.legacy.transfers.receive` | `Modules\Logistics\Http\Controllers\StockTransferController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfers/{id}/scan` | `logistics.legacy.transfers.scan` | `Modules\Logistics\Http\Controllers\StockTransferController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/logistics/transfers/{id}/ship` | `logistics.legacy.transfers.ship` | `Modules\Logistics\Http\Controllers\StockTransferController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `GET|HEAD` | `/api/v1/wms/consignment/agreements` | `wms.consignment.agreements` | `Modules\Logistics\Http\Controllers\ConsignmentController@agreements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/wms/consignment/agreements` | `wms.consignment.agreements.store` | `Modules\Logistics\Http\Controllers\ConsignmentController@storeAgreement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `POST` | `/api/v1/wms/consignment/agreements/{id}/terminate` | `wms.consignment.agreements.terminate` | `Modules\Logistics\Http\Controllers\ConsignmentController@terminateAgreement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/wms/consignment/consumption-reports` | `wms.consignment.reports` | `Modules\Logistics\Http\Controllers\ConsignmentController@declarations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/wms/consignment/consumption-reports` | `wms.consignment.declare-legacy` | `Modules\Logistics\Http\Controllers\ConsignmentController@declare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/wms/consignment/declarations` | `wms.consignment.declarations` | `Modules\Logistics\Http\Controllers\ConsignmentController@declarations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/wms/consignment/declarations` | `wms.consignment.declare` | `Modules\Logistics\Http\Controllers\ConsignmentController@declare` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/wms/consignment/ledger` | `wms.consignment.ledger` | `Modules\Logistics\Http\Controllers\ConsignmentController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/wms/consignment/valuation` | `wms.consignment.valuation` | `Modules\Logistics\Http\Controllers\ConsignmentController@valuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/wms/consignment/vendor-receipts` | `wms.consignment.vendor-receipts` | `Modules\Logistics\Http\Controllers\ConsignmentController@vendorReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile` |
| `GET|HEAD` | `/api/v1/wms/reports/inventory-valuation` | `wms.reports.inventory-valuation` | `Modules\Logistics\Http\Controllers\ConsignmentController@valuation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/wms/reports/third-party-register` | `wms.reports.third-party-register` | `Modules\Logistics\Http\Controllers\ConsignmentController@register` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `GET|HEAD` | `/api/v1/wms/transfer-discrepancies` | `wms.discrepancies.index` | `Modules\Logistics\Http\Controllers\StockTransferController@discrepancies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfer-discrepancies/{id}/resolve` | `wms.discrepancies.resolve` | `Modules\Logistics\Http\Controllers\StockTransferController@resolveDiscrepancy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `GET|HEAD` | `/api/v1/wms/transfers` | `wms.transfers.index` | `Modules\Logistics\Http\Controllers\StockTransferController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfers` | `wms.transfers.store` | `Modules\Logistics\Http\Controllers\StockTransferController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `GET|HEAD` | `/api/v1/wms/transfers/{id}` | `wms.transfers.show` | `Modules\Logistics\Http\Controllers\StockTransferController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfers/{id}/approve` | `wms.transfers.approve` | `Modules\Logistics\Http\Controllers\StockTransferController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/wms/transfers/{id}/cancel` | `wms.transfers.cancel` | `Modules\Logistics\Http\Controllers\StockTransferController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfers/{id}/close` | `wms.transfers.close` | `Modules\Logistics\Http\Controllers\StockTransferController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/wms/transfers/{id}/discrepancies/{discrepancyId}/resolve` | `wms.transfers.discrepancies.resolve` | `Modules\Logistics\Http\Controllers\StockTransferController@resolveTransferDiscrepancy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve` |
| `POST` | `/api/v1/wms/transfers/{id}/receive` | `wms.transfers.receive` | `Modules\Logistics\Http\Controllers\StockTransferController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfers/{id}/scan` | `wms.transfers.scan` | `Modules\Logistics\Http\Controllers\StockTransferController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |
| `POST` | `/api/v1/wms/transfers/{id}/ship` | `wms.transfers.ship` | `Modules\Logistics\Http\Controllers\StockTransferController@ship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\Logistics\Http\Middleware\WrapApiEnvelope, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/logistics/consignment/agreements`

- **Route Name**: `logistics.legacy.consignment.agreements`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@agreements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `direction`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/consignment/agreements`

- **Route Name**: `logistics.legacy.consignment.agreements.store`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@storeAgreement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\StoreConsignmentAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `agreement_number`: `['nullable', 'string', 'max:50']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `billing_frequency`: `['nullable', Rule::in(['monthly', 'quarterly', 'on_demand'])]`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->createAgreement($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->createAgreement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/consignment/agreements/{id}/terminate`

- **Route Name**: `logistics.legacy.consignment.agreements.terminate`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@terminateAgreement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->service->terminateAgreement(ConsignmentAgreement::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->terminateAgreement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/consignment/consumption-reports`

- **Route Name**: `logistics.legacy.consignment.reports`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declarations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/consignment/consumption-reports`

- **Route Name**: `logistics.legacy.consignment.declare-legacy`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `agreement_id`: `['nullable', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $action->execute($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/consignment/declarations`

- **Route Name**: `logistics.legacy.consignment.declarations`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declarations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/consignment/declarations`

- **Route Name**: `logistics.legacy.consignment.declare`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `agreement_id`: `['nullable', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $action->execute($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/consignment/ledger`

- **Route Name**: `logistics.legacy.consignment.ledger`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['sometimes', 'uuid']`
  - `partner_id`: `['sometimes', 'uuid']`
  - `from`: `['sometimes', 'date']`
  - `to`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->ledger($data['warehouse_id'] ?? null, $data['partner_id'] ?? null, $data['from'] ?? null, $data['to'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->ledger()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/consignment/valuation`

- **Route Name**: `logistics.legacy.consignment.valuation`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@valuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->execute()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/consignment/vendor-receipts`

- **Route Name**: `logistics.legacy.consignment.vendor-receipts`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@vendorReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\VendorReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->receiveVendorStock($data['warehouse_id'], $data['lines'])], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->receiveVendorStock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/delivery-notes`

- **Route Name**: `logistics.ddt.index`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `type`
  - `transport_reason_code`
  - `contact_id`
  - `destination_warehouse_id`
  - `date_from`
  - `date_to`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes`

- **Route Name**: `logistics.ddt.store`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $note], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException|DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/deferred-invoice`

- **Route Name**: `logistics.ddt.deferred-invoice`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@deferredInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `delivery_note_ids`: `['required', 'array', 'min:1']`
  - `delivery_note_ids.*`: `['required', 'uuid']`
  - `enforce_same_month`: `['sometimes', 'boolean']`
  - `due_date`: `['sometimes', 'date']`
  - `payment_method`: `['sometimes', 'string', 'max:10']`
  - `payment_terms`: `['sometimes', 'string', 'max:10']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $invoice], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->issueDeferredInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException|DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/deferred-invoicing/run`

- **Route Name**: `logistics.ddt.deferred-invoicing.run`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@runDeferredInvoicing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `up_to`: `['sometimes', 'date']`
  - `contact_id`: `['sometimes', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $invoices], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->runDeferredInvoicing()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException|DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/from-orders`

- **Route Name**: `logistics.ddt.from-orders`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@fromOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **Inline Response**: `response()->json(['data' => $note], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->createFromOrders()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException|DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/delivery-notes/unbilled`

- **Route Name**: `logistics.ddt.unbilled`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@unbilled`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->billing->unbilledByCustomer()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->unbilledByCustomer()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/delivery-notes/{id}`

- **Route Name**: `logistics.ddt.show`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => SalesDeliveryNote::query()->with(['items', 'invoiceLinks'])->findOrFail($id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items', 'invoiceLinks']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/logistics/delivery-notes/{id}`

- **Route Name**: `logistics.ddt.update`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.update`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/logistics/delivery-notes/{id}`

- **Route Name**: `logistics.ddt.destroy`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.delete`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/accept-approval`

- **Route Name**: `logistics.ddt.accept-approval`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@acceptApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->acceptOnApproval()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/awb`

- **Route Name**: `logistics.ddt.awb`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@assignAwb`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `awb_number`: `['required', 'string', 'max:60']`
  - `carrier_tracking_url`: `['nullable', 'url', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->assignAwb()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/cancel`

- **Route Name**: `logistics.ddt.cancel`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.cancel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/deliver`

- **Route Name**: `logistics.ddt.deliver`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@deliver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `recipient_signature_name`: `['nullable', 'string', 'max:150']`
  - `delivered_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->markDelivered()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/dispatch`

- **Route Name**: `logistics.ddt.dispatch`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->startTransit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/delivery-notes/{id}/issue`

- **Route Name**: `logistics.ddt.issue`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@issue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->issue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/delivery-notes/{id}/pdf`

- **Route Name**: `logistics.ddt.pdf`
- **Action**: `Modules\Logistics\Http\Controllers\DeliveryNoteController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.pdf`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `hide_prices`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `hide_prices`: `['sometimes', 'boolean']`
  - `lang`: `['sometimes', Rule::in(['it', 'en', 'de', 'fr'])]`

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

### `GET|HEAD /api/v1/logistics/lookups/open-orders`

- **Route Name**: `logistics.lookups.open-orders`
- **Action**: `Modules\Logistics\Http\Controllers\LogisticsLookupController@openOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $data])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($remaining > 0)`
  - Branch: `if ($items !== [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/lookups/partners`

- **Route Name**: `logistics.lookups.partners`
- **Action**: `Modules\Logistics\Http\Controllers\LogisticsLookupController@partners`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `search` (default: `''`)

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

### `GET|HEAD /api/v1/logistics/lookups/products`

- **Route Name**: `logistics.lookups.products`
- **Action**: `Modules\Logistics\Http\Controllers\LogisticsLookupController@products`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `search` (default: `''`)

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

### `GET|HEAD /api/v1/logistics/lookups/warehouses`

- **Route Name**: `logistics.lookups.warehouses`
- **Action**: `Modules\Logistics\Http\Controllers\LogisticsLookupController@warehouses`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `warehouse_type`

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

### `GET|HEAD /api/v1/logistics/reports/inventory-valuation`

- **Route Name**: `logistics.legacy.reports.inventory-valuation`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@valuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->execute()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/reports/third-party-register`

- **Route Name**: `logistics.legacy.reports.third-party-register`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `partner_id`: `['sometimes', 'uuid']`
  - `from`: `['sometimes', 'date']`
  - `to`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $register->register($data['partner_id'] ?? null, $data['from'] ?? null, $data['to'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/transfer-discrepancies`

- **Route Name**: `logistics.legacy.discrepancies.index`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@discrepancies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25)))->through(fn(TransferDiscrepancy $d): array => TransferOrderResource::discrepancy($d)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/transfer-discrepancies/{id}/resolve`

- **Route Name**: `logistics.legacy.discrepancies.resolve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@resolveDiscrepancy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ResolveTransferDiscrepancyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution`: `['required', Rule::in(DiscrepancyStatus::resolutions())]`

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

### `GET|HEAD /api/v1/logistics/transfers`

- **Route Name**: `logistics.legacy.transfers.index`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `direction`
  - `status`
  - `purpose`
  - `is_inter_company`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Logistics\Http\Resources\TransferOrderResource`
  - `id`: `(string) $order->id`
  - `transfer_number`: `(string) $order->transfer_number`
  - `purpose`: `(string) $order->purpose`
  - `status`: `(string) $order->status`
  - `origin_warehouse_id`: `(string) $order->source_warehouse_id`
  - `source_warehouse_id`: `(string) $order->source_warehouse_id`
  - `destination_warehouse_id`: `(string) $order->destination_warehouse_id`
  - `transit_bin_id`: `$order->transit_bin_id`
  - `delivery_note_id`: `$order->delivery_note_id`
  - `inter_company_invoice_id`: `$order->inter_company_invoice_id`
  - `is_inter_company`: `(bool) $order->is_inter_company`
  - `shipped_at`: `$order->shipped_at?->toIso8601String()`
  - `received_at`: `$order->received_at?->toIso8601String()`
  - `approved_at`: `$order->approved_at?->toIso8601String()`
  - `closed_at`: `$order->closed_at?->toIso8601String()`
  - `notes`: `$order->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $order->lines->map(fn(TransferOrderLine $line): array => self::line($line))->values()->all())`
  - `discrepancies`: `$this->whenLoaded('discrepancies', fn(): array => $order->discrepancies->map(fn(TransferDiscrepancy $d): array => self::discrepancy($d))->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($direction) => 'inbound'`
  - Branch: `match ($direction) => 'outbound'`
  - Branch: `match ($direction) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/transfers`

- **Route Name**: `logistics.legacy.transfers.store`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\StoreTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purpose`: `['required', Rule::in(TransferPurpose::values())]`
    - `origin_warehouse_id`: `['required', 'uuid']`
    - `destination_warehouse_id`: `['required', 'uuid']`
    - `transit_warehouse_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/logistics/transfers/{id}`

- **Route Name**: `logistics.legacy.transfers.show`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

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

### `POST /api/v1/logistics/transfers/{id}/approve`

- **Route Name**: `logistics.legacy.transfers.approve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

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

### `POST /api/v1/logistics/transfers/{id}/cancel`

- **Route Name**: `logistics.legacy.transfers.cancel`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/transfers/{id}/close`

- **Route Name**: `logistics.legacy.transfers.close`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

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

### `POST /api/v1/logistics/transfers/{id}/discrepancies/{discrepancyId}/resolve`

- **Route Name**: `logistics.legacy.transfers.discrepancies.resolve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@resolveTransferDiscrepancy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

#### Parametri di Route e Query String
- **Route Params**: `id`, `discrepancyId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ResolveTransferDiscrepancyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution`: `['required', Rule::in(DiscrepancyStatus::resolutions())]`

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

### `POST /api/v1/logistics/transfers/{id}/receive`

- **Route Name**: `logistics.legacy.transfers.receive`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ReceiveTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `final`: `['sometimes', 'boolean']`
    - `lines`: `['sometimes', 'array']`
    - `lines.*.line_id`: `['required', 'uuid']`
    - `lines.*.received_qty`: `['required_without:lines.*.damaged_qty', 'nullable', 'numeric', 'min:0']`
    - `lines.*.damaged_qty`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.discrepancy_reason`: `['nullable', 'string', 'max:255']`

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

### `POST /api/v1/logistics/transfers/{id}/scan`

- **Route Name**: `logistics.legacy.transfers.scan`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ScanTransferLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => LogisticsMessage::get('LOGISTICS.ERRORS.LINE_NOT_IN_TRANSFER', ['line' => $code])], 422)`
- **Inline Response**: `response()->json(['data' => ['line' => TransferOrderResource::line($line), 'outstanding_qty' => round((float) $line->quantity_shipped - (float) $line->quantity_received - (float) $line->quantity_damaged, 4)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($line === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/logistics/transfers/{id}/ship`

- **Route Name**: `logistics.legacy.transfers.ship`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ShipTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `carrier_license_plate`: `['nullable', 'string', 'max:30']`
    - `transport_by`: `['nullable', Rule::in(['sender', 'recipient', 'carrier'])]`
    - `carriage_terms`: `['nullable', Rule::in(['free', 'collect', 'free_with_charge'])]`
    - `goods_appearance`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:0']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0']`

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

### `GET|HEAD /api/v1/wms/consignment/agreements`

- **Route Name**: `wms.consignment.agreements`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@agreements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `direction`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/consignment/agreements`

- **Route Name**: `wms.consignment.agreements.store`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@storeAgreement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\StoreConsignmentAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `partner_id`: `['nullable', 'uuid']`
    - `agreement_number`: `['nullable', 'string', 'max:50']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `billing_frequency`: `['nullable', Rule::in(['monthly', 'quarterly', 'on_demand'])]`
    - `payment_terms_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->createAgreement($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->createAgreement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/consignment/agreements/{id}/terminate`

- **Route Name**: `wms.consignment.agreements.terminate`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@terminateAgreement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->service->terminateAgreement(ConsignmentAgreement::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->terminateAgreement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/consignment/consumption-reports`

- **Route Name**: `wms.consignment.reports`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declarations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/consignment/consumption-reports`

- **Route Name**: `wms.consignment.declare-legacy`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `agreement_id`: `['nullable', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $action->execute($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/consignment/declarations`

- **Route Name**: `wms.consignment.declarations`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declarations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/consignment/declarations`

- **Route Name**: `wms.consignment.declare`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@declare`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\DeclareConsumptionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `agreement_id`: `['nullable', 'uuid']`
    - `period_start`: `['required', 'date']`
    - `period_end`: `['required', 'date', 'after_or_equal:period_start']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $action->execute($request->validated())], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/consignment/ledger`

- **Route Name**: `wms.consignment.ledger`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `warehouse_id`: `['sometimes', 'uuid']`
  - `partner_id`: `['sometimes', 'uuid']`
  - `from`: `['sometimes', 'date']`
  - `to`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->ledger($data['warehouse_id'] ?? null, $data['partner_id'] ?? null, $data['from'] ?? null, $data['to'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->ledger()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/consignment/valuation`

- **Route Name**: `wms.consignment.valuation`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@valuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->execute()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/consignment/vendor-receipts`

- **Route Name**: `wms.consignment.vendor-receipts`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@vendorReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.consignment.reconcile`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\VendorReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `warehouse_id`: `['required', 'uuid']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->receiveVendorStock($data['warehouse_id'], $data['lines'])], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->receiveVendorStock()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/reports/inventory-valuation`

- **Route Name**: `wms.reports.inventory-valuation`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@valuation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $query->execute()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/reports/third-party-register`

- **Route Name**: `wms.reports.third-party-register`
- **Action**: `Modules\Logistics\Http\Controllers\ConsignmentController@register`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `partner_id`: `['sometimes', 'uuid']`
  - `from`: `['sometimes', 'date']`
  - `to`: `['sometimes', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $register->register($data['partner_id'] ?? null, $data['from'] ?? null, $data['to'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/transfer-discrepancies`

- **Route Name**: `wms.discrepancies.index`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@discrepancies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($query->paginate(min(100, (int) $request->query('per_page', 25)))->through(fn(TransferDiscrepancy $d): array => TransferOrderResource::discrepancy($d)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/transfer-discrepancies/{id}/resolve`

- **Route Name**: `wms.discrepancies.resolve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@resolveDiscrepancy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ResolveTransferDiscrepancyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution`: `['required', Rule::in(DiscrepancyStatus::resolutions())]`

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

### `GET|HEAD /api/v1/wms/transfers`

- **Route Name**: `wms.transfers.index`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `warehouse_id`
  - `direction`
  - `status`
  - `purpose`
  - `is_inter_company`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Logistics\Http\Resources\TransferOrderResource`
  - `id`: `(string) $order->id`
  - `transfer_number`: `(string) $order->transfer_number`
  - `purpose`: `(string) $order->purpose`
  - `status`: `(string) $order->status`
  - `origin_warehouse_id`: `(string) $order->source_warehouse_id`
  - `source_warehouse_id`: `(string) $order->source_warehouse_id`
  - `destination_warehouse_id`: `(string) $order->destination_warehouse_id`
  - `transit_bin_id`: `$order->transit_bin_id`
  - `delivery_note_id`: `$order->delivery_note_id`
  - `inter_company_invoice_id`: `$order->inter_company_invoice_id`
  - `is_inter_company`: `(bool) $order->is_inter_company`
  - `shipped_at`: `$order->shipped_at?->toIso8601String()`
  - `received_at`: `$order->received_at?->toIso8601String()`
  - `approved_at`: `$order->approved_at?->toIso8601String()`
  - `closed_at`: `$order->closed_at?->toIso8601String()`
  - `notes`: `$order->notes`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $order->lines->map(fn(TransferOrderLine $line): array => self::line($line))->values()->all())`
  - `discrepancies`: `$this->whenLoaded('discrepancies', fn(): array => $order->discrepancies->map(fn(TransferDiscrepancy $d): array => self::discrepancy($d))->values()->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($direction) => 'inbound'`
  - Branch: `match ($direction) => 'outbound'`
  - Branch: `match ($direction) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/transfers`

- **Route Name**: `wms.transfers.store`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\StoreTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purpose`: `['required', Rule::in(TransferPurpose::values())]`
    - `origin_warehouse_id`: `['required', 'uuid']`
    - `destination_warehouse_id`: `['required', 'uuid']`
    - `transit_warehouse_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['required', 'uuid']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.description`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/wms/transfers/{id}`

- **Route Name**: `wms.transfers.show`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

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

### `POST /api/v1/wms/transfers/{id}/approve`

- **Route Name**: `wms.transfers.approve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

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

### `POST /api/v1/wms/transfers/{id}/cancel`

- **Route Name**: `wms.transfers.cancel`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/transfers/{id}/close`

- **Route Name**: `wms.transfers.close`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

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

### `POST /api/v1/wms/transfers/{id}/discrepancies/{discrepancyId}/resolve`

- **Route Name**: `wms.transfers.discrepancies.resolve`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@resolveTransferDiscrepancy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.approve`

#### Parametri di Route e Query String
- **Route Params**: `id`, `discrepancyId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ResolveTransferDiscrepancyRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `resolution`: `['required', Rule::in(DiscrepancyStatus::resolutions())]`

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

### `POST /api/v1/wms/transfers/{id}/receive`

- **Route Name**: `wms.transfers.receive`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ReceiveTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `final`: `['sometimes', 'boolean']`
    - `lines`: `['sometimes', 'array']`
    - `lines.*.line_id`: `['required', 'uuid']`
    - `lines.*.received_qty`: `['required_without:lines.*.damaged_qty', 'nullable', 'numeric', 'min:0']`
    - `lines.*.damaged_qty`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.discrepancy_reason`: `['nullable', 'string', 'max:255']`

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

### `POST /api/v1/wms/transfers/{id}/scan`

- **Route Name**: `wms.transfers.scan`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ScanTransferLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => LogisticsMessage::get('LOGISTICS.ERRORS.LINE_NOT_IN_TRANSFER', ['line' => $code])], 422)`
- **Inline Response**: `response()->json(['data' => ['line' => TransferOrderResource::line($line), 'outstanding_qty' => round((float) $line->quantity_shipped - (float) $line->quantity_received - (float) $line->quantity_damaged, 4)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines.item'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($line === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/wms/transfers/{id}/ship`

- **Route Name**: `wms.transfers.ship`
- **Action**: `Modules\Logistics\Http\Controllers\StockTransferController@ship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\Logistics\Http\Middleware\WrapApiEnvelope`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:logistics.transfers.manage`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Logistics\Http\Requests\ShipTransferOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `carrier_license_plate`: `['nullable', 'string', 'max:30']`
    - `transport_by`: `['nullable', Rule::in(['sender', 'recipient', 'carrier'])]`
    - `carriage_terms`: `['nullable', Rule::in(['free', 'collect', 'free_with_charge'])]`
    - `goods_appearance`: `['nullable', 'string', 'max:100']`
    - `packages_count`: `['nullable', 'integer', 'min:0']`
    - `gross_weight_kg`: `['nullable', 'numeric', 'min:0']`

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

