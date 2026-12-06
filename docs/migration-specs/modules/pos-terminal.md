# Modulo: POS TERMINAL

Totale endpoint: **28**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/pos-terminal/catalog-snapshot` | `pos-terminal.catalog-snapshot` | `Modules\PosTerminal\Http\Controllers\PosCatalogController@snapshot` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/customers/quick` | `pos-terminal.customers.quick` | `Modules\PosTerminal\Http\Controllers\PosLookupController@quickCustomer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/gift-cards/lookup` | `pos-terminal.gift-cards.lookup` | `Modules\PosTerminal\Http\Controllers\PosLookupController@giftCard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/loyalty/lookup` | `pos-terminal.loyalty.lookup` | `Modules\PosTerminal\Http\Controllers\PosLookupController@loyalty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/orders` | `pos-terminal.orders.index` | `Modules\PosTerminal\Http\Controllers\PosOrderController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/orders/complete` | `pos-terminal.orders.complete` | `Modules\PosTerminal\Http\Controllers\PosOrderController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/orders/park` | `pos-terminal.orders.park` | `Modules\PosTerminal\Http\Controllers\PosOrderController@park` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/orders/sync` | `pos-terminal.orders.sync` | `Modules\PosTerminal\Http\Controllers\PosOrderController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/orders/{id}` | `pos-terminal.orders.show` | `Modules\PosTerminal\Http\Controllers\PosOrderController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `DELETE` | `/api/v1/pos-terminal/orders/{id}` | `pos-terminal.orders.discard` | `Modules\PosTerminal\Http\Controllers\PosOrderController@discard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/orders/{id}/receipt` | `pos-terminal.orders.receipt` | `Modules\PosTerminal\Http\Controllers\PosOrderController@receipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions` | `pos-terminal.sessions.index` | `Modules\PosTerminal\Http\Controllers\PosSessionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/sessions` | `pos-terminal.sessions.store` | `Modules\PosTerminal\Http\Controllers\PosSessionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions/current` | `pos-terminal.sessions.current` | `Modules\PosTerminal\Http\Controllers\PosSessionController@current` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions/{id}` | `pos-terminal.sessions.show` | `Modules\PosTerminal\Http\Controllers\PosSessionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/sessions/{id}/begin-closing` | `pos-terminal.sessions.begin-closing` | `Modules\PosTerminal\Http\Controllers\PosSessionController@beginClosing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions/{id}/cash-movements` | `pos-terminal.sessions.cash-movements.index` | `Modules\PosTerminal\Http\Controllers\PosSessionController@cashMovements` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/sessions/{id}/cash-movements` | `pos-terminal.sessions.cash-movements.store` | `Modules\PosTerminal\Http\Controllers\PosSessionController@recordCashMovement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/sessions/{id}/close` | `pos-terminal.sessions.close` | `Modules\PosTerminal\Http\Controllers\PosSessionController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions/{id}/parked-orders` | `pos-terminal.sessions.parked-orders` | `Modules\PosTerminal\Http\Controllers\PosOrderController@parked` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/sessions/{id}/x-report` | `pos-terminal.sessions.x-report` | `Modules\PosTerminal\Http\Controllers\PosSessionController@xReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/terminals` | `pos-terminal.terminals.index` | `Modules\PosTerminal\Http\Controllers\PosTerminalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `POST` | `/api/v1/pos-terminal/terminals` | `pos-terminal.terminals.store` | `Modules\PosTerminal\Http\Controllers\PosTerminalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/terminals/{id}` | `pos-terminal.terminals.show` | `Modules\PosTerminal\Http\Controllers\PosTerminalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `PUT` | `/api/v1/pos-terminal/terminals/{id}` | `pos-terminal.terminals.update` | `Modules\PosTerminal\Http\Controllers\PosTerminalController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `DELETE` | `/api/v1/pos-terminal/terminals/{id}` | `pos-terminal.terminals.destroy` | `Modules\PosTerminal\Http\Controllers\PosTerminalController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/z-reports` | `pos-terminal.z-reports.index` | `Modules\PosTerminal\Http\Controllers\PosReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |
| `GET|HEAD` | `/api/v1/pos-terminal/z-reports/{id}` | `pos-terminal.z-reports.show` | `Modules\PosTerminal\Http\Controllers\PosReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/pos-terminal/catalog-snapshot`

- **Route Name**: `pos-terminal.catalog-snapshot`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosCatalogController@snapshot`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\CatalogSnapshotRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `pos_terminal_id`: `['required', 'uuid', Rule::exists('pos_terminals', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetPosProductCatalogSnapshotQuery((string) $request->validated('pos_terminal_id'))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/customers/quick`

- **Route Name**: `pos-terminal.customers.quick`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosLookupController@quickCustomer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\QuickCustomerRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `company_name`: `['nullable', 'string', 'max:160', 'required_without_all:first_name,last_name']`
    - `first_name`: `['nullable', 'string', 'max:80']`
    - `last_name`: `['nullable', 'string', 'max:80']`
    - `vat_number`: `['nullable', 'string', 'max:30']`
    - `fiscal_code`: `['nullable', 'string', 'max:20']`
    - `sdi_code`: `['nullable', 'string', 'max:7']`
    - `pec`: `['nullable', 'email', 'max:160']`
    - `uid_number`: `['nullable', 'string', 'max:30']`
    - `email`: `['nullable', 'email', 'max:160']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `address`: `['nullable', 'array']`
    - `address.street`: `['nullable', 'string', 'max:160']`
    - `address.house_number`: `['nullable', 'string', 'max:20']`
    - `address.postal_code`: `['nullable', 'string', 'max:20']`
    - `address.city`: `['nullable', 'string', 'max:120']`
    - `address.state_canton`: `['nullable', 'string', 'max:60']`
    - `address.country`: `['nullable', 'string', 'size:2']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($customers->row($customers->findOrCreate($request->validated())), $this->message('customer_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/gift-cards/lookup`

- **Route Name**: `pos-terminal.gift-cards.lookup`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosLookupController@giftCard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\GiftCardLookupRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($tenders->lookupGiftCard((string) $request->validated('code')), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/loyalty/lookup`

- **Route Name**: `pos-terminal.loyalty.lookup`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosLookupController@loyalty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\LoyaltyLookupRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `pos_terminal_id`: `['nullable', 'uuid', Rule::exists('pos_terminals', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($tenders->lookupLoyalty((string) $request->validated('customer_id'), $pointValue), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/orders`

- **Route Name**: `pos-terminal.orders.index`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'payments']`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->filled('pos_session_id'))`
  - Branch: `if (request()->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/orders/complete`

- **Route Name**: `pos-terminal.orders.complete`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\CompletePosOrderRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `__raw__`: `return $this->orderRules();`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosOrderResource`
  - `id`: `(string) $this->id`
  - `order_number`: `$this->order_number`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `customer_id`: `$this->customer_id`
  - `price_list_id`: `$this->price_list_id`
  - `subtotal_net`: `PosMoney::norm((string) $this->getRawOriginal('subtotal_net'))`
  - `total_vat`: `PosMoney::norm((string) $this->getRawOriginal('total_vat'))`
  - `total_gross`: `PosMoney::norm((string) $this->getRawOriginal('total_gross'))`
  - `cash_rounding_adjustment`: `PosMoney::norm((string) $this->getRawOriginal('cash_rounding_adjustment'))`
  - `payable_total`: `$this->payableTotal()`
  - `change_given`: `PosMoney::norm((string) $this->getRawOriginal('change_given'))`
  - `status`: `$this->status->value`
  - `document_type`: `$this->document_type->value`
  - `linked_invoice_id`: `$this->linked_invoice_id`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `note`: `$this->note`
  - `table_label`: `$this->table_label`
  - `sync_conflict`: `(bool) $this->sync_conflict`
  - `conflict_details`: `$this->conflict_details`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PosOrderLine $line): array => ['id' => (string) $line->id, 'product_id' => $line->product_id, 'variant_id' => $line->variant_id, 'lot_or_serial_id' => $line->lot_or_serial_id, 'description' => $line->description, 'barcode_scanned' => $line->barcode_scanned, 'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4), 'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4), 'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')), 'vat_rate_id' => $line->vat_rate_id, 'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')), 'vat_amount' => PosMoney::norm((string) $line->getRawOriginal('vat_amount')), 'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross'))])->values()->all())`
  - `payments`: `$this->whenLoaded('payments', fn() => $this->payments->map(static fn(PosPaymentLine $payment): array => ['id' => (string) $payment->id, 'tender_type' => $payment->tender_type->value, 'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')), 'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')), 'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')), 'terminal_transaction_ref' => $payment->terminal_transaction_ref, 'gift_card_code' => $payment->gift_card_code, 'loyalty_points_redeemed' => $payment->loyalty_points_redeemed === null ? null : PosMoney::norm((string) $payment->getRawOriginal('loyalty_points_redeemed'))])->values()->all())`
  - `invoice`: `$invoice === null ? null : ['id' => (string) $invoice->id, 'invoice_number' => $invoice->invoice_number, 'qr_bill_url' => $this->document_type->value === 'swiss_qr_bill' ? '/api/v1/sales/invoices/' . $invoice->id . '/qr-bill' : null]`
  - `commercial_document`: `$document === null ? null : ['id' => (string) $document->id, 'document_number' => $document->document_number]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/orders/park`

- **Route Name**: `pos-terminal.orders.park`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@park`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\ParkPosOrderRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `__raw__`: `return $this->orderRules('', false);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosOrderResource`
  - `id`: `(string) $this->id`
  - `order_number`: `$this->order_number`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `customer_id`: `$this->customer_id`
  - `price_list_id`: `$this->price_list_id`
  - `subtotal_net`: `PosMoney::norm((string) $this->getRawOriginal('subtotal_net'))`
  - `total_vat`: `PosMoney::norm((string) $this->getRawOriginal('total_vat'))`
  - `total_gross`: `PosMoney::norm((string) $this->getRawOriginal('total_gross'))`
  - `cash_rounding_adjustment`: `PosMoney::norm((string) $this->getRawOriginal('cash_rounding_adjustment'))`
  - `payable_total`: `$this->payableTotal()`
  - `change_given`: `PosMoney::norm((string) $this->getRawOriginal('change_given'))`
  - `status`: `$this->status->value`
  - `document_type`: `$this->document_type->value`
  - `linked_invoice_id`: `$this->linked_invoice_id`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `note`: `$this->note`
  - `table_label`: `$this->table_label`
  - `sync_conflict`: `(bool) $this->sync_conflict`
  - `conflict_details`: `$this->conflict_details`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PosOrderLine $line): array => ['id' => (string) $line->id, 'product_id' => $line->product_id, 'variant_id' => $line->variant_id, 'lot_or_serial_id' => $line->lot_or_serial_id, 'description' => $line->description, 'barcode_scanned' => $line->barcode_scanned, 'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4), 'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4), 'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')), 'vat_rate_id' => $line->vat_rate_id, 'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')), 'vat_amount' => PosMoney::norm((string) $line->getRawOriginal('vat_amount')), 'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross'))])->values()->all())`
  - `payments`: `$this->whenLoaded('payments', fn() => $this->payments->map(static fn(PosPaymentLine $payment): array => ['id' => (string) $payment->id, 'tender_type' => $payment->tender_type->value, 'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')), 'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')), 'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')), 'terminal_transaction_ref' => $payment->terminal_transaction_ref, 'gift_card_code' => $payment->gift_card_code, 'loyalty_points_redeemed' => $payment->loyalty_points_redeemed === null ? null : PosMoney::norm((string) $payment->getRawOriginal('loyalty_points_redeemed'))])->values()->all())`
  - `invoice`: `$invoice === null ? null : ['id' => (string) $invoice->id, 'invoice_number' => $invoice->invoice_number, 'qr_bill_url' => $this->document_type->value === 'swiss_qr_bill' ? '/api/v1/sales/invoices/' . $invoice->id . '/qr-bill' : null]`
  - `commercial_document`: `$document === null ? null : ['id' => (string) $document->id, 'document_number' => $document->document_number]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/orders/sync`

- **Route Name**: `pos-terminal.orders.sync`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\SyncOfflinePosOrdersRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `__raw__`: `return ['orders' => ['nullable', 'array', 'max:200'], 'cash_movements' => ['nullable', 'array', 'max:500'], 'cash_movements.*.client_offline_uuid' => ['required', 'uuid'], 'cash_movements.*.pos_session_id' => ['required', 'uuid'], 'cash_movements.*.type' => ['required', Rule::in(CashMovementType::values())], 'cash_movements.*.amount' => ['required', 'numeric', 'gt:0'], 'cash_movements.*.reason' => ['nullable', 'string', 'max:255'], 'cash_movements.*.reference' => ['nullable', 'string', 'max:120'], 'cash_movements.*.occurred_at' => ['nullable', 'date']] + $this->orderRules('orders.*.');`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('sync_completed'), 200, ['orders_total' => count($result['results']), 'orders_synced' => $synced])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/orders/{id}`

- **Route Name**: `pos-terminal.orders.show`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosOrderResource`
  - `id`: `(string) $this->id`
  - `order_number`: `$this->order_number`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `customer_id`: `$this->customer_id`
  - `price_list_id`: `$this->price_list_id`
  - `subtotal_net`: `PosMoney::norm((string) $this->getRawOriginal('subtotal_net'))`
  - `total_vat`: `PosMoney::norm((string) $this->getRawOriginal('total_vat'))`
  - `total_gross`: `PosMoney::norm((string) $this->getRawOriginal('total_gross'))`
  - `cash_rounding_adjustment`: `PosMoney::norm((string) $this->getRawOriginal('cash_rounding_adjustment'))`
  - `payable_total`: `$this->payableTotal()`
  - `change_given`: `PosMoney::norm((string) $this->getRawOriginal('change_given'))`
  - `status`: `$this->status->value`
  - `document_type`: `$this->document_type->value`
  - `linked_invoice_id`: `$this->linked_invoice_id`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `note`: `$this->note`
  - `table_label`: `$this->table_label`
  - `sync_conflict`: `(bool) $this->sync_conflict`
  - `conflict_details`: `$this->conflict_details`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PosOrderLine $line): array => ['id' => (string) $line->id, 'product_id' => $line->product_id, 'variant_id' => $line->variant_id, 'lot_or_serial_id' => $line->lot_or_serial_id, 'description' => $line->description, 'barcode_scanned' => $line->barcode_scanned, 'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4), 'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4), 'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')), 'vat_rate_id' => $line->vat_rate_id, 'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')), 'vat_amount' => PosMoney::norm((string) $line->getRawOriginal('vat_amount')), 'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross'))])->values()->all())`
  - `payments`: `$this->whenLoaded('payments', fn() => $this->payments->map(static fn(PosPaymentLine $payment): array => ['id' => (string) $payment->id, 'tender_type' => $payment->tender_type->value, 'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')), 'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')), 'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')), 'terminal_transaction_ref' => $payment->terminal_transaction_ref, 'gift_card_code' => $payment->gift_card_code, 'loyalty_points_redeemed' => $payment->loyalty_points_redeemed === null ? null : PosMoney::norm((string) $payment->getRawOriginal('loyalty_points_redeemed'))])->values()->all())`
  - `invoice`: `$invoice === null ? null : ['id' => (string) $invoice->id, 'invoice_number' => $invoice->invoice_number, 'qr_bill_url' => $this->document_type->value === 'swiss_qr_bill' ? '/api/v1/sales/invoices/' . $invoice->id . '/qr-bill' : null]`
  - `commercial_document`: `$document === null ? null : ['id' => (string) $document->id, 'document_number' => $document->document_number]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/pos-terminal/orders/{id}`

- **Route Name**: `pos-terminal.orders.discard`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@discard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404, 409)
- **Inline Response**: `successResponse(null, $this->message('order_discarded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$order->status->isOpenCart())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/orders/{id}/receipt`

- **Route Name**: `pos-terminal.orders.receipt`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@receipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($receipts->build($this->find($id)), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions`

- **Route Name**: `pos-terminal.sessions.index`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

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
  - Branch: `if (request()->filled('pos_terminal_id'))`
  - Branch: `if (request()->filled('status'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/sessions`

- **Route Name**: `pos-terminal.sessions.store`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\OpenPosSessionRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `pos_terminal_id`: `['required', 'uuid', Rule::exists('pos_terminals', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `opening_cash_float`: `['required', 'numeric', 'min:0', 'max:9999999']`
    - `client_offline_uuid`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosSessionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions/current`

- **Route Name**: `pos-terminal.sessions.current`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@current`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosSessionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions/{id}`

- **Route Name**: `pos-terminal.sessions.show`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosSessionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/sessions/{id}/begin-closing`

- **Route Name**: `pos-terminal.sessions.begin-closing`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@beginClosing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosSessionResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions/{id}/cash-movements`

- **Route Name**: `pos-terminal.sessions.cash-movements.index`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@cashMovements`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosCashMovementResource`
  - `id`: `(string) $this->id`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `user_id`: `$this->user_id`
  - `type`: `$this->type->value`
  - `amount`: `PosMoney::norm((string) $this->getRawOriginal('amount'))`
  - `reason`: `$this->reason`
  - `reference`: `$this->reference`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/sessions/{id}/cash-movements`

- **Route Name**: `pos-terminal.sessions.cash-movements.store`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@recordCashMovement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\RecordCashMovementRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `client_offline_uuid`: `['required', 'uuid']`
    - `type`: `['required', Rule::in(CashMovementType::values())]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999']`
    - `reason`: `['nullable', 'string', 'max:255']`
    - `reference`: `['nullable', 'string', 'max:120']`
    - `occurred_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosCashMovementResource`
  - `id`: `(string) $this->id`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `user_id`: `$this->user_id`
  - `type`: `$this->type->value`
  - `amount`: `PosMoney::norm((string) $this->getRawOriginal('amount'))`
  - `reason`: `$this->reason`
  - `reference`: `$this->reference`
  - `occurred_at`: `$this->occurred_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/sessions/{id}/close`

- **Route Name**: `pos-terminal.sessions.close`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\ClosePosSessionRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `counted_closing_cash`: `['required', 'numeric', 'min:0', 'max:99999999']`
    - `denominations`: `['nullable', 'array', 'max:40']`
    - `denominations.*.value`: `['required_with:denominations', 'numeric', 'gt:0']`
    - `denominations.*.count`: `['required_with:denominations', 'integer', 'min:0', 'max:100000']`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosSessionResource`
  - `__raw__`: `$data`
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosZReportResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `pos_terminal_id`: `(string) $this->pos_terminal_id`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `payload`: `$this->payload`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions/{id}/parked-orders`

- **Route Name**: `pos-terminal.sessions.parked-orders`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosOrderController@parked`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosOrderResource`
  - `id`: `(string) $this->id`
  - `order_number`: `$this->order_number`
  - `client_offline_uuid`: `$this->client_offline_uuid`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `customer_id`: `$this->customer_id`
  - `price_list_id`: `$this->price_list_id`
  - `subtotal_net`: `PosMoney::norm((string) $this->getRawOriginal('subtotal_net'))`
  - `total_vat`: `PosMoney::norm((string) $this->getRawOriginal('total_vat'))`
  - `total_gross`: `PosMoney::norm((string) $this->getRawOriginal('total_gross'))`
  - `cash_rounding_adjustment`: `PosMoney::norm((string) $this->getRawOriginal('cash_rounding_adjustment'))`
  - `payable_total`: `$this->payableTotal()`
  - `change_given`: `PosMoney::norm((string) $this->getRawOriginal('change_given'))`
  - `status`: `$this->status->value`
  - `document_type`: `$this->document_type->value`
  - `linked_invoice_id`: `$this->linked_invoice_id`
  - `issued_at`: `$this->issued_at?->toIso8601String()`
  - `note`: `$this->note`
  - `table_label`: `$this->table_label`
  - `sync_conflict`: `(bool) $this->sync_conflict`
  - `conflict_details`: `$this->conflict_details`
  - `lines`: `$this->whenLoaded('lines', fn() => $this->lines->map(static fn(PosOrderLine $line): array => ['id' => (string) $line->id, 'product_id' => $line->product_id, 'variant_id' => $line->variant_id, 'lot_or_serial_id' => $line->lot_or_serial_id, 'description' => $line->description, 'barcode_scanned' => $line->barcode_scanned, 'quantity' => PosMoney::norm((string) $line->getRawOriginal('quantity'), 4), 'unit_price_net' => PosMoney::norm((string) $line->getRawOriginal('unit_price_net'), 4), 'discount_percent' => PosMoney::norm((string) $line->getRawOriginal('discount_percent')), 'vat_rate_id' => $line->vat_rate_id, 'vat_rate' => PosMoney::norm((string) $line->getRawOriginal('vat_rate')), 'vat_amount' => PosMoney::norm((string) $line->getRawOriginal('vat_amount')), 'line_total_gross' => PosMoney::norm((string) $line->getRawOriginal('line_total_gross'))])->values()->all())`
  - `payments`: `$this->whenLoaded('payments', fn() => $this->payments->map(static fn(PosPaymentLine $payment): array => ['id' => (string) $payment->id, 'tender_type' => $payment->tender_type->value, 'amount' => PosMoney::norm((string) $payment->getRawOriginal('amount')), 'cash_tendered' => $payment->cash_tendered === null ? null : PosMoney::norm((string) $payment->getRawOriginal('cash_tendered')), 'change_given' => $payment->change_given === null ? null : PosMoney::norm((string) $payment->getRawOriginal('change_given')), 'terminal_transaction_ref' => $payment->terminal_transaction_ref, 'gift_card_code' => $payment->gift_card_code, 'loyalty_points_redeemed' => $payment->loyalty_points_redeemed === null ? null : PosMoney::norm((string) $payment->getRawOriginal('loyalty_points_redeemed'))])->values()->all())`
  - `invoice`: `$invoice === null ? null : ['id' => (string) $invoice->id, 'invoice_number' => $invoice->invoice_number, 'qr_bill_url' => $this->document_type->value === 'swiss_qr_bill' ? '/api/v1/sales/invoices/' . $invoice->id . '/qr-bill' : null]`
  - `commercial_document`: `$document === null ? null : ['id' => (string) $document->id, 'document_number' => $document->document_number]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['lines', 'payments']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/sessions/{id}/x-report`

- **Route Name**: `pos-terminal.sessions.x-report`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosSessionController@xReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetPosSessionXReportQuery($id, request()->boolean('blind'))), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/terminals`

- **Route Name**: `pos-terminal.terminals.index`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosTerminalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosTerminalResource`
  - `id`: `(string) $this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `warehouse_id`: `$this->warehouse_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `default_price_list_id`: `$this->price_list_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `allow_offline_mode`: `(bool) $this->offline_enabled`
  - `jurisdiction`: `$this->jurisdiction ?? 'IT'`
  - `settings`: `TerminalSettings::of($this->resource)->toArray()`
  - `is_active`: `(bool) $this->is_active`
  - `open_session_id`: `$open === null ? null : (string) $open`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->boolean('active'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/pos-terminal/terminals`

- **Route Name**: `pos-terminal.terminals.store`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosTerminalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\SavePosTerminalRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `terminal_code`: `[$partial, 'string', 'max:40', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($id) ? $id : null)]`
    - `name`: `[$partial, 'string', 'max:160']`
    - `warehouse_id`: `[$partial, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `legal_entity_id`: `['nullable', 'uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)]`
    - `default_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `fiscal_device_id`: `['nullable', 'uuid']`
    - `allow_offline_mode`: `['sometimes', 'boolean']`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `settings`: `['nullable', 'array']`
    - `settings.shortcuts`: `['nullable', 'array']`
    - `settings.shortcuts.*`: `['string', 'max:24']`
    - `settings.receipt_layout`: `['nullable', 'array']`
    - `settings.rounding`: `['nullable', 'array']`
    - `settings.rounding.mode`: `['nullable', Rule::in(['none', 'chf_005'])]`
    - `settings.loyalty_point_value`: `['nullable', 'numeric', 'gt:0', 'max:1000']`
    - `settings.cash_denominations`: `['nullable', 'array', 'max:40']`
    - `settings.cash_denominations.*`: `['numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosTerminalResource`
  - `id`: `(string) $this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `warehouse_id`: `$this->warehouse_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `default_price_list_id`: `$this->price_list_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `allow_offline_mode`: `(bool) $this->offline_enabled`
  - `jurisdiction`: `$this->jurisdiction ?? 'IT'`
  - `settings`: `TerminalSettings::of($this->resource)->toArray()`
  - `is_active`: `(bool) $this->is_active`
  - `open_session_id`: `$open === null ? null : (string) $open`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/terminals/{id}`

- **Route Name**: `pos-terminal.terminals.show`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosTerminalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosTerminalResource`
  - `id`: `(string) $this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `warehouse_id`: `$this->warehouse_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `default_price_list_id`: `$this->price_list_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `allow_offline_mode`: `(bool) $this->offline_enabled`
  - `jurisdiction`: `$this->jurisdiction ?? 'IT'`
  - `settings`: `TerminalSettings::of($this->resource)->toArray()`
  - `is_active`: `(bool) $this->is_active`
  - `open_session_id`: `$open === null ? null : (string) $open`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/pos-terminal/terminals/{id}`

- **Route Name**: `pos-terminal.terminals.update`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosTerminalController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PosTerminal\Http\Requests\SavePosTerminalRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `terminal_code`: `[$partial, 'string', 'max:40', Rule::unique('pos_terminals', 'terminal_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore(is_string($id) ? $id : null)]`
    - `name`: `[$partial, 'string', 'max:160']`
    - `warehouse_id`: `[$partial, 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `legal_entity_id`: `['nullable', 'uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)]`
    - `default_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `fiscal_device_id`: `['nullable', 'uuid']`
    - `allow_offline_mode`: `['sometimes', 'boolean']`
    - `jurisdiction`: `['sometimes', Rule::in(Jurisdiction::values())]`
    - `is_active`: `['sometimes', 'boolean']`
    - `settings`: `['nullable', 'array']`
    - `settings.shortcuts`: `['nullable', 'array']`
    - `settings.shortcuts.*`: `['string', 'max:24']`
    - `settings.receipt_layout`: `['nullable', 'array']`
    - `settings.rounding`: `['nullable', 'array']`
    - `settings.rounding.mode`: `['nullable', Rule::in(['none', 'chf_005'])]`
    - `settings.loyalty_point_value`: `['nullable', 'numeric', 'gt:0', 'max:1000']`
    - `settings.cash_denominations`: `['nullable', 'array', 'max:40']`
    - `settings.cash_denominations.*`: `['numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosTerminalResource`
  - `id`: `(string) $this->id`
  - `terminal_code`: `$this->terminal_code`
  - `name`: `$this->name`
  - `warehouse_id`: `$this->warehouse_id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `default_price_list_id`: `$this->price_list_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `allow_offline_mode`: `(bool) $this->offline_enabled`
  - `jurisdiction`: `$this->jurisdiction ?? 'IT'`
  - `settings`: `TerminalSettings::of($this->resource)->toArray()`
  - `is_active`: `(bool) $this->is_active`
  - `open_session_id`: `$open === null ? null : (string) $open`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/pos-terminal/terminals/{id}`

- **Route Name**: `pos-terminal.terminals.destroy`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosTerminalController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('terminal_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($holding)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/z-reports`

- **Route Name**: `pos-terminal.z-reports.index`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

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
  - Branch: `if (request()->filled('pos_terminal_id'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/pos-terminal/z-reports/{id}`

- **Route Name**: `pos-terminal.z-reports.show`
- **Action**: `Modules\PosTerminal\Http\Controllers\PosReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:pos_terminal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PosTerminal\Http\Resources\PosZReportResource`
  - `id`: `(string) $this->id`
  - `report_number`: `$this->report_number`
  - `pos_session_id`: `(string) $this->pos_session_id`
  - `pos_terminal_id`: `(string) $this->pos_terminal_id`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `payload`: `$this->payload`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

