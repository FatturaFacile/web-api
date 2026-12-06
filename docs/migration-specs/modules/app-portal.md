# Modulo: APP PORTAL

Totale endpoint: **34**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/portal/access/{token}` | `portal.access` | `App\Http\Controllers\Portal\CustomerPortalController@access` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/appointments/{token}` | `portal.appointments.list` | `App\Http\Controllers\Portal\CustomerPortalController@listAppointments` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/attachments/{token}/{attachment}` | `portal.attachments.download` | `App\Http\Controllers\Portal\CustomerPortalController@downloadAttachment` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/auth/logout` | `portal.auth.logout` | `App\Http\Controllers\Portal\PortalAuthController@logout` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/auth/request-link` | `portal.auth.request-link` | `App\Http\Controllers\Portal\PortalAuthController@requestLink` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:5,1,portal-request-link` |
| `POST` | `/api/v1/portal/auth/verify` | `portal.auth.verify` | `App\Http\Controllers\Portal\PortalAuthController@verify` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Routing\Middleware\ThrottleRequests:10,1,portal-verify` |
| `GET|HEAD` | `/api/v1/portal/branding` | `portal.branding` | `App\Http\Controllers\Portal\PortalBrandingController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/delivery-notes` | `portal.session.delivery-notes.index` | `App\Http\Controllers\Portal\PortalDocumentController@deliveryNotes` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/delivery-notes/{id}/pdf` | `portal.session.delivery-notes.pdf` | `App\Http\Controllers\Portal\PortalDocumentController@deliveryNotePdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/invoices` | `portal.session.invoices.index` | `App\Http\Controllers\Portal\PortalDocumentController@invoices` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/invoices/{id}` | `portal.session.invoices.show` | `App\Http\Controllers\Portal\PortalDocumentController@showInvoice` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/invoices/{id}/checkout` | `portal.session.invoices.checkout` | `App\Http\Controllers\Portal\PortalCheckoutController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/invoices/{id}/pdf` | `portal.session.invoices.pdf` | `App\Http\Controllers\Portal\PortalDocumentController@invoicePdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/invoices/{id}/xml` | `portal.session.invoices.xml` | `App\Http\Controllers\Portal\PortalDocumentController@invoiceXml` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/invoices/{token}` | `portal.invoices.list` | `App\Http\Controllers\Portal\CustomerPortalController@listInvoices` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/invoices/{token}/{id}/pdf` | `portal.invoices.pdf` | `App\Http\Controllers\Portal\CustomerPortalController@downloadInvoicePdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/me` | `portal.me` | `App\Http\Controllers\Portal\PortalDashboardController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/orders` | `portal.session.orders.index` | `App\Http\Controllers\Portal\PortalDocumentController@orders` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/orders/{id}` | `portal.session.orders.show` | `App\Http\Controllers\Portal\PortalDocumentController@showOrder` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/quotes` | `portal.session.quotes.index` | `App\Http\Controllers\Portal\PortalDocumentController@quotes` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/quotes/{id}` | `portal.session.quotes.show` | `App\Http\Controllers\Portal\PortalDocumentController@showQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/quotes/{id}/approve` | `portal.session.quotes.approve` | `App\Http\Controllers\Portal\PortalDocumentController@approveQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/quotes/{id}/pdf` | `portal.session.quotes.pdf` | `App\Http\Controllers\Portal\PortalDocumentController@quotePdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/quotes/{id}/reject` | `portal.session.quotes.reject` | `App\Http\Controllers\Portal\PortalDocumentController@rejectQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/quotes/{token}` | `portal.quotes.show` | `App\Http\Controllers\Portal\CustomerPortalController@showQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/quotes/{token}/approve` | `portal.quotes.approve` | `App\Http\Controllers\Portal\CustomerPortalController@approveQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/quotes/{token}/pdf` | `portal.quotes.pdf` | `App\Http\Controllers\Portal\CustomerPortalController@downloadQuotePdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/quotes/{token}/reject` | `portal.quotes.reject` | `App\Http\Controllers\Portal\CustomerPortalController@rejectQuote` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/service-reports/{token}` | `portal.service-reports.list` | `App\Http\Controllers\Portal\CustomerPortalController@listServiceReports` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/service-reports/{token}/{id}/pdf` | `portal.service-reports.pdf` | `App\Http\Controllers\Portal\CustomerPortalController@downloadServiceReportPdf` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `GET|HEAD` | `/api/v1/portal/tickets` | `portal.session.tickets.index` | `App\Http\Controllers\Portal\PortalSupportController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `POST` | `/api/v1/portal/tickets` | `portal.session.tickets.store` | `App\Http\Controllers\Portal\PortalSupportController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, App\Http\Middleware\EnsurePortalSession` |
| `GET|HEAD` | `/api/v1/portal/tickets/{token}` | `portal.tickets.list` | `App\Http\Controllers\Portal\CustomerPortalController@listTickets` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |
| `POST` | `/api/v1/portal/tickets/{token}/reply/{ticketId}` | `portal.tickets.reply` | `App\Http\Controllers\Portal\CustomerPortalController@replyTicket` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/portal/access/{token}`

- **Route Name**: `portal.access`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@access`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(data: ['customer' => ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'email' => $contact->email], 'token_type' => $accessToken->token_type, 'scope_type' => $accessToken->scope_type, 'scope_id' => $accessToken->scope_id, 'expires_at' => $accessToken->expires_at->toISOString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/appointments/{token}`

- **Route Name**: `portal.appointments.list`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@listAppointments`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(data: $appointments, message: 'Appointments retrieved successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/attachments/{token}/{attachment}`

- **Route Name**: `portal.attachments.download`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@downloadAttachment`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `attachment`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$authorized || !$coveredByScope)`
  - Branch: `if (!Storage::disk($disk)->exists($attachment->path))`
  - Branch: `match (true) => $attachable instanceof Quote`
  - Branch: `match (true) => $attachable instanceof Invoice`
  - Branch: `match (true) => $attachable instanceof ServiceReport`
  - Branch: `match (true) => $attachable instanceof Ticket`
  - Branch: `match (true) => $attachable instanceof Appointment`
  - Branch: `match (true) => default`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/auth/logout`

- **Route Name**: `portal.auth.logout`
- **Action**: `App\Http\Controllers\Portal\PortalAuthController@logout`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse(message: __('portal.messages.logged_out'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->logout()`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/auth/request-link`

- **Route Name**: `portal.auth.request-link`
- **Action**: `App\Http\Controllers\Portal\PortalAuthController@requestLink`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:5,1,portal-request-link`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\RequestPortalLinkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['required', 'string', 'email:rfc', 'max:254']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(message: __('portal.messages.link_requested'), statusCode: Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->branding->resolve()`, `$this->auth->requestLink()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($setting !== null)`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/auth/verify`

- **Route Name**: `portal.auth.verify`
- **Action**: `App\Http\Controllers\Portal\PortalAuthController@verify`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Routing\Middleware\ThrottleRequests:10,1,portal-verify`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `accept_privacy`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\VerifyPortalLinkRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `token`: `['required', 'string', 'regex:/^[0-9a-f]{64}$/']`
    - `otp`: `['nullable', 'string', 'digits:6']`
    - `accept_privacy`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(data: ['status' => 'otp_required'], message: __('portal.messages.otp_required'))`
- **Inline Response**: `successResponse(data: ['status' => 'authenticated', 'token' => $result['token'], 'token_type' => 'Bearer', 'abilities' => ['portal:customer'], 'expires_at' => $result['expires_at'], 'customer' => ['id' => $contact->id, 'name' => $contact->company_name ?: trim(($contact->first_name ?? '') . ' ' . ($contact->last_name ?? '')), 'email' => $contact->email]], message: __('portal.messages.authenticated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->auth->verify()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($result['status'] === 'otp_required')`
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/branding`

- **Route Name**: `portal.branding`
- **Action**: `App\Http\Controllers\Portal\PortalBrandingController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(data: ['company_name' => $tenant?->name, 'portal_slug' => $setting->portal_slug, 'logo_url' => $setting->logo_url, 'favicon_url' => $setting->favicon_url, 'primary_color' => $setting->primary_color, 'secondary_color' => $setting->secondary_color, 'support_email' => $setting->support_email, 'privacy_policy_url' => $setting->privacy_policy_url, 'region' => $tenant?->country], message: 'Portal branding retrieved successfully')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->branding->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/delivery-notes`

- **Route Name**: `portal.session.delivery-notes.index`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@deliveryNotes`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `App\Http\Resources\Portal\PortalDeliveryNoteResource`
  - `id`: `$this->id`
  - `ddt_number`: `$this->ddt_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `date`: `PortalDate::day($this->date)`
  - `packages_count`: `$this->packages_count`
  - `shipping_status`: `$this->shipping_status`
  - `shipped_at`: `PortalDate::iso($this->shipped_at)`
  - `delivered_at`: `PortalDate::iso($this->delivered_at)`
  - `shipment`: `['carrier_name' => $this->carrier_name, 'tracking_number' => $this->tracking_number, 'tracking_url' => CarrierTrackingUrl::for($this->carrier_name, $this->tracking_number)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/delivery-notes/{id}/pdf`

- **Route Name**: `portal.session.delivery-notes.pdf`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@deliveryNotePdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices`

- **Route Name**: `portal.session.invoices.index`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@invoices`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `payment_status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `App\Http\Resources\Portal\PortalInvoiceResource`
  - `id`: `$this->id`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `total_paid`: `(float) ($this->total_paid ?? 0)`
  - `payment_status`: `$this->payment_status`
  - `is_paid`: `$this->payment_status === 'paid'`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices/{id}`

- **Route Name**: `portal.session.invoices.show`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@showInvoice`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalInvoiceResource`
  - `id`: `$this->id`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `total_paid`: `(float) ($this->total_paid ?? 0)`
  - `payment_status`: `$this->payment_status`
  - `is_paid`: `$this->payment_status === 'paid'`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/invoices/{id}/checkout`

- **Route Name**: `portal.session.invoices.checkout`
- **Action**: `App\Http\Controllers\Portal\PortalCheckoutController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\StorePortalCheckoutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `payment_method`: `['nullable', 'string', Rule::in(PaymentMethods::all())]`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `successResponse(data: ['invoice_id' => $invoice->id, 'provider' => $link->provider, 'payment_method' => $link->payment_method, 'amount' => (string) $link->amount, 'currency' => $link->currency, 'url' => $link->url], message: __('portal.messages.checkout_created'), statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->links->cancel()`, `$this->links->create()`, `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($link !== null && $method !== null && $link->payment_method !== $method)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices/{id}/pdf`

- **Route Name**: `portal.session.invoices.pdf`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@invoicePdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices/{id}/xml`

- **Route Name**: `portal.session.invoices.xml`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@invoiceXml`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices/{token}`

- **Route Name**: `portal.invoices.list`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@listInvoices`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalInvoiceResource`
  - `id`: `$this->id`
  - `invoice_number`: `$this->invoice_number`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `total_paid`: `(float) ($this->total_paid ?? 0)`
  - `payment_status`: `$this->payment_status`
  - `is_paid`: `$this->payment_status === 'paid'`
  - `notes`: `$this->notes`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/invoices/{token}/{id}/pdf`

- **Route Name**: `portal.invoices.pdf`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@downloadInvoicePdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `id`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`, `$this->pdfService->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/me`

- **Route Name**: `portal.me`
- **Action**: `App\Http\Controllers\Portal\PortalDashboardController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalDeliveryNoteResource`
  - `id`: `$this->id`
  - `ddt_number`: `$this->ddt_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `date`: `PortalDate::day($this->date)`
  - `packages_count`: `$this->packages_count`
  - `shipping_status`: `$this->shipping_status`
  - `shipped_at`: `PortalDate::iso($this->shipped_at)`
  - `delivered_at`: `PortalDate::iso($this->delivered_at)`
  - `shipment`: `['carrier_name' => $this->carrier_name, 'tracking_number' => $this->tracking_number, 'tracking_url' => CarrierTrackingUrl::for($this->carrier_name, $this->tracking_number)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (PortalDate::isPast($invoice->due_date))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/orders`

- **Route Name**: `portal.session.orders.index`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@orders`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `App\Http\Resources\Portal\PortalOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `date`: `PortalDate::day($this->date)`
  - `due_date`: `PortalDate::day($this->due_date)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price])->values()->all())`
  - `shipments`: `$this->whenLoaded('deliveryNotes', fn() => $this->deliveryNotes->map(fn(DeliveryNote $note): array => PortalDeliveryNoteResource::make($note)->resolve())->values()->all())`
  - **Nested Resource `App\Http\Resources\Portal\PortalDeliveryNoteResource`**:
    - `id`: `$this->id`
    - `ddt_number`: `$this->ddt_number`
    - `sales_order_id`: `$this->sales_order_id`
    - `date`: `PortalDate::day($this->date)`
    - `packages_count`: `$this->packages_count`
    - `shipping_status`: `$this->shipping_status`
    - `shipped_at`: `PortalDate::iso($this->shipped_at)`
    - `delivered_at`: `PortalDate::iso($this->delivered_at)`
    - `shipment`: `['carrier_name' => $this->carrier_name, 'tracking_number' => $this->tracking_number, 'tracking_url' => CarrierTrackingUrl::for($this->carrier_name, $this->tracking_number)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/orders/{id}`

- **Route Name**: `portal.session.orders.show`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@showOrder`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalOrderResource`
  - `id`: `$this->id`
  - `order_number`: `$this->order_number`
  - `date`: `PortalDate::day($this->date)`
  - `due_date`: `PortalDate::day($this->due_date)`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price])->values()->all())`
  - `shipments`: `$this->whenLoaded('deliveryNotes', fn() => $this->deliveryNotes->map(fn(DeliveryNote $note): array => PortalDeliveryNoteResource::make($note)->resolve())->values()->all())`
  - **Nested Resource `App\Http\Resources\Portal\PortalDeliveryNoteResource`**:
    - `id`: `$this->id`
    - `ddt_number`: `$this->ddt_number`
    - `sales_order_id`: `$this->sales_order_id`
    - `date`: `PortalDate::day($this->date)`
    - `packages_count`: `$this->packages_count`
    - `shipping_status`: `$this->shipping_status`
    - `shipped_at`: `PortalDate::iso($this->shipped_at)`
    - `delivered_at`: `PortalDate::iso($this->delivered_at)`
    - `shipment`: `['carrier_name' => $this->carrier_name, 'tracking_number' => $this->tracking_number, 'tracking_url' => CarrierTrackingUrl::for($this->carrier_name, $this->tracking_number)]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/quotes`

- **Route Name**: `portal.session.quotes.index`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@quotes`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/quotes/{id}`

- **Route Name**: `portal.session.quotes.show`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@showQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'items'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/quotes/{id}/approve`

- **Route Name**: `portal.session.quotes.approve`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@approveQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\ApprovePortalQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['required', 'string', 'max:150']`
    - `signature_data`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->approveQuote->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/quotes/{id}/pdf`

- **Route Name**: `portal.session.quotes.pdf`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@quotePdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/quotes/{id}/reject`

- **Route Name**: `portal.session.quotes.reject`
- **Action**: `App\Http\Controllers\Portal\PortalDocumentController@rejectQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\RejectPortalQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rejectQuote->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/quotes/{token}`

- **Route Name**: `portal.quotes.show`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@showQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($accessToken->scope_type === Quote::class && $accessToken->scope_id)`
  - Branch: `else (ramo negativo di `$accessToken->scope_type === Quote::class && $accessToken->scope_id`)`
  - Branch: `if ($request->wantsJson())`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/quotes/{token}/approve`

- **Route Name**: `portal.quotes.approve`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@approveQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\ApprovePortalQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer_name`: `['required', 'string', 'max:150']`
    - `signature_data`: `['nullable', 'string']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->approveQuoteAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->wantsJson())`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/quotes/{token}/pdf`

- **Route Name**: `portal.quotes.pdf`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@downloadQuotePdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`, `$this->pdfService->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/quotes/{token}/reject`

- **Route Name**: `portal.quotes.reject`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@rejectQuote`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\RejectPortalQuoteRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `App\Http\Resources\Portal\PortalQuoteResource`
  - `id`: `$this->id`
  - `quote_number`: `$this->quote_number`
  - `date`: `$this->date->toDateString()`
  - `valid_until`: `$this->valid_until?->toDateString()`
  - `currency`: `$this->currency ?? 'EUR'`
  - `total_net`: `(float) $this->total_net`
  - `total_tax`: `(float) $this->total_tax`
  - `total_gross`: `(float) $this->total_gross`
  - `status`: `$this->status`
  - `is_accepted`: `$this->status === 'accepted' || $this->signed_at !== null`
  - `is_rejected`: `$this->status === 'rejected'`
  - `signed_by`: `$this->signed_by`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `notes`: `$this->notes`
  - `custom_text`: `$this->custom_text`
  - `items`: `$this->whenLoaded('items', fn() => $this->items->map(fn($item): array => ['id' => $item->id, 'description' => $item->description, 'quantity' => (float) $item->quantity, 'unit_price' => (float) $item->unit_price, 'tax_rate' => (float) $item->tax_rate, 'discount_percentage' => (float) $item->discount_percentage, 'line_total' => (float) $item->line_total])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->rejectQuoteAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->wantsJson())`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/service-reports/{token}`

- **Route Name**: `portal.service-reports.list`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@listServiceReports`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalServiceReportResource`
  - `id`: `$this->id`
  - `report_number`: `$this->report_number`
  - `report_date`: `$this->report_date?->toDateString()`
  - `site_address`: `$this->site_address`
  - `customer_notes`: `$this->customer_notes`
  - `total_hours`: `(float) $this->total_hours`
  - `is_signed`: `$this->signed_at !== null`
  - `signed_at`: `$this->signed_at?->toISOString()`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(fn($line): array => ['id' => $line->id, 'description' => $line->description, 'quantity' => (float) $line->quantity, 'unit_of_measure' => $line->unit_of_measure, 'unit_price' => (float) $line->unit_price, 'line_total' => (float) $line->line_total])->all())`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/service-reports/{token}/{id}/pdf`

- **Route Name**: `portal.service-reports.pdf`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@downloadServiceReportPdf`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `id`
- **Query/Input Estratti**:
  - `inline`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->tokenService->logActivity()`, `$this->pdfService->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/tickets`

- **Route Name**: `portal.session.tickets.index`
- **Action**: `App\Http\Controllers\Portal\PortalSupportController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `App\Http\Resources\Portal\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `description`: `$this->description`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toISOString()`
  - `messages`: `$this->whenLoaded('messages', fn(): array => $this->messages->map(fn(TicketMessage $message): array => ['id' => $message->id, 'author_type' => $message->author_type, 'author_name' => $message->author_name, 'message' => $message->body, 'created_at' => $message->created_at?->toISOString()])->values()->all())`
  - `attachments`: `[]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['messages' => fn($query) => $query->public()->orderBy('created_at')]`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/tickets`

- **Route Name**: `portal.session.tickets.store`
- **Action**: `App\Http\Controllers\Portal\PortalSupportController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `App\Http\Middleware\EnsurePortalSession`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\StorePortalTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', 'string', 'in:' . implode(',', self::KINDS)]`
    - `subject`: `['required', 'string', 'max:200']`
    - `description`: `['required', 'string', 'max:5000']`
    - `invoice_id`: `['nullable', 'uuid']`
    - `order_id`: `['nullable', 'uuid']`
    - `ddt_id`: `['nullable', 'uuid']`
    - `attachments`: `['nullable', 'array', 'max:5']`
    - `attachments.*`: `['file', 'max:10240', 'mimes:pdf,jpg,jpeg,png,webp,txt,csv,xlsx,docx']`

#### Response Schema (Status: 200, 201, 404, 422)
- **JsonResource**: `App\Http\Resources\Portal\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `description`: `$this->description`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toISOString()`
  - `messages`: `$this->whenLoaded('messages', fn(): array => $this->messages->map(fn(TicketMessage $message): array => ['id' => $message->id, 'author_type' => $message->author_type, 'author_name' => $message->author_name, 'message' => $message->body, 'created_at' => $message->created_at?->toISOString()])->values()->all())`
  - `attachments`: `[]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['messages' => fn($query) => $query->public()->orderBy('created_at')]`
- **Service / Action Calls**: `$this->tickets->createTicket()`, `$this->thread->addCustomerMessage()`, `$this->tokens->logActivity()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/portal/tickets/{token}`

- **Route Name**: `portal.tickets.list`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@listTickets`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `App\Http\Resources\Portal\PortalHelpdeskTicketResource`
  - `id`: `$this->id`
  - `ticket_number`: `$this->ticket_number`
  - `subject`: `$this->subject`
  - `description`: `$this->description`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toISOString()`
  - `messages`: `$this->whenLoaded('messages', fn(): array => $this->messages->map(fn(TicketMessage $message): array => ['id' => $message->id, 'author_type' => $message->author_type, 'author_name' => $message->author_name, 'message' => $message->body, 'created_at' => $message->created_at?->toISOString()])->values()->all())`
  - `attachments`: `[]`
- **JsonResource**: `App\Http\Resources\Portal\PortalTicketResource`
  - `id`: `$this->id`
  - `subject`: `$this->subject`
  - `description`: `$this->description`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toISOString()`
  - `messages`: `$this->whenLoaded('messages', fn() => $this->messages->where('is_internal', false)->map(fn($msg): array => ['id' => $msg->id, 'author_type' => $msg->author_type, 'author_name' => $msg->author_name, 'message' => $msg->message, 'created_at' => $msg->created_at?->toISOString()])->values()->all())`
  - `attachments`: `$this->whenLoaded('attachments', fn() => $this->attachments->map(fn($att): array => ['id' => $att->id, 'original_name' => $att->original_name, 'mime_type' => $att->mime_type, 'size' => $att->size])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['messages' => fn($query) => $query->public()->orderBy('created_at')]`
- **Service / Action Calls**: `$this->tokenService->resolveToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/portal/tickets/{token}/reply/{ticketId}`

- **Route Name**: `portal.tickets.reply`
- **Action**: `App\Http\Controllers\Portal\CustomerPortalController@replyTicket`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`

#### Parametri di Route e Query String
- **Route Params**: `token`, `ticketId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Portal\ReplyPortalTicketRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `message`: `['required', 'string', 'max:5000']`
    - `author_name`: `['nullable', 'string', 'max:150']`
    - `attachments`: `['nullable', 'array', 'max:5']`
    - `attachments.*`: `['file', 'mimes:jpeg,png,jpg,pdf,webp,doc,docx', 'max:10240']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `successResponse(data: ['id' => $helpdeskMessage->id, 'author_name' => $helpdeskMessage->author_name, 'message' => $helpdeskMessage->body, 'created_at' => $helpdeskMessage->created_at?->toISOString()], message: 'Reply posted successfully', statusCode: Response::HTTP_CREATED)`
- **Inline Response**: `successResponse(data: ['id' => $message->id, 'author_name' => $message->author_name, 'message' => $message->message, 'created_at' => $message->created_at?->toISOString()], message: 'Reply posted successfully', statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tokenService->resolveToken()`, `$this->helpdeskThread->addCustomerMessage()`, `$this->tokenService->logActivity()`, `$this->replyToTicketAction->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ticket === null)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

