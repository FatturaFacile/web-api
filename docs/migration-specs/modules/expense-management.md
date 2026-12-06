# Modulo: EXPENSE MANAGEMENT

Totale endpoint: **33**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/expense-management/aci-rates` | `expense-management.aci-rates` | `Modules\ExpenseManagement\Http\Controllers\ReferenceController@rates` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/balance` | `expense-management.balance` | `Modules\ExpenseManagement\Http\Controllers\ReferenceController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/card-accounts` | `expense-management.card-accounts` | `Modules\ExpenseManagement\Http\Controllers\CardController@accounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/card-transactions` | `expense-management.card-transactions.index` | `Modules\ExpenseManagement\Http\Controllers\CardController@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/card-transactions/import` | `expense-management.card-transactions.import` | `Modules\ExpenseManagement\Http\Controllers\CardController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/card-transactions/{id}/reconcile` | `expense-management.card-transactions.reconcile` | `Modules\ExpenseManagement\Http\Controllers\CardController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/lookups` | `expense-management.lookups` | `Modules\ExpenseManagement\Http\Controllers\ReferenceController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/mileage-claims/quote` | `expense-management.mileage.quote` | `Modules\ExpenseManagement\Http\Controllers\MileageController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/per-diems/preview` | `expense-management.per-diems.preview` | `Modules\ExpenseManagement\Http\Controllers\PerDiemController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/policies` | `expense-management.policies` | `Modules\ExpenseManagement\Http\Controllers\ReferenceController@policies` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/policy-violations` | `expense-management.policy-violations` | `Modules\ExpenseManagement\Http\Controllers\ReferenceController@violations` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/receipts/scan` | `expense-management.receipts.scan` | `Modules\ExpenseManagement\Http\Controllers\ReceiptController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/receipts/{id}/file` | `expense-management.receipts.file` | `Modules\ExpenseManagement\Http\Controllers\ReceiptController@file` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/reports` | `expense-management.reports.index` | `Modules\ExpenseManagement\Http\Controllers\ReportController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports` | `expense-management.reports.store` | `Modules\ExpenseManagement\Http\Controllers\ReportController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/reports/{id}` | `expense-management.reports.show` | `Modules\ExpenseManagement\Http\Controllers\ReportController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `PUT` | `/api/v1/expense-management/reports/{id}` | `expense-management.reports.update` | `Modules\ExpenseManagement\Http\Controllers\ReportController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `DELETE` | `/api/v1/expense-management/reports/{id}` | `expense-management.reports.destroy` | `Modules\ExpenseManagement\Http\Controllers\ReportController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/approve` | `expense-management.reports.approve` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/cancel` | `expense-management.reports.cancel` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/confirm-reimbursement` | `expense-management.reports.confirm-reimbursement` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@confirmReimbursement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/export-payout` | `expense-management.reports.export-payout` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@exportPayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/lines` | `expense-management.lines.store` | `Modules\ExpenseManagement\Http\Controllers\LineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `PUT` | `/api/v1/expense-management/reports/{id}/lines/{lineId}` | `expense-management.lines.update` | `Modules\ExpenseManagement\Http\Controllers\LineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `DELETE` | `/api/v1/expense-management/reports/{id}/lines/{lineId}` | `expense-management.lines.destroy` | `Modules\ExpenseManagement\Http\Controllers\LineController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/mileage-claims` | `expense-management.mileage.store` | `Modules\ExpenseManagement\Http\Controllers\MileageController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `DELETE` | `/api/v1/expense-management/reports/{id}/mileage-claims/{claimId}` | `expense-management.mileage.destroy` | `Modules\ExpenseManagement\Http\Controllers\MileageController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `GET|HEAD` | `/api/v1/expense-management/reports/{id}/payouts/{payoutId}/file` | `expense-management.payouts.file` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@downloadPayout` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/per-diems` | `expense-management.per-diems.store` | `Modules\ExpenseManagement\Http\Controllers\PerDiemController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `DELETE` | `/api/v1/expense-management/reports/{id}/per-diems/{perDiemId}` | `expense-management.per-diems.destroy` | `Modules\ExpenseManagement\Http\Controllers\PerDiemController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/reject` | `expense-management.reports.reject` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/start-review` | `expense-management.reports.start-review` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@startReview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |
| `POST` | `/api/v1/expense-management/reports/{id}/submit` | `expense-management.reports.submit` | `Modules\ExpenseManagement\Http\Controllers\WorkflowController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/expense-management/aci-rates`

- **Route Name**: `expense-management.aci-rates`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReferenceController@rates`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `source`
  - `vehicle_code`
  - `fuel`
  - `vehicle_class`
  - `q`
  - `on_date`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', Rule::in([...ReportStatus::values(), ...ReconciliationStatus::values()])]`
    - `employee_id`: `['nullable', 'uuid']`
    - `period_from`: `['nullable', 'date']`
    - `period_to`: `['nullable', 'date']`
    - `q`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `source`: `['nullable', 'string', 'max:20']`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `fuel`: `['nullable', 'string', 'max:20']`
    - `vehicle_class`: `['nullable', 'string', 'max:40']`
    - `on_date`: `['nullable', 'date']`
    - `severity`: `['nullable', Rule::in(['warning', 'blocking'])]`
    - `report_id`: `['nullable', 'uuid']`
    - `card_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\AciRateResource`
  - `id`: `$this->id`
  - `source`: `$this->source`
  - `vehicle_code`: `$this->vehicle_code`
  - `make_model`: `$this->make_model`
  - `fuel`: `$this->fuel`
  - `vehicle_class`: `$this->vehicle_class`
  - `annual_km_bracket`: `$this->annual_km_bracket`
  - `rate_per_km`: `$this->rate_per_km`
  - `currency`: `$this->currency`
  - `rate_period`: `$this->rate_period`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/balance`

- **Route Name**: `expense-management.balance`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReferenceController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `employee_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', Rule::in([...ReportStatus::values(), ...ReconciliationStatus::values()])]`
    - `employee_id`: `['nullable', 'uuid']`
    - `period_from`: `['nullable', 'date']`
    - `period_to`: `['nullable', 'date']`
    - `q`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `source`: `['nullable', 'string', 'max:20']`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `fuel`: `['nullable', 'string', 'max:20']`
    - `vehicle_class`: `['nullable', 'string', 'max:40']`
    - `on_date`: `['nullable', 'date']`
    - `severity`: `['nullable', Rule::in(['warning', 'blocking'])]`
    - `report_id`: `['nullable', 'uuid']`
    - `card_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetEmployeeExpenseBalanceQuery($userId, $currency)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/card-accounts`

- **Route Name**: `expense-management.card-accounts`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\CardController@accounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(CorporateCardAccount::query()->where('is_active', true)->orderBy('holder_name')->get(['id', 'holder_name', 'card_last4', 'currency', 'issuer']))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/card-transactions`

- **Route Name**: `expense-management.card-transactions.index`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\CardController@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status` (default: `'unmatched'`)
  - `card_account_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', Rule::in([...ReportStatus::values(), ...ReconciliationStatus::values()])]`
    - `employee_id`: `['nullable', 'uuid']`
    - `period_from`: `['nullable', 'date']`
    - `period_to`: `['nullable', 'date']`
    - `q`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `source`: `['nullable', 'string', 'max:20']`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `fuel`: `['nullable', 'string', 'max:20']`
    - `vehicle_class`: `['nullable', 'string', 'max:40']`
    - `on_date`: `['nullable', 'date']`
    - `severity`: `['nullable', Rule::in(['warning', 'blocking'])]`
    - `report_id`: `['nullable', 'uuid']`
    - `card_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\CardTransactionResource`
  - `id`: `$this->id`
  - `card_account_id`: `$this->card_account_id`
  - `merchant_name`: `$this->merchant_name`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `card_last4`: `$this->whenLoaded('account', fn(): string => $this->account->card_last4)`
  - `holder_name`: `$this->whenLoaded('account', fn(): string => $this->account->holder_name)`
  - `status`: `$this->status->value`
  - `matched_amount`: `$this->matched_amount`
  - `remaining_amount`: `Decimal::sub($this->amount, $this->matched_amount)`
  - `matched_lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => ['id' => $line->id, 'expense_report_id' => $line->expense_report_id, 'report_number' => $line->report?->report_number, 'amount' => $line->amount_in_base_currency])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/card-transactions/import`

- **Route Name**: `expense-management.card-transactions.import`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\CardController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `card_account_id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ImportCardTransactionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `card_account_id`: `['required', 'uuid']`
    - `transactions`: `['required', 'array', 'min:1', 'max:1000']`
    - `transactions.*.external_id`: `['nullable', 'string', 'max:80']`
    - `transactions.*.merchant_name`: `['required', 'string', 'max:200']`
    - `transactions.*.transaction_date`: `['required', 'date']`
    - `transactions.*.posting_date`: `['nullable', 'date']`
    - `transactions.*.amount`: `['required', 'numeric', 'gt:0']`
    - `transactions.*.currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\CardTransactionResource`
  - `id`: `$this->id`
  - `card_account_id`: `$this->card_account_id`
  - `merchant_name`: `$this->merchant_name`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `card_last4`: `$this->whenLoaded('account', fn(): string => $this->account->card_last4)`
  - `holder_name`: `$this->whenLoaded('account', fn(): string => $this->account->holder_name)`
  - `status`: `$this->status->value`
  - `matched_amount`: `$this->matched_amount`
  - `remaining_amount`: `Decimal::sub($this->amount, $this->matched_amount)`
  - `matched_lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => ['id' => $line->id, 'expense_report_id' => $line->expense_report_id, 'report_number' => $line->report?->report_number, 'amount' => $line->amount_in_base_currency])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/card-transactions/{id}/reconcile`

- **Route Name**: `expense-management.card-transactions.reconcile`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\CardController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `action`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ReconcileCardRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['required', Rule::in(['match', 'unmatch', 'ignore', 'dispute'])]`
    - `matches`: `['required_if:action,match', 'array', 'max:50']`
    - `matches.*.expense_line_id`: `['required', 'uuid']`
    - `matches.*.amount`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\CardTransactionResource`
  - `id`: `$this->id`
  - `card_account_id`: `$this->card_account_id`
  - `merchant_name`: `$this->merchant_name`
  - `transaction_date`: `$this->transaction_date->toDateString()`
  - `posting_date`: `$this->posting_date?->toDateString()`
  - `amount`: `$this->amount`
  - `currency`: `$this->currency`
  - `card_last4`: `$this->whenLoaded('account', fn(): string => $this->account->card_last4)`
  - `holder_name`: `$this->whenLoaded('account', fn(): string => $this->account->holder_name)`
  - `status`: `$this->status->value`
  - `matched_amount`: `$this->matched_amount`
  - `remaining_amount`: `Decimal::sub($this->amount, $this->matched_amount)`
  - `matched_lines`: `$this->whenLoaded('lines', fn(): array => $this->lines->map(fn($line): array => ['id' => $line->id, 'expense_report_id' => $line->expense_report_id, 'report_number' => $line->report?->report_number, 'amount' => $line->amount_in_base_currency])->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/lookups`

- **Route Name**: `expense-management.lookups`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReferenceController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->lookups($this->tenantId(), $this->userId(), $this->isManager()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/mileage-claims/quote`

- **Route Name**: `expense-management.mileage.quote`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\MileageController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\MileageClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_date`: `[$claim, 'date']`
    - `on_date`: `['nullable', 'date']`
    - `origin_address`: `[$claim, 'string', 'max:300']`
    - `destination_address`: `[$claim, 'string', 'max:300']`
    - `waypoint_addresses`: `['nullable', 'array', 'max:20']`
    - `waypoint_addresses.*`: `['string', 'max:300']`
    - `distance_km`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `is_round_trip`: `['nullable', 'boolean']`
    - `vehicle_id`: `['nullable', 'uuid']`
    - `vehicle_class_code`: `['required', 'string', 'max:40']`
    - `vehicle_make_model`: `['nullable', 'string', 'max:160']`
    - `calculation_source`: `['nullable', Rule::in(CalculationSource::values())]`
    - `annual_km_bracket`: `['nullable', 'integer', 'min:1000', 'max:100000']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `project_id`: `['nullable', 'uuid']`
    - `billable_to_customer`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($mileage->quote($jurisdiction, $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/per-diems/preview`

- **Route Name**: `expense-management.per-diems.preview`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\PerDiemController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\PerDiemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2']`
    - `destination_type`: `['required', Rule::in(DestinationType::values())]`
    - `allowance_method`: `['required', Rule::in(AllowanceMethod::values())]`
    - `trip_start_at`: `['required', 'date']`
    - `trip_end_at`: `['required', 'date', 'after:trip_start_at']`
    - `allowance_rate_per_day`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `lodging_reimbursed`: `['nullable', 'boolean']`
    - `meals_reimbursed`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($perDiems->calculate($jurisdiction, $request->validated()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/policies`

- **Route Name**: `expense-management.policies`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReferenceController@policies`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($lookups->policies())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/policy-violations`

- **Route Name**: `expense-management.policy-violations`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReferenceController@violations`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `report_id`
  - `severity`
  - `employee_id`
  - `page` (default: `1`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', Rule::in([...ReportStatus::values(), ...ReconciliationStatus::values()])]`
    - `employee_id`: `['nullable', 'uuid']`
    - `period_from`: `['nullable', 'date']`
    - `period_to`: `['nullable', 'date']`
    - `q`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `source`: `['nullable', 'string', 'max:20']`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `fuel`: `['nullable', 'string', 'max:20']`
    - `vehicle_class`: `['nullable', 'string', 'max:40']`
    - `on_date`: `['nullable', 'date']`
    - `severity`: `['nullable', Rule::in(['warning', 'blocking'])]`
    - `report_id`: `['nullable', 'uuid']`
    - `card_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($rows, $this->message('listed'), 200, ['current_page' => $page->currentPage(), 'per_page' => $page->perPage(), 'total' => $page->total(), 'last_page' => $page->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/receipts/scan`

- **Route Name**: `expense-management.receipts.scan`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReceiptController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `ocr_text`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ScanReceiptRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:jpg,jpeg,png,webp,heic,pdf,txt', 'max:' . (int) config('expense_management.receipts.max_kilobytes', 10240)]`
    - `ocr_text`: `['nullable', 'string', 'max:20000']`
    - `expense_report_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('scanned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/receipts/{id}/file`

- **Route Name**: `expense-management.receipts.file`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReceiptController@file`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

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

### `GET|HEAD /api/v1/expense-management/reports`

- **Route Name**: `expense-management.reports.index`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReportController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`
  - `employee_id`
  - `period_from`
  - `period_to`
  - `q`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ListFiltersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', Rule::in([...ReportStatus::values(), ...ReconciliationStatus::values()])]`
    - `employee_id`: `['nullable', 'uuid']`
    - `period_from`: `['nullable', 'date']`
    - `period_to`: `['nullable', 'date']`
    - `q`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`
    - `source`: `['nullable', 'string', 'max:20']`
    - `vehicle_code`: `['nullable', 'string', 'max:40']`
    - `fuel`: `['nullable', 'string', 'max:20']`
    - `vehicle_class`: `['nullable', 'string', 'max:40']`
    - `on_date`: `['nullable', 'date']`
    - `severity`: `['nullable', Rule::in(['warning', 'blocking'])]`
    - `report_id`: `['nullable', 'uuid']`
    - `card_account_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\ReportResource`
  - `id`: `$this->id`
  - `report_number`: `$this->report_number`
  - `title`: `$this->title`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('claimant', fn(): ?array => $this->claimant === null ? null : ['id' => $this->claimant->id, 'name' => $this->claimant->name])`
  - `user_id`: `$this->user_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `company_id`: `$this->company_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `total_amount`: `$this->total_amount`
  - `approved_amount`: `$this->approved_amount`
  - `reimbursable_amount`: `$this->reimbursable_amount`
  - `non_reimbursable_amount`: `$this->non_reimbursable_amount`
  - `taxable_amount`: `$this->taxable_amount`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reimbursed_at`: `$this->reimbursed_at?->toIso8601String()`
  - `violations_count`: `$lines !== null ? $lines->filter(static fn($line): bool => ($line->policy_violations ?? []) !== [])->count() : (int) ($this->violations_count ?? 0)`
  - `blocking_violations_count`: `$lines?->filter(static fn($line): bool => $line->hasBlockingViolation())->count() ?? 0`
  - `abilities`: `$user === null ? null : ['update' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'submit' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'approve' => in_array($this->status->value, ['submitted', 'under_review'], true) && Gate::forUser($user)->allows('approve', $this->resource), 'settle' => in_array($this->status->value, ['approved', 'posted'], true) && Gate::forUser($user)->allows('settle', $this->resource)]`
  - `lines`: `LineResource::collection($this->whenLoaded('lines'))`
  - `per_diems`: `PerDiemResource::collection($this->whenLoaded('perDiems'))`
  - `audit`: `AuditLogResource::collection($this->whenLoaded('auditLogs'))`
  - `payouts`: `PayoutResource::collection($this->whenLoaded('payouts'))`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\LineResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `expense_date`: `$this->expense_date->toDateString()`
    - `category_id`: `$this->category_id`
    - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
    - `merchant_name`: `$this->merchant_name`
    - `merchant_tax_id`: `$this->merchant_tax_id`
    - `description`: `$this->description`
    - `original_amount`: `$this->original_amount`
    - `original_currency`: `$this->original_currency`
    - `exchange_rate`: `$this->exchange_rate`
    - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
    - `amount_in_base_currency`: `$this->amount_in_base_currency`
    - `vat_rate`: `$this->vat_rate`
    - `vat_amount`: `$this->vat_amount`
    - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
    - `payment_method`: `$this->payment_method->value`
    - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
    - `is_traceable_payment`: `$this->is_traceable_payment`
    - `is_taxable_benefit`: `$this->is_taxable_benefit`
    - `is_reimbursable`: `$this->is_reimbursable`
    - `policy_violations`: `$this->policy_violations ?? []`
    - `project_id`: `$this->project_id`
    - `billable_to_customer`: `$this->billable_to_customer`
    - `receipt_id`: `$this->receipt_id`
    - `receipt_document_id`: `$this->receipt_document_id`
    - `receipt_sha256`: `$this->receipt_sha256`
    - `has_receipt`: `$this->receipt_id !== null`
    - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PerDiemResource`**:
    - `id`: `$this->id`
    - `country_code`: `$this->country_code`
    - `destination_type`: `$this->destination_type->value`
    - `allowance_method`: `$this->allowance_method->value`
    - `trip_start_at`: `$this->trip_start_at->toIso8601String()`
    - `trip_end_at`: `$this->trip_end_at->toIso8601String()`
    - `duration_hours`: `$this->duration_hours`
    - `days_count`: `$this->days_count`
    - `allowance_rate_per_day`: `$this->allowance_rate_per_day`
    - `gross_allowance_amount`: `$this->gross_allowance_amount`
    - `daily_tax_free_limit`: `$this->daily_tax_free_limit`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_excess_amount`: `$this->taxable_excess_amount`
    - `meals_lodging_reductions`: `$this->meals_lodging_reductions`
    - `lodging_reimbursed`: `$this->lodging_reimbursed`
    - `meals_reimbursed`: `$this->meals_reimbursed`
    - `warnings`: `$this->warnings ?? []`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\AuditLogResource`**:
    - `id`: `$this->id`
    - `action`: `$this->action`
    - `expense_line_id`: `$this->expense_line_id`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload ?? []`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PayoutResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `message_id`: `$this->message_id`
    - `total_amount`: `$this->total_amount`
    - `taxable_amount`: `$this->taxable_amount`
    - `exempt_amount`: `$this->exempt_amount`
    - `currency`: `$this->currency`
    - `execution_date`: `$this->execution_date?->toDateString()`
    - `file_name`: `$this->file_name`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports`

- **Route Name**: `expense-management.reports.store`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReportController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\SaveReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['nullable', 'string', 'max:200']`
    - `employee_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `period_start`: `[$required, 'date']`
    - `period_end`: `[$required, 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\ReportResource`
  - `id`: `$this->id`
  - `report_number`: `$this->report_number`
  - `title`: `$this->title`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('claimant', fn(): ?array => $this->claimant === null ? null : ['id' => $this->claimant->id, 'name' => $this->claimant->name])`
  - `user_id`: `$this->user_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `company_id`: `$this->company_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `total_amount`: `$this->total_amount`
  - `approved_amount`: `$this->approved_amount`
  - `reimbursable_amount`: `$this->reimbursable_amount`
  - `non_reimbursable_amount`: `$this->non_reimbursable_amount`
  - `taxable_amount`: `$this->taxable_amount`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reimbursed_at`: `$this->reimbursed_at?->toIso8601String()`
  - `violations_count`: `$lines !== null ? $lines->filter(static fn($line): bool => ($line->policy_violations ?? []) !== [])->count() : (int) ($this->violations_count ?? 0)`
  - `blocking_violations_count`: `$lines?->filter(static fn($line): bool => $line->hasBlockingViolation())->count() ?? 0`
  - `abilities`: `$user === null ? null : ['update' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'submit' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'approve' => in_array($this->status->value, ['submitted', 'under_review'], true) && Gate::forUser($user)->allows('approve', $this->resource), 'settle' => in_array($this->status->value, ['approved', 'posted'], true) && Gate::forUser($user)->allows('settle', $this->resource)]`
  - `lines`: `LineResource::collection($this->whenLoaded('lines'))`
  - `per_diems`: `PerDiemResource::collection($this->whenLoaded('perDiems'))`
  - `audit`: `AuditLogResource::collection($this->whenLoaded('auditLogs'))`
  - `payouts`: `PayoutResource::collection($this->whenLoaded('payouts'))`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\LineResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `expense_date`: `$this->expense_date->toDateString()`
    - `category_id`: `$this->category_id`
    - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
    - `merchant_name`: `$this->merchant_name`
    - `merchant_tax_id`: `$this->merchant_tax_id`
    - `description`: `$this->description`
    - `original_amount`: `$this->original_amount`
    - `original_currency`: `$this->original_currency`
    - `exchange_rate`: `$this->exchange_rate`
    - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
    - `amount_in_base_currency`: `$this->amount_in_base_currency`
    - `vat_rate`: `$this->vat_rate`
    - `vat_amount`: `$this->vat_amount`
    - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
    - `payment_method`: `$this->payment_method->value`
    - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
    - `is_traceable_payment`: `$this->is_traceable_payment`
    - `is_taxable_benefit`: `$this->is_taxable_benefit`
    - `is_reimbursable`: `$this->is_reimbursable`
    - `policy_violations`: `$this->policy_violations ?? []`
    - `project_id`: `$this->project_id`
    - `billable_to_customer`: `$this->billable_to_customer`
    - `receipt_id`: `$this->receipt_id`
    - `receipt_document_id`: `$this->receipt_document_id`
    - `receipt_sha256`: `$this->receipt_sha256`
    - `has_receipt`: `$this->receipt_id !== null`
    - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PerDiemResource`**:
    - `id`: `$this->id`
    - `country_code`: `$this->country_code`
    - `destination_type`: `$this->destination_type->value`
    - `allowance_method`: `$this->allowance_method->value`
    - `trip_start_at`: `$this->trip_start_at->toIso8601String()`
    - `trip_end_at`: `$this->trip_end_at->toIso8601String()`
    - `duration_hours`: `$this->duration_hours`
    - `days_count`: `$this->days_count`
    - `allowance_rate_per_day`: `$this->allowance_rate_per_day`
    - `gross_allowance_amount`: `$this->gross_allowance_amount`
    - `daily_tax_free_limit`: `$this->daily_tax_free_limit`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_excess_amount`: `$this->taxable_excess_amount`
    - `meals_lodging_reductions`: `$this->meals_lodging_reductions`
    - `lodging_reimbursed`: `$this->lodging_reimbursed`
    - `meals_reimbursed`: `$this->meals_reimbursed`
    - `warnings`: `$this->warnings ?? []`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\AuditLogResource`**:
    - `id`: `$this->id`
    - `action`: `$this->action`
    - `expense_line_id`: `$this->expense_line_id`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload ?? []`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PayoutResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `message_id`: `$this->message_id`
    - `total_amount`: `$this->total_amount`
    - `taxable_amount`: `$this->taxable_amount`
    - `exempt_amount`: `$this->exempt_amount`
    - `currency`: `$this->currency`
    - `execution_date`: `$this->execution_date?->toDateString()`
    - `file_name`: `$this->file_name`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'claimant:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->isManager())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/reports/{id}`

- **Route Name**: `expense-management.reports.show`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReportController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\ReportResource`
  - `id`: `$this->id`
  - `report_number`: `$this->report_number`
  - `title`: `$this->title`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('claimant', fn(): ?array => $this->claimant === null ? null : ['id' => $this->claimant->id, 'name' => $this->claimant->name])`
  - `user_id`: `$this->user_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `company_id`: `$this->company_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `total_amount`: `$this->total_amount`
  - `approved_amount`: `$this->approved_amount`
  - `reimbursable_amount`: `$this->reimbursable_amount`
  - `non_reimbursable_amount`: `$this->non_reimbursable_amount`
  - `taxable_amount`: `$this->taxable_amount`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reimbursed_at`: `$this->reimbursed_at?->toIso8601String()`
  - `violations_count`: `$lines !== null ? $lines->filter(static fn($line): bool => ($line->policy_violations ?? []) !== [])->count() : (int) ($this->violations_count ?? 0)`
  - `blocking_violations_count`: `$lines?->filter(static fn($line): bool => $line->hasBlockingViolation())->count() ?? 0`
  - `abilities`: `$user === null ? null : ['update' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'submit' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'approve' => in_array($this->status->value, ['submitted', 'under_review'], true) && Gate::forUser($user)->allows('approve', $this->resource), 'settle' => in_array($this->status->value, ['approved', 'posted'], true) && Gate::forUser($user)->allows('settle', $this->resource)]`
  - `lines`: `LineResource::collection($this->whenLoaded('lines'))`
  - `per_diems`: `PerDiemResource::collection($this->whenLoaded('perDiems'))`
  - `audit`: `AuditLogResource::collection($this->whenLoaded('auditLogs'))`
  - `payouts`: `PayoutResource::collection($this->whenLoaded('payouts'))`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\LineResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `expense_date`: `$this->expense_date->toDateString()`
    - `category_id`: `$this->category_id`
    - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
    - `merchant_name`: `$this->merchant_name`
    - `merchant_tax_id`: `$this->merchant_tax_id`
    - `description`: `$this->description`
    - `original_amount`: `$this->original_amount`
    - `original_currency`: `$this->original_currency`
    - `exchange_rate`: `$this->exchange_rate`
    - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
    - `amount_in_base_currency`: `$this->amount_in_base_currency`
    - `vat_rate`: `$this->vat_rate`
    - `vat_amount`: `$this->vat_amount`
    - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
    - `payment_method`: `$this->payment_method->value`
    - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
    - `is_traceable_payment`: `$this->is_traceable_payment`
    - `is_taxable_benefit`: `$this->is_taxable_benefit`
    - `is_reimbursable`: `$this->is_reimbursable`
    - `policy_violations`: `$this->policy_violations ?? []`
    - `project_id`: `$this->project_id`
    - `billable_to_customer`: `$this->billable_to_customer`
    - `receipt_id`: `$this->receipt_id`
    - `receipt_document_id`: `$this->receipt_document_id`
    - `receipt_sha256`: `$this->receipt_sha256`
    - `has_receipt`: `$this->receipt_id !== null`
    - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PerDiemResource`**:
    - `id`: `$this->id`
    - `country_code`: `$this->country_code`
    - `destination_type`: `$this->destination_type->value`
    - `allowance_method`: `$this->allowance_method->value`
    - `trip_start_at`: `$this->trip_start_at->toIso8601String()`
    - `trip_end_at`: `$this->trip_end_at->toIso8601String()`
    - `duration_hours`: `$this->duration_hours`
    - `days_count`: `$this->days_count`
    - `allowance_rate_per_day`: `$this->allowance_rate_per_day`
    - `gross_allowance_amount`: `$this->gross_allowance_amount`
    - `daily_tax_free_limit`: `$this->daily_tax_free_limit`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_excess_amount`: `$this->taxable_excess_amount`
    - `meals_lodging_reductions`: `$this->meals_lodging_reductions`
    - `lodging_reimbursed`: `$this->lodging_reimbursed`
    - `meals_reimbursed`: `$this->meals_reimbursed`
    - `warnings`: `$this->warnings ?? []`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\AuditLogResource`**:
    - `id`: `$this->id`
    - `action`: `$this->action`
    - `expense_line_id`: `$this->expense_line_id`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload ?? []`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PayoutResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `message_id`: `$this->message_id`
    - `total_amount`: `$this->total_amount`
    - `taxable_amount`: `$this->taxable_amount`
    - `exempt_amount`: `$this->exempt_amount`
    - `currency`: `$this->currency`
    - `execution_date`: `$this->execution_date?->toDateString()`
    - `file_name`: `$this->file_name`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/expense-management/reports/{id}`

- **Route Name**: `expense-management.reports.update`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReportController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\SaveReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['nullable', 'string', 'max:200']`
    - `employee_id`: `['nullable', 'uuid']`
    - `cost_center_id`: `['nullable', 'uuid']`
    - `period_start`: `[$required, 'date']`
    - `period_end`: `[$required, 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\ReportResource`
  - `id`: `$this->id`
  - `report_number`: `$this->report_number`
  - `title`: `$this->title`
  - `employee_id`: `$this->employee_id`
  - `employee`: `$this->whenLoaded('claimant', fn(): ?array => $this->claimant === null ? null : ['id' => $this->claimant->id, 'name' => $this->claimant->name])`
  - `user_id`: `$this->user_id`
  - `cost_center_id`: `$this->cost_center_id`
  - `company_id`: `$this->company_id`
  - `jurisdiction`: `$this->jurisdiction`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `currency`: `$this->currency`
  - `status`: `$this->status->value`
  - `total_amount`: `$this->total_amount`
  - `approved_amount`: `$this->approved_amount`
  - `reimbursable_amount`: `$this->reimbursable_amount`
  - `non_reimbursable_amount`: `$this->non_reimbursable_amount`
  - `taxable_amount`: `$this->taxable_amount`
  - `submitted_at`: `$this->submitted_at?->toIso8601String()`
  - `approved_by`: `$this->approved_by`
  - `approved_at`: `$this->approved_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `reimbursed_at`: `$this->reimbursed_at?->toIso8601String()`
  - `violations_count`: `$lines !== null ? $lines->filter(static fn($line): bool => ($line->policy_violations ?? []) !== [])->count() : (int) ($this->violations_count ?? 0)`
  - `blocking_violations_count`: `$lines?->filter(static fn($line): bool => $line->hasBlockingViolation())->count() ?? 0`
  - `abilities`: `$user === null ? null : ['update' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'submit' => $this->status->isEditable() && Gate::forUser($user)->allows('update', $this->resource), 'approve' => in_array($this->status->value, ['submitted', 'under_review'], true) && Gate::forUser($user)->allows('approve', $this->resource), 'settle' => in_array($this->status->value, ['approved', 'posted'], true) && Gate::forUser($user)->allows('settle', $this->resource)]`
  - `lines`: `LineResource::collection($this->whenLoaded('lines'))`
  - `per_diems`: `PerDiemResource::collection($this->whenLoaded('perDiems'))`
  - `audit`: `AuditLogResource::collection($this->whenLoaded('auditLogs'))`
  - `payouts`: `PayoutResource::collection($this->whenLoaded('payouts'))`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\LineResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `expense_date`: `$this->expense_date->toDateString()`
    - `category_id`: `$this->category_id`
    - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
    - `merchant_name`: `$this->merchant_name`
    - `merchant_tax_id`: `$this->merchant_tax_id`
    - `description`: `$this->description`
    - `original_amount`: `$this->original_amount`
    - `original_currency`: `$this->original_currency`
    - `exchange_rate`: `$this->exchange_rate`
    - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
    - `amount_in_base_currency`: `$this->amount_in_base_currency`
    - `vat_rate`: `$this->vat_rate`
    - `vat_amount`: `$this->vat_amount`
    - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
    - `payment_method`: `$this->payment_method->value`
    - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
    - `is_traceable_payment`: `$this->is_traceable_payment`
    - `is_taxable_benefit`: `$this->is_taxable_benefit`
    - `is_reimbursable`: `$this->is_reimbursable`
    - `policy_violations`: `$this->policy_violations ?? []`
    - `project_id`: `$this->project_id`
    - `billable_to_customer`: `$this->billable_to_customer`
    - `receipt_id`: `$this->receipt_id`
    - `receipt_document_id`: `$this->receipt_document_id`
    - `receipt_sha256`: `$this->receipt_sha256`
    - `has_receipt`: `$this->receipt_id !== null`
    - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PerDiemResource`**:
    - `id`: `$this->id`
    - `country_code`: `$this->country_code`
    - `destination_type`: `$this->destination_type->value`
    - `allowance_method`: `$this->allowance_method->value`
    - `trip_start_at`: `$this->trip_start_at->toIso8601String()`
    - `trip_end_at`: `$this->trip_end_at->toIso8601String()`
    - `duration_hours`: `$this->duration_hours`
    - `days_count`: `$this->days_count`
    - `allowance_rate_per_day`: `$this->allowance_rate_per_day`
    - `gross_allowance_amount`: `$this->gross_allowance_amount`
    - `daily_tax_free_limit`: `$this->daily_tax_free_limit`
    - `tax_free_amount`: `$this->tax_free_amount`
    - `taxable_excess_amount`: `$this->taxable_excess_amount`
    - `meals_lodging_reductions`: `$this->meals_lodging_reductions`
    - `lodging_reimbursed`: `$this->lodging_reimbursed`
    - `meals_reimbursed`: `$this->meals_reimbursed`
    - `warnings`: `$this->warnings ?? []`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\AuditLogResource`**:
    - `id`: `$this->id`
    - `action`: `$this->action`
    - `expense_line_id`: `$this->expense_line_id`
    - `from_status`: `$this->from_status`
    - `to_status`: `$this->to_status`
    - `actor_id`: `$this->actor_id`
    - `payload`: `$this->payload ?? []`
    - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\ExpenseManagement\Http\Resources\PayoutResource`**:
    - `id`: `$this->id`
    - `expense_report_id`: `$this->expense_report_id`
    - `channel`: `$this->channel`
    - `status`: `$this->status`
    - `message_id`: `$this->message_id`
    - `total_amount`: `$this->total_amount`
    - `taxable_amount`: `$this->taxable_amount`
    - `exempt_amount`: `$this->exempt_amount`
    - `currency`: `$this->currency`
    - `execution_date`: `$this->execution_date?->toDateString()`
    - `file_name`: `$this->file_name`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'claimant:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/expense-management/reports/{id}`

- **Route Name**: `expense-management.reports.destroy`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\ReportController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports/{id}/approve`

- **Route Name**: `expense-management.reports.approve`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `approved_amount`
  - `comment`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ReportDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved_amount`: `['nullable', 'numeric', 'min:0']`
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `reason`: `[$this->routeIs('*reject') ? 'required' : 'nullable', 'string', 'max:1000']`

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

### `POST /api/v1/expense-management/reports/{id}/cancel`

- **Route Name**: `expense-management.reports.cancel`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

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

### `POST /api/v1/expense-management/reports/{id}/confirm-reimbursement`

- **Route Name**: `expense-management.reports.confirm-reimbursement`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@confirmReimbursement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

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

### `POST /api/v1/expense-management/reports/{id}/export-payout`

- **Route Name**: `expense-management.reports.export-payout`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@exportPayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `channel`
  - `execution_date`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ExportPayoutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::enum(PayoutChannel::class)]`
    - `execution_date`: `['nullable', 'date', 'after_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\PayoutResource`
  - `id`: `$this->id`
  - `expense_report_id`: `$this->expense_report_id`
  - `channel`: `$this->channel`
  - `status`: `$this->status`
  - `message_id`: `$this->message_id`
  - `total_amount`: `$this->total_amount`
  - `taxable_amount`: `$this->taxable_amount`
  - `exempt_amount`: `$this->exempt_amount`
  - `currency`: `$this->currency`
  - `execution_date`: `$this->execution_date?->toDateString()`
  - `file_name`: `$this->file_name`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports/{id}/lines`

- **Route Name**: `expense-management.lines.store`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\LineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\SaveLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_date`: `['required', 'date']`
    - `category_id`: `['required', 'uuid']`
    - `merchant_name`: `['required', 'string', 'max:200']`
    - `merchant_tax_id`: `['nullable', 'string', 'max:40']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `original_amount`: `['required', 'numeric', 'gt:0', 'max:9999999999']`
    - `original_currency`: `['required', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `exchange_rate_date`: `['nullable', 'date']`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `vat_amount`: `['nullable', 'numeric', 'min:0']`
    - `payment_method`: `['required', Rule::in(PaymentMethod::values())]`
    - `corporate_card_transaction_id`: `['nullable', 'uuid']`
    - `is_traceable_payment`: `['nullable', 'boolean']`
    - `project_id`: `['nullable', 'uuid']`
    - `billable_to_customer`: `['nullable', 'boolean']`
    - `receipt_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `expense_report_id`: `$this->expense_report_id`
  - `expense_date`: `$this->expense_date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
  - `merchant_name`: `$this->merchant_name`
  - `merchant_tax_id`: `$this->merchant_tax_id`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `original_currency`: `$this->original_currency`
  - `exchange_rate`: `$this->exchange_rate`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `amount_in_base_currency`: `$this->amount_in_base_currency`
  - `vat_rate`: `$this->vat_rate`
  - `vat_amount`: `$this->vat_amount`
  - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
  - `payment_method`: `$this->payment_method->value`
  - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
  - `is_traceable_payment`: `$this->is_traceable_payment`
  - `is_taxable_benefit`: `$this->is_taxable_benefit`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `policy_violations`: `$this->policy_violations ?? []`
  - `project_id`: `$this->project_id`
  - `billable_to_customer`: `$this->billable_to_customer`
  - `receipt_id`: `$this->receipt_id`
  - `receipt_document_id`: `$this->receipt_document_id`
  - `receipt_sha256`: `$this->receipt_sha256`
  - `has_receipt`: `$this->receipt_id !== null`
  - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/expense-management/reports/{id}/lines/{lineId}`

- **Route Name**: `expense-management.lines.update`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\LineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\SaveLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_date`: `['required', 'date']`
    - `category_id`: `['required', 'uuid']`
    - `merchant_name`: `['required', 'string', 'max:200']`
    - `merchant_tax_id`: `['nullable', 'string', 'max:40']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `original_amount`: `['required', 'numeric', 'gt:0', 'max:9999999999']`
    - `original_currency`: `['required', 'string', 'size:3']`
    - `exchange_rate`: `['nullable', 'numeric', 'gt:0']`
    - `exchange_rate_date`: `['nullable', 'date']`
    - `vat_rate`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `vat_amount`: `['nullable', 'numeric', 'min:0']`
    - `payment_method`: `['required', Rule::in(PaymentMethod::values())]`
    - `corporate_card_transaction_id`: `['nullable', 'uuid']`
    - `is_traceable_payment`: `['nullable', 'boolean']`
    - `project_id`: `['nullable', 'uuid']`
    - `billable_to_customer`: `['nullable', 'boolean']`
    - `receipt_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `expense_report_id`: `$this->expense_report_id`
  - `expense_date`: `$this->expense_date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
  - `merchant_name`: `$this->merchant_name`
  - `merchant_tax_id`: `$this->merchant_tax_id`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `original_currency`: `$this->original_currency`
  - `exchange_rate`: `$this->exchange_rate`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `amount_in_base_currency`: `$this->amount_in_base_currency`
  - `vat_rate`: `$this->vat_rate`
  - `vat_amount`: `$this->vat_amount`
  - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
  - `payment_method`: `$this->payment_method->value`
  - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
  - `is_traceable_payment`: `$this->is_traceable_payment`
  - `is_taxable_benefit`: `$this->is_taxable_benefit`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `policy_violations`: `$this->policy_violations ?? []`
  - `project_id`: `$this->project_id`
  - `billable_to_customer`: `$this->billable_to_customer`
  - `receipt_id`: `$this->receipt_id`
  - `receipt_document_id`: `$this->receipt_document_id`
  - `receipt_sha256`: `$this->receipt_sha256`
  - `has_receipt`: `$this->receipt_id !== null`
  - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/expense-management/reports/{id}/lines/{lineId}`

- **Route Name**: `expense-management.lines.destroy`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\LineController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `lineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'), 200, ['report_totals' => $this->totals($id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports/{id}/mileage-claims`

- **Route Name**: `expense-management.mileage.store`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\MileageController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\MileageClaimRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `expense_date`: `[$claim, 'date']`
    - `on_date`: `['nullable', 'date']`
    - `origin_address`: `[$claim, 'string', 'max:300']`
    - `destination_address`: `[$claim, 'string', 'max:300']`
    - `waypoint_addresses`: `['nullable', 'array', 'max:20']`
    - `waypoint_addresses.*`: `['string', 'max:300']`
    - `distance_km`: `['required', 'numeric', 'gt:0', 'max:100000']`
    - `is_round_trip`: `['nullable', 'boolean']`
    - `vehicle_id`: `['nullable', 'uuid']`
    - `vehicle_class_code`: `['required', 'string', 'max:40']`
    - `vehicle_make_model`: `['nullable', 'string', 'max:160']`
    - `calculation_source`: `['nullable', Rule::in(CalculationSource::values())]`
    - `annual_km_bracket`: `['nullable', 'integer', 'min:1000', 'max:100000']`
    - `description`: `['nullable', 'string', 'max:500']`
    - `project_id`: `['nullable', 'uuid']`
    - `billable_to_customer`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\LineResource`
  - `id`: `$this->id`
  - `expense_report_id`: `$this->expense_report_id`
  - `expense_date`: `$this->expense_date->toDateString()`
  - `category_id`: `$this->category_id`
  - `category`: `$this->whenLoaded('category', fn(): array => ['id' => $this->category->id, 'code' => $this->category->code, 'name_key' => $this->category->nameKey()])`
  - `merchant_name`: `$this->merchant_name`
  - `merchant_tax_id`: `$this->merchant_tax_id`
  - `description`: `$this->description`
  - `original_amount`: `$this->original_amount`
  - `original_currency`: `$this->original_currency`
  - `exchange_rate`: `$this->exchange_rate`
  - `exchange_rate_date`: `$this->exchange_rate_date?->toDateString()`
  - `amount_in_base_currency`: `$this->amount_in_base_currency`
  - `vat_rate`: `$this->vat_rate`
  - `vat_amount`: `$this->vat_amount`
  - `vat_recoverable_amount`: `$this->vat_recoverable_amount`
  - `payment_method`: `$this->payment_method->value`
  - `corporate_card_transaction_id`: `$this->corporate_card_transaction_id`
  - `is_traceable_payment`: `$this->is_traceable_payment`
  - `is_taxable_benefit`: `$this->is_taxable_benefit`
  - `is_reimbursable`: `$this->is_reimbursable`
  - `policy_violations`: `$this->policy_violations ?? []`
  - `project_id`: `$this->project_id`
  - `billable_to_customer`: `$this->billable_to_customer`
  - `receipt_id`: `$this->receipt_id`
  - `receipt_document_id`: `$this->receipt_document_id`
  - `receipt_sha256`: `$this->receipt_sha256`
  - `has_receipt`: `$this->receipt_id !== null`
  - `mileage`: `$mileage === null ? null : ['id' => $mileage->id, 'origin_address' => $mileage->origin_address, 'destination_address' => $mileage->destination_address, 'waypoint_addresses' => $mileage->waypoint_addresses ?? [], 'distance_km' => $mileage->distance_km, 'is_round_trip' => $mileage->is_round_trip, 'vehicle_class_code' => $mileage->vehicle_class_code, 'vehicle_make_model' => $mileage->vehicle_make_model, 'rate_per_km' => $mileage->rate_per_km, 'calculated_amount' => $mileage->calculated_amount, 'calculation_source' => $mileage->calculation_source->value, 'rate_effective_date' => $mileage->rate_effective_date?->toDateString(), 'rate_period' => $mileage->rate_period]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/expense-management/reports/{id}/mileage-claims/{claimId}`

- **Route Name**: `expense-management.mileage.destroy`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\MileageController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `claimId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/expense-management/reports/{id}/payouts/{payoutId}/file`

- **Route Name**: `expense-management.payouts.file`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@downloadPayout`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `payoutId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($payout->path === null || !Storage::disk((string) $payout->disk)->exists($payout->path))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports/{id}/per-diems`

- **Route Name**: `expense-management.per-diems.store`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\PerDiemController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\PerDiemRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `country_code`: `['required', 'string', 'size:2']`
    - `destination_type`: `['required', Rule::in(DestinationType::values())]`
    - `allowance_method`: `['required', Rule::in(AllowanceMethod::values())]`
    - `trip_start_at`: `['required', 'date']`
    - `trip_end_at`: `['required', 'date', 'after:trip_start_at']`
    - `allowance_rate_per_day`: `['nullable', 'numeric', 'min:0', 'max:100000']`
    - `lodging_reimbursed`: `['nullable', 'boolean']`
    - `meals_reimbursed`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\ExpenseManagement\Http\Resources\PerDiemResource`
  - `id`: `$this->id`
  - `country_code`: `$this->country_code`
  - `destination_type`: `$this->destination_type->value`
  - `allowance_method`: `$this->allowance_method->value`
  - `trip_start_at`: `$this->trip_start_at->toIso8601String()`
  - `trip_end_at`: `$this->trip_end_at->toIso8601String()`
  - `duration_hours`: `$this->duration_hours`
  - `days_count`: `$this->days_count`
  - `allowance_rate_per_day`: `$this->allowance_rate_per_day`
  - `gross_allowance_amount`: `$this->gross_allowance_amount`
  - `daily_tax_free_limit`: `$this->daily_tax_free_limit`
  - `tax_free_amount`: `$this->tax_free_amount`
  - `taxable_excess_amount`: `$this->taxable_excess_amount`
  - `meals_lodging_reductions`: `$this->meals_lodging_reductions`
  - `lodging_reimbursed`: `$this->lodging_reimbursed`
  - `meals_reimbursed`: `$this->meals_reimbursed`
  - `warnings`: `$this->warnings ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/expense-management/reports/{id}/per-diems/{perDiemId}`

- **Route Name**: `expense-management.per-diems.destroy`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\PerDiemController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`, `perDiemId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/expense-management/reports/{id}/reject`

- **Route Name**: `expense-management.reports.reject`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `reason`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ExpenseManagement\Http\Requests\ReportDecisionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `approved_amount`: `['nullable', 'numeric', 'min:0']`
    - `comment`: `['nullable', 'string', 'max:1000']`
    - `reason`: `[$this->routeIs('*reject') ? 'required' : 'nullable', 'string', 'max:1000']`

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

### `POST /api/v1/expense-management/reports/{id}/start-review`

- **Route Name**: `expense-management.reports.start-review`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@startReview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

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

### `POST /api/v1/expense-management/reports/{id}/submit`

- **Route Name**: `expense-management.reports.submit`
- **Action**: `Modules\ExpenseManagement\Http\Controllers\WorkflowController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:expense_management`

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

