# Modulo: CRISIS MONITORING

Totale endpoint: **15**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/crisis-monitoring/cnc-practical-test` | `crisis-monitoring.cnc` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@cnc` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `POST` | `/api/v1/crisis-monitoring/compute` | `crisis-monitoring.compute` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@compute` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/dashboard` | `crisis-monitoring.dashboard` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/dossier/pdf` | `crisis-monitoring.dossier.pdf` | `Modules\CrisisMonitoring\Http\Controllers\DossierController@pdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/metadata` | `crisis-monitoring.metadata` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@metadata` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/profile` | `crisis-monitoring.profile.show` | `Modules\CrisisMonitoring\Http\Controllers\ProfileController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `PUT` | `/api/v1/crisis-monitoring/profile` | `crisis-monitoring.profile.update` | `Modules\CrisisMonitoring\Http\Controllers\ProfileController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/rangruecktritt/required` | `crisis-monitoring.rangruecktritt.required` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@required` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `POST` | `/api/v1/crisis-monitoring/stress-test` | `crisis-monitoring.stress-test` | `Modules\CrisisMonitoring\Http\Controllers\StressTestController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/subordinated-loans` | `crisis-monitoring.subordinated-loans.index` | `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `POST` | `/api/v1/crisis-monitoring/subordinated-loans` | `crisis-monitoring.subordinated-loans.store` | `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write` |
| `PUT` | `/api/v1/crisis-monitoring/subordinated-loans/{id}` | `crisis-monitoring.subordinated-loans.update` | `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write` |
| `DELETE` | `/api/v1/crisis-monitoring/subordinated-loans/{id}` | `crisis-monitoring.subordinated-loans.destroy` | `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/subordinated-loans/{id}/agreement/pdf` | `crisis-monitoring.subordinated-loans.agreement` | `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@agreementPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |
| `GET|HEAD` | `/api/v1/crisis-monitoring/timeline` | `crisis-monitoring.timeline` | `Modules\CrisisMonitoring\Http\Controllers\DashboardController@timeline` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/crisis-monitoring/cnc-practical-test`

- **Route Name**: `crisis-monitoring.cnc`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@cnc`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetCncPracticalTestQuery($this->tenant(), $request->asOf())), CrisisTexts::get('crisisApi.message.cnc', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crisis-monitoring/compute`

- **Route Name**: `crisis-monitoring.compute`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@compute`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new ComputeRollingDscrAndCrisisIndicatorsCommand($this->tenant(), $request->asOf(), 'manual')), CrisisTexts::get('crisisApi.message.computed', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/dashboard`

- **Route Name**: `crisis-monitoring.dashboard`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetCrisisDashboardOverviewQuery($this->tenant(), $request->asOf())), CrisisTexts::get('crisisApi.message.dashboard', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/dossier/pdf`

- **Route Name**: `crisis-monitoring.dossier.pdf`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DossierController@pdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/metadata`

- **Route Name**: `crisis-monitoring.metadata`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@metadata`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['ateco_sections' => array_map(static fn(string $section): array => ['section' => $section, 'label_key' => 'crisisApi.ateco.' . $section], AtecoSection::Sections), 'legal_forms' => array_map(static fn(string $code): array => ['code' => $code, 'label_key' => 'crisisApi.legal_form.' . $code], ['corporation', 'partnership', 'sole_proprietorship']), 'jurisdictions' => array_map(static fn(string $code): array => ['code' => $code, 'label_key' => 'crisisApi.jurisdiction.' . $code], ['IT', 'CH']), 'dscr_bands' => ['red_below' => (string) $settings->dscr_critical_threshold, 'yellow_below' => (string)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/profile`

- **Route Name**: `crisis-monitoring.profile.show`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\ProfileController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CrisisMonitoring\Http\Resources\ProfileResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/crisis-monitoring/profile`

- **Route Name**: `crisis-monitoring.profile.update`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\ProfileController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\ProfileRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `jurisdiction`: `['sometimes', Rule::in(['IT', 'CH'])]`
    - `ateco_code`: `['sometimes', 'nullable', 'string', 'max:12', 'regex:/^\d{2}([.\d]{0,9})$/']`
    - `ateco_section`: `['sometimes', 'nullable', Rule::in(AtecoSection::Sections)]`
    - `legal_form`: `['sometimes', Rule::in(['corporation', 'partnership', 'sole_proprietorship'])]`
    - `employees_count`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:1000000']`
    - `share_capital`: `['sometimes', ...$amount]`
    - `statutory_reserves`: `['sometimes', ...$amount]`
    - `legal_minimum_capital`: `['sometimes', ...$amount]`
    - `prior_year_revenue`: `['sometimes', ...$amount]`
    - `prior_year_inps_contributions`: `['sometimes', ...$amount]`
    - `available_credit_lines`: `['sometimes', ...$amount]`
    - `variable_debt_amount`: `['sometimes', ...$amount]`
    - `total_assets_override`: `['sometimes', ...$amount]`
    - `current_assets_override`: `['sometimes', ...$amount]`
    - `current_liabilities_override`: `['sometimes', ...$amount]`
    - `total_debt_override`: `['sometimes', ...$amount]`
    - `net_equity_override`: `['sometimes', ...$signed]`
    - `revenue_override`: `['sometimes', ...$amount]`
    - `financial_expenses_override`: `['sometimes', ...$amount]`
    - `cash_flow_override`: `['sometimes', ...$signed]`
    - `tax_social_debt_override`: `['sometimes', ...$amount]`
    - `payroll_overdue_30d_amount`: `['sometimes', ...$amount]`
    - `supplier_overdue_90d_amount`: `['sometimes', ...$amount]`
    - `inps_overdue_90d_amount`: `['sometimes', ...$amount]`
    - `inail_overdue_90d_amount`: `['sometimes', ...$amount]`
    - `vat_lipe_unpaid_amount`: `['sometimes', ...$amount]`
    - `ader_entrusted_amount`: `['sometimes', ...$amount]`
    - `assets_going_concern`: `['sometimes', ...$amount]`
    - `assets_liquidation`: `['sometimes', ...$amount]`
    - `total_liabilities_override`: `['sometimes', ...$amount]`
    - `going_concern_probable`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\CrisisMonitoring\Http\Resources\ProfileResource`
  - `__raw__`: `$data`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('employees_count', $attributes))`
  - Branch: `if (array_key_exists('ateco_code', $attributes) && !array_key_exists('ateco_section', $attributes))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/rangruecktritt/required`

- **Route Name**: `crisis-monitoring.rangruecktritt.required`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@required`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($query), CrisisTexts::get('crisisApi.message.rangruecktritt', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crisis-monitoring/stress-test`

- **Route Name**: `crisis-monitoring.stress-test`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\StressTestController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\StressTestRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `revenue_drop_percent`: `['nullable', 'numeric', 'between:0,100']`
    - `dso_delay_days`: `['nullable', 'integer', 'between:0,180']`
    - `interest_rate_bps`: `['nullable', 'integer', 'between:0,2000']`
    - `one_off_outflow_amount`: `['nullable', 'numeric', 'min:0', 'max:999999999999']`
    - `as_of`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new RunCrisisStressTestSimulationCommand($this->tenant(), $request->shock(), $request->asOf())), CrisisTexts::get('crisisApi.message.stress', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/subordinated-loans`

- **Route Name**: `crisis-monitoring.subordinated-loans.index`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CrisisMonitoring\Http\Resources\SubordinatedLoanResource`
  - `id`: `(string) $this->id`
  - `creditor_name`: `(string) $this->creditor_name`
  - `creditor_type`: `(string) $this->creditor_type`
  - `principal`: `(string) $this->principal`
  - `interest_rate`: `(string) $this->interest_rate`
  - `interest_treatment`: `(string) $this->interest_treatment`
  - `agreement_date`: `CarbonImmutable::parse($this->agreement_date)->toDateString()`
  - `effective_from`: `CarbonImmutable::parse($this->effective_from)->toDateString()`
  - `deferral_end_date`: `$this->deferral_end_date === null ? null : CarbonImmutable::parse($this->deferral_end_date)->toDateString()`
  - `scope`: `(string) $this->scope`
  - `status`: `(string) $this->status`
  - `notes`: `$this->notes`
  - `claim_at_horizon`: `$claim['claim']`
  - `accrued_interest`: `$claim['accrued_interest']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/crisis-monitoring/subordinated-loans`

- **Route Name**: `crisis-monitoring.subordinated-loans.store`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\SubordinatedLoanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `creditor_name`: `['required', 'string', 'max:150']`
    - `creditor_type`: `['required', Rule::in(['shareholder', 'third_party'])]`
    - `principal`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `interest_rate`: `['required', 'numeric', 'between:0,100']`
    - `interest_treatment`: `['required', Rule::in(['deferred', 'paid_current'])]`
    - `agreement_date`: `['required', 'date_format:Y-m-d']`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `deferral_end_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `scope`: `['required', Rule::in(['principal', 'principal_and_interest'])]`
    - `status`: `['required', Rule::in(['draft', 'active', 'released'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CrisisMonitoring\Http\Resources\SubordinatedLoanResource`
  - `id`: `(string) $this->id`
  - `creditor_name`: `(string) $this->creditor_name`
  - `creditor_type`: `(string) $this->creditor_type`
  - `principal`: `(string) $this->principal`
  - `interest_rate`: `(string) $this->interest_rate`
  - `interest_treatment`: `(string) $this->interest_treatment`
  - `agreement_date`: `CarbonImmutable::parse($this->agreement_date)->toDateString()`
  - `effective_from`: `CarbonImmutable::parse($this->effective_from)->toDateString()`
  - `deferral_end_date`: `$this->deferral_end_date === null ? null : CarbonImmutable::parse($this->deferral_end_date)->toDateString()`
  - `scope`: `(string) $this->scope`
  - `status`: `(string) $this->status`
  - `notes`: `$this->notes`
  - `claim_at_horizon`: `$claim['claim']`
  - `accrued_interest`: `$claim['accrued_interest']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/crisis-monitoring/subordinated-loans/{id}`

- **Route Name**: `crisis-monitoring.subordinated-loans.update`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\SubordinatedLoanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `creditor_name`: `['required', 'string', 'max:150']`
    - `creditor_type`: `['required', Rule::in(['shareholder', 'third_party'])]`
    - `principal`: `['required', 'numeric', 'gt:0', 'max:999999999999']`
    - `interest_rate`: `['required', 'numeric', 'between:0,100']`
    - `interest_treatment`: `['required', Rule::in(['deferred', 'paid_current'])]`
    - `agreement_date`: `['required', 'date_format:Y-m-d']`
    - `effective_from`: `['required', 'date_format:Y-m-d']`
    - `deferral_end_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:effective_from']`
    - `scope`: `['required', Rule::in(['principal', 'principal_and_interest'])]`
    - `status`: `['required', Rule::in(['draft', 'active', 'released'])]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CrisisMonitoring\Http\Resources\SubordinatedLoanResource`
  - `id`: `(string) $this->id`
  - `creditor_name`: `(string) $this->creditor_name`
  - `creditor_type`: `(string) $this->creditor_type`
  - `principal`: `(string) $this->principal`
  - `interest_rate`: `(string) $this->interest_rate`
  - `interest_treatment`: `(string) $this->interest_treatment`
  - `agreement_date`: `CarbonImmutable::parse($this->agreement_date)->toDateString()`
  - `effective_from`: `CarbonImmutable::parse($this->effective_from)->toDateString()`
  - `deferral_end_date`: `$this->deferral_end_date === null ? null : CarbonImmutable::parse($this->deferral_end_date)->toDateString()`
  - `scope`: `(string) $this->scope`
  - `status`: `(string) $this->status`
  - `notes`: `$this->notes`
  - `claim_at_horizon`: `$claim['claim']`
  - `accrued_interest`: `$claim['accrued_interest']`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/crisis-monitoring/subordinated-loans/{id}`

- **Route Name**: `crisis-monitoring.subordinated-loans.destroy`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,write`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, CrisisTexts::get('crisisApi.message.loan_deleted', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/crisis-monitoring/subordinated-loans/{id}/agreement/pdf`

- **Route Name**: `crisis-monitoring.subordinated-loans.agreement`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\SubordinatedLoanController@agreementPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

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

### `GET|HEAD /api/v1/crisis-monitoring/timeline`

- **Route Name**: `crisis-monitoring.timeline`
- **Action**: `Modules\CrisisMonitoring\Http\Controllers\DashboardController@timeline`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:crisis_monitoring,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CrisisMonitoring\Http\Requests\CrisisQueryRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `horizon`: `['nullable', Rule::in([6, 12])]`
    - `approach`: `['nullable', Rule::in(['treasury', 'operating'])]`
    - `locale`: `['nullable', Rule::in(['it', 'en', 'de', 'fr'])]`
    - `horizon_months`: `['nullable', 'integer', 'between:1,60']`
    - `interest_rate`: `['nullable', 'numeric', 'between:0,100']`
    - `basis`: `['nullable', Rule::in(['going_concern', 'liquidation'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle($query), CrisisTexts::get('crisisApi.message.timeline', CrisisTexts::locale()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

