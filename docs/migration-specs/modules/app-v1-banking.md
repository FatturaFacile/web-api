# Modulo: APP V1 BANKING

Totale endpoint: **17**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/banking/iso20022/import` | `banking.iso20022.import` | `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/iso20022/pain001/export` | `banking.iso20022.pain001.export` | `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@pain001Export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/iso20022/upload` | `banking.iso20022.upload` | `App\Http\Controllers\Api\V1\Banking\Iso20022HubController@upload` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/banking/reconciliation-rules` | `banking.reconciliation-rules.index` | `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/reconciliation-rules` | `banking.reconciliation-rules.store` | `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `PUT` | `/api/v1/banking/reconciliation-rules/{ruleId}` | `banking.reconciliation-rules.update` | `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `DELETE` | `/api/v1/banking/reconciliation-rules/{ruleId}` | `banking.reconciliation-rules.destroy` | `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/banking/reconciliation/exceptions` | `banking.reconciliation.exceptions` | `App\Http\Controllers\Api\V1\Banking\Iso20022HubController@exceptions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/banking/reconciliation/transactions` | `banking.reconciliation.transactions` | `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@transactions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/reconciliation/transactions/{lineId}/match` | `banking.reconciliation.transactions.match` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@manualMatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/banking/statements` | `banking.statements.index` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/statements/import` | `banking.statements.import` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@import` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/statements/lines/{lineId}/categorize` | `banking.statements.lines.categorize` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@categorize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/statements/lines/{lineId}/manual-match` | `banking.statements.lines.manual-match` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@manualMatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/statements/lines/{lineId}/unmatch` | `banking.statements.lines.unmatch` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@unmatch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `GET|HEAD` | `/api/v1/banking/statements/{id}` | `banking.statements.show` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |
| `POST` | `/api/v1/banking/statements/{id}/reconcile` | `banking.statements.reconcile` | `App\Http\Controllers\Api\V1\Banking\BankStatementController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/banking/iso20022/import`

- **Route Name**: `banking.iso20022.import`
- **Action**: `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `auto_reconcile` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ImportIso20022Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:xml']`
    - `auto_reconcile`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['statement_id' => $statement->id, 'format' => $statement->source_format, 'account_iban' => $statement->account_iban, 'currency' => $statement->currency, 'statement_date' => CarbonImmutable::parse($statement->statement_date)->toDateString(), 'opening_balance' => $statement->opening_balance !== null ? (float) $statement->opening_balance : null, 'closing_balance' => $statement->closing_balance !== null ? (float) $statement->closing_balance : null, 'entries' => (int)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($parsers->detect($content), [ParsedStatement::FORMAT_CAMT053, ParsedStatement::FORMAT_CAMT054], true))`
  - Branch: `catch (BankStatementException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/iso20022/pain001/export`

- **Route Name**: `banking.iso20022.pain001.export`
- **Action**: `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@pain001Export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ExportPain001Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `invoice_ids.*`: `['uuid', 'distinct', $this->tenantExists('passive_invoices')]`
    - `version`: `['sometimes', Rule::in(['03', '09'])]`
    - `scheme`: `['sometimes', Rule::in(['ch', 'it'])]`
    - `execution_date`: `['nullable', 'date', 'after_or_equal:today']`
    - `bank_account_id`: `['nullable', 'uuid', $this->tenantExists('bank_accounts')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(data: [...$result, 'schema_valid' => true, 'filename' => 'pain.001.001.' . $result['pain_version'] . '-' . $result['message_id'] . '.xml'], message: __('banking.messages.pain001_exported'), statusCode: Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/iso20022/upload`

- **Route Name**: `banking.iso20022.upload`
- **Action**: `App\Http\Controllers\Api\V1\Banking\Iso20022HubController@upload`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `payment_batch_id`
  - `auto_reconcile` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\UploadIso20022Request`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:xml']`
    - `auto_reconcile`: `['sometimes', 'boolean']`
    - `payment_batch_id`: `['sometimes', 'uuid', $this->tenantExists('payment_batches')]`

#### Response Schema (Status: 200, 201, 401, 403, 409, 422)
- **JsonResource**: `App\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `source_format`: `$this->source_format`
  - `account_iban`: `$this->account_iban`
  - `statement_date`: `$this->statement_date->toDateString()`
  - `opening_balance`: `$this->opening_balance === null ? null : (float) $this->opening_balance`
  - `closing_balance`: `$this->closing_balance === null ? null : (float) $this->closing_balance`
  - `currency`: `$this->currency`
  - `total_entries`: `$this->total_entries`
  - `status`: `$this->status`
  - `reconciled_entries`: `$this->whenCounted('reconciled_lines')`
  - `lines`: `$this->whenLoaded('lines', fn() => BankStatementLineResource::collection($this->lines))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\BankStatementLineResource`**:
    - `id`: `$this->id`
    - `bank_statement_id`: `$this->bank_statement_id`
    - `booking_date`: `$this->booking_date->toDateString()`
    - `value_date`: `$this->value_date->toDateString()`
    - `direction`: `$this->direction`
    - `amount`: `(float) $this->amount`
    - `fee_amount`: `(float) $this->fee_amount`
    - `currency`: `$this->currency`
    - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
    - `abi_code`: `$this->abi_code`
    - `reference`: `$this->reference`
    - `qr_reference`: `$this->qr_reference`
    - `description`: `$this->description`
    - `counterpart_name`: `$this->counterpart_name`
    - `counterpart_iban`: `$this->counterpart_iban`
    - `reconciled`: `$this->reconciled`
    - `matched_document_id`: `$this->matched_document_id`
    - `reconciliation_type`: `$this->reconciliation_type`
    - `reconciliation_category`: `$this->reconciliation_category`
    - `ledger_account_code`: `$this->ledger_account_code`
    - `reconciliation_notes`: `$this->reconciliation_notes`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (preg_match('/pain\.002|CstmrPmtStsRpt/i', $head) === 1)`
  - Branch: `if (preg_match('/pain\.001|CstmrCdtTrfInitn/i', $head) === 1)`
  - Branch: `if (!in_array($format, [ParsedStatement::FORMAT_CAMT053, ParsedStatement::FORMAT_CAMT054], true))`
  - Branch: `catch (FiscalPeriodException)`
  - Branch: `catch (BankStatementException|InvalidArgumentException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/banking/reconciliation-rules`

- **Route Name**: `banking.reconciliation-rules.index`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\BankReconciliationRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `direction`: `$this->direction`
  - `expected_amount`: `$this->expected_amount`
  - `amount_tolerance`: `$this->amount_tolerance`
  - `min_amount`: `$this->min_amount`
  - `max_amount`: `$this->max_amount`
  - `reference_contains`: `$this->reference_contains`
  - `description_contains`: `$this->description_contains`
  - `counterparty_iban`: `$this->counterparty_iban`
  - `counterparty_name_contains`: `$this->counterparty_name_contains`
  - `category`: `$this->category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/reconciliation-rules`

- **Route Name**: `banking.reconciliation-rules.store`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\StoreReconciliationRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if ($this->route('ruleId') !== null) {
    BankReconciliationRule::query()->findOrFail($this->route('ruleId'));
}`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120', Rule::unique('bank_reconciliation_rules', 'name')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ruleId)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `direction`: `['nullable', Rule::in([BankStatementLine::CREDIT, BankStatementLine::DEBIT])]`
    - `expected_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `amount_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `max_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999', 'gte:min_amount']`
    - `reference_contains`: `['nullable', 'string', 'max:140']`
    - `description_contains`: `['nullable', 'string', 'max:140']`
    - `counterparty_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{11,40}$/']`
    - `counterparty_name_contains`: `['nullable', 'string', 'max:140']`
    - `category`: `[$required, 'string', Rule::in(BankStatementLine::NON_INVOICE_CATEGORIES)]`
    - `ledger_account_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9.\-]{1,20}$/', $this->tenantOwns('chart_of_accounts', 'account_code')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\BankReconciliationRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `direction`: `$this->direction`
  - `expected_amount`: `$this->expected_amount`
  - `amount_tolerance`: `$this->amount_tolerance`
  - `min_amount`: `$this->min_amount`
  - `max_amount`: `$this->max_amount`
  - `reference_contains`: `$this->reference_contains`
  - `description_contains`: `$this->description_contains`
  - `counterparty_iban`: `$this->counterparty_iban`
  - `counterparty_name_contains`: `$this->counterparty_name_contains`
  - `category`: `$this->category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/banking/reconciliation-rules/{ruleId}`

- **Route Name**: `banking.reconciliation-rules.update`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `ruleId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\StoreReconciliationRuleRequest`
  - `authorize()`: `return true;`
  - `prepareForValidation()`: `if ($this->route('ruleId') !== null) {
    BankReconciliationRule::query()->findOrFail($this->route('ruleId'));
}`
  - **Regole**:
    - `name`: `[$required, 'string', 'max:120', Rule::unique('bank_reconciliation_rules', 'name')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($ruleId)]`
    - `priority`: `['sometimes', 'integer', 'min:1', 'max:100000']`
    - `is_active`: `['sometimes', 'boolean']`
    - `direction`: `['nullable', Rule::in([BankStatementLine::CREDIT, BankStatementLine::DEBIT])]`
    - `expected_amount`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `amount_tolerance`: `['sometimes', 'numeric', 'min:0', 'max:1000000']`
    - `min_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999']`
    - `max_amount`: `['nullable', 'numeric', 'min:0', 'max:9999999999999', 'gte:min_amount']`
    - `reference_contains`: `['nullable', 'string', 'max:140']`
    - `description_contains`: `['nullable', 'string', 'max:140']`
    - `counterparty_iban`: `['nullable', 'string', 'regex:/^[A-Za-z]{2}\d{2}[A-Za-z0-9 ]{11,40}$/']`
    - `counterparty_name_contains`: `['nullable', 'string', 'max:140']`
    - `category`: `[$required, 'string', Rule::in(BankStatementLine::NON_INVOICE_CATEGORIES)]`
    - `ledger_account_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9.\-]{1,20}$/', $this->tenantOwns('chart_of_accounts', 'account_code')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\BankReconciliationRuleResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `priority`: `$this->priority`
  - `is_active`: `$this->is_active`
  - `direction`: `$this->direction`
  - `expected_amount`: `$this->expected_amount`
  - `amount_tolerance`: `$this->amount_tolerance`
  - `min_amount`: `$this->min_amount`
  - `max_amount`: `$this->max_amount`
  - `reference_contains`: `$this->reference_contains`
  - `description_contains`: `$this->description_contains`
  - `counterparty_iban`: `$this->counterparty_iban`
  - `counterparty_name_contains`: `$this->counterparty_name_contains`
  - `category`: `$this->category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/banking/reconciliation-rules/{ruleId}`

- **Route Name**: `banking.reconciliation-rules.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankReconciliationRuleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `ruleId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Reconciliation rule deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/banking/reconciliation/exceptions`

- **Route Name**: `banking.reconciliation.exceptions`
- **Action**: `App\Http\Controllers\Api\V1\Banking\Iso20022HubController@exceptions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ReconciliationExceptionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['sometimes', Rule::in(ReconciliationExceptionClassifier::CODES)]`
    - `direction`: `['sometimes', Rule::in(['credit', 'debit'])]`
    - `statement_id`: `['sometimes', 'uuid', $this->tenantExists('bank_statements')]`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\ReconciliationExceptionResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `exception_code`: `$this->exception_code ?? ReconciliationExceptionClassifier::UNMATCHED`
  - `exception_candidate`: `$this->candidate`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/banking/reconciliation/transactions`

- **Route Name**: `banking.reconciliation.transactions`
- **Action**: `App\Http\Controllers\Api\V1\Banking\Iso20022Controller@transactions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ReconciliationTransactionsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['sometimes', Rule::in(['unmatched', 'matched', 'all'])]`
    - `direction`: `['sometimes', Rule::in(['credit', 'debit'])]`
    - `statement_id`: `['sometimes', 'uuid', $this->tenantExists('bank_statements')]`
    - `search`: `['sometimes', 'string', 'max:100']`
    - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\BankStatementLineResource`
  - `id`: `$this->id`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `booking_date`: `$this->booking_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `direction`: `$this->direction`
  - `amount`: `(float) $this->amount`
  - `fee_amount`: `(float) $this->fee_amount`
  - `currency`: `$this->currency`
  - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
  - `abi_code`: `$this->abi_code`
  - `reference`: `$this->reference`
  - `qr_reference`: `$this->qr_reference`
  - `description`: `$this->description`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_iban`: `$this->counterpart_iban`
  - `reconciled`: `$this->reconciled`
  - `matched_document_id`: `$this->matched_document_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `reconciliation_category`: `$this->reconciliation_category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `reconciliation_notes`: `$this->reconciliation_notes`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/reconciliation/transactions/{lineId}/match`

- **Route Name**: `banking.reconciliation.transactions.match`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@manualMatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ManualMatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', function (string $attribute, mixed $value, Closure $fail): void {
    if (!Invoice::query()->whereKey($value)->exists() && !PassiveInvoice::query()->whereKey($value)->exists()) {
        $fail(__('validation.exists', ['attribute' => $attribute]));
    }
}]`
    - `difference_handling`: `['sometimes', Rule::in(['none', 'write_off', 'partial'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\BankStatementLineResource`
  - `id`: `$this->id`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `booking_date`: `$this->booking_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `direction`: `$this->direction`
  - `amount`: `(float) $this->amount`
  - `fee_amount`: `(float) $this->fee_amount`
  - `currency`: `$this->currency`
  - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
  - `abi_code`: `$this->abi_code`
  - `reference`: `$this->reference`
  - `qr_reference`: `$this->qr_reference`
  - `description`: `$this->description`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_iban`: `$this->counterpart_iban`
  - `reconciled`: `$this->reconciled`
  - `matched_document_id`: `$this->matched_document_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `reconciliation_category`: `$this->reconciliation_category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `reconciliation_notes`: `$this->reconciliation_notes`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->manualMatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/banking/statements`

- **Route Name**: `banking.statements.index`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['sometimes', Rule::in([BankStatement::DRAFT, BankStatement::PARTIALLY_RECONCILED, BankStatement::RECONCILED])]`
  - `source_format`: `['sometimes', Rule::in(['cbi', 'camt053', 'camt054'])]`
  - `iban`: `['sometimes', 'string', 'max:34']`
  - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `source_format`: `$this->source_format`
  - `account_iban`: `$this->account_iban`
  - `statement_date`: `$this->statement_date->toDateString()`
  - `opening_balance`: `$this->opening_balance === null ? null : (float) $this->opening_balance`
  - `closing_balance`: `$this->closing_balance === null ? null : (float) $this->closing_balance`
  - `currency`: `$this->currency`
  - `total_entries`: `$this->total_entries`
  - `status`: `$this->status`
  - `reconciled_entries`: `$this->whenCounted('reconciled_lines')`
  - `lines`: `$this->whenLoaded('lines', fn() => BankStatementLineResource::collection($this->lines))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\BankStatementLineResource`**:
    - `id`: `$this->id`
    - `bank_statement_id`: `$this->bank_statement_id`
    - `booking_date`: `$this->booking_date->toDateString()`
    - `value_date`: `$this->value_date->toDateString()`
    - `direction`: `$this->direction`
    - `amount`: `(float) $this->amount`
    - `fee_amount`: `(float) $this->fee_amount`
    - `currency`: `$this->currency`
    - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
    - `abi_code`: `$this->abi_code`
    - `reference`: `$this->reference`
    - `qr_reference`: `$this->qr_reference`
    - `description`: `$this->description`
    - `counterpart_name`: `$this->counterpart_name`
    - `counterpart_iban`: `$this->counterpart_iban`
    - `reconciled`: `$this->reconciled`
    - `matched_document_id`: `$this->matched_document_id`
    - `reconciliation_type`: `$this->reconciliation_type`
    - `reconciliation_category`: `$this->reconciliation_category`
    - `ledger_account_code`: `$this->ledger_account_code`
    - `reconciliation_notes`: `$this->reconciliation_notes`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/statements/import`

- **Route Name**: `banking.statements.import`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@import`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `auto_reconcile`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ImportBankStatementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'max:10240', 'extensions:cbi,txt,xml']`
    - `auto_reconcile`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `source_format`: `$this->source_format`
  - `account_iban`: `$this->account_iban`
  - `statement_date`: `$this->statement_date->toDateString()`
  - `opening_balance`: `$this->opening_balance === null ? null : (float) $this->opening_balance`
  - `closing_balance`: `$this->closing_balance === null ? null : (float) $this->closing_balance`
  - `currency`: `$this->currency`
  - `total_entries`: `$this->total_entries`
  - `status`: `$this->status`
  - `reconciled_entries`: `$this->whenCounted('reconciled_lines')`
  - `lines`: `$this->whenLoaded('lines', fn() => BankStatementLineResource::collection($this->lines))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\BankStatementLineResource`**:
    - `id`: `$this->id`
    - `bank_statement_id`: `$this->bank_statement_id`
    - `booking_date`: `$this->booking_date->toDateString()`
    - `value_date`: `$this->value_date->toDateString()`
    - `direction`: `$this->direction`
    - `amount`: `(float) $this->amount`
    - `fee_amount`: `(float) $this->fee_amount`
    - `currency`: `$this->currency`
    - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
    - `abi_code`: `$this->abi_code`
    - `reference`: `$this->reference`
    - `qr_reference`: `$this->qr_reference`
    - `description`: `$this->description`
    - `counterpart_name`: `$this->counterpart_name`
    - `counterpart_iban`: `$this->counterpart_iban`
    - `reconciled`: `$this->reconciled`
    - `matched_document_id`: `$this->matched_document_id`
    - `reconciliation_type`: `$this->reconciliation_type`
    - `reconciliation_category`: `$this->reconciliation_category`
    - `ledger_account_code`: `$this->ledger_account_code`
    - `reconciliation_notes`: `$this->reconciliation_notes`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (BankStatementException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/statements/lines/{lineId}/categorize`

- **Route Name**: `banking.statements.lines.categorize`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@categorize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\CategorizeLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `category`: `['required', 'string', Rule::in(BankStatementLine::NON_INVOICE_CATEGORIES)]`
    - `ledger_account_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9.\-]{1,20}$/', $this->tenantOwns('chart_of_accounts', 'account_code')]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\BankStatementLineResource`
  - `id`: `$this->id`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `booking_date`: `$this->booking_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `direction`: `$this->direction`
  - `amount`: `(float) $this->amount`
  - `fee_amount`: `(float) $this->fee_amount`
  - `currency`: `$this->currency`
  - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
  - `abi_code`: `$this->abi_code`
  - `reference`: `$this->reference`
  - `qr_reference`: `$this->qr_reference`
  - `description`: `$this->description`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_iban`: `$this->counterpart_iban`
  - `reconciled`: `$this->reconciled`
  - `matched_document_id`: `$this->matched_document_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `reconciliation_category`: `$this->reconciliation_category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `reconciliation_notes`: `$this->reconciliation_notes`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->categorize()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/statements/lines/{lineId}/manual-match`

- **Route Name**: `banking.statements.lines.manual-match`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@manualMatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `lineId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Banking\ManualMatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `invoice_id`: `['required', 'uuid', function (string $attribute, mixed $value, Closure $fail): void {
    if (!Invoice::query()->whereKey($value)->exists() && !PassiveInvoice::query()->whereKey($value)->exists()) {
        $fail(__('validation.exists', ['attribute' => $attribute]));
    }
}]`
    - `difference_handling`: `['sometimes', Rule::in(['none', 'write_off', 'partial'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\BankStatementLineResource`
  - `id`: `$this->id`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `booking_date`: `$this->booking_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `direction`: `$this->direction`
  - `amount`: `(float) $this->amount`
  - `fee_amount`: `(float) $this->fee_amount`
  - `currency`: `$this->currency`
  - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
  - `abi_code`: `$this->abi_code`
  - `reference`: `$this->reference`
  - `qr_reference`: `$this->qr_reference`
  - `description`: `$this->description`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_iban`: `$this->counterpart_iban`
  - `reconciled`: `$this->reconciled`
  - `matched_document_id`: `$this->matched_document_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `reconciliation_category`: `$this->reconciliation_category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `reconciliation_notes`: `$this->reconciliation_notes`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->manualMatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($document === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/statements/lines/{lineId}/unmatch`

- **Route Name**: `banking.statements.lines.unmatch`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@unmatch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `lineId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\BankStatementLineResource`
  - `id`: `$this->id`
  - `bank_statement_id`: `$this->bank_statement_id`
  - `booking_date`: `$this->booking_date->toDateString()`
  - `value_date`: `$this->value_date->toDateString()`
  - `direction`: `$this->direction`
  - `amount`: `(float) $this->amount`
  - `fee_amount`: `(float) $this->fee_amount`
  - `currency`: `$this->currency`
  - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
  - `abi_code`: `$this->abi_code`
  - `reference`: `$this->reference`
  - `qr_reference`: `$this->qr_reference`
  - `description`: `$this->description`
  - `counterpart_name`: `$this->counterpart_name`
  - `counterpart_iban`: `$this->counterpart_iban`
  - `reconciled`: `$this->reconciled`
  - `matched_document_id`: `$this->matched_document_id`
  - `reconciliation_type`: `$this->reconciliation_type`
  - `reconciliation_category`: `$this->reconciliation_category`
  - `ledger_account_code`: `$this->ledger_account_code`
  - `reconciliation_notes`: `$this->reconciliation_notes`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reconciliation->unmatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/banking/statements/{id}`

- **Route Name**: `banking.statements.show`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `source_format`: `$this->source_format`
  - `account_iban`: `$this->account_iban`
  - `statement_date`: `$this->statement_date->toDateString()`
  - `opening_balance`: `$this->opening_balance === null ? null : (float) $this->opening_balance`
  - `closing_balance`: `$this->closing_balance === null ? null : (float) $this->closing_balance`
  - `currency`: `$this->currency`
  - `total_entries`: `$this->total_entries`
  - `status`: `$this->status`
  - `reconciled_entries`: `$this->whenCounted('reconciled_lines')`
  - `lines`: `$this->whenLoaded('lines', fn() => BankStatementLineResource::collection($this->lines))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\BankStatementLineResource`**:
    - `id`: `$this->id`
    - `bank_statement_id`: `$this->bank_statement_id`
    - `booking_date`: `$this->booking_date->toDateString()`
    - `value_date`: `$this->value_date->toDateString()`
    - `direction`: `$this->direction`
    - `amount`: `(float) $this->amount`
    - `fee_amount`: `(float) $this->fee_amount`
    - `currency`: `$this->currency`
    - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
    - `abi_code`: `$this->abi_code`
    - `reference`: `$this->reference`
    - `qr_reference`: `$this->qr_reference`
    - `description`: `$this->description`
    - `counterpart_name`: `$this->counterpart_name`
    - `counterpart_iban`: `$this->counterpart_iban`
    - `reconciled`: `$this->reconciled`
    - `matched_document_id`: `$this->matched_document_id`
    - `reconciliation_type`: `$this->reconciliation_type`
    - `reconciliation_category`: `$this->reconciliation_category`
    - `ledger_account_code`: `$this->ledger_account_code`
    - `reconciliation_notes`: `$this->reconciliation_notes`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/banking/statements/{id}/reconcile`

- **Route Name**: `banking.statements.reconcile`
- **Action**: `App\Http\Controllers\Api\V1\Banking\BankStatementController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:treasury`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\BankStatementResource`
  - `id`: `$this->id`
  - `source_format`: `$this->source_format`
  - `account_iban`: `$this->account_iban`
  - `statement_date`: `$this->statement_date->toDateString()`
  - `opening_balance`: `$this->opening_balance === null ? null : (float) $this->opening_balance`
  - `closing_balance`: `$this->closing_balance === null ? null : (float) $this->closing_balance`
  - `currency`: `$this->currency`
  - `total_entries`: `$this->total_entries`
  - `status`: `$this->status`
  - `reconciled_entries`: `$this->whenCounted('reconciled_lines')`
  - `lines`: `$this->whenLoaded('lines', fn() => BankStatementLineResource::collection($this->lines))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `App\Http\Resources\BankStatementLineResource`**:
    - `id`: `$this->id`
    - `bank_statement_id`: `$this->bank_statement_id`
    - `booking_date`: `$this->booking_date->toDateString()`
    - `value_date`: `$this->value_date->toDateString()`
    - `direction`: `$this->direction`
    - `amount`: `(float) $this->amount`
    - `fee_amount`: `(float) $this->fee_amount`
    - `currency`: `$this->currency`
    - `gross_amount`: `round((float) $this->amount + (float) $this->fee_amount, 2)`
    - `abi_code`: `$this->abi_code`
    - `reference`: `$this->reference`
    - `qr_reference`: `$this->qr_reference`
    - `description`: `$this->description`
    - `counterpart_name`: `$this->counterpart_name`
    - `counterpart_iban`: `$this->counterpart_iban`
    - `reconciled`: `$this->reconciled`
    - `matched_document_id`: `$this->matched_document_id`
    - `reconciliation_type`: `$this->reconciliation_type`
    - `reconciliation_category`: `$this->reconciliation_category`
    - `ledger_account_code`: `$this->ledger_account_code`
    - `reconciliation_notes`: `$this->reconciliation_notes`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `reconciliation_rule_id`: `$this->reconciliation_rule_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'lines'`
- **Service / Action Calls**: `$this->reconciliation->reconcileStatement()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

