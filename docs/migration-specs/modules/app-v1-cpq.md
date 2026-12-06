# Modulo: APP V1 CPQ

Totale endpoint: **22**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/public/quote-signatures/{token}` | `public.quote-signatures.show` | `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/public/quote-signatures/{token}/pdf` | `public.quote-signatures.pdf` | `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@pdf` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/quote-signatures/{token}/request-changes` | `public.quote-signatures.request-changes` | `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@requestChanges` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/public/quote-signatures/{token}/sign` | `public.quote-signatures.sign` | `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@sign` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/sales/quote-approval-tiers` | `sales.quote-approval-tiers.index` | `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quote-approval-tiers` | `sales.quote-approval-tiers.store` | `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/sales/quote-approval-tiers/{id}` | `sales.quote-approval-tiers.update` | `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/sales/quote-approval-tiers/{id}` | `sales.quote-approval-tiers.destroy` | `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/approvals` | `sales.quotes.approvals.index` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@approvals` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/approvals/approve` | `sales.quotes.approvals.approve` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/approvals/reject` | `sales.quotes.approvals.reject` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/approvals/submit` | `sales.quotes.approvals.submit` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@submitApproval` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/cpq` | `sales.quotes.cpq` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/diff/{otherId}` | `sales.quotes.diff` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@diff` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/margin` | `sales.quotes.margin` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@margin` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/preview-pdf` | `sales.quotes.preview-pdf` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@previewPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/revisions` | `sales.quotes.revisions` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@revisions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/signature-links` | `sales.quotes.signature-links.store` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@createSignatureLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/signature-requests` | `sales.quotes.signature-requests.index` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@signatureRequests` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/signature-requests/{requestId}/revoke` | `sales.quotes.signature-requests.revoke` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@revokeSignatureLink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/sales/quotes/{id}/signature-requests/{requestId}/verify` | `sales.quotes.signature-requests.verify` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@verifySignature` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/sales/quotes/{id}/simulate` | `sales.quotes.simulate` | `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/public/quote-signatures/{token}`

- **Route Name**: `public.quote-signatures.show`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Cpq\PublicQuoteResource`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status`
  - `allow_optional_selection`: `$this->allow_optional_selection`
  - `total_net`: `$this->total_net`
  - `total_tax`: `$this->total_tax`
  - `total_gross`: `$this->total_gross`
  - `items`: `$this->items->map(static fn(QuoteItem $item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => $item->quantity, 'unit_price' => $item->unit_price, 'tax_rate' => $item->tax_rate, 'discount_percentage' => $item->discount_percentage, 'line_total' => $item->line_total, 'is_optional' => $item->is_optional, 'is_selected' => $item->is_selected, 'specs' => is_array($item->configuration_snapshot) ? $item->configuration_snapshot['labels'] ?? [] : []])->values()->all()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Service / Action Calls**: `$this->signatures->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/quote-signatures/{token}/pdf`

- **Route Name**: `public.quote-signatures.pdf`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@pdf`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signatures->resolve()`, `$this->pdf->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/quote-signatures/{token}/request-changes`

- **Route Name**: `public.quote-signatures.request-changes`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@requestChanges`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\RequestQuoteChangesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteSignatureRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `signer_name`: `$this->signer_name`
  - `signer_role`: `$this->signer_role`
  - `purchase_order_number`: `$this->purchase_order_number`
  - `signature_type`: `$this->signature_type`
  - `selected_optional_item_ids`: `$this->selected_optional_item_ids ?? []`
  - `change_request`: `$this->change_request`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `ip_address`: `$this->ip_address`
  - `payload_hash`: `$this->payload_hash`
  - `pdf_hash`: `$this->pdf_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signatures->requestChanges()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/quote-signatures/{token}/sign`

- **Route Name**: `public.quote-signatures.sign`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\PublicQuoteSignatureController@sign`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\SignQuoteOnlineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['required', 'string', 'max:150']`
    - `signer_role`: `['required', 'string', 'max:150']`
    - `purchase_order_number`: `['nullable', 'string', 'max:100']`
    - `signature_type`: `['required', Rule::in(['drawn', 'typed'])]`
    - `signature_data`: `$drawn ? ['required', 'string', new PngSignature()] : ['required', 'string', 'max:150']`
    - `selected_optional_item_ids`: `['nullable', 'array']`
    - `selected_optional_item_ids.*`: `['uuid']`
    - `accept_terms`: `['accepted']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteSignatureRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `signer_name`: `$this->signer_name`
  - `signer_role`: `$this->signer_role`
  - `purchase_order_number`: `$this->purchase_order_number`
  - `signature_type`: `$this->signature_type`
  - `selected_optional_item_ids`: `$this->selected_optional_item_ids ?? []`
  - `change_request`: `$this->change_request`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `ip_address`: `$this->ip_address`
  - `payload_hash`: `$this->payload_hash`
  - `pdf_hash`: `$this->pdf_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->signatures->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quote-approval-tiers`

- **Route Name**: `sales.quote-approval-tiers.index`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalTierResource`
  - `id`: `$this->id`
  - `level`: `$this->level`
  - `name`: `$this->name`
  - `approver_role`: `$this->approver_role`
  - `max_line_discount_percent`: `$this->max_line_discount_percent`
  - `max_global_discount_percent`: `$this->max_global_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tiers->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quote-approval-tiers`

- **Route Name**: `sales.quote-approval-tiers.store`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\SaveQuoteApprovalTierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `level`: `[$presence, 'integer', 'min:1', 'max:20', Rule::unique('quote_approval_tiers', 'level')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `name`: `[$presence, 'string', 'max:100']`
    - `approver_role`: `[$presence, 'string', 'max:50']`
    - `max_line_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `max_global_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'min:-100', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalTierResource`
  - `id`: `$this->id`
  - `level`: `$this->level`
  - `name`: `$this->name`
  - `approver_role`: `$this->approver_role`
  - `max_line_discount_percent`: `$this->max_line_discount_percent`
  - `max_global_discount_percent`: `$this->max_global_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageApprovalTiers', Quote::class`
- **Service / Action Calls**: `$this->tiers->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/sales/quote-approval-tiers/{id}`

- **Route Name**: `sales.quote-approval-tiers.update`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\SaveQuoteApprovalTierRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `level`: `[$presence, 'integer', 'min:1', 'max:20', Rule::unique('quote_approval_tiers', 'level')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($ignore) ? $ignore : null)]`
    - `name`: `[$presence, 'string', 'max:100']`
    - `approver_role`: `[$presence, 'string', 'max:50']`
    - `max_line_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `max_global_discount_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `min_margin_percent`: `['nullable', 'numeric', 'min:-100', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalTierResource`
  - `id`: `$this->id`
  - `level`: `$this->level`
  - `name`: `$this->name`
  - `approver_role`: `$this->approver_role`
  - `max_line_discount_percent`: `$this->max_line_discount_percent`
  - `max_global_discount_percent`: `$this->max_global_discount_percent`
  - `min_margin_percent`: `$this->min_margin_percent`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageApprovalTiers', Quote::class`
- **Service / Action Calls**: `$this->tiers->update()`, `$this->tiers->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sales/quote-approval-tiers/{id}`

- **Route Name**: `sales.quote-approval-tiers.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteApprovalTierController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageApprovalTiers', Quote::class`
- **Service / Action Calls**: `$this->tiers->delete()`, `$this->tiers->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/approvals`

- **Route Name**: `sales.quotes.approvals.index`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@approvals`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `level`: `$this->level`
  - `required_role`: `$this->required_role`
  - `status`: `$this->status`
  - `triggers`: `$this->triggers ?? []`
  - `requested_by`: `$this->requested_by`
  - `approved_by`: `$this->approved_by`
  - `rejected_by`: `$this->rejected_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $quote`
- **Service / Action Calls**: `$this->approvals->evaluate()`, `$this->approvals->isCleared()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!request()->user()?->can('viewCost', $quote))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/approvals/approve`

- **Route Name**: `sales.quotes.approvals.approve`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\DecideQuoteApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rejection_reason`: `[$this->routeIs('*approvals.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `level`: `$this->level`
  - `required_role`: `$this->required_role`
  - `status`: `$this->status`
  - `triggers`: `$this->triggers ?? []`
  - `requested_by`: `$this->requested_by`
  - `approved_by`: `$this->approved_by`
  - `rejected_by`: `$this->rejected_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideApproval', $quote`
- **Service / Action Calls**: `$this->approvals->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/approvals/reject`

- **Route Name**: `sales.quotes.approvals.reject`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\DecideQuoteApprovalRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rejection_reason`: `[$this->routeIs('*approvals.reject') ? 'required' : 'nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `level`: `$this->level`
  - `required_role`: `$this->required_role`
  - `status`: `$this->status`
  - `triggers`: `$this->triggers ?? []`
  - `requested_by`: `$this->requested_by`
  - `approved_by`: `$this->approved_by`
  - `rejected_by`: `$this->rejected_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'decideApproval', $quote`
- **Service / Action Calls**: `$this->approvals->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/approvals/submit`

- **Route Name**: `sales.quotes.approvals.submit`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@submitApproval`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteApprovalRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `level`: `$this->level`
  - `required_role`: `$this->required_role`
  - `status`: `$this->status`
  - `triggers`: `$this->triggers ?? []`
  - `requested_by`: `$this->requested_by`
  - `approved_by`: `$this->approved_by`
  - `rejected_by`: `$this->rejected_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->approvals->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/cpq`

- **Route Name**: `sales.quotes.cpq`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@show`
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
- **Eager Loading (`with`/`load`)**: `['items', 'contact']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/diff/{otherId}`

- **Route Name**: `sales.quotes.diff`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@diff`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `otherId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($result)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $from`; `'view', $to`
- **Service / Action Calls**: `$this->diffs->diff()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!request()->user()?->can('viewCost', $from))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/margin`

- **Route Name**: `sales.quotes.margin`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@margin`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->calculator->calculate($this->simulator->lines($quote)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewCost', $quote`
- **Service / Action Calls**: `$this->calculator->calculate()`, `$this->simulator->lines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/preview-pdf`

- **Route Name**: `sales.quotes.preview-pdf`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@previewPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `show_technical_details` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\QuotePdfPreviewRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['required', Rule::in(Translation::SUPPORTED_LOCALES)]`
    - `show_technical_details`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'download', $quote`
- **Service / Action Calls**: `$this->pdf->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/revisions`

- **Route Name**: `sales.quotes.revisions`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@revisions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($revisions)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/signature-links`

- **Route Name**: `sales.quotes.signature-links.store`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@createSignatureLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\CreateSignatureLinkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `locale`: `['required', Rule::in(Translation::SUPPORTED_LOCALES)]`
    - `validity_hours`: `['nullable', 'integer', 'min:1', 'max:2160']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteSignatureRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `signer_name`: `$this->signer_name`
  - `signer_role`: `$this->signer_role`
  - `purchase_order_number`: `$this->purchase_order_number`
  - `signature_type`: `$this->signature_type`
  - `selected_optional_item_ids`: `$this->selected_optional_item_ids ?? []`
  - `change_request`: `$this->change_request`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `ip_address`: `$this->ip_address`
  - `payload_hash`: `$this->payload_hash`
  - `pdf_hash`: `$this->pdf_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->signatures->createLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/signature-requests`

- **Route Name**: `sales.quotes.signature-requests.index`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@signatureRequests`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteSignatureRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `signer_name`: `$this->signer_name`
  - `signer_role`: `$this->signer_role`
  - `purchase_order_number`: `$this->purchase_order_number`
  - `signature_type`: `$this->signature_type`
  - `selected_optional_item_ids`: `$this->selected_optional_item_ids ?? []`
  - `change_request`: `$this->change_request`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `ip_address`: `$this->ip_address`
  - `payload_hash`: `$this->payload_hash`
  - `pdf_hash`: `$this->pdf_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $quote`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/signature-requests/{requestId}/revoke`

- **Route Name**: `sales.quotes.signature-requests.revoke`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@revokeSignatureLink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `requestId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Cpq\QuoteSignatureRequestResource`
  - `id`: `$this->id`
  - `quote_id`: `$this->quote_id`
  - `locale`: `$this->locale`
  - `status`: `$this->status`
  - `expires_at`: `$this->expires_at->toIso8601String()`
  - `signer_name`: `$this->signer_name`
  - `signer_role`: `$this->signer_role`
  - `purchase_order_number`: `$this->purchase_order_number`
  - `signature_type`: `$this->signature_type`
  - `selected_optional_item_ids`: `$this->selected_optional_item_ids ?? []`
  - `change_request`: `$this->change_request`
  - `signed_at`: `$this->signed_at?->toIso8601String()`
  - `ip_address`: `$this->ip_address`
  - `payload_hash`: `$this->payload_hash`
  - `pdf_hash`: `$this->pdf_hash`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $quote`
- **Service / Action Calls**: `$this->signatures->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sales/quotes/{id}/signature-requests/{requestId}/verify`

- **Route Name**: `sales.quotes.signature-requests.verify`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@verifySignature`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `requestId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->signatures->verify($request))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $quote`
- **Service / Action Calls**: `$this->signatures->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sales/quotes/{id}/simulate`

- **Route Name**: `sales.quotes.simulate`
- **Action**: `App\Http\Controllers\Api\V1\Cpq\QuoteCpqController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Cpq\SimulateQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `mode`: `['required', Rule::in([QuoteMarginSimulator::ModeDiscount, QuoteMarginSimulator::ModeTargetMargin, QuoteMarginSimulator::ModeTargetPrice])]`
    - `value`: `['required', 'numeric', 'min:0', $mode === QuoteMarginSimulator::ModeTargetPrice ? 'max:999999999999' : 'max:100']`
    - `surcharge_amount`: `['nullable', 'numeric', 'min:0']`
    - `setup_cost`: `['nullable', 'numeric', 'min:0']`
    - `cost_exchange_rate`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->simulator->simulate($quote, $input))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewCost', $quote`
- **Service / Action Calls**: `$this->simulator->simulate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

