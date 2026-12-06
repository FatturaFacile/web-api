# Modulo: DEBT AND LEASING

Totale endpoint: **48**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/debt-leasing/dictionary` | `debt-leasing.dictionary` | `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantee-alerts` | `debt-leasing.alerts.index` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantee-alerts/check` | `debt-leasing.alerts.check` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantee-alerts/{id}/acknowledge` | `debt-leasing.alerts.acknowledge` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@acknowledge` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantee-commissions/forecast` | `debt-leasing.commissions.forecast` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@forecast` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantee-commissions/{id}/post` | `debt-leasing.commissions.post` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@postCommission` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantee-facilities` | `debt-leasing.facilities.index` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@facilities` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantee-facilities` | `debt-leasing.facilities.store` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@storeFacility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `PUT` | `/api/v1/debt-leasing/guarantee-facilities/{id}` | `debt-leasing.facilities.update` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@updateFacility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantees` | `debt-leasing.guarantees.index` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantees` | `debt-leasing.guarantees.store` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantees/{id}` | `debt-leasing.guarantees.show` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `PUT` | `/api/v1/debt-leasing/guarantees/{id}` | `debt-leasing.guarantees.update` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantees/{id}/call` | `debt-leasing.guarantees.call` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@call` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/guarantees/{id}/commissions` | `debt-leasing.guarantees.commissions` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@commissions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/guarantees/{id}/release` | `debt-leasing.guarantees.release` | `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@release` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/leasing` | `debt-leasing.leasing.index` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/leasing` | `debt-leasing.leasing.store` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/leasing/{id}` | `debt-leasing.leasing.show` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `PUT` | `/api/v1/debt-leasing/leasing/{id}` | `debt-leasing.leasing.update` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `DELETE` | `/api/v1/debt-leasing/leasing/{id}` | `debt-leasing.leasing.destroy` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/leasing/{id}/close` | `debt-leasing.leasing.close` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/leasing/{id}/installments/post` | `debt-leasing.leasing.post` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/leasing/{id}/installments/{number}/pay` | `debt-leasing.leasing.pay` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/leasing/{id}/maxicanone` | `debt-leasing.leasing.maxicanone` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@maxicanone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/leasing/{id}/nota-integrativa` | `debt-leasing.leasing.nota-integrativa` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@notaIntegrativa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/leasing/{id}/schedule` | `debt-leasing.leasing.schedule` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/leasing/{id}/schedule/generate` | `debt-leasing.leasing.generate` | `Modules\DebtAndLeasing\Http\Controllers\LeasingController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/loans` | `debt-leasing.loans.index` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans` | `debt-leasing.loans.store` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/loans/{id}` | `debt-leasing.loans.show` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `PUT` | `/api/v1/debt-leasing/loans/{id}` | `debt-leasing.loans.update` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `DELETE` | `/api/v1/debt-leasing/loans/{id}` | `debt-leasing.loans.destroy` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/activate` | `debt-leasing.loans.activate` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/loans/{id}/compliance` | `debt-leasing.loans.compliance` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@compliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/early-settlement` | `debt-leasing.loans.settle` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@settle` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/installments/post` | `debt-leasing.loans.post` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@post` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/installments/{number}/pay` | `debt-leasing.loans.pay` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/renegotiate` | `debt-leasing.loans.renegotiate` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@renegotiate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/loans/{id}/schedule` | `debt-leasing.loans.schedule` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/schedule/generate` | `debt-leasing.loans.generate` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/loans/{id}/simulate` | `debt-leasing.loans.simulate` | `Modules\DebtAndLeasing\Http\Controllers\LoanController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/nota-integrativa` | `debt-leasing.nota-integrativa` | `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@notaIntegrativa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/pfn` | `debt-leasing.pfn` | `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@pfn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `GET|HEAD` | `/api/v1/debt-leasing/reference-rates` | `debt-leasing.rates.index` | `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/reference-rates` | `debt-leasing.rates.store` | `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `DELETE` | `/api/v1/debt-leasing/reference-rates/{id}` | `debt-leasing.rates.destroy` | `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |
| `POST` | `/api/v1/debt-leasing/rol-deductibility` | `debt-leasing.rol` | `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@rolDeductibility` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/debt-leasing/dictionary`

- **Route Name**: `debt-leasing.dictionary`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['loan_types' => LoanType::values(), 'mortgage_ranks' => MortgageRank::values(), 'interest_types' => InterestType::values(), 'amortization_methods' => AmortizationMethod::values(), 'amortization_modes' => AmortizationMode::values(), 'day_count_conventions' => DayCountConvention::values(), 'installment_frequencies' => InstallmentFrequency::values(), 'loan_statuses' => LoanStatus::values(), 'installment_statuses' => InstallmentPaymentStatus::values(), 'leasing_accounting_methods' => LeasingAccountingMethod::values(), 'leasing_statuses' => LeasingStatus::values()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantee-alerts`

- **Route Name**: `debt-leasing.alerts.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\AlertResource`
  - `id`: `$this->id`
  - `bank_guarantee_id`: `$this->bank_guarantee_id`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `alert_type`: `$this->alert_type`
  - `severity`: `$this->severity`
  - `due_date`: `$this->due_date->toDateString()`
  - `params`: `$this->params ?? []`
  - `status`: `$this->status`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantee-alerts/check`

- **Route Name**: `debt-leasing.alerts.check`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new CheckBankGuaranteeExpiriesAndReleaseAlertsCommand(now()->toDateString(), $this->userId())), $this->message('guarantees_checked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantee-alerts/{id}/acknowledge`

- **Route Name**: `debt-leasing.alerts.acknowledge`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@acknowledge`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\AlertResource`
  - `id`: `$this->id`
  - `bank_guarantee_id`: `$this->bank_guarantee_id`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `alert_type`: `$this->alert_type`
  - `severity`: `$this->severity`
  - `due_date`: `$this->due_date->toDateString()`
  - `params`: `$this->params ?? []`
  - `status`: `$this->status`
  - `acknowledged_at`: `$this->acknowledged_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantee-commissions/forecast`

- **Route Name**: `debt-leasing.commissions.forecast`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@forecast`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from` (default: `now(`)
  - `to` (default: `now(`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->commissionForecast($from, $to), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantee-commissions/{id}/post`

- **Route Name**: `debt-leasing.commissions.post`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@postCommission`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `event_date`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\GuaranteeTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `event_date`: `['nullable', 'date_format:Y-m-d']`
    - `called_amount`: `['nullable', 'numeric', 'gt:0', 'max:999999999999']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\CommissionResource`
  - `id`: `$this->id`
  - `bank_guarantee_id`: `$this->bank_guarantee_id`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `base_amount`: `bcadd((string) $this->base_amount, '0', 2)`
  - `rate_percent`: `(string) $this->rate_percent`
  - `commission_amount`: `bcadd((string) $this->commission_amount, '0', 2)`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantee-facilities`

- **Route Name**: `debt-leasing.facilities.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@facilities`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\FacilityResource`
  - `__raw__`: `['id' => $this->id, 'code' => $this->code, 'description' => $this->description, 'issuer_bank_id' => $this->issuer_bank_id, 'issuer_name' => ContactLabel::of($this->issuer), 'currency' => $this->currency, 'ceiling_amount' => bcadd((string) $this->ceiling_amount, '0', 2), 'valid_from' => $this->valid_from?->toDateString(), 'valid_until' => $this->valid_until?->toDateString(), 'is_active' => $this->is_active] + app(FacilityService::class)->utilization($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantee-facilities`

- **Route Name**: `debt-leasing.facilities.store`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@storeFacility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveFacilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issuer_bank_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('guarantee_facility_lines', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `ceiling_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\FacilityResource`
  - `__raw__`: `['id' => $this->id, 'code' => $this->code, 'description' => $this->description, 'issuer_bank_id' => $this->issuer_bank_id, 'issuer_name' => ContactLabel::of($this->issuer), 'currency' => $this->currency, 'ceiling_amount' => bcadd((string) $this->ceiling_amount, '0', 2), 'valid_from' => $this->valid_from?->toDateString(), 'valid_until' => $this->valid_until?->toDateString(), 'is_active' => $this->is_active] + app(FacilityService::class)->utilization($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-leasing/guarantee-facilities/{id}`

- **Route Name**: `debt-leasing.facilities.update`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@updateFacility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveFacilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issuer_bank_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('guarantee_facility_lines', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `ceiling_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_until`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:valid_from']`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\FacilityResource`
  - `__raw__`: `['id' => $this->id, 'code' => $this->code, 'description' => $this->description, 'issuer_bank_id' => $this->issuer_bank_id, 'issuer_name' => ContactLabel::of($this->issuer), 'currency' => $this->currency, 'ceiling_amount' => bcadd((string) $this->ceiling_amount, '0', 2), 'valid_from' => $this->valid_from?->toDateString(), 'valid_until' => $this->valid_until?->toDateString(), 'is_active' => $this->is_active] + app(FacilityService::class)->utilization($this->resource)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantees`

- **Route Name**: `debt-leasing.guarantees.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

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

### `POST /api/v1/debt-leasing/guarantees`

- **Route Name**: `debt-leasing.guarantees.store`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveGuaranteeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issuer_bank_or_insurance_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `beneficiary_partner_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `credit_facility_line_id`: `['nullable', 'uuid', $this->inTenant('guarantee_facility_lines')]`
    - `commission_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `guarantee_number`: `[$required, 'string', 'max:80', Rule::unique('bank_guarantees_sureties', 'guarantee_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `guarantee_purpose`: `[$required, Rule::enum(GuaranteePurpose::class)]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `guaranteed_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `commission_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `commission_billing_frequency`: `['nullable', Rule::enum(CommissionBillingFrequency::class)]`
    - `minimum_commission_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `issue_date`: `[$required, 'date_format:Y-m-d']`
    - `expiry_date`: `[$required, 'date_format:Y-m-d', 'after:issue_date']`
    - `project_completion_expected_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issue_date']`
    - `auto_renewal_flag`: `['nullable', 'boolean']`
    - `auto_renewal_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\GuaranteeResource`
  - `id`: `$this->id`
  - `guarantee_number`: `$this->guarantee_number`
  - `guarantee_purpose`: `$this->guarantee_purpose->value`
  - `description`: `$this->description`
  - `issuer_bank_or_insurance_id`: `$this->issuer_bank_or_insurance_id`
  - `issuer_name`: `ContactLabel::of($this->issuer)`
  - `beneficiary_partner_id`: `$this->beneficiary_partner_id`
  - `beneficiary_name`: `ContactLabel::of($this->beneficiary)`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `facility_code`: `$this->facility?->code`
  - `commission_expense_account_id`: `$this->commission_expense_account_id`
  - `currency`: `$this->currency`
  - `guaranteed_amount`: `bcadd((string) $this->guaranteed_amount, '0', 2)`
  - `commission_rate_percent`: `(string) $this->commission_rate_percent`
  - `commission_billing_frequency`: `$this->commission_billing_frequency->value`
  - `minimum_commission_amount`: `bcadd((string) $this->minimum_commission_amount, '0', 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `project_completion_expected_date`: `$this->project_completion_expected_date?->toDateString()`
  - `auto_renewal_flag`: `$this->auto_renewal_flag`
  - `auto_renewal_notice_days`: `$this->auto_renewal_notice_days`
  - `renewal_notice_deadline`: `$this->auto_renewal_flag && $this->auto_renewal_notice_days > 0 ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString() : null`
  - `released_returned_at`: `$this->released_returned_at?->toDateString()`
  - `called_at`: `$this->called_at?->toDateString()`
  - `called_amount`: `$this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2)`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantees/{id}`

- **Route Name**: `debt-leasing.guarantees.show`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\GuaranteeResource`
  - `id`: `$this->id`
  - `guarantee_number`: `$this->guarantee_number`
  - `guarantee_purpose`: `$this->guarantee_purpose->value`
  - `description`: `$this->description`
  - `issuer_bank_or_insurance_id`: `$this->issuer_bank_or_insurance_id`
  - `issuer_name`: `ContactLabel::of($this->issuer)`
  - `beneficiary_partner_id`: `$this->beneficiary_partner_id`
  - `beneficiary_name`: `ContactLabel::of($this->beneficiary)`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `facility_code`: `$this->facility?->code`
  - `commission_expense_account_id`: `$this->commission_expense_account_id`
  - `currency`: `$this->currency`
  - `guaranteed_amount`: `bcadd((string) $this->guaranteed_amount, '0', 2)`
  - `commission_rate_percent`: `(string) $this->commission_rate_percent`
  - `commission_billing_frequency`: `$this->commission_billing_frequency->value`
  - `minimum_commission_amount`: `bcadd((string) $this->minimum_commission_amount, '0', 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `project_completion_expected_date`: `$this->project_completion_expected_date?->toDateString()`
  - `auto_renewal_flag`: `$this->auto_renewal_flag`
  - `auto_renewal_notice_days`: `$this->auto_renewal_notice_days`
  - `renewal_notice_deadline`: `$this->auto_renewal_flag && $this->auto_renewal_notice_days > 0 ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString() : null`
  - `released_returned_at`: `$this->released_returned_at?->toDateString()`
  - `called_at`: `$this->called_at?->toDateString()`
  - `called_amount`: `$this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2)`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-leasing/guarantees/{id}`

- **Route Name**: `debt-leasing.guarantees.update`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveGuaranteeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `issuer_bank_or_insurance_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `beneficiary_partner_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `credit_facility_line_id`: `['nullable', 'uuid', $this->inTenant('guarantee_facility_lines')]`
    - `commission_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `guarantee_number`: `[$required, 'string', 'max:80', Rule::unique('bank_guarantees_sureties', 'guarantee_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `guarantee_purpose`: `[$required, Rule::enum(GuaranteePurpose::class)]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `guaranteed_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `commission_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `commission_billing_frequency`: `['nullable', Rule::enum(CommissionBillingFrequency::class)]`
    - `minimum_commission_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `issue_date`: `[$required, 'date_format:Y-m-d']`
    - `expiry_date`: `[$required, 'date_format:Y-m-d', 'after:issue_date']`
    - `project_completion_expected_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:issue_date']`
    - `auto_renewal_flag`: `['nullable', 'boolean']`
    - `auto_renewal_notice_days`: `['nullable', 'integer', 'min:0', 'max:365']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\GuaranteeResource`
  - `id`: `$this->id`
  - `guarantee_number`: `$this->guarantee_number`
  - `guarantee_purpose`: `$this->guarantee_purpose->value`
  - `description`: `$this->description`
  - `issuer_bank_or_insurance_id`: `$this->issuer_bank_or_insurance_id`
  - `issuer_name`: `ContactLabel::of($this->issuer)`
  - `beneficiary_partner_id`: `$this->beneficiary_partner_id`
  - `beneficiary_name`: `ContactLabel::of($this->beneficiary)`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `facility_code`: `$this->facility?->code`
  - `commission_expense_account_id`: `$this->commission_expense_account_id`
  - `currency`: `$this->currency`
  - `guaranteed_amount`: `bcadd((string) $this->guaranteed_amount, '0', 2)`
  - `commission_rate_percent`: `(string) $this->commission_rate_percent`
  - `commission_billing_frequency`: `$this->commission_billing_frequency->value`
  - `minimum_commission_amount`: `bcadd((string) $this->minimum_commission_amount, '0', 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `project_completion_expected_date`: `$this->project_completion_expected_date?->toDateString()`
  - `auto_renewal_flag`: `$this->auto_renewal_flag`
  - `auto_renewal_notice_days`: `$this->auto_renewal_notice_days`
  - `renewal_notice_deadline`: `$this->auto_renewal_flag && $this->auto_renewal_notice_days > 0 ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString() : null`
  - `released_returned_at`: `$this->released_returned_at?->toDateString()`
  - `called_at`: `$this->called_at?->toDateString()`
  - `called_amount`: `$this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2)`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantees/{id}/call`

- **Route Name**: `debt-leasing.guarantees.call`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@call`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `event_date`
  - `called_amount`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\GuaranteeTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `event_date`: `['nullable', 'date_format:Y-m-d']`
    - `called_amount`: `['nullable', 'numeric', 'gt:0', 'max:999999999999']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\GuaranteeResource`
  - `id`: `$this->id`
  - `guarantee_number`: `$this->guarantee_number`
  - `guarantee_purpose`: `$this->guarantee_purpose->value`
  - `description`: `$this->description`
  - `issuer_bank_or_insurance_id`: `$this->issuer_bank_or_insurance_id`
  - `issuer_name`: `ContactLabel::of($this->issuer)`
  - `beneficiary_partner_id`: `$this->beneficiary_partner_id`
  - `beneficiary_name`: `ContactLabel::of($this->beneficiary)`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `facility_code`: `$this->facility?->code`
  - `commission_expense_account_id`: `$this->commission_expense_account_id`
  - `currency`: `$this->currency`
  - `guaranteed_amount`: `bcadd((string) $this->guaranteed_amount, '0', 2)`
  - `commission_rate_percent`: `(string) $this->commission_rate_percent`
  - `commission_billing_frequency`: `$this->commission_billing_frequency->value`
  - `minimum_commission_amount`: `bcadd((string) $this->minimum_commission_amount, '0', 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `project_completion_expected_date`: `$this->project_completion_expected_date?->toDateString()`
  - `auto_renewal_flag`: `$this->auto_renewal_flag`
  - `auto_renewal_notice_days`: `$this->auto_renewal_notice_days`
  - `renewal_notice_deadline`: `$this->auto_renewal_flag && $this->auto_renewal_notice_days > 0 ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString() : null`
  - `released_returned_at`: `$this->released_returned_at?->toDateString()`
  - `called_at`: `$this->called_at?->toDateString()`
  - `called_amount`: `$this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2)`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/guarantees/{id}/commissions`

- **Route Name**: `debt-leasing.guarantees.commissions`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@commissions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\CommissionResource`
  - `id`: `$this->id`
  - `bank_guarantee_id`: `$this->bank_guarantee_id`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `due_date`: `$this->due_date->toDateString()`
  - `base_amount`: `bcadd((string) $this->base_amount, '0', 2)`
  - `rate_percent`: `(string) $this->rate_percent`
  - `commission_amount`: `bcadd((string) $this->commission_amount, '0', 2)`
  - `status`: `$this->status`
  - `journal_entry_id`: `$this->journal_entry_id`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/guarantees/{id}/release`

- **Route Name**: `debt-leasing.guarantees.release`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\GuaranteeController@release`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `event_date`
  - `notes`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\GuaranteeTransitionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `event_date`: `['nullable', 'date_format:Y-m-d']`
    - `called_amount`: `['nullable', 'numeric', 'gt:0', 'max:999999999999']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\GuaranteeResource`
  - `id`: `$this->id`
  - `guarantee_number`: `$this->guarantee_number`
  - `guarantee_purpose`: `$this->guarantee_purpose->value`
  - `description`: `$this->description`
  - `issuer_bank_or_insurance_id`: `$this->issuer_bank_or_insurance_id`
  - `issuer_name`: `ContactLabel::of($this->issuer)`
  - `beneficiary_partner_id`: `$this->beneficiary_partner_id`
  - `beneficiary_name`: `ContactLabel::of($this->beneficiary)`
  - `credit_facility_line_id`: `$this->credit_facility_line_id`
  - `facility_code`: `$this->facility?->code`
  - `commission_expense_account_id`: `$this->commission_expense_account_id`
  - `currency`: `$this->currency`
  - `guaranteed_amount`: `bcadd((string) $this->guaranteed_amount, '0', 2)`
  - `commission_rate_percent`: `(string) $this->commission_rate_percent`
  - `commission_billing_frequency`: `$this->commission_billing_frequency->value`
  - `minimum_commission_amount`: `bcadd((string) $this->minimum_commission_amount, '0', 2)`
  - `issue_date`: `$this->issue_date->toDateString()`
  - `expiry_date`: `$this->expiry_date->toDateString()`
  - `project_completion_expected_date`: `$this->project_completion_expected_date?->toDateString()`
  - `auto_renewal_flag`: `$this->auto_renewal_flag`
  - `auto_renewal_notice_days`: `$this->auto_renewal_notice_days`
  - `renewal_notice_deadline`: `$this->auto_renewal_flag && $this->auto_renewal_notice_days > 0 ? $this->expiry_date->copy()->subDays($this->auto_renewal_notice_days)->toDateString() : null`
  - `released_returned_at`: `$this->released_returned_at?->toDateString()`
  - `called_at`: `$this->called_at?->toDateString()`
  - `called_amount`: `$this->called_amount === null ? null : bcadd((string) $this->called_amount, '0', 2)`
  - `status`: `$this->status->value`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/leasing`

- **Route Name**: `debt-leasing.leasing.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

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

### `POST /api/v1/debt-leasing/leasing`

- **Route Name**: `debt-leasing.leasing.store`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveLeasingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lessor_company_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `linked_asset_id`: `['nullable', 'uuid', $this->inTenant('eam_fixed_assets')]`
    - `lease_liability_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `lease_cost_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `prepaid_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `asset_acquisition_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `payment_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `contract_number`: `[$required, 'string', 'max:80', Rule::unique('leasing_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `asset_value`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `initial_down_payment_maxicanone`: `['nullable', 'numeric', 'min:0', 'lt:asset_value']`
    - `monthly_installments_count`: `[$required, 'integer', 'min:1', 'max:600']`
    - `periodic_installment_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `final_redemption_buyout_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `installment_frequency`: `['nullable', Rule::enum(InstallmentFrequency::class)]`
    - `start_date`: `[$required, 'date_format:Y-m-d']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `accounting_method`: `[$required, Rule::enum(LeasingAccountingMethod::class)]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LeasingResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `description`: `$this->description`
  - `lessor_company_id`: `$this->lessor_company_id`
  - `lessor_name`: `ContactLabel::of($this->lessor)`
  - `linked_asset_id`: `$this->linked_asset_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `lease_cost_account_id`: `$this->lease_cost_account_id`
  - `prepaid_account_id`: `$this->prepaid_account_id`
  - `asset_acquisition_account_id`: `$this->asset_acquisition_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `currency`: `$this->currency`
  - `asset_value`: `bcadd((string) $this->asset_value, '0', 2)`
  - `initial_down_payment_maxicanone`: `bcadd((string) $this->initial_down_payment_maxicanone, '0', 2)`
  - `monthly_installments_count`: `$this->monthly_installments_count`
  - `periodic_installment_amount`: `bcadd((string) $this->periodic_installment_amount, '0', 2)`
  - `final_redemption_buyout_amount`: `bcadd((string) $this->final_redemption_buyout_amount, '0', 2)`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `implicit_interest_rate_tir`: `$this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `total_contract_days`: `$this->total_contract_days`
  - `useful_life_months`: `$this->useful_life_months`
  - `accounting_method`: `$this->accounting_method->value`
  - `status`: `$this->status->value`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/leasing/{id}`

- **Route Name**: `debt-leasing.leasing.show`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LeasingResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `description`: `$this->description`
  - `lessor_company_id`: `$this->lessor_company_id`
  - `lessor_name`: `ContactLabel::of($this->lessor)`
  - `linked_asset_id`: `$this->linked_asset_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `lease_cost_account_id`: `$this->lease_cost_account_id`
  - `prepaid_account_id`: `$this->prepaid_account_id`
  - `asset_acquisition_account_id`: `$this->asset_acquisition_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `currency`: `$this->currency`
  - `asset_value`: `bcadd((string) $this->asset_value, '0', 2)`
  - `initial_down_payment_maxicanone`: `bcadd((string) $this->initial_down_payment_maxicanone, '0', 2)`
  - `monthly_installments_count`: `$this->monthly_installments_count`
  - `periodic_installment_amount`: `bcadd((string) $this->periodic_installment_amount, '0', 2)`
  - `final_redemption_buyout_amount`: `bcadd((string) $this->final_redemption_buyout_amount, '0', 2)`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `implicit_interest_rate_tir`: `$this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `total_contract_days`: `$this->total_contract_days`
  - `useful_life_months`: `$this->useful_life_months`
  - `accounting_method`: `$this->accounting_method->value`
  - `status`: `$this->status->value`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-leasing/leasing/{id}`

- **Route Name**: `debt-leasing.leasing.update`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveLeasingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `lessor_company_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `linked_asset_id`: `['nullable', 'uuid', $this->inTenant('eam_fixed_assets')]`
    - `lease_liability_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `lease_cost_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `prepaid_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `asset_acquisition_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `payment_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `contract_number`: `[$required, 'string', 'max:80', Rule::unique('leasing_contracts', 'contract_number')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `asset_value`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `initial_down_payment_maxicanone`: `['nullable', 'numeric', 'min:0', 'lt:asset_value']`
    - `monthly_installments_count`: `[$required, 'integer', 'min:1', 'max:600']`
    - `periodic_installment_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `final_redemption_buyout_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `installment_frequency`: `['nullable', Rule::enum(InstallmentFrequency::class)]`
    - `start_date`: `[$required, 'date_format:Y-m-d']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `accounting_method`: `[$required, Rule::enum(LeasingAccountingMethod::class)]`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LeasingResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `description`: `$this->description`
  - `lessor_company_id`: `$this->lessor_company_id`
  - `lessor_name`: `ContactLabel::of($this->lessor)`
  - `linked_asset_id`: `$this->linked_asset_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `lease_cost_account_id`: `$this->lease_cost_account_id`
  - `prepaid_account_id`: `$this->prepaid_account_id`
  - `asset_acquisition_account_id`: `$this->asset_acquisition_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `currency`: `$this->currency`
  - `asset_value`: `bcadd((string) $this->asset_value, '0', 2)`
  - `initial_down_payment_maxicanone`: `bcadd((string) $this->initial_down_payment_maxicanone, '0', 2)`
  - `monthly_installments_count`: `$this->monthly_installments_count`
  - `periodic_installment_amount`: `bcadd((string) $this->periodic_installment_amount, '0', 2)`
  - `final_redemption_buyout_amount`: `bcadd((string) $this->final_redemption_buyout_amount, '0', 2)`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `implicit_interest_rate_tir`: `$this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `total_contract_days`: `$this->total_contract_days`
  - `useful_life_months`: `$this->useful_life_months`
  - `accounting_method`: `$this->accounting_method->value`
  - `status`: `$this->status->value`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-leasing/leasing/{id}`

- **Route Name**: `debt-leasing.leasing.destroy`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('lease_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/leasing/{id}/close`

- **Route Name**: `debt-leasing.leasing.close`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `status`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\CloseLeaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in([LeasingStatus::REDEEMED->value, LeasingStatus::TERMINATED->value, LeasingStatus::EXPIRED->value])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LeasingResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `description`: `$this->description`
  - `lessor_company_id`: `$this->lessor_company_id`
  - `lessor_name`: `ContactLabel::of($this->lessor)`
  - `linked_asset_id`: `$this->linked_asset_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `lease_cost_account_id`: `$this->lease_cost_account_id`
  - `prepaid_account_id`: `$this->prepaid_account_id`
  - `asset_acquisition_account_id`: `$this->asset_acquisition_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `currency`: `$this->currency`
  - `asset_value`: `bcadd((string) $this->asset_value, '0', 2)`
  - `initial_down_payment_maxicanone`: `bcadd((string) $this->initial_down_payment_maxicanone, '0', 2)`
  - `monthly_installments_count`: `$this->monthly_installments_count`
  - `periodic_installment_amount`: `bcadd((string) $this->periodic_installment_amount, '0', 2)`
  - `final_redemption_buyout_amount`: `bcadd((string) $this->final_redemption_buyout_amount, '0', 2)`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `implicit_interest_rate_tir`: `$this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `total_contract_days`: `$this->total_contract_days`
  - `useful_life_months`: `$this->useful_life_months`
  - `accounting_method`: `$this->accounting_method->value`
  - `status`: `$this->status->value`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/leasing/{id}/installments/post`

- **Route Name**: `debt-leasing.leasing.post`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `post_installment` (default: `true`)
  - `installment_number`
  - `posting_date`
  - `post_maxicanone_deferral`
  - `fiscal_year`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\PostInstallmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installment_number`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `posting_date`: `['nullable', 'date_format:Y-m-d']`
    - `post_installment`: `['nullable', 'boolean']`
    - `post_maxicanone_deferral`: `['nullable', 'boolean']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/leasing/{id}/installments/{number}/pay`

- **Route Name**: `debt-leasing.leasing.pay`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `number`
- **Query/Input Estratti**:
  - `paid_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\MarkInstallmentPaidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_at`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/leasing/{id}/maxicanone`

- **Route Name**: `debt-leasing.leasing.maxicanone`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@maxicanone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($query($lease), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/leasing/{id}/nota-integrativa`

- **Route Name**: `debt-leasing.leasing.nota-integrativa`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@notaIntegrativa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `fiscal_year`
  - `tax_rate_percent` (default: `'24'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($query($year === null ? null : (int) $year, $id, (string) $request->query('tax_rate_percent', '24')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/leasing/{id}/schedule`

- **Route Name**: `debt-leasing.leasing.schedule`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/leasing/{id}/schedule/generate`

- **Route Name**: `debt-leasing.leasing.generate`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LeasingController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LeasingResource`
  - `id`: `$this->id`
  - `contract_number`: `$this->contract_number`
  - `description`: `$this->description`
  - `lessor_company_id`: `$this->lessor_company_id`
  - `lessor_name`: `ContactLabel::of($this->lessor)`
  - `linked_asset_id`: `$this->linked_asset_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `lease_cost_account_id`: `$this->lease_cost_account_id`
  - `prepaid_account_id`: `$this->prepaid_account_id`
  - `asset_acquisition_account_id`: `$this->asset_acquisition_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `currency`: `$this->currency`
  - `asset_value`: `bcadd((string) $this->asset_value, '0', 2)`
  - `initial_down_payment_maxicanone`: `bcadd((string) $this->initial_down_payment_maxicanone, '0', 2)`
  - `monthly_installments_count`: `$this->monthly_installments_count`
  - `periodic_installment_amount`: `bcadd((string) $this->periodic_installment_amount, '0', 2)`
  - `final_redemption_buyout_amount`: `bcadd((string) $this->final_redemption_buyout_amount, '0', 2)`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `implicit_interest_rate_tir`: `$this->implicit_interest_rate_tir === null ? null : (string) $this->implicit_interest_rate_tir`
  - `start_date`: `$this->start_date->toDateString()`
  - `end_date`: `$this->end_date->toDateString()`
  - `total_contract_days`: `$this->total_contract_days`
  - `useful_life_months`: `$this->useful_life_months`
  - `accounting_method`: `$this->accounting_method->value`
  - `status`: `$this->status->value`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/loans`

- **Route Name**: `debt-leasing.loans.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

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

### `POST /api/v1/debt-leasing/loans`

- **Route Name**: `debt-leasing.loans.store`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveLoanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_partner_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('financial_loans_mortgages', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `contract_number`: `['nullable', 'string', 'max:80']`
    - `ledger_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `fees_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `payment_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `loan_type`: `[$required, Rule::enum(LoanType::class)]`
    - `mortgage_rank`: `['nullable', Rule::enum(MortgageRank::class)]`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `principal_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `disbursement_date`: `[$required, 'date_format:Y-m-d']`
    - `first_installment_date`: `[$required, 'date_format:Y-m-d', 'after:disbursement_date']`
    - `duration_months`: `[$required, 'integer', 'min:1', 'max:600']`
    - `installment_frequency`: `[$required, Rule::enum(InstallmentFrequency::class)]`
    - `interest_type`: `[$required, Rule::enum(InterestType::class)]`
    - `base_rate_percent`: `[Rule::requiredIf(fn(): bool => $this->creating() && $this->input('interest_type') === InterestType::FIXED->value), 'nullable', 'numeric', 'min:0', 'max:100']`
    - `spread_bps`: `['nullable', 'numeric', 'min:-1000', 'max:10000']`
    - `floor_rate_percent`: `['nullable', 'numeric', 'min:-5', 'max:100']`
    - `cap_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `saron_lookback_days`: `['nullable', 'integer', 'min:0', 'max:30']`
    - `saron_observation_shift`: `['nullable', 'boolean']`
    - `amortization_method`: `[$required, Rule::enum(AmortizationMethod::class)]`
    - `amortization_mode`: `['nullable', Rule::enum(AmortizationMode::class)]`
    - `amortizing_amount`: `['nullable', 'numeric', 'min:0', 'lte:principal_amount']`
    - `amortization_months`: `['nullable', 'integer', 'min:1', 'max:600', 'lte:duration_months']`
    - `borrower_retirement_date`: `['nullable', 'date_format:Y-m-d']`
    - `day_count_convention`: `[$required, Rule::enum(DayCountConvention::class)]`
    - `ancillary_fees_per_installment`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `upfront_costs`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `early_settlement_penalty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/loans/{id}`

- **Route Name**: `debt-leasing.loans.show`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/debt-leasing/loans/{id}`

- **Route Name**: `debt-leasing.loans.update`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveLoanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bank_partner_id`: `[$required, 'uuid', $this->inTenant('contacts')]`
    - `code`: `[$required, 'string', 'max:40', Rule::unique('financial_loans_mortgages', 'code')->where('tenant_id', $this->tenantId())->ignore($this->route('id'))]`
    - `description`: `['nullable', 'string', 'max:255']`
    - `contract_number`: `['nullable', 'string', 'max:80']`
    - `ledger_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `fees_expense_account_id`: `['nullable', 'uuid', $this->inTenant('chart_of_accounts')]`
    - `payment_bank_account_id`: `['nullable', 'uuid', $this->inTenant('bank_accounts')]`
    - `loan_type`: `[$required, Rule::enum(LoanType::class)]`
    - `mortgage_rank`: `['nullable', Rule::enum(MortgageRank::class)]`
    - `currency`: `[$required, 'string', 'size:3', 'regex:/^[A-Z]{3}$/']`
    - `principal_amount`: `[$required, 'numeric', 'gt:0', 'max:999999999999']`
    - `disbursement_date`: `[$required, 'date_format:Y-m-d']`
    - `first_installment_date`: `[$required, 'date_format:Y-m-d', 'after:disbursement_date']`
    - `duration_months`: `[$required, 'integer', 'min:1', 'max:600']`
    - `installment_frequency`: `[$required, Rule::enum(InstallmentFrequency::class)]`
    - `interest_type`: `[$required, Rule::enum(InterestType::class)]`
    - `base_rate_percent`: `[Rule::requiredIf(fn(): bool => $this->creating() && $this->input('interest_type') === InterestType::FIXED->value), 'nullable', 'numeric', 'min:0', 'max:100']`
    - `spread_bps`: `['nullable', 'numeric', 'min:-1000', 'max:10000']`
    - `floor_rate_percent`: `['nullable', 'numeric', 'min:-5', 'max:100']`
    - `cap_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `saron_lookback_days`: `['nullable', 'integer', 'min:0', 'max:30']`
    - `saron_observation_shift`: `['nullable', 'boolean']`
    - `amortization_method`: `[$required, Rule::enum(AmortizationMethod::class)]`
    - `amortization_mode`: `['nullable', Rule::enum(AmortizationMode::class)]`
    - `amortizing_amount`: `['nullable', 'numeric', 'min:0', 'lte:principal_amount']`
    - `amortization_months`: `['nullable', 'integer', 'min:1', 'max:600', 'lte:duration_months']`
    - `borrower_retirement_date`: `['nullable', 'date_format:Y-m-d']`
    - `day_count_convention`: `[$required, Rule::enum(DayCountConvention::class)]`
    - `ancillary_fees_per_installment`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `upfront_costs`: `['nullable', 'numeric', 'min:0', 'max:999999999']`
    - `early_settlement_penalty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `notes`: `['nullable', 'string', 'max:5000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-leasing/loans/{id}`

- **Route Name**: `debt-leasing.loans.destroy`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('loan_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/activate`

- **Route Name**: `debt-leasing.loans.activate`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/loans/{id}/compliance`

- **Route Name**: `debt-leasing.loans.compliance`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@compliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($query($loan), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/early-settlement`

- **Route Name**: `debt-leasing.loans.settle`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@settle`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `target_date`
  - `penalty_percent`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SimulationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_date`: `['required', 'date_format:Y-m-d']`
    - `penalty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `new_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `rate_shift_bps`: `['nullable', 'numeric', 'min:-2000', 'max:2000']`
    - `new_remaining_installments`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `renegotiation_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/installments/post`

- **Route Name**: `debt-leasing.loans.post`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@post`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `installment_number`
  - `posting_date`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\PostInstallmentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `installment_number`: `['nullable', 'integer', 'min:1', 'max:1000']`
    - `posting_date`: `['nullable', 'date_format:Y-m-d']`
    - `post_installment`: `['nullable', 'boolean']`
    - `post_maxicanone_deferral`: `['nullable', 'boolean']`
    - `fiscal_year`: `['nullable', 'integer', 'min:2000', 'max:2200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/installments/{number}/pay`

- **Route Name**: `debt-leasing.loans.pay`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`, `number`
- **Query/Input Estratti**:
  - `paid_at`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\MarkInstallmentPaidRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `paid_at`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/renegotiate`

- **Route Name**: `debt-leasing.loans.renegotiate`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@renegotiate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `new_rate_percent`
  - `rate_shift_bps`
  - `target_date`
  - `new_remaining_installments`
  - `renegotiation_cost`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SimulationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_date`: `['required', 'date_format:Y-m-d']`
    - `penalty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `new_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `rate_shift_bps`: `['nullable', 'numeric', 'min:-2000', 'max:2000']`
    - `new_remaining_installments`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `renegotiation_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($newRate === null && $request->input('rate_shift_bps') !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/loans/{id}/schedule`

- **Route Name**: `debt-leasing.loans.schedule`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\InstallmentResource`
  - `id`: `$this->id`
  - `owner_type`: `$this->owner_type->value`
  - `owner_id`: `$this->owner_id`
  - `installment_number`: `$this->installment_number`
  - `due_date`: `$this->due_date->toDateString()`
  - `period_start_date`: `$this->period_start_date->toDateString()`
  - `period_end_date`: `$this->period_end_date->toDateString()`
  - `day_count_days`: `$this->day_count_days`
  - `applied_annual_rate_percent`: `(string) $this->applied_annual_rate_percent`
  - `opening_principal`: `bcadd((string) $this->opening_principal, '0', 2)`
  - `principal_share`: `bcadd((string) $this->principal_share, '0', 2)`
  - `interest_share`: `bcadd((string) $this->interest_share, '0', 2)`
  - `ancillary_fees`: `bcadd((string) $this->ancillary_fees, '0', 2)`
  - `total_installment_amount`: `bcadd((string) $this->total_installment_amount, '0', 2)`
  - `closing_principal`: `bcadd((string) $this->closing_principal, '0', 2)`
  - `indirect_amortization_contribution`: `bcadd((string) $this->indirect_amortization_contribution, '0', 2)`
  - `maxicanone_deferral_quota`: `bcadd((string) $this->maxicanone_deferral_quota, '0', 2)`
  - `is_recalculated`: `$this->is_recalculated`
  - `payment_status`: `$this->payment_status->value`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `posted_at`: `$this->posted_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `cashflow_synced_at`: `$this->cashflow_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/schedule/generate`

- **Route Name**: `debt-leasing.loans.generate`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\ScheduleActionRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\DebtAndLeasing\Http\Resources\LoanResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `description`: `$this->description`
  - `contract_number`: `$this->contract_number`
  - `bank_partner_id`: `$this->bank_partner_id`
  - `bank_name`: `ContactLabel::of($this->bank)`
  - `ledger_account_id`: `$this->ledger_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `fees_expense_account_id`: `$this->fees_expense_account_id`
  - `payment_bank_account_id`: `$this->payment_bank_account_id`
  - `jurisdiction`: `$this->jurisdiction->value`
  - `loan_type`: `$this->loan_type->value`
  - `mortgage_rank`: `$this->mortgage_rank->value`
  - `currency`: `$this->currency`
  - `principal_amount`: `bcadd((string) $this->principal_amount, '0', 2)`
  - `residual_principal`: `bcadd((string) $this->residual_principal, '0', 2)`
  - `disbursement_date`: `$this->disbursement_date->toDateString()`
  - `first_installment_date`: `$this->first_installment_date->toDateString()`
  - `maturity_date`: `$this->maturity_date->toDateString()`
  - `duration_months`: `$this->duration_months`
  - `installment_frequency`: `$this->installment_frequency->value`
  - `interest_type`: `$this->interest_type->value`
  - `base_rate_percent`: `(string) $this->base_rate_percent`
  - `spread_bps`: `(string) $this->spread_bps`
  - `floor_rate_percent`: `$this->floor_rate_percent === null ? null : (string) $this->floor_rate_percent`
  - `cap_rate_percent`: `$this->cap_rate_percent === null ? null : (string) $this->cap_rate_percent`
  - `saron_lookback_days`: `$this->saron_lookback_days`
  - `saron_observation_shift`: `$this->saron_observation_shift`
  - `amortization_method`: `$this->amortization_method->value`
  - `amortization_mode`: `$this->amortization_mode->value`
  - `amortizing_amount`: `$this->amortizing_amount === null ? null : bcadd((string) $this->amortizing_amount, '0', 2)`
  - `amortization_months`: `$this->amortization_months`
  - `borrower_retirement_date`: `$this->borrower_retirement_date?->toDateString()`
  - `day_count_convention`: `$this->day_count_convention->value`
  - `ancillary_fees_per_installment`: `bcadd((string) $this->ancillary_fees_per_installment, '0', 2)`
  - `upfront_costs`: `bcadd((string) $this->upfront_costs, '0', 2)`
  - `early_settlement_penalty_percent`: `(string) $this->early_settlement_penalty_percent`
  - `taeg_isc_percent`: `$this->taeg_isc_percent === null ? null : (string) $this->taeg_isc_percent`
  - `tegm_usury_threshold_percent`: `$this->tegm_usury_threshold_percent === null ? null : (string) $this->tegm_usury_threshold_percent`
  - `usury_exceeded`: `$this->taeg_isc_percent !== null && $this->tegm_usury_threshold_percent !== null && bccomp((string) $this->taeg_isc_percent, (string) $this->tegm_usury_threshold_percent, 6) > 0`
  - `status`: `$this->status->value`
  - `renegotiated_from_id`: `$this->renegotiated_from_id`
  - `settled_at`: `$this->settled_at?->toDateString()`
  - `schedule_generated_at`: `$this->schedule_generated_at?->toIso8601String()`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/loans/{id}/simulate`

- **Route Name**: `debt-leasing.loans.simulate`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\LoanController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SimulationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `target_date`: `['required', 'date_format:Y-m-d']`
    - `penalty_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `new_rate_percent`: `['nullable', 'numeric', 'min:0', 'max:100']`
    - `rate_shift_bps`: `['nullable', 'numeric', 'min:-2000', 'max:2000']`
    - `new_remaining_installments`: `['nullable', 'integer', 'min:1', 'max:600']`
    - `renegotiation_cost`: `['nullable', 'numeric', 'min:0', 'max:999999999']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($query($loan, $request->validated()), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/nota-integrativa`

- **Route Name**: `debt-leasing.nota-integrativa`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@notaIntegrativa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `fiscal_year`
  - `tax_rate_percent` (default: `'24'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query($year === null ? null : (int) $year, null, (string) $request->query('tax_rate_percent', '24')), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/pfn`

- **Route Name**: `debt-leasing.pfn`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@pfn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `liquid_financial_assets` (default: `[]`)
  - `as_of`
  - `currency`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query($this->tenantId(), $request->query('as_of') === null ? null : (string) $request->query('as_of'), $request->query('currency') === null ? null : (string) $request->query('currency'), $assets), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (is_string($currency) && is_numeric($amount))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/debt-leasing/reference-rates`

- **Route Name**: `debt-leasing.rates.index`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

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

### `POST /api/v1/debt-leasing/reference-rates`

- **Route Name**: `debt-leasing.rates.store`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\SaveReferenceRatesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rates`: `['required', 'array', 'min:1', 'max:1000']`
    - `rates.*.benchmark`: `['required', Rule::enum(ReferenceBenchmark::class)]`
    - `rates.*.category`: `['nullable', 'string', 'max:40']`
    - `rates.*.fixing_date`: `['required', 'date_format:Y-m-d']`
    - `rates.*.rate_percent`: `['required', 'numeric', 'min:-10', 'max:100']`
    - `rates.*.source`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->upsertMany($request->validated('rates'), $this->userId()), $this->message('rates_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/debt-leasing/reference-rates/{id}`

- **Route Name**: `debt-leasing.rates.destroy`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\ReferenceRateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('rate_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/debt-leasing/rol-deductibility`

- **Route Name**: `debt-leasing.rol`
- **Action**: `Modules\DebtAndLeasing\Http\Controllers\FinancialPositionController@rolDeductibility`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:debt_and_leasing`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `opening_surplus` (default: `[]`)
  - `years`
  - `opening_excess_interest`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\DebtAndLeasing\Http\Requests\RolDeductibilityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `years`: `['required', 'array', 'min:1', 'max:15']`
    - `years.*.fiscal_year`: `['required', 'integer', 'min:2000', 'max:2200', 'distinct']`
    - `years.*.rol`: `['required', 'numeric', 'min:-999999999999', 'max:999999999999']`
    - `years.*.interest_income`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `years.*.interest_expense`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `opening_excess_interest`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `opening_surplus`: `['nullable', 'array']`
    - `opening_surplus.*.fiscal_year`: `['required_with:opening_surplus', 'integer', 'min:2000', 'max:2200']`
    - `opening_surplus.*.amount`: `['required_with:opening_surplus', 'numeric', 'min:0', 'max:999999999999']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($query($years, (string) ($request->input('opening_excess_interest') ?? '0'), $surplus), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

