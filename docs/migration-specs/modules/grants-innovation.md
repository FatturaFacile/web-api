# Modulo: GRANTS INNOVATION

Totale endpoint: **46**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/grants/dashboard` | `grants.dashboard` | `Modules\GrantsInnovation\Http\Controllers\DictionaryController@dashboard` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/dictionary` | `grants.dictionary` | `Modules\GrantsInnovation\Http\Controllers\DictionaryController@dictionary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/dossiers` | `grants.dossiers.index` | `Modules\GrantsInnovation\Http\Controllers\DossierController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/simulate` | `grants.dossiers.simulate` | `Modules\GrantsInnovation\Http\Controllers\DossierController@simulate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/dossiers/{id}` | `grants.dossiers.show` | `Modules\GrantsInnovation\Http\Controllers\DossierController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `PUT` | `/api/v1/grants/dossiers/{id}` | `grants.dossiers.update` | `Modules\GrantsInnovation\Http\Controllers\DossierController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/auditor-certification` | `grants.dossiers.auditor` | `Modules\GrantsInnovation\Http\Controllers\DossierController@auditor` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/close` | `grants.dossiers.close` | `Modules\GrantsInnovation\Http\Controllers\DossierController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/dossiers/{id}/deferred-income` | `grants.dossiers.deferred-income` | `Modules\GrantsInnovation\Http\Controllers\DossierController@deferredIncome` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/ex-ante` | `grants.dossiers.ex-ante` | `Modules\GrantsInnovation\Http\Controllers\DossierController@exAnte` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/ex-post` | `grants.dossiers.ex-post` | `Modules\GrantsInnovation\Http\Controllers\DossierController@exPost` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/interconnection` | `grants.dossiers.interconnection` | `Modules\GrantsInnovation\Http\Controllers\DossierController@interconnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/dossiers/{id}/pillars` | `grants.dossiers.pillars` | `Modules\GrantsInnovation\Http\Controllers\DossierController@pillars` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/post-accounting` | `grants.dossiers.post-accounting` | `Modules\GrantsInnovation\Http\Controllers\DossierController@postAccounting` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/dossiers/{id}/sync` | `grants.dossiers.sync` | `Modules\GrantsInnovation\Http\Controllers\DossierController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/f24-ceilings` | `grants.f24-ceilings.index` | `Modules\GrantsInnovation\Http\Controllers\F24CeilingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/f24-ceilings/{id}/utilize` | `grants.f24-ceilings.utilize` | `Modules\GrantsInnovation\Http\Controllers\F24CeilingController@utilize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/invoice-checks` | `grants.invoice-checks.index` | `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/invoice-checks/scan` | `grants.invoice-checks.scan` | `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@scan` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/invoice-checks/{id}` | `grants.invoice-checks.show` | `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/invoice-checks/{id}/regularization` | `grants.invoice-checks.regularize` | `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@regularize` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/invoice-checks/{id}/regularization/complete` | `grants.invoice-checks.regularization-complete` | `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@completeRegularization` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects` | `grants.projects.index` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/projects` | `grants.projects.store` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects/{id}` | `grants.projects.show` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `PUT` | `/api/v1/grants/projects/{id}` | `grants.projects.update` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `DELETE` | `/api/v1/grants/projects/{id}` | `grants.projects.destroy` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects/{id}/balance` | `grants.projects.balance` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@balance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/projects/{id}/dossiers` | `grants.dossiers.store` | `Modules\GrantsInnovation\Http\Controllers\DossierController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects/{id}/innosuisse-export` | `grants.projects.innosuisse-export` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@innosuisseExport` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects/{id}/milestones` | `grants.milestones.index` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@milestones` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/projects/{id}/milestones` | `grants.milestones.store` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@storeMilestone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `PUT` | `/api/v1/grants/projects/{id}/milestones/{milestoneId}` | `grants.milestones.update` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@updateMilestone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/projects/{id}/partner-payments` | `grants.partner-payments.index` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@partnerPayments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/projects/{id}/partner-payments` | `grants.partner-payments.store` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@storePartnerPayment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/projects/{id}/purchase-orders` | `grants.projects.purchase-orders` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@linkPurchaseOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/purchase-orders/{id}/annotation` | `grants.purchase-orders.annotation` | `Modules\GrantsInnovation\Http\Controllers\ProjectController@annotation` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/timesheets` | `grants.timesheets.index` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/timesheets` | `grants.timesheets.store` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/timesheets/matrix` | `grants.timesheets.matrix` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `GET|HEAD` | `/api/v1/grants/timesheets/{id}` | `grants.timesheets.show` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `PUT` | `/api/v1/grants/timesheets/{id}` | `grants.timesheets.update` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `DELETE` | `/api/v1/grants/timesheets/{id}` | `grants.timesheets.destroy` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/timesheets/{id}/certify` | `grants.timesheets.certify` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@certify` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/timesheets/{id}/sign` | `grants.timesheets.sign` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@sign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |
| `POST` | `/api/v1/grants/timesheets/{id}/submit` | `grants.timesheets.submit` | `Modules\GrantsInnovation\Http\Controllers\TimesheetController@submit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/grants/dashboard`

- **Route Name**: `grants.dashboard`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DictionaryController@dashboard`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->run(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/dictionary`

- **Route Name**: `grants.dictionary`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DictionaryController@dictionary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['locale' => $dictionary->language(), 'texts' => $dictionary->texts(), 'catalogs' => $reference->catalogs()], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/dossiers`

- **Route Name**: `grants.dossiers.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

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

### `POST /api/v1/grants/dossiers/simulate`

- **Route Name**: `grants.dossiers.simulate`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@simulate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveDossierRequest`
  - **Regole**:
    - `fixed_asset_id`: `['nullable', 'uuid']`
    - `iot_device_id`: `['nullable', 'uuid']`
    - `investment_amount`: `['required', 'numeric', 'min:0', 'max:50000000000']`
    - `pv_investment_amount`: `['nullable', 'numeric', 'min:0']`
    - `energy_reduction_facility_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_reduction_process_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_savings_tep`: `['nullable', 'numeric', 'min:0']`
    - `pv_module_enea_registry_tier`: `['nullable', Rule::enum(PvTier::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->simulate($request->validated()), $this->message('simulated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/dossiers/{id}`

- **Route Name**: `grants.dossiers.show`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/grants/dossiers/{id}`

- **Route Name**: `grants.dossiers.update`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveDossierRequest`
  - **Regole**:
    - `fixed_asset_id`: `['nullable', 'uuid']`
    - `iot_device_id`: `['nullable', 'uuid']`
    - `investment_amount`: `['required', 'numeric', 'min:0', 'max:50000000000']`
    - `pv_investment_amount`: `['nullable', 'numeric', 'min:0']`
    - `energy_reduction_facility_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_reduction_process_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_savings_tep`: `['nullable', 'numeric', 'min:0']`
    - `pv_module_enea_registry_tier`: `['nullable', Rule::enum(PvTier::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/auditor-certification`

- **Route Name**: `grants.dossiers.auditor`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@auditor`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\AuditorCertificationRequest`
  - **Regole**:
    - `reference`: `['required', 'string', 'max:80']`
    - `date`: `['required', 'date']`
    - `certified`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/close`

- **Route Name**: `grants.dossiers.close`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/dossiers/{id}/deferred-income`

- **Route Name**: `grants.dossiers.deferred-income`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@deferredIncome`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DeferredIncomeResource`
  - `id`: `(string) $this->id`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `asset_depreciation_rate_pct`: `is_numeric($this->asset_depreciation_rate_pct) ? (float) $this->asset_depreciation_rate_pct : null`
  - `asset_depreciation_amount`: `is_numeric($this->asset_depreciation_amount) ? (float) $this->asset_depreciation_amount : null`
  - `grant_revenue_recognized_amount`: `is_numeric($this->grant_revenue_recognized_amount) ? (float) $this->grant_revenue_recognized_amount : null`
  - `remaining_deferred_income_balance`: `is_numeric($this->remaining_deferred_income_balance) ? (float) $this->remaining_deferred_income_balance : null`
  - `journal_entry_id`: `filled($this->journal_entry_id) ? (string) $this->journal_entry_id : null`
  - `is_posted`: `$this->is_posted`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/ex-ante`

- **Route Name**: `grants.dossiers.ex-ante`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@exAnte`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\GseCommunicationRequest`
  - **Regole**:
    - `protocol`: `['required', 'string', 'max:80']`
    - `date`: `['required', 'date']`
    - `status`: `['required', Rule::enum(GseStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/ex-post`

- **Route Name**: `grants.dossiers.ex-post`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@exPost`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\GseCommunicationRequest`
  - **Regole**:
    - `protocol`: `['required', 'string', 'max:80']`
    - `date`: `['required', 'date']`
    - `status`: `['required', Rule::enum(GseStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/interconnection`

- **Route Name**: `grants.dossiers.interconnection`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@interconnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\InterconnectionRequest`
  - **Regole**:
    - `date`: `['required', 'date']`
    - `verified`: `['required', 'boolean']`
    - `iot_device_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/dossiers/{id}/pillars`

- **Route Name**: `grants.dossiers.pillars`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@pillars`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->pillars($dossier), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/post-accounting`

- **Route Name**: `grants.dossiers.post-accounting`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@postAccounting`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($command->handle($id, $this->userId(), is_numeric($year) ? (int) $year : null), $this->message('accounting_posted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/dossiers/{id}/sync`

- **Route Name**: `grants.dossiers.sync`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SyncAccountingRequest`
  - **Regole**:
    - `first_quota_year`: `['nullable', 'integer', 'between:2000,2100']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DeferredIncomeResource`
  - `id`: `(string) $this->id`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `fiscal_year`: `$this->fiscal_year`
  - `asset_depreciation_rate_pct`: `is_numeric($this->asset_depreciation_rate_pct) ? (float) $this->asset_depreciation_rate_pct : null`
  - `asset_depreciation_amount`: `is_numeric($this->asset_depreciation_amount) ? (float) $this->asset_depreciation_amount : null`
  - `grant_revenue_recognized_amount`: `is_numeric($this->grant_revenue_recognized_amount) ? (float) $this->grant_revenue_recognized_amount : null`
  - `remaining_deferred_income_balance`: `is_numeric($this->remaining_deferred_income_balance) ? (float) $this->remaining_deferred_income_balance : null`
  - `journal_entry_id`: `filled($this->journal_entry_id) ? (string) $this->journal_entry_id : null`
  - `is_posted`: `$this->is_posted`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\QuotaResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `tax_code`: `$this->tax_code`
  - `installment_year`: `$this->installment_year`
  - `installment_number`: `$this->installment_number`
  - `total_installments`: `$this->total_installments`
  - `allocated_quota_amount`: `is_numeric($this->allocated_quota_amount) ? (float) $this->allocated_quota_amount : null`
  - `utilized_amount`: `is_numeric($this->utilized_amount) ? (float) $this->utilized_amount : null`
  - `available_balance`: `is_numeric($this->available_balance) ? (float) $this->available_balance : null`
  - `unlock_condition_met`: `$this->unlock_condition_met`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/f24-ceilings`

- **Route Name**: `grants.f24-ceilings.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\F24CeilingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\QuotaResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `tax_code`: `$this->tax_code`
  - `installment_year`: `$this->installment_year`
  - `installment_number`: `$this->installment_number`
  - `total_installments`: `$this->total_installments`
  - `allocated_quota_amount`: `is_numeric($this->allocated_quota_amount) ? (float) $this->allocated_quota_amount : null`
  - `utilized_amount`: `is_numeric($this->utilized_amount) ? (float) $this->utilized_amount : null`
  - `available_balance`: `is_numeric($this->available_balance) ? (float) $this->available_balance : null`
  - `unlock_condition_met`: `$this->unlock_condition_met`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/f24-ceilings/{id}/utilize`

- **Route Name**: `grants.f24-ceilings.utilize`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\F24CeilingController@utilize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\UtilizeQuotaRequest`
  - **Regole**:
    - `amount`: `['required', 'numeric', 'min:0.01']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\QuotaResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `tax_code`: `$this->tax_code`
  - `installment_year`: `$this->installment_year`
  - `installment_number`: `$this->installment_number`
  - `total_installments`: `$this->total_installments`
  - `allocated_quota_amount`: `is_numeric($this->allocated_quota_amount) ? (float) $this->allocated_quota_amount : null`
  - `utilized_amount`: `is_numeric($this->utilized_amount) ? (float) $this->utilized_amount : null`
  - `available_balance`: `is_numeric($this->available_balance) ? (float) $this->available_balance : null`
  - `unlock_condition_met`: `$this->unlock_condition_met`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/invoice-checks`

- **Route Name**: `grants.invoice-checks.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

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

### `POST /api/v1/grants/invoice-checks/scan`

- **Route Name**: `grants.invoice-checks.scan`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@scan`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\ScanInvoiceRequest`
  - **Regole**:
    - `project_id`: `['required', 'uuid']`
    - `xml`: `['required', 'string', 'max:5000000']`
    - `dossier_id`: `['nullable', 'uuid']`
    - `purchase_order_id`: `['nullable', 'uuid']`
    - `inbound_invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\InvoiceCheckResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `purchase_order_id`: `filled($this->purchase_order_id) ? (string) $this->purchase_order_id : null`
  - `inbound_invoice_id`: `filled($this->inbound_invoice_id) ? (string) $this->inbound_invoice_id : null`
  - `invoice_number`: `$this->invoice_number`
  - `supplier_name`: `$this->supplier_name`
  - `expected_cup_code`: `$this->expected_cup_code`
  - `expected_statutory_clause`: `$this->expected_statutory_clause`
  - `cup_found`: `$this->cup_found`
  - `clause_found`: `$this->clause_found`
  - `xml_matched_fields`: `$this->xml_matched_fields`
  - `xml_snippet`: `$this->xml_snippet`
  - `compliance_status`: `$this->compliance_status->value`
  - `regularization_document_type`: `$this->regularization_document_type`
  - `regularization_notes`: `$this->regularization_notes`
  - `regularization_draft`: `$this->regularization_draft`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolved_by`: `filled($this->resolved_by) ? (string) $this->resolved_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/invoice-checks/{id}`

- **Route Name**: `grants.invoice-checks.show`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\InvoiceCheckResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `purchase_order_id`: `filled($this->purchase_order_id) ? (string) $this->purchase_order_id : null`
  - `inbound_invoice_id`: `filled($this->inbound_invoice_id) ? (string) $this->inbound_invoice_id : null`
  - `invoice_number`: `$this->invoice_number`
  - `supplier_name`: `$this->supplier_name`
  - `expected_cup_code`: `$this->expected_cup_code`
  - `expected_statutory_clause`: `$this->expected_statutory_clause`
  - `cup_found`: `$this->cup_found`
  - `clause_found`: `$this->clause_found`
  - `xml_matched_fields`: `$this->xml_matched_fields`
  - `xml_snippet`: `$this->xml_snippet`
  - `compliance_status`: `$this->compliance_status->value`
  - `regularization_document_type`: `$this->regularization_document_type`
  - `regularization_notes`: `$this->regularization_notes`
  - `regularization_draft`: `$this->regularization_draft`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolved_by`: `filled($this->resolved_by) ? (string) $this->resolved_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/invoice-checks/{id}/regularization`

- **Route Name**: `grants.invoice-checks.regularize`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@regularize`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\RegularizationRequest`
  - **Regole**:
    - `document_type`: `['required', Rule::in(RegularizationPlanner::DOCUMENT_TYPES)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\InvoiceCheckResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `purchase_order_id`: `filled($this->purchase_order_id) ? (string) $this->purchase_order_id : null`
  - `inbound_invoice_id`: `filled($this->inbound_invoice_id) ? (string) $this->inbound_invoice_id : null`
  - `invoice_number`: `$this->invoice_number`
  - `supplier_name`: `$this->supplier_name`
  - `expected_cup_code`: `$this->expected_cup_code`
  - `expected_statutory_clause`: `$this->expected_statutory_clause`
  - `cup_found`: `$this->cup_found`
  - `clause_found`: `$this->clause_found`
  - `xml_matched_fields`: `$this->xml_matched_fields`
  - `xml_snippet`: `$this->xml_snippet`
  - `compliance_status`: `$this->compliance_status->value`
  - `regularization_document_type`: `$this->regularization_document_type`
  - `regularization_notes`: `$this->regularization_notes`
  - `regularization_draft`: `$this->regularization_draft`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolved_by`: `filled($this->resolved_by) ? (string) $this->resolved_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/invoice-checks/{id}/regularization/complete`

- **Route Name**: `grants.invoice-checks.regularization-complete`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\InvoiceCheckController@completeRegularization`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\CompleteRegularizationRequest`
  - **Regole**:
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\InvoiceCheckResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `dossier_id`: `filled($this->dossier_id) ? (string) $this->dossier_id : null`
  - `purchase_order_id`: `filled($this->purchase_order_id) ? (string) $this->purchase_order_id : null`
  - `inbound_invoice_id`: `filled($this->inbound_invoice_id) ? (string) $this->inbound_invoice_id : null`
  - `invoice_number`: `$this->invoice_number`
  - `supplier_name`: `$this->supplier_name`
  - `expected_cup_code`: `$this->expected_cup_code`
  - `expected_statutory_clause`: `$this->expected_statutory_clause`
  - `cup_found`: `$this->cup_found`
  - `clause_found`: `$this->clause_found`
  - `xml_matched_fields`: `$this->xml_matched_fields`
  - `xml_snippet`: `$this->xml_snippet`
  - `compliance_status`: `$this->compliance_status->value`
  - `regularization_document_type`: `$this->regularization_document_type`
  - `regularization_notes`: `$this->regularization_notes`
  - `regularization_draft`: `$this->regularization_draft`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `resolved_by`: `filled($this->resolved_by) ? (string) $this->resolved_by : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects`

- **Route Name**: `grants.projects.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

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

### `POST /api/v1/grants/projects`

- **Route Name**: `grants.projects.store`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveProjectRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `title`: `[$required, 'string', 'max:255']`
    - `project_type`: `[$required, Rule::enum(ProjectType::class)]`
    - `cup_code`: `['nullable', 'string', 'max:15', 'regex:/^[A-Za-z0-9]{10,15}$/']`
    - `granting_authority`: `[$required, 'string', 'max:30']`
    - `external_portal_ref`: `['nullable', 'string', 'max:80']`
    - `statutory_clause_template`: `['nullable', 'string', 'max:2000']`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `total_approved_budget`: `['nullable', 'numeric', 'min:0']`
    - `approved_grant_amount`: `['nullable', 'numeric', 'min:0']`
    - `cash_contribution_budget`: `['nullable', 'numeric', 'min:0']`
    - `in_kind_contribution_budget`: `['nullable', 'numeric', 'min:0']`
    - `double_dipping_strict_lock`: `['nullable', 'boolean']`
    - `project_manager_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `status`: `['sometimes', Rule::enum(ProjectStatus::class)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\ProjectResource`
  - `id`: `(string) $this->id`
  - `company_id`: `filled($this->company_id) ? (string) $this->company_id : null`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `project_type`: `$this->project_type->value`
  - `cup_code`: `$this->cup_code`
  - `granting_authority`: `$this->granting_authority`
  - `external_portal_ref`: `$this->external_portal_ref`
  - `statutory_clause_template`: `$this->statutory_clause_template`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_approved_budget`: `is_numeric($this->total_approved_budget) ? (float) $this->total_approved_budget : null`
  - `approved_grant_amount`: `is_numeric($this->approved_grant_amount) ? (float) $this->approved_grant_amount : null`
  - `cash_contribution_budget`: `is_numeric($this->cash_contribution_budget) ? (float) $this->cash_contribution_budget : null`
  - `in_kind_contribution_budget`: `is_numeric($this->in_kind_contribution_budget) ? (float) $this->in_kind_contribution_budget : null`
  - `double_dipping_strict_lock`: `$this->double_dipping_strict_lock`
  - `project_manager_user_id`: `$this->project_manager_user_id`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects/{id}`

- **Route Name**: `grants.projects.show`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\ProjectResource`
  - `id`: `(string) $this->id`
  - `company_id`: `filled($this->company_id) ? (string) $this->company_id : null`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `project_type`: `$this->project_type->value`
  - `cup_code`: `$this->cup_code`
  - `granting_authority`: `$this->granting_authority`
  - `external_portal_ref`: `$this->external_portal_ref`
  - `statutory_clause_template`: `$this->statutory_clause_template`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_approved_budget`: `is_numeric($this->total_approved_budget) ? (float) $this->total_approved_budget : null`
  - `approved_grant_amount`: `is_numeric($this->approved_grant_amount) ? (float) $this->approved_grant_amount : null`
  - `cash_contribution_budget`: `is_numeric($this->cash_contribution_budget) ? (float) $this->cash_contribution_budget : null`
  - `in_kind_contribution_budget`: `is_numeric($this->in_kind_contribution_budget) ? (float) $this->in_kind_contribution_budget : null`
  - `double_dipping_strict_lock`: `$this->double_dipping_strict_lock`
  - `project_manager_user_id`: `$this->project_manager_user_id`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/grants/projects/{id}`

- **Route Name**: `grants.projects.update`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveProjectRequest`
  - **Regole**:
    - `company_id`: `['nullable', 'uuid']`
    - `code`: `[$required, 'string', 'max:40']`
    - `title`: `[$required, 'string', 'max:255']`
    - `project_type`: `[$required, Rule::enum(ProjectType::class)]`
    - `cup_code`: `['nullable', 'string', 'max:15', 'regex:/^[A-Za-z0-9]{10,15}$/']`
    - `granting_authority`: `[$required, 'string', 'max:30']`
    - `external_portal_ref`: `['nullable', 'string', 'max:80']`
    - `statutory_clause_template`: `['nullable', 'string', 'max:2000']`
    - `start_date`: `['nullable', 'date']`
    - `end_date`: `['nullable', 'date', 'after_or_equal:start_date']`
    - `currency`: `['nullable', 'string', Rule::in(['EUR', 'CHF'])]`
    - `total_approved_budget`: `['nullable', 'numeric', 'min:0']`
    - `approved_grant_amount`: `['nullable', 'numeric', 'min:0']`
    - `cash_contribution_budget`: `['nullable', 'numeric', 'min:0']`
    - `in_kind_contribution_budget`: `['nullable', 'numeric', 'min:0']`
    - `double_dipping_strict_lock`: `['nullable', 'boolean']`
    - `project_manager_user_id`: `['nullable', 'uuid', Rule::exists('users', 'id')]`
    - `status`: `['sometimes', Rule::enum(ProjectStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\ProjectResource`
  - `id`: `(string) $this->id`
  - `company_id`: `filled($this->company_id) ? (string) $this->company_id : null`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `project_type`: `$this->project_type->value`
  - `cup_code`: `$this->cup_code`
  - `granting_authority`: `$this->granting_authority`
  - `external_portal_ref`: `$this->external_portal_ref`
  - `statutory_clause_template`: `$this->statutory_clause_template`
  - `start_date`: `$this->start_date?->toDateString()`
  - `end_date`: `$this->end_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_approved_budget`: `is_numeric($this->total_approved_budget) ? (float) $this->total_approved_budget : null`
  - `approved_grant_amount`: `is_numeric($this->approved_grant_amount) ? (float) $this->approved_grant_amount : null`
  - `cash_contribution_budget`: `is_numeric($this->cash_contribution_budget) ? (float) $this->cash_contribution_budget : null`
  - `in_kind_contribution_budget`: `is_numeric($this->in_kind_contribution_budget) ? (float) $this->in_kind_contribution_budget : null`
  - `double_dipping_strict_lock`: `$this->double_dipping_strict_lock`
  - `project_manager_user_id`: `$this->project_manager_user_id`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/grants/projects/{id}`

- **Route Name**: `grants.projects.destroy`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('project_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects/{id}/balance`

- **Route Name**: `grants.projects.balance`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@balance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->contributionBalance($project), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/projects/{id}/dossiers`

- **Route Name**: `grants.dossiers.store`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\DossierController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveDossierRequest`
  - **Regole**:
    - `fixed_asset_id`: `['nullable', 'uuid']`
    - `iot_device_id`: `['nullable', 'uuid']`
    - `investment_amount`: `['required', 'numeric', 'min:0', 'max:50000000000']`
    - `pv_investment_amount`: `['nullable', 'numeric', 'min:0']`
    - `energy_reduction_facility_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_reduction_process_pct`: `['nullable', 'numeric', 'between:0,100']`
    - `energy_savings_tep`: `['nullable', 'numeric', 'min:0']`
    - `pv_module_enea_registry_tier`: `['nullable', Rule::enum(PvTier::class)]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\DossierResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `fixed_asset_id`: `filled($this->fixed_asset_id) ? (string) $this->fixed_asset_id : null`
  - `iot_device_id`: `filled($this->iot_device_id) ? (string) $this->iot_device_id : null`
  - `investment_amount`: `is_numeric($this->investment_amount) ? (float) $this->investment_amount : null`
  - `pv_investment_amount`: `is_numeric($this->pv_investment_amount) ? (float) $this->pv_investment_amount : null`
  - `energy_reduction_facility_pct`: `is_numeric($this->energy_reduction_facility_pct) ? (float) $this->energy_reduction_facility_pct : null`
  - `energy_reduction_process_pct`: `is_numeric($this->energy_reduction_process_pct) ? (float) $this->energy_reduction_process_pct : null`
  - `energy_savings_tep`: `is_numeric($this->energy_savings_tep) ? (float) $this->energy_savings_tep : null`
  - `energy_reduction_tier`: `$this->energy_reduction_tier->value`
  - `pv_module_enea_registry_tier`: `$this->pv_module_enea_registry_tier->value`
  - `pv_bonus_amount`: `is_numeric($this->pv_bonus_amount) ? (float) $this->pv_bonus_amount : null`
  - `calculated_tax_credit_rate`: `is_numeric($this->calculated_tax_credit_rate) ? (float) $this->calculated_tax_credit_rate : null`
  - `calculated_tax_credit_amount`: `is_numeric($this->calculated_tax_credit_amount) ? (float) $this->calculated_tax_credit_amount : null`
  - `gse_ex_ante_protocol`: `$this->gse_ex_ante_protocol`
  - `gse_ex_ante_date`: `$this->gse_ex_ante_date?->toDateString()`
  - `gse_ex_ante_status`: `$this->gse_ex_ante_status->value`
  - `interconnection_date`: `$this->interconnection_date?->toDateString()`
  - `interconnection_verified`: `$this->interconnection_verified`
  - `gse_ex_post_protocol`: `$this->gse_ex_post_protocol`
  - `gse_ex_post_date`: `$this->gse_ex_post_date?->toDateString()`
  - `gse_ex_post_status`: `$this->gse_ex_post_status->value`
  - `auditor_certification_ref`: `$this->auditor_certification_ref`
  - `auditor_certification_date`: `$this->auditor_certification_date?->toDateString()`
  - `auditor_certified`: `$this->auditor_certified`
  - `compliance_pillars_state`: `$this->compliance_pillars_state`
  - `status`: `$this->status->value`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `project`: `$this->whenLoaded('project', fn(): array => ['id' => (string) $this->project->id, 'code' => $this->project->code, 'title' => $this->project->title, 'cup_code' => $this->project->cup_code])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects/{id}/innosuisse-export`

- **Route Name**: `grants.projects.innosuisse-export`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@innosuisseExport`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($export->statement($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (request()->query('format') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects/{id}/milestones`

- **Route Name**: `grants.milestones.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@milestones`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->milestones($id), $this->message('listed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/projects/{id}/milestones`

- **Route Name**: `grants.milestones.store`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@storeMilestone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveMilestoneRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30']`
    - `title`: `['required', 'string', 'max:160']`
    - `due_date`: `['nullable', 'date']`
    - `cash_budget`: `['nullable', 'numeric', 'min:0']`
    - `in_kind_budget`: `['nullable', 'numeric', 'min:0']`
    - `status`: `['nullable', Rule::in(['planned', 'in_progress', 'reached', 'approved'])]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\MilestoneResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `due_date`: `$this->due_date?->toDateString()`
  - `cash_budget`: `is_numeric($this->cash_budget) ? (float) $this->cash_budget : null`
  - `in_kind_budget`: `is_numeric($this->in_kind_budget) ? (float) $this->in_kind_budget : null`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/grants/projects/{id}/milestones/{milestoneId}`

- **Route Name**: `grants.milestones.update`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@updateMilestone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`, `milestoneId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveMilestoneRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30']`
    - `title`: `['required', 'string', 'max:160']`
    - `due_date`: `['nullable', 'date']`
    - `cash_budget`: `['nullable', 'numeric', 'min:0']`
    - `in_kind_budget`: `['nullable', 'numeric', 'min:0']`
    - `status`: `['nullable', Rule::in(['planned', 'in_progress', 'reached', 'approved'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\MilestoneResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `code`: `$this->code`
  - `title`: `$this->title`
  - `due_date`: `$this->due_date?->toDateString()`
  - `cash_budget`: `is_numeric($this->cash_budget) ? (float) $this->cash_budget : null`
  - `in_kind_budget`: `is_numeric($this->in_kind_budget) ? (float) $this->in_kind_budget : null`
  - `status`: `$this->status`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/projects/{id}/partner-payments`

- **Route Name**: `grants.partner-payments.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@partnerPayments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\PartnerPaymentResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `milestone_id`: `filled($this->milestone_id) ? (string) $this->milestone_id : null`
  - `partner_code`: `$this->partner_code`
  - `invoice_ref`: `$this->invoice_ref`
  - `amount`: `is_numeric($this->amount) ? (float) $this->amount : null`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/projects/{id}/partner-payments`

- **Route Name**: `grants.partner-payments.store`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@storePartnerPayment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\PartnerPaymentRequest`
  - **Regole**:
    - `milestone_id`: `['nullable', 'uuid']`
    - `partner_code`: `['required', 'string', 'max:30']`
    - `invoice_ref`: `['nullable', 'string', 'max:60']`
    - `amount`: `['required', 'numeric', 'min:0.01']`
    - `paid_at`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\PartnerPaymentResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `milestone_id`: `filled($this->milestone_id) ? (string) $this->milestone_id : null`
  - `partner_code`: `$this->partner_code`
  - `invoice_ref`: `$this->invoice_ref`
  - `amount`: `is_numeric($this->amount) ? (float) $this->amount : null`
  - `paid_at`: `$this->paid_at?->toDateString()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/grants/projects/{id}/purchase-orders`

- **Route Name**: `grants.projects.purchase-orders`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@linkPurchaseOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\LinkPurchaseOrderRequest`
  - **Regole**:
    - `purchase_order_id`: `['required', 'uuid']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **Inline Response**: `createdResponse(['id' => (string) $link->id, 'project_id' => (string) $link->project_id, 'purchase_order_id' => (string) $link->purchase_order_id], $this->message('order_linked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/purchase-orders/{id}/annotation`

- **Route Name**: `grants.purchase-orders.annotation`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\ProjectController@annotation`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->annotation($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/timesheets`

- **Route Name**: `grants.timesheets.index`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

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

### `POST /api/v1/grants/timesheets`

- **Route Name**: `grants.timesheets.store`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveTimesheetRequest`
  - **Regole**:
    - `project_id`: `['required', 'uuid']`
    - `employee_id`: `['required', 'uuid']`
    - `period_year`: `['required', 'integer', 'between:2000,2100']`
    - `period_month`: `['required', 'integer', 'between:1,12']`
    - `contribution_type`: `['required', Rule::enum(ContributionType::class)]`
    - `role_category`: `['nullable', 'string', 'max:30']`
    - `hours_logged`: `['required', 'numeric', 'min:0', 'max:744']`
    - `worked_hours`: `['nullable', 'numeric', 'min:0', 'max:744']`
    - `gross_salary`: `['nullable', 'numeric', 'min:0']`
    - `social_contributions`: `['nullable', 'numeric', 'min:0']`
    - `tfr_accrual`: `['nullable', 'numeric', 'min:0']`
    - `extra_month_accruals`: `['nullable', 'numeric', 'min:0']`
    - `extra_months`: `['nullable', 'integer', 'between:0,2']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/timesheets/matrix`

- **Route Name**: `grants.timesheets.matrix`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\MatrixRequest`
  - **Regole**:
    - `project_id`: `['required', 'uuid']`
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `month`: `['required', 'integer', 'between:1,12']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->matrix((string) $data['project_id'], (int) $data['year'], (int) $data['month']), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/grants/timesheets/{id}`

- **Route Name**: `grants.timesheets.show`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/grants/timesheets/{id}`

- **Route Name**: `grants.timesheets.update`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SaveTimesheetRequest`
  - **Regole**:
    - `project_id`: `['required', 'uuid']`
    - `employee_id`: `['required', 'uuid']`
    - `period_year`: `['required', 'integer', 'between:2000,2100']`
    - `period_month`: `['required', 'integer', 'between:1,12']`
    - `contribution_type`: `['required', Rule::enum(ContributionType::class)]`
    - `role_category`: `['nullable', 'string', 'max:30']`
    - `hours_logged`: `['required', 'numeric', 'min:0', 'max:744']`
    - `worked_hours`: `['nullable', 'numeric', 'min:0', 'max:744']`
    - `gross_salary`: `['nullable', 'numeric', 'min:0']`
    - `social_contributions`: `['nullable', 'numeric', 'min:0']`
    - `tfr_accrual`: `['nullable', 'numeric', 'min:0']`
    - `extra_month_accruals`: `['nullable', 'numeric', 'min:0']`
    - `extra_months`: `['nullable', 'integer', 'between:0,2']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/grants/timesheets/{id}`

- **Route Name**: `grants.timesheets.destroy`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('timesheet_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/timesheets/{id}/certify`

- **Route Name**: `grants.timesheets.certify`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@certify`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/timesheets/{id}/sign`

- **Route Name**: `grants.timesheets.sign`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@sign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\GrantsInnovation\Http\Requests\SignTimesheetRequest`
  - **Regole**:
    - `role`: `['required', Rule::in(['researcher', 'pm'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/grants/timesheets/{id}/submit`

- **Route Name**: `grants.timesheets.submit`
- **Action**: `Modules\GrantsInnovation\Http\Controllers\TimesheetController@submit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:grants`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\GrantsInnovation\Http\Resources\TimesheetResource`
  - `id`: `(string) $this->id`
  - `project_id`: `filled($this->project_id) ? (string) $this->project_id : null`
  - `employee_id`: `filled($this->employee_id) ? (string) $this->employee_id : null`
  - `period_year`: `$this->period_year`
  - `period_month`: `$this->period_month`
  - `contribution_type`: `$this->contribution_type->value`
  - `role_category`: `$this->role_category`
  - `hours_logged`: `is_numeric($this->hours_logged) ? (float) $this->hours_logged : null`
  - `total_employee_worked_hours_month`: `is_numeric($this->total_employee_worked_hours_month) ? (float) $this->total_employee_worked_hours_month : null`
  - `actual_hourly_employer_cost`: `is_numeric($this->actual_hourly_employer_cost) ? (float) $this->actual_hourly_employer_cost : null`
  - `cost_breakdown`: `$this->cost_breakdown`
  - `innosuisse_max_hourly_cap`: `is_numeric($this->innosuisse_max_hourly_cap) ? (float) $this->innosuisse_max_hourly_cap : null`
  - `applied_hourly_rate`: `is_numeric($this->applied_hourly_rate) ? (float) $this->applied_hourly_rate : null`
  - `total_eligible_cost`: `is_numeric($this->total_eligible_cost) ? (float) $this->total_eligible_cost : null`
  - `double_dipping_verified`: `$this->double_dipping_verified`
  - `researcher_signed_at`: `$this->researcher_signed_at?->toIso8601String()`
  - `researcher_signature_hash`: `$this->researcher_signature_hash`
  - `pm_signed_at`: `$this->pm_signed_at?->toIso8601String()`
  - `pm_signature_hash`: `$this->pm_signature_hash`
  - `status`: `$this->status->value`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

