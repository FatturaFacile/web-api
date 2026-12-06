# Modulo: SWISS EBILL

Totale endpoint: **26**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/swiss-ebill/customers/ebill/bulk-verify` | `swiss-ebill.customers.bulk-verify` | `Modules\SwissEbill\Http\Controllers\ParticipantController@bulkVerify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/customers/{id}/ebill/link` | `swiss-ebill.customers.link` | `Modules\SwissEbill\Http\Controllers\ParticipantController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/customers/{id}/ebill/sync` | `swiss-ebill.customers.sync` | `Modules\SwissEbill\Http\Controllers\ParticipantController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/dashboard` | `swiss-ebill.dashboard` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/invoices/{id}` | `swiss-ebill.invoices.show` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@invoice` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/invoices/{id}/send` | `swiss-ebill.invoices.send` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/issuers` | `swiss-ebill.issuers.index` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/issuers` | `swiss-ebill.issuers.store` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/issuers/{id}` | `swiss-ebill.issuers.show` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `PUT` | `/api/v1/swiss-ebill/issuers/{id}` | `swiss-ebill.issuers.update` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `DELETE` | `/api/v1/swiss-ebill/issuers/{id}` | `swiss-ebill.issuers.destroy` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/issuers/{id}/make-default` | `swiss-ebill.issuers.make-default` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@makeDefault` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/issuers/{id}/rotate-webhook-secret` | `swiss-ebill.issuers.rotate-webhook-secret` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@rotateWebhookSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/issuers/{id}/test-connection` | `swiss-ebill.issuers.test-connection` | `Modules\SwissEbill\Http\Controllers\EbillIssuerController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/participants/lookup` | `swiss-ebill.participants.lookup` | `Modules\SwissEbill\Http\Controllers\ParticipantController@lookup` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/settings` | `swiss-ebill.settings.show` | `Modules\SwissEbill\Http\Controllers\EbillSettingsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `PUT` | `/api/v1/swiss-ebill/settings` | `swiss-ebill.settings.update` | `Modules\SwissEbill\Http\Controllers\EbillSettingsController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/settings/rotate-webhook-secret` | `swiss-ebill.settings.rotate-webhook-secret` | `Modules\SwissEbill\Http\Controllers\EbillSettingsController@rotateWebhookSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/settings/test-connection` | `swiss-ebill.settings.test-connection` | `Modules\SwissEbill\Http\Controllers\EbillSettingsController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/transmissions` | `swiss-ebill.transmissions.index` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/transmissions/{id}` | `swiss-ebill.transmissions.show` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/transmissions/{id}/cancel` | `swiss-ebill.transmissions.cancel` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `GET|HEAD` | `/api/v1/swiss-ebill/transmissions/{id}/payload` | `swiss-ebill.transmissions.payload` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@payload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/transmissions/{id}/retry` | `swiss-ebill.transmissions.retry` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/swiss-ebill/transmissions/{id}/revise` | `swiss-ebill.transmissions.revise` | `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@revise` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill` |
| `POST` | `/api/v1/webhooks/swiss-ebill/{tenantSlug}` | `webhooks.swiss-ebill` | `Modules\SwissEbill\Http\Controllers\EbillWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/swiss-ebill/customers/ebill/bulk-verify`

- **Route Name**: `swiss-ebill.customers.bulk-verify`
- **Action**: `Modules\SwissEbill\Http\Controllers\ParticipantController@bulkVerify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `force_refresh`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\BulkVerifyCustomersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_ids`: `['sometimes', 'array', 'max:5000']`
    - `customer_ids.*`: `['uuid', Rule::exists('contacts', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `force_refresh`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['queued_customers' => count($ids), 'all_customers' => $ids === []], $this->message('bulk_verify_queued'), 202)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `BulkVerifyCustomerEbillJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($setting === null || !$setting->ebill_enabled)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/customers/{id}/ebill/link`

- **Route Name**: `swiss-ebill.customers.link`
- **Action**: `Modules\SwissEbill\Http\Controllers\ParticipantController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `participant_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\LinkParticipantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `participant_id`: `['required', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['customer' => $this->customerData($linked)], $this->message('customer_linked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/customers/{id}/ebill/sync`

- **Route Name**: `swiss-ebill.customers.sync`
- **Action**: `Modules\SwissEbill\Http\Controllers\ParticipantController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `force_refresh` (default: `false`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['customer' => $this->customerData($result['contact']), 'participant' => $result['record']?->toArray()], $this->message('customer_synced'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/dashboard`

- **Route Name**: `swiss-ebill.dashboard`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\ListTransmissionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ebill_status`: `['nullable', Rule::enum(EbillTransmissionStatus::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['nullable', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `channel_type`: `['nullable', Rule::enum(EbillChannelType::class)]`
    - `search`: `['nullable', 'string', 'max:80']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($request->input('from'), $request->input('to')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/invoices/{id}`

- **Route Name**: `swiss-ebill.invoices.show`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@invoice`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/invoices/{id}/send`

- **Route Name**: `swiss-ebill.invoices.send`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\SendEbillInvoiceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issuer_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('ebill_settings', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/issuers`

- **Route Name**: `swiss-ebill.issuers.index`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/issuers`

- **Route Name**: `swiss-ebill.issuers.store`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\SaveEbillIssuerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$stored = is_string($id) ? EbillSetting::query()->whereKey($id)->value('provider') : null;
return $this->settingRules($stored ?? EbillProvider::SandboxSimulator->value);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/issuers/{id}`

- **Route Name**: `swiss-ebill.issuers.show`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/swiss-ebill/issuers/{id}`

- **Route Name**: `swiss-ebill.issuers.update`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\SaveEbillIssuerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$id = $this->route('id');
$stored = is_string($id) ? EbillSetting::query()->whereKey($id)->value('provider') : null;
return $this->settingRules($stored ?? EbillProvider::SandboxSimulator->value);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/swiss-ebill/issuers/{id}`

- **Route Name**: `swiss-ebill.issuers.destroy`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('issuer_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->hasTransmissions()`, `$this->settings->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($issuer->is_default)`
  - Branch: `if ($this->settings->hasTransmissions($issuer))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/issuers/{id}/make-default`

- **Route Name**: `swiss-ebill.issuers.make-default`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@makeDefault`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settings->makeDefault()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/issuers/{id}/rotate-webhook-secret`

- **Route Name**: `swiss-ebill.issuers.rotate-webhook-secret`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@rotateWebhookSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/issuers/{id}/test-connection`

- **Route Name**: `swiss-ebill.issuers.test-connection`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillIssuerController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/participants/lookup`

- **Route Name**: `swiss-ebill.participants.lookup`
- **Action**: `Modules\SwissEbill\Http\Controllers\ParticipantController@lookup`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `lookup_type`
  - `lookup_value`
  - `force_refresh`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\LookupParticipantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lookup_type`: `['required', Rule::in(ParticipantLookupCriteria::TYPES)]`
    - `lookup_value`: `['required', 'string', 'max:120', function (string $attribute, mixed $value, \Closure $fail): void {
    $type = $this->input('lookup_type');
    $valid = match ($type) {
        'uid' => SwissUid::isValid((string) $value),
        'email' => filter_var($value, FILTER_VALIDATE_EMAIL) !== false,
        'iban' => preg_match('/^[A-Z]{2}\d{2}[A-Z0-9]{10,30}$/', strtoupper((string) preg_replace('/\s+/', '', (string) $value))) === 1,
        default => true,
    };
    if (!$valid) {
        $fail('invalid_lookup_value');
    }
}]`
    - `force_refresh`: `['sometimes', 'boolean']`
    - `customer_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($record?->toArray(), $this->message($record === null ? 'participant_not_found' : 'participant_found'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/settings`

- **Route Name**: `swiss-ebill.settings.show`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillSettingsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/swiss-ebill/settings`

- **Route Name**: `swiss-ebill.settings.update`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillSettingsController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\SaveEbillSettingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->settingRules(EbillSetting::query()->orderByDesc('is_default')->orderBy('created_at')->value('provider') ?? EbillProvider::SandboxSimulator->value);`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/settings/rotate-webhook-secret`

- **Route Name**: `swiss-ebill.settings.rotate-webhook-secret`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillSettingsController@rotateWebhookSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/settings/test-connection`

- **Route Name**: `swiss-ebill.settings.test-connection`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillSettingsController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillSettingResource`
  - `id`: `$this->id`
  - `issuer_name`: `$this->issuer_name`
  - `is_default`: `(bool) $this->is_default`
  - `ebill_enabled`: `$this->ebill_enabled`
  - `biller_id`: `$this->biller_id`
  - `provider`: `$this->provider->value`
  - `channel_protocol`: `$this->channel_protocol->value`
  - `api_base_url`: `$this->api_base_url`
  - `client_id`: `$this->client_id`
  - `has_client_secret`: `$this->client_secret !== null && $this->client_secret !== ''`
  - `has_signing_certificate`: `$this->signing_certificate_pem !== null && $this->signing_certificate_pem !== ''`
  - `has_private_key`: `$this->private_key_pem !== null && $this->private_key_pem !== ''`
  - `has_webhook_secret`: `$this->webhook_secret !== null && $this->webhook_secret !== ''`
  - `webhook_secret`: `$this->plainWebhookSecret`
  - `webhook_auth_mode`: `$this->webhook_auth_mode`
  - `webhook_mtls_fingerprint`: `$this->webhook_mtls_fingerprint`
  - `webhook_url`: `url($this->webhookPath())`
  - `auto_send_on_invoice_issue`: `$this->auto_send_on_invoice_issue`
  - `attach_courtesy_pdf`: `$this->attach_courtesy_pdf`
  - `default_ebinterface_version`: `$this->default_ebinterface_version`
  - `last_connection_tested_at`: `$this->last_connection_tested_at?->toIso8601String()`
  - `connection_status`: `$this->connection_status->value`
  - `last_connection_latency_ms`: `$this->last_connection_latency_ms`
  - `last_connection_message`: `$this->last_connection_message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/transmissions`

- **Route Name**: `swiss-ebill.transmissions.index`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\ListTransmissionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `ebill_status`: `['nullable', Rule::enum(EbillTransmissionStatus::class)]`
    - `from`: `['nullable', 'date']`
    - `to`: `['nullable', 'date', 'after_or_equal:from']`
    - `customer_id`: `['nullable', 'uuid']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `channel_type`: `['nullable', Rule::enum(EbillChannelType::class)]`
    - `search`: `['nullable', 'string', 'max:80']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/transmissions/{id}`

- **Route Name**: `swiss-ebill.transmissions.show`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['events', 'invoice:id,invoice_number', 'contact:id,company_name,first_name,last_name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/transmissions/{id}/cancel`

- **Route Name**: `swiss-ebill.transmissions.cancel`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/swiss-ebill/transmissions/{id}/payload`

- **Route Name**: `swiss-ebill.transmissions.payload`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@payload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($transmission->xml_payload === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/transmissions/{id}/retry`

- **Route Name**: `swiss-ebill.transmissions.retry`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/swiss-ebill/transmissions/{id}/revise`

- **Route Name**: `swiss-ebill.transmissions.revise`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillTransmissionController@revise`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:swiss_ebill`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\NoInputRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\SwissEbill\Http\Resources\EbillTransmissionResource`
  - `id`: `$this->id`
  - `invoice_id`: `$this->invoice_id`
  - `invoice_number`: `$this->whenLoaded('invoice', fn() => $this->invoice?->invoice_number)`
  - `contact_id`: `$this->contact_id`
  - `customer_name`: `$this->whenLoaded('contact', fn() => $this->contact !== null ? EbillPreflightService::displayName($this->contact) : null)`
  - `supersedes_id`: `$this->supersedes_id`
  - `status`: `$this->status->value`
  - `channel_type`: `$this->channel_type?->value`
  - `attempt_count`: `$this->attempt_count`
  - `biller_id`: `$this->biller_id`
  - `issuer_setting_id`: `$this->issuer_setting_id`
  - `recipient_id`: `$this->recipient_id`
  - `six_transaction_id`: `$this->six_transaction_id`
  - `submission_timestamp`: `$this->submission_timestamp?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `scheduled_payment_date`: `$this->scheduled_payment_date?->toDateString()`
  - `rejected_at`: `$this->rejected_at?->toIso8601String()`
  - `rejection_code`: `$this->rejection_code`
  - `rejection_reason`: `$this->rejection_reason`
  - `error_code`: `$this->error_code`
  - `error_details`: `$this->error_details`
  - `next_retry_at`: `$this->next_retry_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `camt054_entry_id`: `$this->camt054_entry_id`
  - `settlement_value_date`: `$this->settlement_value_date?->toDateString()`
  - `settled_amount`: `(float) $this->settled_amount`
  - `amount_discrepancy`: `$this->amount_discrepancy !== null ? (float) $this->amount_discrepancy : null`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `invoice_amount`: `(float) $this->invoice_amount`
  - `currency`: `$this->currency`
  - `ebinterface_version`: `$this->ebinterface_version`
  - `xml_sha256`: `$this->xml_sha256`
  - `pdf_sha256`: `$this->pdf_sha256`
  - `pdf_size_bytes`: `$this->pdf_size_bytes`
  - `can_cancel`: `$this->status->canTransitionTo(EbillTransmissionStatus::Cancelled)`
  - `can_retry`: `$this->status === EbillTransmissionStatus::FailedTechnical`
  - `can_revise`: `in_array($this->status, [EbillTransmissionStatus::RejectedByDebtor, EbillTransmissionStatus::Cancelled], true)`
  - `events`: `EbillTransmissionEventResource::collection($this->whenLoaded('events'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\SwissEbill\Http\Resources\EbillTransmissionEventResource`**:
    - `id`: `$this->id`
    - `event_type`: `$this->event_type`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `source`: `$this->source`
    - `gateway_event_id`: `$this->gateway_event_id`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`
    - `details`: `$this->details`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/swiss-ebill/{tenantSlug}`

- **Route Name**: `webhooks.swiss-ebill`
- **Action**: `Modules\SwissEbill\Http\Controllers\EbillWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `tenantSlug`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SwissEbill\Http\Requests\EbillWebhookRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `events`: `['sometimes', 'array', 'max:200']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `response()->json(['type' => 'https://httpstatuses.com/409', 'title' => $e->errorCode(), 'status' => 409, 'detail' => $e->getMessage(), 'code' => $e->errorCode()], 409, ['Content-Type' => 'application/problem+json'])`
- **Inline Response**: `successResponse(['events' => $results], __('swiss_ebill.messages.webhook_processed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (InvalidTransitionException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

