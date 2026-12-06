# Modulo: OPEN API INVOICE

Totale endpoint: **65**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/openapi-invoice/api-logs` | `openapi-invoice.api-logs.index` | `Modules\OpenApiInvoice\Http\Controllers\LogController@apiLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/api-logs/{id}` | `openapi-invoice.api-logs.show` | `Modules\OpenApiInvoice\Http\Controllers\LogController@showApiLog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/cashiers` | `openapi-invoice.cashiers.index` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@cashiers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/cashiers` | `openapi-invoice.cashiers.store` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@storeCashier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/cashiers/sync` | `openapi-invoice.cashiers.sync` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@syncCashiers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/cashiers/{id}` | `openapi-invoice.cashiers.show` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@showCashier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `DELETE` | `/api/v1/openapi-invoice/cashiers/{id}` | `openapi-invoice.cashiers.destroy` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@destroyCashier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/cashiers/{id}/refresh` | `openapi-invoice.cashiers.refresh` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@refreshCashier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/configurations` | `openapi-invoice.configurations.index` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/configurations` | `openapi-invoice.configurations.store` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/configurations/sync` | `openapi-invoice.configurations.sync` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/configurations/{id}` | `openapi-invoice.configurations.show` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/configurations/{id}` | `openapi-invoice.configurations.update` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `DELETE` | `/api/v1/openapi-invoice/configurations/{id}` | `openapi-invoice.configurations.destroy` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/configurations/{id}/annuaire` | `openapi-invoice.configurations.annuaire.show` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@annuaire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/configurations/{id}/annuaire` | `openapi-invoice.configurations.annuaire.update` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateAnnuaire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `DELETE` | `/api/v1/openapi-invoice/configurations/{id}/annuaire` | `openapi-invoice.configurations.annuaire.destroy` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@destroyAnnuaire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/configurations/{id}/callbacks` | `openapi-invoice.configurations.callbacks` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@registerCallbacks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/configurations/{id}/refresh` | `openapi-invoice.configurations.refresh` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/configurations/{id}/stores/{storeId}` | `openapi-invoice.configurations.stores.update` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateStore` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/configurations/{id}/stores/{storeId}/cash-registers/{cashRegisterId}` | `openapi-invoice.configurations.cash-registers.update` | `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateCashRegister` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/dashboard` | `openapi-invoice.dashboard` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/ereports` | `openapi-invoice.ereports.index` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/ereports` | `openapi-invoice.ereports.store` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/ereports/sync` | `openapi-invoice.ereports.sync` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/ereports/{id}` | `openapi-invoice.ereports.show` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/ereports/{id}/refresh` | `openapi-invoice.ereports.refresh` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/invoices` | `openapi-invoice.invoices.index` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/import` | `openapi-invoice.invoices.import` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/italian` | `openapi-invoice.invoices.italian` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sendItalian` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/simulate-supplier` | `openapi-invoice.invoices.simulate-supplier` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@simulateSupplier` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/sync` | `openapi-invoice.invoices.sync` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/validate` | `openapi-invoice.invoices.validate` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@validateXml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/{country}/send` | `openapi-invoice.invoices.send` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sendForeign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/invoices/{id}` | `openapi-invoice.invoices.show` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/invoices/{id}/attachments/{index}` | `openapi-invoice.invoices.attachments` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@attachment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/invoices/{id}/download/{format}` | `openapi-invoice.invoices.download` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/{id}/refresh` | `openapi-invoice.invoices.refresh` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/{id}/response` | `openapi-invoice.invoices.response` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@respond` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/invoices/{id}/retry` | `openapi-invoice.invoices.retry` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/invoices/{id}/timeline` | `openapi-invoice.invoices.timeline` | `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/meta` | `openapi-invoice.meta` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@meta` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/payment-notifications` | `openapi-invoice.payment-notifications.store` | `Modules\OpenApiInvoice\Http\Controllers\ReportingController@notifyPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/receipts/{kind}` | `openapi-invoice.receipts.index` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/receipts/{kind}` | `openapi-invoice.receipts.store` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/receipts/{kind}/sync` | `openapi-invoice.receipts.sync` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/receipts/{kind}/{id}` | `openapi-invoice.receipts.show` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `DELETE` | `/api/v1/openapi-invoice/receipts/{kind}/{id}` | `openapi-invoice.receipts.void` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/receipts/{kind}/{id}/refresh` | `openapi-invoice.receipts.refresh` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@refresh` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/receipts/{kind}/{id}/return` | `openapi-invoice.receipts.return` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@returnItems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/receipts/{kind}/{id}/returnable-items` | `openapi-invoice.receipts.returnable-items` | `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@returnableItems` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/settings` | `openapi-invoice.settings.show` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PUT` | `/api/v1/openapi-invoice/settings` | `openapi-invoice.settings.update` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/settings/rotate-webhook-secret` | `openapi-invoice.settings.rotate-webhook-secret` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@rotateWebhookSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/settings/test-connection` | `openapi-invoice.settings.test-connection` | `Modules\OpenApiInvoice\Http\Controllers\SettingsController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/store-events` | `openapi-invoice.store-events.index` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/store-events/sync` | `openapi-invoice.store-events.sync` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@syncEvents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/store-events/{id}` | `openapi-invoice.store-events.show` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@showEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `DELETE` | `/api/v1/openapi-invoice/stores/{storeId}` | `openapi-invoice.stores.discard` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@discard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/stores/{storeId}/actions/{action}` | `openapi-invoice.stores.action` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@action` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `PATCH` | `/api/v1/openapi-invoice/stores/{storeId}/activate` | `openapi-invoice.stores.activate` | `Modules\OpenApiInvoice\Http\Controllers\StoreController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/webhook-events` | `openapi-invoice.webhook-events.index` | `Modules\OpenApiInvoice\Http\Controllers\LogController@webhookEvents` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `GET|HEAD` | `/api/v1/openapi-invoice/webhook-events/{id}` | `openapi-invoice.webhook-events.show` | `Modules\OpenApiInvoice\Http\Controllers\LogController@showWebhookEvent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/openapi-invoice/webhook-events/{id}/reprocess` | `openapi-invoice.webhook-events.reprocess` | `Modules\OpenApiInvoice\Http\Controllers\LogController@reprocess` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice` |
| `POST` | `/api/v1/webhooks/openapi-invoice/{slug}` | `webhooks.openapi-invoice` | `Modules\OpenApiInvoice\Http\Controllers\WebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/openapi-invoice/api-logs`

- **Route Name**: `openapi-invoice.api-logs.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\LogController@apiLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `GET|HEAD /api/v1/openapi-invoice/api-logs/{id}`

- **Route Name**: `openapi-invoice.api-logs.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\LogController@showApiLog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ApiLogResource`
  - `id`: `$this->id`
  - `method`: `$this->method`
  - `path`: `$this->path`
  - `environment`: `$this->environment`
  - `status_code`: `$this->status_code`
  - `success`: `$this->success`
  - `attempts`: `$this->attempts`
  - `duration_ms`: `$this->duration_ms`
  - `request_summary`: `$this->request_summary`
  - `response_summary`: `$this->response_summary`
  - `error_message`: `$this->error_message`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/cashiers`

- **Route Name**: `openapi-invoice.cashiers.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@cashiers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `POST /api/v1/openapi-invoice/cashiers`

- **Route Name**: `openapi-invoice.cashiers.store`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@storeCashier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\CreateCashierRequest`
  - **Regole**:
    - `email`: `['required', 'email', 'max:255']`
    - `name`: `['required', 'string', 'max:255']`
    - `fiscal_id`: `['required', 'string', 'max:40']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\CashierResource`
  - `id`: `$this->id`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/cashiers/sync`

- **Route Name**: `openapi-invoice.cashiers.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@syncCashiers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->syncCashiers(), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/cashiers/{id}`

- **Route Name**: `openapi-invoice.cashiers.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@showCashier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\CashierResource`
  - `id`: `$this->id`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/openapi-invoice/cashiers/{id}`

- **Route Name**: `openapi-invoice.cashiers.destroy`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@destroyCashier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('cashier_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/cashiers/{id}/refresh`

- **Route Name**: `openapi-invoice.cashiers.refresh`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@refreshCashier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\CashierResource`
  - `id`: `$this->id`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/configurations`

- **Route Name**: `openapi-invoice.configurations.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `POST /api/v1/openapi-invoice/configurations`

- **Route Name**: `openapi-invoice.configurations.store`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bind_callbacks` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\StoreConfigurationRequest`
  - **Regole**:
    - `__raw__`: `$country = (string) $this->input('country');
$tenantId = (string) app(TenantContext::class)->getTenantId();
$rules = ['country' => ['required', Rule::in(OpenApiCountry::configurable())], 'fiscal_id' => ['required', 'string', 'max:40', Rule::unique(OaiCompanyConfiguration::class, 'fiscal_id')->where('tenant_id', $tenantId)->where('country', $country)->whereNull('deleted_at')], 'vat_id' => ['sometimes', 'nullable', 'string', 'max:40'], 'name' => ['required', 'string', 'max:255'], 'email' => ['required', 'email', 'max:255'], 'customer_invoice' => ['sometimes', 'boolean'], 'supplier_invoice' => ['sometimes', 'boolean'], 'bind_callbacks' => ['sometimes', 'boolean'], 'api_configurations' => ['sometimes', 'array'], 'api_configurations.*.event' => ['required_with:api_configurations', 'string', Rule::in(OpenApiCountry::tryFrom($country)?->callbackEvents() ?? [])], 'api_configurations.*.callback' => ['required_with:api_configurations', 'array'], 'api_configurations.*.callback.url' => ['required_with:api_configurations', 'url:https'], 'api_configurations.*.callback.method' => ['sometimes', Rule::in(['POST', 'JSON'])], 'api_configurations.*.callback.retry' => ['sometimes', 'integer', 'min:0', 'max:10']];
if ($country === OpenApiCountry::Italy->value) {
    return $rules + ['receipts' => ['sometimes', 'boolean'], 'e_receipts' => ['sometimes', 'boolean'], 'legal_storage' => ['sometimes', 'boolean'], 'merchant_address' => ['sometimes', 'array'], 'merchant_address.street_address' => ['required_with:merchant_address', 'string', 'max:255'], 'merchant_address.street_number' => ['required_with:merchant_address', 'string', 'max:20'], 'merchant_address.zip_code' => ['required_with:merchant_address', 'string', 'max:10'], 'merchant_address.city' => ['required_with:merchant_address', 'string', 'max:120'], 'merchant_address.province' => ['required_with:merchant_address', 'string', 'size:2'], 'stores' => ['sometimes', 'array', 'max:50'], 'stores.*.label' => ['required', 'string', 'max:120'], 'stores.*.address' => ['sometimes', 'array'], 'stores.*.cash_registers' => ['sometimes', 'array'], 'stores.*.cash_registers.*.label' => ['required', 'string', 'max:120'], 'receipts_authentication' => ['sometimes', 'array'], 'receipts_authentication.taxCode' => ['required_with:receipts_authentication', 'string', 'max:16'], 'receipts_authentication.password' => ['required_with:receipts_authentication', 'string', 'max:255'], 'receipts_authentication.pin' => ['required_with:receipts_authentication', 'string', 'max:20']];
}
return $rules + ['address' => ['required', 'array'], 'address.street_address' => ['required', 'string', 'max:255'], 'address.zip_code' => ['required', 'string', 'max:12'], 'address.city' => ['required', 'string', 'max:120'], 'address.country' => ['sometimes', 'nullable', 'string', 'size:2']];`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/configurations/sync`

- **Route Name**: `openapi-invoice.configurations.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\SyncRequest`
  - **Regole**:
    - `country`: `['sometimes', 'nullable', Rule::in(OpenApiCountry::configurable())]`
    - `fiscal_id`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `state`: `['sometimes', 'array']`
    - `state.*`: `['string', Rule::in(['NEW', 'SENT', 'RECEIVED', 'DONE', 'ERROR'])]`
    - `direction`: `['sometimes', 'array']`
    - `direction.*`: `['string', Rule::in(['incoming', 'outgoing'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->sync($country === null ? null : OpenApiCountry::from((string) $country)), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/configurations/{id}`

- **Route Name**: `openapi-invoice.configurations.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/configurations/{id}`

- **Route Name**: `openapi-invoice.configurations.update`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\UpdateConfigurationRequest`
  - **Regole**:
    - `receipts`: `['sometimes', 'boolean']`
    - `e_receipts`: `['sometimes', 'boolean']`
    - `legal_storage`: `['sometimes', 'boolean']`
    - `customer_invoice`: `['sometimes', 'boolean']`
    - `supplier_invoice`: `['sometimes', 'boolean']`
    - `merchant_address`: `['sometimes', 'array']`
    - `merchant_address.street_address`: `['required_with:merchant_address', 'string', 'max:255']`
    - `merchant_address.street_number`: `['required_with:merchant_address', 'string', 'max:20']`
    - `merchant_address.zip_code`: `['required_with:merchant_address', 'string', 'max:10']`
    - `merchant_address.city`: `['required_with:merchant_address', 'string', 'max:120']`
    - `merchant_address.province`: `['required_with:merchant_address', 'string', 'size:2']`
    - `address`: `['sometimes', 'array']`
    - `address.street_address`: `['required_with:address', 'string', 'max:255']`
    - `address.zip_code`: `['required_with:address', 'string', 'max:12']`
    - `address.city`: `['required_with:address', 'string', 'max:120']`
    - `stores`: `['sometimes', 'array', 'max:50']`
    - `stores.*.label`: `['required', 'string', 'max:120']`
    - `receipts_authentication`: `['sometimes', 'array']`
    - `receipts_authentication.taxCode`: `['required_with:receipts_authentication', 'string', 'max:16']`
    - `receipts_authentication.password`: `['sometimes', 'string', 'max:255']`
    - `receipts_authentication.pin`: `['sometimes', 'string', 'max:20']`
    - `api_configurations`: `['sometimes', 'array']`
    - `api_configurations.*.event`: `['required', 'string', Rule::in($events)]`
    - `api_configurations.*.callback`: `['required', 'array']`
    - `api_configurations.*.callback.url`: `['required', 'url:https']`
    - `api_configurations.*.callback.method`: `['sometimes', Rule::in(['POST', 'JSON'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/openapi-invoice/configurations/{id}`

- **Route Name**: `openapi-invoice.configurations.destroy`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('configuration_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/configurations/{id}/annuaire`

- **Route Name**: `openapi-invoice.configurations.annuaire.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@annuaire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->annuaire($configuration), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/configurations/{id}/annuaire`

- **Route Name**: `openapi-invoice.configurations.annuaire.update`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateAnnuaire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\UpdateAnnuaireRequest`
  - **Regole**:
    - `start_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `company`: `['required', 'array']`
    - `company.name`: `['required', 'string', 'max:255']`
    - `company.legal_form`: `['required', 'string', 'max:120']`
    - `company.registered_address`: `['required', 'string', 'max:500']`
    - `signatory`: `['required', 'array']`
    - `signatory.name`: `['required', 'string', 'max:120']`
    - `signatory.surname`: `['required', 'string', 'max:120']`
    - `signatory.title`: `['required', 'string', 'max:120']`
    - `signatory.email`: `['required', 'email', 'max:255']`
    - `proof_of_authority`: `['required', 'string', 'max:15000000']`
    - `place`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `previous_platform`: `['sometimes', 'array']`
    - `previous_platform.name`: `['required_with:previous_platform', 'string', 'max:120']`
    - `previous_platform.siren`: `['required_with:previous_platform', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->updateAnnuaire($configuration, $request->annuaire()), $this->message('saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/openapi-invoice/configurations/{id}/annuaire`

- **Route Name**: `openapi-invoice.configurations.annuaire.destroy`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@destroyAnnuaire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(null, $this->message('annuaire_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/configurations/{id}/callbacks`

- **Route Name**: `openapi-invoice.configurations.callbacks`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@registerCallbacks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\RegisterCallbacksRequest`
  - **Regole**:
    - `events`: `['sometimes', 'array']`
    - `events.*`: `['string', Rule::in(['receipt', 'receipt-credentials', 'receipt-retry', 'receipt-error', 'customer-invoice', 'supplier-invoice', 'formal-agreement'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/configurations/{id}/refresh`

- **Route Name**: `openapi-invoice.configurations.refresh`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/configurations/{id}/stores/{storeId}`

- **Route Name**: `openapi-invoice.configurations.stores.update`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateStore`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`, `storeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\UpdateStoreCashRegistersRequest`
  - **Regole**:
    - `cash_registers`: `['required', 'array', 'min:1', 'max:50']`
    - `cash_registers.*.cr_id`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `cash_registers.*.label`: `['required', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/configurations/{id}/stores/{storeId}/cash-registers/{cashRegisterId}`

- **Route Name**: `openapi-invoice.configurations.cash-registers.update`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ConfigurationController@updateCashRegister`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`, `storeId`, `cashRegisterId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\UpdateCashRegisterRequest`
  - **Regole**:
    - `label`: `['required', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ConfigurationResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `fiscal_id`: `$this->fiscal_id`
  - `remote_id`: `$this->remote_id`
  - `vat_id`: `$this->vat_id`
  - `name`: `$this->name`
  - `email`: `$this->email`
  - `active`: `$this->active`
  - `flags`: `$this->flags ?? []`
  - `address`: `$this->address`
  - `stores`: `$this->stores ?? []`
  - `api_configurations`: `$this->api_configurations ?? []`
  - `receipts_tax_code`: `$this->receipts_tax_code`
  - `annuaire`: `$this->annuaire`
  - `webhooks_registered_at`: `$this->webhooks_registered_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/dashboard`

- **Route Name**: `openapi-invoice.dashboard`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($queries->dashboard(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/ereports`

- **Route Name**: `openapi-invoice.ereports.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `POST /api/v1/openapi-invoice/ereports`

- **Route Name**: `openapi-invoice.ereports.store`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\CreateEReportRequest`
  - **Regole**:
    - `fiscal_id`: `['required', 'string', 'max:40']`
    - `vat_id`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `type_code`: `['required', Rule::in(['IN', 'RE'])]`
    - `document_id`: `['required', 'string', 'max:80']`
    - `issue_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `issue_time`: `['sometimes', 'nullable', 'string', 'max:20']`
    - `time_zone`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `transaction_report`: `['sometimes', 'array']`
    - `transaction_report.period`: `['sometimes', 'string', 'max:30']`
    - `transaction_report.b2c_transactions`: `['sometimes', 'array']`
    - `transaction_report.b2c_transactions.*.date`: `['required', 'date_format:Y-m-d']`
    - `transaction_report.b2c_transactions.*.category`: `['required', Rule::in(['TLB1', 'TPS1', 'TNT1', 'TMA1'])]`
    - `transaction_report.b2c_transactions.*.amount_including_tax`: `['required', 'numeric']`
    - `transaction_report.b2c_transactions.*.amount_excluding_tax`: `['required', 'numeric']`
    - `transaction_report.b2c_transactions.*.vat_amount`: `['required', 'numeric']`
    - `transaction_report.b2bi_invoices`: `['sometimes', 'array']`
    - `transaction_report.b2bi_invoices.*.document_id`: `['required', 'string', 'max:80']`
    - `transaction_report.b2bi_invoices.*.issue_date`: `['required', 'date_format:Y-m-d']`
    - `payment_report`: `['sometimes', 'array']`
    - `payment_report.period`: `['sometimes', 'string', 'max:30']`
    - `payment_report.b2bi_payments`: `['sometimes', 'array']`
    - `payment_report.b2bi_payments.*.document_id`: `['required', 'string', 'max:80']`
    - `payment_report.b2bi_payments.*.issue_date`: `['required', 'date_format:Y-m-d']`
    - `payment_report.b2c_payments`: `['sometimes', 'array']`
    - `payment_report.b2c_payments.*.date`: `['required', 'date_format:Y-m-d']`
    - `payment_report.b2c_payments.*.amount`: `['required', 'numeric']`
    - `payment_report.b2c_payments.*.vat_amount`: `['required', 'numeric']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\EreportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type_code`: `$this->type_code`
  - `document_id`: `$this->document_id`
  - `state`: `$this->state`
  - `payload`: `$this->payload`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/ereports/sync`

- **Route Name**: `openapi-invoice.ereports.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->sync(array_filter($request->only(['fiscal_id', 'state', 'type', 'kind']))), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/ereports/{id}`

- **Route Name**: `openapi-invoice.ereports.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\EreportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type_code`: `$this->type_code`
  - `document_id`: `$this->document_id`
  - `state`: `$this->state`
  - `payload`: `$this->payload`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/ereports/{id}/refresh`

- **Route Name**: `openapi-invoice.ereports.refresh`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\EreportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type_code`: `$this->type_code`
  - `document_id`: `$this->document_id`
  - `state`: `$this->state`
  - `payload`: `$this->payload`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/invoices`

- **Route Name**: `openapi-invoice.invoices.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `POST /api/v1/openapi-invoice/invoices/import`

- **Route Name**: `openapi-invoice.invoices.import`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\ImportInvoiceRequest`
  - **Regole**:
    - `invoice`: `['required', 'string', 'max:7000000']`
    - `details`: `['sometimes', 'array']`
    - `details.sdi_id`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `details.sdi_filename`: `['sometimes', 'nullable', 'string', 'max:120']`
    - `details.sdi_status`: `['sometimes', Rule::in(['DELIVERED', 'ACCEPTED', 'REJECTED', 'TERMS_EXPIRED', 'NOT_DELIVERED'])]`
    - `details.sdi_message`: `['sometimes', 'nullable', 'string', 'max:1000']`
    - `details.sdi_update_date`: `['sometimes', 'nullable', 'date']`
    - `details.invoice_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/italian`

- **Route Name**: `openapi-invoice.invoices.italian`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sendItalian`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `send_now`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\InvoiceXmlRequest`
  - **Regole**:
    - `xml`: `['required', 'string', 'max:5000000']`
    - `local_invoice_id`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `send_now`: `['sometimes', 'boolean']`
    - `signature_user`: `['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_password']`
    - `signature_password`: `['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_user']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->boolean('send_now') || !empty($data['signature_user']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/simulate-supplier`

- **Route Name**: `openapi-invoice.invoices.simulate-supplier`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@simulateSupplier`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\SimulateSupplierInvoiceRequest`
  - **Regole**:
    - `fiscal_id`: `['required', 'string', 'max:40']`
    - `invoice`: `['sometimes', 'nullable', 'string', 'max:5000000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/sync`

- **Route Name**: `openapi-invoice.invoices.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `country` (default: `'IT'`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\SyncRequest`
  - **Regole**:
    - `country`: `['sometimes', 'nullable', Rule::in(OpenApiCountry::configurable())]`
    - `fiscal_id`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `state`: `['sometimes', 'array']`
    - `state.*`: `['string', Rule::in(['NEW', 'SENT', 'RECEIVED', 'DONE', 'ERROR'])]`
    - `direction`: `['sometimes', 'array']`
    - `direction.*`: `['string', Rule::in(['incoming', 'outgoing'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->sync($country, $filters), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/validate`

- **Route Name**: `openapi-invoice.invoices.validate`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@validateXml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\InvoiceXmlRequest`
  - **Regole**:
    - `xml`: `['required', 'string', 'max:5000000']`
    - `local_invoice_id`: `['sometimes', 'nullable', 'string', 'max:40']`
    - `send_now`: `['sometimes', 'boolean']`
    - `signature_user`: `['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_password']`
    - `signature_password`: `['sometimes', 'nullable', 'string', 'max:255', 'required_with:signature_user']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message($result['valid'] ? 'xml_valid' : 'xml_invalid'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/{country}/send`

- **Route Name**: `openapi-invoice.invoices.send`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@sendForeign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `country`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\SendForeignInvoiceRequest`
  - **Regole**:
    - `document_number`: `['required', 'string', 'max:60']`
    - `issue_date`: `['required', 'date_format:Y-m-d']`
    - `currency`: `['sometimes', 'string', 'size:3']`
    - `type`: `['sometimes', Rule::in($types)]`
    - `total_amount_including_tax`: `['required', 'numeric']`
    - `total_amount_excluding_tax`: `['sometimes', 'numeric']`
    - `total_tax_amount`: `['sometimes', 'numeric']`
    - `total_payable_amount`: `['sometimes', 'numeric']`
    - `delivery_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`
    - `invoice_period`: `['sometimes', 'array']`
    - `invoice_period.start_date`: `['required_with:invoice_period', 'date_format:Y-m-d']`
    - `invoice_period.end_date`: `['required_with:invoice_period', 'date_format:Y-m-d']`
    - `sender`: `['required', 'array']`
    - `sender.name`: `['required', 'string', 'max:255']`
    - `sender.country`: `[$country === 'WW' ? 'required' : 'sometimes', 'string', 'size:2']`
    - `recipient`: `['required', 'array']`
    - `recipient.name`: `['required', 'string', 'max:255']`
    - `recipient.country`: `[$country === 'WW' ? 'required' : 'sometimes', 'string', 'size:2']`
    - `invoice_lines`: `['required', 'array', 'min:1', 'max:1000']`
    - `invoice_lines.*`: `['array']`
    - `payment_means`: `['sometimes', 'array']`
    - `tax_subtotals`: `['sometimes', 'array']`
    - `attachments`: `['sometimes', 'array', 'max:20']`
    - `attachments.*.document`: `['required_with:attachments', 'string']`
    - `local_invoice_id`: `['sometimes', 'nullable', 'string', 'max:40']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/invoices/{id}`

- **Route Name**: `openapi-invoice.invoices.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/invoices/{id}/attachments/{index}`

- **Route Name**: `openapi-invoice.invoices.attachments`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@attachment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`, `index`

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

### `GET|HEAD /api/v1/openapi-invoice/invoices/{id}/download/{format}`

- **Route Name**: `openapi-invoice.invoices.download`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`, `format`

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

### `POST /api/v1/openapi-invoice/invoices/{id}/refresh`

- **Route Name**: `openapi-invoice.invoices.refresh`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/{id}/response`

- **Route Name**: `openapi-invoice.invoices.response`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@respond`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\RespondInvoiceRequest`
  - **Regole**:
    - `status`: `['required', Rule::in(['accepted', 'in_process', 'partially_accepted', 'disputed', 'rejected', 'payment_sent'])]`
    - `reason_code`: `['sometimes', 'nullable', Rule::in(['not_recognized', 'reference', 'legal', 'receiver_unknown', 'quality', 'delivery', 'price', 'quantity', 'item', 'payment_terms', 'not_registered', 'financial', 'other'])]`
    - `reason`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `effective_date`: `['sometimes', 'nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'events'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/invoices/{id}/retry`

- **Route Name**: `openapi-invoice.invoices.retry`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceResource`
  - `id`: `$this->id`
  - `country`: `$this->country`
  - `remote_id`: `$this->remote_id`
  - `direction`: `$this->direction`
  - `state`: `$this->state->value`
  - `external_status`: `$this->external_status`
  - `fiscal_id`: `$this->fiscal_id`
  - `document_type`: `$this->document_type`
  - `document_number`: `$this->document_number`
  - `issue_date`: `$this->issue_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_amount_excluding_tax`: `$this->total_amount_excluding_tax`
  - `total_tax_amount`: `$this->total_tax_amount`
  - `total_amount_including_tax`: `$this->total_amount_including_tax`
  - `transmission_id`: `$this->transmission_id`
  - `sender`: `$this->sender`
  - `recipient`: `$this->recipient`
  - `details`: `$this->details`
  - `attachments`: `array_map(static fn(array $attachment): array => ['fileName' => $attachment['fileName'] ?? null, 'mimeType' => $attachment['mimeType'] ?? null, 'fileSize' => $attachment['fileSize'] ?? null, 'stored' => !empty($attachment['stored_path'])], (array) ($this->attachments ?? []))`
  - `has_xml`: `$this->country === 'IT' && ($this->xml_payload !== null || $this->remote_id !== null)`
  - `has_pdf`: `$this->country === 'IT' && $this->remote_id !== null`
  - `local_invoice_id`: `$this->local_invoice_id`
  - `simulated`: `$this->simulated`
  - `attempts`: `$this->attempts`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `transmitted_at`: `$this->transmitted_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `InvoiceEventResource::collection($this->whenLoaded('events'))`
  - **Nested Resource `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`**:
    - `id`: `$this->id`
    - `source`: `$this->source`
    - `state`: `$this->state`
    - `external_status`: `$this->external_status`
    - `message`: `$this->message`
    - `payload`: `$this->payload`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/invoices/{id}/timeline`

- **Route Name**: `openapi-invoice.invoices.timeline`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\InvoiceController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\InvoiceEventResource`
  - `id`: `$this->id`
  - `source`: `$this->source`
  - `state`: `$this->state`
  - `external_status`: `$this->external_status`
  - `message`: `$this->message`
  - `payload`: `$this->payload`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/meta`

- **Route Name**: `openapi-invoice.meta`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@meta`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['countries' => OpenApiCountry::values(), 'configurable_countries' => OpenApiCountry::configurable(), 'environments' => OpenApiEnvironment::values(), 'callback_events' => array_combine(OpenApiCountry::configurable(), array_map(static fn(string $country): array => OpenApiCountry::from($country)->callbackEvents(), OpenApiCountry::configurable())), 'store_actions' => HttpOpenApiInvoiceGateway::STORE_ACTIONS, 'receipt_queue_window' => ReceiptQueueWindow::describe()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/payment-notifications`

- **Route Name**: `openapi-invoice.payment-notifications.store`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReportingController@notifyPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\PaymentNotificationRequest`
  - **Regole**:
    - `invoice_id`: `['required_without:document_number', 'nullable', 'string', 'max:80']`
    - `document_number`: `['required_without:invoice_id', 'nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\EreportResource`
  - `id`: `$this->id`
  - `kind`: `$this->kind`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type_code`: `$this->type_code`
  - `document_id`: `$this->document_id`
  - `state`: `$this->state`
  - `payload`: `$this->payload`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/receipts/{kind}`

- **Route Name**: `openapi-invoice.receipts.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`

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

### `POST /api/v1/openapi-invoice/receipts/{kind}`

- **Route Name**: `openapi-invoice.receipts.store`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\CreateReceiptRequest`
  - **Regole**:
    - `__raw__`: `return $this->kind() === ReceiptKind::Receipt ? $this->receiptRules() : $this->eReceiptRules();`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ReceiptResource`
  - `id`: `$this->id`
  - `kind`: `ReceiptKind::from($this->kind)->segment()`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toIso8601String()`
  - `total_amount`: `$this->total_amount`
  - `parent_receipt_id`: `$this->parent_receipt_id`
  - `store_id`: `$this->store_id`
  - `cr_id`: `$this->cr_id`
  - `cashier_id`: `$this->cashier_id`
  - `is_voidable`: `$this->is_voidable`
  - `is_returnable`: `$this->is_returnable`
  - `items`: `$this->items ?? []`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `queued_window_notice_at`: `$this->queued_window_notice_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/receipts/{kind}/sync`

- **Route Name**: `openapi-invoice.receipts.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->sync(ReceiptKind::fromSegment($kind)), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/receipts/{kind}/{id}`

- **Route Name**: `openapi-invoice.receipts.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ReceiptResource`
  - `id`: `$this->id`
  - `kind`: `ReceiptKind::from($this->kind)->segment()`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toIso8601String()`
  - `total_amount`: `$this->total_amount`
  - `parent_receipt_id`: `$this->parent_receipt_id`
  - `store_id`: `$this->store_id`
  - `cr_id`: `$this->cr_id`
  - `cashier_id`: `$this->cashier_id`
  - `is_voidable`: `$this->is_voidable`
  - `is_returnable`: `$this->is_returnable`
  - `items`: `$this->items ?? []`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `queued_window_notice_at`: `$this->queued_window_notice_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/openapi-invoice/receipts/{kind}/{id}`

- **Route Name**: `openapi-invoice.receipts.void`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ReceiptResource`
  - `id`: `$this->id`
  - `kind`: `ReceiptKind::from($this->kind)->segment()`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toIso8601String()`
  - `total_amount`: `$this->total_amount`
  - `parent_receipt_id`: `$this->parent_receipt_id`
  - `store_id`: `$this->store_id`
  - `cr_id`: `$this->cr_id`
  - `cashier_id`: `$this->cashier_id`
  - `is_voidable`: `$this->is_voidable`
  - `is_returnable`: `$this->is_returnable`
  - `items`: `$this->items ?? []`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `queued_window_notice_at`: `$this->queued_window_notice_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/receipts/{kind}/{id}/refresh`

- **Route Name**: `openapi-invoice.receipts.refresh`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@refresh`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ReceiptResource`
  - `id`: `$this->id`
  - `kind`: `ReceiptKind::from($this->kind)->segment()`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toIso8601String()`
  - `total_amount`: `$this->total_amount`
  - `parent_receipt_id`: `$this->parent_receipt_id`
  - `store_id`: `$this->store_id`
  - `cr_id`: `$this->cr_id`
  - `cashier_id`: `$this->cashier_id`
  - `is_voidable`: `$this->is_voidable`
  - `is_returnable`: `$this->is_returnable`
  - `items`: `$this->items ?? []`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `queued_window_notice_at`: `$this->queued_window_notice_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/receipts/{kind}/{id}/return`

- **Route Name**: `openapi-invoice.receipts.return`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@returnItems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\ReturnReceiptItemsRequest`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1', 'max:500']`
    - `items.*.id`: `['required']`
    - `items.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `cashier_id`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `store_id`: `['sometimes', 'nullable', 'string', 'max:80']`
    - `cr_id`: `['sometimes', 'nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\ReceiptResource`
  - `id`: `$this->id`
  - `kind`: `ReceiptKind::from($this->kind)->segment()`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `type`: `$this->type`
  - `status`: `$this->status`
  - `document_number`: `$this->document_number`
  - `document_date`: `$this->document_date?->toIso8601String()`
  - `total_amount`: `$this->total_amount`
  - `parent_receipt_id`: `$this->parent_receipt_id`
  - `store_id`: `$this->store_id`
  - `cr_id`: `$this->cr_id`
  - `cashier_id`: `$this->cashier_id`
  - `is_voidable`: `$this->is_voidable`
  - `is_returnable`: `$this->is_returnable`
  - `items`: `$this->items ?? []`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `queued_window_notice_at`: `$this->queued_window_notice_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/receipts/{kind}/{id}/returnable-items`

- **Route Name**: `openapi-invoice.receipts.returnable-items`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\ReceiptController@returnableItems`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `kind`, `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->returnableItems($receipt), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/settings`

- **Route Name**: `openapi-invoice.settings.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\SettingResource`
  - `id`: `$this->id`
  - `is_enabled`: `$this->is_enabled`
  - `environment`: `$this->environment->value`
  - `base_url`: `$this->environment->baseUrl()`
  - `has_api_token`: `$this->hasToken()`
  - `timeout_seconds`: `$this->timeout_seconds`
  - `auto_sync_invoices`: `$this->auto_sync_invoices`
  - `enabled_countries`: `$this->enabled_countries ?? ['IT']`
  - `webhook_url`: `url($this->webhookPath())`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/openapi-invoice/settings`

- **Route Name**: `openapi-invoice.settings.update`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\SaveSettingsRequest`
  - **Regole**:
    - `is_enabled`: `['sometimes', 'boolean']`
    - `environment`: `['sometimes', Rule::in(OpenApiEnvironment::values())]`
    - `api_token`: `['sometimes', 'nullable', 'string', 'min:8', 'max:4000']`
    - `timeout_seconds`: `['sometimes', 'integer', 'min:5', 'max:120']`
    - `auto_sync_invoices`: `['sometimes', 'boolean']`
    - `enabled_countries`: `['sometimes', 'array', 'min:1', 'max:4']`
    - `enabled_countries.*`: `['string', Rule::in(OpenApiCountry::configurable())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\SettingResource`
  - `id`: `$this->id`
  - `is_enabled`: `$this->is_enabled`
  - `environment`: `$this->environment->value`
  - `base_url`: `$this->environment->baseUrl()`
  - `has_api_token`: `$this->hasToken()`
  - `timeout_seconds`: `$this->timeout_seconds`
  - `auto_sync_invoices`: `$this->auto_sync_invoices`
  - `enabled_countries`: `$this->enabled_countries ?? ['IT']`
  - `webhook_url`: `url($this->webhookPath())`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/settings/rotate-webhook-secret`

- **Route Name**: `openapi-invoice.settings.rotate-webhook-secret`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@rotateWebhookSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\SettingResource`
  - `id`: `$this->id`
  - `is_enabled`: `$this->is_enabled`
  - `environment`: `$this->environment->value`
  - `base_url`: `$this->environment->baseUrl()`
  - `has_api_token`: `$this->hasToken()`
  - `timeout_seconds`: `$this->timeout_seconds`
  - `auto_sync_invoices`: `$this->auto_sync_invoices`
  - `enabled_countries`: `$this->enabled_countries ?? ['IT']`
  - `webhook_url`: `url($this->webhookPath())`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/settings/test-connection`

- **Route Name**: `openapi-invoice.settings.test-connection`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\SettingsController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\SettingResource`
  - `id`: `$this->id`
  - `is_enabled`: `$this->is_enabled`
  - `environment`: `$this->environment->value`
  - `base_url`: `$this->environment->baseUrl()`
  - `has_api_token`: `$this->hasToken()`
  - `timeout_seconds`: `$this->timeout_seconds`
  - `auto_sync_invoices`: `$this->auto_sync_invoices`
  - `enabled_countries`: `$this->enabled_countries ?? ['IT']`
  - `webhook_url`: `url($this->webhookPath())`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/store-events`

- **Route Name**: `openapi-invoice.store-events.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `POST /api/v1/openapi-invoice/store-events/sync`

- **Route Name**: `openapi-invoice.store-events.sync`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@syncEvents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->syncEvents(array_filter($request->only(['store_id', 'fiscal_id']))), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/store-events/{id}`

- **Route Name**: `openapi-invoice.store-events.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@showEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\StoreEventResource`
  - `id`: `$this->id`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `store_id`: `$this->store_id`
  - `pem_serial`: `$this->pem_serial`
  - `action`: `$this->action`
  - `request_data`: `$this->request_data`
  - `response`: `$this->response`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/openapi-invoice/stores/{storeId}`

- **Route Name**: `openapi-invoice.stores.discard`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@discard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `storeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\DiscardStoreRequest`
  - **Regole**:
    - `reason`: `['sometimes', 'nullable', Rule::in(['pem-hardware-problems', 'pem-software-problems', 'pem-communication-problems', 'pem-lifecycle-end', 'contract-terminated', 'integrity-failure', 'other'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->discard($storeId, $request->validated('reason')), $this->message('store_discarded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/stores/{storeId}/actions/{action}`

- **Route Name**: `openapi-invoice.stores.action`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@action`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `storeId`, `action`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\StoreActionRequest`
  - **Regole**:
    - `__raw__`: `$common = ['fiscal_id' => ['sometimes', 'nullable', 'string', 'max:40']];
return $common + match ((string) $this->route('action')) {
    'emergency-report' => ['outage_started_at' => ['required', 'date'], 'reason' => ['required', Rule::in(['pem-software-problems', 'pem-hardware-problems'])], 'notes' => ['sometimes', 'nullable', 'string', 'max:1000']],
    'offline-communication' => ['start_at' => ['required', 'date'], 'end_at' => ['required', 'date', 'after_or_equal:start_at']],
    'inactivity-communication' => ['datetime' => ['required', 'date'], 'documents_count' => ['required', 'integer', 'min:0'], 'cash_payment_amount' => ['sometimes', 'nullable', 'string'], 'electronic_payment_amount' => ['sometimes', 'nullable', 'string'], 'discount' => ['sometimes', 'nullable', 'string'], 'ticket_restaurant_payment_amount' => ['sometimes', 'nullable', 'string'], 'ticket_restaurant_quantity' => ['sometimes', 'integer', 'min:0'], 'entries' => ['required', 'array', 'min:1'], 'entries.*.partial_amount' => ['required', 'string'], 'entries.*.vat_rate_code' => ['sometimes', 'nullable', 'string', 'max:10'], 'entries.*.vat_amount' => ['sometimes', 'nullable', 'string'], 'entries.*.simplified_vat_allocation' => ['sometimes', 'boolean'], 'entries.*.ateco_code' => ['sometimes', 'nullable', 'string', 'max:20']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\StoreEventResource`
  - `id`: `$this->id`
  - `remote_id`: `$this->remote_id`
  - `fiscal_id`: `$this->fiscal_id`
  - `store_id`: `$this->store_id`
  - `pem_serial`: `$this->pem_serial`
  - `action`: `$this->action`
  - `request_data`: `$this->request_data`
  - `response`: `$this->response`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/openapi-invoice/stores/{storeId}/activate`

- **Route Name**: `openapi-invoice.stores.activate`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\StoreController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `storeId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\ActivateStoreRequest`
  - **Regole**:
    - `years`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:10']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->activate($storeId, $request->validated('years')), $this->message('store_activated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi-invoice/webhook-events`

- **Route Name**: `openapi-invoice.webhook-events.index`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\LogController@webhookEvents`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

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

### `GET|HEAD /api/v1/openapi-invoice/webhook-events/{id}`

- **Route Name**: `openapi-invoice.webhook-events.show`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\LogController@showWebhookEvent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\WebhookEventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `resource`: `$this->resource->getAttribute('resource')`
  - `remote_id`: `$this->remote_id`
  - `status`: `$this->status->value`
  - `attempts`: `$this->attempts`
  - `payload`: `$this->payload`
  - `error_message`: `$this->error_message`
  - `received_at`: `$this->received_at->toIso8601String()`
  - `processed_at`: `$this->processed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/openapi-invoice/webhook-events/{id}/reprocess`

- **Route Name**: `openapi-invoice.webhook-events.reprocess`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\LogController@reprocess`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:openapi_invoice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\NoInputRequest`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OpenApiInvoice\Http\Resources\WebhookEventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `resource`: `$this->resource->getAttribute('resource')`
  - `remote_id`: `$this->remote_id`
  - `status`: `$this->status->value`
  - `attempts`: `$this->attempts`
  - `payload`: `$this->payload`
  - `error_message`: `$this->error_message`
  - `received_at`: `$this->received_at->toIso8601String()`
  - `processed_at`: `$this->processed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/openapi-invoice/{slug}`

- **Route Name**: `webhooks.openapi-invoice`
- **Action**: `Modules\OpenApiInvoice\Http\Controllers\WebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OpenApiInvoice\Http\Requests\WebhookRequest`
  - **Regole**:
    - `data`: `['sometimes', 'nullable']`
    - `event`: `['sometimes', 'nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse($webhooks->receive($slug, $request, $body), __('openapi_invoice.messages.webhook_received'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

