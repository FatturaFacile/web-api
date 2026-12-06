# Modulo: INVOICING

Totale endpoint: **115**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/blanket-agreements` | `blanket-agreements.index` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements` | `blanket-agreements.store` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/blanket-agreements/{id}` | `blanket-agreements.show` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/blanket-agreements/{id}` | `blanket-agreements.update` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements/{id}/activate` | `blanket-agreements.activate` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements/{id}/call-off` | `blanket-agreements.call-off` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@callOff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements/{id}/close` | `blanket-agreements.close` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements/{id}/renew` | `blanket-agreements.renew` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/blanket-agreements/{id}/suspend` | `blanket-agreements.suspend` | `Modules\Invoicing\Http\Controllers\BlanketAgreementController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/billing-plans` | `invoicing.billing-plans.index` | `Modules\Invoicing\Http\Controllers\BillingPlanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/billing-plans` | `invoicing.billing-plans.store` | `Modules\Invoicing\Http\Controllers\BillingPlanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/billing-plans/run` | `invoicing.billing-plans.run` | `Modules\Invoicing\Http\Controllers\BillingPlanController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/billing-plans/{id}` | `invoicing.billing-plans.show` | `Modules\Invoicing\Http\Controllers\BillingPlanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/billing-plans/{id}/cancel` | `invoicing.billing-plans.cancel` | `Modules\Invoicing\Http\Controllers\BillingPlanController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/billing-plans/{id}/items/{itemId}/invoice` | `invoicing.billing-plans.items.invoice` | `Modules\Invoicing\Http\Controllers\BillingPlanController@invoiceItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/invoicing/commission-settings` | `invoicing.commission-settings.save` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@saveSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/commission-statements` | `invoicing.commission-statements.index` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@statements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/commission-statements` | `invoicing.commission-statements.store` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeStatement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/commission-statements/{id}/approve` | `invoicing.commission-statements.approve` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/commission-statements/{id}/paid` | `invoicing.commission-statements.paid` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/commission-statements/{id}/post` | `invoicing.commission-statements.post` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/commissions/accrue` | `invoicing.commissions.accrue` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@accrue` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/credit-notes` | `invoicing.credit-notes.store` | `Modules\Invoicing\Http\Controllers\CreditNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/credit-notes/{creditNoteId}/apply` | `invoicing.credit-notes.apply` | `Modules\Invoicing\Http\Controllers\CreditNoteController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/customer-credit/holds/{holdId}/release` | `invoicing.customer-credit.release-hold` | `Modules\Invoicing\Http\Controllers\CustomerCreditController@releaseHold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/customer-credit/limit` | `invoicing.customer-credit.update-limit` | `Modules\Invoicing\Http\Controllers\CustomerCreditController@updateLimit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/customer-credit/{customerId}` | `invoicing.customer-credit.show` | `Modules\Invoicing\Http\Controllers\CustomerCreditController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/customer-ledger/{customerId}/aging` | `invoicing.customer-ledger.aging` | `Modules\Invoicing\Http\Controllers\CustomerLedgerController@aging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/customer-ledger/{customerId}/statement` | `invoicing.customer-ledger.statement` | `Modules\Invoicing\Http\Controllers\CustomerLedgerController@statement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/debit-notes` | `invoicing.debit-notes.store` | `Modules\Invoicing\Http\Controllers\DebitNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/declarations-of-intent` | `invoicing.declarations-of-intent.index` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/declarations-of-intent` | `invoicing.declarations-of-intent.store` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/declarations-of-intent/summary` | `invoicing.declarations-of-intent.summary` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/declarations-of-intent/{id}` | `invoicing.declarations-of-intent.show` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/invoicing/declarations-of-intent/{id}` | `invoicing.declarations-of-intent.update` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/invoicing/declarations-of-intent/{id}` | `invoicing.declarations-of-intent.destroy` | `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/delivery-notes` | `invoicing.delivery-notes.index` | `Modules\Invoicing\Http\Controllers\DeliveryNoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/invoicing/delivery-notes` | `invoicing.delivery-notes.store` | `Modules\Invoicing\Http\Controllers\DeliveryNoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create` |
| `GET|HEAD` | `/api/v1/invoicing/delivery-notes/{id}` | `invoicing.delivery-notes.show` | `Modules\Invoicing\Http\Controllers\DeliveryNoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view` |
| `POST` | `/api/v1/invoicing/delivery-notes/{id}/confirm` | `invoicing.delivery-notes.confirm` | `Modules\Invoicing\Http\Controllers\DeliveryNoteController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `POST` | `/api/v1/invoicing/delivery-notes/{id}/dispatch` | `invoicing.delivery-notes.dispatch` | `Modules\Invoicing\Http\Controllers\DeliveryNoteController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing, Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue` |
| `GET|HEAD` | `/api/v1/invoicing/invoices` | `invoicing.invoices.index` | `Modules\Invoicing\Http\Controllers\InvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices` | `invoicing.invoices.store` | `Modules\Invoicing\Http\Controllers\InvoiceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/deferred` | `invoicing.invoices.deferred` | `Modules\Invoicing\Http\Controllers\OrderBillingController@deferred` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/deferred-run` | `invoicing.invoices.deferred-run` | `Modules\Invoicing\Http\Controllers\OrderBillingController@deferredRun` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/from-delivery/{deliveryNoteId}` | `invoicing.invoices.from-delivery` | `Modules\Invoicing\Http\Controllers\InvoiceController@fromDeliveryNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/from-order/{orderId}` | `invoicing.invoices.from-order` | `Modules\Invoicing\Http\Controllers\InvoiceController@fromOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/invoices/{id}` | `invoicing.invoices.show` | `Modules\Invoicing\Http\Controllers\InvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/{id}/approve` | `invoicing.invoices.approve` | `Modules\Invoicing\Http\Controllers\InvoiceController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/invoices/{id}/installments` | `invoicing.invoices.installments` | `Modules\Invoicing\Http\Controllers\SalesReportController@installments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/invoices/{id}/post` | `invoicing.invoices.post` | `Modules\Invoicing\Http\Controllers\InvoiceController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/numbering-series` | `invoicing.numbering-series.index` | `Modules\Invoicing\Http\Controllers\NumberingSeriesController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings` |
| `POST` | `/api/v1/invoicing/numbering-series` | `invoicing.numbering-series.store` | `Modules\Invoicing\Http\Controllers\NumberingSeriesController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings` |
| `GET|HEAD` | `/api/v1/invoicing/numbering-series/document-types` | `invoicing.numbering-series.document-types` | `Modules\Invoicing\Http\Controllers\NumberingSeriesController@documentTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings` |
| `PUT` | `/api/v1/invoicing/numbering-series/{id}` | `invoicing.numbering-series.update` | `Modules\Invoicing\Http\Controllers\NumberingSeriesController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings` |
| `GET|HEAD` | `/api/v1/invoicing/orders` | `invoicing.orders.index` | `Modules\Invoicing\Http\Controllers\SalesOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/orders` | `invoicing.orders.store` | `Modules\Invoicing\Http\Controllers\SalesOrderController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/orders/{id}` | `invoicing.orders.show` | `Modules\Invoicing\Http\Controllers\SalesOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/orders/{id}/approve` | `invoicing.orders.approve` | `Modules\Invoicing\Http\Controllers\SalesOrderController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/orders/{id}/cancel` | `invoicing.orders.cancel` | `Modules\Invoicing\Http\Controllers\SalesOrderController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/orders/{id}/reserve` | `invoicing.orders.reserve` | `Modules\Invoicing\Http\Controllers\SalesOrderController@reserve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/orders/{orderId}/down-payment-invoices` | `invoicing.orders.down-payment-invoices` | `Modules\Invoicing\Http\Controllers\OrderBillingController@downPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/quotes` | `invoicing.quotes.index` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes` | `invoicing.quotes.store` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/quotes/{id}` | `invoicing.quotes.show` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes/{id}/accept` | `invoicing.quotes.accept` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes/{id}/approve` | `invoicing.quotes.approve` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes/{id}/convert` | `invoicing.quotes.convert` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@convert` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes/{id}/reject` | `invoicing.quotes.reject` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/quotes/{id}/submit-for-approval` | `invoicing.quotes.submit-for-approval` | `Modules\Invoicing\Http\Controllers\SalesQuoteController@submitForApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/aging` | `invoicing.receivables.aging` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@aging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/allocations` | `invoicing.receivables.allocations.store` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/allocations/{id}/reverse` | `invoicing.receivables.allocations.reverse` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/credit-check` | `invoicing.receivables.credit-check` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/credit-limits` | `invoicing.receivables.credit-limits.store` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/invoicing/receivables/credit-limits/{id}` | `invoicing.receivables.credit-limits.update` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/invoicing/receivables/credit-limits/{id}` | `invoicing.receivables.credit-limits.destroy` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/credit` | `invoicing.receivables.customers.credit` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/credit-limits` | `invoicing.receivables.customers.credit-limits` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/ledger` | `invoicing.receivables.customers.ledger` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@ledger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/customers/{customerId}/overrides` | `invoicing.receivables.customers.overrides.store` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@grantOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/risk` | `invoicing.receivables.customers.risk` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@risk` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/statement` | `invoicing.receivables.customers.statement` | `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/statement/pdf` | `invoicing.receivables.customers.statement.pdf` | `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/customers/{customerId}/statement/send` | `invoicing.receivables.customers.statement.send` | `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/statement/xlsx` | `invoicing.receivables.customers.statement.xlsx` | `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@xlsx` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/customers/{customerId}/unreconciled-payments` | `invoicing.receivables.customers.unreconciled-payments` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@unreconciledPayments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/dashboard` | `invoicing.receivables.dashboard` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/dso` | `invoicing.receivables.dso` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@dso` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/items` | `invoicing.receivables.items.index` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/items/{id}` | `invoicing.receivables.items.show` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/items/{id}/dispute` | `invoicing.receivables.items.dispute` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@dispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/overrides/{id}/revoke` | `invoicing.receivables.overrides.revoke` | `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@revokeOverride` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/provision` | `invoicing.receivables.provision` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@provision` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/receivables/provision/post` | `invoicing.receivables.provision.post` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@postProvision` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/receivables/provision/postings` | `invoicing.receivables.provision.postings` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@provisionPostings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/invoicing/receivables/provision/rates` | `invoicing.receivables.provision.rates` | `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@saveRates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/reports/receivables-aging` | `invoicing.reports.receivables-aging` | `Modules\Invoicing\Http\Controllers\SalesReportController@receivablesAging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/reports/sales-register` | `invoicing.reports.sales-register` | `Modules\Invoicing\Http\Controllers\SalesReportController@salesRegister` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/sales-targets` | `invoicing.sales-targets.store` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeTarget` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/invoicing/sales-targets/attainment` | `invoicing.sales-targets.attainment` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@attainment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/invoicing/sales-teams` | `invoicing.sales-teams.store` | `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeTeam` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales-orders` | `sales-orders.index` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders` | `sales-orders.store` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/atp-check` | `sales-orders.atp-check` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@atpCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales-orders/backorders` | `sales-orders.backorders` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@backorders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales-orders/{id}` | `sales-orders.show` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/sales-orders/{id}` | `sales-orders.update` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales-orders/{id}` | `sales-orders.destroy` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/cancel` | `sales-orders.cancel` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/confirm` | `sales-orders.confirm` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/create-ddt` | `sales-orders.create-ddt` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@createDdt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/credit-release` | `sales-orders.credit-release` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@creditRelease` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/generate-replenishment` | `sales-orders.generate-replenishment` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@generateReplenishment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales-orders/{id}/reevaluate-atp` | `sales-orders.reevaluate-atp` | `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@reevaluateAtp` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/blanket-agreements`

- **Route Name**: `blanket-agreements.index`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `contact_id`
  - `status`
  - `expiring_within_days`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements`

- **Route Name**: `blanket-agreements.store`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\BlanketAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[Rule::requiredIf($creating), 'uuid', $this->tenantOwns('contacts')]`
    - `agreement_type`: `[Rule::requiredIf($creating), Rule::in(['quantity_based', 'value_based'])]`
    - `valid_from`: `[Rule::requiredIf($creating), 'date']`
    - `valid_to`: `[Rule::requiredIf($creating), 'date', 'after_or_equal:valid_from']`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `pricing_lock_mode`: `['nullable', Rule::in(['fixed_contract_price', 'spot_price_with_discount'])]`
    - `over_release_tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_committed_amount`: `['nullable', 'numeric', 'min:0']`
    - `payment_terms`: `['nullable', 'string', 'max:100']`
    - `incoterms`: `['nullable', 'string', 'max:20']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `[Rule::requiredIf($creating), 'array', 'min:1']`
    - `lines.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.target_quantity`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.tax_rate`: `['required_with:lines', 'numeric', 'min:0', 'max:100']`
    - `lines.*.target_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.delivery_schedule`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'customer'`
- **Service / Action Calls**: `$this->service->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/blanket-agreements/{id}`

- **Route Name**: `blanket-agreements.show`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/blanket-agreements/{id}`

- **Route Name**: `blanket-agreements.update`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\BlanketAgreementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[Rule::requiredIf($creating), 'uuid', $this->tenantOwns('contacts')]`
    - `agreement_type`: `[Rule::requiredIf($creating), Rule::in(['quantity_based', 'value_based'])]`
    - `valid_from`: `[Rule::requiredIf($creating), 'date']`
    - `valid_to`: `[Rule::requiredIf($creating), 'date', 'after_or_equal:valid_from']`
    - `currency_code`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `pricing_lock_mode`: `['nullable', Rule::in(['fixed_contract_price', 'spot_price_with_discount'])]`
    - `over_release_tolerance_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `total_committed_amount`: `['nullable', 'numeric', 'min:0']`
    - `payment_terms`: `['nullable', 'string', 'max:100']`
    - `incoterms`: `['nullable', 'string', 'max:20']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `[Rule::requiredIf($creating), 'array', 'min:1']`
    - `lines.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.unit_of_measure`: `['nullable', 'string', 'max:20']`
    - `lines.*.target_quantity`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `lines.*.tax_rate`: `['required_with:lines', 'numeric', 'min:0', 'max:100']`
    - `lines.*.target_amount`: `['nullable', 'numeric', 'min:0']`
    - `lines.*.delivery_schedule`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements/{id}/activate`

- **Route Name**: `blanket-agreements.activate`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements/{id}/call-off`

- **Route Name**: `blanket-agreements.call-off`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@callOff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CallOffRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.blanket_agreement_line_id`: `['required', 'uuid', $this->tenantExists('blanket_agreement_lines')]`
    - `lines.*.quantity`: `['required_without:lines.*.amount', 'nullable', 'numeric', 'gt:0']`
    - `lines.*.amount`: `['required_without:lines.*.quantity', 'nullable', 'numeric', 'gt:0']`
    - `requested_delivery_date`: `['nullable', 'date']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->service->callOff()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements/{id}/close`

- **Route Name**: `blanket-agreements.close`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements/{id}/renew`

- **Route Name**: `blanket-agreements.renew`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `valid_from`: `['nullable', 'date']`
  - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->renew()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/blanket-agreements/{id}/suspend`

- **Route Name**: `blanket-agreements.suspend`
- **Action**: `Modules\Invoicing\Http\Controllers\BlanketAgreementController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BlanketAgreementResource`
  - `id`: `$this->id`
  - `agreement_number`: `$this->agreement_number`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `currency_code`: `$this->currency_code`
  - `exchange_rate`: `(string) $this->exchange_rate`
  - `agreement_type`: `$this->agreement_type`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `days_to_expiry`: `(int) now()->startOfDay()->diffInDays($this->valid_to, false)`
  - `status`: `$this->status`
  - `total_committed_amount`: `$committed`
  - `total_called_off_amount`: `$calledOff`
  - `remaining_amount`: `bcsub($committed, $calledOff, 4)`
  - `called_off_percentage`: `bccomp($committed, '0', 4) > 0 ? bcmul(bcdiv($calledOff, $committed, 6), '100', 2) : '0.00'`
  - `pricing_lock_mode`: `$this->pricing_lock_mode`
  - `over_release_tolerance_percent`: `(string) $this->over_release_tolerance_percent`
  - `payment_terms`: `$this->payment_terms`
  - `incoterms`: `$this->incoterms`
  - `notes`: `$this->notes`
  - `renewed_from_id`: `$this->renewed_from_id`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(static fn(BlanketAgreementLine $line): array => ['id' => $line->id, 'line_number' => $line->line_number, 'product_id' => $line->product_id, 'description' => $line->description, 'unit_of_measure' => $line->unit_of_measure, 'target_quantity' => (string) $line->target_quantity, 'called_off_quantity' => (string) $line->called_off_quantity, 'delivered_quantity' => (string) $line->delivered_quantity, 'remaining_quantity' => $line->remaining_quantity, 'unit_price' => (string) $line->unit_price, 'discount_percent' => (string) $line->discount_percent, 'tax_rate' => (string) $line->tax_rate, 'target_amount' => (string) $line->target_amount, 'called_off_amount' => (string) $line->called_off_amount, 'delivery_schedule' => $line->delivery_schedule])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->suspend()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/billing-plans`

- **Route Name**: `invoicing.billing-plans.index`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `sales_order_id`
  - `status`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BillingPlanResource`
  - `id`: `$this->id`
  - `schedule_number`: `$this->schedule_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `billed_amount`: `(string) $this->billed_amount`
  - `remaining_amount`: `(string) $this->remaining_amount`
  - `start_date`: `$this->getAttribute('start_date') instanceof \DateTimeInterface ? $this->getAttribute('start_date')->format('Y-m-d') : null`
  - `end_date`: `$this->getAttribute('end_date') instanceof \DateTimeInterface ? $this->getAttribute('end_date')->format('Y-m-d') : null`
  - `next_billing_date`: `$this->getAttribute('next_billing_date') instanceof \DateTimeInterface ? $this->getAttribute('next_billing_date')->format('Y-m-d') : null`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('target_date')->values()->map(static fn(BillingScheduleItem $item): array => ['id' => $item->id, 'name' => $item->milestone_name, 'milestone_id' => $item->milestone_id, 'percentage' => $item->percentage === null ? null : (string) $item->percentage, 'amount' => (string) $item->amount, 'target_date' => $item->getAttribute('target_date') instanceof \DateTimeInterface ? $item->getAttribute('target_date')->format('Y-m-d') : null, 'status' => $item->status, 'invoice_id' => $item->invoice_id, 'invoiced_at' => $item->getAttribute('invoiced_at') instanceof \DateTimeInterface ? $item->getAttribute('invoiced_at')->format(DATE_ATOM) : null])->all())`
  - `created_at`: `$this->getAttribute('created_at') instanceof \DateTimeInterface ? $this->getAttribute('created_at')->format(DATE_ATOM) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/billing-plans`

- **Route Name**: `invoicing.billing-plans.store`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\StoreBillingPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sales_order_id`: `['required', 'uuid', $this->tenantOwns('sales_orders')]`
    - `items`: `['required', 'array', 'min:1', 'max:100']`
    - `items.*.name`: `['required', 'string', 'max:150']`
    - `items.*.percentage`: `['nullable', 'required_without:items.*.amount', 'numeric', 'gt:0', 'max:100']`
    - `items.*.amount`: `['nullable', 'required_without:items.*.percentage', 'numeric', 'decimal:0,2', 'gt:0']`
    - `items.*.target_date`: `['required', 'date']`
    - `items.*.milestone_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BillingPlanResource`
  - `id`: `$this->id`
  - `schedule_number`: `$this->schedule_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `billed_amount`: `(string) $this->billed_amount`
  - `remaining_amount`: `(string) $this->remaining_amount`
  - `start_date`: `$this->getAttribute('start_date') instanceof \DateTimeInterface ? $this->getAttribute('start_date')->format('Y-m-d') : null`
  - `end_date`: `$this->getAttribute('end_date') instanceof \DateTimeInterface ? $this->getAttribute('end_date')->format('Y-m-d') : null`
  - `next_billing_date`: `$this->getAttribute('next_billing_date') instanceof \DateTimeInterface ? $this->getAttribute('next_billing_date')->format('Y-m-d') : null`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('target_date')->values()->map(static fn(BillingScheduleItem $item): array => ['id' => $item->id, 'name' => $item->milestone_name, 'milestone_id' => $item->milestone_id, 'percentage' => $item->percentage === null ? null : (string) $item->percentage, 'amount' => (string) $item->amount, 'target_date' => $item->getAttribute('target_date') instanceof \DateTimeInterface ? $item->getAttribute('target_date')->format('Y-m-d') : null, 'status' => $item->status, 'invoice_id' => $item->invoice_id, 'invoiced_at' => $item->getAttribute('invoiced_at') instanceof \DateTimeInterface ? $item->getAttribute('invoiced_at')->format(DATE_ATOM) : null])->all())`
  - `created_at`: `$this->getAttribute('created_at') instanceof \DateTimeInterface ? $this->getAttribute('created_at')->format(DATE_ATOM) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->createPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/billing-plans/run`

- **Route Name**: `invoicing.billing-plans.run`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\RunBillingPlansRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `up_to_date`: `['required', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->billing->invoiceDuePlanItems()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/billing-plans/{id}`

- **Route Name**: `invoicing.billing-plans.show`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BillingPlanResource`
  - `id`: `$this->id`
  - `schedule_number`: `$this->schedule_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `billed_amount`: `(string) $this->billed_amount`
  - `remaining_amount`: `(string) $this->remaining_amount`
  - `start_date`: `$this->getAttribute('start_date') instanceof \DateTimeInterface ? $this->getAttribute('start_date')->format('Y-m-d') : null`
  - `end_date`: `$this->getAttribute('end_date') instanceof \DateTimeInterface ? $this->getAttribute('end_date')->format('Y-m-d') : null`
  - `next_billing_date`: `$this->getAttribute('next_billing_date') instanceof \DateTimeInterface ? $this->getAttribute('next_billing_date')->format('Y-m-d') : null`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('target_date')->values()->map(static fn(BillingScheduleItem $item): array => ['id' => $item->id, 'name' => $item->milestone_name, 'milestone_id' => $item->milestone_id, 'percentage' => $item->percentage === null ? null : (string) $item->percentage, 'amount' => (string) $item->amount, 'target_date' => $item->getAttribute('target_date') instanceof \DateTimeInterface ? $item->getAttribute('target_date')->format('Y-m-d') : null, 'status' => $item->status, 'invoice_id' => $item->invoice_id, 'invoiced_at' => $item->getAttribute('invoiced_at') instanceof \DateTimeInterface ? $item->getAttribute('invoiced_at')->format(DATE_ATOM) : null])->all())`
  - `created_at`: `$this->getAttribute('created_at') instanceof \DateTimeInterface ? $this->getAttribute('created_at')->format(DATE_ATOM) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/billing-plans/{id}/cancel`

- **Route Name**: `invoicing.billing-plans.cancel`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\BillingPlanResource`
  - `id`: `$this->id`
  - `schedule_number`: `$this->schedule_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `customer_id`: `$this->customer_id`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `billed_amount`: `(string) $this->billed_amount`
  - `remaining_amount`: `(string) $this->remaining_amount`
  - `start_date`: `$this->getAttribute('start_date') instanceof \DateTimeInterface ? $this->getAttribute('start_date')->format('Y-m-d') : null`
  - `end_date`: `$this->getAttribute('end_date') instanceof \DateTimeInterface ? $this->getAttribute('end_date')->format('Y-m-d') : null`
  - `next_billing_date`: `$this->getAttribute('next_billing_date') instanceof \DateTimeInterface ? $this->getAttribute('next_billing_date')->format('Y-m-d') : null`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->sortBy('target_date')->values()->map(static fn(BillingScheduleItem $item): array => ['id' => $item->id, 'name' => $item->milestone_name, 'milestone_id' => $item->milestone_id, 'percentage' => $item->percentage === null ? null : (string) $item->percentage, 'amount' => (string) $item->amount, 'target_date' => $item->getAttribute('target_date') instanceof \DateTimeInterface ? $item->getAttribute('target_date')->format('Y-m-d') : null, 'status' => $item->status, 'invoice_id' => $item->invoice_id, 'invoiced_at' => $item->getAttribute('invoiced_at') instanceof \DateTimeInterface ? $item->getAttribute('invoiced_at')->format(DATE_ATOM) : null])->all())`
  - `created_at`: `$this->getAttribute('created_at') instanceof \DateTimeInterface ? $this->getAttribute('created_at')->format(DATE_ATOM) : null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->billing->cancelPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/billing-plans/{id}/items/{itemId}/invoice`

- **Route Name**: `invoicing.billing-plans.items.invoice`
- **Action**: `Modules\Invoicing\Http\Controllers\BillingPlanController@invoiceItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\InvoiceBillingPlanItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->overrideRules();`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->billing->invoicePlanItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/invoicing/commission-settings`

- **Route Name**: `invoicing.commission-settings.save`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@saveSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SaveCommissionSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_account_id`: `['required', 'uuid', SaveSalesTargetRequest::existsInTenant('chart_of_accounts')]`
    - `payable_account_id`: `['required', 'uuid', SaveSalesTargetRequest::existsInTenant('chart_of_accounts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $settings])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/commission-statements`

- **Route Name**: `invoicing.commission-statements.index`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@statements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $statements])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/commission-statements`

- **Route Name**: `invoicing.commission-statements.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeStatement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CommissionPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `sales_representative_id`: `['sometimes', 'uuid', SaveSalesTargetRequest::existsInTenant('sales_representatives')]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->createStatement()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/commission-statements/{id}/approve`

- **Route Name**: `invoicing.commission-statements.approve`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/commission-statements/{id}/paid`

- **Route Name**: `invoicing.commission-statements.paid`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/commission-statements/{id}/post`

- **Route Name**: `invoicing.commission-statements.post`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->retryPosting()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/commissions/accrue`

- **Route Name**: `invoicing.commissions.accrue`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@accrue`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CommissionPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `sales_representative_id`: `['sometimes', 'uuid', SaveSalesTargetRequest::existsInTenant('sales_representatives')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->commissions->accrue((string) $this->tenantContext->getTenantId(), (string) $request->validated('from'), (string) $request->validated('to'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->accrue()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/credit-notes`

- **Route Name**: `invoicing.credit-notes.store`
- **Action**: `Modules\Invoicing\Http\Controllers\CreditNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\IssueCreditNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `original_invoice_id`: `['required', 'uuid', $this->tenantOwns('invoices')]`
    - `date`: `['nullable', 'date']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/credit-notes/{creditNoteId}/apply`

- **Route Name**: `invoicing.credit-notes.apply`
- **Action**: `Modules\Invoicing\Http\Controllers\CreditNoteController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `creditNoteId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\ApplyCreditNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_invoice_id`: `['required', 'uuid', $this->tenantOwns('invoices')]`
    - `amount`: `['required', 'numeric', 'decimal:0,2', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Credit note applied successfully', 'application_id' => $application->id, 'applied_amount' => $application->applied_amount, 'target_invoice_status' => $targetInvoice->fresh()->payment_status])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/customer-credit/holds/{holdId}/release`

- **Route Name**: `invoicing.customer-credit.release-hold`
- **Action**: `Modules\Invoicing\Http\Controllers\CustomerCreditController@releaseHold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `holdId`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => 'Hold released successfully', 'hold_id' => $released->id, 'status' => $released->status])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageCredit', CustomerCreditProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/customer-credit/limit`

- **Route Name**: `invoicing.customer-credit.update-limit`
- **Action**: `Modules\Invoicing\Http\Controllers\CustomerCreditController@updateLimit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\UpdateCreditLimitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `credit_limit`: `['required', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditProfileResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `credit_limit`: `(float) $this->credit_limit`
  - `used_credit`: `(float) $this->used_credit`
  - `pending_orders_amount`: `(float) $this->pending_orders_amount`
  - `total_exposure`: `(float) $this->total_exposure`
  - `overdue_amount`: `(float) $this->overdue_amount`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `credit_status`: `$this->credit_status`
  - `risk_rating`: `$this->risk_rating`
  - `is_credit_hold`: `(bool) $this->is_credit_hold`
  - `hold_reason`: `$this->hold_reason`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toISOString()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageCredit', CustomerCreditProfile::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/customer-credit/{customerId}`

- **Route Name**: `invoicing.customer-credit.show`
- **Action**: `Modules\Invoicing\Http\Controllers\CustomerCreditController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditProfileResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `credit_limit`: `(float) $this->credit_limit`
  - `used_credit`: `(float) $this->used_credit`
  - `pending_orders_amount`: `(float) $this->pending_orders_amount`
  - `total_exposure`: `(float) $this->total_exposure`
  - `overdue_amount`: `(float) $this->overdue_amount`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `credit_status`: `$this->credit_status`
  - `risk_rating`: `$this->risk_rating`
  - `is_credit_hold`: `(bool) $this->is_credit_hold`
  - `hold_reason`: `$this->hold_reason`
  - `last_evaluated_at`: `$this->last_evaluated_at?->toISOString()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/customer-ledger/{customerId}/aging`

- **Route Name**: `invoicing.customer-ledger.aging`
- **Action**: `Modules\Invoicing\Http\Controllers\CustomerLedgerController@aging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['customer_id' => $customerId, 'tenant_id' => $tenantId, 'aging_buckets' => $aging])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/customer-ledger/{customerId}/statement`

- **Route Name**: `invoicing.customer-ledger.statement`
- **Action**: `Modules\Invoicing\Http\Controllers\CustomerLedgerController@statement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `50`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerLedgerEntryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `entry_number`: `$this->entry_number`
  - `entry_date`: `$this->entry_date?->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `entry_type`: `$this->entry_type`
  - `document_reference`: `$this->document_reference`
  - `debit_amount`: `(float) $this->debit_amount`
  - `credit_amount`: `(float) $this->credit_amount`
  - `balance_after`: `(float) $this->balance_after`
  - `cleared_amount`: `(float) $this->cleared_amount`
  - `outstanding_amount`: `(float) $this->outstanding_amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `cleared_at`: `$this->cleared_at?->toISOString()`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/debit-notes`

- **Route Name**: `invoicing.debit-notes.store`
- **Action**: `Modules\Invoicing\Http\Controllers\DebitNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\IssueDebitNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `original_invoice_id`: `['required', 'uuid', $this->tenantOwns('invoices')]`
    - `date`: `['nullable', 'date']`
    - `due_date`: `$this->filled('date') ? ['nullable', 'date', 'after_or_equal:date'] : ['nullable', 'date']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required', 'string', 'max:1000']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `items.*.unit_price`: `['required', 'numeric', 'gt:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'lt:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/declarations-of-intent`

- **Route Name**: `invoicing.declarations-of-intent.index`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`
  - `direction`
  - `year`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\DeclarationOfIntentResource`
  - `id`: `(string) $this->id`
  - `contact_id`: `(string) $this->contact_id`
  - `direction`: `$this->direction`
  - `protocol_number`: `$this->protocol_number`
  - `receipt_date`: `$this->receipt_date?->toDateString()`
  - `year`: `$this->year`
  - `plafond_amount`: `(string) $this->plafond_amount`
  - `consumed_amount`: `(string) $this->consumed_amount`
  - `residual_amount`: `$this->residualAmount()`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/declarations-of-intent`

- **Route Name**: `invoicing.declarations-of-intent.store`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SaveDeclarationOfIntentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `direction`: `['nullable', Rule::in([DeclarationOfIntent::RECEIVED, DeclarationOfIntent::ISSUED])]`
    - `protocol_number`: `['required', 'string', 'regex:/^\d{17}[-\/]\d{6}$/', Rule::unique('declarations_of_intent', 'protocol_number')->where(fn($query) => $query->where('tenant_id', $tenantId)->where('direction', $this->input('direction', DeclarationOfIntent::RECEIVED)))->ignore($id)]`
    - `receipt_date`: `['required', 'date']`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `plafond_amount`: `['required', 'numeric', 'gt:0']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['required', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\DeclarationOfIntentResource`
  - `id`: `(string) $this->id`
  - `contact_id`: `(string) $this->contact_id`
  - `direction`: `$this->direction`
  - `protocol_number`: `$this->protocol_number`
  - `receipt_date`: `$this->receipt_date?->toDateString()`
  - `year`: `$this->year`
  - `plafond_amount`: `(string) $this->plafond_amount`
  - `consumed_amount`: `(string) $this->consumed_amount`
  - `residual_amount`: `$this->residualAmount()`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/declarations-of-intent/summary`

- **Route Name**: `invoicing.declarations-of-intent.summary`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2000', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->declarations->annualSummary((string) $this->tenantContext->getTenantId(), (int) $validated['year'])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->declarations->annualSummary()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/declarations-of-intent/{id}`

- **Route Name**: `invoicing.declarations-of-intent.show`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\DeclarationOfIntentResource`
  - `id`: `(string) $this->id`
  - `contact_id`: `(string) $this->contact_id`
  - `direction`: `$this->direction`
  - `protocol_number`: `$this->protocol_number`
  - `receipt_date`: `$this->receipt_date?->toDateString()`
  - `year`: `$this->year`
  - `plafond_amount`: `(string) $this->plafond_amount`
  - `consumed_amount`: `(string) $this->consumed_amount`
  - `residual_amount`: `$this->residualAmount()`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/invoicing/declarations-of-intent/{id}`

- **Route Name**: `invoicing.declarations-of-intent.update`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SaveDeclarationOfIntentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `direction`: `['nullable', Rule::in([DeclarationOfIntent::RECEIVED, DeclarationOfIntent::ISSUED])]`
    - `protocol_number`: `['required', 'string', 'regex:/^\d{17}[-\/]\d{6}$/', Rule::unique('declarations_of_intent', 'protocol_number')->where(fn($query) => $query->where('tenant_id', $tenantId)->where('direction', $this->input('direction', DeclarationOfIntent::RECEIVED)))->ignore($id)]`
    - `receipt_date`: `['required', 'date']`
    - `year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `plafond_amount`: `['required', 'numeric', 'gt:0']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['required', 'date', 'after_or_equal:valid_from']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\DeclarationOfIntentResource`
  - `id`: `(string) $this->id`
  - `contact_id`: `(string) $this->contact_id`
  - `direction`: `$this->direction`
  - `protocol_number`: `$this->protocol_number`
  - `receipt_date`: `$this->receipt_date?->toDateString()`
  - `year`: `$this->year`
  - `plafond_amount`: `(string) $this->plafond_amount`
  - `consumed_amount`: `(string) $this->consumed_amount`
  - `residual_amount`: `$this->residualAmount()`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (Decimal::compare((string) $request->validated('plafond_amount'), (string) $declaration->consumed_amount) < 0)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/invoicing/declarations-of-intent/{id}`

- **Route Name**: `invoicing.declarations-of-intent.destroy`
- **Action**: `Modules\Invoicing\Http\Controllers\DeclarationOfIntentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (Decimal::isPositive((string) $declaration->consumed_amount))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/delivery-notes`

- **Route Name**: `invoicing.delivery-notes.index`
- **Action**: `Modules\Invoicing\Http\Controllers\DeliveryNoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `shipping_status`
  - `sales_order_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('shipping_status'))`
  - Branch: `if ($request->has('sales_order_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/delivery-notes`

- **Route Name**: `invoicing.delivery-notes.store`
- **Action**: `Modules\Invoicing\Http\Controllers\DeliveryNoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.create`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateDeliveryNoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sales_order_id`: `['required', 'uuid', $this->tenantOwns('sales_orders')]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantOwns('warehouses')]`
    - `date`: `['nullable', 'date']`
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
    - `shipping_address`: `['nullable', 'string']`
    - `courier`: `['nullable', 'string', 'max:255']`
    - `tracking_number`: `['nullable', 'string', 'max:100']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.sales_order_item_id`: `['required', 'uuid']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001', 'decimal:0,4']`
    - `items.*.batch_number`: `['nullable', 'string', 'max:100']`
    - `items.*.serial_number`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/delivery-notes/{id}`

- **Route Name**: `invoicing.delivery-notes.show`
- **Action**: `Modules\Invoicing\Http\Controllers\DeliveryNoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.view`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/delivery-notes/{id}/confirm`

- **Route Name**: `invoicing.delivery-notes.confirm`
- **Action**: `Modules\Invoicing\Http\Controllers\DeliveryNoteController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/delivery-notes/{id}/dispatch`

- **Route Name**: `invoicing.delivery-notes.dispatch`
- **Action**: `Modules\Invoicing\Http\Controllers\DeliveryNoteController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`, `Modules\Logistics\Http\Middleware\EnsureLogisticsPermission:delivery_notes.issue`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/invoices`

- **Route Name**: `invoicing.invoices.index`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `payment_status`
  - `contact_id`
  - `invoice_type`
  - `document_kind`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('payment_status'))`
  - Branch: `if ($request->has('contact_id'))`
  - Branch: `if ($request->has('invoice_type'))`
  - Branch: `match ($request->query('document_kind')) => 'proforma'`
  - Branch: `match ($request->query('document_kind')) => 'credit_note'`
  - Branch: `match ($request->query('document_kind')) => 'self_invoice'`
  - Branch: `match ($request->query('document_kind')) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices`

- **Route Name**: `invoicing.invoices.store`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', $this->tenantExists('contacts')]`
    - `invoice_type`: `['nullable', 'string', 'in:standard,credit_note,proforma']`
    - `date`: `['nullable', 'date']`
    - `due_date`: `$this->filled('date') ? ['nullable', 'date', 'after_or_equal:date'] : ['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'min:0.000001']`
    - `jurisdiction`: `['nullable', 'string', 'in:IT,CH']`
    - `split_payment`: `['nullable', 'boolean']`
    - `reverse_charge`: `['nullable', 'boolean']`
    - `payment_method`: `['nullable', 'string', 'max:4']`
    - `payment_terms`: `['nullable', 'string', 'max:4']`
    - `bank_name`: `['nullable', 'string']`
    - `bank_iban`: `['nullable', 'string', 'max:34']`
    - `sales_order_id`: `['nullable', 'uuid', $this->tenantOwns('sales_orders')]`
    - `delivery_note_id`: `['nullable', 'uuid', $this->tenantOwns('delivery_notes')]`
    - `project_id`: `['nullable', 'uuid', $this->tenantOwns('projects')]`
    - `project_milestone_id`: `['nullable', 'uuid']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.sales_order_item_id`: `['nullable', 'uuid', $this->tenantOwns('sales_order_items')]`
    - `items.*.delivery_note_item_id`: `['nullable', 'uuid', $this->tenantOwns('delivery_note_items')]`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.revenue_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `items.*.tax_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `items.*.uom`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/deferred`

- **Route Name**: `invoicing.invoices.deferred`
- **Action**: `Modules\Invoicing\Http\Controllers\OrderBillingController@deferred`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\IssueDeferredInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delivery_note_ids`: `['required', 'array', 'min:1', 'max:200']`
    - `delivery_note_ids.*`: `['required', 'uuid', 'distinct', $this->tenantOwns('delivery_notes')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->billing->issueDeferredInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/deferred-run`

- **Route Name**: `invoicing.invoices.deferred-run`
- **Action**: `Modules\Invoicing\Http\Controllers\OrderBillingController@deferredRun`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\RunDeferredInvoicingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `up_to_date`: `['required', 'date']`
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `date`: `['nullable', 'date', 'after_or_equal:up_to_date']`
    - `due_date`: `['nullable', 'date', 'after_or_equal:up_to_date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->billing->runDeferredInvoicing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/from-delivery/{deliveryNoteId}`

- **Route Name**: `invoicing.invoices.from-delivery`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@fromDeliveryNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `deliveryNoteId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateInvoiceFromSourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'min:1']`
    - `lines.*.sales_order_item_id`: `['required_with:lines', 'uuid', $this->tenantOwns('sales_order_items')]`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/from-order/{orderId}`

- **Route Name**: `invoicing.invoices.from-order`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@fromOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateInvoiceFromSourceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['sometimes', 'array', 'min:1']`
    - `lines.*.sales_order_item_id`: `['required_with:lines', 'uuid', $this->tenantOwns('sales_order_items')]`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/invoices/{id}`

- **Route Name**: `invoicing.invoices.show`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/{id}/approve`

- **Route Name**: `invoicing.invoices.approve`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/invoices/{id}/installments`

- **Route Name**: `invoicing.invoices.installments`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesReportController@installments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['invoice_id' => (string) $invoice->id, 'currency' => (string) $invoice->currency, 'installments' => $installments->scheduleOf($invoice)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/invoices/{id}/post`

- **Route Name**: `invoicing.invoices.post`
- **Action**: `Modules\Invoicing\Http\Controllers\InvoiceController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/numbering-series`

- **Route Name**: `invoicing.numbering-series.index`
- **Action**: `Modules\Invoicing\Http\Controllers\NumberingSeriesController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\NumberingSeriesIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['nullable', 'string', 'max:50']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2100']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\NumberingSeriesResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix`: `$this->prefix`
  - `padding`: `$this->padding`
  - `last_number`: `$this->last_number`
  - `next_number`: `$this->last_number + 1`
  - `next_document_number`: `DocumentNumberingService::format($this->prefix, $this->fiscal_year, $this->last_number + 1, $this->padding)`
  - `in_use`: `$this->last_number > 0`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->series->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/numbering-series`

- **Route Name**: `invoicing.numbering-series.store`
- **Action**: `Modules\Invoicing\Http\Controllers\NumberingSeriesController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\StoreNumberingSeriesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', 'string', Rule::in(DocumentNumberingService::documentTypes())]`
    - `fiscal_year`: `['required', 'integer', 'min:2000', 'max:2100']`
    - `prefix`: `['nullable', 'string', 'regex:' . self::PrefixPattern]`
    - `padding`: `['nullable', 'integer', 'min:1', 'max:10']`
    - `next_number`: `['nullable', 'integer', 'min:1', 'max:999999999']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\NumberingSeriesResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix`: `$this->prefix`
  - `padding`: `$this->padding`
  - `last_number`: `$this->last_number`
  - `next_number`: `$this->last_number + 1`
  - `next_document_number`: `DocumentNumberingService::format($this->prefix, $this->fiscal_year, $this->last_number + 1, $this->padding)`
  - `in_use`: `$this->last_number > 0`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->series->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/numbering-series/document-types`

- **Route Name**: `invoicing.numbering-series.document-types`
- **Action**: `Modules\Invoicing\Http\Controllers\NumberingSeriesController@documentTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(string $type): array => ['document_type' => $type, 'default_prefix' => DocumentNumberingService::defaultPrefix($type)], DocumentNumberingService::documentTypes()), __('numbering_series.messages.types_listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/invoicing/numbering-series/{id}`

- **Route Name**: `invoicing.numbering-series.update`
- **Action**: `Modules\Invoicing\Http\Controllers\NumberingSeriesController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing_settings`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\UpdateNumberingSeriesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `prefix`: `['sometimes', 'string', 'regex:' . StoreNumberingSeriesRequest::PrefixPattern]`
    - `padding`: `['sometimes', 'integer', 'min:1', 'max:10']`
    - `next_number`: `['sometimes', 'integer', 'min:1', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\NumberingSeriesResource`
  - `id`: `$this->id`
  - `document_type`: `$this->document_type`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix`: `$this->prefix`
  - `padding`: `$this->padding`
  - `last_number`: `$this->last_number`
  - `next_number`: `$this->last_number + 1`
  - `next_document_number`: `DocumentNumberingService::format($this->prefix, $this->fiscal_year, $this->last_number + 1, $this->padding)`
  - `in_use`: `$this->last_number > 0`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->series->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/orders`

- **Route Name**: `invoicing.orders.index`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `credit_status`
  - `contact_id`
  - `sales_rep_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('credit_status'))`
  - Branch: `if ($request->has('contact_id'))`
  - Branch: `if ($request->has('sales_rep_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/orders`

- **Route Name**: `invoicing.orders.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateSalesOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `quote_id`: `['nullable', 'uuid', $this->tenantOwns('quotes')]`
    - `customer_agreement_id`: `['nullable', 'uuid', $this->tenantOwns('customer_agreements')]`
    - `price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `discount_policy_id`: `['nullable', 'uuid', $this->tenantOwns('discount_policies')]`
    - `sales_rep_id`: `['nullable', 'uuid', Rule::exists('sales_representatives', 'id')->where(fn($query) => $query->where('tenant_id', $tenantId)->orWhereNull('tenant_id'))]`
    - `date`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms`: `['nullable', 'string', 'max:50']`
    - `shipping_method`: `['nullable', 'string', 'max:50']`
    - `incoterm`: `['nullable', Rule::enum(Incoterm::class)]`
    - `incoterm_place`: `['nullable', 'string', 'max:100']`
    - `shipping_address`: `['nullable', 'string']`
    - `billing_address`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string']`
    - `auto_submit`: `['nullable', 'boolean']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.uom`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/orders/{id}`

- **Route Name**: `invoicing.orders.show`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/orders/{id}/approve`

- **Route Name**: `invoicing.orders.approve`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $order`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/orders/{id}/cancel`

- **Route Name**: `invoicing.orders.cancel`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason` (default: `'Cancelled by user'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/orders/{id}/reserve`

- **Route Name**: `invoicing.orders.reserve`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderController@reserve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/orders/{orderId}/down-payment-invoices`

- **Route Name**: `invoicing.orders.down-payment-invoices`
- **Action**: `Modules\Invoicing\Http\Controllers\OrderBillingController@downPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `orderId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\IssueDownPaymentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `percentage`: `['nullable', 'required_without:amount', 'prohibits:amount', 'numeric', 'gt:0', 'max:100']`
    - `amount`: `['nullable', 'required_without:percentage', 'numeric', 'decimal:0,2', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesInvoiceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `invoice_number`: `$this->invoice_number`
  - `invoice_type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `exchange_rate`: `(float) $this->exchange_rate`
  - `exchange_rate_source`: `$this->exchange_rate_source`
  - `exchange_rate_date`: `$this->getAttribute('exchange_rate_date') instanceof \DateTimeInterface ? $this->getAttribute('exchange_rate_date')->format('Y-m-d') : null`
  - `payment_term_id`: `$this->payment_term_id`
  - `is_deposit`: `(bool) $this->is_deposit`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `receivable_amount`: `(float) $this->receivable_amount`
  - `total_paid`: `(float) $this->total_paid`
  - `outstanding_balance`: `(float) $this->outstanding_balance`
  - `payment_status`: `$this->payment_status`
  - `jurisdiction`: `$this->jurisdiction`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `sales_order_id`: `$this->sales_order_id`
  - `delivery_note_id`: `$this->delivery_note_id`
  - `related_invoice_id`: `$this->related_invoice_id`
  - `project_id`: `$this->project_id`
  - `project_milestone_id`: `$this->project_milestone_id`
  - `posted_at`: `$this->posted_at?->toISOString()`
  - `posted_by`: `$this->posted_by`
  - `items`: `$this->whenLoaded('items')`
  - `__spread_34__`: `$this->italianFiscalFields()`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->billing->issueDownPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/quotes`

- **Route Name**: `invoicing.quotes.index`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `status`
  - `contact_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->has('status'))`
  - Branch: `if ($request->has('contact_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes`

- **Route Name**: `invoicing.quotes.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateSalesQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `date`: `['nullable', 'date']`
    - `valid_until`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `price_list_id`: `['nullable', 'uuid', $this->tenantExists('price_lists')]`
    - `discount_policy_id`: `['nullable', 'uuid', $this->tenantOwns('discount_policies')]`
    - `payment_terms`: `['nullable', 'string', 'max:50']`
    - `shipping_terms`: `['nullable', 'string', 'max:50']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.uom`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/quotes/{id}`

- **Route Name**: `invoicing.quotes.show`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes/{id}/accept`

- **Route Name**: `invoicing.quotes.accept`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes/{id}/approve`

- **Route Name**: `invoicing.quotes.approve`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $quote`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes/{id}/convert`

- **Route Name**: `invoicing.quotes.convert`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@convert`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesOrderResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_id`: `$this->quote_id`
  - `order_number`: `$this->order_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `credit_status`: `$this->credit_status`
  - `credit_hold_reason`: `$this->credit_hold_reason`
  - `inventory_status`: `$this->inventory_status`
  - `fulfillment_status`: `$this->fulfillment_status`
  - `billing_status`: `$this->billing_status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_method`: `$this->shipping_method`
  - `incoterm`: `$this->incoterm`
  - `incoterm_place`: `$this->incoterm_place`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `holds`: `$this->whenLoaded('holds')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes/{id}/reject`

- **Route Name**: `invoicing.quotes.reject`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\RejectSalesQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approve', $quote`
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/quotes/{id}/submit-for-approval`

- **Route Name**: `invoicing.quotes.submit-for-approval`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesQuoteController@submitForApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesQuoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date?->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal`: `(float) $this->subtotal`
  - `discount_amount`: `(float) $this->discount_amount`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `payment_terms`: `$this->payment_terms`
  - `shipping_terms`: `$this->shipping_terms`
  - `revision_number`: `$this->revision_number`
  - `notes`: `$this->notes`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/aging`

- **Route Name**: `invoicing.receivables.aging`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@aging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $aging->aging($this->tenantId(), $this->today($request), $validated['customer_id'] ?? null, $validated['currency'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/allocations`

- **Route Name**: `invoicing.receivables.allocations.store`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\AllocateReceivablesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `allocations`: `['required', 'array', 'min:1', 'max:100']`
    - `allocations.*.receivable_item_id`: `['required', 'uuid', $this->tenantOwns('receivable_items')]`
    - `allocations.*.type`: `['required', Rule::in(ReceivableAllocation::Types)]`
    - `allocations.*.amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999', 'decimal:0,2']`
    - `allocations.*.value_date`: `['required', 'date']`
    - `allocations.*.source_id`: `['nullable', 'uuid']`
    - `allocations.*.reference`: `['nullable', 'string', 'max:100']`
    - `allocations.*.notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`
  - `id`: `$this->id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `source_type`: `$this->source_type`
  - `origin`: `$this->origin`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `amount`: `(string) $this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `notes`: `$this->notes`
  - `allocated_by`: `$this->allocated_by`
  - `reversed_at`: `$this->reversed_at?->toISOString()`
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableItemResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `sequence`: `(int) $this->sequence`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `currency`: `$this->currency`
  - `original_amount`: `(string) $this->original_amount`
  - `open_amount`: `(string) $this->open_amount`
  - `settled_amount`: `bcsub((string) $this->original_amount, (string) $this->open_amount, 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `status`: `$this->effectiveStatus($today)`
  - `stored_status`: `$this->status`
  - `days_past_due`: `$this->daysPastDue($today)`
  - `dispute_reason`: `$this->dispute_reason`
  - `allocations`: `ReceivableAllocationResource::collection($this->whenLoaded('allocations'))`
  - **Nested Resource `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`**:
    - `id`: `$this->id`
    - `receivable_item_id`: `$this->receivable_item_id`
    - `source_type`: `$this->source_type`
    - `origin`: `$this->origin`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `amount`: `(string) $this->amount`
    - `value_date`: `$this->value_date->toDateString()`
    - `notes`: `$this->notes`
    - `allocated_by`: `$this->allocated_by`
    - `reversed_at`: `$this->reversed_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($cacheKey !== null && Cache::has($cacheKey))`
  - Branch: `if ($cacheKey !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/allocations/{id}/reverse`

- **Route Name**: `invoicing.receivables.allocations.reverse`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`
  - `id`: `$this->id`
  - `receivable_item_id`: `$this->receivable_item_id`
  - `source_type`: `$this->source_type`
  - `origin`: `$this->origin`
  - `source_id`: `$this->source_id`
  - `source_reference`: `$this->source_reference`
  - `amount`: `(string) $this->amount`
  - `value_date`: `$this->value_date->toDateString()`
  - `notes`: `$this->notes`
  - `allocated_by`: `$this->allocated_by`
  - `reversed_at`: `$this->reversed_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/credit-check`

- **Route Name**: `invoicing.receivables.credit-check`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $decision->toArray()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/credit-limits`

- **Route Name**: `invoicing.receivables.credit-limits.store`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\StoreCustomerCreditLimitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['required', 'string', 'size:3']`
    - `granted_limit`: `['required', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `insured_limit`: `['nullable', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `insurer_name`: `['nullable', 'string', 'max:150']`
    - `policy_number`: `['nullable', 'string', 'max:100']`
    - `coverage_percentage`: `['nullable', 'numeric', 'between:0,100']`
    - `max_overdue_days`: `['nullable', 'integer', 'min:0', 'max:3650']`
    - `overdue_tolerance_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `reaction_policy`: `['required', Rule::in(CustomerCreditLimit::Reactions)]`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditLimitResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `currency`: `$this->currency`
  - `granted_limit`: `(string) $this->granted_limit`
  - `insured_limit`: `(string) $this->insured_limit`
  - `insured_cover`: `$this->insuredCover()`
  - `insurer_name`: `$this->insurer_name`
  - `policy_number`: `$this->policy_number`
  - `coverage_percentage`: `(string) $this->coverage_percentage`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `overdue_tolerance_amount`: `(string) $this->overdue_tolerance_amount`
  - `reaction_policy`: `$this->reaction_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/invoicing/receivables/credit-limits/{id}`

- **Route Name**: `invoicing.receivables.credit-limits.update`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\UpdateCustomerCreditLimitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `granted_limit`: `['sometimes', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `insured_limit`: `['sometimes', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `insurer_name`: `['sometimes', 'nullable', 'string', 'max:150']`
    - `policy_number`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `coverage_percentage`: `['sometimes', 'numeric', 'between:0,100']`
    - `max_overdue_days`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:3650']`
    - `overdue_tolerance_amount`: `['sometimes', 'numeric', 'min:0', 'max:9999999999999', 'decimal:0,2']`
    - `reaction_policy`: `['sometimes', Rule::in(CustomerCreditLimit::Reactions)]`
    - `valid_from`: `['sometimes', 'date']`
    - `valid_to`: `['sometimes', 'nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['sometimes', 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditLimitResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `currency`: `$this->currency`
  - `granted_limit`: `(string) $this->granted_limit`
  - `insured_limit`: `(string) $this->insured_limit`
  - `insured_cover`: `$this->insuredCover()`
  - `insurer_name`: `$this->insurer_name`
  - `policy_number`: `$this->policy_number`
  - `coverage_percentage`: `(string) $this->coverage_percentage`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `overdue_tolerance_amount`: `(string) $this->overdue_tolerance_amount`
  - `reaction_policy`: `$this->reaction_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/invoicing/receivables/credit-limits/{id}`

- **Route Name**: `invoicing.receivables.credit-limits.destroy`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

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

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/credit`

- **Route Name**: `invoicing.receivables.customers.credit`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditOverrideResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `authorized_by`: `$this->authorized_by`
  - `expires_at`: `$this->expires_at?->toISOString()`
  - `revoked_at`: `$this->revoked_at?->toISOString()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toISOString()`
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditLimitResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `currency`: `$this->currency`
  - `granted_limit`: `(string) $this->granted_limit`
  - `insured_limit`: `(string) $this->insured_limit`
  - `insured_cover`: `$this->insuredCover()`
  - `insurer_name`: `$this->insurer_name`
  - `policy_number`: `$this->policy_number`
  - `coverage_percentage`: `(string) $this->coverage_percentage`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `overdue_tolerance_amount`: `(string) $this->overdue_tolerance_amount`
  - `reaction_policy`: `$this->reaction_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/credit-limits`

- **Route Name**: `invoicing.receivables.customers.credit-limits`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditLimitResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `currency`: `$this->currency`
  - `granted_limit`: `(string) $this->granted_limit`
  - `insured_limit`: `(string) $this->insured_limit`
  - `insured_cover`: `$this->insuredCover()`
  - `insurer_name`: `$this->insurer_name`
  - `policy_number`: `$this->policy_number`
  - `coverage_percentage`: `(string) $this->coverage_percentage`
  - `max_overdue_days`: `$this->max_overdue_days`
  - `overdue_tolerance_amount`: `(string) $this->overdue_tolerance_amount`
  - `reaction_policy`: `$this->reaction_policy`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/ledger`

- **Route Name**: `invoicing.receivables.customers.ledger`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@ledger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $items->ledger($this->tenantId(), $customerId, $request->validated())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/customers/{customerId}/overrides`

- **Route Name**: `invoicing.receivables.customers.overrides.store`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@grantOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\GrantCreditOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scope`: `['required', Rule::in(CustomerCreditOverride::Scopes)]`
    - `reason`: `['required', 'string', 'min:5', 'max:2000']`
    - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditOverrideResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `authorized_by`: `$this->authorized_by`
  - `expires_at`: `$this->expires_at?->toISOString()`
  - `revoked_at`: `$this->revoked_at?->toISOString()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/risk`

- **Route Name**: `invoicing.receivables.customers.risk`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@risk`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $risk->assess($this->tenantId(), $customerId, $this->today($request))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/statement`

- **Route Name**: `invoicing.receivables.customers.statement`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->build($customerId, $request, $statements)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/statement/pdf`

- **Route Name**: `invoicing.receivables.customers.statement.pdf`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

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

### `POST /api/v1/invoicing/receivables/customers/{customerId}/statement/send`

- **Route Name**: `invoicing.receivables.customers.statement.send`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\SendCustomerStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from']`
    - `recipient`: `['nullable', 'email:rfc', 'max:255']`
    - `locale`: `['nullable', Rule::in(['it', 'de', 'fr', 'en'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => ['id' => (string) $dispatch->id, 'status' => 'queued', 'recipient' => (string) $recipient]], 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `SendCustomerStatementJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (empty($recipient))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/statement/xlsx`

- **Route Name**: `invoicing.receivables.customers.statement.xlsx`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CustomerStatementController@xlsx`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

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

### `GET|HEAD /api/v1/invoicing/receivables/customers/{customerId}/unreconciled-payments`

- **Route Name**: `invoicing.receivables.customers.unreconciled-payments`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@unreconciledPayments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $reconciliation->unreconciledPayments($this->tenantId(), $customerId)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/dashboard`

- **Route Name**: `invoicing.receivables.dashboard`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $dashboard->summary($this->tenantId(), $this->today($request), $request->validated('currency'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/dso`

- **Route Name**: `invoicing.receivables.dso`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@dso`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $dso->calculate($this->tenantId(), $this->today($request), $validated['customer_id'] ?? null, (int) ($validated['period_days'] ?? DsoService::DefaultPeriodDays), $validated['currency'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/items`

- **Route Name**: `invoicing.receivables.items.index`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableItemResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `sequence`: `(int) $this->sequence`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `currency`: `$this->currency`
  - `original_amount`: `(string) $this->original_amount`
  - `open_amount`: `(string) $this->open_amount`
  - `settled_amount`: `bcsub((string) $this->original_amount, (string) $this->open_amount, 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `status`: `$this->effectiveStatus($today)`
  - `stored_status`: `$this->status`
  - `days_past_due`: `$this->daysPastDue($today)`
  - `dispute_reason`: `$this->dispute_reason`
  - `allocations`: `ReceivableAllocationResource::collection($this->whenLoaded('allocations'))`
  - **Nested Resource `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`**:
    - `id`: `$this->id`
    - `receivable_item_id`: `$this->receivable_item_id`
    - `source_type`: `$this->source_type`
    - `origin`: `$this->origin`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `amount`: `(string) $this->amount`
    - `value_date`: `$this->value_date->toDateString()`
    - `notes`: `$this->notes`
    - `allocated_by`: `$this->allocated_by`
    - `reversed_at`: `$this->reversed_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/items/{id}`

- **Route Name**: `invoicing.receivables.items.show`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableItemResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `sequence`: `(int) $this->sequence`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `currency`: `$this->currency`
  - `original_amount`: `(string) $this->original_amount`
  - `open_amount`: `(string) $this->open_amount`
  - `settled_amount`: `bcsub((string) $this->original_amount, (string) $this->open_amount, 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `status`: `$this->effectiveStatus($today)`
  - `stored_status`: `$this->status`
  - `days_past_due`: `$this->daysPastDue($today)`
  - `dispute_reason`: `$this->dispute_reason`
  - `allocations`: `ReceivableAllocationResource::collection($this->whenLoaded('allocations'))`
  - **Nested Resource `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`**:
    - `id`: `$this->id`
    - `receivable_item_id`: `$this->receivable_item_id`
    - `source_type`: `$this->source_type`
    - `origin`: `$this->origin`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `amount`: `(string) $this->amount`
    - `value_date`: `$this->value_date->toDateString()`
    - `notes`: `$this->notes`
    - `allocated_by`: `$this->allocated_by`
    - `reversed_at`: `$this->reversed_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['allocations' => static fn($query) => $query->orderBy('value_date')->orderBy('created_at')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/items/{id}/dispute`

- **Route Name**: `invoicing.receivables.items.dispute`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivableItemController@dispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\DisputeReceivableRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `disputed`: `['required', 'boolean']`
    - `reason`: `['nullable', 'required_if:disputed,true', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\ReceivableItemResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `sequence`: `(int) $this->sequence`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `currency`: `$this->currency`
  - `original_amount`: `(string) $this->original_amount`
  - `open_amount`: `(string) $this->open_amount`
  - `settled_amount`: `bcsub((string) $this->original_amount, (string) $this->open_amount, 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `value_date`: `$this->value_date?->toDateString()`
  - `status`: `$this->effectiveStatus($today)`
  - `stored_status`: `$this->status`
  - `days_past_due`: `$this->daysPastDue($today)`
  - `dispute_reason`: `$this->dispute_reason`
  - `allocations`: `ReceivableAllocationResource::collection($this->whenLoaded('allocations'))`
  - **Nested Resource `Modules\Invoicing\Http\Resources\ReceivableAllocationResource`**:
    - `id`: `$this->id`
    - `receivable_item_id`: `$this->receivable_item_id`
    - `source_type`: `$this->source_type`
    - `origin`: `$this->origin`
    - `source_id`: `$this->source_id`
    - `source_reference`: `$this->source_reference`
    - `amount`: `(string) $this->amount`
    - `value_date`: `$this->value_date->toDateString()`
    - `notes`: `$this->notes`
    - `allocated_by`: `$this->allocated_by`
    - `reversed_at`: `$this->reversed_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/overrides/{id}/revoke`

- **Route Name**: `invoicing.receivables.overrides.revoke`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\CreditLimitController@revokeOverride`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\RevokeCreditOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\CustomerCreditOverrideResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `scope`: `$this->scope`
  - `reason`: `$this->reason`
  - `authorized_by`: `$this->authorized_by`
  - `expires_at`: `$this->expires_at?->toISOString()`
  - `revoked_at`: `$this->revoked_at?->toISOString()`
  - `revoke_reason`: `$this->revoke_reason`
  - `created_at`: `$this->created_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/provision`

- **Route Name**: `invoicing.receivables.provision`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@provision`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\ReceivablesQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid', $this->tenantOwns('contacts')]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `status`: `['nullable', Rule::in([ReceivableItem::StatusOpen, ReceivableItem::StatusPartiallyPaid, ReceivableItem::StatusPaid, ReceivableItem::StatusOverdue, ReceivableItem::StatusDisputed, ReceivableItem::StatusWrittenOff])]`
    - `document_type`: `['nullable', Rule::in(['invoice', 'debit_note'])]`
    - `bucket`: `['nullable', 'string', 'max:20']`
    - `open_only`: `['nullable', 'boolean']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `issued_from`: `['nullable', 'date']`
    - `issued_to`: `['nullable', 'date', 'after_or_equal:issued_from']`
    - `value_from`: `['nullable', 'date']`
    - `value_to`: `['nullable', 'date', 'after_or_equal:value_from']`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `period_days`: `['nullable', 'integer', 'min:1', 'max:3660']`
    - `scope`: `['nullable', Rule::in(['order', 'delivery_note'])]`
    - `amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $provision->calculate($this->tenantId(), $this->today($request), $validated['customer_id'] ?? null, $validated['currency'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/receivables/provision/post`

- **Route Name**: `invoicing.receivables.provision.post`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@postProvision`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\PostProvisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['posted' => $result['posted'], 'total_provision' => $result['total_provision'], 'previous_provision' => $result['previous_provision'], 'adjustment_amount' => $result['adjustment_amount'], 'posting' => $result['posting'] === null ? null : $result['posting']->toArray()]], $result['posted'] ? 201 : 200)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/receivables/provision/postings`

- **Route Name**: `invoicing.receivables.provision.postings`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@provisionPostings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_map(static fn($row): array => $row->toArray(), $posting->history($this->tenantId()))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/invoicing/receivables/provision/rates`

- **Route Name**: `invoicing.receivables.provision.rates`
- **Action**: `Modules\Invoicing\Http\Controllers\Receivables\ReceivablesAnalyticsController@saveRates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\Receivables\SaveProvisionRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['rates' => ['required', 'array', 'min:1']];
$tenantId = (string) app(TenantContext::class)->getTenantId();
foreach (AgingBucketPolicy::forTenant($tenantId)->keys() as $key) {
    $rules['rates.' . $key] = ['sometimes', 'numeric', 'between:0,100'];
}
return $rules;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $provision->saveRates($this->tenantId(), (array) ($request->validated('rates') ?? []))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/reports/receivables-aging`

- **Route Name**: `invoicing.reports.receivables-aging`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesReportController@receivablesAging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\ReceivablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `customer_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->reports->receivablesAging((string) $tenantContext->getTenantId(), (string) ($request->validated('as_of') ?? $clock->today($tenantContext->getTenant())->toDateString()), $request->validated('customer_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->receivablesAging()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/reports/sales-register`

- **Route Name**: `invoicing.reports.sales-register`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesReportController@salesRegister`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SalesRegisterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date']`
    - `to`: `['required', 'date', 'after_or_equal:from', 'before_or_equal:' . $this->latestEnd()]`
    - `document_type`: `['nullable', Rule::in(TipoDocumento::values())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json($this->reports->salesRegister((string) $tenantContext->getTenantId(), (string) $request->validated('from'), (string) $request->validated('to'), $request->validated('document_type')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reports->salesRegister()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/sales-targets`

- **Route Name**: `invoicing.sales-targets.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeTarget`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SaveSalesTargetRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sales_representative_id`: `['required_without:sales_team_id', 'prohibits:sales_team_id', 'nullable', 'uuid', self::existsInTenant('sales_representatives')]`
    - `sales_team_id`: `['nullable', 'uuid', self::existsInTenant('sales_teams')]`
    - `period_start`: `['required', 'date_format:Y-m-d']`
    - `period_end`: `['required', 'date_format:Y-m-d', 'after_or_equal:period_start']`
    - `target_amount`: `['required', 'numeric', 'gt:0']`
    - `currency`: `['required', 'string', 'size:3']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => SalesTarget::create($request->validated())], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/invoicing/sales-targets/attainment`

- **Route Name**: `invoicing.sales-targets.attainment`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@attainment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CommissionPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `sales_representative_id`: `['sometimes', 'uuid', SaveSalesTargetRequest::existsInTenant('sales_representatives')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $rows])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->commissions->attainment()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->isManager())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/invoicing/sales-teams`

- **Route Name**: `invoicing.sales-teams.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesCommissionController@storeTeam`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\SaveSalesTeamRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:120']`
    - `sales_representative_ids`: `['sometimes', 'array']`
    - `sales_representative_ids.*`: `['uuid', SaveSalesTargetRequest::existsInTenant('sales_representatives')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $team], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-orders`

- **Route Name**: `sales-orders.index`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `order_type`
  - `customer_id`
  - `credit_blocked`
  - `has_backorders`
  - `from`
  - `to`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'blanketAgreement', 'items']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders`

- **Route Name**: `sales-orders.store`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\WorkspaceSalesOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[Rule::requiredIf($creating), 'uuid', $this->tenantOwns('contacts')]`
    - `order_type`: `['nullable', Rule::in(['standard', 'rush', 'dropship'])]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `quote_id`: `['nullable', 'uuid', $this->tenantOwns('quotes')]`
    - `date`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `requested_delivery_date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms`: `['nullable', 'string', 'max:50']`
    - `shipping_method`: `['nullable', 'string', 'max:50']`
    - `shipping_address`: `['nullable', 'string']`
    - `billing_address`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.uom`: `['nullable', 'string', 'max:20']`
    - `items.*.requested_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'items']`
- **Service / Action Calls**: `$this->orders->createOrder()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/atp-check`

- **Route Name**: `sales-orders.atp-check`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@atpCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\AtpCheckRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['required', 'array', 'min:1', 'max:200']`
    - `lines.*.product_id`: `['required', 'uuid', $this->tenantExists('products')]`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `lines.*.requested_date`: `['nullable', 'date']`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $results])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->atp->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-orders/backorders`

- **Route Name**: `sales-orders.backorders`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@backorders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => collect($page->items())->map(static fn(SalesOrderItem $item): array => ['sales_order_item_id' => $item->id, 'sales_order_id' => $item->sales_order_id, 'order_number' => $item->order?->order_number, 'customer_name' => $item->order?->customer?->company_name, 'product_id' => $item->product_id, 'description' => $item->description, 'is_backorder' => $item->is_backorder, 'open_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'reserved_quantity' => (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fulfillment->backorderMonitor()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales-orders/{id}`

- **Route Name**: `sales-orders.show`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sales-orders/{id}`

- **Route Name**: `sales-orders.update`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\WorkspaceSalesOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `[Rule::requiredIf($creating), 'uuid', $this->tenantOwns('contacts')]`
    - `order_type`: `['nullable', Rule::in(['standard', 'rush', 'dropship'])]`
    - `warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `quote_id`: `['nullable', 'uuid', $this->tenantOwns('quotes')]`
    - `date`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `requested_delivery_date`: `['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `payment_terms`: `['nullable', 'string', 'max:50']`
    - `shipping_method`: `['nullable', 'string', 'max:50']`
    - `shipping_address`: `['nullable', 'string']`
    - `billing_address`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string']`
    - `items`: `['required', 'array', 'min:1']`
    - `items.*.product_id`: `['nullable', 'uuid', $this->tenantExists('products')]`
    - `items.*.warehouse_id`: `['nullable', 'uuid', $this->tenantExists('warehouses')]`
    - `items.*.description`: `['required', 'string', 'max:255']`
    - `items.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `items.*.unit_price`: `['nullable', 'numeric', 'min:0']`
    - `items.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `items.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `items.*.uom`: `['nullable', 'string', 'max:20']`
    - `items.*.requested_date`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->drafts->replaceDraft()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales-orders/{id}`

- **Route Name**: `sales-orders.destroy`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['message' => __('sales.order_not_draft'), 'errors' => ['status' => [__('sales.order_not_draft')]]], 422)`
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($order->status !== SalesOrderStatus::Draft->value)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/cancel`

- **Route Name**: `sales-orders.cancel`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CancelWorkspaceOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->orders->cancelOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/confirm`

- **Route Name**: `sales-orders.confirm`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `auto_replenish` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\ConfirmWorkspaceOrderRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `auto_replenish`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fulfillment->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/create-ddt`

- **Route Name**: `sales-orders.create-ddt`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@createDdt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreateDdtRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array']`
    - `lines.*`: `['numeric', 'gt:0']`
    - `residual_mode`: `['nullable', Rule::in(SalesOrderFulfillmentService::ResidualModes)]`
    - `carrier_name`: `['nullable', 'string', 'max:255']`
    - `ddt_number`: `['nullable', 'string', 'max:50']`
    - `notes`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\SalesDeliveryNoteResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `contact_id`: `$this->contact_id`
  - `sales_order_id`: `$this->sales_order_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `ddt_number`: `$this->ddt_number`
  - `date`: `$this->date->toDateString()`
  - `transport_reason`: `$this->transport_reason`
  - `packages_count`: `$this->packages_count`
  - `gross_weight_kg`: `(float) $this->gross_weight_kg`
  - `carrier_name`: `$this->carrier_name`
  - `status`: `$this->status`
  - `shipping_status`: `$this->shipping_status`
  - `tracking_number`: `$this->tracking_number`
  - `tracking_code`: `$this->tracking_code`
  - `awb_number`: `$this->awb_number`
  - `transport_reason_code`: `$this->transport_reason_code`
  - `shipment_flow`: `$this->shipment_flow`
  - `sender_display`: `$this->sender_display`
  - `final_recipient_name`: `$this->final_recipient_name`
  - `shipped_at`: `$this->shipped_at?->toISOString()`
  - `delivered_at`: `$this->delivered_at?->toISOString()`
  - `contact`: `$this->whenLoaded('customer', fn(): ?array => $this->customer === null ? null : ['id' => $this->customer->id, 'name' => $this->customer->company_name ?: trim($this->customer->first_name . ' ' . $this->customer->last_name)])`
  - `items`: `$this->whenLoaded('items')`
  - `created_at`: `$this->created_at?->toISOString()`
  - `updated_at`: `$this->updated_at?->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->fulfillment->ship()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/credit-release`

- **Route Name**: `sales-orders.credit-release`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@creditRelease`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Invoicing\Http\Requests\CreditReleaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `notes`: `['required', 'string', 'min:5', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'approveCredit', $order`
- **Service / Action Calls**: `$this->credit->release()`, `$this->fulfillment->allocate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/generate-replenishment`

- **Route Name**: `sales-orders.generate-replenishment`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@generateReplenishment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->replenishment->generateForOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales-orders/{id}/reevaluate-atp`

- **Route Name**: `sales-orders.reevaluate-atp`
- **Action**: `Modules\Invoicing\Http\Controllers\SalesOrderWorkspaceController@reevaluateAtp`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Invoicing\Http\Resources\WorkspaceSalesOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `order_type`: `$this->order_type`
  - `status`: `$this->status`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('customer', fn(): ?string => $this->customer?->company_name)`
  - `blanket_agreement_id`: `$this->blanket_agreement_id`
  - `blanket_agreement_number`: `$this->whenLoaded('blanketAgreement', fn(): ?string => $this->blanketAgreement?->agreement_number)`
  - `quote_id`: `$this->quote_id`
  - `warehouse_id`: `$this->warehouse_id`
  - `date`: `$this->date->toDateString()`
  - `requested_delivery_date`: `$this->requested_delivery_date?->toDateString()`
  - `confirmed_delivery_date`: `$this->confirmed_delivery_date?->toDateString()`
  - `currency`: `$this->currency`
  - `subtotal_amount`: `(string) $this->subtotal`
  - `discount_amount`: `(string) $this->discount_amount`
  - `vat_amount`: `(string) $this->total_tax`
  - `total_amount`: `(string) $this->total_gross`
  - `credit_status`: `$this->credit_status`
  - `credit_block_reason`: `$this->credit_block_reason`
  - `credit_approved_by`: `$this->credit_approved_by`
  - `credit_approved_at`: `$this->credit_approved_at?->toIso8601String()`
  - `credit_override_notes`: `$this->credit_override_notes`
  - `allocated_percentage`: `(string) $this->allocated_percentage`
  - `delivered_percentage`: `(string) $this->delivered_percentage`
  - `invoiced_percentage`: `(string) $this->invoiced_percentage`
  - `has_backorders`: `$this->whenLoaded('items', fn(): bool => $this->items->contains(static fn(SalesOrderItem $item): bool => $item->is_backorder))`
  - `notes`: `$this->notes`
  - `credit_exposure`: `$this->when($this->relationLoaded('auditLogs'), fn(): array => app(CustomerCreditControlService::class)->snapshot($this->resource))`
  - `lines`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(SalesOrderItem $item): array => ['id' => $item->id, 'product_id' => $item->product_id, 'warehouse_id' => $item->warehouse_id, 'blanket_agreement_line_id' => $item->blanket_agreement_line_id, 'parent_line_id' => $item->parent_line_id, 'is_backorder' => $item->is_backorder, 'backorder_sequence' => $item->backorder_sequence, 'description' => $item->description, 'unit_of_measure' => $item->uom, 'ordered_quantity' => (string) $item->quantity, 'reserved_quantity' => (string) $item->quantity_reserved, 'delivered_quantity' => (string) $item->quantity_delivered, 'invoiced_quantity' => (string) $item->quantity_invoiced, 'cancelled_quantity' => (string) $item->quantity_cancelled, 'backorder_quantity' => bcsub(bcsub((string) $item->quantity, (string) $item->quantity_delivered, 4), (string) $item->quantity_cancelled, 4), 'requested_date' => $item->requested_date?->toDateString(), 'atp_promised_date' => $item->atp_promised_date?->toDateString(), 'atp_status' => $item->atp_status, 'replenishment_triggered' => $item->replenishment_triggered, 'replenishment_reference_type' => $item->replenishment_reference_type, 'replenishment_reference_id' => $item->replenishment_reference_id, 'unit_price' => (string) $item->unit_price, 'discount_percent' => (string) $item->discount_percentage, 'tax_rate' => (string) $item->tax_rate, 'line_subtotal' => (string) $item->line_total])->all())`
  - `delivery_notes`: `$this->whenLoaded('deliveryNotes', fn(): array => $this->deliveryNotes->map(static fn($note): array => ['id' => $note->id, 'number' => $note->ddt_number ?? $note->delivery_number ?? null, 'status' => $note->status])->all())`
  - `replenishment_requests`: `$this->whenLoaded('replenishmentRequests', fn(): array => $this->replenishmentRequests->map(static fn(ReplenishmentRequest $request): array => ['id' => $request->id, 'sales_order_item_id' => $request->sales_order_item_id, 'request_type' => $request->request_type, 'quantity' => (string) $request->quantity, 'needed_by' => $request->needed_by?->toDateString(), 'status' => $request->status])->all())`
  - `audit_log`: `$this->whenLoaded('auditLogs', fn(): array => $this->auditLogs->map(static fn(SalesOrderAuditLog $log): array => ['id' => $log->id, 'event' => $log->event, 'from_status' => $log->from_status, 'to_status' => $log->to_status, 'actor_id' => $log->actor_id, 'payload' => $log->payload, 'created_at' => $log->created_at?->toIso8601String()])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->fulfillment->annotateAtp()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

