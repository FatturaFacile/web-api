# Modulo: WITHHOLDING RECIPIENTS

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/withholding-recipients/annual-returns` | `withholding-recipients.annual-returns.index` | `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/annual-returns/export` | `withholding-recipients.annual-returns.export` | `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/annual-returns/generate` | `withholding-recipients.annual-returns.generate` | `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `DELETE` | `/api/v1/withholding-recipients/certificates/{id}` | `withholding-recipients.certificates.destroy` | `Modules\WithholdingRecipients\Http\Controllers\CertificateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/compensations/simulate` | `withholding-recipients.compensations.simulate` | `Modules\WithholdingRecipients\Http\Controllers\CompensationController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients,read` |
| `GET|HEAD` | `/api/v1/withholding-recipients/dashboard` | `withholding-recipients.dashboard` | `Modules\WithholdingRecipients\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/flows/f24` | `withholding-recipients.flows.f24` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@f24` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/flows/f24/export` | `withholding-recipients.flows.f24.export` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@f24Export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/flows/uniemens` | `withholding-recipients.flows.uniemens` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@uniEmens` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/inl-notifications/{id}/cancel` | `withholding-recipients.inl.cancel` | `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/inl-notifications/{id}/download` | `withholding-recipients.inl.download` | `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@download` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/inl-notifications/{id}/mark-sent` | `withholding-recipients.inl.mark-sent` | `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@markSent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/lookups` | `withholding-recipients.lookups` | `Modules\WithholdingRecipients\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/recipients` | `withholding-recipients.recipients.index` | `Modules\WithholdingRecipients\Http\Controllers\RecipientController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/recipients` | `withholding-recipients.recipients.store` | `Modules\WithholdingRecipients\Http\Controllers\RecipientController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/recipients/{id}` | `withholding-recipients.recipients.show` | `Modules\WithholdingRecipients\Http\Controllers\RecipientController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `PUT` | `/api/v1/withholding-recipients/recipients/{id}` | `withholding-recipients.recipients.update` | `Modules\WithholdingRecipients\Http\Controllers\RecipientController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `DELETE` | `/api/v1/withholding-recipients/recipients/{id}` | `withholding-recipients.recipients.destroy` | `Modules\WithholdingRecipients\Http\Controllers\RecipientController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/recipients/{id}/certificates` | `withholding-recipients.certificates.index` | `Modules\WithholdingRecipients\Http\Controllers\CertificateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/recipients/{id}/certificates` | `withholding-recipients.certificates.store` | `Modules\WithholdingRecipients\Http\Controllers\CertificateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/recipients/{id}/inl-notifications` | `withholding-recipients.inl.index` | `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/recipients/{id}/inl-notifications` | `withholding-recipients.inl.store` | `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/recipients/{id}/thresholds` | `withholding-recipients.recipients.thresholds` | `Modules\WithholdingRecipients\Http\Controllers\DashboardController@thresholds` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/settlements` | `withholding-recipients.settlements.index` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/settlements` | `withholding-recipients.settlements.store` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `POST` | `/api/v1/withholding-recipients/settlements/batch` | `withholding-recipients.settlements.batch` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |
| `GET|HEAD` | `/api/v1/withholding-recipients/settlements/{id}` | `withholding-recipients.settlements.show` | `Modules\WithholdingRecipients\Http\Controllers\SettlementController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/withholding-recipients/annual-returns`

- **Route Name**: `withholding-recipients.annual-returns.index`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\AnnualReturnIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', CuAutonomousRecord::class);`
  - **Regole**:
    - `tax_year`: `['nullable', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\CuRecordResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `tax_code`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->tax_code)`
  - `tax_year`: `$this->tax_year`
  - `return_type`: `$this->return_type`
  - `causal`: `$this->causal`
  - `currency`: `$this->currency`
  - `gross_total`: `$this->gross_total`
  - `non_taxable_total`: `$this->non_taxable_total`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `taxable_total`: `$this->taxable_total`
  - `withholding_total`: `$this->withholding_total`
  - `inps_worker_total`: `$this->inps_worker_total`
  - `inps_company_total`: `$this->inps_company_total`
  - `enasarco_total`: `$this->enasarco_total`
  - `avs_total`: `$this->avs_total`
  - `source_tax_total`: `$this->source_tax_total`
  - `settlement_count`: `$this->settlement_count`
  - `status`: `$this->status`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/annual-returns/export`

- **Route Name**: `withholding-recipients.annual-returns.export`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\YearExportRequest`
  - `authorize()`: `return Gate::allows('settle', CuAutonomousRecord::class);`
  - **Regole**:
    - `tax_year`: `['required', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->returns->csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/annual-returns/generate`

- **Route Name**: `withholding-recipients.annual-returns.generate`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\AnnualReturnController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\GenerateAnnualReturnRequest`
  - `authorize()`: `return Gate::allows('settle', CuAutonomousRecord::class);`
  - **Regole**:
    - `tax_year`: `['required', 'integer', 'between:2000,2100']`
    - `recipient_profile_id`: `['nullable', 'uuid', Rule::exists('fiscal_recipient_profiles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\CuRecordResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `tax_code`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->tax_code)`
  - `tax_year`: `$this->tax_year`
  - `return_type`: `$this->return_type`
  - `causal`: `$this->causal`
  - `currency`: `$this->currency`
  - `gross_total`: `$this->gross_total`
  - `non_taxable_total`: `$this->non_taxable_total`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `taxable_total`: `$this->taxable_total`
  - `withholding_total`: `$this->withholding_total`
  - `inps_worker_total`: `$this->inps_worker_total`
  - `inps_company_total`: `$this->inps_company_total`
  - `enasarco_total`: `$this->enasarco_total`
  - `avs_total`: `$this->avs_total`
  - `source_tax_total`: `$this->source_tax_total`
  - `settlement_count`: `$this->settlement_count`
  - `status`: `$this->status`
  - `generated_at`: `$this->generated_at->toIso8601String()`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Service / Action Calls**: `$this->generate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/withholding-recipients/certificates/{id}`

- **Route Name**: `withholding-recipients.certificates.destroy`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\CertificateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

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

### `POST /api/v1/withholding-recipients/compensations/simulate`

- **Route Name**: `withholding-recipients.compensations.simulate`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\CompensationController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients,read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\SimulateCompensationRequest`
  - `authorize()`: `return Gate::allows('viewAny', RecipientProfile::class);`
  - **Regole**:
    - `recipient_profile_id`: `['nullable', 'uuid', Rule::exists('fiscal_recipient_profiles', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `regime`: `['required_without:recipient_profile_id', 'nullable', Rule::enum(RecipientRegime::class)]`
    - `gross_amount`: `['required', 'numeric', 'gt:0', 'max:99999999']`
    - `payment_date`: `['required', 'date']`
    - `service_date`: `['nullable', 'date', 'before_or_equal:payment_date']`
    - `performance_days`: `['nullable', 'integer', 'between:1,366']`
    - `acquisition_expenses`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `birth_date`: `['nullable', 'date']`
    - `tax_code`: `['nullable', 'string', 'max:20']`
    - `enasarco_mandate`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `firr_enabled`: `['sometimes', 'boolean']`
    - `is_cultural_sector`: `['sometimes', 'boolean']`
    - `activity_type`: `['nullable', Rule::enum(ActivityType::class)]`
    - `has_reduced_certificate`: `['sometimes', 'boolean']`
    - `prior_company_income`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `third_party_income`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `prior_avs_base`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `canton`: `['nullable', 'string', 'size:2']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result->toArray())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->calculate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/dashboard`

- **Route Name**: `withholding-recipients.dashboard`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\DashboardRequest`
  - `authorize()`: `return Gate::allows('viewAny', RecipientProfile::class);`
  - **Regole**:
    - `regime`: `['nullable', Rule::enum(RecipientRegime::class)]`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `cu_causal`: `['nullable', Rule::in((array) config('withholding_recipients.cu_causals'))]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `only_alerts`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result['rows'], 'OK', 200, $result['summary'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dashboard->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/flows/f24`

- **Route Name**: `withholding-recipients.flows.f24`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@f24`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\MonthFlowRequest`
  - `authorize()`: `return Gate::allows('settle', RecipientSettlement::class);`
  - **Regole**:
    - `accrual_month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->flows->f24Preview((string) $request->validated('accrual_month')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flows->f24Preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/flows/f24/export`

- **Route Name**: `withholding-recipients.flows.f24.export`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@f24Export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\MonthFlowRequest`
  - `authorize()`: `return Gate::allows('settle', RecipientSettlement::class);`
  - **Regole**:
    - `accrual_month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flows->f24Csv()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/flows/uniemens`

- **Route Name**: `withholding-recipients.flows.uniemens`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@uniEmens`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\MonthFlowRequest`
  - `authorize()`: `return Gate::allows('settle', RecipientSettlement::class);`
  - **Regole**:
    - `accrual_month`: `['required', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->flows->uniEmensXml()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/inl-notifications/{id}/cancel`

- **Route Name**: `withholding-recipients.inl.cancel`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `status`: `$this->status`
  - `work_start_date`: `$this->work_start_date->toDateString()`
  - `work_end_date`: `$this->work_end_date->toDateString()`
  - `activity_description`: `$this->activity_description`
  - `work_place`: `$this->work_place`
  - `estimated_compensation`: `$this->estimated_compensation`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
  - `protocol_reference`: `$this->protocol_reference`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/inl-notifications/{id}/download`

- **Route Name**: `withholding-recipients.inl.download`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@download`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\InlDownloadRequest`
  - `authorize()`: `return Gate::allows('viewAny', RecipientProfile::class);`
  - **Regole**:
    - `format`: `['nullable', 'in:pdf,xml,json']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->pdf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `match ($format) => 'xml'`
  - Branch: `match ($format) => 'json'`
  - Branch: `match ($format) => default`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/inl-notifications/{id}/mark-sent`

- **Route Name**: `withholding-recipients.inl.mark-sent`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@markSent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\MarkInlSentRequest`
  - `authorize()`: `return Gate::allows('manage', OccasionalInlNotification::class);`
  - **Regole**:
    - `protocol_reference`: `['nullable', 'string', 'max:120']`
    - `sent_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `status`: `$this->status`
  - `work_start_date`: `$this->work_start_date->toDateString()`
  - `work_end_date`: `$this->work_end_date->toDateString()`
  - `activity_description`: `$this->activity_description`
  - `work_place`: `$this->work_place`
  - `estimated_compensation`: `$this->estimated_compensation`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
  - `protocol_reference`: `$this->protocol_reference`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->notifications->markSent()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/lookups`

- **Route Name**: `withholding-recipients.lookups`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['regimes' => array_map(static fn(RecipientRegime $regime): array => ['value' => $regime->value, 'jurisdiction' => $regime->jurisdiction()->value, 'currency' => $regime->currency(), 'cu_causal' => $regime->defaultCuCausal()], RecipientRegime::cases()), 'cu_causals' => config('withholding_recipients.cu_causals'), 'activity_types' => array_map(static fn(ActivityType $type): string => $type->value, ActivityType::cases()), 'enasarco_mandates' => array_map(static fn(EnasarcoMandate $mandate): string => $mandate->value, EnasarcoMandate::cases())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/recipients`

- **Route Name**: `withholding-recipients.recipients.index`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\RecipientController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\RecipientResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `display_name`: `$this->display_name`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->regimeEnum()->currency()`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `avs_number`: `$this->avs_number`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `country_of_residence`: `$this->country_of_residence`
  - `canton`: `$this->canton`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `is_cultural_sector`: `(bool) $this->is_cultural_sector`
  - `activity_type`: `$this->activity_type`
  - `cu_causal`: `$this->cu_causal ?? $this->regimeEnum()->defaultCuCausal($this->mandateEnum())`
  - `third_party_ytd_income`: `$this->third_party_ytd_income`
  - `third_party_income_year`: `$this->third_party_income_year`
  - `third_party_declared_on`: `$this->third_party_declared_on?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `certificates`: `CertificateResource::collection($this->whenLoaded('certificates'))`
  - `inl_notifications`: `InlNotificationResource::collection($this->whenLoaded('inlNotifications'))`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\CertificateResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `fiscal_year`: `$this->fiscal_year`
    - `received_on`: `$this->received_on->toDateString()`
    - `valid_from`: `$this->valid_from->toDateString()`
    - `valid_to`: `$this->valid_to->toDateString()`
    - `pec_message_id`: `$this->pec_message_id`
    - `pec_archive_reference`: `$this->pec_archive_reference`
    - `notes`: `$this->notes`
    - `status`: `$status`
    - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `status`: `$this->status`
    - `work_start_date`: `$this->work_start_date->toDateString()`
    - `work_end_date`: `$this->work_end_date->toDateString()`
    - `activity_description`: `$this->activity_description`
    - `work_place`: `$this->work_place`
    - `estimated_compensation`: `$this->estimated_compensation`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
    - `protocol_reference`: `$this->protocol_reference`
    - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/recipients`

- **Route Name**: `withholding-recipients.recipients.store`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\RecipientController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\SaveRecipientRequest`
  - `authorize()`: `return Gate::allows('manage', RecipientProfile::class);`
  - **Regole**:
    - `display_name`: `[$required, 'string', 'max:200']`
    - `regime`: `[$required, Rule::enum(RecipientRegime::class)]`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `tax_code`: `['nullable', 'string', 'max:20', $taxCode]`
    - `vat_number`: `['nullable', 'string', 'max:20']`
    - `avs_number`: `['nullable', 'string', 'max:20']`
    - `birth_date`: `['nullable', 'date', 'before:today']`
    - `country_of_residence`: `['nullable', 'string', 'size:2']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `enasarco_mandate`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `firr_enabled`: `['sometimes', 'boolean']`
    - `is_cultural_sector`: `['sometimes', 'boolean']`
    - `activity_type`: `['nullable', Rule::enum(ActivityType::class)]`
    - `cu_causal`: `['nullable', Rule::in((array) config('withholding_recipients.cu_causals'))]`
    - `third_party_ytd_income`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `third_party_income_year`: `['nullable', 'integer', 'between:2000,2100', 'required_with:third_party_ytd_income']`
    - `third_party_declared_on`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\RecipientResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `display_name`: `$this->display_name`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->regimeEnum()->currency()`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `avs_number`: `$this->avs_number`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `country_of_residence`: `$this->country_of_residence`
  - `canton`: `$this->canton`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `is_cultural_sector`: `(bool) $this->is_cultural_sector`
  - `activity_type`: `$this->activity_type`
  - `cu_causal`: `$this->cu_causal ?? $this->regimeEnum()->defaultCuCausal($this->mandateEnum())`
  - `third_party_ytd_income`: `$this->third_party_ytd_income`
  - `third_party_income_year`: `$this->third_party_income_year`
  - `third_party_declared_on`: `$this->third_party_declared_on?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `certificates`: `CertificateResource::collection($this->whenLoaded('certificates'))`
  - `inl_notifications`: `InlNotificationResource::collection($this->whenLoaded('inlNotifications'))`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\CertificateResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `fiscal_year`: `$this->fiscal_year`
    - `received_on`: `$this->received_on->toDateString()`
    - `valid_from`: `$this->valid_from->toDateString()`
    - `valid_to`: `$this->valid_to->toDateString()`
    - `pec_message_id`: `$this->pec_message_id`
    - `pec_archive_reference`: `$this->pec_archive_reference`
    - `notes`: `$this->notes`
    - `status`: `$status`
    - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `status`: `$this->status`
    - `work_start_date`: `$this->work_start_date->toDateString()`
    - `work_end_date`: `$this->work_end_date->toDateString()`
    - `activity_description`: `$this->activity_description`
    - `work_place`: `$this->work_place`
    - `estimated_compensation`: `$this->estimated_compensation`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
    - `protocol_reference`: `$this->protocol_reference`
    - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/recipients/{id}`

- **Route Name**: `withholding-recipients.recipients.show`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\RecipientController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\RecipientResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `display_name`: `$this->display_name`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->regimeEnum()->currency()`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `avs_number`: `$this->avs_number`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `country_of_residence`: `$this->country_of_residence`
  - `canton`: `$this->canton`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `is_cultural_sector`: `(bool) $this->is_cultural_sector`
  - `activity_type`: `$this->activity_type`
  - `cu_causal`: `$this->cu_causal ?? $this->regimeEnum()->defaultCuCausal($this->mandateEnum())`
  - `third_party_ytd_income`: `$this->third_party_ytd_income`
  - `third_party_income_year`: `$this->third_party_income_year`
  - `third_party_declared_on`: `$this->third_party_declared_on?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `certificates`: `CertificateResource::collection($this->whenLoaded('certificates'))`
  - `inl_notifications`: `InlNotificationResource::collection($this->whenLoaded('inlNotifications'))`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\CertificateResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `fiscal_year`: `$this->fiscal_year`
    - `received_on`: `$this->received_on->toDateString()`
    - `valid_from`: `$this->valid_from->toDateString()`
    - `valid_to`: `$this->valid_to->toDateString()`
    - `pec_message_id`: `$this->pec_message_id`
    - `pec_archive_reference`: `$this->pec_archive_reference`
    - `notes`: `$this->notes`
    - `status`: `$status`
    - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `status`: `$this->status`
    - `work_start_date`: `$this->work_start_date->toDateString()`
    - `work_end_date`: `$this->work_end_date->toDateString()`
    - `activity_description`: `$this->activity_description`
    - `work_place`: `$this->work_place`
    - `estimated_compensation`: `$this->estimated_compensation`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
    - `protocol_reference`: `$this->protocol_reference`
    - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['certificates' => fn($q) => $q->orderByDesc('valid_to'), 'inlNotifications' => fn($q) => $q->orderByDesc('work_start_date')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/withholding-recipients/recipients/{id}`

- **Route Name**: `withholding-recipients.recipients.update`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\RecipientController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\SaveRecipientRequest`
  - `authorize()`: `return Gate::allows('manage', RecipientProfile::class);`
  - **Regole**:
    - `display_name`: `[$required, 'string', 'max:200']`
    - `regime`: `[$required, Rule::enum(RecipientRegime::class)]`
    - `contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)]`
    - `tax_code`: `['nullable', 'string', 'max:20', $taxCode]`
    - `vat_number`: `['nullable', 'string', 'max:20']`
    - `avs_number`: `['nullable', 'string', 'max:20']`
    - `birth_date`: `['nullable', 'date', 'before:today']`
    - `country_of_residence`: `['nullable', 'string', 'size:2']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `enasarco_mandate`: `['nullable', Rule::enum(EnasarcoMandate::class)]`
    - `firr_enabled`: `['sometimes', 'boolean']`
    - `is_cultural_sector`: `['sometimes', 'boolean']`
    - `activity_type`: `['nullable', Rule::enum(ActivityType::class)]`
    - `cu_causal`: `['nullable', Rule::in((array) config('withholding_recipients.cu_causals'))]`
    - `third_party_ytd_income`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `third_party_income_year`: `['nullable', 'integer', 'between:2000,2100', 'required_with:third_party_ytd_income']`
    - `third_party_declared_on`: `['nullable', 'date']`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\RecipientResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `display_name`: `$this->display_name`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->regimeEnum()->currency()`
  - `tax_code`: `$this->tax_code`
  - `vat_number`: `$this->vat_number`
  - `avs_number`: `$this->avs_number`
  - `birth_date`: `$this->birth_date?->toDateString()`
  - `country_of_residence`: `$this->country_of_residence`
  - `canton`: `$this->canton`
  - `enasarco_mandate`: `$this->enasarco_mandate`
  - `firr_enabled`: `(bool) $this->firr_enabled`
  - `is_cultural_sector`: `(bool) $this->is_cultural_sector`
  - `activity_type`: `$this->activity_type`
  - `cu_causal`: `$this->cu_causal ?? $this->regimeEnum()->defaultCuCausal($this->mandateEnum())`
  - `third_party_ytd_income`: `$this->third_party_ytd_income`
  - `third_party_income_year`: `$this->third_party_income_year`
  - `third_party_declared_on`: `$this->third_party_declared_on?->toDateString()`
  - `is_active`: `(bool) $this->is_active`
  - `notes`: `$this->notes`
  - `certificates`: `CertificateResource::collection($this->whenLoaded('certificates'))`
  - `inl_notifications`: `InlNotificationResource::collection($this->whenLoaded('inlNotifications'))`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\CertificateResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `fiscal_year`: `$this->fiscal_year`
    - `received_on`: `$this->received_on->toDateString()`
    - `valid_from`: `$this->valid_from->toDateString()`
    - `valid_to`: `$this->valid_to->toDateString()`
    - `pec_message_id`: `$this->pec_message_id`
    - `pec_archive_reference`: `$this->pec_archive_reference`
    - `notes`: `$this->notes`
    - `status`: `$status`
    - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`
  - **Nested Resource `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`**:
    - `id`: `$this->id`
    - `recipient_profile_id`: `$this->recipient_profile_id`
    - `status`: `$this->status`
    - `work_start_date`: `$this->work_start_date->toDateString()`
    - `work_end_date`: `$this->work_end_date->toDateString()`
    - `activity_description`: `$this->activity_description`
    - `work_place`: `$this->work_place`
    - `estimated_compensation`: `$this->estimated_compensation`
    - `sent_at`: `$this->sent_at?->toIso8601String()`
    - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
    - `protocol_reference`: `$this->protocol_reference`
    - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['regime']) && $data['regime'] !== $profile->regime && RecipientSettlement::query()->where('recipient_profile_id', $profile->id)->exists())`
  - Branch: `if (isset($data['regime']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/withholding-recipients/recipients/{id}`

- **Route Name**: `withholding-recipients.recipients.destroy`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\RecipientController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (RecipientSettlement::query()->where('recipient_profile_id', $profile->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/recipients/{id}/certificates`

- **Route Name**: `withholding-recipients.certificates.index`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\CertificateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `received_on`: `$this->received_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `pec_message_id`: `$this->pec_message_id`
  - `pec_archive_reference`: `$this->pec_archive_reference`
  - `notes`: `$this->notes`
  - `status`: `$status`
  - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/recipients/{id}/certificates`

- **Route Name**: `withholding-recipients.certificates.store`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\CertificateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\SaveCertificateRequest`
  - `authorize()`: `return Gate::allows('manage', AgentReducedWithholdingCert::class);`
  - **Regole**:
    - `fiscal_year`: `['required', 'integer', 'between:2000,2100']`
    - `received_on`: `['required', 'date']`
    - `valid_from`: `['required', 'date']`
    - `valid_to`: `['required', 'date', 'after_or_equal:valid_from']`
    - `pec_message_id`: `['nullable', 'string', 'max:200']`
    - `pec_archive_reference`: `['nullable', 'string', 'max:200']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\CertificateResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `fiscal_year`: `$this->fiscal_year`
  - `received_on`: `$this->received_on->toDateString()`
  - `valid_from`: `$this->valid_from->toDateString()`
  - `valid_to`: `$this->valid_to->toDateString()`
  - `pec_message_id`: `$this->pec_message_id`
  - `pec_archive_reference`: `$this->pec_archive_reference`
  - `notes`: `$this->notes`
  - `status`: `$status`
  - `received_in_time`: `$this->received_on->lessThanOrEqualTo($this->valid_from)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($profile->regime !== 'agent_25bis')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/recipients/{id}/inl-notifications`

- **Route Name**: `withholding-recipients.inl.index`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `status`: `$this->status`
  - `work_start_date`: `$this->work_start_date->toDateString()`
  - `work_end_date`: `$this->work_end_date->toDateString()`
  - `activity_description`: `$this->activity_description`
  - `work_place`: `$this->work_place`
  - `estimated_compensation`: `$this->estimated_compensation`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
  - `protocol_reference`: `$this->protocol_reference`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/recipients/{id}/inl-notifications`

- **Route Name**: `withholding-recipients.inl.store`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\InlNotificationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\GenerateInlNotificationRequest`
  - `authorize()`: `return Gate::allows('manage', OccasionalInlNotification::class);`
  - **Regole**:
    - `work_start_date`: `['required', 'date']`
    - `work_end_date`: `['required', 'date', 'after_or_equal:work_start_date']`
    - `activity_description`: `['required', 'string', 'max:2000']`
    - `work_place`: `['nullable', 'string', 'max:200']`
    - `estimated_compensation`: `['nullable', 'numeric', 'min:0', 'max:99999999']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\InlNotificationResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `status`: `$this->status`
  - `work_start_date`: `$this->work_start_date->toDateString()`
  - `work_end_date`: `$this->work_end_date->toDateString()`
  - `activity_description`: `$this->activity_description`
  - `work_place`: `$this->work_place`
  - `estimated_compensation`: `$this->estimated_compensation`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `sent_before_start`: `$this->sent_at !== null && $this->sent_at->startOfDay()->lessThanOrEqualTo($this->work_start_date->startOfDay())`
  - `protocol_reference`: `$this->protocol_reference`
  - `payload`: `$this->payload`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->generate->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/recipients/{id}/thresholds`

- **Route Name**: `withholding-recipients.recipients.thresholds`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\DashboardController@thresholds`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\DashboardRequest`
  - `authorize()`: `return Gate::allows('viewAny', RecipientProfile::class);`
  - **Regole**:
    - `regime`: `['nullable', Rule::enum(RecipientRegime::class)]`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `cu_causal`: `['nullable', Rule::in((array) config('withholding_recipients.cu_causals'))]`
    - `search`: `['nullable', 'string', 'max:100']`
    - `year`: `['nullable', 'integer', 'between:2000,2100']`
    - `only_alerts`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->thresholds->handle(new GetThresholdProgressQuery($id, $year)), 'OK', 200, ['year' => $year])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->thresholds->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/settlements`

- **Route Name**: `withholding-recipients.settlements.index`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\RegisterIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', RecipientSettlement::class);`
  - **Regole**:
    - `recipient_profile_id`: `['nullable', 'uuid', Rule::exists('fiscal_recipient_profiles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`
    - `regime`: `['nullable', Rule::enum(RecipientRegime::class)]`
    - `jurisdiction`: `['nullable', Rule::enum(Jurisdiction::class)]`
    - `tax_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `accrual_month`: `['nullable', 'regex:/^\d{4}-(0[1-9]|1[0-2])$/']`
    - `per_page`: `['nullable', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `document_number`: `$this->document_number`
  - `service_date`: `$this->service_date->toDateString()`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `tax_year`: `$this->tax_year`
  - `accrual_month`: `$this->accrual_month`
  - `status`: `$this->status`
  - `gross_amount`: `$this->gross_amount`
  - `flat_rate_deduction`: `$this->flat_rate_deduction`
  - `taxable_base`: `$this->taxable_base`
  - `withholding_rate`: `$this->withholding_rate`
  - `irpef_withholding`: `$this->irpef_withholding`
  - `inps_base`: `$this->inps_base`
  - `inps_total`: `$this->inps_total`
  - `inps_worker`: `$this->inps_worker`
  - `inps_company`: `$this->inps_company`
  - `stamp_duty`: `$this->stamp_duty`
  - `enasarco_base`: `$this->enasarco_base`
  - `enasarco_agent`: `$this->enasarco_agent`
  - `enasarco_company`: `$this->enasarco_company`
  - `firr_accrual`: `$this->firr_accrual`
  - `avs_base`: `$this->avs_base`
  - `avs_employee`: `$this->avs_employee`
  - `avs_employer`: `$this->avs_employer`
  - `acquisition_expenses`: `$this->acquisition_expenses`
  - `source_tax`: `$this->source_tax`
  - `non_taxable_amount`: `$this->non_taxable_amount`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `cu_causal`: `$this->cu_causal`
  - `net_payable`: `$this->net_payable`
  - `company_cost`: `$this->company_cost`
  - `f24_due_date`: `$this->f24_due_date?->toDateString()`
  - `f24_lines`: `$this->f24_lines ?? []`
  - `uniemens_required`: `(bool) $this->uniemens_required`
  - `inl_notification_id`: `$this->inl_notification_id`
  - `payment_reference`: `$this->payment_reference`
  - `breakdown`: `$this->breakdown`
  - `warnings`: `$this->warnings ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->register->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/settlements`

- **Route Name**: `withholding-recipients.settlements.store`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\PostPaymentRequest`
  - `authorize()`: `return Gate::allows('settle', RecipientSettlement::class);`
  - **Regole**:
    - `recipient_profile_id`: `['required', 'uuid', Rule::exists('fiscal_recipient_profiles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `document_number`: `$this->document_number`
  - `service_date`: `$this->service_date->toDateString()`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `tax_year`: `$this->tax_year`
  - `accrual_month`: `$this->accrual_month`
  - `status`: `$this->status`
  - `gross_amount`: `$this->gross_amount`
  - `flat_rate_deduction`: `$this->flat_rate_deduction`
  - `taxable_base`: `$this->taxable_base`
  - `withholding_rate`: `$this->withholding_rate`
  - `irpef_withholding`: `$this->irpef_withholding`
  - `inps_base`: `$this->inps_base`
  - `inps_total`: `$this->inps_total`
  - `inps_worker`: `$this->inps_worker`
  - `inps_company`: `$this->inps_company`
  - `stamp_duty`: `$this->stamp_duty`
  - `enasarco_base`: `$this->enasarco_base`
  - `enasarco_agent`: `$this->enasarco_agent`
  - `enasarco_company`: `$this->enasarco_company`
  - `firr_accrual`: `$this->firr_accrual`
  - `avs_base`: `$this->avs_base`
  - `avs_employee`: `$this->avs_employee`
  - `avs_employer`: `$this->avs_employer`
  - `acquisition_expenses`: `$this->acquisition_expenses`
  - `source_tax`: `$this->source_tax`
  - `non_taxable_amount`: `$this->non_taxable_amount`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `cu_causal`: `$this->cu_causal`
  - `net_payable`: `$this->net_payable`
  - `company_cost`: `$this->company_cost`
  - `f24_due_date`: `$this->f24_due_date?->toDateString()`
  - `f24_lines`: `$this->f24_lines ?? []`
  - `uniemens_required`: `(bool) $this->uniemens_required`
  - `inl_notification_id`: `$this->inl_notification_id`
  - `payment_reference`: `$this->payment_reference`
  - `breakdown`: `$this->breakdown`
  - `warnings`: `$this->warnings ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Service / Action Calls**: `$this->post->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/withholding-recipients/settlements/batch`

- **Route Name**: `withholding-recipients.settlements.batch`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WithholdingRecipients\Http\Requests\PostPaymentBatchRequest`
  - `authorize()`: `return Gate::allows('settle', RecipientSettlement::class);`
  - **Regole**:
    - `items`: `['required', 'array', 'min:1', 'max:200']`
    - `items.*.recipient_profile_id`: `['required', 'uuid', Rule::exists('fiscal_recipient_profiles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `document_number`: `$this->document_number`
  - `service_date`: `$this->service_date->toDateString()`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `tax_year`: `$this->tax_year`
  - `accrual_month`: `$this->accrual_month`
  - `status`: `$this->status`
  - `gross_amount`: `$this->gross_amount`
  - `flat_rate_deduction`: `$this->flat_rate_deduction`
  - `taxable_base`: `$this->taxable_base`
  - `withholding_rate`: `$this->withholding_rate`
  - `irpef_withholding`: `$this->irpef_withholding`
  - `inps_base`: `$this->inps_base`
  - `inps_total`: `$this->inps_total`
  - `inps_worker`: `$this->inps_worker`
  - `inps_company`: `$this->inps_company`
  - `stamp_duty`: `$this->stamp_duty`
  - `enasarco_base`: `$this->enasarco_base`
  - `enasarco_agent`: `$this->enasarco_agent`
  - `enasarco_company`: `$this->enasarco_company`
  - `firr_accrual`: `$this->firr_accrual`
  - `avs_base`: `$this->avs_base`
  - `avs_employee`: `$this->avs_employee`
  - `avs_employer`: `$this->avs_employer`
  - `acquisition_expenses`: `$this->acquisition_expenses`
  - `source_tax`: `$this->source_tax`
  - `non_taxable_amount`: `$this->non_taxable_amount`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `cu_causal`: `$this->cu_causal`
  - `net_payable`: `$this->net_payable`
  - `company_cost`: `$this->company_cost`
  - `f24_due_date`: `$this->f24_due_date?->toDateString()`
  - `f24_lines`: `$this->f24_lines ?? []`
  - `uniemens_required`: `(bool) $this->uniemens_required`
  - `inl_notification_id`: `$this->inl_notification_id`
  - `payment_reference`: `$this->payment_reference`
  - `breakdown`: `$this->breakdown`
  - `warnings`: `$this->warnings ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Service / Action Calls**: `$this->postBatch->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/withholding-recipients/settlements/{id}`

- **Route Name**: `withholding-recipients.settlements.show`
- **Action**: `Modules\WithholdingRecipients\Http\Controllers\SettlementController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:withholding_recipients`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\WithholdingRecipients\Http\Resources\SettlementResource`
  - `id`: `$this->id`
  - `recipient_profile_id`: `$this->recipient_profile_id`
  - `recipient_name`: `$this->whenLoaded('profile', fn(): ?string => $this->profile?->display_name)`
  - `regime`: `$this->regime`
  - `jurisdiction`: `$this->jurisdiction`
  - `currency`: `$this->currency`
  - `document_number`: `$this->document_number`
  - `service_date`: `$this->service_date->toDateString()`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `tax_year`: `$this->tax_year`
  - `accrual_month`: `$this->accrual_month`
  - `status`: `$this->status`
  - `gross_amount`: `$this->gross_amount`
  - `flat_rate_deduction`: `$this->flat_rate_deduction`
  - `taxable_base`: `$this->taxable_base`
  - `withholding_rate`: `$this->withholding_rate`
  - `irpef_withholding`: `$this->irpef_withholding`
  - `inps_base`: `$this->inps_base`
  - `inps_total`: `$this->inps_total`
  - `inps_worker`: `$this->inps_worker`
  - `inps_company`: `$this->inps_company`
  - `stamp_duty`: `$this->stamp_duty`
  - `enasarco_base`: `$this->enasarco_base`
  - `enasarco_agent`: `$this->enasarco_agent`
  - `enasarco_company`: `$this->enasarco_company`
  - `firr_accrual`: `$this->firr_accrual`
  - `avs_base`: `$this->avs_base`
  - `avs_employee`: `$this->avs_employee`
  - `avs_employer`: `$this->avs_employer`
  - `acquisition_expenses`: `$this->acquisition_expenses`
  - `source_tax`: `$this->source_tax`
  - `non_taxable_amount`: `$this->non_taxable_amount`
  - `non_taxable_code`: `$this->non_taxable_code`
  - `cu_causal`: `$this->cu_causal`
  - `net_payable`: `$this->net_payable`
  - `company_cost`: `$this->company_cost`
  - `f24_due_date`: `$this->f24_due_date?->toDateString()`
  - `f24_lines`: `$this->f24_lines ?? []`
  - `uniemens_required`: `(bool) $this->uniemens_required`
  - `inl_notification_id`: `$this->inl_notification_id`
  - `payment_reference`: `$this->payment_reference`
  - `breakdown`: `$this->breakdown`
  - `warnings`: `$this->warnings ?? []`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'profile'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

