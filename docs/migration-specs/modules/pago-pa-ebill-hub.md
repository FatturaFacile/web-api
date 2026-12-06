# Modulo: PAGO PA EBILL HUB

Totale endpoint: **43**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/fiscal/ebill/billers` | `ebill-hub.billers.index` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/billers` | `ebill-hub.billers.store` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/billers/{id}` | `ebill-hub.billers.show` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `PUT` | `/api/v1/fiscal/ebill/billers/{id}` | `ebill-hub.billers.update` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `DELETE` | `/api/v1/fiscal/ebill/billers/{id}` | `ebill-hub.billers.destroy` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/billers/{id}/test-connection` | `ebill-hub.billers.test-connection` | `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/dictionary` | `ebill-hub.dictionary` | `Modules\PagoPaEbillHub\Http\Controllers\DictionaryController@ebill` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/recipients` | `ebill-hub.recipients.index` | `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/recipients/by-customer/{customerId}` | `ebill-hub.recipients.by-customer` | `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@byCustomer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/recipients/lookup` | `ebill-hub.recipients.lookup` | `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/transmissions` | `ebill-hub.transmissions.index` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/transmissions/by-invoice/{invoiceId}` | `ebill-hub.transmissions.by-invoice` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@byInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/transmissions/dispatch` | `ebill-hub.transmissions.dispatch` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@dispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/transmissions/sync` | `ebill-hub.transmissions.sync` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/ebill/transmissions/{id}` | `ebill-hub.transmissions.show` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/transmissions/{id}/fallback` | `ebill-hub.transmissions.fallback` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@fallback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/ebill/transmissions/{id}/redispatch` | `ebill-hub.transmissions.redispatch` | `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@redispatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/configs` | `pagopa.configs.index` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/configs` | `pagopa.configs.store` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/configs/{id}` | `pagopa.configs.show` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `PUT` | `/api/v1/fiscal/pagopa/configs/{id}` | `pagopa.configs.update` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `DELETE` | `/api/v1/fiscal/pagopa/configs/{id}` | `pagopa.configs.destroy` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/configs/{id}/test-connection` | `pagopa.configs.test-connection` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/debt-positions` | `pagopa.debt-positions.index` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/debt-positions` | `pagopa.debt-positions.store` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/debt-positions/by-invoice/{invoiceId}` | `pagopa.debt-positions.by-invoice` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@byInvoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/debt-positions/export` | `pagopa.debt-positions.export` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/debt-positions/publish-batch` | `pagopa.debt-positions.publish-batch` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@publishBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/debt-positions/{id}` | `pagopa.debt-positions.show` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/debt-positions/{id}/cancel` | `pagopa.debt-positions.cancel` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/debt-positions/{id}/notice` | `pagopa.debt-positions.notice` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@notice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/debt-positions/{id}/notify-app-io` | `pagopa.debt-positions.notify-app-io` | `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@notifyAppIo` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/dictionary` | `pagopa.dictionary` | `Modules\PagoPaEbillHub\Http\Controllers\DictionaryController@pagopa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/fdr-flows` | `pagopa.fdr-flows.index` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@flows` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/fdr-flows/import` | `pagopa.fdr-flows.import` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@importFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/fdr-flows/{id}` | `pagopa.fdr-flows.show` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@showFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/fdr-flows/{id}/reconcile` | `pagopa.fdr-flows.reconcile` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@reconcileFlow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/reconciliation/board` | `pagopa.reconciliation.board` | `Modules\PagoPaEbillHub\Http\Controllers\ReconciliationBoardController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/reconciliation/manual` | `pagopa.reconciliation.manual` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@manual` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `GET|HEAD` | `/api/v1/fiscal/pagopa/rt-receipts` | `pagopa.rt-receipts.index` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@receipts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/fiscal/pagopa/rt-receipts` | `pagopa.rt-receipts.ingest` | `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@ingestReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill` |
| `POST` | `/api/v1/webhooks/ebill-hub/{slug}` | `webhooks.ebill-hub` | `Modules\PagoPaEbillHub\Http\Controllers\EbillHubWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |
| `POST` | `/api/v1/webhooks/pagopa/{slug}` | `webhooks.pagopa` | `Modules\PagoPaEbillHub\Http\Controllers\PagoPaWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/fiscal/ebill/billers`

- **Route Name**: `ebill-hub.billers.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/fiscal/ebill/billers`

- **Route Name**: `ebill-hub.billers.store`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\SaveBillerProfileRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid', $this->inTenant('companies')]`
    - `biller_id`: `[$required, 'string', 'max:20']`
    - `biller_name`: `[$required, 'string', 'max:160']`
    - `uid_che`: `['nullable', 'string', 'max:20']`
    - `vat_number_che`: `['nullable', 'string', 'max:20']`
    - `network_partner`: `['sometimes', Rule::enum(EbillNetwork::class)]`
    - `provider`: `['sometimes', Rule::in(EbillProvider::values())]`
    - `api_base_url`: `['nullable', 'url:https', 'max:255']`
    - `client_id`: `['nullable', 'string', 'max:190']`
    - `client_secret`: `['nullable', 'string', 'max:500']`
    - `signing_certificate_pem`: `['nullable', 'string', 'max:20000']`
    - `private_key_pem`: `['nullable', 'string', 'max:20000']`
    - `default_iban`: `['nullable', 'string', 'regex:/^CH\d{2}[A-Za-z0-9 ]{15,28}$/i']`
    - `default_qr_iban`: `['nullable', 'string', 'regex:/^(CH|LI)\d{2}[A-Za-z0-9 ]{15,28}$/i']`
    - `standing_approval_enabled`: `['sometimes', 'boolean']`
    - `fallback_channel`: `['sometimes', Rule::enum(FallbackChannel::class)]`
    - `fallback_delay_hours`: `['sometimes', 'integer', 'min:0', 'max:720']`
    - `attach_courtesy_pdf`: `['sometimes', 'boolean']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:200']`
    - `active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillBillerResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `company_name`: `$this->whenLoaded('company', fn() => $this->company?->legal_name)`
  - `biller_id`: `$this->biller_id`
  - `biller_name`: `$this->biller_name`
  - `uid_che`: `$this->uid_che`
  - `vat_number_che`: `$this->vat_number_che`
  - `network_partner`: `$this->network_partner->value`
  - `provider`: `$this->provider`
  - `api_base_url`: `$this->api_base_url`
  - `has_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `certificate_expires_at`: `$this->certificate_expires_at?->toIso8601String()`
  - `default_iban`: `$this->default_iban`
  - `default_qr_iban`: `$this->default_qr_iban`
  - `standing_approval_enabled`: `$this->standing_approval_enabled`
  - `fallback_channel`: `$this->fallback_channel->value`
  - `fallback_delay_hours`: `$this->fallback_delay_hours`
  - `webhook_path`: `$this->webhookPath()`
  - `active`: `$this->active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/billers/{id}`

- **Route Name**: `ebill-hub.billers.show`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillBillerResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `company_name`: `$this->whenLoaded('company', fn() => $this->company?->legal_name)`
  - `biller_id`: `$this->biller_id`
  - `biller_name`: `$this->biller_name`
  - `uid_che`: `$this->uid_che`
  - `vat_number_che`: `$this->vat_number_che`
  - `network_partner`: `$this->network_partner->value`
  - `provider`: `$this->provider`
  - `api_base_url`: `$this->api_base_url`
  - `has_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `certificate_expires_at`: `$this->certificate_expires_at?->toIso8601String()`
  - `default_iban`: `$this->default_iban`
  - `default_qr_iban`: `$this->default_qr_iban`
  - `standing_approval_enabled`: `$this->standing_approval_enabled`
  - `fallback_channel`: `$this->fallback_channel->value`
  - `fallback_delay_hours`: `$this->fallback_delay_hours`
  - `webhook_path`: `$this->webhookPath()`
  - `active`: `$this->active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal/ebill/billers/{id}`

- **Route Name**: `ebill-hub.billers.update`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\SaveBillerProfileRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid', $this->inTenant('companies')]`
    - `biller_id`: `[$required, 'string', 'max:20']`
    - `biller_name`: `[$required, 'string', 'max:160']`
    - `uid_che`: `['nullable', 'string', 'max:20']`
    - `vat_number_che`: `['nullable', 'string', 'max:20']`
    - `network_partner`: `['sometimes', Rule::enum(EbillNetwork::class)]`
    - `provider`: `['sometimes', Rule::in(EbillProvider::values())]`
    - `api_base_url`: `['nullable', 'url:https', 'max:255']`
    - `client_id`: `['nullable', 'string', 'max:190']`
    - `client_secret`: `['nullable', 'string', 'max:500']`
    - `signing_certificate_pem`: `['nullable', 'string', 'max:20000']`
    - `private_key_pem`: `['nullable', 'string', 'max:20000']`
    - `default_iban`: `['nullable', 'string', 'regex:/^CH\d{2}[A-Za-z0-9 ]{15,28}$/i']`
    - `default_qr_iban`: `['nullable', 'string', 'regex:/^(CH|LI)\d{2}[A-Za-z0-9 ]{15,28}$/i']`
    - `standing_approval_enabled`: `['sometimes', 'boolean']`
    - `fallback_channel`: `['sometimes', Rule::enum(FallbackChannel::class)]`
    - `fallback_delay_hours`: `['sometimes', 'integer', 'min:0', 'max:720']`
    - `attach_courtesy_pdf`: `['sometimes', 'boolean']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:200']`
    - `active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillBillerResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `company_name`: `$this->whenLoaded('company', fn() => $this->company?->legal_name)`
  - `biller_id`: `$this->biller_id`
  - `biller_name`: `$this->biller_name`
  - `uid_che`: `$this->uid_che`
  - `vat_number_che`: `$this->vat_number_che`
  - `network_partner`: `$this->network_partner->value`
  - `provider`: `$this->provider`
  - `api_base_url`: `$this->api_base_url`
  - `has_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `certificate_expires_at`: `$this->certificate_expires_at?->toIso8601String()`
  - `default_iban`: `$this->default_iban`
  - `default_qr_iban`: `$this->default_qr_iban`
  - `standing_approval_enabled`: `$this->standing_approval_enabled`
  - `fallback_channel`: `$this->fallback_channel->value`
  - `fallback_delay_hours`: `$this->fallback_delay_hours`
  - `webhook_path`: `$this->webhookPath()`
  - `active`: `$this->active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal/ebill/billers/{id}`

- **Route Name**: `ebill-hub.billers.destroy`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('biller_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/billers/{id}/test-connection`

- **Route Name**: `ebill-hub.billers.test-connection`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillBillerController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->testConnection($id), $this->message('connection_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/dictionary`

- **Route Name**: `ebill-hub.dictionary`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DictionaryController@ebill`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['networks' => EbillNetwork::values(), 'fallback_channels' => FallbackChannel::values(), 'subscription_statuses' => SubscriptionStatus::values(), 'transmission_statuses' => HubTransmissionStatus::values(), 'providers' => EbillProvider::values(), 'companies' => $this->companies()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/recipients`

- **Route Name**: `ebill-hub.recipients.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($filters[$field]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/recipients/by-customer/{customerId}`

- **Route Name**: `ebill-hub.recipients.by-customer`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@byCustomer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `customerId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `ebill_account_id`: `$this->ebill_account_id`
  - `lookup_email`: `$this->lookup_email`
  - `lookup_uid`: `$this->lookup_uid`
  - `subscription_status`: `$this->subscription_status->value`
  - `standing_approval_active`: `$this->standing_approval_active`
  - `last_verified_at`: `$this->last_verified_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/recipients/lookup`

- **Route Name**: `ebill-hub.recipients.lookup`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillRecipientController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\LookupRecipientRequest`
  - **Regole**:
    - `biller_profile_id`: `['required', 'uuid', $this->inTenant('ebill_biller_profiles')]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts'), 'required_without_all:email,uid,ebill_account_id']`
    - `email`: `['nullable', 'email:rfc', 'max:190']`
    - `uid`: `['nullable', 'string', 'max:20']`
    - `ebill_account_id`: `['nullable', 'string', 'max:40']`
    - `force_refresh`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillSubscriptionResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `ebill_account_id`: `$this->ebill_account_id`
  - `lookup_email`: `$this->lookup_email`
  - `lookup_uid`: `$this->lookup_uid`
  - `subscription_status`: `$this->subscription_status->value`
  - `standing_approval_active`: `$this->standing_approval_active`
  - `last_verified_at`: `$this->last_verified_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/transmissions`

- **Route Name**: `ebill-hub.transmissions.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `GET|HEAD /api/v1/fiscal/ebill/transmissions/by-invoice/{invoiceId}`

- **Route Name**: `ebill-hub.transmissions.by-invoice`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@byInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `invoiceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `biller_name`: `$this->whenLoaded('billerProfile', fn() => $this->resource->getRelation('billerProfile')?->biller_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `customer_id`: `$this->contact_id`
  - `customer_name`: `$contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name . ' ' . $contact->last_name)))`
  - `transaction_id`: `$this->six_transaction_id`
  - `ebill_account_id`: `$this->recipient_id === 'none' ? null : $this->recipient_id`
  - `status`: `HubStatusMapper::of($this->resource)->value`
  - `rejection_reason_code`: `$this->rejection_code`
  - `rejection_reason_text`: `$this->rejection_reason`
  - `fallback_method`: `$this->fallback_method`
  - `fallback_executed_at`: `$this->fallback_executed_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['event_type' => $event->event_type, 'occurred_at' => $event->occurred_at->toIso8601String(), 'payload' => $event->details])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/transmissions/dispatch`

- **Route Name**: `ebill-hub.transmissions.dispatch`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@dispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\DispatchEbillRequest`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', $this->inTenant('invoices')]`
    - `biller_profile_id`: `['nullable', 'uuid', $this->inTenant('ebill_biller_profiles')]`
    - `force_fallback`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `biller_name`: `$this->whenLoaded('billerProfile', fn() => $this->resource->getRelation('billerProfile')?->biller_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `customer_id`: `$this->contact_id`
  - `customer_name`: `$contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name . ' ' . $contact->last_name)))`
  - `transaction_id`: `$this->six_transaction_id`
  - `ebill_account_id`: `$this->recipient_id === 'none' ? null : $this->recipient_id`
  - `status`: `HubStatusMapper::of($this->resource)->value`
  - `rejection_reason_code`: `$this->rejection_code`
  - `rejection_reason_text`: `$this->rejection_reason`
  - `fallback_method`: `$this->fallback_method`
  - `fallback_executed_at`: `$this->fallback_executed_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['event_type' => $event->event_type, 'occurred_at' => $event->occurred_at->toIso8601String(), 'payload' => $event->details])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/transmissions/sync`

- **Route Name**: `ebill-hub.transmissions.sync`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($sync->syncCurrentTenant(), $this->message('synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/ebill/transmissions/{id}`

- **Route Name**: `ebill-hub.transmissions.show`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `biller_name`: `$this->whenLoaded('billerProfile', fn() => $this->resource->getRelation('billerProfile')?->biller_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `customer_id`: `$this->contact_id`
  - `customer_name`: `$contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name . ' ' . $contact->last_name)))`
  - `transaction_id`: `$this->six_transaction_id`
  - `ebill_account_id`: `$this->recipient_id === 'none' ? null : $this->recipient_id`
  - `status`: `HubStatusMapper::of($this->resource)->value`
  - `rejection_reason_code`: `$this->rejection_code`
  - `rejection_reason_text`: `$this->rejection_reason`
  - `fallback_method`: `$this->fallback_method`
  - `fallback_executed_at`: `$this->fallback_executed_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['event_type' => $event->event_type, 'occurred_at' => $event->occurred_at->toIso8601String(), 'payload' => $event->details])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/transmissions/{id}/fallback`

- **Route Name**: `ebill-hub.transmissions.fallback`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@fallback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `biller_name`: `$this->whenLoaded('billerProfile', fn() => $this->resource->getRelation('billerProfile')?->biller_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `customer_id`: `$this->contact_id`
  - `customer_name`: `$contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name . ' ' . $contact->last_name)))`
  - `transaction_id`: `$this->six_transaction_id`
  - `ebill_account_id`: `$this->recipient_id === 'none' ? null : $this->recipient_id`
  - `status`: `HubStatusMapper::of($this->resource)->value`
  - `rejection_reason_code`: `$this->rejection_code`
  - `rejection_reason_text`: `$this->rejection_reason`
  - `fallback_method`: `$this->fallback_method`
  - `fallback_executed_at`: `$this->fallback_executed_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['event_type' => $event->event_type, 'occurred_at' => $event->occurred_at->toIso8601String(), 'payload' => $event->details])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/ebill/transmissions/{id}/redispatch`

- **Route Name**: `ebill-hub.transmissions.redispatch`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillTransmissionController@redispatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `biller_profile_id`: `$this->biller_profile_id`
  - `biller_name`: `$this->whenLoaded('billerProfile', fn() => $this->resource->getRelation('billerProfile')?->biller_name)`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `customer_id`: `$this->contact_id`
  - `customer_name`: `$contact === null ? null : trim((string) ($contact->company_name ?: trim($contact->first_name . ' ' . $contact->last_name)))`
  - `transaction_id`: `$this->six_transaction_id`
  - `ebill_account_id`: `$this->recipient_id === 'none' ? null : $this->recipient_id`
  - `status`: `HubStatusMapper::of($this->resource)->value`
  - `rejection_reason_code`: `$this->rejection_code`
  - `rejection_reason_text`: `$this->rejection_reason`
  - `fallback_method`: `$this->fallback_method`
  - `fallback_executed_at`: `$this->fallback_executed_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `events`: `$this->whenLoaded('events', fn() => $this->events->map(static fn($event): array => ['event_type' => $event->event_type, 'occurred_at' => $event->occurred_at->toIso8601String(), 'payload' => $event->details])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($transmission->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::FailedTechnical, EbillTransmissionStatus::Cancelled], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/configs`

- **Route Name**: `pagopa.configs.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/fiscal/pagopa/configs`

- **Route Name**: `pagopa.configs.store`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\SavePagoPaConfigRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid', $this->inTenant('companies')]`
    - `creditor_fiscal_code`: `[$required, 'string', 'regex:/^\d{11}$/']`
    - `creditor_name`: `[$required, 'string', 'max:160']`
    - `station_id`: `[$required, 'string', 'max:40', Rule::unique('pagopa_intermediary_configs', 'station_id')->where('tenant_id', $this->tenantId())->where('creditor_fiscal_code', (string) $this->input('creditor_fiscal_code'))->ignore($ignore)]`
    - `intermediary_id`: `[$required, 'string', 'max:40']`
    - `application_code`: `['sometimes', 'string', 'regex:/^\d{2}$/']`
    - `aux_digit`: `[$required, Rule::enum(AuxDigit::class)]`
    - `segregation_code`: `['nullable', 'string', 'regex:/^\d{2}$/', Rule::requiredIf(fn(): bool => (string) $this->input('aux_digit') === AuxDigit::Aux3->value)]`
    - `cbill_code`: `['nullable', 'string', 'max:8', 'regex:/^[A-Za-z0-9]+$/']`
    - `transport`: `['sometimes', Rule::enum(PagoPaTransport::class)]`
    - `provider`: `['sometimes', Rule::enum(PagoPaProvider::class)]`
    - `gpd_base_url`: `['nullable', 'url:https', 'max:255']`
    - `aca_base_url`: `['nullable', 'url:https', 'max:255']`
    - `fdr_base_url`: `['nullable', 'url:https', 'max:255']`
    - `api_key`: `['nullable', 'string', 'max:500']`
    - `mtls_certificate_pem`: `['nullable', 'string', 'max:20000']`
    - `mtls_private_key_pem`: `['nullable', 'string', 'max:20000']`
    - `app_io_service_id`: `['nullable', 'string', 'max:80']`
    - `app_io_api_key`: `['nullable', 'string', 'max:500']`
    - `default_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `secondary_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `split_rules`: `['nullable', 'array', 'max:4']`
    - `split_rules.*.iban`: `['required', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `split_rules.*.label`: `['nullable', 'string', 'max:80']`
    - `split_rules.*.kind`: `['required', Rule::enum(SplitKind::class)]`
    - `split_rules.*.percentage`: `['nullable', 'numeric', 'gt:0', 'lt:100']`
    - `split_rules.*.amount_cents`: `['nullable', 'integer', 'gt:0']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:200']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\PagoPaConfigResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_name`: `$this->creditor_name`
  - `station_id`: `$this->station_id`
  - `intermediary_id`: `$this->intermediary_id`
  - `application_code`: `$this->application_code`
  - `aux_digit`: `$this->aux_digit->value`
  - `segregation_code`: `$this->segregation_code`
  - `cbill_code`: `$this->cbill_code`
  - `transport`: `$this->transport->value`
  - `provider`: `$this->provider->value`
  - `gpd_base_url`: `$this->gpd_base_url`
  - `aca_base_url`: `$this->aca_base_url`
  - `fdr_base_url`: `$this->fdr_base_url`
  - `has_credentials`: `$this->api_key !== null && $this->api_key !== ''`
  - `app_io_service_id`: `$this->app_io_service_id`
  - `has_app_io_key`: `$this->app_io_api_key !== null && $this->app_io_api_key !== ''`
  - `default_iban`: `$this->default_iban`
  - `secondary_iban`: `$this->secondary_iban`
  - `split_rules`: `$this->split_rules ?? []`
  - `webhook_path`: `$this->webhookPath()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/configs/{id}`

- **Route Name**: `pagopa.configs.show`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\PagoPaConfigResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_name`: `$this->creditor_name`
  - `station_id`: `$this->station_id`
  - `intermediary_id`: `$this->intermediary_id`
  - `application_code`: `$this->application_code`
  - `aux_digit`: `$this->aux_digit->value`
  - `segregation_code`: `$this->segregation_code`
  - `cbill_code`: `$this->cbill_code`
  - `transport`: `$this->transport->value`
  - `provider`: `$this->provider->value`
  - `gpd_base_url`: `$this->gpd_base_url`
  - `aca_base_url`: `$this->aca_base_url`
  - `fdr_base_url`: `$this->fdr_base_url`
  - `has_credentials`: `$this->api_key !== null && $this->api_key !== ''`
  - `app_io_service_id`: `$this->app_io_service_id`
  - `has_app_io_key`: `$this->app_io_api_key !== null && $this->app_io_api_key !== ''`
  - `default_iban`: `$this->default_iban`
  - `secondary_iban`: `$this->secondary_iban`
  - `split_rules`: `$this->split_rules ?? []`
  - `webhook_path`: `$this->webhookPath()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal/pagopa/configs/{id}`

- **Route Name**: `pagopa.configs.update`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\SavePagoPaConfigRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid', $this->inTenant('companies')]`
    - `creditor_fiscal_code`: `[$required, 'string', 'regex:/^\d{11}$/']`
    - `creditor_name`: `[$required, 'string', 'max:160']`
    - `station_id`: `[$required, 'string', 'max:40', Rule::unique('pagopa_intermediary_configs', 'station_id')->where('tenant_id', $this->tenantId())->where('creditor_fiscal_code', (string) $this->input('creditor_fiscal_code'))->ignore($ignore)]`
    - `intermediary_id`: `[$required, 'string', 'max:40']`
    - `application_code`: `['sometimes', 'string', 'regex:/^\d{2}$/']`
    - `aux_digit`: `[$required, Rule::enum(AuxDigit::class)]`
    - `segregation_code`: `['nullable', 'string', 'regex:/^\d{2}$/', Rule::requiredIf(fn(): bool => (string) $this->input('aux_digit') === AuxDigit::Aux3->value)]`
    - `cbill_code`: `['nullable', 'string', 'max:8', 'regex:/^[A-Za-z0-9]+$/']`
    - `transport`: `['sometimes', Rule::enum(PagoPaTransport::class)]`
    - `provider`: `['sometimes', Rule::enum(PagoPaProvider::class)]`
    - `gpd_base_url`: `['nullable', 'url:https', 'max:255']`
    - `aca_base_url`: `['nullable', 'url:https', 'max:255']`
    - `fdr_base_url`: `['nullable', 'url:https', 'max:255']`
    - `api_key`: `['nullable', 'string', 'max:500']`
    - `mtls_certificate_pem`: `['nullable', 'string', 'max:20000']`
    - `mtls_private_key_pem`: `['nullable', 'string', 'max:20000']`
    - `app_io_service_id`: `['nullable', 'string', 'max:80']`
    - `app_io_api_key`: `['nullable', 'string', 'max:500']`
    - `default_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `secondary_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `split_rules`: `['nullable', 'array', 'max:4']`
    - `split_rules.*.iban`: `['required', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `split_rules.*.label`: `['nullable', 'string', 'max:80']`
    - `split_rules.*.kind`: `['required', Rule::enum(SplitKind::class)]`
    - `split_rules.*.percentage`: `['nullable', 'numeric', 'gt:0', 'lt:100']`
    - `split_rules.*.amount_cents`: `['nullable', 'integer', 'gt:0']`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:200']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\PagoPaConfigResource`
  - `id`: `$this->id`
  - `company_id`: `$this->company_id`
  - `creditor_fiscal_code`: `$this->creditor_fiscal_code`
  - `creditor_name`: `$this->creditor_name`
  - `station_id`: `$this->station_id`
  - `intermediary_id`: `$this->intermediary_id`
  - `application_code`: `$this->application_code`
  - `aux_digit`: `$this->aux_digit->value`
  - `segregation_code`: `$this->segregation_code`
  - `cbill_code`: `$this->cbill_code`
  - `transport`: `$this->transport->value`
  - `provider`: `$this->provider->value`
  - `gpd_base_url`: `$this->gpd_base_url`
  - `aca_base_url`: `$this->aca_base_url`
  - `fdr_base_url`: `$this->fdr_base_url`
  - `has_credentials`: `$this->api_key !== null && $this->api_key !== ''`
  - `app_io_service_id`: `$this->app_io_service_id`
  - `has_app_io_key`: `$this->app_io_api_key !== null && $this->app_io_api_key !== ''`
  - `default_iban`: `$this->default_iban`
  - `secondary_iban`: `$this->secondary_iban`
  - `split_rules`: `$this->split_rules ?? []`
  - `webhook_path`: `$this->webhookPath()`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal/pagopa/configs/{id}`

- **Route Name**: `pagopa.configs.destroy`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('config_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/configs/{id}/test-connection`

- **Route Name**: `pagopa.configs.test-connection`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaConfigController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->testConnection($id), $this->message('connection_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/debt-positions`

- **Route Name**: `pagopa.debt-positions.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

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

### `POST /api/v1/fiscal/pagopa/debt-positions`

- **Route Name**: `pagopa.debt-positions.store`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\StoreDebtPositionRequest`
  - **Regole**:
    - `config_id`: `['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')]`
    - `invoice_id`: `['nullable', 'uuid', $this->inTenant('invoices')]`
    - `customer_id`: `['nullable', 'uuid', $this->inTenant('contacts')]`
    - `debtor_fiscal_code`: `['nullable', 'string', 'max:16', 'regex:/^[A-Za-z0-9]{11,16}$/']`
    - `debtor_full_name`: `[Rule::requiredIf(fn(): bool => $this->input('invoice_id') === null && $this->input('customer_id') === null), 'nullable', 'string', 'max:160']`
    - `amount_cents`: `[Rule::requiredIf(fn(): bool => $this->input('invoice_id') === null), 'nullable', 'integer', 'min:1', 'max:99999999999']`
    - `causale`: `['nullable', 'string', 'max:140']`
    - `due_date`: `[Rule::requiredIf(fn(): bool => $this->input('invoice_id') === null), 'nullable', 'date']`
    - `validity_date`: `['nullable', 'date', 'after_or_equal:due_date']`
    - `installments`: `['nullable', 'array', 'min:2', 'max:60']`
    - `installments.*.amount_cents`: `['required', 'integer', 'min:1']`
    - `installments.*.due_date`: `['required', 'date']`
    - `splits`: `['nullable', 'array', 'max:4']`
    - `splits.*.iban`: `['required', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `splits.*.label`: `['nullable', 'string', 'max:80']`
    - `splits.*.kind`: `['required', Rule::enum(SplitKind::class)]`
    - `splits.*.percentage`: `['nullable', 'numeric', 'gt:0', 'lt:100']`
    - `splits.*.amount_cents`: `['nullable', 'integer', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/debt-positions/by-invoice/{invoiceId}`

- **Route Name**: `pagopa.debt-positions.by-invoice`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@byInvoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `invoiceId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/debt-positions/export`

- **Route Name**: `pagopa.debt-positions.export`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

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

### `POST /api/v1/fiscal/pagopa/debt-positions/publish-batch`

- **Route Name**: `pagopa.debt-positions.publish-batch`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@publishBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\PublishBatchRequest`
  - **Regole**:
    - `config_id`: `['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')]`
    - `ids`: `['nullable', 'array', 'max:200', 'required_without:invoice_ids']`
    - `ids.*`: `['uuid', $this->inTenant('pagopa_debt_positions')]`
    - `invoice_ids`: `['nullable', 'array', 'max:200', 'required_without:ids']`
    - `invoice_ids.*`: `['uuid', $this->inTenant('invoices')]`
    - `notify_app_io`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/debt-positions/{id}`

- **Route Name**: `pagopa.debt-positions.show`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/debt-positions/{id}/cancel`

- **Route Name**: `pagopa.debt-positions.cancel`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['installments', 'config']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/debt-positions/{id}/notice`

- **Route Name**: `pagopa.debt-positions.notice`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@notice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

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

### `POST /api/v1/fiscal/pagopa/debt-positions/{id}/notify-app-io`

- **Route Name**: `pagopa.debt-positions.notify-app-io`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DebtPositionController@notifyAppIo`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['installments', 'config']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/dictionary`

- **Route Name**: `pagopa.dictionary`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\DictionaryController@pagopa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['aux_digits' => AuxDigit::values(), 'gpd_statuses' => GpdSyncStatus::values(), 'payment_statuses' => PaymentStatus::values(), 'fdr_statuses' => FdrStatus::values(), 'installment_statuses' => InstallmentStatus::values(), 'transports' => PagoPaTransport::values(), 'providers' => PagoPaProvider::values(), 'split_kinds' => SplitKind::values(), 'companies' => $this->companies()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/fdr-flows`

- **Route Name**: `pagopa.fdr-flows.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@flows`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($filters[$field]))`
  - Branch: `if (!empty($filters['from']))`
  - Branch: `if (!empty($filters['to']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/fdr-flows/import`

- **Route Name**: `pagopa.fdr-flows.import`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@importFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\IngestPayloadRequest`
  - **Regole**:
    - `config_id`: `['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')]`
    - `format`: `['sometimes', Rule::in(['xml', 'json'])]`
    - `payload`: `['required_without:file', 'nullable', 'string', 'max:2000000']`
    - `file`: `['required_without:payload', 'nullable', 'file', 'max:5120', 'mimes:xml,json,txt']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource`
  - `id`: `$this->id`
  - `flow_id`: `$this->flow_id`
  - `flow_date`: `$this->flow_date->toDateString()`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `iur`: `$this->iur`
  - `regulation_date`: `$this->regulation_date?->toDateString()`
  - `total_payments_count`: `$this->total_payments_count`
  - `total_amount_cents`: `$this->total_amount_cents`
  - `matched_bank_transaction_id`: `$this->matched_bank_transaction_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
  - `discrepancy_cents`: `$this->discrepancy_cents`
  - `discrepancy_notes`: `$this->discrepancy_notes ?? []`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'iuv' => $item->iuv, 'iur' => $item->iur, 'paid_amount_cents' => $item->paid_amount_cents, 'outcome_code' => $item->outcome_code, 'settlement_date' => $item->settlement_date?->toDateString(), 'debt_position_id' => $item->debt_position_id, 'installment_id' => $item->installment_id, 'match_status' => $item->match_status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/fdr-flows/{id}`

- **Route Name**: `pagopa.fdr-flows.show`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@showFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource`
  - `id`: `$this->id`
  - `flow_id`: `$this->flow_id`
  - `flow_date`: `$this->flow_date->toDateString()`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `iur`: `$this->iur`
  - `regulation_date`: `$this->regulation_date?->toDateString()`
  - `total_payments_count`: `$this->total_payments_count`
  - `total_amount_cents`: `$this->total_amount_cents`
  - `matched_bank_transaction_id`: `$this->matched_bank_transaction_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
  - `discrepancy_cents`: `$this->discrepancy_cents`
  - `discrepancy_notes`: `$this->discrepancy_notes ?? []`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'iuv' => $item->iuv, 'iur' => $item->iur, 'paid_amount_cents' => $item->paid_amount_cents, 'outcome_code' => $item->outcome_code, 'settlement_date' => $item->settlement_date?->toDateString(), 'debt_position_id' => $item->debt_position_id, 'installment_id' => $item->installment_id, 'match_status' => $item->match_status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/fdr-flows/{id}/reconcile`

- **Route Name**: `pagopa.fdr-flows.reconcile`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@reconcileFlow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\ManualReconcileRequest`
  - **Regole**:
    - `fdr_flow_id`: `['sometimes', 'uuid', $this->inTenant('pagopa_fdr_flows')]`
    - `bank_statement_line_id`: `['nullable', 'uuid', $this->inTenant('bank_statement_lines')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource`
  - `id`: `$this->id`
  - `flow_id`: `$this->flow_id`
  - `flow_date`: `$this->flow_date->toDateString()`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `iur`: `$this->iur`
  - `regulation_date`: `$this->regulation_date?->toDateString()`
  - `total_payments_count`: `$this->total_payments_count`
  - `total_amount_cents`: `$this->total_amount_cents`
  - `matched_bank_transaction_id`: `$this->matched_bank_transaction_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
  - `discrepancy_cents`: `$this->discrepancy_cents`
  - `discrepancy_notes`: `$this->discrepancy_notes ?? []`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'iuv' => $item->iuv, 'iur' => $item->iur, 'paid_amount_cents' => $item->paid_amount_cents, 'outcome_code' => $item->outcome_code, 'settlement_date' => $item->settlement_date?->toDateString(), 'debt_position_id' => $item->debt_position_id, 'installment_id' => $item->installment_id, 'match_status' => $item->match_status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/reconciliation/board`

- **Route Name**: `pagopa.reconciliation.board`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReconciliationBoardController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\DebtPositionResource`
  - `id`: `$this->id`
  - `config_id`: `$this->config_id`
  - `company_id`: `$this->company_id`
  - `customer_id`: `$this->customer_id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `cbill_code`: `$this->cbill_code`
  - `causale`: `$this->causale`
  - `debtor_fiscal_code`: `$this->debtor_fiscal_code`
  - `debtor_full_name`: `$this->debtor_full_name`
  - `amount_cents`: `$this->amount_cents`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `currency`: `$this->currency`
  - `due_date`: `$this->due_date->toDateString()`
  - `validity_date`: `$this->validity_date?->toDateString()`
  - `is_installment_plan`: `$this->is_installment_plan`
  - `multi_beneficiary_splits`: `$this->multi_beneficiary_splits ?? []`
  - `gpd_sync_status`: `$this->gpd_sync_status->value`
  - `payment_status`: `$this->payment_status->value`
  - `aca_external_id`: `$this->aca_external_id`
  - `app_io_message_id`: `$this->app_io_message_id`
  - `has_notice_pdf`: `$this->notice_pdf_path !== null`
  - `qr_payload`: `$this->whenLoaded('config', fn() => $this->qrPayload())`
  - `installments`: `$this->whenLoaded('installments', fn() => $this->installments->map(static fn($installment): array => ['id' => $installment->id, 'installment_number' => $installment->installment_number, 'iuv' => $installment->iuv, 'notice_number' => $installment->notice_number, 'amount_cents' => $installment->amount_cents, 'due_date' => $installment->due_date->toDateString(), 'status' => $installment->status->value, 'transfer_breakdown' => $installment->transfer_breakdown ?? []])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource`
  - `id`: `$this->id`
  - `debt_position_id`: `$this->debt_position_id`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `ccp`: `$this->ccp`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `payment_channel`: `$this->payment_channel`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `fee_cents`: `$this->fee_cents`
  - `payment_timestamp`: `$this->payment_timestamp->toIso8601String()`
  - `ledger_entry_id`: `$this->ledger_entry_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource`
  - `id`: `$this->id`
  - `flow_id`: `$this->flow_id`
  - `flow_date`: `$this->flow_date->toDateString()`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `iur`: `$this->iur`
  - `regulation_date`: `$this->regulation_date?->toDateString()`
  - `total_payments_count`: `$this->total_payments_count`
  - `total_amount_cents`: `$this->total_amount_cents`
  - `matched_bank_transaction_id`: `$this->matched_bank_transaction_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
  - `discrepancy_cents`: `$this->discrepancy_cents`
  - `discrepancy_notes`: `$this->discrepancy_notes ?? []`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'iuv' => $item->iuv, 'iur' => $item->iur, 'paid_amount_cents' => $item->paid_amount_cents, 'outcome_code' => $item->outcome_code, 'settlement_date' => $item->settlement_date?->toDateString(), 'debt_position_id' => $item->debt_position_id, 'installment_id' => $item->installment_id, 'match_status' => $item->match_status])->all())`
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\BankCreditResource`
  - `id`: `$this->id`
  - `booking_date`: `$this->booking_date?->toDateString()`
  - `amount_cents`: `(int) round(((float) $this->amount + (float) $this->fee_amount) * 100)`
  - `description`: `$this->description`
  - `reference`: `$this->reference ?? $this->bank_reference`
  - `counterpart_name`: `$this->counterpart_name ?? $this->counterparty_name`
  - `matched_flow_id`: `$this->matched_document_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/reconciliation/manual`

- **Route Name**: `pagopa.reconciliation.manual`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@manual`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\ManualReconcileRequest`
  - **Regole**:
    - `fdr_flow_id`: `['sometimes', 'uuid', $this->inTenant('pagopa_fdr_flows')]`
    - `bank_statement_line_id`: `['nullable', 'uuid', $this->inTenant('bank_statement_lines')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\FdrFlowResource`
  - `id`: `$this->id`
  - `flow_id`: `$this->flow_id`
  - `flow_date`: `$this->flow_date->toDateString()`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `iur`: `$this->iur`
  - `regulation_date`: `$this->regulation_date?->toDateString()`
  - `total_payments_count`: `$this->total_payments_count`
  - `total_amount_cents`: `$this->total_amount_cents`
  - `matched_bank_transaction_id`: `$this->matched_bank_transaction_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`
  - `discrepancy_cents`: `$this->discrepancy_cents`
  - `discrepancy_notes`: `$this->discrepancy_notes ?? []`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(static fn($item): array => ['id' => $item->id, 'iuv' => $item->iuv, 'iur' => $item->iur, 'paid_amount_cents' => $item->paid_amount_cents, 'outcome_code' => $item->outcome_code, 'settlement_date' => $item->settlement_date?->toDateString(), 'debt_position_id' => $item->debt_position_id, 'installment_id' => $item->installment_id, 'match_status' => $item->match_status])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($flowId === '')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal/pagopa/rt-receipts`

- **Route Name**: `pagopa.rt-receipts.index`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@receipts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($this->filters()[$field]))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal/pagopa/rt-receipts`

- **Route Name**: `pagopa.rt-receipts.ingest`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\ReceiptAndFlowController@ingestReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pagopa_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PagoPaEbillHub\Http\Requests\IngestPayloadRequest`
  - **Regole**:
    - `config_id`: `['required', 'uuid', $this->inTenant('pagopa_intermediary_configs')]`
    - `format`: `['sometimes', Rule::in(['xml', 'json'])]`
    - `payload`: `['required_without:file', 'nullable', 'string', 'max:2000000']`
    - `file`: `['required_without:payload', 'nullable', 'file', 'max:5120', 'mimes:xml,json,txt']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource`
  - `id`: `$this->id`
  - `debt_position_id`: `$this->debt_position_id`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `ccp`: `$this->ccp`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `payment_channel`: `$this->payment_channel`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `fee_cents`: `$this->fee_cents`
  - `payment_timestamp`: `$this->payment_timestamp->toIso8601String()`
  - `ledger_entry_id`: `$this->ledger_entry_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/ebill-hub/{slug}`

- **Route Name**: `webhooks.ebill-hub`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\EbillHubWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['type' => 'https://httpstatuses.com/409', 'title' => $e->errorCode(), 'status' => 409, 'detail' => $e->getMessage(), 'code' => $e->errorCode()], 409, ['Content-Type' => 'application/problem+json'])`
- **Inline Response**: `successResponse(['events' => $results], __('pagopa_ebill_hub.messages.webhook_processed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidTransitionException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/pagopa/{slug}`

- **Route Name**: `webhooks.pagopa`
- **Action**: `Modules\PagoPaEbillHub\Http\Controllers\PagoPaWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `slug`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 404)
- **JsonResource**: `Modules\PagoPaEbillHub\Http\Resources\RtReceiptResource`
  - `id`: `$this->id`
  - `debt_position_id`: `$this->debt_position_id`
  - `iuv`: `$this->iuv`
  - `notice_number`: `$this->notice_number`
  - `ccp`: `$this->ccp`
  - `psp_id`: `$this->psp_id`
  - `psp_name`: `$this->psp_name`
  - `payment_channel`: `$this->payment_channel`
  - `paid_amount_cents`: `$this->paid_amount_cents`
  - `fee_cents`: `$this->fee_cents`
  - `payment_timestamp`: `$this->payment_timestamp->toIso8601String()`
  - `ledger_entry_id`: `$this->ledger_entry_id`
  - `reconciliation_status`: `$this->reconciliation_status->value`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($config === null)`
  - Branch: `if ($secret === '' || $given === '' || !hash_equals(hash_hmac('sha256', $request->getContent(), $secret), $given))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

