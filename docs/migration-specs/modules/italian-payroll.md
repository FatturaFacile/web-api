# Modulo: ITALIAN PAYROLL

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/italian-payroll/causal-mappings` | `italian-payroll.causal-mappings` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@saveCausalMappings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `PUT` | `/api/v1/italian-payroll/gl-accounts` | `italian-payroll.gl-accounts` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@saveGlAccounts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `GET|HEAD` | `/api/v1/italian-payroll/my-payslips` | `italian-payroll.my-payslips` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@myPayslips` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll_self` |
| `POST` | `/api/v1/italian-payroll/my-payslips/{distributionId}/open` | `italian-payroll.my-payslips.open` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@openMyPayslip` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll_self` |
| `GET|HEAD` | `/api/v1/italian-payroll/periods` | `italian-payroll.periods.index` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods` | `italian-payroll.periods.store` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `GET|HEAD` | `/api/v1/italian-payroll/periods/{id}` | `italian-payroll.periods.show` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/accounting-import` | `italian-payroll.periods.accounting` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@importAccounting` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/cedolini` | `italian-payroll.periods.cedolini` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@importCedolini` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `GET|HEAD` | `/api/v1/italian-payroll/periods/{id}/download-audit` | `italian-payroll.periods.audit` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@downloadAudit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/export` | `italian-payroll.periods.export` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@exportAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `GET|HEAD` | `/api/v1/italian-payroll/periods/{id}/f24` | `italian-payroll.periods.f24` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/mark-paid` | `italian-payroll.periods.paid` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@markPaid` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/sepa` | `italian-payroll.periods.sepa` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@sepa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `POST` | `/api/v1/italian-payroll/periods/{id}/validate` | `italian-payroll.periods.validate` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@validateAttendance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |
| `GET|HEAD` | `/api/v1/italian-payroll/tfr-ledger` | `italian-payroll.tfr-ledger` | `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@tfrLedger` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/italian-payroll/causal-mappings`

- **Route Name**: `italian-payroll.causal-mappings`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@saveCausalMappings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\SaveCausalMappingsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consultant_format`: `['required', Rule::enum(ConsultantFormat::class)]`
    - `mappings`: `['required', 'array', 'min:1']`
    - `mappings.*.causal_code`: `['required', Rule::enum(CausalCode::class), 'distinct']`
    - `mappings.*.external_code`: `['required', 'string', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(CausalMapping::query()->where('consultant_format', $data['consultant_format'])->pluck('external_code', 'causal_code')->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/italian-payroll/gl-accounts`

- **Route Name**: `italian-payroll.gl-accounts`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@saveGlAccounts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\SaveGlAccountsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `accounts`: `['required', 'array', 'min:1']`
    - `accounts.*.role`: `['required', Rule::enum(GlRole::class), 'distinct']`
    - `accounts.*.account_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(GlAccountSetting::query()->pluck('account_id', 'role')->all())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-payroll/my-payslips`

- **Route Name**: `italian-payroll.my-payslips`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@myPayslips`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll_self`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($vault->list((string) $this->actorId())))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/my-payslips/{distributionId}/open`

- **Route Name**: `italian-payroll.my-payslips.open`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@openMyPayslip`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll_self`

#### Parametri di Route e Query String
- **Route Params**: `distributionId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\OpenPayslipRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_kind`: `['required', Rule::in(['cedolino', 'cu'])]`
    - `biometric_confirmed`: `['nullable', 'boolean']`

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

### `GET|HEAD /api/v1/italian-payroll/periods`

- **Route Name**: `italian-payroll.periods.index`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\ItalianPayroll\Presentation\Http\Resources\PayrollPeriodResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `include_tredicesima`: `$this->include_tredicesima`
  - `include_quattordicesima`: `$this->include_quattordicesima`
  - `status`: `$this->status->value`
  - `export_format`: `$this->export_format`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `validation_report`: `$this->validation_report_json`
  - `accounting_imported`: `$this->postedAccounting()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods`

- **Route Name**: `italian-payroll.periods.store`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\StorePayrollPeriodRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`
    - `include_tredicesima`: `['nullable', 'boolean']`
    - `include_quattordicesima`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\ItalianPayroll\Presentation\Http\Resources\PayrollPeriodResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `include_tredicesima`: `$this->include_tredicesima`
  - `include_quattordicesima`: `$this->include_quattordicesima`
  - `status`: `$this->status->value`
  - `export_format`: `$this->export_format`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `validation_report`: `$this->validation_report_json`
  - `accounting_imported`: `$this->postedAccounting()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($exists)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-payroll/periods/{id}`

- **Route Name**: `italian-payroll.periods.show`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\ItalianPayroll\Presentation\Http\Resources\PayrollPeriodResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `include_tredicesima`: `$this->include_tredicesima`
  - `include_quattordicesima`: `$this->include_quattordicesima`
  - `status`: `$this->status->value`
  - `export_format`: `$this->export_format`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `validation_report`: `$this->validation_report_json`
  - `accounting_imported`: `$this->postedAccounting()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods/{id}/accounting-import`

- **Route Name**: `italian-payroll.periods.accounting`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@importAccounting`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\ImportAccountingRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `total_gross_wages`: `$amount`
    - `inps_employee_withholding`: `$amount`
    - `inps_employer_contribution`: `$amount`
    - `irpef_withholding`: `$amount`
    - `regional_municipal_addizionali`: `$amount`
    - `tfr_monthly_accrual`: `$amount`
    - `tfr_fondo_tesoreria_or_previdenza`: `$amount`
    - `inail_accrual`: `['nullable', 'numeric', 'min:0', 'decimal:0,2']`
    - `net_payable`: `$amount`
    - `company_id`: `['nullable', 'uuid']`
    - `employee_nets`: `['nullable', 'array']`
    - `employee_nets.*.employee_id`: `['required', 'uuid']`
    - `employee_nets.*.net_amount`: `$amount`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['id' => (string) $import->id, 'gl_journal_entry_id' => $import->gl_journal_entry_id, 'net_payable' => (string) $import->net_payable], 'Prospetto contabile registrato', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods/{id}/cedolini`

- **Route Name**: `italian-payroll.periods.cedolini`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@importCedolini`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\ImportCedoliniRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `bundle_pdf`: `['required', 'file', 'mimes:pdf', 'max:51200']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new ImportCedoliniPdfBundleCommand($id, $pdf, $this->actorId()))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-payroll/periods/{id}/download-audit`

- **Route Name**: `italian-payroll.periods.audit`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@downloadAudit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->downloadAudit(new GetEmployeeCedolinoDownloadAuditQuery($id, request()->query('employee_id') ? (string) request()->query('employee_id') : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods/{id}/export`

- **Route Name**: `italian-payroll.periods.export`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@exportAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\ExportAttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consultant_format`: `['required', Rule::enum(ConsultantFormat::class)]`
    - `company_code`: `['required', 'string', 'max:6', 'regex:/^[A-Za-z0-9]+$/']`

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

### `GET|HEAD /api/v1/italian-payroll/periods/{id}/f24`

- **Route Name**: `italian-payroll.periods.f24`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($queries->f24Summary(new GetF24PayrollTaxSummaryQuery($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods/{id}/mark-paid`

- **Route Name**: `italian-payroll.periods.paid`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@markPaid`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\MarkPeriodPaidRequest`
  - `authorize()`: `return true;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\ItalianPayroll\Presentation\Http\Resources\PayrollPeriodResource`
  - `id`: `$this->id`
  - `legal_entity_id`: `$this->legal_entity_id`
  - `year`: `$this->year`
  - `month`: `$this->month`
  - `include_tredicesima`: `$this->include_tredicesima`
  - `include_quattordicesima`: `$this->include_quattordicesima`
  - `status`: `$this->status->value`
  - `export_format`: `$this->export_format`
  - `validated_at`: `$this->validated_at?->toIso8601String()`
  - `exported_at`: `$this->exported_at?->toIso8601String()`
  - `paid_at`: `$this->paid_at?->toIso8601String()`
  - `validation_report`: `$this->validation_report_json`
  - `accounting_imported`: `$this->postedAccounting()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: Sì (`DB::transaction`)
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!PayrollAccountingImport::query()->where('payroll_period_id', $period->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/italian-payroll/periods/{id}/sepa`

- **Route Name**: `italian-payroll.periods.sepa`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@sepa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\GenerateSepaRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `debtor_name`: `['required', 'string', 'max:70']`
    - `debtor_iban`: `['required', 'string', 'max:34']`
    - `debtor_bic`: `['nullable', 'string', 'regex:/^[A-Za-z]{6}[A-Za-z0-9]{2}([A-Za-z0-9]{3})?$/']`
    - `execution_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:today']`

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

### `POST /api/v1/italian-payroll/periods/{id}/validate`

- **Route Name**: `italian-payroll.periods.validate`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@validateAttendance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\ValidateAttendanceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `fringe_benefits`: `['nullable', 'array']`
    - `fringe_benefits.*.employee_id`: `['required', 'uuid']`
    - `fringe_benefits.*.amount`: `['required', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($handler->handle(new ValidateMonthlyLulAttendanceCommand($id, $this->actorId(), $fringe))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/italian-payroll/tfr-ledger`

- **Route Name**: `italian-payroll.tfr-ledger`
- **Action**: `Modules\ItalianPayroll\Presentation\Http\Controllers\ItalianPayrollController@tfrLedger`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:italian_payroll`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\ItalianPayroll\Presentation\Http\Requests\TfrLedgerRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `legal_entity_id`: `['nullable', 'uuid']`
    - `foi_percent`: `['nullable', 'numeric', 'between:-5,30']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($queries->tfrLedger(new GetTfrAccrualLedgerQuery((int) $data['year'], $data['legal_entity_id'] ?? null, isset($data['foi_percent']) ? (string) $data['foi_percent'] : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

