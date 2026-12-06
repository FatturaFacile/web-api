# Modulo: PROCUREMENT

Totale endpoint: **129**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/invoice-approvals/matrices` | `invoice-approvals.matrices.index` | `Modules\Procurement\Http\Controllers\InvoiceApprovalController@matrices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `POST` | `/api/v1/invoice-approvals/matrices` | `invoice-approvals.matrices.store` | `Modules\Procurement\Http\Controllers\InvoiceApprovalController@storeMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `DELETE` | `/api/v1/invoice-approvals/matrices/{id}` | `invoice-approvals.matrices.destroy` | `Modules\Procurement\Http\Controllers\InvoiceApprovalController@destroyMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/procurement/analytics/open-orders` | `procurement.analytics.open-orders` | `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@openOrders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/analytics/price-variance` | `procurement.analytics.price-variance` | `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@priceVariance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/analytics/spend` | `procurement.analytics.spend` | `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@spend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/approval-matrices` | `procurement.approval-matrices.index` | `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@matrices` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/approval-matrices` | `procurement.approval-matrices.store` | `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@storeMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/approval-matrices/{id}` | `procurement.approval-matrices.destroy` | `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@destroyMatrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/catalogs` | `procurement.catalogs.index` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/catalogs` | `procurement.catalogs.store` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/catalogs/{id}` | `procurement.catalogs.show` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/catalogs/{id}` | `procurement.catalogs.update` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/catalogs/{id}/price` | `procurement.catalogs.price` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@price` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/catalogs/{id}/prices` | `procurement.catalogs.prices.store` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@storePrice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/contracts` | `procurement.contracts.index` | `Modules\Procurement\Http\Controllers\SupplierContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/contracts` | `procurement.contracts.store` | `Modules\Procurement\Http\Controllers\SupplierContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/contracts/{contract}` | `procurement.contracts.show` | `Modules\Procurement\Http\Controllers\SupplierContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT|PATCH` | `/api/v1/procurement/contracts/{contract}` | `procurement.contracts.update` | `Modules\Procurement\Http\Controllers\SupplierContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/contracts/{contract}` | `procurement.contracts.destroy` | `Modules\Procurement\Http\Controllers\SupplierContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/contracts/{id}/balance` | `procurement.contracts.balance` | `Modules\Procurement\Http\Controllers\FrameworkAgreementController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/contracts/{id}/call-offs` | `procurement.contracts.call-offs.store` | `Modules\Procurement\Http\Controllers\FrameworkAgreementController@callOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/contracts/{id}/lines` | `procurement.contracts.lines.index` | `Modules\Procurement\Http\Controllers\FrameworkAgreementController@lines` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/contracts/{id}/lines` | `procurement.contracts.lines.store` | `Modules\Procurement\Http\Controllers\FrameworkAgreementController@storeLine` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/document-flow/{type}/{id}` | `procurement.document-flow.show` | `Modules\Procurement\Http\Controllers\DocumentFlowController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/dropshipments` | `procurement.dropshipments.index` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dropshipments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/dropshipments` | `procurement.dropshipments.store` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@storeDropship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/dropshipments/{id}` | `procurement.dropshipments.show` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@showDropship` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/dropshipments/{id}/ddt` | `procurement.dropshipments.ddt` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@issueDdt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/dropshipments/{id}/deliveries` | `procurement.dropshipments.deliveries` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@recordDelivery` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/dropshipments/{id}/vat-scheme` | `procurement.dropshipments.vat-scheme.override` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@overrideVatScheme` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/dropshipments/{id}/vat-scheme/recompute` | `procurement.dropshipments.vat-scheme.recompute` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@recomputeVatScheme` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/evaluations` | `procurement.evaluations.index` | `Modules\Procurement\Http\Controllers\SupplierEvaluationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/goods-receipts` | `procurement.receipts.index` | `Modules\Procurement\Http\Controllers\PurchaseReceiptController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/goods-receipts/{id}` | `procurement.receipts.show` | `Modules\Procurement\Http\Controllers\PurchaseReceiptController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/goods-receipts/{id}/inspection` | `procurement.receipts.inspection` | `Modules\Procurement\Http\Controllers\ProcurementOperationsController@inspect` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/grir-closings` | `procurement.grir-closings.index` | `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing` |
| `POST` | `/api/v1/procurement/grir-closings` | `procurement.grir-closings.run` | `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing` |
| `GET|HEAD` | `/api/v1/procurement/grir-closings/preview` | `procurement.grir-closings.preview` | `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing` |
| `GET|HEAD` | `/api/v1/procurement/grir-closings/{id}` | `procurement.grir-closings.show` | `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing` |
| `POST` | `/api/v1/procurement/grir-closings/{id}/reverse` | `procurement.grir-closings.reverse` | `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing` |
| `POST` | `/api/v1/procurement/invoice-matching/batch-run` | `procurement.invoice-matching.batch-run` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/invoices/{id}/history` | `procurement.invoice-matching.invoices.history` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/invoice-matching/run` | `procurement.invoice-matching.run` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/runs` | `procurement.invoice-matching.runs.index` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/runs/{id}` | `procurement.invoice-matching.runs.show` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/runs/{id}/gr-ir` | `procurement.invoice-matching.runs.gr-ir` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@grIr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/invoice-matching/runs/{id}/override` | `procurement.invoice-matching.runs.override` | `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@override` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write` |
| `POST` | `/api/v1/procurement/invoice-matching/runs/{id}/partial-resolution` | `procurement.invoice-matching.runs.partial-resolution` | `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@partialResolution` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/invoice-matching/runs/{id}/rematch` | `procurement.invoice-matching.runs.rematch` | `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@rematch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/invoice-matching/runs/{id}/request-credit-note` | `procurement.invoice-matching.runs.request-credit-note` | `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@requestCreditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/summary` | `procurement.invoice-matching.summary` | `Modules\Procurement\Http\Controllers\InvoiceMatchingController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/invoice-matching/tolerance-rules` | `procurement.invoice-matching.rules.index` | `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/invoice-matching/tolerance-rules` | `procurement.invoice-matching.rules.store` | `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/invoice-matching/tolerance-rules/{id}` | `procurement.invoice-matching.rules.update` | `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/invoice-matching/tolerance-rules/{id}` | `procurement.invoice-matching.rules.destroy` | `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/landed-costs` | `procurement.landed-costs.index` | `Modules\Procurement\Http\Controllers\LandedCostController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/landed-costs` | `procurement.landed-costs.store` | `Modules\Procurement\Http\Controllers\LandedCostController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/landed-costs/{id}` | `procurement.landed-costs.show` | `Modules\Procurement\Http\Controllers\LandedCostController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/landed-costs/{id}/cancel` | `procurement.landed-costs.cancel` | `Modules\Procurement\Http\Controllers\LandedCostController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/landed-costs/{id}/post` | `procurement.landed-costs.post` | `Modules\Procurement\Http\Controllers\LandedCostController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/offers` | `procurement.offers` | `Modules\Procurement\Http\Controllers\SupplierCatalogController@offers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/price-checks` | `procurement.price-checks` | `Modules\Procurement\Http\Controllers\PurchasePriceCheckController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders` | `procurement.orders.index` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders` | `procurement.orders.store` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders/overdue` | `procurement.orders.overdue` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@overdue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/pricing-preview` | `procurement.orders.pricing-preview` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@pricingPreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/reminders/run` | `procurement.orders.reminders.run` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@runReminders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/approve` | `procurement.orders.approve` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/cancel` | `procurement.orders.cancel` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/close` | `procurement.orders.close` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/confirmations` | `procurement.orders.confirmations.store` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@storeConfirmation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders/{id}/confirmations` | `procurement.orders.confirmations.index` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@confirmations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/confirmations/{confirmationId}/approve` | `procurement.orders.confirmations.approve` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@approveConfirmation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_confirmation_review,write` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/confirmations/{confirmationId}/reject` | `procurement.orders.confirmations.reject` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@rejectConfirmation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_confirmation_review,write` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/dispatch` | `procurement.orders.dispatch` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dispatchOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders/{id}/dispatches` | `procurement.orders.dispatches` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dispatches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/goods-receipt` | `procurement.orders.goods-receipt` | `Modules\Procurement\Http\Controllers\PurchaseReceiptController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/reject` | `procurement.orders.reject` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/reminders` | `procurement.orders.reminders.store` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@remind` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders/{id}/reminders` | `procurement.orders.reminders.index` | `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@reminders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/reopen` | `procurement.orders.reopen` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/returns` | `procurement.orders.returns.store` | `Modules\Procurement\Http\Controllers\PurchaseReturnController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/send` | `procurement.orders.send` | `Modules\Procurement\Http\Controllers\ProcurementOperationsController@sendOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-orders/{id}/submit-approval` | `procurement.orders.submit-approval` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@submitApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-orders/{purchase_order}` | `procurement.orders.show` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT|PATCH` | `/api/v1/procurement/purchase-orders/{purchase_order}` | `procurement.orders.update` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/purchase-orders/{purchase_order}` | `procurement.orders.destroy` | `Modules\Procurement\Http\Controllers\PurchaseOrderController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/purchase-suggestions` | `procurement.suggestions.index` | `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-suggestions/convert` | `procurement.suggestions.convert` | `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-suggestions/generate` | `procurement.suggestions.generate` | `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/purchase-suggestions/{id}/dismiss` | `procurement.suggestions.dismiss` | `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@dismiss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/requisitions` | `procurement.requisitions.index` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/requisitions` | `procurement.requisitions.store` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/requisitions/{id}/approve` | `procurement.requisitions.approve` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/requisitions/{id}/cancel` | `procurement.requisitions.cancel` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/requisitions/{id}/reject` | `procurement.requisitions.reject` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/requisitions/{id}/submit-approval` | `procurement.requisitions.submit-approval` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@submitApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/requisitions/{requisition}` | `procurement.requisitions.show` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT|PATCH` | `/api/v1/procurement/requisitions/{requisition}` | `procurement.requisitions.update` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/requisitions/{requisition}` | `procurement.requisitions.destroy` | `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/returns` | `procurement.returns.index` | `Modules\Procurement\Http\Controllers\PurchaseReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/returns/{id}` | `procurement.returns.show` | `Modules\Procurement\Http\Controllers\PurchaseReturnController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/returns/{id}/credit-note` | `procurement.returns.credit-note` | `Modules\Procurement\Http\Controllers\ProcurementOperationsController@creditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/settings` | `procurement.settings.show` | `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@showSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/settings` | `procurement.settings.update` | `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/srm/dashboard` | `procurement.srm.dashboard` | `Modules\Procurement\Http\Controllers\SrmController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/srm/scorecards` | `procurement.srm.scorecards` | `Modules\Procurement\Http\Controllers\SrmController@scorecards` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-documents/expiring` | `procurement.supplier-documents.expiring` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@expiring` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/supplier-documents/{id}` | `procurement.supplier-documents.destroy` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@destroyDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/supplier-invoices/{id}/approval` | `procurement.invoice-approval.show` | `Modules\Procurement\Http\Controllers\InvoiceApprovalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-invoices/{id}/submit-approval` | `procurement.invoice-approval.submit` | `Modules\Procurement\Http\Controllers\InvoiceApprovalController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/supplier-qualifications/expire` | `procurement.supplier-qualifications.expire` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers` | `procurement.suppliers.index` | `Modules\Procurement\Http\Controllers\SupplierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/suppliers` | `procurement.suppliers.store` | `Modules\Procurement\Http\Controllers\SupplierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers/{id}/documents` | `procurement.suppliers.documents.index` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@documents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/suppliers/{id}/documents` | `procurement.suppliers.documents.store` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@storeDocument` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/suppliers/{id}/evaluations` | `procurement.suppliers.evaluations.store` | `Modules\Procurement\Http\Controllers\SupplierEvaluationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/suppliers/{id}/evaluations/compute` | `procurement.suppliers.evaluations.compute` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@computeEvaluation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers/{id}/performance` | `procurement.suppliers.performance` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@performance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT` | `/api/v1/procurement/suppliers/{id}/qualification` | `procurement.suppliers.qualification` | `Modules\Procurement\Http\Controllers\SupplierQualificationController@updateQualification` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers/{id}/scorecard` | `procurement.suppliers.scorecard` | `Modules\Procurement\Http\Controllers\SupplierEvaluationController@scorecard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers/{id}/srm-scorecard` | `procurement.suppliers.srm-scorecard` | `Modules\Procurement\Http\Controllers\SrmController@supplierScorecard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/suppliers/{supplier}` | `procurement.suppliers.show` | `Modules\Procurement\Http\Controllers\SupplierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `PUT|PATCH` | `/api/v1/procurement/suppliers/{supplier}` | `procurement.suppliers.update` | `Modules\Procurement\Http\Controllers\SupplierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `DELETE` | `/api/v1/procurement/suppliers/{supplier}` | `procurement.suppliers.destroy` | `Modules\Procurement\Http\Controllers\SupplierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `GET|HEAD` | `/api/v1/procurement/three-way-match` | `procurement.three-way-match.index` | `Modules\Procurement\Http\Controllers\ThreeWayMatchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/three-way-match/execute` | `procurement.three-way-match.execute` | `Modules\Procurement\Http\Controllers\ThreeWayMatchController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |
| `POST` | `/api/v1/procurement/three-way-match/{id}/approve-variance` | `procurement.three-way-match.approve-variance` | `Modules\Procurement\Http\Controllers\ProcurementOperationsController@approveVariance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/invoice-approvals/matrices`

- **Route Name**: `invoice-approvals.matrices.index`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceApprovalController@matrices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceApprovalMatrixResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `is_active`: `(bool) $this->is_active`
  - `cost_center_id`: `$this->rules->whereNotNull('cost_center_id')->first()?->cost_center_id`
  - `tiers`: `$this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['tier_level' => $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['rules', 'tiers']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoice-approvals/matrices`

- **Route Name**: `invoice-approvals.matrices.store`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceApprovalController@storeMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreInvoiceApprovalMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:255']`
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('cost_centers', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `tiers`: `['required', 'array', 'min:1']`
    - `tiers.*.tier_level`: `['required', 'integer', 'min:1', 'max:20']`
    - `tiers.*.approver_type`: `['required', 'string', 'in:role,user']`
    - `tiers.*.approver_value`: `['required', 'string', 'max:255']`
    - `tiers.*.threshold_min`: `['nullable', 'decimal:0,4', 'min:0']`
    - `tiers.*.threshold_max`: `['nullable', 'decimal:0,4', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceApprovalMatrixResource`
  - `id`: `(string) $this->id`
  - `name`: `$this->name`
  - `is_active`: `(bool) $this->is_active`
  - `cost_center_id`: `$this->rules->whereNotNull('cost_center_id')->first()?->cost_center_id`
  - `tiers`: `$this->tiers->map(static fn(ApprovalMatrixTier $tier): array => ['tier_level' => $tier->tier_level, 'approver_type' => $tier->approver_type, 'approver_value' => $tier->approver_value, 'threshold_min' => $tier->threshold_min, 'threshold_max' => $tier->threshold_max])->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->createMatrix()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/invoice-approvals/matrices/{id}`

- **Route Name**: `invoice-approvals.matrices.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceApprovalController@destroyMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Matrix deactivated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/analytics/open-orders`

- **Route Name**: `procurement.analytics.open-orders`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@openOrders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->analytics->openOrders($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->openOrders()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/analytics/price-variance`

- **Route Name**: `procurement.analytics.price-variance`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@priceVariance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->priceVariance($this->tenantId(), $request->from(), $request->to())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->priceVariance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/analytics/spend`

- **Route Name**: `procurement.analytics.spend`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementAnalyticsController@spend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->analytics->spend($this->tenantId(), $request->from(), $request->to(), (string) ($request->validated('dimension') ?? 'supplier'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->analytics->spend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/approval-matrices`

- **Route Name**: `procurement.approval-matrices.index`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@matrices`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $matrices->map(fn(ApprovalMatrix $matrix): array => $this->presentMatrix($matrix))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/approval-matrices`

- **Route Name**: `procurement.approval-matrices.store`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@storeMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreProcurementApprovalMatrixRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target`: `['required', 'string', 'in:' . implode(',', array_keys(ProcurementApprovalService::Targets))]`
    - `name`: `['required', 'string', 'max:255']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `tiers`: `['required', 'array', 'min:1']`
    - `tiers.*.tier_level`: `['required', 'integer', 'min:1', 'max:20']`
    - `tiers.*.approver_type`: `['required', 'string', 'in:role,user']`
    - `tiers.*.approver_value`: `['required', 'string', 'max:255']`
    - `tiers.*.threshold_min`: `['nullable', 'decimal:0,4', 'min:0']`
    - `tiers.*.threshold_max`: `['nullable', 'decimal:0,4', 'min:0']`
    - `tiers.*.currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->presentMatrix($this->approvals->createMatrix($this->tenantId(), $data))], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->createMatrix()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/approval-matrices/{id}`

- **Route Name**: `procurement.approval-matrices.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@destroyMatrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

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

### `GET|HEAD /api/v1/procurement/catalogs`

- **Route Name**: `procurement.catalogs.index`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `internal_sku`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierCatalogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_part_number`: `$this->supplier_part_number`
  - `internal_sku`: `$this->internal_sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `lead_time_days`: `$this->lead_time_days`
  - `minimum_order_quantity`: `(string) $this->minimum_order_quantity`
  - `is_active`: `(bool) $this->is_active`
  - `prices`: `$this->whenLoaded('priceLists', fn() => $this->priceLists->map(static fn(SupplierPriceList $price): array => self::price($price))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'priceLists'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('supplier_id'))`
  - Branch: `if ($request->filled('internal_sku'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/catalogs`

- **Route Name**: `procurement.catalogs.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierCatalogRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$this->route('id') === null ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('suppliers')]`
    - `supplier_part_number`: `[$required, 'string', 'max:100', Rule::unique('supplier_catalogs', 'supplier_part_number')->where('supplier_id', $supplierId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `internal_sku`: `['nullable', 'string', 'max:100']`
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `minimum_order_quantity`: `['sometimes', 'decimal:0,4', 'gt:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierCatalogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_part_number`: `$this->supplier_part_number`
  - `internal_sku`: `$this->internal_sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `lead_time_days`: `$this->lead_time_days`
  - `minimum_order_quantity`: `(string) $this->minimum_order_quantity`
  - `is_active`: `(bool) $this->is_active`
  - `prices`: `$this->whenLoaded('priceLists', fn() => $this->priceLists->map(static fn(SupplierPriceList $price): array => self::price($price))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'priceLists'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/catalogs/{id}`

- **Route Name**: `procurement.catalogs.show`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierCatalogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_part_number`: `$this->supplier_part_number`
  - `internal_sku`: `$this->internal_sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `lead_time_days`: `$this->lead_time_days`
  - `minimum_order_quantity`: `(string) $this->minimum_order_quantity`
  - `is_active`: `(bool) $this->is_active`
  - `prices`: `$this->whenLoaded('priceLists', fn() => $this->priceLists->map(static fn(SupplierPriceList $price): array => self::price($price))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'priceLists'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/catalogs/{id}`

- **Route Name**: `procurement.catalogs.update`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierCatalogRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `[$this->route('id') === null ? 'required' : 'prohibited', 'uuid', $this->tenantOwns('suppliers')]`
    - `supplier_part_number`: `[$required, 'string', 'max:100', Rule::unique('supplier_catalogs', 'supplier_part_number')->where('supplier_id', $supplierId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `internal_sku`: `['nullable', 'string', 'max:100']`
    - `name`: `[$required, 'string', 'max:255']`
    - `description`: `['nullable', 'string', 'max:2000']`
    - `uom`: `['sometimes', 'string', 'max:20']`
    - `lead_time_days`: `['sometimes', 'integer', 'min:0', 'max:3650']`
    - `minimum_order_quantity`: `['sometimes', 'decimal:0,4', 'gt:0']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierCatalogResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `supplier_part_number`: `$this->supplier_part_number`
  - `internal_sku`: `$this->internal_sku`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `lead_time_days`: `$this->lead_time_days`
  - `minimum_order_quantity`: `(string) $this->minimum_order_quantity`
  - `is_active`: `(bool) $this->is_active`
  - `prices`: `$this->whenLoaded('priceLists', fn() => $this->priceLists->map(static fn(SupplierPriceList $price): array => self::price($price))->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'priceLists'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/catalogs/{id}/price`

- **Route Name**: `procurement.catalogs.price`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@price`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `quantity`: `['nullable', 'decimal:0,4', 'gt:0']`
  - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $price !== null ? SupplierCatalogResource::price($price) : null])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->prices->priceFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/catalogs/{id}/prices`

- **Route Name**: `procurement.catalogs.prices.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@storePrice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierPriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `currency`: `['nullable', 'string', 'size:3']`
    - `min_quantity`: `['nullable', 'decimal:0,4', 'gt:0']`
    - `unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `valid_from`: `['required', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => SupplierCatalogResource::price($price)], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->prices->addPrice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/contracts`

- **Route Name**: `procurement.contracts.index`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `total_committed_amount`: `(float) $this->total_committed_amount`
  - `consumed_amount`: `(float) $this->consumed_amount`
  - `minimum_spend_amount`: `$this->minimum_spend_amount === null ? null : (float) $this->minimum_spend_amount`
  - `alert_threshold_percent`: `(float) ($this->alert_threshold_percent ?? 80)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `starts_at`: `$this->starts_at->toDateString()`
  - `ends_at`: `$this->ends_at->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_id`: `$this->supplier_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', SupplierContract::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('supplier_id'))`
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/contracts`

- **Route Name**: `procurement.contracts.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status` (default: `'draft'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid']`
    - `contract_number`: `['required', 'string', 'max:100']`
    - `title`: `['required', 'string', 'max:255']`
    - `contract_type`: `['required', 'string', 'in:framework,service_level,standard,blanket']`
    - `status`: `['nullable', 'string', 'in:draft,active,suspended,expired,closed,terminated']`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after_or_equal:starts_at']`
    - `total_committed_amount`: `['nullable', 'numeric', 'gte:0']`
    - `consumed_amount`: `['nullable', 'numeric', 'gte:0']`
    - `minimum_spend_amount`: `['nullable', 'numeric', 'gte:0']`
    - `alert_threshold_percent`: `['nullable', 'numeric', 'between:1,100']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `total_committed_amount`: `(float) $this->total_committed_amount`
  - `consumed_amount`: `(float) $this->consumed_amount`
  - `minimum_spend_amount`: `$this->minimum_spend_amount === null ? null : (float) $this->minimum_spend_amount`
  - `alert_threshold_percent`: `(float) ($this->alert_threshold_percent ?? 80)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `starts_at`: `$this->starts_at->toDateString()`
  - `ends_at`: `$this->ends_at->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_id`: `$this->supplier_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', SupplierContract::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/contracts/{contract}`

- **Route Name**: `procurement.contracts.show`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `contract`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `total_committed_amount`: `(float) $this->total_committed_amount`
  - `consumed_amount`: `(float) $this->consumed_amount`
  - `minimum_spend_amount`: `$this->minimum_spend_amount === null ? null : (float) $this->minimum_spend_amount`
  - `alert_threshold_percent`: `(float) ($this->alert_threshold_percent ?? 80)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `starts_at`: `$this->starts_at->toDateString()`
  - `ends_at`: `$this->ends_at->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_id`: `$this->supplier_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contract`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/procurement/contracts/{contract}`

- **Route Name**: `procurement.contracts.update`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `contract`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdateSupplierContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contract_number`: `['sometimes', 'string', 'max:100']`
    - `title`: `['sometimes', 'string', 'max:255']`
    - `contract_type`: `['sometimes', 'string', 'in:framework,service_level,standard,blanket']`
    - `status`: `['sometimes', 'string', 'in:draft,active,suspended,expired,closed,terminated']`
    - `starts_at`: `['sometimes', 'date']`
    - `ends_at`: `['sometimes', 'date', 'after_or_equal:starts_at']`
    - `total_committed_amount`: `['nullable', 'numeric', 'gte:0']`
    - `consumed_amount`: `['nullable', 'numeric', 'gte:0']`
    - `minimum_spend_amount`: `['nullable', 'numeric', 'gte:0']`
    - `alert_threshold_percent`: `['nullable', 'numeric', 'between:1,100']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `total_committed_amount`: `(float) $this->total_committed_amount`
  - `consumed_amount`: `(float) $this->consumed_amount`
  - `minimum_spend_amount`: `$this->minimum_spend_amount === null ? null : (float) $this->minimum_spend_amount`
  - `alert_threshold_percent`: `(float) ($this->alert_threshold_percent ?? 80)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `starts_at`: `$this->starts_at->toDateString()`
  - `ends_at`: `$this->ends_at->toDateString()`
  - `status`: `$this->status`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_id`: `$this->supplier_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/contracts/{contract}`

- **Route Name**: `procurement.contracts.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `contract`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Supplier contract deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $contract`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/contracts/{id}/balance`

- **Route Name**: `procurement.contracts.balance`
- **Action**: `Modules\Procurement\Http\Controllers\FrameworkAgreementController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->balances->balance($contract)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->balances->balance()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/contracts/{id}/call-offs`

- **Route Name**: `procurement.contracts.call-offs.store`
- **Action**: `Modules\Procurement\Http\Controllers\FrameworkAgreementController@callOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreCallOffRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `order_date`: `['nullable', 'date_format:Y-m-d']`
    - `expected_delivery_date`: `['required', 'date_format:Y-m-d']`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.supplier_contract_line_id`: `['required', 'uuid']`
    - `lines.*.quantity_ordered`: `['required', 'decimal:0,4', 'gt:0']`
    - `lines.*.expected_delivery_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->agreements->callOff()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/contracts/{id}/lines`

- **Route Name**: `procurement.contracts.lines.index`
- **Action**: `Modules\Procurement\Http\Controllers\FrameworkAgreementController@lines`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractLineResource`
  - `id`: `(string) $this->id`
  - `supplier_contract_id`: `(string) $this->supplier_contract_id`
  - `supplier_catalog_id`: `$this->supplier_catalog_id`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `unit_price`: `(string) $this->unit_price`
  - `tax_rate`: `(string) $this->tax_rate`
  - `committed_quantity`: `$this->committed_quantity !== null ? (string) $this->committed_quantity : null`
  - `released_quantity`: `(string) $this->released_quantity`
  - `remaining_quantity`: `$this->committed_quantity !== null ? Decimal::sub((string) $this->committed_quantity, (string) $this->released_quantity, 4) : null`
  - `price_valid_from`: `$this->price_valid_from->toDateString()`
  - `price_valid_to`: `$this->price_valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/contracts/{id}/lines`

- **Route Name**: `procurement.contracts.lines.store`
- **Action**: `Modules\Procurement\Http\Controllers\FrameworkAgreementController@storeLine`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreContractLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_catalog_id`: `['nullable', 'uuid', $this->tenantOwns('supplier_catalogs')]`
    - `description`: `['required', 'string', 'max:255']`
    - `uom`: `['nullable', 'string', 'max:20']`
    - `unit_price`: `['required', 'decimal:0,4', 'min:0']`
    - `tax_rate`: `['nullable', 'decimal:0,2', 'min:0', 'max:100']`
    - `committed_quantity`: `['nullable', 'decimal:0,4', 'gt:0']`
    - `price_valid_from`: `['required', 'date_format:Y-m-d']`
    - `price_valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:price_valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierContractLineResource`
  - `id`: `(string) $this->id`
  - `supplier_contract_id`: `(string) $this->supplier_contract_id`
  - `supplier_catalog_id`: `$this->supplier_catalog_id`
  - `description`: `$this->description`
  - `uom`: `$this->uom`
  - `unit_price`: `(string) $this->unit_price`
  - `tax_rate`: `(string) $this->tax_rate`
  - `committed_quantity`: `$this->committed_quantity !== null ? (string) $this->committed_quantity : null`
  - `released_quantity`: `(string) $this->released_quantity`
  - `remaining_quantity`: `$this->committed_quantity !== null ? Decimal::sub((string) $this->committed_quantity, (string) $this->released_quantity, 4) : null`
  - `price_valid_from`: `$this->price_valid_from->toDateString()`
  - `price_valid_to`: `$this->price_valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->agreements->addLine()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/document-flow/{type}/{id}`

- **Route Name**: `procurement.document-flow.show`
- **Action**: `Modules\Procurement\Http\Controllers\DocumentFlowController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `type`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->flow->flow($this->tenantId(), $type, $id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flow->flow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/dropshipments`

- **Route Name**: `procurement.dropshipments.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dropshipments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `sales_order_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('sales_order_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/dropshipments`

- **Route Name**: `procurement.dropshipments.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@storeDropship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\CreateDropshipmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sales_order_id`: `['required', 'uuid']`
    - `supplier_id`: `['required', 'uuid']`
    - `expected_delivery_date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delivery_address`: `['required', 'array']`
    - `delivery_address.name`: `['nullable', 'string', 'max:190']`
    - `delivery_address.street`: `['required', 'string', 'max:190']`
    - `delivery_address.house_number`: `['nullable', 'string', 'max:20']`
    - `delivery_address.postal_code`: `['required', 'string', 'max:20']`
    - `delivery_address.city`: `['required', 'string', 'max:120']`
    - `delivery_address.region`: `['nullable', 'string', 'max:60']`
    - `delivery_address.country_code`: `['required', 'string', 'size:2']`
    - `delivery_address.phone`: `['nullable', 'string', 'max:40']`
    - `delivery_address.email`: `['nullable', 'email', 'max:190']`
    - `delivery_address.delivery_notes`: `['nullable', 'string', 'max:1000']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.sales_order_item_id`: `['required', 'uuid']`
    - `lines.*.supplier_catalog_id`: `['nullable', 'uuid']`
    - `lines.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.uom`: `['nullable', 'string', 'max:20']`
    - `lines.*.base_uom`: `['nullable', 'string', 'max:20']`
    - `lines.*.uom_conversion_factor`: `['nullable', 'numeric', 'gt:0']`
    - `lines.*.discount_cascade`: `['nullable', 'array']`
    - `lines.*.discount_cascade.*`: `['numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/dropshipments/{id}`

- **Route Name**: `procurement.dropshipments.show`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@showDropship`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseOrder::class`
- **Eager Loading (`with`/`load`)**: `'movements'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/dropshipments/{id}/ddt`

- **Route Name**: `procurement.dropshipments.ddt`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@issueDdt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\IssueDropshipmentDdtRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `carrier`: `['nullable', 'string', 'max:120']`
    - `tracking_number`: `['nullable', 'string', 'max:120']`
    - `packages`: `['nullable', 'integer', 'min:1']`
    - `gross_weight`: `['nullable', 'numeric', 'min:0']`
    - `transport_by`: `['nullable', 'string', 'max:40']`
    - `shipment_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'dispatch', PurchaseOrder::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/dropshipments/{id}/deliveries`

- **Route Name**: `procurement.dropshipments.deliveries`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@recordDelivery`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RecordDropshipmentDeliveryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivered_at`: `['nullable', 'date']`
    - `delivery_proof_reference`: `['nullable', 'string', 'max:190']`
    - `supplier_shipment_reference`: `['nullable', 'string', 'max:120']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.quantity_delivered`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'dispatch', PurchaseOrder::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/dropshipments/{id}/vat-scheme`

- **Route Name**: `procurement.dropshipments.vat-scheme.override`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@overrideVatScheme`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\OverrideDropshipmentVatSchemeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `vat_scheme`: `['required', 'string', Rule::in(DropshipVatScheme::values())]`
    - `reason`: `['required', 'string', 'min:5', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'overrideVatScheme', PurchaseOrder::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/dropshipments/{id}/vat-scheme/recompute`

- **Route Name**: `procurement.dropshipments.vat-scheme.recompute`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@recomputeVatScheme`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDropshipResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `status`: `$this->status`
  - `recipient_name`: `$this->recipient_name`
  - `recipient_street`: `$this->recipient_street`
  - `recipient_house_number`: `$this->recipient_house_number`
  - `recipient_postal_code`: `$this->recipient_postal_code`
  - `recipient_city`: `$this->recipient_city`
  - `recipient_region`: `$this->recipient_region`
  - `recipient_country_code`: `$this->recipient_country_code`
  - `recipient_phone`: `$this->recipient_phone`
  - `recipient_email`: `$this->recipient_email`
  - `delivery_notes`: `$this->delivery_notes`
  - `ddt_number`: `$this->ddt_number`
  - `ddt_payload`: `$this->ddt_payload`
  - `supplier_shipment_reference`: `$this->supplier_shipment_reference`
  - `delivery_proof_reference`: `$this->delivery_proof_reference`
  - `billing_authorized`: `$this->billing_authorized`
  - `billing_authorization_reference`: `$this->billing_authorization_reference`
  - `vat_scheme`: `$this->vat_scheme`
  - `vat_scheme_source`: `$this->vat_scheme_source`
  - `vat_buyer_country`: `$this->vat_buyer_country`
  - `vat_supplier_country`: `$this->vat_supplier_country`
  - `vat_customer_country`: `$this->vat_customer_country`
  - `vat_reverse_charge_purchase`: `(bool) $this->vat_reverse_charge_purchase`
  - `vat_reverse_charge_sale`: `(bool) $this->vat_reverse_charge_sale`
  - `vat_import`: `(bool) $this->vat_import`
  - `vat_zero_rated_sale`: `(bool) $this->vat_zero_rated_sale`
  - `vat_requires_foreign_registration`: `(bool) $this->vat_requires_foreign_registration`
  - `vat_annotation_keys`: `$this->vat_annotation_keys ?? []`
  - `vat_legal_reference`: `$this->vat_legal_reference`
  - `intrastat_required`: `(bool) $this->intrastat_required`
  - `intrastat_flow`: `$this->intrastat_flow`
  - `vat_override_reason`: `$this->vat_override_reason`
  - `vat_overridden_at`: `$this->vat_overridden_at?->toIso8601String()`
  - `ddt_issued_at`: `$this->ddt_issued_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `billing_authorized_at`: `$this->billing_authorized_at?->toIso8601String()`
  - `virtual_stock_movements`: `$this->whenLoaded('movements', fn() => $this->movements->map(static fn($movement): array => ['purchase_order_line_id' => (string) $movement->purchase_order_line_id, 'direction' => $movement->direction, 'quantity_base' => (string) $movement->quantity_base, 'base_uom' => $movement->base_uom, 'unit_cost_base' => (string) $movement->unit_cost_base, 'valued_amount' => (string) $movement->valued_amount, 'moved_at' => $movement->moved_at->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'overrideVatScheme', PurchaseOrder::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/evaluations`

- **Route Name**: `procurement.evaluations.index`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierEvaluationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `supplier_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json($evaluations)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('supplier_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/goods-receipts`

- **Route Name**: `procurement.receipts.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReceiptController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `purchase_order_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReceiptResource`
  - `id`: `$this->id`
  - `receipt_number`: `$this->receipt_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
  - `received_date`: `$this->received_date?->toDateString()`
  - `received_by_user_id`: `$this->received_by_user_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `inspection_required`: `(bool) $this->inspection_required`
  - `inspection_status`: `$this->inspection_status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseReceipt::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('purchase_order_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/goods-receipts/{id}`

- **Route Name**: `procurement.receipts.show`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReceiptController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReceiptResource`
  - `id`: `$this->id`
  - `receipt_number`: `$this->receipt_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
  - `received_date`: `$this->received_date?->toDateString()`
  - `received_by_user_id`: `$this->received_by_user_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `inspection_required`: `(bool) $this->inspection_required`
  - `inspection_status`: `$this->inspection_status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $receipt`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/goods-receipts/{id}/inspection`

- **Route Name**: `procurement.receipts.inspection`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementOperationsController@inspect`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\InspectGoodsReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `results`: `['required', 'array', 'min:1']`
    - `results.*.purchase_receipt_line_id`: `['required', 'uuid', 'distinct']`
    - `results.*.quantity_released`: `['required', 'decimal:0,4', 'min:0']`
    - `results.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReceiptResource`
  - `id`: `$this->id`
  - `receipt_number`: `$this->receipt_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
  - `received_date`: `$this->received_date?->toDateString()`
  - `received_by_user_id`: `$this->received_by_user_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `inspection_required`: `(bool) $this->inspection_required`
  - `inspection_status`: `$this->inspection_status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/grir-closings`

- **Route Name**: `procurement.grir-closings.index`
- **Action**: `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\GrIrClosingRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `reversal_status`: `$this->reversal_status`
  - `reversal_date`: `$this->reversal_date->toDateString()`
  - `accounting_standard`: `$this->accounting_standard`
  - `clearing_account_code`: `$this->clearing_account_code`
  - `accrued_account_code`: `$this->accrued_account_code`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `line_count`: `(int) $this->line_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(GrIrClosingLine $line): array => ['id' => (string) $line->id, 'purchase_order_id' => (string) $line->purchase_order_id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'supplier_id' => $line->supplier_id, 'currency' => $line->currency, 'exchange_rate' => (string) $line->exchange_rate, 'ordered_quantity' => (string) $line->ordered_quantity, 'received_quantity' => (string) $line->received_quantity, 'returned_quantity' => (string) $line->returned_quantity, 'invoiced_quantity' => (string) $line->invoiced_quantity, 'open_quantity' => (string) $line->open_quantity, 'over_invoiced_quantity' => (string) $line->over_invoiced_quantity, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'amount_base' => (string) $line->amount_base])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/grir-closings`

- **Route Name**: `procurement.grir-closings.run`
- **Action**: `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\GrIrClosingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'date_format:Y-m']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\GrIrClosingRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `reversal_status`: `$this->reversal_status`
  - `reversal_date`: `$this->reversal_date->toDateString()`
  - `accounting_standard`: `$this->accounting_standard`
  - `clearing_account_code`: `$this->clearing_account_code`
  - `accrued_account_code`: `$this->accrued_account_code`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `line_count`: `(int) $this->line_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(GrIrClosingLine $line): array => ['id' => (string) $line->id, 'purchase_order_id' => (string) $line->purchase_order_id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'supplier_id' => $line->supplier_id, 'currency' => $line->currency, 'exchange_rate' => (string) $line->exchange_rate, 'ordered_quantity' => (string) $line->ordered_quantity, 'received_quantity' => (string) $line->received_quantity, 'returned_quantity' => (string) $line->returned_quantity, 'invoiced_quantity' => (string) $line->invoiced_quantity, 'open_quantity' => (string) $line->open_quantity, 'over_invoiced_quantity' => (string) $line->over_invoiced_quantity, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'amount_base' => (string) $line->amount_base])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/grir-closings/preview`

- **Route Name**: `procurement.grir-closings.preview`
- **Action**: `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\GrIrClosingPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `period`: `['required', 'date_format:Y-m']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\GrIrClosingRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `reversal_status`: `$this->reversal_status`
  - `reversal_date`: `$this->reversal_date->toDateString()`
  - `accounting_standard`: `$this->accounting_standard`
  - `clearing_account_code`: `$this->clearing_account_code`
  - `accrued_account_code`: `$this->accrued_account_code`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `line_count`: `(int) $this->line_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(GrIrClosingLine $line): array => ['id' => (string) $line->id, 'purchase_order_id' => (string) $line->purchase_order_id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'supplier_id' => $line->supplier_id, 'currency' => $line->currency, 'exchange_rate' => (string) $line->exchange_rate, 'ordered_quantity' => (string) $line->ordered_quantity, 'received_quantity' => (string) $line->received_quantity, 'returned_quantity' => (string) $line->returned_quantity, 'invoiced_quantity' => (string) $line->invoiced_quantity, 'open_quantity' => (string) $line->open_quantity, 'over_invoiced_quantity' => (string) $line->over_invoiced_quantity, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'amount_base' => (string) $line->amount_base])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/grir-closings/{id}`

- **Route Name**: `procurement.grir-closings.show`
- **Action**: `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\GrIrClosingRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `reversal_status`: `$this->reversal_status`
  - `reversal_date`: `$this->reversal_date->toDateString()`
  - `accounting_standard`: `$this->accounting_standard`
  - `clearing_account_code`: `$this->clearing_account_code`
  - `accrued_account_code`: `$this->accrued_account_code`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `line_count`: `(int) $this->line_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(GrIrClosingLine $line): array => ['id' => (string) $line->id, 'purchase_order_id' => (string) $line->purchase_order_id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'supplier_id' => $line->supplier_id, 'currency' => $line->currency, 'exchange_rate' => (string) $line->exchange_rate, 'ordered_quantity' => (string) $line->ordered_quantity, 'received_quantity' => (string) $line->received_quantity, 'returned_quantity' => (string) $line->returned_quantity, 'invoiced_quantity' => (string) $line->invoiced_quantity, 'open_quantity' => (string) $line->open_quantity, 'over_invoiced_quantity' => (string) $line->over_invoiced_quantity, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'amount_base' => (string) $line->amount_base])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/grir-closings/{id}/reverse`

- **Route Name**: `procurement.grir-closings.reverse`
- **Action**: `Modules\Procurement\Http\Controllers\GrIrPeriodClosingController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_period_closing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ReverseGrIrClosingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`
    - `reversal_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\GrIrClosingRunResource`
  - `id`: `$this->id`
  - `period_key`: `$this->period_key`
  - `period_end`: `$this->period_end->toDateString()`
  - `status`: `$this->status`
  - `reversal_status`: `$this->reversal_status`
  - `reversal_date`: `$this->reversal_date->toDateString()`
  - `accounting_standard`: `$this->accounting_standard`
  - `clearing_account_code`: `$this->clearing_account_code`
  - `accrued_account_code`: `$this->accrued_account_code`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `line_count`: `(int) $this->line_count`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reversal_journal_entry_id`: `$this->reversal_journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reversed_at`: `$this->reversed_at?->toIso8601String()`
  - `reversal_reason`: `$this->reversal_reason`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(GrIrClosingLine $line): array => ['id' => (string) $line->id, 'purchase_order_id' => (string) $line->purchase_order_id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'supplier_id' => $line->supplier_id, 'currency' => $line->currency, 'exchange_rate' => (string) $line->exchange_rate, 'ordered_quantity' => (string) $line->ordered_quantity, 'received_quantity' => (string) $line->received_quantity, 'returned_quantity' => (string) $line->returned_quantity, 'invoiced_quantity' => (string) $line->invoiced_quantity, 'open_quantity' => (string) $line->open_quantity, 'over_invoiced_quantity' => (string) $line->over_invoiced_quantity, 'unit_price' => (string) $line->unit_price, 'amount' => (string) $line->amount, 'amount_base' => (string) $line->amount_base])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->closing->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/batch-run`

- **Route Name**: `procurement.invoice-matching.batch-run`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RunInvoiceMatchBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['nullable', 'uuid']`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:500']`
    - `include_unreferenced`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($summary, __('invoice_matching.messages.batch_completed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matching->runBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/invoices/{id}/history`

- **Route Name**: `procurement.invoice-matching.invoices.history`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchRunResource`
  - `id`: `$this->id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date?->toDateString())`
  - `invoice_due_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->due_date?->toDateString())`
  - `invoice_total_amount`: `$this->whenLoaded('invoice', fn(): ?float => $this->invoice !== null ? (float) $this->invoice->total_amount : null)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->relationLoaded('supplier') ? $this->invoice->supplier_name : null)`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `match_type`: `$this->match_type->value`
  - `status`: `$this->status->value`
  - `is_blocking`: `$this->status->isBlocking()`
  - `trigger`: `$this->trigger`
  - `reference_source`: `$this->reference_source`
  - `reference_value`: `$this->reference_value`
  - `currency`: `$this->currency`
  - `ordered_total`: `(float) $this->ordered_total`
  - `received_total`: `(float) $this->received_total`
  - `invoiced_total`: `(float) $this->invoiced_total`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percent`: `(float) $this->variance_percent`
  - `gr_ir_amount`: `(float) $this->gr_ir_amount`
  - `price_variance_amount`: `(float) $this->price_variance_amount`
  - `line_count`: `$this->line_count`
  - `discrepancy_count`: `$this->discrepancy_count`
  - `is_current`: `$this->is_current`
  - `reasons`: `$this->reasons ?? []`
  - `tolerance_snapshot`: `$this->tolerance_snapshot ?? []`
  - `evaluated_at`: `$this->evaluated_at->toIso8601String()`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `lines`: `InvoiceMatchLineResource::collection($this->whenLoaded('lines'))`
  - `resolutions`: `InvoiceMatchResolutionResource::collection($this->whenLoaded('resolutions'))`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchLineResource`**:
    - `id`: `$this->id`
    - `line_number`: `$this->line_number`
    - `description`: `$this->description`
    - `purchase_order_line_id`: `$this->purchase_order_line_id`
    - `passive_invoice_line_id`: `$this->passive_invoice_line_id`
    - `status`: `$this->status->value`
    - `is_blocking`: `$this->status->isBlocking()`
    - `receipt_required`: `$this->receipt_required`
    - `ordered_quantity`: `(float) $this->ordered_quantity`
    - `received_quantity`: `(float) $this->received_quantity`
    - `previously_invoiced_quantity`: `(float) $this->previously_invoiced_quantity`
    - `invoiced_quantity`: `(float) $this->invoiced_quantity`
    - `ordered_unit_price`: `(float) $this->ordered_unit_price`
    - `invoiced_unit_price`: `(float) $this->invoiced_unit_price`
    - `quantity_variance`: `(float) $this->quantity_variance`
    - `price_variance`: `(float) $this->price_variance`
    - `price_variance_percent`: `(float) $this->price_variance_percent`
    - `amount_variance`: `(float) $this->amount_variance`
    - `allowed_quantity_variance`: `(float) $this->allowed_quantity_variance`
    - `allowed_amount_variance`: `(float) $this->allowed_amount_variance`
    - `gr_ir_amount`: `(float) $this->gr_ir_amount`
    - `tolerance_rule_id`: `$this->tolerance_rule_id`
    - `reasons`: `$this->reasons ?? []`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchResolutionResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `action`: `$this->action->value`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `reason`: `$this->reason`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_id !== null ? User::query()->whereKey($this->actor_id)->value('name') : null`
    - `context`: `$this->context ?? []`
    - `resolved_at`: `$this->resolved_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->historyOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/run`

- **Route Name**: `procurement.invoice-matching.run`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RunInvoiceMatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `passive_invoice_id`: `['required', 'uuid', Rule::exists('passive_invoices', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `purchase_order_id`: `['nullable', 'uuid', Rule::exists('purchase_orders', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchRunResource`
  - `id`: `$this->id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date?->toDateString())`
  - `invoice_due_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->due_date?->toDateString())`
  - `invoice_total_amount`: `$this->whenLoaded('invoice', fn(): ?float => $this->invoice !== null ? (float) $this->invoice->total_amount : null)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->relationLoaded('supplier') ? $this->invoice->supplier_name : null)`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `match_type`: `$this->match_type->value`
  - `status`: `$this->status->value`
  - `is_blocking`: `$this->status->isBlocking()`
  - `trigger`: `$this->trigger`
  - `reference_source`: `$this->reference_source`
  - `reference_value`: `$this->reference_value`
  - `currency`: `$this->currency`
  - `ordered_total`: `(float) $this->ordered_total`
  - `received_total`: `(float) $this->received_total`
  - `invoiced_total`: `(float) $this->invoiced_total`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percent`: `(float) $this->variance_percent`
  - `gr_ir_amount`: `(float) $this->gr_ir_amount`
  - `price_variance_amount`: `(float) $this->price_variance_amount`
  - `line_count`: `$this->line_count`
  - `discrepancy_count`: `$this->discrepancy_count`
  - `is_current`: `$this->is_current`
  - `reasons`: `$this->reasons ?? []`
  - `tolerance_snapshot`: `$this->tolerance_snapshot ?? []`
  - `evaluated_at`: `$this->evaluated_at->toIso8601String()`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `lines`: `InvoiceMatchLineResource::collection($this->whenLoaded('lines'))`
  - `resolutions`: `InvoiceMatchResolutionResource::collection($this->whenLoaded('resolutions'))`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchLineResource`**:
    - `id`: `$this->id`
    - `line_number`: `$this->line_number`
    - `description`: `$this->description`
    - `purchase_order_line_id`: `$this->purchase_order_line_id`
    - `passive_invoice_line_id`: `$this->passive_invoice_line_id`
    - `status`: `$this->status->value`
    - `is_blocking`: `$this->status->isBlocking()`
    - `receipt_required`: `$this->receipt_required`
    - `ordered_quantity`: `(float) $this->ordered_quantity`
    - `received_quantity`: `(float) $this->received_quantity`
    - `previously_invoiced_quantity`: `(float) $this->previously_invoiced_quantity`
    - `invoiced_quantity`: `(float) $this->invoiced_quantity`
    - `ordered_unit_price`: `(float) $this->ordered_unit_price`
    - `invoiced_unit_price`: `(float) $this->invoiced_unit_price`
    - `quantity_variance`: `(float) $this->quantity_variance`
    - `price_variance`: `(float) $this->price_variance`
    - `price_variance_percent`: `(float) $this->price_variance_percent`
    - `amount_variance`: `(float) $this->amount_variance`
    - `allowed_quantity_variance`: `(float) $this->allowed_quantity_variance`
    - `allowed_amount_variance`: `(float) $this->allowed_amount_variance`
    - `gr_ir_amount`: `(float) $this->gr_ir_amount`
    - `tolerance_rule_id`: `$this->tolerance_rule_id`
    - `reasons`: `$this->reasons ?? []`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchResolutionResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `action`: `$this->action->value`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `reason`: `$this->reason`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_id !== null ? User::query()->whereKey($this->actor_id)->value('name') : null`
    - `context`: `$this->context ?? []`
    - `resolved_at`: `$this->resolved_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->matching->run()`, `$this->queries->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/runs`

- **Route Name**: `procurement.invoice-matching.runs.index`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\InvoiceMatchRunIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(InvoiceMatchStatus::class)]`
    - `match_type`: `['nullable', Rule::enum(InvoiceMatchType::class)]`
    - `supplier_id`: `['nullable', 'uuid']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `queue`: `['nullable', 'string', 'in:blocked']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchRunResource`
  - `id`: `$this->id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date?->toDateString())`
  - `invoice_due_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->due_date?->toDateString())`
  - `invoice_total_amount`: `$this->whenLoaded('invoice', fn(): ?float => $this->invoice !== null ? (float) $this->invoice->total_amount : null)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->relationLoaded('supplier') ? $this->invoice->supplier_name : null)`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `match_type`: `$this->match_type->value`
  - `status`: `$this->status->value`
  - `is_blocking`: `$this->status->isBlocking()`
  - `trigger`: `$this->trigger`
  - `reference_source`: `$this->reference_source`
  - `reference_value`: `$this->reference_value`
  - `currency`: `$this->currency`
  - `ordered_total`: `(float) $this->ordered_total`
  - `received_total`: `(float) $this->received_total`
  - `invoiced_total`: `(float) $this->invoiced_total`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percent`: `(float) $this->variance_percent`
  - `gr_ir_amount`: `(float) $this->gr_ir_amount`
  - `price_variance_amount`: `(float) $this->price_variance_amount`
  - `line_count`: `$this->line_count`
  - `discrepancy_count`: `$this->discrepancy_count`
  - `is_current`: `$this->is_current`
  - `reasons`: `$this->reasons ?? []`
  - `tolerance_snapshot`: `$this->tolerance_snapshot ?? []`
  - `evaluated_at`: `$this->evaluated_at->toIso8601String()`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `lines`: `InvoiceMatchLineResource::collection($this->whenLoaded('lines'))`
  - `resolutions`: `InvoiceMatchResolutionResource::collection($this->whenLoaded('resolutions'))`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchLineResource`**:
    - `id`: `$this->id`
    - `line_number`: `$this->line_number`
    - `description`: `$this->description`
    - `purchase_order_line_id`: `$this->purchase_order_line_id`
    - `passive_invoice_line_id`: `$this->passive_invoice_line_id`
    - `status`: `$this->status->value`
    - `is_blocking`: `$this->status->isBlocking()`
    - `receipt_required`: `$this->receipt_required`
    - `ordered_quantity`: `(float) $this->ordered_quantity`
    - `received_quantity`: `(float) $this->received_quantity`
    - `previously_invoiced_quantity`: `(float) $this->previously_invoiced_quantity`
    - `invoiced_quantity`: `(float) $this->invoiced_quantity`
    - `ordered_unit_price`: `(float) $this->ordered_unit_price`
    - `invoiced_unit_price`: `(float) $this->invoiced_unit_price`
    - `quantity_variance`: `(float) $this->quantity_variance`
    - `price_variance`: `(float) $this->price_variance`
    - `price_variance_percent`: `(float) $this->price_variance_percent`
    - `amount_variance`: `(float) $this->amount_variance`
    - `allowed_quantity_variance`: `(float) $this->allowed_quantity_variance`
    - `allowed_amount_variance`: `(float) $this->allowed_amount_variance`
    - `gr_ir_amount`: `(float) $this->gr_ir_amount`
    - `tolerance_rule_id`: `$this->tolerance_rule_id`
    - `reasons`: `$this->reasons ?? []`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchResolutionResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `action`: `$this->action->value`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `reason`: `$this->reason`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_id !== null ? User::query()->whereKey($this->actor_id)->value('name') : null`
    - `context`: `$this->context ?? []`
    - `resolved_at`: `$this->resolved_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/runs/{id}`

- **Route Name**: `procurement.invoice-matching.runs.show`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchRunResource`
  - `id`: `$this->id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->invoice_number)`
  - `invoice_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->date?->toDateString())`
  - `invoice_due_date`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->due_date?->toDateString())`
  - `invoice_total_amount`: `$this->whenLoaded('invoice', fn(): ?float => $this->invoice !== null ? (float) $this->invoice->total_amount : null)`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_name`: `$this->whenLoaded('invoice', fn(): ?string => $this->invoice?->relationLoaded('supplier') ? $this->invoice->supplier_name : null)`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `match_type`: `$this->match_type->value`
  - `status`: `$this->status->value`
  - `is_blocking`: `$this->status->isBlocking()`
  - `trigger`: `$this->trigger`
  - `reference_source`: `$this->reference_source`
  - `reference_value`: `$this->reference_value`
  - `currency`: `$this->currency`
  - `ordered_total`: `(float) $this->ordered_total`
  - `received_total`: `(float) $this->received_total`
  - `invoiced_total`: `(float) $this->invoiced_total`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percent`: `(float) $this->variance_percent`
  - `gr_ir_amount`: `(float) $this->gr_ir_amount`
  - `price_variance_amount`: `(float) $this->price_variance_amount`
  - `line_count`: `$this->line_count`
  - `discrepancy_count`: `$this->discrepancy_count`
  - `is_current`: `$this->is_current`
  - `reasons`: `$this->reasons ?? []`
  - `tolerance_snapshot`: `$this->tolerance_snapshot ?? []`
  - `evaluated_at`: `$this->evaluated_at->toIso8601String()`
  - `blocked_at`: `$this->blocked_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `lines`: `InvoiceMatchLineResource::collection($this->whenLoaded('lines'))`
  - `resolutions`: `InvoiceMatchResolutionResource::collection($this->whenLoaded('resolutions'))`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchLineResource`**:
    - `id`: `$this->id`
    - `line_number`: `$this->line_number`
    - `description`: `$this->description`
    - `purchase_order_line_id`: `$this->purchase_order_line_id`
    - `passive_invoice_line_id`: `$this->passive_invoice_line_id`
    - `status`: `$this->status->value`
    - `is_blocking`: `$this->status->isBlocking()`
    - `receipt_required`: `$this->receipt_required`
    - `ordered_quantity`: `(float) $this->ordered_quantity`
    - `received_quantity`: `(float) $this->received_quantity`
    - `previously_invoiced_quantity`: `(float) $this->previously_invoiced_quantity`
    - `invoiced_quantity`: `(float) $this->invoiced_quantity`
    - `ordered_unit_price`: `(float) $this->ordered_unit_price`
    - `invoiced_unit_price`: `(float) $this->invoiced_unit_price`
    - `quantity_variance`: `(float) $this->quantity_variance`
    - `price_variance`: `(float) $this->price_variance`
    - `price_variance_percent`: `(float) $this->price_variance_percent`
    - `amount_variance`: `(float) $this->amount_variance`
    - `allowed_quantity_variance`: `(float) $this->allowed_quantity_variance`
    - `allowed_amount_variance`: `(float) $this->allowed_amount_variance`
    - `gr_ir_amount`: `(float) $this->gr_ir_amount`
    - `tolerance_rule_id`: `$this->tolerance_rule_id`
    - `reasons`: `$this->reasons ?? []`
  - **Nested Resource `Modules\Procurement\Http\Resources\InvoiceMatchResolutionResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `action`: `$this->action->value`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `reason`: `$this->reason`
    - `actor_id`: `$this->actor_id`
    - `actor_name`: `$this->actor_id !== null ? User::query()->whereKey($this->actor_id)->value('name') : null`
    - `context`: `$this->context ?? []`
    - `resolved_at`: `$this->resolved_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/runs/{id}/gr-ir`

- **Route Name**: `procurement.invoice-matching.runs.gr-ir`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@grIr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->grIr->forRun($this->queries->find($id)), __('invoice_matching.messages.gr_ir_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->grIr->forRun()`, `$this->queries->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/runs/{id}/override`

- **Route Name**: `procurement.invoice-matching.runs.override`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@override`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\OverrideInvoiceMatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:5', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolutions->override()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/runs/{id}/partial-resolution`

- **Route Name**: `procurement.invoice-matching.runs.partial-resolution`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@partialResolution`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\PartialInvoiceResolutionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`
    - `line_ids`: `['required', 'array', 'min:1']`
    - `line_ids.*`: `['uuid', 'distinct']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolutions->resolvePartially()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/runs/{id}/rematch`

- **Route Name**: `procurement.invoice-matching.runs.rematch`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@rematch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RematchInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolutions->rematch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/runs/{id}/request-credit-note`

- **Route Name**: `procurement.invoice-matching.runs.request-credit-note`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchResolutionController@requestCreditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RequestCreditNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`
    - `expected_credit_amount`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->resolutions->requestCreditNote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/summary`

- **Route Name**: `procurement.invoice-matching.summary`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchingController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->queries->summary(), __('invoice_matching.messages.summary_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/invoice-matching/tolerance-rules`

- **Route Name**: `procurement.invoice-matching.rules.index`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchToleranceRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope->value`
  - `supplier_id`: `$this->supplier_id`
  - `item_category`: `$this->item_category`
  - `match_type`: `$this->match_type`
  - `priority`: `$this->priority`
  - `price_tolerance_percent`: `(float) $this->price_tolerance_percent`
  - `price_tolerance_amount`: `(float) $this->price_tolerance_amount`
  - `quantity_tolerance_percent`: `(float) $this->quantity_tolerance_percent`
  - `quantity_tolerance_amount`: `(float) $this->quantity_tolerance_amount`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/invoice-matching/tolerance-rules`

- **Route Name**: `procurement.invoice-matching.rules.store`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\InvoiceMatchToleranceRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `scope`: `['required', Rule::enum(ToleranceScope::class)]`
    - `supplier_id`: `['nullable', 'uuid', 'required_if:scope,' . ToleranceScope::Supplier->value]`
    - `item_category`: `['nullable', 'string', 'max:60', 'required_if:scope,' . ToleranceScope::ItemCategory->value]`
    - `match_type`: `['nullable', Rule::enum(InvoiceMatchType::class)]`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:65535']`
    - `price_tolerance_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `price_tolerance_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `quantity_tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `quantity_tolerance_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchToleranceRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope->value`
  - `supplier_id`: `$this->supplier_id`
  - `item_category`: `$this->item_category`
  - `match_type`: `$this->match_type`
  - `priority`: `$this->priority`
  - `price_tolerance_percent`: `(float) $this->price_tolerance_percent`
  - `price_tolerance_amount`: `(float) $this->price_tolerance_amount`
  - `quantity_tolerance_percent`: `(float) $this->quantity_tolerance_percent`
  - `quantity_tolerance_amount`: `(float) $this->quantity_tolerance_amount`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/invoice-matching/tolerance-rules/{id}`

- **Route Name**: `procurement.invoice-matching.rules.update`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\InvoiceMatchToleranceRuleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `scope`: `['required', Rule::enum(ToleranceScope::class)]`
    - `supplier_id`: `['nullable', 'uuid', 'required_if:scope,' . ToleranceScope::Supplier->value]`
    - `item_category`: `['nullable', 'string', 'max:60', 'required_if:scope,' . ToleranceScope::ItemCategory->value]`
    - `match_type`: `['nullable', Rule::enum(InvoiceMatchType::class)]`
    - `priority`: `['nullable', 'integer', 'min:1', 'max:65535']`
    - `price_tolerance_percent`: `['required', 'numeric', 'min:0', 'max:100']`
    - `price_tolerance_amount`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `quantity_tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `quantity_tolerance_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceMatchToleranceRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `scope`: `$this->scope->value`
  - `supplier_id`: `$this->supplier_id`
  - `item_category`: `$this->item_category`
  - `match_type`: `$this->match_type`
  - `priority`: `$this->priority`
  - `price_tolerance_percent`: `(float) $this->price_tolerance_percent`
  - `price_tolerance_amount`: `(float) $this->price_tolerance_amount`
  - `quantity_tolerance_percent`: `(float) $this->quantity_tolerance_percent`
  - `quantity_tolerance_amount`: `(float) $this->quantity_tolerance_amount`
  - `currency`: `$this->currency`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/invoice-matching/tolerance-rules/{id}`

- **Route Name**: `procurement.invoice-matching.rules.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceMatchToleranceRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('procurement.invoice_matching.messages.rule_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rules->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/landed-costs`

- **Route Name**: `procurement.landed-costs.index`
- **Action**: `Modules\Procurement\Http\Controllers\LandedCostController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\LandedCostResource`
  - `id`: `(string) $this->id`
  - `landed_cost_number`: `$this->landed_cost_number`
  - `cost_type`: `$this->cost_type`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `description`: `$this->description`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `supplier_id`: `$this->supplier_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `allocations`: `$this->whenLoaded('allocations', fn() => $this->allocations->map(static fn(LandedCostAllocation $allocation): array => ['purchase_receipt_id' => (string) $allocation->purchase_receipt_id, 'purchase_receipt_line_id' => (string) $allocation->purchase_receipt_line_id, 'stock_item_id' => $allocation->stock_item_id, 'basis_value' => (string) $allocation->basis_value, 'allocated_amount' => (string) $allocation->allocated_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/landed-costs`

- **Route Name**: `procurement.landed-costs.store`
- **Action**: `Modules\Procurement\Http\Controllers\LandedCostController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreLandedCostRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_type`: `['required', 'string', 'in:' . implode(',', LandedCostService::CostTypes)]`
    - `allocation_method`: `['required', 'string', 'in:' . implode(',', LandedCostService::Methods)]`
    - `amount`: `['required', 'decimal:0,2', 'gt:0']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `cost_date`: `['required', 'date_format:Y-m-d']`
    - `description`: `['nullable', 'string', 'max:255']`
    - `passive_invoice_id`: `['nullable', 'uuid', $this->tenantOwns('passive_invoices')]`
    - `supplier_id`: `['nullable', 'uuid', $this->tenantOwns('suppliers')]`
    - `purchase_receipt_ids`: `['required', 'array', 'min:1']`
    - `purchase_receipt_ids.*`: `['required', 'uuid', $this->tenantOwns('purchase_receipts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\LandedCostResource`
  - `id`: `(string) $this->id`
  - `landed_cost_number`: `$this->landed_cost_number`
  - `cost_type`: `$this->cost_type`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `description`: `$this->description`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `supplier_id`: `$this->supplier_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `allocations`: `$this->whenLoaded('allocations', fn() => $this->allocations->map(static fn(LandedCostAllocation $allocation): array => ['purchase_receipt_id' => (string) $allocation->purchase_receipt_id, 'purchase_receipt_line_id' => (string) $allocation->purchase_receipt_line_id, 'stock_item_id' => $allocation->stock_item_id, 'basis_value' => (string) $allocation->basis_value, 'allocated_amount' => (string) $allocation->allocated_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->landedCosts->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/landed-costs/{id}`

- **Route Name**: `procurement.landed-costs.show`
- **Action**: `Modules\Procurement\Http\Controllers\LandedCostController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\LandedCostResource`
  - `id`: `(string) $this->id`
  - `landed_cost_number`: `$this->landed_cost_number`
  - `cost_type`: `$this->cost_type`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `description`: `$this->description`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `supplier_id`: `$this->supplier_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `allocations`: `$this->whenLoaded('allocations', fn() => $this->allocations->map(static fn(LandedCostAllocation $allocation): array => ['purchase_receipt_id' => (string) $allocation->purchase_receipt_id, 'purchase_receipt_line_id' => (string) $allocation->purchase_receipt_line_id, 'stock_item_id' => $allocation->stock_item_id, 'basis_value' => (string) $allocation->basis_value, 'allocated_amount' => (string) $allocation->allocated_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'allocations'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/landed-costs/{id}/cancel`

- **Route Name**: `procurement.landed-costs.cancel`
- **Action**: `Modules\Procurement\Http\Controllers\LandedCostController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\LandedCostResource`
  - `id`: `(string) $this->id`
  - `landed_cost_number`: `$this->landed_cost_number`
  - `cost_type`: `$this->cost_type`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `description`: `$this->description`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `supplier_id`: `$this->supplier_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `allocations`: `$this->whenLoaded('allocations', fn() => $this->allocations->map(static fn(LandedCostAllocation $allocation): array => ['purchase_receipt_id' => (string) $allocation->purchase_receipt_id, 'purchase_receipt_line_id' => (string) $allocation->purchase_receipt_line_id, 'stock_item_id' => $allocation->stock_item_id, 'basis_value' => (string) $allocation->basis_value, 'allocated_amount' => (string) $allocation->allocated_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->landedCosts->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/landed-costs/{id}/post`

- **Route Name**: `procurement.landed-costs.post`
- **Action**: `Modules\Procurement\Http\Controllers\LandedCostController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\LandedCostResource`
  - `id`: `(string) $this->id`
  - `landed_cost_number`: `$this->landed_cost_number`
  - `cost_type`: `$this->cost_type`
  - `allocation_method`: `$this->allocation_method`
  - `status`: `$this->status`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `cost_date`: `$this->cost_date->toDateString()`
  - `description`: `$this->description`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `supplier_id`: `$this->supplier_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `allocations`: `$this->whenLoaded('allocations', fn() => $this->allocations->map(static fn(LandedCostAllocation $allocation): array => ['purchase_receipt_id' => (string) $allocation->purchase_receipt_id, 'purchase_receipt_line_id' => (string) $allocation->purchase_receipt_line_id, 'stock_item_id' => $allocation->stock_item_id, 'basis_value' => (string) $allocation->basis_value, 'allocated_amount' => (string) $allocation->allocated_amount])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->landedCosts->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/offers`

- **Route Name**: `procurement.offers`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierCatalogController@offers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `sku`: `['required', 'string', 'max:100']`
  - `quantity`: `['nullable', 'decimal:0,4', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->prices->offersForSku((string) $query['sku'], (string) ($query['quantity'] ?? '1'), now()->toDateString())->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->prices->offersForSku()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/price-checks`

- **Route Name**: `procurement.price-checks`
- **Action**: `Modules\Procurement\Http\Controllers\PurchasePriceCheckController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `purchase_order_id`: `['required', 'uuid', Rule::exists('purchase_orders', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
  - `passive_invoice_id`: `['nullable', 'required_without:lines', 'uuid', Rule::exists('passive_invoices', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
  - `date`: `['nullable', 'date']`
  - `tolerance_percent`: `['nullable', 'numeric', 'min:0']`
  - `lines`: `['nullable', 'array', 'min:1']`
  - `lines.*.code`: `['nullable', 'string', 'max:100']`
  - `lines.*.description`: `['nullable', 'string', 'max:1000']`
  - `lines.*.quantity`: `['nullable', 'numeric']`
  - `lines.*.unit_price`: `['required', 'numeric']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json($checks->check(PurchaseOrder::findOrFail($validated['purchase_order_id']), $lines === null ? null : array_values($lines), isset($validated['passive_invoice_id']) ? PassiveInvoice::findOrFail($validated['passive_invoice_id']) : null, bcadd((string) ($validated['tolerance_percent'] ?? '0'), '0', 2), $validated['date'] ?? null))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($lines !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders`

- **Route Name**: `procurement.orders.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `search`
  - `sort` (default: `'-created_at'`)
  - `per_page` (default: `'25'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('supplier_id'))`
  - Branch: `if ($request->filled('search'))`
  - Branch: `if (in_array($column, ['created_at', 'po_number', 'total_amount', 'date', 'expected_delivery_date'], true))`
  - Branch: `else (ramo negativo di `in_array($column, ['created_at', 'po_number', 'total_amount', 'date', 'expected_delivery_date'], true)`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders`

- **Route Name**: `procurement.orders.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `supplier_id`
  - `order_date`
  - `expected_delivery_date`
  - `purchase_requisition_id`
  - `supplier_contract_id`
  - `project_id`
  - `cost_center_id`
  - `department_id`
  - `branch_id`
  - `order_type` (default: `'standard'`)
  - `currency` (default: `'EUR'`)
  - `exchange_rate` (default: `1.0`)
  - `payment_terms_code`
  - `incoterms`
  - `shipping_address` (default: `[]`)
  - `notes`
  - `exchange_rate_date`
  - `exchange_rate_source`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StorePurchaseOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', $this->tenantOwns('suppliers')]`
    - `order_date`: `['required', 'date_format:Y-m-d']`
    - `expected_delivery_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:order_date']`
    - `po_number`: `['prohibited']`
    - `order_type`: `['nullable', 'string', 'in:standard,blanket_release,subcontract']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'decimal:0,6', 'gt:0']`
    - `exchange_rate_date`: `['nullable', 'date_format:Y-m-d']`
    - `exchange_rate_source`: `['nullable', 'string', 'in:manual,ecb,snb,bank']`
    - `supplier_contract_id`: `['nullable', 'uuid', $this->tenantOwns('supplier_contracts')]`
    - `purchase_requisition_id`: `['nullable', 'uuid', $this->tenantOwns('purchase_requisitions')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `department_id`: `['nullable', 'uuid']`
    - `branch_id`: `['nullable', 'uuid']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`
    - `shipping_address`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders/overdue`

- **Route Name**: `procurement.orders.overdue`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@overdue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/pricing-preview`

- **Route Name**: `procurement.orders.pricing-preview`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@pricingPreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\PurchasePricingPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `unit_price`: `['required', 'numeric', 'min:0']`
    - `discount_cascade`: `['nullable', 'array']`
    - `discount_cascade.*`: `['numeric', 'min:0', 'max:100']`
    - `uom_conversion_factor`: `['nullable', 'numeric', 'gt:0']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `tax_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['discount_cascade' => $steps, 'effective_discount_percent' => $pricing->effectivePercent($steps), 'net_unit_price' => $netUnit, 'line_net_amount' => $net, 'line_tax_amount' => $tax, 'line_total_amount' => Decimal::add($net, $tax, 2), 'quantity_base' => $pricing->toBase($quantity, $factor), 'net_price_per_base_unit' => $pricing->pricePerBaseUnit($netUnit, $factor), 'line_net_amount_company_currency' => $pricing->toBaseCurrency($net, $rate)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/reminders/run`

- **Route Name**: `procurement.orders.reminders.run`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@runReminders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['sent' => $service->sendDue($this->tenantId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PurchaseOrder::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/approve`

- **Route Name**: `procurement.orders.approve`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $order`
- **Eager Loading (`with`/`load`)**: `['supplier', 'lines', 'receipts']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/cancel`

- **Route Name**: `procurement.orders.cancel`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason` (default: `'Cancelled by authorized user'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/close`

- **Route Name**: `procurement.orders.close`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'close', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/confirmations`

- **Route Name**: `procurement.orders.confirmations.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@storeConfirmation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StorePurchaseOrderConfirmationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `confirmation_number`: `['required', 'string', 'max:80']`
    - `confirmed_at`: `['nullable', 'date']`
    - `confirmed_delivery_date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.confirmed_quantity`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.confirmed_unit_price`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.confirmed_delivery_date`: `['nullable', 'date']`
    - `lines.*.variance_reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderConfirmationResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `confirmation_number`: `$this->confirmation_number`
  - `has_variance`: `$this->has_variance`
  - `requires_review`: `$this->requires_review`
  - `notes`: `$this->notes`
  - `review_status`: `$this->review_status->value`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `price_applied`: `$this->price_applied`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `reviewed_by`: `$this->reviewed_by`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `review_notes`: `$this->review_notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `confirmed_at`: `$this->confirmed_at->toDateString()`
  - `price_variance_total`: `(string) $this->price_variance_total`
  - `quantity_variance_total`: `(string) $this->quantity_variance_total`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['purchase_order_line_id' => (string) $line->purchase_order_line_id, 'ordered_quantity' => (string) $line->ordered_quantity, 'confirmed_quantity' => (string) $line->confirmed_quantity, 'ordered_unit_price' => (string) $line->ordered_unit_price, 'confirmed_unit_price' => (string) $line->confirmed_unit_price, 'requested_delivery_date' => $line->requested_delivery_date?->toDateString(), 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'quantity_variance' => (string) $line->quantity_variance, 'quantity_variance_base' => (string) $line->quantity_variance_base, 'price_variance' => (string) $line->price_variance, 'price_variance_percent' => (string) $line->price_variance_percent, 'line_total_variance' => (string) $line->line_total_variance, 'delivery_delay_days' => (int) $line->delivery_delay_days, 'variance_reason' => $line->variance_reason])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'confirm', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders/{id}/confirmations`

- **Route Name**: `procurement.orders.confirmations.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@confirmations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderConfirmationResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `confirmation_number`: `$this->confirmation_number`
  - `has_variance`: `$this->has_variance`
  - `requires_review`: `$this->requires_review`
  - `notes`: `$this->notes`
  - `review_status`: `$this->review_status->value`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `price_applied`: `$this->price_applied`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `reviewed_by`: `$this->reviewed_by`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `review_notes`: `$this->review_notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `confirmed_at`: `$this->confirmed_at->toDateString()`
  - `price_variance_total`: `(string) $this->price_variance_total`
  - `quantity_variance_total`: `(string) $this->quantity_variance_total`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['purchase_order_line_id' => (string) $line->purchase_order_line_id, 'ordered_quantity' => (string) $line->ordered_quantity, 'confirmed_quantity' => (string) $line->confirmed_quantity, 'ordered_unit_price' => (string) $line->ordered_unit_price, 'confirmed_unit_price' => (string) $line->confirmed_unit_price, 'requested_delivery_date' => $line->requested_delivery_date?->toDateString(), 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'quantity_variance' => (string) $line->quantity_variance, 'quantity_variance_base' => (string) $line->quantity_variance_base, 'price_variance' => (string) $line->price_variance, 'price_variance_percent' => (string) $line->price_variance_percent, 'line_total_variance' => (string) $line->line_total_variance, 'delivery_delay_days' => (int) $line->delivery_delay_days, 'variance_reason' => $line->variance_reason])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/confirmations/{confirmationId}/approve`

- **Route Name**: `procurement.orders.confirmations.approve`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@approveConfirmation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_confirmation_review,write`

#### Parametri di Route e Query String
- **Route Params**: `id`, `confirmationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ApprovePurchaseOrderConfirmationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `apply_price`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderConfirmationResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `confirmation_number`: `$this->confirmation_number`
  - `has_variance`: `$this->has_variance`
  - `requires_review`: `$this->requires_review`
  - `notes`: `$this->notes`
  - `review_status`: `$this->review_status->value`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `price_applied`: `$this->price_applied`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `reviewed_by`: `$this->reviewed_by`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `review_notes`: `$this->review_notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `confirmed_at`: `$this->confirmed_at->toDateString()`
  - `price_variance_total`: `(string) $this->price_variance_total`
  - `quantity_variance_total`: `(string) $this->quantity_variance_total`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['purchase_order_line_id' => (string) $line->purchase_order_line_id, 'ordered_quantity' => (string) $line->ordered_quantity, 'confirmed_quantity' => (string) $line->confirmed_quantity, 'ordered_unit_price' => (string) $line->ordered_unit_price, 'confirmed_unit_price' => (string) $line->confirmed_unit_price, 'requested_delivery_date' => $line->requested_delivery_date?->toDateString(), 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'quantity_variance' => (string) $line->quantity_variance, 'quantity_variance_base' => (string) $line->quantity_variance_base, 'price_variance' => (string) $line->price_variance, 'price_variance_percent' => (string) $line->price_variance_percent, 'line_total_variance' => (string) $line->line_total_variance, 'delivery_delay_days' => (int) $line->delivery_delay_days, 'variance_reason' => $line->variance_reason])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reviewConfirmation', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/confirmations/{confirmationId}/reject`

- **Route Name**: `procurement.orders.confirmations.reject`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@rejectConfirmation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement_confirmation_review,write`

#### Parametri di Route e Query String
- **Route Params**: `id`, `confirmationId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\RejectPurchaseOrderConfirmationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderConfirmationResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `confirmation_number`: `$this->confirmation_number`
  - `has_variance`: `$this->has_variance`
  - `requires_review`: `$this->requires_review`
  - `notes`: `$this->notes`
  - `review_status`: `$this->review_status->value`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `price_applied`: `$this->price_applied`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `reviewed_by`: `$this->reviewed_by`
  - `reviewed_at`: `$this->reviewed_at?->toIso8601String()`
  - `review_notes`: `$this->review_notes`
  - `rejection_reason`: `$this->rejection_reason`
  - `confirmed_at`: `$this->confirmed_at->toDateString()`
  - `price_variance_total`: `(string) $this->price_variance_total`
  - `quantity_variance_total`: `(string) $this->quantity_variance_total`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn($line): array => ['purchase_order_line_id' => (string) $line->purchase_order_line_id, 'ordered_quantity' => (string) $line->ordered_quantity, 'confirmed_quantity' => (string) $line->confirmed_quantity, 'ordered_unit_price' => (string) $line->ordered_unit_price, 'confirmed_unit_price' => (string) $line->confirmed_unit_price, 'requested_delivery_date' => $line->requested_delivery_date?->toDateString(), 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'quantity_variance' => (string) $line->quantity_variance, 'quantity_variance_base' => (string) $line->quantity_variance_base, 'price_variance' => (string) $line->price_variance, 'price_variance_percent' => (string) $line->price_variance_percent, 'line_total_variance' => (string) $line->line_total_variance, 'delivery_delay_days' => (int) $line->delivery_delay_days, 'variance_reason' => $line->variance_reason])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reviewConfirmation', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/dispatch`

- **Route Name**: `procurement.orders.dispatch`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dispatchOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\DispatchPurchaseOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::in(PurchaseOrderDispatchChannel::values())]`
    - `recipient`: `['nullable', 'string', 'max:190']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDispatchResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `message_reference`: `$this->message_reference`
  - `dispatched_by`: `$this->dispatched_by`
  - `metadata`: `$this->metadata`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'dispatch', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders/{id}/dispatches`

- **Route Name**: `procurement.orders.dispatches`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@dispatches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderDispatchResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `recipient`: `$this->recipient`
  - `message_reference`: `$this->message_reference`
  - `dispatched_by`: `$this->dispatched_by`
  - `metadata`: `$this->metadata`
  - `dispatched_at`: `$this->dispatched_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/goods-receipt`

- **Route Name**: `procurement.orders.goods-receipt`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReceiptController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `supplier_delivery_note_ref`
  - `received_date`
  - `warehouse_id`
  - `inspection_status` (default: `'passed'`)
  - `notes`
  - `inspection_required`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcessGoodsReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_delivery_note_ref`: `['required', 'string', 'max:100']`
    - `received_date`: `['required', 'date_format:Y-m-d']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `inspection_required`: `['sometimes', 'boolean']`
    - `receipt_number`: `['prohibited']`
    - `inspection_status`: `['nullable', 'string', 'in:passed,failed,conditional']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.purchase_order_line_id`: `['required', 'uuid']`
    - `lines.*.quantity_received`: `['required', 'decimal:0,4', 'gt:0']`
    - `lines.*.quantity_accepted`: `['nullable', 'decimal:0,4', 'min:0']`
    - `lines.*.quantity_rejected`: `['nullable', 'decimal:0,4', 'min:0']`
    - `lines.*.serial_numbers`: `['nullable', 'array']`
    - `lines.*.serial_numbers.*`: `['string', 'max:100', 'distinct']`
    - `lines.*.warehouse_bin_id`: `['nullable', 'uuid']`
    - `lines.*.lot_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.serial_number`: `['nullable', 'string', 'max:100']`
    - `lines.*.warehouse_location_id`: `['nullable', 'uuid']`
    - `lines.*.rejection_reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReceiptResource`
  - `id`: `$this->id`
  - `receipt_number`: `$this->receipt_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
  - `received_date`: `$this->received_date?->toDateString()`
  - `received_by_user_id`: `$this->received_by_user_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `inspection_required`: `(bool) $this->inspection_required`
  - `inspection_status`: `$this->inspection_status`
  - `inspected_at`: `$this->inspected_at?->toIso8601String()`
  - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'receive', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/reject`

- **Route Name**: `procurement.orders.reject`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reject', $order`
- **Eager Loading (`with`/`load`)**: `['supplier', 'lines', 'receipts']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/reminders`

- **Route Name**: `procurement.orders.reminders.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@remind`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderReminderResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `level`: `$this->level`
  - `channel`: `$this->channel`
  - `trigger`: `$this->trigger`
  - `days_overdue`: `$this->days_overdue`
  - `overdue_line_ids`: `$this->overdue_line_ids`
  - `message_reference`: `$this->message_reference`
  - `sent_by`: `$this->sent_by`
  - `sent_at`: `$this->sent_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'remind', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders/{id}/reminders`

- **Route Name**: `procurement.orders.reminders.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderFulfilmentController@reminders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderReminderResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `level`: `$this->level`
  - `channel`: `$this->channel`
  - `trigger`: `$this->trigger`
  - `days_overdue`: `$this->days_overdue`
  - `overdue_line_ids`: `$this->overdue_line_ids`
  - `message_reference`: `$this->message_reference`
  - `sent_by`: `$this->sent_by`
  - `sent_at`: `$this->sent_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/reopen`

- **Route Name**: `procurement.orders.reopen`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reopen', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/returns`

- **Route Name**: `procurement.orders.returns.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReturnController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `supplier_id`
  - `return_date`
  - `purchase_receipt_id`
  - `reason`
  - `notes`
  - `return_type` (default: `'credit'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcessPurchaseReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_receipt_id`: `['nullable', 'uuid', $this->tenantOwns('purchase_receipts')]`
    - `supplier_id`: `['nullable', 'uuid']`
    - `return_date`: `['required', 'date_format:Y-m-d']`
    - `return_type`: `['nullable', 'string', 'in:credit,replacement']`
    - `reason`: `['nullable', 'string', 'max:255']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.purchase_order_line_id`: `['required_without:lines.*.purchase_receipt_line_id', 'nullable', 'uuid']`
    - `lines.*.purchase_receipt_line_id`: `['nullable', 'uuid']`
    - `lines.*.quantity_returned`: `['required', 'decimal:0,4', 'gt:0']`
    - `lines.*.unit_price`: `['nullable', 'decimal:0,4', 'min:0']`
    - `lines.*.reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `total_amount`: `(float) $this->total_amount`
  - `reason`: `$this->reason`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/send`

- **Route Name**: `procurement.orders.send`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementOperationsController@sendOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-orders/{id}/submit-approval`

- **Route Name**: `procurement.orders.submit-approval`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@submitApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'submitApproval', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-orders/{purchase_order}`

- **Route Name**: `procurement.orders.show`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `purchase_order`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/procurement/purchase-orders/{purchase_order}`

- **Route Name**: `procurement.orders.update`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `purchase_order`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdatePurchaseOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['prohibited']`
    - `po_number`: `['prohibited']`
    - `supplier_contract_id`: `['prohibited']`
    - `order_date`: `['sometimes', 'date_format:Y-m-d']`
    - `expected_delivery_date`: `['sometimes', 'date_format:Y-m-d']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `exchange_rate`: `['sometimes', 'decimal:0,6', 'gt:0']`
    - `exchange_rate_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `exchange_rate_source`: `['sometimes', 'nullable', 'string', 'in:manual,ecb,snb,bank']`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `department_id`: `['nullable', 'uuid']`
    - `branch_id`: `['nullable', 'uuid']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`
    - `shipping_address`: `['nullable', 'array']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/purchase-orders/{purchase_order}`

- **Route Name**: `procurement.orders.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseOrderController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `purchase_order`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Purchase order deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/purchase-suggestions`

- **Route Name**: `procurement.suggestions.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseSuggestionResource`
  - `id`: `(string) $this->id`
  - `source`: `$this->source`
  - `source_id`: `$this->source_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_catalog_id`: `$this->supplier_catalog_id`
  - `description`: `$this->description`
  - `quantity`: `(string) $this->quantity`
  - `uom`: `$this->uom`
  - `unit_price`: `$this->unit_price !== null ? (string) $this->unit_price : null`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `status`: `$this->status`
  - `purchase_order_id`: `$this->purchase_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-suggestions/convert`

- **Route Name**: `procurement.suggestions.convert`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ConvertPurchaseSuggestionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `suggestion_ids`: `['required', 'array', 'min:1']`
    - `suggestion_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseOrderResource`
  - `id`: `$this->id`
  - `po_number`: `$this->po_number ?? $this->order_number`
  - `supplier_id`: `$this->supplier_id`
  - `status`: `$this->status`
  - `order_type`: `$this->order_type`
  - `order_date`: `$this->order_date?->toDateString()`
  - `expected_delivery_date`: `$this->expected_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(string) ($this->exchange_rate ?? '1.000000')`
  - `net_amount`: `(string) ($this->net_amount ?? $this->total_net ?? '0.00')`
  - `tax_amount`: `(string) ($this->tax_amount ?? $this->total_tax ?? '0.00')`
  - `total_amount`: `(string) ($this->total_amount ?? $this->total_gross ?? '0.00')`
  - `is_budget_encumbered`: `(bool) $this->is_budget_encumbered`
  - `budget_committed_amount`: `(string) ($this->budget_committed_amount ?? '0.00')`
  - `is_locked`: `(bool) $this->is_locked`
  - `supplier_contract_id`: `$this->supplier_contract_id`
  - `purchase_requisition_id`: `$this->purchase_requisition_id`
  - `rfq_id`: `$this->rfq_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `project_id`: `$this->project_id`
  - `workflow_instance_id`: `$this->workflow_instance_id`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sales_order_id`: `$this->sales_order_id`
  - `is_dropship`: `(bool) $this->is_dropship`
  - `source_type`: `$this->source_type`
  - `source_id`: `$this->source_id`
  - `dispatch_channel`: `$this->dispatch_channel`
  - `supplier_confirmation_number`: `$this->supplier_confirmation_number`
  - `confirmed_at`: `$this->confirmed_at?->toIso8601String()`
  - `promised_delivery_date`: `$this->promised_delivery_date?->toDateString()`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `reminder_count`: `(int) $this->reminder_count`
  - `last_reminder_at`: `$this->last_reminder_at?->toIso8601String()`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `shipping_address`: `$this->shipping_address`
  - `notes`: `$this->notes`
  - `supplier`: `new SupplierResource($this->whenLoaded('supplier'))`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseOrderLine $line): array => ['id' => (string) $line->id, 'line_number' => $line->line_number, 'description' => $line->description, 'supplier_catalog_id' => $line->supplier_catalog_id, 'supplier_contract_line_id' => $line->supplier_contract_line_id, 'quantity_ordered' => (string) $line->quantity_ordered, 'quantity_received' => (string) $line->quantity_received, 'quantity_returned' => (string) $line->quantity_returned, 'quantity_invoiced' => (string) $line->quantity_invoiced, 'uom' => $line->uom, 'base_uom' => $line->base_uom, 'uom_conversion_factor' => (string) $line->uom_conversion_factor, 'quantity_base_ordered' => (string) $line->quantity_base_ordered, 'quantity_base_received' => (string) $line->quantity_base_received, 'quantity_confirmed' => $line->quantity_confirmed !== null ? (string) $line->quantity_confirmed : null, 'discount_cascade' => $line->discount_cascade, 'discount_percent_effective' => (string) $line->discount_percent_effective, 'confirmed_delivery_date' => $line->confirmed_delivery_date?->toDateString(), 'promised_delivery_date' => $line->promised_delivery_date?->toDateString(), 'sales_order_line_id' => $line->sales_order_line_id, 'unit_price' => (string) $line->unit_price, 'list_unit_price' => $line->list_unit_price !== null ? (string) $line->list_unit_price : null, 'tax_rate' => (string) $line->tax_rate, 'line_net_amount' => (string) $line->line_net_amount, 'line_tax_amount' => (string) $line->line_tax_amount, 'line_total_amount' => (string) $line->line_total_amount, 'is_closed' => (bool) $line->is_closed])->all())`
  - `receipts`: `PurchaseReceiptResource::collection($this->whenLoaded('receipts'))`
  - `source_requisition_links`: `$this->whenLoaded('sourceRequisitionLinks', fn() => $this->sourceRequisitionLinks->map(static fn(PurchaseRequisitionDocumentLink $link): array => ['id' => (string) $link->id, 'purchase_requisition_id' => (string) $link->purchase_requisition_id, 'purchase_requisition_line_id' => (string) $link->purchase_requisition_line_id, 'requisition_number' => $link->relationLoaded('requisition') ? $link->requisition?->requisition_number : null, 'target_document_line_id' => $link->target_document_line_id, 'converted_quantity' => (string) $link->converted_quantity])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierResource`**:
    - `id`: `$this->id`
    - `supplier_code`: `$this->supplier_code`
    - `company_name`: `$this->company_name`
    - `vat_number`: `$this->vat_number`
    - `fiscal_code`: `$this->fiscal_code`
    - `status`: `$this->status`
    - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
    - `rating`: `$this->rating`
    - `credit_limit`: `(float) $this->credit_limit`
    - `currency`: `$this->currency`
    - `payment_terms_code`: `$this->payment_terms_code`
    - `incoterms`: `$this->incoterms`
    - `is_locked`: `(bool) $this->is_locked`
    - `contact_id`: `$this->contact_id`
    - `qualification_status`: `$this->qualification_status`
    - `qualified_at`: `$this->qualified_at?->toDateString()`
    - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
    - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
    - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
    - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\PurchaseReceiptResource`**:
    - `id`: `$this->id`
    - `receipt_number`: `$this->receipt_number`
    - `purchase_order_id`: `$this->purchase_order_id`
    - `supplier_delivery_note_ref`: `$this->supplier_delivery_note_ref`
    - `received_date`: `$this->received_date?->toDateString()`
    - `received_by_user_id`: `$this->received_by_user_id`
    - `warehouse_id`: `$this->warehouse_id`
    - `inspection_required`: `(bool) $this->inspection_required`
    - `inspection_status`: `$this->inspection_status`
    - `inspected_at`: `$this->inspected_at?->toIso8601String()`
    - `landed_cost_amount`: `(string) ($this->landed_cost_amount ?? '0.00')`
    - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PurchaseReceiptLine $line): array => ['id' => (string) $line->id, 'purchase_order_line_id' => (string) $line->purchase_order_line_id, 'quantity_received' => (string) $line->quantity_received, 'quantity_accepted' => (string) $line->quantity_accepted, 'quantity_rejected' => (string) $line->quantity_rejected, 'quantity_released' => (string) $line->quantity_released, 'quantity_returned' => (string) $line->quantity_returned, 'unit_cost' => $line->unit_cost !== null ? (string) $line->unit_cost : null, 'inspection_status' => $line->inspection_status, 'lot_number' => $line->lot_number, 'serial_numbers' => $line->serial_numbers ?? ($line->serial_number !== null ? [$line->serial_number] : []), 'warehouse_bin_id' => $line->warehouse_bin_id, 'landed_cost_amount' => (string) $line->landed_cost_amount, 'rejection_reason' => $line->rejection_reason])->all())`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->suggestions->convert()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ids === [])`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-suggestions/generate`

- **Route Name**: `procurement.suggestions.generate`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseSuggestionResource`
  - `id`: `(string) $this->id`
  - `source`: `$this->source`
  - `source_id`: `$this->source_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_catalog_id`: `$this->supplier_catalog_id`
  - `description`: `$this->description`
  - `quantity`: `(string) $this->quantity`
  - `uom`: `$this->uom`
  - `unit_price`: `$this->unit_price !== null ? (string) $this->unit_price : null`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `status`: `$this->status`
  - `purchase_order_id`: `$this->purchase_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->suggestions->generate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/purchase-suggestions/{id}/dismiss`

- **Route Name**: `procurement.suggestions.dismiss`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseSuggestionController@dismiss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseSuggestionResource`
  - `id`: `(string) $this->id`
  - `source`: `$this->source`
  - `source_id`: `$this->source_id`
  - `stock_item_id`: `$this->stock_item_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `supplier_id`: `$this->supplier_id`
  - `supplier_catalog_id`: `$this->supplier_catalog_id`
  - `description`: `$this->description`
  - `quantity`: `(string) $this->quantity`
  - `uom`: `$this->uom`
  - `unit_price`: `$this->unit_price !== null ? (string) $this->unit_price : null`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `status`: `$this->status`
  - `purchase_order_id`: `$this->purchase_order_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->suggestions->dismiss()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/requisitions`

- **Route Name**: `procurement.requisitions.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `urgency`
  - `search`
  - `sort` (default: `'-created_at'`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PurchaseRequisition::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('urgency'))`
  - Branch: `if ($request->filled('search'))`
  - Branch: `if (in_array($column, ['created_at', 'requisition_number', 'total_estimated_amount', 'required_by_date'], true))`
  - Branch: `else (ramo negativo di `in_array($column, ['created_at', 'requisition_number', 'total_estimated_amount', 'required_by_date'], true)`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/requisitions`

- **Route Name**: `procurement.requisitions.store`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `title`
  - `required_by_date`
  - `urgency` (default: `'medium'`)
  - `project_id`
  - `cost_center_id`
  - `department_id`
  - `branch_id`
  - `currency` (default: `'EUR'`)
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StorePurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['required', 'string', 'max:255']`
    - `required_by_date`: `['required', 'date', 'after_or_equal:today']`
    - `urgency`: `['required', 'string', 'in:low,medium,high,emergency']`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `department_id`: `['nullable', 'uuid']`
    - `branch_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.description`: `['required', 'string']`
    - `lines.*.quantity_requested`: `['required', 'numeric', 'gt:0']`
    - `lines.*.uom`: `['required', 'string', 'max:20']`
    - `lines.*.estimated_unit_price`: `['required', 'numeric', 'gte:0']`
    - `lines.*.supplier_catalog_id`: `['nullable', 'uuid', $this->tenantOwns('supplier_catalogs')]`
    - `lines.*.suggested_supplier_id`: `['nullable', 'uuid', $this->tenantOwns('suppliers')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PurchaseRequisition::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/requisitions/{id}/approve`

- **Route Name**: `procurement.requisitions.approve`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $requisition`
- **Eager Loading (`with`/`load`)**: `['requestor', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/requisitions/{id}/cancel`

- **Route Name**: `procurement.requisitions.cancel`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $requisition`
- **Eager Loading (`with`/`load`)**: `['requestor', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/requisitions/{id}/reject`

- **Route Name**: `procurement.requisitions.reject`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\WorkflowActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `delegate_to_user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'reject', $requisition`
- **Eager Loading (`with`/`load`)**: `['requestor', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/requisitions/{id}/submit-approval`

- **Route Name**: `procurement.requisitions.submit-approval`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@submitApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'submitApproval', $requisition`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/requisitions/{requisition}`

- **Route Name**: `procurement.requisitions.show`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `requisition`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $requisition`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/procurement/requisitions/{requisition}`

- **Route Name**: `procurement.requisitions.update`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `requisition`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdatePurchaseRequisitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['sometimes', 'string', 'max:255']`
    - `required_by_date`: `['sometimes', 'date']`
    - `urgency`: `['sometimes', 'string', 'in:low,medium,high,emergency']`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `cost_center_id`: `['nullable', 'uuid', $this->tenantExists('cost_centers')]`
    - `department_id`: `['nullable', 'uuid']`
    - `branch_id`: `['nullable', 'uuid']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['sometimes', 'array', 'min:1']`
    - `lines.*.id`: `['nullable', 'uuid']`
    - `lines.*.description`: `['required_with:lines', 'string']`
    - `lines.*.quantity_requested`: `['required_with:lines', 'numeric', 'gt:0']`
    - `lines.*.uom`: `['required_with:lines', 'string', 'max:20']`
    - `lines.*.estimated_unit_price`: `['required_with:lines', 'numeric', 'gte:0']`
    - `lines.*.supplier_catalog_id`: `['nullable', 'uuid', $this->tenantOwns('supplier_catalogs')]`
    - `lines.*.suggested_supplier_id`: `['nullable', 'uuid', $this->tenantOwns('suppliers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseRequisitionResource`
  - `id`: `$this->id`
  - `requisition_number`: `$this->requisition_number`
  - `title`: `$this->title`
  - `status`: `$this->status`
  - `urgency`: `$this->urgency`
  - `required_by_date`: `$this->required_by_date?->toDateString()`
  - `total_estimated_amount`: `(float) $this->total_estimated_amount`
  - `currency`: `$this->currency`
  - `project_id`: `$this->project_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `requestor_user_id`: `$this->requestor_user_id`
  - `is_locked`: `(bool) $this->is_locked`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $requisition`
- **Eager Loading (`with`/`load`)**: `['requestor', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/requisitions/{requisition}`

- **Route Name**: `procurement.requisitions.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseRequisitionController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `requisition`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Purchase requisition deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $requisition`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/returns`

- **Route Name**: `procurement.returns.index`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `total_amount`: `(float) $this->total_amount`
  - `reason`: `$this->reason`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/returns/{id}`

- **Route Name**: `procurement.returns.show`
- **Action**: `Modules\Procurement\Http\Controllers\PurchaseReturnController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `total_amount`: `(float) $this->total_amount`
  - `reason`: `$this->reason`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/returns/{id}/credit-note`

- **Route Name**: `procurement.returns.credit-note`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementOperationsController@creditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:2000']`
    - `suggestion_ids`: `['sometimes', 'array', 'min:1']`
    - `suggestion_ids.*`: `['uuid']`
    - `passive_invoice_id`: `['sometimes', 'nullable', 'uuid', $this->tenantOwns('passive_invoices')]`
    - `credit_note_reference`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `cost_center_id`: `['sometimes', 'nullable', 'uuid', $this->tenantExists('cost_centers')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\PurchaseReturnResource`
  - `id`: `$this->id`
  - `return_number`: `$this->return_number`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `supplier_id`: `$this->supplier_id`
  - `return_date`: `$this->return_date?->toDateString()`
  - `status`: `$this->status`
  - `total_amount`: `(float) $this->total_amount`
  - `reason`: `$this->reason`
  - `lines`: `$this->whenLoaded('lines')`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/settings`

- **Route Name**: `procurement.settings.show`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@showSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->present($this->settings->forTenant($this->tenantId()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->forTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/settings`

- **Route Name**: `procurement.settings.update`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementConfigurationController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdateProcurementSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `over_receipt_tolerance_percent`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `under_receipt_tolerance_percent`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `price_tolerance_percent`: `['sometimes', 'decimal:0,2', 'min:0', 'max:100']`
    - `price_tolerance_amount`: `['sometimes', 'decimal:0,2', 'min:0']`
    - `block_invoice_on_mismatch`: `['sometimes', 'boolean']`
    - `landed_cost_clearing_account_code`: `['sometimes', 'string', 'max:20']`
    - `budget_enforcement_policy`: `['sometimes', 'string', 'in:warning,hard_block']`
    - `auto_generate_purchase_suggestions`: `['sometimes', 'boolean']`
    - `auto_convert_suggestions_to_draft_po`: `['sometimes', 'boolean']`
    - `use_forecast_demand`: `['sometimes', 'boolean']`
    - `forecast_extra_cover_days`: `['sometimes', 'integer', 'min:0', 'max:365']`
    - `ncr_penalty_minor`: `['sometimes', 'integer', 'min:0', 'max:100']`
    - `ncr_penalty_major`: `['sometimes', 'integer', 'min:0', 'max:100']`
    - `ncr_penalty_critical`: `['sometimes', 'integer', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->present($this->settings->update($this->tenantId(), $request->validated()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/srm/dashboard`

- **Route Name**: `procurement.srm.dashboard`
- **Action**: `Modules\Procurement\Http\Controllers\SrmController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->dashboard->overview($this->tenantId(), $request->from(), $request->to())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/srm/scorecards`

- **Route Name**: `procurement.srm.scorecards`
- **Action**: `Modules\Procurement\Http\Controllers\SrmController@scorecards`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\SrmScorecardsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `tier`: `['nullable', 'string', 'in:A,B,C,D']`
    - `sort`: `['nullable', 'string', 'in:' . implode(',', SupplierRatingService::SortFields)]`
    - `direction`: `['nullable', 'string', 'in:asc,desc']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->ratings->page($this->tenantId(), $request->from(), $request->to(), $request->listing()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ratings->page()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/supplier-documents/expiring`

- **Route Name**: `procurement.supplier-documents.expiring`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@expiring`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `days`: `['nullable', 'integer', 'min:0', 'max:365']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierDocumentResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `document_type`: `$this->document_type`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `is_mandatory`: `(bool) $this->is_mandatory`
  - `is_expired`: `$this->isExpired()`
  - `attachment_id`: `$this->attachment_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->qualification->expiringDocuments()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/supplier-documents/{id}`

- **Route Name**: `procurement.supplier-documents.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@destroyDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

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

### `GET|HEAD /api/v1/procurement/supplier-invoices/{id}/approval`

- **Route Name**: `procurement.invoice-approval.show`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceApprovalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceApprovalResource`
  - `invoice_id`: `(string) $this->id`
  - `approval_status`: `$this->approval_status`
  - `is_payment_blocked`: `$this->isPaymentBlocked()`
  - `cost_center_id`: `$this->cost_center_id`
  - `workflow_instance_id`: `$this->approval_workflow_instance_id`
  - `decided_at`: `$this->approval_decided_at?->toIso8601String()`
  - `steps`: `$instance?->steps->sortBy('tier_level')->map(static fn(WorkflowInstanceStep $step): array => ['id' => (string) $step->id, 'tier_level' => $step->tier_level, 'assigned_role' => $step->assigned_role, 'assigned_user_id' => $step->assigned_user_id, 'status' => $step->status])->values()->all() ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-invoices/{id}/submit-approval`

- **Route Name**: `procurement.invoice-approval.submit`
- **Action**: `Modules\Procurement\Http\Controllers\InvoiceApprovalController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\SubmitInvoiceApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cost_center_id`: `['nullable', 'uuid', Rule::exists('cost_centers', 'id')->where(static fn(Builder $query): Builder => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\InvoiceApprovalResource`
  - `invoice_id`: `(string) $this->id`
  - `approval_status`: `$this->approval_status`
  - `is_payment_blocked`: `$this->isPaymentBlocked()`
  - `cost_center_id`: `$this->cost_center_id`
  - `workflow_instance_id`: `$this->approval_workflow_instance_id`
  - `decided_at`: `$this->approval_decided_at?->toIso8601String()`
  - `steps`: `$instance?->steps->sortBy('tier_level')->map(static fn(WorkflowInstanceStep $step): array => ['id' => (string) $step->id, 'tier_level' => $step->tier_level, 'assigned_role' => $step->assigned_role, 'assigned_user_id' => $step->assigned_user_id, 'status' => $step->status])->values()->all() ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approvals->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/supplier-qualifications/expire`

- **Route Name**: `procurement.supplier-qualifications.expire`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['expired' => $this->qualification->expireQualifications()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->qualification->expireQualifications()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers`

- **Route Name**: `procurement.suppliers.index`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search`
  - `avl_only`
  - `category_id`
  - `sort` (default: `'company_name'`)
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierResource`
  - `id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `company_name`: `$this->company_name`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `status`: `$this->status`
  - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
  - `rating`: `$this->rating`
  - `credit_limit`: `(float) $this->credit_limit`
  - `currency`: `$this->currency`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `is_locked`: `(bool) $this->is_locked`
  - `contact_id`: `$this->contact_id`
  - `qualification_status`: `$this->qualification_status`
  - `qualified_at`: `$this->qualified_at?->toDateString()`
  - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
  - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
  - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
  - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierCategoryResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Supplier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('search'))`
  - Branch: `if ($request->boolean('avl_only'))`
  - Branch: `if ($request->filled('category_id'))`
  - Branch: `if (in_array($column, ['company_name', 'supplier_code', 'created_at', 'rating', 'credit_limit'], true))`
  - Branch: `else (ramo negativo di `in_array($column, ['company_name', 'supplier_code', 'created_at', 'rating', 'credit_limit'], true)`)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/suppliers`

- **Route Name**: `procurement.suppliers.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `supplier_code`
  - `company_name`
  - `vat_number`
  - `fiscal_code`
  - `supplier_category_id`
  - `contact_id`
  - `currency` (default: `'EUR'`)
  - `payment_terms_code`
  - `incoterms`
  - `credit_limit` (default: `0.0`)
  - `rating` (default: `'B'`)
  - `is_approved_vendor`
  - `metadata` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_code`: `['required', 'string', 'max:50', Rule::unique('suppliers', 'supplier_code')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `company_name`: `['required', 'string', 'max:255']`
    - `vat_number`: `['nullable', 'string', 'max:50']`
    - `fiscal_code`: `['nullable', 'string', 'max:50']`
    - `supplier_category_id`: `['nullable', 'uuid', $this->tenantExists('supplier_categories')]`
    - `contact_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`
    - `credit_limit`: `['nullable', 'numeric', 'gte:0']`
    - `rating`: `['nullable', 'string', 'in:A,B,C,D']`
    - `is_approved_vendor`: `['nullable', 'boolean']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierResource`
  - `id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `company_name`: `$this->company_name`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `status`: `$this->status`
  - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
  - `rating`: `$this->rating`
  - `credit_limit`: `(float) $this->credit_limit`
  - `currency`: `$this->currency`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `is_locked`: `(bool) $this->is_locked`
  - `contact_id`: `$this->contact_id`
  - `qualification_status`: `$this->qualification_status`
  - `qualified_at`: `$this->qualified_at?->toDateString()`
  - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
  - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
  - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
  - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierCategoryResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Supplier::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers/{id}/documents`

- **Route Name**: `procurement.suppliers.documents.index`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@documents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierDocumentResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `document_type`: `$this->document_type`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `is_mandatory`: `(bool) $this->is_mandatory`
  - `is_expired`: `$this->isExpired()`
  - `attachment_id`: `$this->attachment_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/suppliers/{id}/documents`

- **Route Name**: `procurement.suppliers.documents.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@storeDocument`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', 'string', 'max:50']`
    - `reference`: `['nullable', 'string', 'max:150']`
    - `issued_at`: `['nullable', 'date_format:Y-m-d']`
    - `expires_at`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issued_at']`
    - `is_mandatory`: `['sometimes', 'boolean']`
    - `attachment_id`: `['nullable', 'uuid', $this->tenantOwns('attachments')]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierDocumentResource`
  - `id`: `(string) $this->id`
  - `supplier_id`: `(string) $this->supplier_id`
  - `document_type`: `$this->document_type`
  - `reference`: `$this->reference`
  - `issued_at`: `$this->issued_at?->toDateString()`
  - `expires_at`: `$this->expires_at?->toDateString()`
  - `is_mandatory`: `(bool) $this->is_mandatory`
  - `is_expired`: `$this->isExpired()`
  - `attachment_id`: `$this->attachment_id`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->qualification->addDocument()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/suppliers/{id}/evaluations`

- **Route Name**: `procurement.suppliers.evaluations.store`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierEvaluationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `evaluation_period_start`
  - `evaluation_period_end`
  - `on_time_delivery_rate`
  - `quality_acceptance_rate`
  - `price_competitiveness_score`
  - `overall_rating` (default: `'A'`)
  - `is_approved_vendor`
  - `comments`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\StoreSupplierEvaluationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `evaluation_period_start`: `['required', 'date']`
    - `evaluation_period_end`: `['required', 'date', 'after_or_equal:evaluation_period_start']`
    - `on_time_delivery_rate`: `['required', 'numeric', 'between:0,100']`
    - `quality_acceptance_rate`: `['required', 'numeric', 'between:0,100']`
    - `price_competitiveness_score`: `['required', 'numeric', 'between:0,100']`
    - `overall_rating`: `['required', 'string', 'in:A,B,C,D']`
    - `is_approved_vendor`: `['required', 'boolean']`
    - `comments`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json($evaluation, 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/suppliers/{id}/evaluations/compute`

- **Route Name**: `procurement.suppliers.evaluations.compute`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@computeEvaluation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $evaluation->id, 'supplier_id' => (string) $evaluation->supplier_id, 'evaluation_period_start' => $request->from(), 'evaluation_period_end' => $request->to(), 'on_time_delivery_rate' => (string) $evaluation->on_time_delivery_rate, 'quality_acceptance_rate' => (string) $evaluation->quality_acceptance_rate, 'price_competitiveness_score' => (string) $evaluation->price_competitiveness_score, 'overall_rating' => $evaluation->overall_rating]], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->performance->evaluate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers/{id}/performance`

- **Route Name**: `procurement.suppliers.performance`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@performance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->performance->metrics(Supplier::query()->findOrFail($id), $request->from(), $request->to())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->performance->metrics()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/procurement/suppliers/{id}/qualification`

- **Route Name**: `procurement.suppliers.qualification`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierQualificationController@updateQualification`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdateSupplierQualificationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `qualification_status`: `['required', 'string', 'in:' . implode(',', SupplierQualificationStatus::values())]`
    - `review_date`: `['nullable', 'date_format:Y-m-d']`
    - `over_receipt_tolerance_percent`: `['nullable', 'decimal:0,2', 'min:0', 'max:100']`
    - `price_tolerance_percent`: `['nullable', 'decimal:0,2', 'min:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierResource`
  - `id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `company_name`: `$this->company_name`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `status`: `$this->status`
  - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
  - `rating`: `$this->rating`
  - `credit_limit`: `(float) $this->credit_limit`
  - `currency`: `$this->currency`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `is_locked`: `(bool) $this->is_locked`
  - `contact_id`: `$this->contact_id`
  - `qualification_status`: `$this->qualification_status`
  - `qualified_at`: `$this->qualified_at?->toDateString()`
  - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
  - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
  - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
  - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierCategoryResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->qualification->setStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers/{id}/scorecard`

- **Route Name**: `procurement.suppliers.scorecard`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierEvaluationController@scorecard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `year` (default: `now(`)
  - `quarter` (default: `now(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierScorecardResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `year`: `$this->year`
  - `quarter`: `$this->quarter`
  - `otif_percentage`: `(float) $this->otif_percentage`
  - `defect_ppm`: `$this->defect_ppm`
  - `cost_savings_amount`: `(float) $this->cost_savings_amount`
  - `compliance_score`: `(float) $this->compliance_score`
  - `risk_level`: `$this->risk_level`
  - `is_avl_active`: `(bool) $this->is_avl_active`
  - `scorecard_data`: `$this->scorecard_data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers/{id}/srm-scorecard`

- **Route Name**: `procurement.suppliers.srm-scorecard`
- **Action**: `Modules\Procurement\Http\Controllers\SrmController@supplierScorecard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ProcurementPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `comments`: `['nullable', 'string', 'max:2000']`
    - `dimension`: `['nullable', 'string', 'in:supplier,category,cost_center']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->ratings->rate($supplier, $request->from(), $request->to())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ratings->rate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/suppliers/{supplier}`

- **Route Name**: `procurement.suppliers.show`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `supplier`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierResource`
  - `id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `company_name`: `$this->company_name`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `status`: `$this->status`
  - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
  - `rating`: `$this->rating`
  - `credit_limit`: `(float) $this->credit_limit`
  - `currency`: `$this->currency`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `is_locked`: `(bool) $this->is_locked`
  - `contact_id`: `$this->contact_id`
  - `qualification_status`: `$this->qualification_status`
  - `qualified_at`: `$this->qualified_at?->toDateString()`
  - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
  - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
  - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
  - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierCategoryResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $supplier`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/procurement/suppliers/{supplier}`

- **Route Name**: `procurement.suppliers.update`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `supplier`
- **Query/Input Estratti**:
  - `suspension_reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\UpdateSupplierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_code`: `['sometimes', 'string', 'max:50']`
    - `company_name`: `['sometimes', 'string', 'max:255']`
    - `vat_number`: `['nullable', 'string', 'max:50']`
    - `fiscal_code`: `['nullable', 'string', 'max:50']`
    - `supplier_category_id`: `['nullable', 'uuid']`
    - `contact_id`: `['nullable', 'uuid']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `payment_terms_code`: `['nullable', 'string', 'max:50']`
    - `incoterms`: `['nullable', Rule::enum(Incoterm::class)]`
    - `credit_limit`: `['nullable', 'numeric', 'gte:0']`
    - `rating`: `['nullable', 'string', 'in:A,B,C,D']`
    - `is_approved_vendor`: `['sometimes', 'boolean']`
    - `status`: `['sometimes', 'string', 'max:50']`
    - `suspension_reason`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `metadata`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\SupplierResource`
  - `id`: `$this->id`
  - `supplier_code`: `$this->supplier_code`
  - `company_name`: `$this->company_name`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `status`: `$this->status`
  - `is_approved_vendor`: `(bool) $this->is_approved_vendor`
  - `rating`: `$this->rating`
  - `credit_limit`: `(float) $this->credit_limit`
  - `currency`: `$this->currency`
  - `payment_terms_code`: `$this->payment_terms_code`
  - `incoterms`: `$this->incoterms`
  - `is_locked`: `(bool) $this->is_locked`
  - `contact_id`: `$this->contact_id`
  - `qualification_status`: `$this->qualification_status`
  - `qualified_at`: `$this->qualified_at?->toDateString()`
  - `qualification_review_date`: `$this->qualification_review_date?->toDateString()`
  - `over_receipt_tolerance_percent`: `$this->over_receipt_tolerance_percent !== null ? (string) $this->over_receipt_tolerance_percent : null`
  - `price_tolerance_percent`: `$this->price_tolerance_percent !== null ? (string) $this->price_tolerance_percent : null`
  - `category`: `new SupplierCategoryResource($this->whenLoaded('category'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Procurement\Http\Resources\SupplierCategoryResource`**:
    - `id`: `$this->id`
    - `code`: `$this->code`
    - `name`: `$this->name`
    - `description`: `$this->description`
    - `is_active`: `(bool) $this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $supplier`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($supplier->wasChanged('status') && in_array($supplier->status, ['suspended', 'blocked'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/procurement/suppliers/{supplier}`

- **Route Name**: `procurement.suppliers.destroy`
- **Action**: `Modules\Procurement\Http\Controllers\SupplierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `supplier`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Supplier deleted successfully'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $supplier`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/procurement/three-way-match`

- **Route Name**: `procurement.three-way-match.index`
- **Action**: `Modules\Procurement\Http\Controllers\ThreeWayMatchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `match_status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Procurement\Http\Resources\ThreeWayMatchLogResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `purchase_receipt_id`: `$this->purchase_receipt_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `match_status`: `$this->match_status`
  - `po_total_amount`: `(float) $this->po_total_amount`
  - `grn_total_amount`: `(float) $this->grn_total_amount`
  - `invoice_total_amount`: `(float) $this->invoice_total_amount`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percentage`: `(float) $this->variance_percentage`
  - `discrepancy_details`: `$this->discrepancy_details`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('match_status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/three-way-match/execute`

- **Route Name**: `procurement.three-way-match.execute`
- **Action**: `Modules\Procurement\Http\Controllers\ThreeWayMatchController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `purchase_order_id`
  - `purchase_receipt_id`
  - `passive_invoice_id`
  - `invoice_total_amount`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ExecuteThreeWayMatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `purchase_order_id`: `['required', 'uuid']`
    - `purchase_receipt_id`: `['required', 'uuid']`
    - `passive_invoice_id`: `['required', 'uuid']`
    - `invoice_total_amount`: `['required', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\ThreeWayMatchLogResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `purchase_receipt_id`: `$this->purchase_receipt_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `match_status`: `$this->match_status`
  - `po_total_amount`: `(float) $this->po_total_amount`
  - `grn_total_amount`: `(float) $this->grn_total_amount`
  - `invoice_total_amount`: `(float) $this->invoice_total_amount`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percentage`: `(float) $this->variance_percentage`
  - `discrepancy_details`: `$this->discrepancy_details`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/procurement/three-way-match/{id}/approve-variance`

- **Route Name**: `procurement.three-way-match.approve-variance`
- **Action**: `Modules\Procurement\Http\Controllers\ProcurementOperationsController@approveVariance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:procurement`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Procurement\Http\Requests\ApproveThreeWayMatchVarianceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Procurement\Http\Resources\ThreeWayMatchLogResource`
  - `id`: `$this->id`
  - `purchase_order_id`: `$this->purchase_order_id`
  - `po_number`: `$this->whenLoaded('purchaseOrder', fn(): ?string => $this->purchaseOrder?->po_number)`
  - `purchase_receipt_id`: `$this->purchase_receipt_id`
  - `passive_invoice_id`: `$this->passive_invoice_id`
  - `match_status`: `$this->match_status`
  - `po_total_amount`: `(float) $this->po_total_amount`
  - `grn_total_amount`: `(float) $this->grn_total_amount`
  - `invoice_total_amount`: `(float) $this->invoice_total_amount`
  - `variance_amount`: `(float) $this->variance_amount`
  - `variance_percentage`: `(float) $this->variance_percentage`
  - `discrepancy_details`: `$this->discrepancy_details`
  - `evaluated_at`: `$this->evaluated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($reason === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

