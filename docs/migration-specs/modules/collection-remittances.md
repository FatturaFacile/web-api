# Modulo: COLLECTION REMITTANCES

Totale endpoint: **29**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/collection-remittances/credit-lines` | `collections.credit-lines.index` | `Modules\CollectionRemittances\Http\Controllers\CreditLineController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/credit-lines` | `collections.credit-lines.store` | `Modules\CollectionRemittances\Http\Controllers\CreditLineController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/credit-lines/dashboard` | `collections.credit-lines.dashboard` | `Modules\CollectionRemittances\Http\Controllers\CreditLineController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `PUT` | `/api/v1/collection-remittances/credit-lines/{id}` | `collections.credit-lines.update` | `Modules\CollectionRemittances\Http\Controllers\CreditLineController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/dictionary` | `collections.dictionary` | `Modules\CollectionRemittances\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/eligible-installments` | `collections.eligible` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@eligible` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/mandates` | `collections.mandates.index` | `Modules\CollectionRemittances\Http\Controllers\MandateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/mandates` | `collections.mandates.store` | `Modules\CollectionRemittances\Http\Controllers\MandateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/mandates/{id}` | `collections.mandates.show` | `Modules\CollectionRemittances\Http\Controllers\MandateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `PUT` | `/api/v1/collection-remittances/mandates/{id}` | `collections.mandates.update` | `Modules\CollectionRemittances\Http\Controllers\MandateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/mandates/{id}/activate` | `collections.mandates.activate` | `Modules\CollectionRemittances\Http\Controllers\MandateController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/mandates/{id}/document` | `collections.mandates.document` | `Modules\CollectionRemittances\Http\Controllers\MandateController@document` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/mandates/{id}/pdf` | `collections.mandates.pdf` | `Modules\CollectionRemittances\Http\Controllers\MandateController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/mandates/{id}/revoke` | `collections.mandates.revoke` | `Modules\CollectionRemittances\Http\Controllers\MandateController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/mandates/{id}/suspend` | `collections.mandates.suspend` | `Modules\CollectionRemittances\Http\Controllers\MandateController@suspend` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/penalty-notes/{id}/issue` | `collections.penalty-notes.issue` | `Modules\CollectionRemittances\Http\Controllers\UnpaidController@issueNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/penalty-notes/{id}/mark-paid` | `collections.penalty-notes.paid` | `Modules\CollectionRemittances\Http\Controllers\UnpaidController@payNote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittance-items/{id}/recall` | `collections.items.recall` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@recall` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/remittances` | `collections.remittances.index` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances` | `collections.remittances.store` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances/advance-factoring` | `collections.remittances.financing` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@storeFinancing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances/settle-matured` | `collections.remittances.settle` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@settleMatured` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances/simulate` | `collections.remittances.simulate` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/remittances/{id}` | `collections.remittances.show` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/remittances/{id}/download` | `collections.remittances.download` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances/{id}/generate-file` | `collections.remittances.generate` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@generateFile` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/remittances/{id}/submit` | `collections.remittances.submit` | `Modules\CollectionRemittances\Http\Controllers\RemittanceController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `GET|HEAD` | `/api/v1/collection-remittances/unpaids/dashboard` | `collections.unpaids.dashboard` | `Modules\CollectionRemittances\Http\Controllers\UnpaidController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |
| `POST` | `/api/v1/collection-remittances/unpaids/process` | `collections.unpaids.process` | `Modules\CollectionRemittances\Http\Controllers\UnpaidController@process` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/collection-remittances/credit-lines`

- **Route Name**: `collections.credit-lines.index`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\CreditLineController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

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
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/credit-lines`

- **Route Name**: `collections.credit-lines.store`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\CreditLineController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\SaveCreditLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_bank_account_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->inTenant('bank_accounts')]`
    - `facility_type`: `[$this->isMethod('POST') ? 'required' : 'prohibited', Rule::enum(CreditFacilityType::class)]`
    - `granted_limit_amount`: `[$required, 'numeric', 'min:0', 'max:9999999999']`
    - `interest_rate_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `commission_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `advance_percentage`: `['nullable', 'numeric', 'min:1', 'max:100']`
    - `currency`: `[$required, Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\CreditLineResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `facility_type`: `$this->facility_type->value`
  - `granted_limit_amount`: `(string) $this->granted_limit_amount`
  - `utilized_amount`: `(string) $this->utilized_amount`
  - `available_amount`: `(string) $this->available_amount`
  - `utilization_percentage`: `$percentage`
  - `traffic_light`: `TrafficLight::forPercentage($percentage)->value`
  - `interest_rate_percentage`: `(string) $this->interest_rate_percentage`
  - `commission_fee_amount`: `(string) $this->commission_fee_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/credit-lines/dashboard`

- **Route Name**: `collections.credit-lines.dashboard`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\CreditLineController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `bank_account_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query($request->query('bank_account_id') === null ? null : (string) $request->query('bank_account_id')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/collection-remittances/credit-lines/{id}`

- **Route Name**: `collections.credit-lines.update`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\CreditLineController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\SaveCreditLineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_bank_account_id`: `[$this->isMethod('POST') ? 'required' : 'prohibited', 'uuid', $this->inTenant('bank_accounts')]`
    - `facility_type`: `[$this->isMethod('POST') ? 'required' : 'prohibited', Rule::enum(CreditFacilityType::class)]`
    - `granted_limit_amount`: `[$required, 'numeric', 'min:0', 'max:9999999999']`
    - `interest_rate_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `commission_fee_amount`: `['nullable', 'numeric', 'min:0']`
    - `advance_percentage`: `['nullable', 'numeric', 'min:1', 'max:100']`
    - `currency`: `[$required, Rule::in(['EUR', 'CHF'])]`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\CreditLineResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `facility_type`: `$this->facility_type->value`
  - `granted_limit_amount`: `(string) $this->granted_limit_amount`
  - `utilized_amount`: `(string) $this->utilized_amount`
  - `available_amount`: `(string) $this->available_amount`
  - `utilization_percentage`: `$percentage`
  - `traffic_light`: `TrafficLight::forPercentage($percentage)->value`
  - `interest_rate_percentage`: `(string) $this->interest_rate_percentage`
  - `commission_fee_amount`: `(string) $this->commission_fee_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `currency`: `$this->currency`
  - `valid_from`: `$this->valid_from?->toDateString()`
  - `valid_to`: `$this->valid_to?->toDateString()`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/dictionary`

- **Route Name**: `collections.dictionary`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['country' => $country, 'batch_types' => array_map(static fn(BatchType $type): string => $type->value, $resolver->typesFor($country)), 'scheme_types' => SchemeType::values(), 'sequence_types' => MandateSequenceType::values(), 'mandate_statuses' => MandateStatus::values(), 'facility_types' => CreditFacilityType::values(), 'accounting_modes' => AccountingMode::values(), 'batch_statuses' => BatchStatus::values(), 'item_statuses' => ItemStatus::values(), 'return_types' => ReturnType::values(), 'r_transactions' => RTransaction::values(), 'risk_statuses' => RiskStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/eligible-installments`

- **Route Name**: `collections.eligible`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@eligible`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query($request->query()), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/mandates`

- **Route Name**: `collections.mandates.index`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/mandates`

- **Route Name**: `collections.mandates.store`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\SaveMandateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `company_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `scheme_type`: `[$required, Rule::enum(SchemeType::class)]`
    - `unique_mandate_reference`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:35', Rule::unique('direct_debit_mandates', 'unique_mandate_reference')->where('tenant_id', $this->tenantId())]`
    - `creditor_identifier`: `[$required, 'string', 'max:35']`
    - `debtor_iban`: `[$required, 'string', 'max:42']`
    - `debtor_bic`: `['nullable', 'string', 'max:11']`
    - `debtor_name`: `[$required, 'string', 'max:140']`
    - `debtor_address`: `['nullable', 'string', 'max:500']`
    - `sequence_type`: `['nullable', Rule::enum(MandateSequenceType::class)]`
    - `signed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `esr_qrr_reference_prefix`: `['nullable', 'string', 'max:20', 'regex:/^\d*$/']`
    - `bank_mandate_registered`: `['nullable', 'boolean']`
    - `debtor_is_business`: `['nullable', 'boolean']`
    - `ebill_direct_debit_active`: `['nullable', 'boolean']`
    - `ebill_transition_status`: `['nullable', Rule::in(['PLANNED', 'IN_PROGRESS', 'COMPLETED'])]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/mandates/{id}`

- **Route Name**: `collections.mandates.show`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/collection-remittances/mandates/{id}`

- **Route Name**: `collections.mandates.update`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\SaveMandateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `customer_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `company_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `scheme_type`: `[$required, Rule::enum(SchemeType::class)]`
    - `unique_mandate_reference`: `[$this->isMethod('POST') ? 'nullable' : 'prohibited', 'string', 'max:35', Rule::unique('direct_debit_mandates', 'unique_mandate_reference')->where('tenant_id', $this->tenantId())]`
    - `creditor_identifier`: `[$required, 'string', 'max:35']`
    - `debtor_iban`: `[$required, 'string', 'max:42']`
    - `debtor_bic`: `['nullable', 'string', 'max:11']`
    - `debtor_name`: `[$required, 'string', 'max:140']`
    - `debtor_address`: `['nullable', 'string', 'max:500']`
    - `sequence_type`: `['nullable', Rule::enum(MandateSequenceType::class)]`
    - `signed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `esr_qrr_reference_prefix`: `['nullable', 'string', 'max:20', 'regex:/^\d*$/']`
    - `bank_mandate_registered`: `['nullable', 'boolean']`
    - `debtor_is_business`: `['nullable', 'boolean']`
    - `ebill_direct_debit_active`: `['nullable', 'boolean']`
    - `ebill_transition_status`: `['nullable', Rule::in(['PLANNED', 'IN_PROGRESS', 'COMPLETED'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/mandates/{id}/activate`

- **Route Name**: `collections.mandates.activate`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/mandates/{id}/document`

- **Route Name**: `collections.mandates.document`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@document`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\UploadMandateDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document`: `['required', 'file', 'mimes:pdf,png,jpg,jpeg', 'max:10240']`
    - `signed_at`: `['nullable', 'date_format:Y-m-d', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/mandates/{id}/pdf`

- **Route Name**: `collections.mandates.pdf`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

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

### `POST /api/v1/collection-remittances/mandates/{id}/revoke`

- **Route Name**: `collections.mandates.revoke`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\RevokeMandateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/mandates/{id}/suspend`

- **Route Name**: `collections.mandates.suspend`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\MandateController@suspend`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\MandateResource`
  - `id`: `$this->id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `scheme_type`: `$this->scheme_type->value`
  - `unique_mandate_reference`: `$this->unique_mandate_reference`
  - `creditor_identifier`: `$this->creditor_identifier`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_bic`: `$this->debtor_bic`
  - `debtor_name`: `$this->debtor_name`
  - `debtor_address`: `$this->debtor_address`
  - `sequence_type`: `$this->sequence_type->value`
  - `status`: `$this->status->value`
  - `signed_at`: `$this->signed_at?->toDateString()`
  - `has_signed_document`: `$this->signed_mandate_document_path !== null`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `revocation_reason`: `$this->revocation_reason`
  - `last_collection_date`: `$this->last_collection_date?->toDateString()`
  - `esr_qrr_reference_prefix`: `$this->esr_qrr_reference_prefix`
  - `bank_mandate_registered`: `$this->bank_mandate_registered`
  - `debtor_is_business`: `$this->debtor_is_business`
  - `ebill_direct_debit_active`: `$this->ebill_direct_debit_active`
  - `ebill_transition_status`: `$this->ebill_transition_status`
  - `is_collectable`: `$this->isCollectable()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/penalty-notes/{id}/issue`

- **Route Name**: `collections.penalty-notes.issue`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\UnpaidController@issueNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->note($notes->issue($id, $this->userId())), $this->message('penalty_note_issued'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/penalty-notes/{id}/mark-paid`

- **Route Name**: `collections.penalty-notes.paid`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\UnpaidController@payNote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->note($notes->markPaid($id, $this->userId())), $this->message('penalty_note_paid'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittance-items/{id}/recall`

- **Route Name**: `collections.items.recall`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@recall`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`
  - `id`: `$this->id`
  - `batch_id`: `$this->batch_id`
  - `installment_id`: `$this->installment_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `mandate_id`: `$this->mandate_id`
  - `mandate_reference`: `$this->mandate_reference`
  - `sequence_type`: `$this->sequence_type?->value`
  - `amount`: `(string) $this->amount`
  - `advance_amount`: `(string) $this->advance_amount`
  - `due_date`: `$this->due_date->toDateString()`
  - `debtor_iban`: `$this->debtor_iban`
  - `debtor_abi`: `$this->debtor_abi`
  - `debtor_cab`: `$this->debtor_cab`
  - `qrr_reference`: `$this->qrr_reference`
  - `end_to_end_id`: `$this->end_to_end_id`
  - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
  - `status`: `$this->status->value`
  - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
  - `settled_at`: `$this->settled_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/remittances`

- **Route Name**: `collections.remittances.index`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittances`

- **Route Name**: `collections.remittances.store`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\StoreRemittanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `batch_type`: `['required', Rule::enum(BatchType::class)]`
    - `accounting_mode`: `['nullable', Rule::enum(AccountingMode::class)]`
    - `installment_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `installment_ids.*`: `['uuid', 'distinct']`
    - `remittance_date`: `['required', 'date_format:Y-m-d']`
    - `execution_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:remittance_date']`
    - `advance_percentage`: `['nullable', 'numeric', 'min:1', 'max:100']`
    - `bank_credit_line_id`: `['nullable', 'uuid', $this->inTenant('bank_credit_lines')]`
    - `grace_days`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `pain008_version`: `['nullable', Rule::in(['001.02', '001.08'])]`
    - `sia_code`: `['nullable', 'string', 'size:5', 'regex:/^[A-Z0-9]{5}$/']`
    - `factor_name`: `['nullable', 'string', 'max:140']`
    - `factor_iban`: `['nullable', 'string', 'max:34']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank_name`: `$this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null`
  - `bank_credit_line_id`: `$this->bank_credit_line_id`
  - `batch_number`: `$this->batch_number`
  - `remittance_date`: `$this->remittance_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `batch_type`: `$this->batch_type->value`
  - `accounting_mode`: `$this->accounting_mode->value`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `advance_amount`: `(string) $this->advance_amount`
  - `credit_line_limit_used`: `(string) $this->credit_line_limit_used`
  - `accrued_interest_estimate`: `(string) $this->accrued_interest_estimate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `grace_days`: `$this->grace_days`
  - `items_count`: `$this->whenCounted('items')`
  - `has_file`: `$this->generated_file_path !== null`
  - `file_name`: `$this->generated_file_name`
  - `files`: `['main' => $this->generated_file_path !== null, 'assifact' => $this->assifact_xml_file_path !== null, 'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null, 'cession_bordereau' => $this->cession_bordereau_path !== null]`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `items`: `RemittanceItemResource::collection($this->whenLoaded('items'))`
  - `unpaid_returns`: `UnpaidReturnResource::collection($this->whenLoaded('unpaids'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`**:
    - `id`: `$this->id`
    - `batch_id`: `$this->batch_id`
    - `installment_id`: `$this->installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `mandate_id`: `$this->mandate_id`
    - `mandate_reference`: `$this->mandate_reference`
    - `sequence_type`: `$this->sequence_type?->value`
    - `amount`: `(string) $this->amount`
    - `advance_amount`: `(string) $this->advance_amount`
    - `due_date`: `$this->due_date->toDateString()`
    - `debtor_iban`: `$this->debtor_iban`
    - `debtor_abi`: `$this->debtor_abi`
    - `debtor_cab`: `$this->debtor_cab`
    - `qrr_reference`: `$this->qrr_reference`
    - `end_to_end_id`: `$this->end_to_end_id`
    - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
    - `status`: `$this->status->value`
    - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
    - `settled_at`: `$this->settled_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`**:
    - `id`: `$this->id`
    - `remittance_batch_id`: `$this->remittance_batch_id`
    - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
    - `remittance_item_id`: `$this->remittance_item_id`
    - `original_installment_id`: `$this->original_installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `return_type`: `$this->return_type->value`
    - `r_transaction`: `$this->r_transaction?->value`
    - `return_reason_code_iso`: `$this->return_reason_code_iso`
    - `return_reason_source`: `$this->return_reason_source`
    - `return_date`: `$this->return_date->toDateString()`
    - `original_amount`: `(string) $this->original_amount`
    - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
    - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
    - `reopened_installment_id`: `$this->reopened_installment_id`
    - `reopened_due_date`: `$reopened?->due_date->toDateString()`
    - `reopened_status`: `$reopened?->status`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `penalty_debit_note_number`: `$note?->note_number`
    - `penalty_debit_note_status`: `$note?->status`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `input_channel`: `$this->input_channel`
    - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittances/advance-factoring`

- **Route Name**: `collections.remittances.financing`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@storeFinancing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\StoreFinancingBatchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `batch_type`: `['required', Rule::in([BatchType::INVOICE_ADVANCE_SBF->value, BatchType::FACTORING_PRO_SOLUTO->value, BatchType::FACTORING_PRO_SOLVENDO->value])]`
    - `installment_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `installment_ids.*`: `['uuid', 'distinct']`
    - `remittance_date`: `['required', 'date_format:Y-m-d']`
    - `execution_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:remittance_date']`
    - `advance_percentage`: `['nullable', 'numeric', 'min:1', 'max:100']`
    - `bank_credit_line_id`: `['nullable', 'uuid', $this->inTenant('bank_credit_lines')]`
    - `factor_name`: `['nullable', 'string', 'max:140', 'required_if:batch_type,FACTORING_PRO_SOLUTO,FACTORING_PRO_SOLVENDO']`
    - `factor_iban`: `['nullable', 'string', 'max:34']`
    - `grace_days`: `['nullable', 'integer', 'min:0', 'max:60']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank_name`: `$this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null`
  - `bank_credit_line_id`: `$this->bank_credit_line_id`
  - `batch_number`: `$this->batch_number`
  - `remittance_date`: `$this->remittance_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `batch_type`: `$this->batch_type->value`
  - `accounting_mode`: `$this->accounting_mode->value`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `advance_amount`: `(string) $this->advance_amount`
  - `credit_line_limit_used`: `(string) $this->credit_line_limit_used`
  - `accrued_interest_estimate`: `(string) $this->accrued_interest_estimate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `grace_days`: `$this->grace_days`
  - `items_count`: `$this->whenCounted('items')`
  - `has_file`: `$this->generated_file_path !== null`
  - `file_name`: `$this->generated_file_name`
  - `files`: `['main' => $this->generated_file_path !== null, 'assifact' => $this->assifact_xml_file_path !== null, 'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null, 'cession_bordereau' => $this->cession_bordereau_path !== null]`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `items`: `RemittanceItemResource::collection($this->whenLoaded('items'))`
  - `unpaid_returns`: `UnpaidReturnResource::collection($this->whenLoaded('unpaids'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`**:
    - `id`: `$this->id`
    - `batch_id`: `$this->batch_id`
    - `installment_id`: `$this->installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `mandate_id`: `$this->mandate_id`
    - `mandate_reference`: `$this->mandate_reference`
    - `sequence_type`: `$this->sequence_type?->value`
    - `amount`: `(string) $this->amount`
    - `advance_amount`: `(string) $this->advance_amount`
    - `due_date`: `$this->due_date->toDateString()`
    - `debtor_iban`: `$this->debtor_iban`
    - `debtor_abi`: `$this->debtor_abi`
    - `debtor_cab`: `$this->debtor_cab`
    - `qrr_reference`: `$this->qrr_reference`
    - `end_to_end_id`: `$this->end_to_end_id`
    - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
    - `status`: `$this->status->value`
    - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
    - `settled_at`: `$this->settled_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`**:
    - `id`: `$this->id`
    - `remittance_batch_id`: `$this->remittance_batch_id`
    - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
    - `remittance_item_id`: `$this->remittance_item_id`
    - `original_installment_id`: `$this->original_installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `return_type`: `$this->return_type->value`
    - `r_transaction`: `$this->r_transaction?->value`
    - `return_reason_code_iso`: `$this->return_reason_code_iso`
    - `return_reason_source`: `$this->return_reason_source`
    - `return_date`: `$this->return_date->toDateString()`
    - `original_amount`: `(string) $this->original_amount`
    - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
    - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
    - `reopened_installment_id`: `$this->reopened_installment_id`
    - `reopened_due_date`: `$reopened?->due_date->toDateString()`
    - `reopened_status`: `$reopened?->status`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `penalty_debit_note_number`: `$note?->note_number`
    - `penalty_debit_note_status`: `$note?->status`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `input_channel`: `$this->input_channel`
    - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittances/settle-matured`

- **Route Name**: `collections.remittances.settle`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@settleMatured`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\SettleMaturedRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `batch_id`: `['nullable', 'uuid', $this->inTenant('collection_remittance_batches')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($summary, $this->message('settled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittances/simulate`

- **Route Name**: `collections.remittances.simulate`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\StoreRemittanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `company_bank_account_id`: `['required', 'uuid', $this->inTenant('bank_accounts')]`
    - `batch_type`: `['required', Rule::enum(BatchType::class)]`
    - `accounting_mode`: `['nullable', Rule::enum(AccountingMode::class)]`
    - `installment_ids`: `['required', 'array', 'min:1', 'max:500']`
    - `installment_ids.*`: `['uuid', 'distinct']`
    - `remittance_date`: `['required', 'date_format:Y-m-d']`
    - `execution_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:remittance_date']`
    - `advance_percentage`: `['nullable', 'numeric', 'min:1', 'max:100']`
    - `bank_credit_line_id`: `['nullable', 'uuid', $this->inTenant('bank_credit_lines')]`
    - `grace_days`: `['nullable', 'integer', 'min:0', 'max:60']`
    - `pain008_version`: `['nullable', Rule::in(['001.02', '001.08'])]`
    - `sia_code`: `['nullable', 'string', 'size:5', 'regex:/^[A-Z0-9]{5}$/']`
    - `factor_name`: `['nullable', 'string', 'max:140']`
    - `factor_iban`: `['nullable', 'string', 'max:34']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($planner->simulate($request->toCommand($this->userId())), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/remittances/{id}`

- **Route Name**: `collections.remittances.show`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank_name`: `$this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null`
  - `bank_credit_line_id`: `$this->bank_credit_line_id`
  - `batch_number`: `$this->batch_number`
  - `remittance_date`: `$this->remittance_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `batch_type`: `$this->batch_type->value`
  - `accounting_mode`: `$this->accounting_mode->value`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `advance_amount`: `(string) $this->advance_amount`
  - `credit_line_limit_used`: `(string) $this->credit_line_limit_used`
  - `accrued_interest_estimate`: `(string) $this->accrued_interest_estimate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `grace_days`: `$this->grace_days`
  - `items_count`: `$this->whenCounted('items')`
  - `has_file`: `$this->generated_file_path !== null`
  - `file_name`: `$this->generated_file_name`
  - `files`: `['main' => $this->generated_file_path !== null, 'assifact' => $this->assifact_xml_file_path !== null, 'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null, 'cession_bordereau' => $this->cession_bordereau_path !== null]`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `items`: `RemittanceItemResource::collection($this->whenLoaded('items'))`
  - `unpaid_returns`: `UnpaidReturnResource::collection($this->whenLoaded('unpaids'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`**:
    - `id`: `$this->id`
    - `batch_id`: `$this->batch_id`
    - `installment_id`: `$this->installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `mandate_id`: `$this->mandate_id`
    - `mandate_reference`: `$this->mandate_reference`
    - `sequence_type`: `$this->sequence_type?->value`
    - `amount`: `(string) $this->amount`
    - `advance_amount`: `(string) $this->advance_amount`
    - `due_date`: `$this->due_date->toDateString()`
    - `debtor_iban`: `$this->debtor_iban`
    - `debtor_abi`: `$this->debtor_abi`
    - `debtor_cab`: `$this->debtor_cab`
    - `qrr_reference`: `$this->qrr_reference`
    - `end_to_end_id`: `$this->end_to_end_id`
    - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
    - `status`: `$this->status->value`
    - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
    - `settled_at`: `$this->settled_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`**:
    - `id`: `$this->id`
    - `remittance_batch_id`: `$this->remittance_batch_id`
    - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
    - `remittance_item_id`: `$this->remittance_item_id`
    - `original_installment_id`: `$this->original_installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `return_type`: `$this->return_type->value`
    - `r_transaction`: `$this->r_transaction?->value`
    - `return_reason_code_iso`: `$this->return_reason_code_iso`
    - `return_reason_source`: `$this->return_reason_source`
    - `return_date`: `$this->return_date->toDateString()`
    - `original_amount`: `(string) $this->original_amount`
    - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
    - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
    - `reopened_installment_id`: `$this->reopened_installment_id`
    - `reopened_due_date`: `$reopened?->due_date->toDateString()`
    - `reopened_status`: `$reopened?->status`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `penalty_debit_note_number`: `$note?->note_number`
    - `penalty_debit_note_status`: `$note?->status`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `input_channel`: `$this->input_channel`
    - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/remittances/{id}/download`

- **Route Name**: `collections.remittances.download`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `kind` (default: `'main'`)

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

### `POST /api/v1/collection-remittances/remittances/{id}/generate-file`

- **Route Name**: `collections.remittances.generate`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@generateFile`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank_name`: `$this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null`
  - `bank_credit_line_id`: `$this->bank_credit_line_id`
  - `batch_number`: `$this->batch_number`
  - `remittance_date`: `$this->remittance_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `batch_type`: `$this->batch_type->value`
  - `accounting_mode`: `$this->accounting_mode->value`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `advance_amount`: `(string) $this->advance_amount`
  - `credit_line_limit_used`: `(string) $this->credit_line_limit_used`
  - `accrued_interest_estimate`: `(string) $this->accrued_interest_estimate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `grace_days`: `$this->grace_days`
  - `items_count`: `$this->whenCounted('items')`
  - `has_file`: `$this->generated_file_path !== null`
  - `file_name`: `$this->generated_file_name`
  - `files`: `['main' => $this->generated_file_path !== null, 'assifact' => $this->assifact_xml_file_path !== null, 'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null, 'cession_bordereau' => $this->cession_bordereau_path !== null]`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `items`: `RemittanceItemResource::collection($this->whenLoaded('items'))`
  - `unpaid_returns`: `UnpaidReturnResource::collection($this->whenLoaded('unpaids'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`**:
    - `id`: `$this->id`
    - `batch_id`: `$this->batch_id`
    - `installment_id`: `$this->installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `mandate_id`: `$this->mandate_id`
    - `mandate_reference`: `$this->mandate_reference`
    - `sequence_type`: `$this->sequence_type?->value`
    - `amount`: `(string) $this->amount`
    - `advance_amount`: `(string) $this->advance_amount`
    - `due_date`: `$this->due_date->toDateString()`
    - `debtor_iban`: `$this->debtor_iban`
    - `debtor_abi`: `$this->debtor_abi`
    - `debtor_cab`: `$this->debtor_cab`
    - `qrr_reference`: `$this->qrr_reference`
    - `end_to_end_id`: `$this->end_to_end_id`
    - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
    - `status`: `$this->status->value`
    - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
    - `settled_at`: `$this->settled_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`**:
    - `id`: `$this->id`
    - `remittance_batch_id`: `$this->remittance_batch_id`
    - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
    - `remittance_item_id`: `$this->remittance_item_id`
    - `original_installment_id`: `$this->original_installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `return_type`: `$this->return_type->value`
    - `r_transaction`: `$this->r_transaction?->value`
    - `return_reason_code_iso`: `$this->return_reason_code_iso`
    - `return_reason_source`: `$this->return_reason_source`
    - `return_date`: `$this->return_date->toDateString()`
    - `original_amount`: `(string) $this->original_amount`
    - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
    - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
    - `reopened_installment_id`: `$this->reopened_installment_id`
    - `reopened_due_date`: `$reopened?->due_date->toDateString()`
    - `reopened_status`: `$reopened?->status`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `penalty_debit_note_number`: `$note?->note_number`
    - `penalty_debit_note_status`: `$note?->status`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `input_channel`: `$this->input_channel`
    - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/remittances/{id}/submit`

- **Route Name**: `collections.remittances.submit`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\RemittanceController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\RemittanceBatchResource`
  - `id`: `$this->id`
  - `company_bank_account_id`: `$this->company_bank_account_id`
  - `bank_name`: `$this->relationLoaded('bankAccount') ? $this->bankAccount?->bank_name : null`
  - `bank_credit_line_id`: `$this->bank_credit_line_id`
  - `batch_number`: `$this->batch_number`
  - `remittance_date`: `$this->remittance_date->toDateString()`
  - `execution_date`: `$this->execution_date->toDateString()`
  - `batch_type`: `$this->batch_type->value`
  - `accounting_mode`: `$this->accounting_mode->value`
  - `status`: `$this->status->value`
  - `currency`: `$this->currency`
  - `total_amount`: `(string) $this->total_amount`
  - `advance_percentage`: `(string) $this->advance_percentage`
  - `advance_amount`: `(string) $this->advance_amount`
  - `credit_line_limit_used`: `(string) $this->credit_line_limit_used`
  - `accrued_interest_estimate`: `(string) $this->accrued_interest_estimate`
  - `commission_amount`: `(string) $this->commission_amount`
  - `grace_days`: `$this->grace_days`
  - `items_count`: `$this->whenCounted('items')`
  - `has_file`: `$this->generated_file_path !== null`
  - `file_name`: `$this->generated_file_name`
  - `files`: `['main' => $this->generated_file_path !== null, 'assifact' => $this->assifact_xml_file_path !== null, 'fatturapa_cession' => $this->fatturapa_cession_xml_path !== null, 'cession_bordereau' => $this->cession_bordereau_path !== null]`
  - `presentation_journal_entry_id`: `$this->presentation_journal_entry_id`
  - `items`: `RemittanceItemResource::collection($this->whenLoaded('items'))`
  - `unpaid_returns`: `UnpaidReturnResource::collection($this->whenLoaded('unpaids'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\RemittanceItemResource`**:
    - `id`: `$this->id`
    - `batch_id`: `$this->batch_id`
    - `installment_id`: `$this->installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `mandate_id`: `$this->mandate_id`
    - `mandate_reference`: `$this->mandate_reference`
    - `sequence_type`: `$this->sequence_type?->value`
    - `amount`: `(string) $this->amount`
    - `advance_amount`: `(string) $this->advance_amount`
    - `due_date`: `$this->due_date->toDateString()`
    - `debtor_iban`: `$this->debtor_iban`
    - `debtor_abi`: `$this->debtor_abi`
    - `debtor_cab`: `$this->debtor_cab`
    - `qrr_reference`: `$this->qrr_reference`
    - `end_to_end_id`: `$this->end_to_end_id`
    - `refund_window_ends_at`: `$this->refund_window_ends_at?->toDateString()`
    - `status`: `$this->status->value`
    - `settlement_journal_entry_id`: `$this->settlement_journal_entry_id`
    - `settled_at`: `$this->settled_at?->toIso8601String()`
  - **Nested Resource `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`**:
    - `id`: `$this->id`
    - `remittance_batch_id`: `$this->remittance_batch_id`
    - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
    - `remittance_item_id`: `$this->remittance_item_id`
    - `original_installment_id`: `$this->original_installment_id`
    - `customer_id`: `$this->customer_id`
    - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
    - `return_type`: `$this->return_type->value`
    - `r_transaction`: `$this->r_transaction?->value`
    - `return_reason_code_iso`: `$this->return_reason_code_iso`
    - `return_reason_source`: `$this->return_reason_source`
    - `return_date`: `$this->return_date->toDateString()`
    - `original_amount`: `(string) $this->original_amount`
    - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
    - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
    - `reopened_installment_id`: `$this->reopened_installment_id`
    - `reopened_due_date`: `$reopened?->due_date->toDateString()`
    - `reopened_status`: `$reopened?->status`
    - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
    - `penalty_debit_note_number`: `$note?->note_number`
    - `penalty_debit_note_status`: `$note?->status`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `input_channel`: `$this->input_channel`
    - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collection-remittances/unpaids/dashboard`

- **Route Name**: `collections.unpaids.dashboard`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\UnpaidController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`
  - `id`: `$this->id`
  - `remittance_batch_id`: `$this->remittance_batch_id`
  - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
  - `remittance_item_id`: `$this->remittance_item_id`
  - `original_installment_id`: `$this->original_installment_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `return_type`: `$this->return_type->value`
  - `r_transaction`: `$this->r_transaction?->value`
  - `return_reason_code_iso`: `$this->return_reason_code_iso`
  - `return_reason_source`: `$this->return_reason_source`
  - `return_date`: `$this->return_date->toDateString()`
  - `original_amount`: `(string) $this->original_amount`
  - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
  - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
  - `reopened_installment_id`: `$this->reopened_installment_id`
  - `reopened_due_date`: `$reopened?->due_date->toDateString()`
  - `reopened_status`: `$reopened?->status`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `penalty_debit_note_number`: `$note?->note_number`
  - `penalty_debit_note_status`: `$note?->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `input_channel`: `$this->input_channel`
  - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collection-remittances/unpaids/process`

- **Route Name**: `collections.unpaids.process`
- **Action**: `Modules\CollectionRemittances\Http\Controllers\UnpaidController@process`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collection_remittances`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollectionRemittances\Http\Requests\ProcessUnpaidReturnRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `preview`: `['nullable', 'boolean']`
    - `format`: `['nullable', Rule::in(['cbi', 'lsv', 'camt054', 'pain002']), 'required_with:file']`
    - `file`: `['nullable', 'file', 'max:10240', 'required_without:entries']`
    - `entries`: `['nullable', 'array', 'min:1', 'max:200', 'required_without:file']`
    - `entries.*.item_id`: `['nullable', 'uuid', $this->inTenant('collection_remittance_items'), 'required_without:entries.*.end_to_end_id']`
    - `entries.*.end_to_end_id`: `['nullable', 'string', 'max:35', 'required_without:entries.*.item_id']`
    - `entries.*.reason_code`: `['required_with:entries', 'string', 'max:10']`
    - `entries.*.reason_source`: `['nullable', Rule::in(['ISO', 'CBI', 'LSV'])]`
    - `entries.*.return_date`: `['nullable', 'date_format:Y-m-d']`
    - `entries.*.bank_charges`: `['nullable', 'numeric', 'min:0']`
    - `entries.*.penalty_rebill`: `['nullable', 'numeric', 'min:0']`
    - `entries.*.r_transaction`: `['nullable', Rule::enum(RTransaction::class)]`
    - `return_date`: `['nullable', 'date_format:Y-m-d']`
    - `default_bank_charges`: `['nullable', 'numeric', 'min:0']`
    - `default_penalty_rebill`: `['nullable', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CollectionRemittances\Http\Resources\UnpaidReturnResource`
  - `id`: `$this->id`
  - `remittance_batch_id`: `$this->remittance_batch_id`
  - `batch_number`: `$this->relationLoaded('batch') ? $this->batch?->batch_number : null`
  - `remittance_item_id`: `$this->remittance_item_id`
  - `original_installment_id`: `$this->original_installment_id`
  - `customer_id`: `$this->customer_id`
  - `customer_name`: `$customer === null ? null : (string) ($customer->company_name ?: trim($customer->first_name . ' ' . $customer->last_name))`
  - `return_type`: `$this->return_type->value`
  - `r_transaction`: `$this->r_transaction?->value`
  - `return_reason_code_iso`: `$this->return_reason_code_iso`
  - `return_reason_source`: `$this->return_reason_source`
  - `return_date`: `$this->return_date->toDateString()`
  - `original_amount`: `(string) $this->original_amount`
  - `bank_unpaid_charges_amount`: `(string) $this->bank_unpaid_charges_amount`
  - `customer_penalty_rebill_amount`: `(string) $this->customer_penalty_rebill_amount`
  - `reopened_installment_id`: `$this->reopened_installment_id`
  - `reopened_due_date`: `$reopened?->due_date->toDateString()`
  - `reopened_status`: `$reopened?->status`
  - `penalty_debit_note_id`: `$this->penalty_debit_note_id`
  - `penalty_debit_note_number`: `$note?->note_number`
  - `penalty_debit_note_status`: `$note?->status`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `input_channel`: `$this->input_channel`
  - `rating`: `$rating === null ? null : ['score' => $rating->score, 'unpaid_count' => $rating->unpaid_count, 'risk_status' => $rating->risk_status->value]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

