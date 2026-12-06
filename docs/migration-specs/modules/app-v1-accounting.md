# Modulo: APP V1 ACCOUNTING

Totale endpoint: **3**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/accounting/general-ledger` | `accounting.general-ledger` | `App\Http\Controllers\Api\V1\Accounting\GeneralLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/accounting/general-ledger/export` | `accounting.general-ledger.export` | `App\Http\Controllers\Api\V1\Accounting\GeneralLedgerController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |
| `GET|HEAD` | `/api/v1/accounting/vendor-aging` | `accounting.vendor-aging` | `App\Http\Controllers\Api\V1\Accounting\VendorAgingController` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/accounting/general-ledger`

- **Route Name**: `accounting.general-ledger`
- **Action**: `App\Http\Controllers\Api\V1\Accounting\GeneralLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `50`)
  - `page` (default: `1`)
  - `account_code`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Accounting\GeneralLedgerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_date`: `['required', 'date_format:Y-m-d']`
    - `to_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `account_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9.\-]{1,20}$/']`
    - `source`: `['sometimes', Rule::in([GeneralLedgerExportService::SOURCE_ALL, GeneralLedgerExportService::SOURCE_INVOICES, GeneralLedgerExportService::SOURCE_PAYMENTS, GeneralLedgerExportService::SOURCE_BANKING])]`
    - `date_format`: `['sometimes', Rule::in([GeneralLedgerExportService::DATE_ISO, GeneralLedgerExportService::DATE_EUROPEAN])]`
    - `format`: `['sometimes', Rule::in(['csv', 'json'])]`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['entries' => array_map(fn($entry): array => $this->ledger->present($entry, $request->dateFormat()), $result['entries']), 'totals' => $result['totals'], 'pagination' => ['page' => $page, 'per_page' => $perPage, 'total_entries' => $total, 'last_page' => max(1, (int) ceil($total / $perPage))]], __('accounting.messages.ledger_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ledger->page()`, `$this->ledger->present()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/general-ledger/export`

- **Route Name**: `accounting.general-ledger.export`
- **Action**: `App\Http\Controllers\Api\V1\Accounting\GeneralLedgerController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `format` (default: `'csv'`)
  - `account_code`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Accounting\GeneralLedgerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_date`: `['required', 'date_format:Y-m-d']`
    - `to_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:from_date']`
    - `account_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9.\-]{1,20}$/']`
    - `source`: `['sometimes', Rule::in([GeneralLedgerExportService::SOURCE_ALL, GeneralLedgerExportService::SOURCE_INVOICES, GeneralLedgerExportService::SOURCE_PAYMENTS, GeneralLedgerExportService::SOURCE_BANKING])]`
    - `date_format`: `['sometimes', Rule::in([GeneralLedgerExportService::DATE_ISO, GeneralLedgerExportService::DATE_EUROPEAN])]`
    - `format`: `['sometimes', Rule::in(['csv', 'json'])]`
    - `page`: `['sometimes', 'integer', 'min:1']`
    - `per_page`: `['sometimes', 'integer', 'min:1', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['entries' => array_map(fn($entry): array => $this->ledger->present($entry, $request->dateFormat()), $entries), 'totals' => $this->ledger->totals($entries)], __('accounting.messages.ledger_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->ledger->entries()`, `$this->ledger->present()`, `$this->ledger->totals()`, `$this->ledger->stream()`, `$this->ledger->writeCsv()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->input('format', 'csv') === 'json')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/vendor-aging`

- **Route Name**: `accounting.vendor-aging`
- **Action**: `App\Http\Controllers\Api\V1\Accounting\VendorAgingController`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Accounting\VendorAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of_date`: `['sometimes', 'date_format:Y-m-d']`
    - `supplier_id`: `['sometimes', 'uuid', Rule::exists('contacts', 'id')->where(fn($query) => $query->where('tenant_id', app(TenantContext::class)->getTenantId())->orWhereNull('tenant_id'))]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($aging->report($request->asOf(), $request->supplierId()), __('accounting.messages.vendor_aging_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

