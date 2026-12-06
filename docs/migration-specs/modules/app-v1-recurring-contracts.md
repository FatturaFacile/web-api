# Modulo: APP V1 RECURRING CONTRACTS

Totale endpoint: **18**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/price-indices` | `price-indices.index` | `App\Http\Controllers\Api\V1\RecurringContracts\PriceIndexRateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/price-indices` | `price-indices.store` | `App\Http\Controllers\Api\V1\RecurringContracts\PriceIndexRateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-billing/preview` | `recurring-billing.preview` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-billing/runs` | `recurring-billing.runs.index` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-billing/runs` | `recurring-billing.runs.store` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-billing/runs/{id}` | `recurring-billing.runs.show` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-contracts` | `recurring-contracts.index` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts` | `recurring-contracts.store` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-contracts/metrics` | `recurring-contracts.metrics` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@metrics` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `GET|HEAD` | `/api/v1/recurring-contracts/{id}` | `recurring-contracts.show` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `PUT` | `/api/v1/recurring-contracts/{id}` | `recurring-contracts.update` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `DELETE` | `/api/v1/recurring-contracts/{id}` | `recurring-contracts.destroy` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/activate` | `recurring-contracts.activate` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/apply-indexation` | `recurring-contracts.apply-indexation` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@applyIndexation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/bill-now` | `recurring-contracts.bill-now` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@billNow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/cancel` | `recurring-contracts.cancel` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/renew` | `recurring-contracts.renew` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@renew` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |
| `POST` | `/api/v1/recurring-contracts/{id}/suspend` | `recurring-contracts.suspend` | `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/price-indices`

- **Route Name**: `price-indices.index`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\PriceIndexRateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `index_type`
  - `period`
  - `per_page` (default: `24`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\RecurringContracts\PriceIndexRateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `index_type`: `$this->index_type`
  - `period`: `$this->period`
  - `index_value`: `(string) $this->index_value`
  - `published_at`: `$this->published_at?->toDateString()`
  - `source_reference`: `$this->source_reference`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('index_type'))`
  - Branch: `if ($request->filled('period'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/price-indices`

- **Route Name**: `price-indices.store`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\PriceIndexRateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\RecurringContracts\StorePriceIndexRateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `index_type`: `['required', 'string', Rule::in(['istat_foi', 'swiss_ipc'])]`
    - `period`: `['required', 'string', 'regex:/^\d{4}-\d{2}$/']`
    - `index_value`: `['required', 'numeric', 'gt:0']`
    - `published_at`: `['nullable', 'date']`
    - `source_reference`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\PriceIndexRateResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `index_type`: `$this->index_type`
  - `period`: `$this->period`
  - `index_value`: `(string) $this->index_value`
  - `published_at`: `$this->published_at?->toDateString()`
  - `source_reference`: `$this->source_reference`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-billing/preview`

- **Route Name**: `recurring-billing.preview`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `cutoff_date`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['cutoff_date' => $cutoffDate->toDateString(), 'total_due' => count($preview), 'items' => $preview])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batchProcessor->previewDueContracts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-billing/runs`

- **Route Name**: `recurring-billing.runs.index`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringBillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_type`: `$this->run_type`
  - `target_date`: `$this->target_date?->toDateString()`
  - `status`: `$this->status`
  - `contracts_processed`: `$this->contracts_processed`
  - `invoices_generated`: `$this->invoices_generated`
  - `total_amount`: `(string) $this->total_amount`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `items`: `RecurringBillingRunItemResource::collection($this->whenLoaded('items'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringBillingRunItemResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `contract_number`: `$this->contract?->contract_number`
    - `customer_name`: `$this->contract?->customer?->company_name`
    - `billing_period_start`: `$this->billing_period_start?->toDateString()`
    - `billing_period_end`: `$this->billing_period_end?->toDateString()`
    - `idempotency_key`: `$this->idempotency_key`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice?->invoice_number`
    - `invoice_total`: `$this->invoice ? (string) $this->invoice->total_gross : null`
    - `status`: `$this->status`
    - `error_message`: `$this->error_message`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-billing/runs`

- **Route Name**: `recurring-billing.runs.store`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `cutoff_date`
  - `contract_ids`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cutoff_date`: `['nullable', 'date']`
  - `contract_ids`: `['nullable', 'array']`
  - `contract_ids.*`: `['uuid', 'exists:recurring_contracts,id']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringBillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_type`: `$this->run_type`
  - `target_date`: `$this->target_date?->toDateString()`
  - `status`: `$this->status`
  - `contracts_processed`: `$this->contracts_processed`
  - `invoices_generated`: `$this->invoices_generated`
  - `total_amount`: `(string) $this->total_amount`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `items`: `RecurringBillingRunItemResource::collection($this->whenLoaded('items'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringBillingRunItemResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `contract_number`: `$this->contract?->contract_number`
    - `customer_name`: `$this->contract?->customer?->company_name`
    - `billing_period_start`: `$this->billing_period_start?->toDateString()`
    - `billing_period_end`: `$this->billing_period_end?->toDateString()`
    - `idempotency_key`: `$this->idempotency_key`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice?->invoice_number`
    - `invoice_total`: `$this->invoice ? (string) $this->invoice->total_gross : null`
    - `status`: `$this->status`
    - `error_message`: `$this->error_message`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['items.contract.customer', 'items.invoice']`
- **Service / Action Calls**: `$this->batchProcessor->executeBatchRun()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-billing/runs/{id}`

- **Route Name**: `recurring-billing.runs.show`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringBillingRunController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringBillingRunResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `run_type`: `$this->run_type`
  - `target_date`: `$this->target_date?->toDateString()`
  - `status`: `$this->status`
  - `contracts_processed`: `$this->contracts_processed`
  - `invoices_generated`: `$this->invoices_generated`
  - `total_amount`: `(string) $this->total_amount`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `items`: `RecurringBillingRunItemResource::collection($this->whenLoaded('items'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringBillingRunItemResource`**:
    - `id`: `$this->id`
    - `run_id`: `$this->run_id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `contract_number`: `$this->contract?->contract_number`
    - `customer_name`: `$this->contract?->customer?->company_name`
    - `billing_period_start`: `$this->billing_period_start?->toDateString()`
    - `billing_period_end`: `$this->billing_period_end?->toDateString()`
    - `idempotency_key`: `$this->idempotency_key`
    - `invoice_id`: `$this->invoice_id`
    - `invoice_number`: `$this->invoice?->invoice_number`
    - `invoice_total`: `$this->invoice ? (string) $this->invoice->total_gross : null`
    - `status`: `$this->status`
    - `error_message`: `$this->error_message`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-contracts`

- **Route Name**: `recurring-contracts.index`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `status`
  - `contract_type`
  - `customer_id`
  - `due_before`
  - `renewing_within_days`
  - `search`
  - `per_page` (default: `15`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('status'))`
  - Branch: `if ($request->filled('contract_type'))`
  - Branch: `if ($request->filled('customer_id'))`
  - Branch: `if ($request->filled('due_before'))`
  - Branch: `if ($request->filled('renewing_within_days'))`
  - Branch: `if ($request->filled('search'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts`

- **Route Name**: `recurring-contracts.store`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\RecurringContracts\StoreRecurringContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['required', 'uuid', 'exists:contacts,id']`
    - `contract_number`: `['nullable', 'string', 'max:64', Rule::unique('recurring_contracts', 'contract_number')->where('tenant_id', $tenantId)]`
    - `title`: `['required', 'string', 'max:255']`
    - `contract_type`: `['required', 'string', Rule::in(['maintenance', 'rental', 'software_license', 'service_subscription'])]`
    - `status`: `['nullable', 'string', Rule::in(['draft', 'active', 'suspended', 'expired', 'cancelled'])]`
    - `start_date`: `['required', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `billing_frequency`: `['required', 'string', Rule::in(['monthly', 'quarterly', 'semi_annual', 'annual', 'custom_days'])]`
    - `custom_interval_days`: `['nullable', 'required_if:billing_frequency,custom_days', 'integer', 'min:1']`
    - `billing_timing`: `['required', 'string', Rule::in(['in_advance', 'in_arrears'])]`
    - `next_billing_date`: `['nullable', 'date']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `renewal_period_months`: `['nullable', 'integer', 'min:1']`
    - `notice_period_days`: `['nullable', 'integer', 'min:0']`
    - `currency`: `['required', 'string', Rule::in(['CHF', 'EUR'])]`
    - `payment_term_id`: `['nullable', 'uuid', 'exists:payment_terms,id']`
    - `payment_method`: `['nullable', 'string', 'max:64']`
    - `invoice_auto_issue`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['required', 'array', 'min:1']`
    - `lines.*.product_id`: `['nullable', 'uuid', 'exists:products,id']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.quantity`: `['required', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required', 'numeric', 'gte:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.vat_rate_id`: `['nullable', 'uuid']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.proration_mode`: `['nullable', 'string', Rule::in(['none', 'daily_exact', 'thirty_day_month'])]`
    - `lines.*.sort_order`: `['nullable', 'integer', 'min:0']`
    - `indexation_clause`: `['nullable', 'array']`
    - `indexation_clause.index_type`: `['required_with:indexation_clause', 'string', Rule::in(['none', 'istat_foi', 'swiss_ipc'])]`
    - `indexation_clause.base_index_value`: `['required_with:indexation_clause', 'numeric', 'gt:0']`
    - `indexation_clause.base_index_period`: `['required_with:indexation_clause', 'string', 'regex:/^\d{4}-\d{2}$/']`
    - `indexation_clause.adjustment_frequency_months`: `['nullable', 'integer', 'min:1']`
    - `indexation_clause.pass_through_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `indexation_clause.floor_percent`: `['nullable', 'numeric']`
    - `indexation_clause.cap_percent`: `['nullable', 'numeric']`
    - `indexation_clause.next_adjustment_date`: `['required_with:indexation_clause', 'date']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->writer->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-contracts/metrics`

- **Route Name**: `recurring-contracts.metrics`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@metrics`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['active_count' => $activeCount, 'draft_count' => $draftCount, 'suspended_count' => $suspendedCount, 'due_for_billing_count' => $dueCount, 'expiring_in_30_days_count' => $expiringCount, 'mrr' => ['CHF' => $mrrChf, 'EUR' => $mrrEur], 'arr' => ['CHF' => $arrChf, 'EUR' => $arrEur]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($contract->currency === 'CHF')`
  - Branch: `else (ramo negativo di `$contract->currency === 'CHF'`)`
  - Branch: `match ($contract->billing_frequency) => 'monthly'`
  - Branch: `match ($contract->billing_frequency) => 'quarterly'`
  - Branch: `match ($contract->billing_frequency) => 'semi_annual'`
  - Branch: `match ($contract->billing_frequency) => 'annual'`
  - Branch: `match ($contract->billing_frequency) => 'custom_days'`
  - Branch: `match ($contract->billing_frequency) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/recurring-contracts/{id}`

- **Route Name**: `recurring-contracts.show`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/recurring-contracts/{id}`

- **Route Name**: `recurring-contracts.update`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\RecurringContracts\UpdateRecurringContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `['sometimes', 'required', 'uuid', 'exists:contacts,id']`
    - `contract_number`: `['sometimes', 'required', 'string', 'max:64', Rule::unique('recurring_contracts', 'contract_number')->where('tenant_id', $tenantId)->ignore($contractId)]`
    - `title`: `['sometimes', 'required', 'string', 'max:255']`
    - `contract_type`: `['sometimes', 'required', 'string', Rule::in(['maintenance', 'rental', 'software_license', 'service_subscription'])]`
    - `status`: `['nullable', 'string', Rule::in(['draft', 'active', 'suspended', 'expired', 'cancelled'])]`
    - `start_date`: `['sometimes', 'required', 'date']`
    - `end_date`: `['nullable', 'date']`
    - `billing_frequency`: `['sometimes', 'required', 'string', Rule::in(['monthly', 'quarterly', 'semi_annual', 'annual', 'custom_days'])]`
    - `custom_interval_days`: `['nullable', 'integer', 'min:1']`
    - `billing_timing`: `['sometimes', 'required', 'string', Rule::in(['in_advance', 'in_arrears'])]`
    - `next_billing_date`: `['nullable', 'date']`
    - `auto_renew`: `['nullable', 'boolean']`
    - `renewal_period_months`: `['nullable', 'integer', 'min:1']`
    - `notice_period_days`: `['nullable', 'integer', 'min:0']`
    - `currency`: `['sometimes', 'required', 'string', Rule::in(['CHF', 'EUR'])]`
    - `payment_term_id`: `['nullable', 'uuid', 'exists:payment_terms,id']`
    - `payment_method`: `['nullable', 'string', 'max:64']`
    - `invoice_auto_issue`: `['nullable', 'boolean']`
    - `notes`: `['nullable', 'string']`
    - `lines`: `['nullable', 'array']`
    - `lines.*.id`: `['nullable', 'uuid']`
    - `lines.*.product_id`: `['nullable', 'uuid', 'exists:products,id']`
    - `lines.*.description`: `['required_with:lines', 'string', 'max:255']`
    - `lines.*.quantity`: `['required_with:lines', 'numeric', 'gt:0']`
    - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'gte:0']`
    - `lines.*.discount_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.vat_rate_id`: `['nullable', 'uuid']`
    - `lines.*.tax_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `lines.*.proration_mode`: `['nullable', 'string', Rule::in(['none', 'daily_exact', 'thirty_day_month'])]`
    - `lines.*.sort_order`: `['nullable', 'integer', 'min:0']`
    - `indexation_clause`: `['nullable', 'array']`
    - `indexation_clause.index_type`: `['required_with:indexation_clause', 'string', Rule::in(['none', 'istat_foi', 'swiss_ipc'])]`
    - `indexation_clause.base_index_value`: `['required_with:indexation_clause', 'numeric', 'gt:0']`
    - `indexation_clause.base_index_period`: `['required_with:indexation_clause', 'string', 'regex:/^\d{4}-\d{2}$/']`
    - `indexation_clause.adjustment_frequency_months`: `['nullable', 'integer', 'min:1']`
    - `indexation_clause.pass_through_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `indexation_clause.floor_percent`: `['nullable', 'numeric']`
    - `indexation_clause.cap_percent`: `['nullable', 'numeric']`
    - `indexation_clause.next_adjustment_date`: `['required_with:indexation_clause', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'indexationClause', 'indexationLogs']`
- **Service / Action Calls**: `$this->writer->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/recurring-contracts/{id}`

- **Route Name**: `recurring-contracts.destroy`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Recurring contract deleted successfully.'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/activate`

- **Route Name**: `recurring-contracts.activate`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'indexationClause']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/apply-indexation`

- **Route Name**: `recurring-contracts.apply-indexation`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@applyIndexation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `price_index_rate_id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `price_index_rate_id`: `['required', 'uuid', 'exists:price_index_rates,id']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`
  - `id`: `$this->id`
  - `recurring_contract_id`: `$this->recurring_contract_id`
  - `clause_id`: `$this->clause_id`
  - `period_from`: `$this->period_from`
  - `period_to`: `$this->period_to`
  - `old_index_value`: `(string) $this->old_index_value`
  - `new_index_value`: `(string) $this->new_index_value`
  - `raw_delta_percent`: `(string) $this->raw_delta_percent`
  - `applied_delta_percent`: `(string) $this->applied_delta_percent`
  - `old_recurring_total`: `(string) $this->old_recurring_total`
  - `new_recurring_total`: `(string) $this->new_recurring_total`
  - `applied_at`: `$this->applied_at?->toIso8601String()`
  - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->indexationEngine->applyIndexation()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/bill-now`

- **Route Name**: `recurring-contracts.bill-now`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@billNow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['message' => 'Invoice generated successfully for recurring contract.', 'invoice_id' => $invoice->id, 'invoice_number' => $invoice->invoice_number, 'total_gross' => (string) $invoice->total_gross])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->batchProcessor->billContractNow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/cancel`

- **Route Name**: `recurring-contracts.cancel`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `cancellation_reason`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `cancellation_reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'indexationClause']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/renew`

- **Route Name**: `recurring-contracts.renew`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@renew`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `renewal_months`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `renewal_months`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'indexationClause']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/recurring-contracts/{id}/suspend`

- **Route Name**: `recurring-contracts.suspend`
- **Action**: `App\Http\Controllers\Api\V1\RecurringContracts\RecurringContractController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:invoicing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\RecurringContracts\RecurringContractResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `customer_id`: `$this->customer_id`
  - `customer`: `$this->whenLoaded('customer', fn() => ['id' => $this->customer?->id, 'company_name' => $this->customer?->company_name, 'email' => $this->customer?->email, 'vat_number' => $this->customer?->vat_number, 'country' => $this->customer?->country])`
  - `contract_number`: `$this->contract_number`
  - `title`: `$this->title`
  - `contract_type`: `$this->contract_type`
  - `status`: `$this->status`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `billing_frequency`: `$this->billing_frequency`
  - `custom_interval_days`: `$this->custom_interval_days`
  - `billing_timing`: `$this->billing_timing`
  - `next_billing_date`: `$this->next_billing_date?->toDateString()`
  - `last_billed_date`: `$this->last_billed_date?->toDateString()`
  - `auto_renew`: `(bool) $this->auto_renew`
  - `renewal_period_months`: `$this->renewal_period_months`
  - `notice_period_days`: `$this->notice_period_days`
  - `currency`: `$this->currency`
  - `payment_term_id`: `$this->payment_term_id`
  - `payment_method`: `$this->payment_method`
  - `invoice_auto_issue`: `(bool) $this->invoice_auto_issue`
  - `notes`: `$this->notes`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `subtotal`: `$this->calculateSubtotal()`
  - `total`: `$this->calculateTotal()`
  - `lines`: `RecurringContractLineResource::collection($this->whenLoaded('lines'))`
  - `indexation_clause`: `new ContractIndexationClauseResource($this->whenLoaded('indexationClause'))`
  - `indexation_logs`: `ContractIndexationLogResource::collection($this->whenLoaded('indexationLogs'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\RecurringContractLineResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `product_id`: `$this->product_id`
    - `sort_order`: `$this->sort_order`
    - `description`: `$this->description`
    - `quantity`: `(string) $this->quantity`
    - `unit_price`: `(string) $this->unit_price`
    - `discount_percent`: `(string) ($this->discount_percent ?? '0.00')`
    - `vat_rate_id`: `$this->vat_rate_id`
    - `tax_rate`: `(string) ($this->tax_rate ?? '0.00')`
    - `proration_mode`: `$this->proration_mode`
    - `line_subtotal`: `$this->calculateLineSubtotal()`
    - `line_tax`: `$this->calculateLineTax()`
    - `line_total`: `$this->calculateLineTotal()`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationClauseResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `index_type`: `$this->index_type`
    - `base_index_value`: `(string) $this->base_index_value`
    - `base_index_period`: `$this->base_index_period`
    - `adjustment_frequency_months`: `$this->adjustment_frequency_months`
    - `pass_through_percent`: `(string) ($this->pass_through_percent ?? '100.00')`
    - `floor_percent`: `$this->floor_percent !== null ? (string) $this->floor_percent : null`
    - `cap_percent`: `$this->cap_percent !== null ? (string) $this->cap_percent : null`
    - `next_adjustment_date`: `$this->next_adjustment_date?->toDateString()`
    - `last_adjusted_at`: `$this->last_adjusted_at?->toIso8601String()`
    - `is_active`: `(bool) $this->is_active`
  - **Nested Resource `App\Http\Resources\RecurringContracts\ContractIndexationLogResource`**:
    - `id`: `$this->id`
    - `recurring_contract_id`: `$this->recurring_contract_id`
    - `clause_id`: `$this->clause_id`
    - `period_from`: `$this->period_from`
    - `period_to`: `$this->period_to`
    - `old_index_value`: `(string) $this->old_index_value`
    - `new_index_value`: `(string) $this->new_index_value`
    - `raw_delta_percent`: `(string) $this->raw_delta_percent`
    - `applied_delta_percent`: `(string) $this->applied_delta_percent`
    - `old_recurring_total`: `(string) $this->old_recurring_total`
    - `new_recurring_total`: `(string) $this->new_recurring_total`
    - `applied_at`: `$this->applied_at?->toIso8601String()`
    - `applied_by_user_id`: `$this->applied_by_user_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['customer', 'lines', 'indexationClause']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

