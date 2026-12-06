# Modulo: PRACTICE MANAGEMENT

Totale endpoint: **41**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/practice/activity-control` | `api.v1.practice.activity-control` | `Modules\PracticeManagement\Http\Controllers\PracticeController@activityControl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/case-parties` | `api.v1.practice.conflict-parties.index` | `Modules\PracticeManagement\Http\Controllers\ConflictController@parties` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/case-parties` | `api.v1.practice.conflict-parties.store` | `Modules\PracticeManagement\Http\Controllers\ConflictController@storeParty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `DELETE` | `/api/v1/practice/case-parties/{id}` | `api.v1.practice.conflict-parties.destroy` | `Modules\PracticeManagement\Http\Controllers\ConflictController@destroyParty` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/closing-overview` | `api.v1.practice.closing-overview` | `Modules\PracticeManagement\Http\Controllers\PracticeController@closingOverview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/closings` | `api.v1.practice.closings.store` | `Modules\PracticeManagement\Http\Controllers\PracticeController@openClosing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `PUT` | `/api/v1/practice/closings/{id}/checklist` | `api.v1.practice.closings.checklist` | `Modules\PracticeManagement\Http\Controllers\PracticeController@checklist` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/closings/{id}/close` | `api.v1.practice.closings.close` | `Modules\PracticeManagement\Http\Controllers\PracticeController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/closings/{id}/reopen` | `api.v1.practice.closings.reopen` | `Modules\PracticeManagement\Http\Controllers\PracticeController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/conflict-checks` | `api.v1.practice.conflicts.index` | `Modules\PracticeManagement\Http\Controllers\ConflictController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/conflict-checks` | `api.v1.practice.conflicts.check` | `Modules\PracticeManagement\Http\Controllers\ConflictController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/expenses` | `api.v1.practice.expenses.index` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/expenses` | `api.v1.practice.expenses.store` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `PUT` | `/api/v1/practice/expenses/{id}` | `api.v1.practice.expenses.update` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `DELETE` | `/api/v1/practice/expenses/{id}` | `api.v1.practice.expenses.destroy` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/expenses/{id}/receipt` | `api.v1.practice.expenses.receipt.store` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@storeReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/expenses/{id}/receipt` | `api.v1.practice.expenses.receipt.show` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@showReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `DELETE` | `/api/v1/practice/expenses/{id}/receipt` | `api.v1.practice.expenses.receipt.destroy` | `Modules\PracticeManagement\Http\Controllers\ExpenseController@destroyReceipt` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-notes/from-activities` | `api.v1.practice.fee-notes.from-activities` | `Modules\PracticeManagement\Http\Controllers\PracticeController@feeNoteFromActivities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/fee-notes/{id}/activities` | `api.v1.practice.fee-notes.activities` | `Modules\PracticeManagement\Http\Controllers\PracticeController@feeNoteActivities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/fee-notes/{id}/retainers` | `api.v1.practice.fee-notes.retainers` | `Modules\PracticeManagement\Http\Controllers\RetainerController@feeNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/fee-proposals` | `api.v1.practice.proposals.index` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-proposals` | `api.v1.practice.proposals.store` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-proposals/expire` | `api.v1.practice.proposals.expire` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@expire` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/fee-proposals/{id}` | `api.v1.practice.proposals.show` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `PUT` | `/api/v1/practice/fee-proposals/{id}` | `api.v1.practice.proposals.update` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-proposals/{id}/accept` | `api.v1.practice.proposals.accept` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@accept` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-proposals/{id}/decline` | `api.v1.practice.proposals.decline` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@decline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/fee-proposals/{id}/pdf` | `api.v1.practice.proposals.pdf` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/fee-proposals/{id}/send` | `api.v1.practice.proposals.send` | `Modules\PracticeManagement\Http\Controllers\FeeProposalController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/retainers` | `api.v1.practice.retainers.index` | `Modules\PracticeManagement\Http\Controllers\RetainerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/retainers` | `api.v1.practice.retainers.store` | `Modules\PracticeManagement\Http\Controllers\RetainerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/retainers/balances` | `api.v1.practice.retainers.balances` | `Modules\PracticeManagement\Http\Controllers\RetainerController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/retainers/{id}/apply` | `api.v1.practice.retainers.apply` | `Modules\PracticeManagement\Http\Controllers\RetainerController@apply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/retainers/{id}/void` | `api.v1.practice.retainers.void` | `Modules\PracticeManagement\Http\Controllers\RetainerController@void` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/trust-ledger` | `api.v1.practice.trust.index` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/trust-ledger` | `api.v1.practice.trust.store` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `GET|HEAD` | `/api/v1/practice/trust-ledger/balances` | `api.v1.practice.trust.balances` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@balances` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/trust-ledger/{id}/post` | `api.v1.practice.trust.post` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/trust-ledger/{id}/reconcile` | `api.v1.practice.trust.reconcile` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@reconcile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |
| `POST` | `/api/v1/practice/trust-ledger/{id}/reverse` | `api.v1.practice.trust.reverse` | `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@reverse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/practice/activity-control`

- **Route Name**: `api.v1.practice.activity-control`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@activityControl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->practice->activityControl((string) $request->validated('from'), (string) $request->validated('to'), $request->validated('user_id'), (int) ($request->validated('stale_days') ?? 30))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PeriodClosing::class`
- **Service / Action Calls**: `$this->practice->activityControl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/case-parties`

- **Route Name**: `api.v1.practice.conflict-parties.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ConflictController@parties`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeCaseParty::class`
- **Eager Loading (`with`/`load`)**: `'legalCase'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/case-parties`

- **Route Name**: `api.v1.practice.conflict-parties.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ConflictController@storeParty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeCaseParty::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/practice/case-parties/{id}`

- **Route Name**: `api.v1.practice.conflict-parties.destroy`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ConflictController@destroyParty`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $party`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/closing-overview`

- **Route Name**: `api.v1.practice.closing-overview`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@closingOverview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->practice->closingOverview((string) $request->validated('from'), (string) $request->validated('to'))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PeriodClosing::class`
- **Service / Action Calls**: `$this->practice->closingOverview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/closings`

- **Route Name**: `api.v1.practice.closings.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@openClosing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PeriodClosing::class`
- **Service / Action Calls**: `$this->practice->openClosing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/practice/closings/{id}/checklist`

- **Route Name**: `api.v1.practice.closings.checklist`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@checklist`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->practice->updateChecklist()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/closings/{id}/close`

- **Route Name**: `api.v1.practice.closings.close`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->practice->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/closings/{id}/reopen`

- **Route Name**: `api.v1.practice.closings.reopen`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->practice->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/conflict-checks`

- **Route Name**: `api.v1.practice.conflicts.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ConflictController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeConflictCheck::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/conflict-checks`

- **Route Name**: `api.v1.practice.conflicts.check`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ConflictController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeConflictCheck::class`
- **Service / Action Calls**: `$this->conflicts->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/expenses`

- **Route Name**: `api.v1.practice.expenses.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `is_billed`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeExpense::class`
- **Eager Loading (`with`/`load`)**: `'legalCase'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/expenses`

- **Route Name**: `api.v1.practice.expenses.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeExpense::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/practice/expenses/{id}`

- **Route Name**: `api.v1.practice.expenses.update`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/practice/expenses/{id}`

- **Route Name**: `api.v1.practice.expenses.destroy`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/practice/expenses/{id}/receipt`

- **Route Name**: `api.v1.practice.expenses.receipt.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@storeReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($previous[1] !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/expenses/{id}/receipt`

- **Route Name**: `api.v1.practice.expenses.receipt.show`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@showReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/practice/expenses/{id}/receipt`

- **Route Name**: `api.v1.practice.expenses.receipt.destroy`
- **Action**: `Modules\PracticeManagement\Http\Controllers\ExpenseController@destroyReceipt`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $expense`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($expense->receipt_path !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-notes/from-activities`

- **Route Name**: `api.v1.practice.fee-notes.from-activities`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@feeNoteFromActivities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PeriodClosing::class`
- **Service / Action Calls**: `$this->practice->feeNoteFromActivities()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/fee-notes/{id}/activities`

- **Route Name**: `api.v1.practice.fee-notes.activities`
- **Action**: `Modules\PracticeManagement\Http\Controllers\PracticeController@feeNoteActivities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => BillableActivity::query()->where('fee_note_id', $note->id)->orderBy('date')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PeriodClosing::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/fee-notes/{id}/retainers`

- **Route Name**: `api.v1.practice.fee-notes.retainers`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@feeNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->retainers->feeNoteSummary(FeeNote::query()->findOrFail($id))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Retainer::class`
- **Service / Action Calls**: `$this->retainers->feeNoteSummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/fee-proposals`

- **Route Name**: `api.v1.practice.proposals.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeFeeProposal::class`
- **Eager Loading (`with`/`load`)**: `['client', 'legalCase']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-proposals`

- **Route Name**: `api.v1.practice.proposals.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeFeeProposal::class`
- **Service / Action Calls**: `$this->proposals->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-proposals/expire`

- **Route Name**: `api.v1.practice.proposals.expire`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@expire`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['expired' => $this->proposals->expireOverdue()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeFeeProposal::class`
- **Service / Action Calls**: `$this->proposals->expireOverdue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/fee-proposals/{id}`

- **Route Name**: `api.v1.practice.proposals.show`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $proposal`
- **Eager Loading (`with`/`load`)**: `['client', 'legalCase']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/practice/fee-proposals/{id}`

- **Route Name**: `api.v1.practice.proposals.update`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Service / Action Calls**: `$this->proposals->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-proposals/{id}/accept`

- **Route Name**: `api.v1.practice.proposals.accept`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@accept`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Eager Loading (`with`/`load`)**: `['client', 'legalCase']`
- **Service / Action Calls**: `$this->proposals->accept()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-proposals/{id}/decline`

- **Route Name**: `api.v1.practice.proposals.decline`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@decline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Service / Action Calls**: `$this->proposals->decline()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/fee-proposals/{id}/pdf`

- **Route Name**: `api.v1.practice.proposals.pdf`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $proposal`
- **Service / Action Calls**: `$this->proposals->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/fee-proposals/{id}/send`

- **Route Name**: `api.v1.practice.proposals.send`
- **Action**: `Modules\PracticeManagement\Http\Controllers\FeeProposalController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $proposal`
- **Service / Action Calls**: `$this->proposals->send()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/retainers`

- **Route Name**: `api.v1.practice.retainers.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Retainer::class`
- **Eager Loading (`with`/`load`)**: `['client', 'legalCase']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/retainers`

- **Route Name**: `api.v1.practice.retainers.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', Retainer::class`
- **Service / Action Calls**: `$this->retainers->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/retainers/balances`

- **Route Name**: `api.v1.practice.retainers.balances`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->retainers->balances()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Retainer::class`
- **Service / Action Calls**: `$this->retainers->balances()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/retainers/{id}/apply`

- **Route Name**: `api.v1.practice.retainers.apply`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@apply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retainers->apply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/practice/retainers/{id}/void`

- **Route Name**: `api.v1.practice.retainers.void`
- **Action**: `Modules\PracticeManagement\Http\Controllers\RetainerController@void`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->retainers->void()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/trust-ledger`

- **Route Name**: `api.v1.practice.trust.index`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeTrustTransaction::class`
- **Eager Loading (`with`/`load`)**: `['client', 'legalCase', 'posting']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/trust-ledger`

- **Route Name**: `api.v1.practice.trust.store`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', PracticeTrustTransaction::class`
- **Service / Action Calls**: `$this->ledger->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/practice/trust-ledger/balances`

- **Route Name**: `api.v1.practice.trust.balances`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@balances`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->ledger->balances()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', PracticeTrustTransaction::class`
- **Service / Action Calls**: `$this->ledger->balances()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/trust-ledger/{id}/post`

- **Route Name**: `api.v1.practice.trust.post`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $transaction`
- **Service / Action Calls**: `$this->posting->post()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/practice/trust-ledger/{id}/reconcile`

- **Route Name**: `api.v1.practice.trust.reconcile`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@reconcile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $transaction`
- **Service / Action Calls**: `$this->posting->reconcile()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/practice/trust-ledger/{id}/reverse`

- **Route Name**: `api.v1.practice.trust.reverse`
- **Action**: `Modules\PracticeManagement\Http\Controllers\TrustLedgerController@reverse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:practice`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PracticeManagement\Http\Requests\PracticeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$period = ['from' => ['required', 'date'], 'to' => ['required', 'date', 'after_or_equal:from']];
$tenantId = app(TenantContext::class)->getTenantId();
return match (str_replace('api.v1.practice.', '', (string) $this->route()?->getName())) {
    'activity-control' => [...$period, 'user_id' => ['nullable', 'uuid', $this->tenantMember()], 'stale_days' => ['nullable', 'integer', 'min:1', 'max:365']],
    'closing-overview' => $period,
    'fee-notes.from-activities' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'activity_ids' => ['required_without:expense_ids', 'array', 'max:500'], 'activity_ids.*' => ['uuid', 'distinct'], 'expense_ids' => ['required_without:activity_ids', 'array', 'max:500'], 'expense_ids.*' => ['uuid', 'distinct', $this->tenantOwns('practice_expenses')], 'note_number' => ['nullable', 'string', 'max:50', Rule::unique('fee_notes', 'note_number')->where('tenant_id', $tenantId)], 'date' => ['required', 'date'], 'cpa_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'ritenuta_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100'], 'vat_rate' => ['required', 'decimal:0,2', 'min:0', 'max:100']],
    'closings.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'period_start' => ['required', 'date'], 'period_end' => ['required', 'date', 'after_or_equal:period_start'], 'checklist' => ['required', 'array', 'min:1', 'max:50'], 'checklist.*.key' => ['required', 'string', 'max:50', 'distinct'], 'checklist.*.label' => ['required', 'string', 'max:200'], 'checklist.*.done' => ['sometimes', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'closings.checklist' => ['items' => ['required', 'array', 'min:1'], 'items.*.key' => ['required', 'string', 'max:50'], 'items.*.done' => ['required', 'boolean'], 'notes' => ['nullable', 'string', 'max:5000']],
    'retainers.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'status' => ['sometimes', 'string', 'in:open,exhausted,void']],
    'retainers.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'received_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'retainers.apply' => ['fee_note_id' => ['required', 'uuid', $this->tenantOwns('fee_notes')], 'amount' => ['required', 'decimal:0,2', 'gt:0']],
    'closings.close' => ['allow_unbilled' => ['sometimes', 'boolean'], 'reason' => ['required_if_accepted:allow_unbilled', 'nullable', 'string', 'max:500']],
    'expenses.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')], 'is_billed' => ['sometimes', 'boolean']],
    'expenses.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], ...$this->expenseRules()],
    'expenses.update' => $this->expenseRules(),
    'trust.index' => ['client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'trust.store' => ['type' => ['required', 'string', 'in:deposit,withdrawal,fee_transfer'], 'client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], 'legal_case_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('legal_cases')], 'occurred_on' => ['required', 'date'], 'amount' => ['required', 'decimal:0,2', 'gt:0'], 'reference' => ['sometimes', 'nullable', 'string', 'max:100'], 'description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'trust.post' => ['bank_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')], 'client_funds_account_id' => ['required', 'uuid', $this->tenantOwns('chart_of_accounts')], 'fee_revenue_account_id' => ['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]],
    'trust.reconcile' => ['bank_statement_line_id' => ['required', 'uuid', $this->tenantOwns('bank_statement_lines')]],
    'expenses.receipt.store' => ['receipt' => ['required', 'file', 'mimes:pdf,jpg,jpeg,png,webp', 'max:10240']],
    'trust.reverse' => ['description' => ['sometimes', 'nullable', 'string', 'max:255']],
    'conflicts.check' => ['name' => ['required', 'string', 'min:2', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party'], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')]],
    'conflict-parties.index' => ['legal_case_id' => ['sometimes', 'uuid', $this->tenantOwns('legal_cases')]],
    'conflict-parties.store' => ['legal_case_id' => ['required', 'uuid', $this->tenantOwns('legal_cases')], 'contact_id' => ['sometimes', 'nullable', 'uuid', $this->tenantOwns('contacts')], 'name' => ['required', 'string', 'max:190'], 'role' => ['required', 'string', 'in:client,opposing_party,related_party,witness'], 'notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.index' => ['status' => ['sometimes', 'string', 'in:draft,sent,accepted,declined,expired'], 'client_id' => ['sometimes', 'uuid', $this->tenantOwns('contacts')]],
    'proposals.store' => ['client_id' => ['required', 'uuid', $this->tenantOwns('contacts')], ...$this->proposalRules(true)],
    'proposals.update' => $this->proposalRules(false),
    'proposals.accept' => ['conflict_check_id' => ['required', 'uuid', $this->tenantOwns('practice_conflict_checks')], 'override_reason' => ['sometimes', 'nullable', 'string', 'max:500']],
    'proposals.decline' => ['notes' => ['sometimes', 'nullable', 'string', 'max:500']],
    default => [],
};`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\PracticeManagement\Http\Resources\PracticeResource`
  - `__raw__`: `parent::toArray($request)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $transaction`
- **Service / Action Calls**: `$this->ledger->reverse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

