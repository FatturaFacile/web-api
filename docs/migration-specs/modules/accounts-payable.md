# Modulo: ACCOUNTS PAYABLE

Totale endpoint: **43**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/accounting/payables/aging` | `accounts-payable.payables.aging` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@agingReport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounting/payables/aging/export/{format}` | `accounts-payable.payables.aging.export` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@exportAging` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounting/payables/batches` | `accounts-payable.payables.batches.index` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@batches` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/batches` | `accounts-payable.payables.batches.store` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@createBatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/batches/preview` | `accounts-payable.payables.batches.preview` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read` |
| `GET|HEAD` | `/api/v1/accounting/payables/batches/{id}` | `accounts-payable.payables.batches.show` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/batches/{id}/approve` | `accounts-payable.payables.batches.approve` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write` |
| `POST` | `/api/v1/accounting/payables/batches/{id}/cancel` | `accounts-payable.payables.batches.cancel` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/batches/{id}/execute` | `accounts-payable.payables.batches.execute` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/batches/{id}/reject` | `accounts-payable.payables.batches.reject` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write` |
| `POST` | `/api/v1/accounting/payables/batches/{id}/submit` | `accounts-payable.payables.batches.submit` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounting/payables/items` | `accounts-payable.payables.items.index` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounting/payables/items/summary` | `accounts-payable.payables.items.summary` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounting/payables/items/{id}` | `accounts-payable.payables.items.show` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@item` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/items/{id}/block` | `accounts-payable.payables.items.block` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@block` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounting/payables/items/{id}/release` | `accounts-payable.payables.items.release` | `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/aging` | `accounts-payable.aging` | `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/aging/export/pdf` | `accounts-payable.aging.pdf` | `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/aging/export/xlsx` | `accounts-payable.aging.xlsx` | `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@xlsx` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/open-items` | `accounts-payable.open-items.index` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/open-items` | `accounts-payable.open-items.store` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/open-items/{id}` | `accounts-payable.open-items.show` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/open-items/{id}/block` | `accounts-payable.open-items.block` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@block` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/open-items/{id}/dispute` | `accounts-payable.open-items.dispute` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@dispute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/open-items/{id}/history` | `accounts-payable.open-items.history` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@history` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/open-items/{id}/release` | `accounts-payable.open-items.release` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `PUT` | `/api/v1/accounts-payable/open-items/{id}/skonto-terms` | `accounts-payable.open-items.skonto-terms` | `Modules\AccountsPayable\Http\Controllers\OpenItemController@skontoTerms` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/payment-runs` | `accounts-payable.payment-runs.index` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs` | `accounts-payable.payment-runs.store` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs/preview` | `accounts-payable.payment-runs.preview` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read` |
| `GET|HEAD` | `/api/v1/accounts-payable/payment-runs/{id}` | `accounts-payable.payment-runs.show` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/approve` | `accounts-payable.payment-runs.approve` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/cancel` | `accounts-payable.payment-runs.cancel` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/execute` | `accounts-payable.payment-runs.execute` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@execute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `DELETE` | `/api/v1/accounts-payable/payment-runs/{id}/items/{itemId}` | `accounts-payable.payment-runs.items.destroy` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@removeItem` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/recall` | `accounts-payable.payment-runs.recall` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@recall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/reject` | `accounts-payable.payment-runs.reject` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write` |
| `POST` | `/api/v1/accounts-payable/payment-runs/{id}/submit` | `accounts-payable.payment-runs.submit` | `Modules\AccountsPayable\Http\Controllers\PaymentRunController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `GET|HEAD` | `/api/v1/accounts-payable/supplier-terms` | `accounts-payable.supplier-terms.index` | `Modules\AccountsPayable\Http\Controllers\SupplierTermController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/supplier-terms` | `accounts-payable.supplier-terms.store` | `Modules\AccountsPayable\Http\Controllers\SupplierTermController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `POST` | `/api/v1/accounts-payable/supplier-terms/parse` | `accounts-payable.supplier-terms.parse` | `Modules\AccountsPayable\Http\Controllers\SupplierTermController@parse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read` |
| `PUT` | `/api/v1/accounts-payable/supplier-terms/{id}` | `accounts-payable.supplier-terms.update` | `Modules\AccountsPayable\Http\Controllers\SupplierTermController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |
| `DELETE` | `/api/v1/accounts-payable/supplier-terms/{id}` | `accounts-payable.supplier-terms.destroy` | `Modules\AccountsPayable\Http\Controllers\SupplierTermController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/accounting/payables/aging`

- **Route Name**: `accounts-payable.payables.aging`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@agingReport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->presenter->aging($report)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->aging->report()`, `$this->presenter->aging()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/aging/export/{format}`

- **Route Name**: `accounts-payable.payables.aging.export`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@exportAging`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `format`
- **Query/Input Estratti**:
  - `locale`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->aging->report()`, `$this->exporter->pdf()`, `$this->exporter->xlsx()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/batches`

- **Route Name**: `accounts-payable.payables.batches.index`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@batches`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBatchIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(['draft', 'pending_approval', 'approved', 'rejected', 'executed', 'cancelled'])]`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\PayableBatchResource`
  - `__raw__`: `app(AccountingPayablesPresenter::class)->batch($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches`

- **Route Name**: `accounts-payable.payables.batches.store`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@createBatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBatchCriteriaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cutoff_date`: `['required', 'date']`
    - `prioritize_skonto`: `['required', 'boolean']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `item_ids`: `[$creating ? 'required' : 'nullable', 'array', 'max:2000', $creating ? 'min:1' : 'min:0']`
    - `item_ids.*`: `['uuid']`
    - `set_off_ids`: `[$creating ? 'present' : 'nullable', 'array', 'max:2000']`
    - `set_off_ids.*`: `['uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/preview`

- **Route Name**: `accounts-payable.payables.batches.preview`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBatchCriteriaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `cutoff_date`: `['required', 'date']`
    - `prioritize_skonto`: `['required', 'boolean']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `supplier_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `item_ids`: `[$creating ? 'required' : 'nullable', 'array', 'max:2000', $creating ? 'min:1' : 'min:0']`
    - `item_ids.*`: `['uuid']`
    - `set_off_ids`: `[$creating ? 'present' : 'nullable', 'array', 'max:2000']`
    - `set_off_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => ['cutoff_date' => $criteria['cutoff_date'], 'currency' => $criteria['currency'], 'candidates' => $this->presented($tenantId, $proposal['candidates']->pluck('id')->all(), $today), 'credit_notes' => $this->presented($tenantId, $proposal['credits']->pluck('id')->all(), $today), 'excluded' => $excluded, 'batch' => $this->presenter->plannedBatch($proposal['plan'], $criteria['cutoff_date'], $criteria['currency'], $criteria['include_skonto'])]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->proposal()`, `$this->presenter->excludedReason()`, `$this->presenter->plannedBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/batches/{id}`

- **Route Name**: `accounts-payable.payables.batches.show`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/{id}/approve`

- **Route Name**: `accounts-payable.payables.batches.approve`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBatchDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('accounts-payable.payables.batches.reject') ? 'required' : 'nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/{id}/cancel`

- **Route Name**: `accounts-payable.payables.batches.cancel`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/{id}/execute`

- **Route Name**: `accounts-payable.payables.batches.execute`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/{id}/reject`

- **Route Name**: `accounts-payable.payables.batches.reject`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBatchDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `[$this->routeIs('accounts-payable.payables.batches.reject') ? 'required' : 'nullable', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/batches/{id}/submit`

- **Route Name**: `accounts-payable.payables.batches.submit`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/items`

- **Route Name**: `accounts-payable.payables.items.index`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `25`)
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesItemsIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::in(['open', 'in_batch', 'authorized', 'paid', 'disputed', 'blocked'])]`
    - `document_type`: `['nullable', Rule::in(['xml_invoice', 'qr_bill', 'manual_bill', 'credit_note'])]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `skonto_only`: `['nullable', 'boolean']`
    - `open_only`: `['nullable', 'boolean']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\PayableItemResource`
  - `__raw__`: `app(AccountingPayablesPresenter::class)->item($this->resource, (bool) $request->routeIs('accounts-payable.payables.items.show', 'accounts-payable.payables.items.block', 'accounts-payable.payables.items.release'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/items/summary`

- **Route Name**: `accounts-payable.payables.items.summary`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->items->summary($this->tenantId(), $request->currency(), CarbonImmutable::today())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->summary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounting/payables/items/{id}`

- **Route Name**: `accounts-payable.payables.items.show`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@item`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->presenter->item($this->items->find($this->tenantId(), $id), true)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->presenter->item()`, `$this->items->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/items/{id}/block`

- **Route Name**: `accounts-payable.payables.items.block`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@block`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesBlockRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `kind`: `['required', Rule::in(['dispute', 'block'])]`
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->presenter->item($item, true)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->hold()`, `$this->presenter->item()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounting/payables/items/{id}/release`

- **Route Name**: `accounts-payable.payables.items.release`
- **Action**: `Modules\AccountsPayable\Http\Controllers\AccountingPayablesController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:ledger,read`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\HoldOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->presenter->item($item, true)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->release()`, `$this->presenter->item()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/aging`

- **Route Name**: `accounts-payable.aging`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `detail` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($report, __('accounts_payable.messages.aging_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->aging->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/aging/export/pdf`

- **Route Name**: `accounts-payable.aging.pdf`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->aging->report()`, `$this->exporter->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/aging/export/xlsx`

- **Route Name**: `accounts-payable.aging.xlsx`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PayablesAgingController@xlsx`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PayablesAgingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`
    - `supplier_id`: `['nullable', 'uuid']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `detail`: `['nullable', 'boolean']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->aging->report()`, `$this->exporter->xlsx()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/open-items`

- **Route Name**: `accounts-payable.open-items.index`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\OpenItemIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', Rule::in(OpenItemStatus::values())]`
    - `kind`: `['nullable', Rule::enum(OpenItemKind::class)]`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `due_from`: `['nullable', 'date']`
    - `due_to`: `['nullable', 'date', 'after_or_equal:due_from']`
    - `as_of`: `['nullable', 'date']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `only_payable`: `['nullable', 'boolean']`
    - `skonto_eligible`: `['nullable', 'boolean']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/open-items`

- **Route Name**: `accounts-payable.open-items.store`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\StoreOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `kind`: `['nullable', Rule::enum(OpenItemKind::class)]`
    - `document_number`: `['required', 'string', 'max:100']`
    - `document_date`: `['required', 'date']`
    - `due_date`: `['required', 'date', 'after_or_equal:document_date']`
    - `currency`: `['required', 'string', 'size:3']`
    - `amount`: `['required', 'numeric', 'gt:0', 'max:9999999999999.99']`
    - `creditor_iban`: `['nullable', 'string', 'max:40', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{10,30}$/']`
    - `skonto_percentage`: `['nullable', 'numeric', 'gt:0', 'max:100', 'required_with:skonto_days']`
    - `skonto_days`: `['nullable', 'integer', 'min:0', 'max:365', 'required_with:skonto_percentage']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->createManual()`, `$this->items->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/open-items/{id}`

- **Route Name**: `accounts-payable.open-items.show`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\ShowOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/open-items/{id}/block`

- **Route Name**: `accounts-payable.open-items.block`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@block`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\HoldOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->hold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/open-items/{id}/dispute`

- **Route Name**: `accounts-payable.open-items.dispute`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@dispute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\HoldOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->hold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/open-items/{id}/history`

- **Route Name**: `accounts-payable.open-items.history`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@history`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemEventResource`
  - `id`: `$this->id`
  - `event`: `$this->event`
  - `from_status`: `$this->from_status`
  - `to_status`: `$this->to_status`
  - `reason`: `$this->reason`
  - `actor_id`: `$this->actor_id`
  - `context`: `$this->context`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->history()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/open-items/{id}/release`

- **Route Name**: `accounts-payable.open-items.release`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\HoldOpenItemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->release()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/accounts-payable/open-items/{id}/skonto-terms`

- **Route Name**: `accounts-payable.open-items.skonto-terms`
- **Action**: `Modules\AccountsPayable\Http\Controllers\OpenItemController@skontoTerms`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\SkontoTermsOverrideRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `skonto_percentage`: `['present', 'nullable', 'numeric', 'gt:0', 'max:100', 'required_with:skonto_days']`
    - `skonto_days`: `['present', 'nullable', 'integer', 'min:0', 'max:365', 'required_with:skonto_percentage']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\OpenItemResource`
  - `__raw__`: `['id' => $this->id, 'supplier_id' => $this->supplier_id, 'supplier_name' => $supplier === null ? null : ($supplier->company_name ?: (trim($supplier->first_name . ' ' . $supplier->last_name) ?: null)), 'passive_invoice_id' => $this->passive_invoice_id, 'source' => $this->source, 'kind' => $this->kind, 'document_number' => $this->document_number, 'document_date' => $this->document_date->toDateString(), 'due_date' => $this->due_date->toDateString(), 'currency' => $this->currency, 'original_amount' => (string) $this->original_amount, 'paid_amount' => (string) $this->paid_amount, 'discount_taken_amount' => (string) $this->discount_taken_amount, 'open_amount' => (string) $this->open_amount, 'creditor_iban' => $this->creditor_iban, 'status' => $this->status, 'hold' => $this->isHeld() ? ['type' => $this->status === 'disputed' ? 'dispute' : 'administrative_block', 'reason' => $this->hold_reason, 'held_at' => $this->held_at?->toIso8601String(), 'held_by' => $this->held_by] : null, 'payment_block' => $this->getAttribute('payment_block'), 'payment_run_id' => $this->getAttribute('payment_run_id'), 'days_past_due' => max(0, $this->daysPastDue(now())), 'notes' => $this->notes] + (array) ($this->getAttribute('skonto') ?? []) + ['created_at' => $this->created_at?->toIso8601String(), 'updated_at' => $this->updated_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->items->setSkontoTerms()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/payment-runs`

- **Route Name**: `accounts-payable.payment-runs.index`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `supplier_id`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PaymentRunIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', Rule::in(PaymentRunStatus::values())]`
    - `supplier_id`: `['nullable', 'uuid']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\PaymentRunResource`
  - `id`: `$this->id`
  - `run_number`: `$this->run_number`
  - `status`: `$this->status`
  - `currency`: `$this->currency`
  - `cutoff_date`: `$this->cutoff_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `bank_account_id`: `$this->bank_account_id`
  - `include_skonto`: `$this->include_skonto`
  - `net_credit_notes`: `$this->net_credit_notes`
  - `totals`: `['debit_total' => (string) $this->debit_total, 'credit_netted_total' => (string) $this->credit_netted_total, 'skonto_total' => (string) $this->skonto_total, 'net_total' => (string) $this->net_total, 'items_count' => $this->items_count, 'transfers_count' => $this->transfers_count]`
  - `excluded`: `$this->excluded ?? []`
  - `notes`: `$this->notes`
  - `workflow`: `['created_by' => $this->created_by, 'submitted_by' => $this->submitted_by, 'submitted_at' => $this->submitted_at?->toIso8601String(), 'approved_by' => $this->approved_by, 'approved_at' => $this->approved_at?->toIso8601String(), 'rejected_by' => $this->rejected_by, 'rejected_at' => $this->rejected_at?->toIso8601String(), 'rejection_reason' => $this->rejection_reason, 'executed_by' => $this->executed_by, 'executed_at' => $this->executed_at?->toIso8601String()]`
  - `items`: `$this->whenLoaded('items', fn(): array => $this->items->map(static fn(ApPaymentRunItem $item): array => ['id' => $item->id, 'open_item_id' => $item->open_item_id, 'transfer_id' => $item->transfer_id, 'supplier_id' => $item->supplier_id, 'document_number' => $item->getAttribute('document_number'), 'item_status' => $item->getAttribute('item_status'), 'kind' => $item->kind, 'selection_reason' => $item->selection_reason, 'open_amount' => (string) $item->open_amount, 'skonto_percentage' => $item->skonto_percentage === null ? null : (string) $item->skonto_percentage, 'skonto_deadline' => $item->skonto_deadline?->toDateString(), 'skonto_amount' => (string) $item->skonto_amount, 'credit_applied_amount' => (string) $item->credit_applied_amount, 'cash_amount' => (string) $item->cash_amount, 'credit_used_amount' => (string) $item->credit_used_amount])->all())`
  - `transfers`: `$this->whenLoaded('transfers', fn(): array => $this->transfers->map(static fn(ApPaymentRunTransfer $transfer): array => ['id' => $transfer->id, 'supplier_id' => $transfer->supplier_id, 'creditor_iban' => $transfer->creditor_iban, 'currency' => $transfer->currency, 'gross_amount' => (string) $transfer->gross_amount, 'skonto_amount' => (string) $transfer->skonto_amount, 'credit_netted_amount' => (string) $transfer->credit_netted_amount, 'amount' => (string) $transfer->amount, 'items_count' => $transfer->items_count, 'reference' => $transfer->reference, 'status' => $transfer->status])->all())`
  - `offsets`: `$this->whenLoaded('offsets', fn(): array => $this->offsets->map(static fn(ApPaymentRunOffset $offset): array => ['debit_item_id' => $offset->debit_item_id, 'credit_item_id' => $offset->credit_item_id, 'amount' => (string) $offset->amount])->all())`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs`

- **Route Name**: `accounts-payable.payment-runs.store`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PaymentRunCriteriaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `currency`: `['required', 'string', 'size:3']`
    - `cutoff_date`: `['required', 'date']`
    - `execution_date`: `['required', 'date', 'after_or_equal:today']`
    - `bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `include_skonto`: `['nullable', 'boolean']`
    - `net_credit_notes`: `['nullable', 'boolean']`
    - `supplier_ids`: `['nullable', 'array', 'max:500']`
    - `supplier_ids.*`: `['uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `item_ids`: `['nullable', 'array', 'max:2000']`
    - `item_ids.*`: `['uuid']`
    - `set_off_ids`: `['nullable', 'array', 'max:2000']`
    - `set_off_ids.*`: `['uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($run), __('accounts_payable.messages.payment_run_created'), 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/preview`

- **Route Name**: `accounts-payable.payment-runs.preview`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\PaymentRunCriteriaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `currency`: `['required', 'string', 'size:3']`
    - `cutoff_date`: `['required', 'date']`
    - `execution_date`: `['required', 'date', 'after_or_equal:today']`
    - `bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `include_skonto`: `['nullable', 'boolean']`
    - `net_credit_notes`: `['nullable', 'boolean']`
    - `supplier_ids`: `['nullable', 'array', 'max:500']`
    - `supplier_ids.*`: `['uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `item_ids`: `['nullable', 'array', 'max:2000']`
    - `item_ids.*`: `['uuid']`
    - `set_off_ids`: `['nullable', 'array', 'max:2000']`
    - `set_off_ids.*`: `['uuid']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->runs->preview($this->tenantId(), $request->criteria()), __('accounts_payable.messages.payment_run_previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/payment-runs/{id}`

- **Route Name**: `accounts-payable.payment-runs.show`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present($this->runs->find($this->tenantId(), $id)), __('accounts_payable.messages.payment_run_retrieved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/approve`

- **Route Name**: `accounts-payable.payment-runs.approve`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->approve($this->tenantId(), $id, (string) $this->userId($request))), __('accounts_payable.messages.payment_run_approved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/cancel`

- **Route Name**: `accounts-payable.payment-runs.cancel`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\CancelPaymentRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->cancel($this->tenantId(), $id, $this->userId($request), is_string($reason) ? $reason : null)), __('accounts_payable.messages.payment_run_cancelled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/execute`

- **Route Name**: `accounts-payable.payment-runs.execute`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@execute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->execute($this->tenantId(), $id, $this->userId($request))), __('accounts_payable.messages.payment_run_executed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/accounts-payable/payment-runs/{id}/items/{itemId}`

- **Route Name**: `accounts-payable.payment-runs.items.destroy`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@removeItem`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`, `itemId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->removeItem($this->tenantId(), $id, $itemId, $this->userId($request))), __('accounts_payable.messages.payment_run_item_removed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->removeItem()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/recall`

- **Route Name**: `accounts-payable.payment-runs.recall`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@recall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->recall($this->tenantId(), $id)), __('accounts_payable.messages.payment_run_recalled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->recall()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/reject`

- **Route Name**: `accounts-payable.payment-runs.reject`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable_approval,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\RejectPaymentRunRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'min:3', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->reject($this->tenantId(), $id, (string) $this->userId($request), (string) $request->validated('reason'))), __('accounts_payable.messages.payment_run_rejected'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/payment-runs/{id}/submit`

- **Route Name**: `accounts-payable.payment-runs.submit`
- **Action**: `Modules\AccountsPayable\Http\Controllers\PaymentRunController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\EmptyActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($this->runs->submit($this->tenantId(), $id, $this->userId($request))), __('accounts_payable.messages.payment_run_submitted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->runs->submit()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/accounts-payable/supplier-terms`

- **Route Name**: `accounts-payable.supplier-terms.index`
- **Action**: `Modules\AccountsPayable\Http\Controllers\SupplierTermController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `supplier_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\SupplierTermResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `skonto_percentage`: `(string) $this->skonto_percentage`
  - `skonto_days`: `$this->skonto_days`
  - `net_days`: `$this->net_days`
  - `clause`: `$this->clause`
  - `reference`: `$this->reference`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terms->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/supplier-terms`

- **Route Name**: `accounts-payable.supplier-terms.store`
- **Action**: `Modules\AccountsPayable\Http\Controllers\SupplierTermController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\SupplierTermRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `$creating ? ['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)] : ['prohibited']`
    - `clause`: `['nullable', 'string', 'max:255', Rule::requiredIf($creating && !$this->filled('skonto_percentage'))]`
    - `skonto_percentage`: `['nullable', 'numeric', 'gt:0', 'max:100', Rule::requiredIf($creating && $this->filled('skonto_days'))]`
    - `skonto_days`: `['nullable', 'integer', 'min:0', 'max:365', Rule::requiredIf($creating && $this->filled('skonto_percentage'))]`
    - `net_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\SupplierTermResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `skonto_percentage`: `(string) $this->skonto_percentage`
  - `skonto_days`: `$this->skonto_days`
  - `net_days`: `$this->net_days`
  - `clause`: `$this->clause`
  - `reference`: `$this->reference`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terms->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/accounts-payable/supplier-terms/parse`

- **Route Name**: `accounts-payable.supplier-terms.parse`
- **Action**: `Modules\AccountsPayable\Http\Controllers\SupplierTermController@parse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\ParseClauseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `clause`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['skonto_percentage' => $terms->percentage, 'skonto_days' => $terms->days, 'net_days' => $terms->netDays], __('accounts_payable.messages.clause_parsed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terms->parse()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($terms === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/accounts-payable/supplier-terms/{id}`

- **Route Name**: `accounts-payable.supplier-terms.update`
- **Action**: `Modules\AccountsPayable\Http\Controllers\SupplierTermController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AccountsPayable\Http\Requests\SupplierTermRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `supplier_id`: `$creating ? ['required', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)] : ['prohibited']`
    - `clause`: `['nullable', 'string', 'max:255', Rule::requiredIf($creating && !$this->filled('skonto_percentage'))]`
    - `skonto_percentage`: `['nullable', 'numeric', 'gt:0', 'max:100', Rule::requiredIf($creating && $this->filled('skonto_days'))]`
    - `skonto_days`: `['nullable', 'integer', 'min:0', 'max:365', Rule::requiredIf($creating && $this->filled('skonto_percentage'))]`
    - `net_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `valid_from`: `['nullable', 'date']`
    - `valid_to`: `['nullable', 'date', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AccountsPayable\Http\Resources\SupplierTermResource`
  - `id`: `$this->id`
  - `supplier_id`: `$this->supplier_id`
  - `skonto_percentage`: `(string) $this->skonto_percentage`
  - `skonto_days`: `$this->skonto_days`
  - `net_days`: `$this->net_days`
  - `clause`: `$this->clause`
  - `reference`: `$this->reference`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terms->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/accounts-payable/supplier-terms/{id}`

- **Route Name**: `accounts-payable.supplier-terms.destroy`
- **Action**: `Modules\AccountsPayable\Http\Controllers\SupplierTermController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:accounts_payable`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('accounts_payable.messages.supplier_term_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->terms->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

