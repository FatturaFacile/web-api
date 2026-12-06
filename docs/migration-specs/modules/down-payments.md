# Modulo: DOWN PAYMENTS

Totale endpoint: **15**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/down-payment-chains` | `down-payments.index` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/from-source` | `down-payments.store` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `GET|HEAD` | `/api/v1/down-payment-chains/lookups` | `down-payments.lookups` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@lookups` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/preview-plan` | `down-payments.preview-plan` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@previewPlan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `GET|HEAD` | `/api/v1/down-payment-chains/{id}` | `down-payments.show` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/cancel` | `down-payments.cancel` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/deposits/{depositId}/confirm-payment` | `down-payments.deposits.confirm-payment` | `Modules\DownPayments\Http\Controllers\DepositController@confirmPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/deposits/{depositId}/preview-resolution` | `down-payments.deposits.preview` | `Modules\DownPayments\Http\Controllers\DepositController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/deposits/{depositId}/resolve` | `down-payments.deposits.resolve` | `Modules\DownPayments\Http\Controllers\DepositController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/generate-final-settlement` | `down-payments.final-settlement.generate` | `Modules\DownPayments\Http\Controllers\SettlementController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/installments/{installmentId}/emit` | `down-payments.installments.emit` | `Modules\DownPayments\Http\Controllers\DownPaymentChainController@emit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/links/{linkId}/credit-note` | `down-payments.credit-note` | `Modules\DownPayments\Http\Controllers\SettlementController@creditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/links/{linkId}/credit-note/preview` | `down-payments.credit-note.preview` | `Modules\DownPayments\Http\Controllers\SettlementController@previewCreditNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/preview-final-settlement` | `down-payments.final-settlement.preview` | `Modules\DownPayments\Http\Controllers\SettlementController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |
| `POST` | `/api/v1/down-payment-chains/{id}/proforma/{linkId}/confirm-payment` | `down-payments.proforma.confirm-payment` | `Modules\DownPayments\Http\Controllers\SettlementController@confirmProforma` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/down-payment-chains`

- **Route Name**: `down-payments.index`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\ChainIndexRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `customer_id`: `['nullable', 'uuid']`
    - `status`: `['nullable', 'string', Rule::enum(ChainStatus::class)]`
    - `source_type`: `['nullable', Rule::enum(SourceType::class)]`
    - `source_id`: `['nullable', 'uuid']`
    - `country`: `['nullable', 'string', 'in:IT,CH']`
    - `search`: `['nullable', 'string', 'max:100']`
    - `page`: `['nullable', 'integer', 'min:1']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\DownPayments\Http\Resources\ChainResource`
  - `id`: `(string) $this->id`
  - `chain_number`: `$this->chain_number`
  - `source_type`: `$this->source_type`
  - `source_id`: `(string) $this->source_id`
  - `source_number`: `$this->source_number`
  - `sales_order_id`: `$this->sales_order_id`
  - `customer_id`: `(string) $this->customer_id`
  - `customer_name`: `$this->customer_name`
  - `currency`: `$this->currency`
  - `jurisdiction`: `$this->jurisdiction`
  - `status`: `$this->status`
  - `total_contract_net`: `(string) $this->total_contract_net`
  - `total_contract_vat`: `(string) $this->total_contract_vat`
  - `total_contract_gross`: `(string) $this->total_contract_gross`
  - `total_earnest_deposits_held`: `(string) $this->total_earnest_deposits_held`
  - `total_security_deposits_held`: `(string) $this->total_security_deposits_held`
  - `total_advance_invoiced_net`: `(string) $this->total_advance_invoiced_net`
  - `total_advance_invoiced_vat`: `(string) $this->total_advance_invoiced_vat`
  - `total_advance_invoiced_gross`: `(string) $this->total_advance_invoiced_gross`
  - `total_credited_advances_gross`: `(string) $this->total_credited_advances_gross`
  - `residual_order_gross`: `(string) $this->residual_order_gross`
  - `final_invoice_id`: `$this->final_invoice_id`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->paginate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/from-source`

- **Route Name**: `down-payments.store`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\CreateChainRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->reader->detail($chain), $this->message('created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chains->create()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/down-payment-chains/lookups`

- **Route Name**: `down-payments.lookups`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@lookups`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['presets' => $this->plan->presets()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->plan->presets()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/preview-plan`

- **Route Name**: `down-payments.preview-plan`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@previewPlan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\PreviewPlanRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `__raw__`: `return $this->planRules();`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->chains->previewPlan($this->tenantId(), $request->validated()), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chains->previewPlan()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/down-payment-chains/{id}`

- **Route Name**: `down-payments.show`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->reader->detail($chain), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/cancel`

- **Route Name**: `down-payments.cancel`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->reader->detail($this->chains->cancel($chain)), $this->message('cancelled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->reader->detail()`, `$this->chains->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/deposits/{depositId}/confirm-payment`

- **Route Name**: `down-payments.deposits.confirm-payment`
- **Action**: `Modules\DownPayments\Http\Controllers\DepositController@confirmPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `depositId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\ConfirmPaymentRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `paid_at`: `['required', 'date', 'before_or_equal:today']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `payment_method`: `['nullable', 'string', 'max:4']`
    - `payment_account`: `['nullable', 'string', 'in:bank,cash']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DownPayments\Http\Resources\DepositResource`
  - `id`: `(string) $this->id`
  - `chain_id`: `(string) $this->chain_id`
  - `installment_id`: `$this->installment_id`
  - `deposit_type`: `$this->deposit_type`
  - `receipt_number`: `$this->receipt_number`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `payment_date`: `$this->payment_date?->toDateString()`
  - `amount`: `(string) $this->amount`
  - `currency`: `$this->currency`
  - `vat_exemption_code`: `$this->vat_exemption_code`
  - `marca_da_bollo_applied`: `(bool) $this->marca_da_bollo_applied`
  - `marca_da_bollo_amount`: `(string) $this->marca_da_bollo_amount`
  - `payment_account`: `$this->payment_account`
  - `status`: `$this->status`
  - `converted_invoice_id`: `$this->converted_invoice_id`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `resolution_journal_entry_id`: `$this->resolution_journal_entry_id`
  - `resolution`: `$this->resolution`
  - `resolved_at`: `$this->resolved_at?->toDateString()`
  - `penalty_amount`: `(string) $this->penalty_amount`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deposits->confirmPayment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/deposits/{depositId}/preview-resolution`

- **Route Name**: `down-payments.deposits.preview`
- **Action**: `Modules\DownPayments\Http\Controllers\DepositController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `depositId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\ResolveDepositRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `resolution`: `['required', Rule::enum(DepositResolution::class)]`
    - `date`: `['nullable', 'date']`
    - `refund_mode`: `['nullable', 'string', 'in:single,double', 'required_if:resolution,refund']`
    - `payment_account`: `['nullable', 'string', 'in:bank,cash']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->deposits->preview($chain, $this->deposit($chain, $depositId), DepositResolution::from($data['resolution']), ($data['refund_mode'] ?? 'single') === 'double'), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deposits->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/deposits/{depositId}/resolve`

- **Route Name**: `down-payments.deposits.resolve`
- **Action**: `Modules\DownPayments\Http\Controllers\DepositController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `depositId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\ResolveDepositRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `resolution`: `['required', Rule::enum(DepositResolution::class)]`
    - `date`: `['nullable', 'date']`
    - `refund_mode`: `['nullable', 'string', 'in:single,double', 'required_if:resolution,refund']`
    - `payment_account`: `['nullable', 'string', 'in:bank,cash']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->reader->detail($chain->refresh()), $this->message('deposit_resolved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->deposits->resolve()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/generate-final-settlement`

- **Route Name**: `down-payments.final-settlement.generate`
- **Action**: `Modules\DownPayments\Http\Controllers\SettlementController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\FinalSettlementRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `document_type`: `['nullable', 'string', 'in:TD01,TD24']`
    - `payment_method`: `['nullable', 'string', 'max:4']`
    - `impute_deposit_ids`: `['nullable', 'array', 'max:50']`
    - `impute_deposit_ids.*`: `['uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['invoice_id' => (string) $invoice->id, 'invoice_number' => (string) $invoice->invoice_number, 'chain' => $this->reader->detail($chain->refresh())], $this->message('settled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settlement->generate()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/installments/{installmentId}/emit`

- **Route Name**: `down-payments.installments.emit`
- **Action**: `Modules\DownPayments\Http\Controllers\DownPaymentChainController@emit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `installmentId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\EmitInstallmentRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `date`: `['nullable', 'date']`
    - `due_date`: `['nullable', 'date']`
    - `payment_date`: `['nullable', 'date']`
    - `payment_account`: `['nullable', 'string', 'in:bank,cash']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse([...$result, 'chain' => $this->reader->detail($chain->refresh())], $this->message('emitted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->chains->emit()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/links/{linkId}/credit-note`

- **Route Name**: `down-payments.credit-note`
- **Action**: `Modules\DownPayments\Http\Controllers\SettlementController@creditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\AdvanceCreditNoteRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `mode`: `['required', 'string', 'in:' . AdvanceCreditNoteService::MODE_TOTAL . ',' . AdvanceCreditNoteService::MODE_AMOUNT . ',' . AdvanceCreditNoteService::MODE_LINES]`
    - `amount`: `['nullable', 'required_if:mode,amount', 'numeric', 'decimal:0,2', 'gt:0']`
    - `lines`: `['nullable', 'required_if:mode,lines', 'array', 'min:1', 'max:20']`
    - `lines.*.vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `lines.*.net`: `['required', 'numeric', 'decimal:0,2', 'gt:0']`
    - `date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['credit_note_id' => $credit->document_id, 'credit_note_number' => $credit->document_number, 'chain' => $this->reader->detail($chain->refresh())], $this->message('credit_note_issued'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->creditNotes->issue()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/links/{linkId}/credit-note/preview`

- **Route Name**: `down-payments.credit-note.preview`
- **Action**: `Modules\DownPayments\Http\Controllers\SettlementController@previewCreditNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\AdvanceCreditNoteRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `mode`: `['required', 'string', 'in:' . AdvanceCreditNoteService::MODE_TOTAL . ',' . AdvanceCreditNoteService::MODE_AMOUNT . ',' . AdvanceCreditNoteService::MODE_LINES]`
    - `amount`: `['nullable', 'required_if:mode,amount', 'numeric', 'decimal:0,2', 'gt:0']`
    - `lines`: `['nullable', 'required_if:mode,lines', 'array', 'min:1', 'max:20']`
    - `lines.*.vat_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `lines.*.net`: `['required', 'numeric', 'decimal:0,2', 'gt:0']`
    - `date`: `['nullable', 'date']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->creditNotes->preview($chain, $this->link($chain, $linkId), $request->validated()), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->creditNotes->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/preview-final-settlement`

- **Route Name**: `down-payments.final-settlement.preview`
- **Action**: `Modules\DownPayments\Http\Controllers\SettlementController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->settlement->preview($chain), $this->message('previewed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->settlement->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/down-payment-chains/{id}/proforma/{linkId}/confirm-payment`

- **Route Name**: `down-payments.proforma.confirm-payment`
- **Action**: `Modules\DownPayments\Http\Controllers\SettlementController@confirmProforma`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:down_payments`

#### Parametri di Route e Query String
- **Route Params**: `id`, `linkId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DownPayments\Http\Requests\ConfirmPaymentRequest`
  - `authorize()`: `return true;
// Authorization is enforced by the policy in the controller`
  - **Regole**:
    - `paid_at`: `['required', 'date', 'before_or_equal:today']`
    - `reference`: `['nullable', 'string', 'max:100']`
    - `payment_method`: `['nullable', 'string', 'max:4']`
    - `payment_account`: `['nullable', 'string', 'in:bank,cash']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->reader->detail($chain->refresh()), $this->message('proforma_converted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->advances->convertProforma()`, `$this->reader->detail()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

