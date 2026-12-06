# Modulo: FISCAL PRINTERS

Totale endpoint: **24**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/fiscal-printer-callbacks/payment-terminal-transactions/{id}` | `fiscal-printers.terminal.callback` | `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@callback` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `GET|HEAD` | `/api/v1/fiscal-printers/closures` | `fiscal-printers.closures.index` | `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/closures/{id}` | `fiscal-printers.closures.show` | `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/closures/{id}/retry-transmission` | `fiscal-printers.closures.retry` | `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@retry` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/closures/{id}/xml` | `fiscal-printers.closures.xml` | `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@xml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/devices` | `fiscal-printers.devices.index` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/devices` | `fiscal-printers.devices.store` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/devices/{id}` | `fiscal-printers.devices.show` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `PUT` | `/api/v1/fiscal-printers/devices/{id}` | `fiscal-printers.devices.update` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `DELETE` | `/api/v1/fiscal-printers/devices/{id}` | `fiscal-printers.devices.destroy` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/devices/{id}/status` | `fiscal-printers.devices.status` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/devices/{id}/test-connection` | `fiscal-printers.devices.test-connection` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/devices/{id}/z-closure` | `fiscal-printers.devices.z-closure` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@zClosure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/options` | `fiscal-printers.options` | `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/payment-terminal-transactions` | `fiscal-printers.terminal.store` | `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/payment-terminal-transactions/{id}` | `fiscal-printers.terminal.show` | `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/payment-terminal-transactions/{id}/cancel` | `fiscal-printers.terminal.cancel` | `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/receipts` | `fiscal-printers.receipts.index` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/receipts` | `fiscal-printers.receipts.store` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/receipts/preview` | `fiscal-printers.receipts.preview` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `GET|HEAD` | `/api/v1/fiscal-printers/receipts/{id}` | `fiscal-printers.receipts.show` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/receipts/{id}/confirm` | `fiscal-printers.receipts.confirm` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/receipts/{id}/return` | `fiscal-printers.receipts.return` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@return` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |
| `POST` | `/api/v1/fiscal-printers/receipts/{id}/void` | `fiscal-printers.receipts.void` | `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/fiscal-printer-callbacks/payment-terminal-transactions/{id}`

- **Route Name**: `fiscal-printers.terminal.callback`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@callback`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\PaymentTerminalCallbackRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', Rule::in(array_map(static fn(TerminalTransactionStatus $status): string => $status->value, TerminalTransactionStatus::cases()))]`
    - `terminal_reference_id`: `['nullable', 'string', 'max:100']`
    - `authorization_code`: `['nullable', 'string', 'max:40']`
    - `masked_pan`: `['nullable', 'string', 'max:25']`
    - `card_brand`: `['nullable', 'string', 'max:30']`

#### Response Schema (Status: 200, 404, 422)
- **Inline Response**: `successResponse(['id' => $transaction->id, 'status' => $transaction->status->value], $this->message('terminal_callback'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/closures`

- **Route Name**: `fiscal-printers.closures.index`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['nullable', 'string', Rule::in(['IT', 'CH'])]`
    - `status`: `['nullable', 'string', Rule::in(DeviceStatus::values())]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `fiscal_device_id`: `['nullable', 'uuid']`
    - `document_type`: `['nullable', 'string', Rule::in(ReceiptDocumentType::values())]`
    - `transmission_status`: `['nullable', 'string', Rule::in(array_merge(ClosureTransmissionStatus::values(), ['Sent', 'Simulated', 'Failed']))]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', DailyCorrispettiviClosure::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/closures/{id}`

- **Route Name**: `fiscal-printers.closures.show`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\DailyCorrispettiviClosureResource`
  - `id`: `$this->id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name])`
  - `closure_date`: `$this->closure_date->toDateString()`
  - `z_report_number`: `$this->z_report_number`
  - `receipts_count`: `$this->receipts_count`
  - `voids_count`: `$this->voids_count`
  - `returns_count`: `$this->returns_count`
  - `total_cash`: `$this->total_cash`
  - `total_electronic_payment`: `$this->total_electronic_payment`
  - `total_amount`: `$this->total_amount`
  - `total_vat_breakdown`: `$this->total_vat_breakdown_json ?? []`
  - `ade_transmission_id`: `$this->ade_transmission_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `rejection_reason`: `$this->rejection_reason`
  - `corrispettivi_register_entry_id`: `$this->corrispettivi_register_entry_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `closed_by_user_id`: `$this->closed_by_user_id`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $closure`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/closures/{id}/retry-transmission`

- **Route Name**: `fiscal-printers.closures.retry`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@retry`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\DailyCorrispettiviClosureResource`
  - `id`: `$this->id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name])`
  - `closure_date`: `$this->closure_date->toDateString()`
  - `z_report_number`: `$this->z_report_number`
  - `receipts_count`: `$this->receipts_count`
  - `voids_count`: `$this->voids_count`
  - `returns_count`: `$this->returns_count`
  - `total_cash`: `$this->total_cash`
  - `total_electronic_payment`: `$this->total_electronic_payment`
  - `total_amount`: `$this->total_amount`
  - `total_vat_breakdown`: `$this->total_vat_breakdown_json ?? []`
  - `ade_transmission_id`: `$this->ade_transmission_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `rejection_reason`: `$this->rejection_reason`
  - `corrispettivi_register_entry_id`: `$this->corrispettivi_register_entry_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `closed_by_user_id`: `$this->closed_by_user_id`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $closure`
- **Eager Loading (`with`/`load`)**: `'device:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/closures/{id}/xml`

- **Route Name**: `fiscal-printers.closures.xml`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\DailyClosureController@xml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $closure`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/devices`

- **Route Name**: `fiscal-printers.devices.index`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['nullable', 'string', Rule::in(['IT', 'CH'])]`
    - `status`: `['nullable', 'string', Rule::in(DeviceStatus::values())]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `fiscal_device_id`: `['nullable', 'uuid']`
    - `document_type`: `['nullable', 'string', Rule::in(ReceiptDocumentType::values())]`
    - `transmission_status`: `['nullable', 'string', Rule::in(array_merge(ClosureTransmissionStatus::values(), ['Sent', 'Simulated', 'Failed']))]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FiscalPrinterDevice::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/devices`

- **Route Name**: `fiscal-printers.devices.store`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\StoreFiscalDeviceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->deviceRules('required');`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalPrinterDeviceResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `country_code`: `$this->country_code`
  - `driver_protocol`: `$this->driver_protocol->value`
  - `store_warehouse_id`: `$this->store_warehouse_id`
  - `pos_terminal_id`: `$this->pos_terminal_id`
  - `matricola_rt`: `$this->matricola_rt`
  - `ip_address_or_serial_port`: `$this->ip_address_or_serial_port`
  - `port`: `$this->port`
  - `timeout_ms`: `$this->timeout_ms`
  - `uid_mwst`: `$this->uid_mwst`
  - `vat_department_mapping`: `$this->country_code === 'IT' ? ItalianVatDepartments::mapping($this->vat_department_mapping_json) : null`
  - `payment_terminal_config`: `$this->payment_terminal_config_json`
  - `has_driver_config`: `($this->driver_config_encrypted ?? []) !== []`
  - `status`: `$this->status->value`
  - `last_ping_at`: `$this->last_ping_at?->toIso8601String()`
  - `last_z_closure_at`: `$this->last_z_closure_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FiscalPrinterDevice::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/devices/{id}`

- **Route Name**: `fiscal-printers.devices.show`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalPrinterDeviceResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `country_code`: `$this->country_code`
  - `driver_protocol`: `$this->driver_protocol->value`
  - `store_warehouse_id`: `$this->store_warehouse_id`
  - `pos_terminal_id`: `$this->pos_terminal_id`
  - `matricola_rt`: `$this->matricola_rt`
  - `ip_address_or_serial_port`: `$this->ip_address_or_serial_port`
  - `port`: `$this->port`
  - `timeout_ms`: `$this->timeout_ms`
  - `uid_mwst`: `$this->uid_mwst`
  - `vat_department_mapping`: `$this->country_code === 'IT' ? ItalianVatDepartments::mapping($this->vat_department_mapping_json) : null`
  - `payment_terminal_config`: `$this->payment_terminal_config_json`
  - `has_driver_config`: `($this->driver_config_encrypted ?? []) !== []`
  - `status`: `$this->status->value`
  - `last_ping_at`: `$this->last_ping_at?->toIso8601String()`
  - `last_z_closure_at`: `$this->last_z_closure_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/fiscal-printers/devices/{id}`

- **Route Name**: `fiscal-printers.devices.update`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\UpdateFiscalDeviceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->deviceRules('sometimes');`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalPrinterDeviceResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `country_code`: `$this->country_code`
  - `driver_protocol`: `$this->driver_protocol->value`
  - `store_warehouse_id`: `$this->store_warehouse_id`
  - `pos_terminal_id`: `$this->pos_terminal_id`
  - `matricola_rt`: `$this->matricola_rt`
  - `ip_address_or_serial_port`: `$this->ip_address_or_serial_port`
  - `port`: `$this->port`
  - `timeout_ms`: `$this->timeout_ms`
  - `uid_mwst`: `$this->uid_mwst`
  - `vat_department_mapping`: `$this->country_code === 'IT' ? ItalianVatDepartments::mapping($this->vat_department_mapping_json) : null`
  - `payment_terminal_config`: `$this->payment_terminal_config_json`
  - `has_driver_config`: `($this->driver_config_encrypted ?? []) !== []`
  - `status`: `$this->status->value`
  - `last_ping_at`: `$this->last_ping_at?->toIso8601String()`
  - `last_z_closure_at`: `$this->last_z_closure_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/fiscal-printers/devices/{id}`

- **Route Name**: `fiscal-printers.devices.destroy`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('device_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/devices/{id}/status`

- **Route Name**: `fiscal-printers.devices.status`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($handler->handle(new GetFiscalDeviceStatusQuery($device->id)), $this->message('status_checked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/devices/{id}/test-connection`

- **Route Name**: `fiscal-printers.devices.test-connection`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($devices->testConnection($device), $this->message('connection_tested'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/devices/{id}/z-closure`

- **Route Name**: `fiscal-printers.devices.z-closure`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@zClosure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\ExecuteDailyFiscalZClosureRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `closure_date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\DailyCorrispettiviClosureResource`
  - `id`: `$this->id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name])`
  - `closure_date`: `$this->closure_date->toDateString()`
  - `z_report_number`: `$this->z_report_number`
  - `receipts_count`: `$this->receipts_count`
  - `voids_count`: `$this->voids_count`
  - `returns_count`: `$this->returns_count`
  - `total_cash`: `$this->total_cash`
  - `total_electronic_payment`: `$this->total_electronic_payment`
  - `total_amount`: `$this->total_amount`
  - `total_vat_breakdown`: `$this->total_vat_breakdown_json ?? []`
  - `ade_transmission_id`: `$this->ade_transmission_id`
  - `transmission_status`: `$this->transmission_status->value`
  - `rejection_reason`: `$this->rejection_reason`
  - `corrispettivi_register_entry_id`: `$this->corrispettivi_register_entry_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `closed_by_user_id`: `$this->closed_by_user_id`
  - `closed_at`: `$this->closed_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $device`
- **Eager Loading (`with`/`load`)**: `'device:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/options`

- **Route Name**: `fiscal-printers.options`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalDeviceController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($handler->handle(), $this->message('options'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FiscalPrinterDevice::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/payment-terminal-transactions`

- **Route Name**: `fiscal-printers.terminal.store`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\InitiatePaymentTerminalTransactionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_device_id`: `['required', 'uuid', $this->existsInTenant('fiscal_printer_devices')]`
    - `pos_order_id`: `['nullable', 'uuid', $this->existsInTenant('pos_sales')]`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `currency`: `['nullable', 'string', 'size:3', 'alpha']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\PaymentTerminalTransactionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `provider`: `$this->provider->value`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `terminal_reference_id`: `$this->terminal_reference_id`
  - `authorization_code`: `$this->authorization_code`
  - `masked_pan`: `$this->masked_pan`
  - `card_brand`: `$this->card_brand`
  - `qr_payload`: `$this->qr_payload`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_final`: `$this->status->isFinal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PaymentTerminalTransaction::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/payment-terminal-transactions/{id}`

- **Route Name**: `fiscal-printers.terminal.show`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\PaymentTerminalTransactionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `provider`: `$this->provider->value`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `terminal_reference_id`: `$this->terminal_reference_id`
  - `authorization_code`: `$this->authorization_code`
  - `masked_pan`: `$this->masked_pan`
  - `card_brand`: `$this->card_brand`
  - `qr_payload`: `$this->qr_payload`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_final`: `$this->status->isFinal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', PaymentTerminalTransaction::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/payment-terminal-transactions/{id}/cancel`

- **Route Name**: `fiscal-printers.terminal.cancel`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\PaymentTerminalController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\PaymentTerminalTransactionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `provider`: `$this->provider->value`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `terminal_reference_id`: `$this->terminal_reference_id`
  - `authorization_code`: `$this->authorization_code`
  - `masked_pan`: `$this->masked_pan`
  - `card_brand`: `$this->card_brand`
  - `qr_payload`: `$this->qr_payload`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `is_final`: `$this->status->isFinal()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', PaymentTerminalTransaction::query(`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/receipts`

- **Route Name**: `fiscal-printers.receipts.index`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\ListFiscalRecordsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['nullable', 'string', Rule::in(['IT', 'CH'])]`
    - `status`: `['nullable', 'string', Rule::in(DeviceStatus::values())]`
    - `q`: `['nullable', 'string', 'max:100']`
    - `fiscal_device_id`: `['nullable', 'uuid']`
    - `document_type`: `['nullable', 'string', Rule::in(ReceiptDocumentType::values())]`
    - `transmission_status`: `['nullable', 'string', Rule::in(array_merge(ClosureTransmissionStatus::values(), ['Sent', 'Simulated', 'Failed']))]`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FiscalReceiptEmission::class`
- **Eager Loading (`with`/`load`)**: `'device:id,name,country_code,driver_protocol'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/receipts`

- **Route Name**: `fiscal-printers.receipts.store`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\EmitFiscalReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_device_id`: `['required', 'uuid', $this->existsInTenant('fiscal_printer_devices')]`
    - `pos_order_id`: `['nullable', 'uuid', $this->existsInTenant('pos_sales')]`
    - `lines`: `['required_without:pos_order_id', 'nullable', 'array', 'min:1', 'max:200']`
    - `cash_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `electronic_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `lottery_code`: `['nullable', 'string', 'max:20']`
    - `customer_tax_id`: `['nullable', 'string', 'max:20']`
    - `payment_terminal_transaction_id`: `['nullable', 'uuid', $this->existsInTenant('payment_terminal_transactions')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalReceiptEmissionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name, 'country_code' => $this->device->country_code, 'driver_protocol' => $this->device->driver_protocol->value])`
  - `document_type`: `$this->document_type->value`
  - `z_closure_number`: `$this->z_closure_number`
  - `receipt_progressive_number`: `$this->receipt_progressive_number`
  - `lottery_code`: `$this->lottery_code`
  - `customer_tax_id_for_invoice`: `$this->customer_tax_id_for_invoice`
  - `original_emission_id`: `$this->original_emission_id`
  - `original_matricola_rt`: `$this->original_matricola_rt`
  - `original_emission_date`: `$this->original_emission_date?->toDateString()`
  - `original_z_closure_number`: `$this->original_z_closure_number`
  - `original_receipt_number`: `$this->original_receipt_number`
  - `cash_amount`: `$this->cash_amount`
  - `electronic_amount`: `$this->electronic_amount`
  - `cash_rounding_delta`: `$this->cash_rounding_delta`
  - `total_amount`: `$this->total_amount`
  - `vat_breakdown`: `$this->vat_breakdown_json ?? []`
  - `transmission_status`: `$this->transmission_status->value`
  - `emitted_at`: `$this->emitted_at?->toIso8601String()`
  - `voided`: `$this->document_type === ReceiptDocumentType::SaleReceipt && (bool) ($this->getAttribute('voided_flag') ?? false)`
  - `void_reason`: `$this->void_reason`
  - `lines`: `$detail ? $this->lines_json ?? [] : null`
  - `raw_request_payload`: `$detail || $this->transmission_status === EmissionTransmissionStatus::Pending ? $this->raw_request_payload : null`
  - `raw_device_response`: `$detail ? $this->raw_device_response : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FiscalReceiptEmission::class`
- **Eager Loading (`with`/`load`)**: `'device'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/receipts/preview`

- **Route Name**: `fiscal-printers.receipts.preview`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\EmitFiscalReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fiscal_device_id`: `['required', 'uuid', $this->existsInTenant('fiscal_printer_devices')]`
    - `pos_order_id`: `['nullable', 'uuid', $this->existsInTenant('pos_sales')]`
    - `lines`: `['required_without:pos_order_id', 'nullable', 'array', 'min:1', 'max:200']`
    - `cash_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `electronic_amount`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `lottery_code`: `['nullable', 'string', 'max:20']`
    - `customer_tax_id`: `['nullable', 'string', 'max:20']`
    - `payment_terminal_transaction_id`: `['nullable', 'uuid', $this->existsInTenant('payment_terminal_transactions')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new EmitFiscalReceiptCommand((string) $data['fiscal_device_id'], $data, $this->userId())), $this->message('receipt_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FiscalReceiptEmission::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/fiscal-printers/receipts/{id}`

- **Route Name**: `fiscal-printers.receipts.show`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalReceiptEmissionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name, 'country_code' => $this->device->country_code, 'driver_protocol' => $this->device->driver_protocol->value])`
  - `document_type`: `$this->document_type->value`
  - `z_closure_number`: `$this->z_closure_number`
  - `receipt_progressive_number`: `$this->receipt_progressive_number`
  - `lottery_code`: `$this->lottery_code`
  - `customer_tax_id_for_invoice`: `$this->customer_tax_id_for_invoice`
  - `original_emission_id`: `$this->original_emission_id`
  - `original_matricola_rt`: `$this->original_matricola_rt`
  - `original_emission_date`: `$this->original_emission_date?->toDateString()`
  - `original_z_closure_number`: `$this->original_z_closure_number`
  - `original_receipt_number`: `$this->original_receipt_number`
  - `cash_amount`: `$this->cash_amount`
  - `electronic_amount`: `$this->electronic_amount`
  - `cash_rounding_delta`: `$this->cash_rounding_delta`
  - `total_amount`: `$this->total_amount`
  - `vat_breakdown`: `$this->vat_breakdown_json ?? []`
  - `transmission_status`: `$this->transmission_status->value`
  - `emitted_at`: `$this->emitted_at?->toIso8601String()`
  - `voided`: `$this->document_type === ReceiptDocumentType::SaleReceipt && (bool) ($this->getAttribute('voided_flag') ?? false)`
  - `void_reason`: `$this->void_reason`
  - `lines`: `$detail ? $this->lines_json ?? [] : null`
  - `raw_request_payload`: `$detail || $this->transmission_status === EmissionTransmissionStatus::Pending ? $this->raw_request_payload : null`
  - `raw_device_response`: `$detail ? $this->raw_device_response : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $emission`
- **Eager Loading (`with`/`load`)**: `'device'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/receipts/{id}/confirm`

- **Route Name**: `fiscal-printers.receipts.confirm`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\ConfirmBridgeReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `raw_device_response`: `['required', 'string', 'max:65535']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\FiscalPrinters\Http\Resources\FiscalReceiptEmissionResource`
  - `id`: `$this->id`
  - `pos_order_id`: `$this->pos_order_id`
  - `fiscal_device_id`: `$this->fiscal_device_id`
  - `device`: `$this->whenLoaded('device', fn(): array => ['id' => $this->device->id, 'name' => $this->device->name, 'country_code' => $this->device->country_code, 'driver_protocol' => $this->device->driver_protocol->value])`
  - `document_type`: `$this->document_type->value`
  - `z_closure_number`: `$this->z_closure_number`
  - `receipt_progressive_number`: `$this->receipt_progressive_number`
  - `lottery_code`: `$this->lottery_code`
  - `customer_tax_id_for_invoice`: `$this->customer_tax_id_for_invoice`
  - `original_emission_id`: `$this->original_emission_id`
  - `original_matricola_rt`: `$this->original_matricola_rt`
  - `original_emission_date`: `$this->original_emission_date?->toDateString()`
  - `original_z_closure_number`: `$this->original_z_closure_number`
  - `original_receipt_number`: `$this->original_receipt_number`
  - `cash_amount`: `$this->cash_amount`
  - `electronic_amount`: `$this->electronic_amount`
  - `cash_rounding_delta`: `$this->cash_rounding_delta`
  - `total_amount`: `$this->total_amount`
  - `vat_breakdown`: `$this->vat_breakdown_json ?? []`
  - `transmission_status`: `$this->transmission_status->value`
  - `emitted_at`: `$this->emitted_at?->toIso8601String()`
  - `voided`: `$this->document_type === ReceiptDocumentType::SaleReceipt && (bool) ($this->getAttribute('voided_flag') ?? false)`
  - `void_reason`: `$this->void_reason`
  - `lines`: `$detail ? $this->lines_json ?? [] : null`
  - `raw_request_payload`: `$detail || $this->transmission_status === EmissionTransmissionStatus::Pending ? $this->raw_request_payload : null`
  - `raw_device_response`: `$detail ? $this->raw_device_response : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $emission`
- **Eager Loading (`with`/`load`)**: `'device'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/fiscal-printers/receipts/{id}/return`

- **Route Name**: `fiscal-printers.receipts.return`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@return`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\VoidOrReturnFiscalReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'min:1', 'max:200']`
    - `reason`: `['nullable', 'string', 'max:255']`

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

### `POST /api/v1/fiscal-printers/receipts/{id}/void`

- **Route Name**: `fiscal-printers.receipts.void`
- **Action**: `Modules\FiscalPrinters\Http\Controllers\FiscalReceiptController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:fiscal_printers`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\FiscalPrinters\Http\Requests\VoidOrReturnFiscalReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lines`: `['nullable', 'array', 'min:1', 'max:200']`
    - `reason`: `['nullable', 'string', 'max:255']`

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

