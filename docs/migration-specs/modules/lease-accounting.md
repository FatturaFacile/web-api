# Modulo: LEASE ACCOUNTING

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/leases/contracts` | `api.v1.leases.contracts.index` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/contracts` | `api.v1.leases.contracts.store` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `GET|HEAD` | `/api/v1/leases/contracts/{id}` | `api.v1.leases.contracts.show` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `PUT` | `/api/v1/leases/contracts/{id}` | `api.v1.leases.contracts.update` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `DELETE` | `/api/v1/leases/contracts/{id}` | `api.v1.leases.contracts.destroy` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/contracts/{id}/activate` | `api.v1.leases.contracts.activate` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@activate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/contracts/{id}/cancel` | `api.v1.leases.contracts.cancel` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/contracts/{id}/post-periods` | `api.v1.leases.contracts.post-periods` | `Modules\LeaseAccounting\Http\Controllers\LeasePostingController@postContract` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `GET|HEAD` | `/api/v1/leases/contracts/{id}/preview` | `api.v1.leases.contracts.preview` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/contracts/{id}/remeasure` | `api.v1.leases.contracts.remeasure` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@remeasure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `GET|HEAD` | `/api/v1/leases/contracts/{id}/schedule` | `api.v1.leases.contracts.schedule` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `GET|HEAD` | `/api/v1/leases/contracts/{id}/versions` | `api.v1.leases.contracts.versions` | `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@versions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `POST` | `/api/v1/leases/postings/run` | `api.v1.leases.postings.run` | `Modules\LeaseAccounting\Http\Controllers\LeasePostingController@run` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |
| `GET|HEAD` | `/api/v1/leases/reports/maturity` | `api.v1.leases.reports.maturity` | `Modules\LeaseAccounting\Http\Controllers\LeaseReportController@maturity` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/leases/contracts`

- **Route Name**: `api.v1.leases.contracts.index`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `search` (default: `''`)
  - `status`
  - `asset_class`
  - `currency`
  - `exemption`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeaseContract::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leases/contracts`

- **Route Name**: `api.v1.leases.contracts.store`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\LeaseContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `lessor_name`: `[$presence, 'string', 'max:190']`
    - `lessor_contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `asset_class`: `[$presence, Rule::in(LeaseContract::AssetClasses)]`
    - `asset_description`: `['nullable', 'string', 'max:2000']`
    - `fixed_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `accounting_standard`: `['sometimes', Rule::in(LeaseContract::Standards)]`
    - `currency`: `[$presence, Rule::in(config('leases.currencies'))]`
    - `commencement_date`: `[$presence, 'date_format:Y-m-d']`
    - `term_months`: `[$presence, 'integer', 'min:1', 'max:' . config('leases.max_term_months')]`
    - `payment_amount`: `[$presence, 'numeric', 'decimal:0,2', 'gt:0']`
    - `payment_frequency`: `['sometimes', Rule::in(array_keys(LeaseContract::FrequencyMonths))]`
    - `payment_timing`: `['sometimes', Rule::in(LeaseContract::Timings)]`
    - `escalation_type`: `['sometimes', Rule::in(LeaseContract::EscalationTypes)]`
    - `escalation_rate_percent`: `['nullable', 'numeric', 'decimal:0,6', 'between:0,100']`
    - `incremental_borrowing_rate_percent`: `[$presence, 'numeric', 'decimal:0,6', 'between:0,100']`
    - `initial_direct_costs`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0']`
    - `incentives_received`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0']`
    - `purchase_option_price`: `['nullable', 'numeric', 'decimal:0,2', 'min:0']`
    - `purchase_option_reasonably_certain`: `['sometimes', 'boolean']`
    - `extension_months`: `['nullable', 'integer', 'min:1', 'max:' . config('leases.max_term_months')]`
    - `extension_reasonably_certain`: `['sometimes', 'boolean']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:1200']`
    - `exemption`: `['sometimes', Rule::in(LeaseContract::Exemptions)]`
    - `underlying_asset_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0']`
    - `rou_asset_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `accumulated_depreciation_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `lease_liability_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `depreciation_expense_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', LeaseContract::class`
- **Service / Action Calls**: `$this->contracts->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leases/contracts/{id}`

- **Route Name**: `api.v1.leases.contracts.show`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contract`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/leases/contracts/{id}`

- **Route Name**: `api.v1.leases.contracts.update`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\LeaseContractRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `[$presence, 'string', 'max:190']`
    - `lessor_name`: `[$presence, 'string', 'max:190']`
    - `lessor_contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `asset_class`: `[$presence, Rule::in(LeaseContract::AssetClasses)]`
    - `asset_description`: `['nullable', 'string', 'max:2000']`
    - `fixed_asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`
    - `accounting_standard`: `['sometimes', Rule::in(LeaseContract::Standards)]`
    - `currency`: `[$presence, Rule::in(config('leases.currencies'))]`
    - `commencement_date`: `[$presence, 'date_format:Y-m-d']`
    - `term_months`: `[$presence, 'integer', 'min:1', 'max:' . config('leases.max_term_months')]`
    - `payment_amount`: `[$presence, 'numeric', 'decimal:0,2', 'gt:0']`
    - `payment_frequency`: `['sometimes', Rule::in(array_keys(LeaseContract::FrequencyMonths))]`
    - `payment_timing`: `['sometimes', Rule::in(LeaseContract::Timings)]`
    - `escalation_type`: `['sometimes', Rule::in(LeaseContract::EscalationTypes)]`
    - `escalation_rate_percent`: `['nullable', 'numeric', 'decimal:0,6', 'between:0,100']`
    - `incremental_borrowing_rate_percent`: `[$presence, 'numeric', 'decimal:0,6', 'between:0,100']`
    - `initial_direct_costs`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0']`
    - `incentives_received`: `['sometimes', 'numeric', 'decimal:0,2', 'min:0']`
    - `purchase_option_price`: `['nullable', 'numeric', 'decimal:0,2', 'min:0']`
    - `purchase_option_reasonably_certain`: `['sometimes', 'boolean']`
    - `extension_months`: `['nullable', 'integer', 'min:1', 'max:' . config('leases.max_term_months')]`
    - `extension_reasonably_certain`: `['sometimes', 'boolean']`
    - `useful_life_months`: `['nullable', 'integer', 'min:1', 'max:1200']`
    - `exemption`: `['sometimes', Rule::in(LeaseContract::Exemptions)]`
    - `underlying_asset_value`: `['nullable', 'numeric', 'decimal:0,2', 'min:0']`
    - `rou_asset_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `accumulated_depreciation_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `lease_liability_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `interest_expense_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `depreciation_expense_account_id`: `['nullable', 'uuid', $this->tenantOwns('chart_of_accounts')]`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Service / Action Calls**: `$this->contracts->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/leases/contracts/{id}`

- **Route Name**: `api.v1.leases.contracts.destroy`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $contract`
- **Service / Action Calls**: `$this->contracts->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/leases/contracts/{id}/activate`

- **Route Name**: `api.v1.leases.contracts.activate`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@activate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `post_recognition` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\ActivateLeaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `post_recognition`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $contract`
- **Eager Loading (`with`/`load`)**: `'versions'`
- **Service / Action Calls**: `$this->measurement->activate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leases/contracts/{id}/cancel`

- **Route Name**: `api.v1.leases.contracts.cancel`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\CancelLeaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseContractResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `lessor_name`: `$this->lessor_name`
  - `lessor_contact_id`: `$this->lessor_contact_id`
  - `asset_class`: `$this->asset_class`
  - `asset_description`: `$this->asset_description`
  - `fixed_asset_id`: `$this->fixed_asset_id`
  - `accounting_standard`: `$this->accounting_standard`
  - `currency`: `$this->currency`
  - `commencement_date`: `$this->commencement_date->toDateString()`
  - `term_months`: `$this->term_months`
  - `payment_amount`: `$this->payment_amount`
  - `payment_frequency`: `$this->payment_frequency`
  - `payment_timing`: `$this->payment_timing`
  - `escalation_type`: `$this->escalation_type`
  - `escalation_rate_percent`: `$this->escalation_rate_percent`
  - `incremental_borrowing_rate_percent`: `$this->incremental_borrowing_rate_percent`
  - `initial_direct_costs`: `$this->initial_direct_costs`
  - `incentives_received`: `$this->incentives_received`
  - `purchase_option_price`: `$this->purchase_option_price`
  - `purchase_option_reasonably_certain`: `$this->purchase_option_reasonably_certain`
  - `extension_months`: `$this->extension_months`
  - `extension_reasonably_certain`: `$this->extension_reasonably_certain`
  - `useful_life_months`: `$this->useful_life_months`
  - `exemption`: `$this->exemption`
  - `underlying_asset_value`: `$this->underlying_asset_value`
  - `rou_asset_account_id`: `$this->rou_asset_account_id`
  - `accumulated_depreciation_account_id`: `$this->accumulated_depreciation_account_id`
  - `lease_liability_account_id`: `$this->lease_liability_account_id`
  - `interest_expense_account_id`: `$this->interest_expense_account_id`
  - `depreciation_expense_account_id`: `$this->depreciation_expense_account_id`
  - `status`: `$this->status`
  - `current_version_number`: `$this->current_version_number`
  - `effective_term_months`: `$this->effectiveTermMonths()`
  - `activated_at`: `$this->activated_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancellation_reason`: `$this->cancellation_reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `versions`: `LeaseScheduleVersionResource::collection($this->whenLoaded('versions'))`
  - **Nested Resource `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`**:
    - `id`: `$this->id`
    - `lease_contract_id`: `$this->lease_contract_id`
    - `version_number`: `$this->version_number`
    - `reason`: `$this->reason`
    - `effective_date`: `$this->effective_date->toDateString()`
    - `start_period_number`: `$this->start_period_number`
    - `end_period_number`: `$this->end_period_number`
    - `discount_rate_percent`: `$this->discount_rate_percent`
    - `payment_amount`: `$this->payment_amount`
    - `liability_before`: `$this->liability_before`
    - `liability_after`: `$this->liability_after`
    - `rou_before`: `$this->rou_before`
    - `rou_after`: `$this->rou_after`
    - `liability_adjustment`: `$this->liability_adjustment`
    - `rou_adjustment`: `$this->rou_adjustment`
    - `result_amount`: `$this->result_amount`
    - `total_undiscounted`: `$this->total_undiscounted`
    - `journal_entry_id`: `$this->journal_entry_id`
    - `status`: `$this->status`
    - `notes`: `$this->notes`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $contract`
- **Service / Action Calls**: `$this->contracts->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leases/contracts/{id}/post-periods`

- **Route Name**: `api.v1.leases.contracts.post-periods`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeasePostingController@postContract`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\PostLeasePeriodsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `through_date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => array_map(static fn($posting): array => ['id' => (string) $posting->id, 'lease_contract_id' => (string) $posting->lease_contract_id, 'period_number' => $posting->period_number, 'posting_date' => $posting->posting_date->toDateString(), 'journal_entry_id' => (string) $posting->journal_entry_id, 'interest' => $posting->interest, 'depreciation' => $posting->depreciation, 'payment' => $posting->payment], $postings)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $contract`
- **Service / Action Calls**: `$this->postings->postThrough()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leases/contracts/{id}/preview`

- **Route Name**: `api.v1.leases.contracts.preview`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->measurement->preview($contract)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contract`
- **Service / Action Calls**: `$this->measurement->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leases/contracts/{id}/remeasure`

- **Route Name**: `api.v1.leases.contracts.remeasure`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@remeasure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\RemeasureLeaseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `effective_date`: `['required', 'date_format:Y-m-d']`
    - `reason`: `['required', Rule::in(array_values(array_diff(LeaseScheduleVersion::Reasons, ['initial'])))]`
    - `new_payment_amount`: `['nullable', 'numeric', 'decimal:0,2', 'gt:0', 'required_if:reason,index_change']`
    - `remaining_term_months`: `['nullable', 'integer', 'min:1', 'max:' . config('leases.max_term_months')]`
    - `new_discount_rate_percent`: `['nullable', 'numeric', 'decimal:0,6', 'between:0,100', 'required_if:reason,modification', 'required_if:reason,reassessment']`
    - `post_journal`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`
  - `id`: `$this->id`
  - `lease_contract_id`: `$this->lease_contract_id`
  - `version_number`: `$this->version_number`
  - `reason`: `$this->reason`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `start_period_number`: `$this->start_period_number`
  - `end_period_number`: `$this->end_period_number`
  - `discount_rate_percent`: `$this->discount_rate_percent`
  - `payment_amount`: `$this->payment_amount`
  - `liability_before`: `$this->liability_before`
  - `liability_after`: `$this->liability_after`
  - `rou_before`: `$this->rou_before`
  - `rou_after`: `$this->rou_after`
  - `liability_adjustment`: `$this->liability_adjustment`
  - `rou_adjustment`: `$this->rou_adjustment`
  - `result_amount`: `$this->result_amount`
  - `total_undiscounted`: `$this->total_undiscounted`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'post', $contract`
- **Service / Action Calls**: `$this->measurement->remeasure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leases/contracts/{id}/schedule`

- **Route Name**: `api.v1.leases.contracts.schedule`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `version_number`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseScheduleLineResource`
  - `id`: `$this->id`
  - `schedule_version_id`: `$this->schedule_version_id`
  - `period_number`: `$this->period_number`
  - `period_start`: `$this->period_start->toDateString()`
  - `period_end`: `$this->period_end->toDateString()`
  - `opening_liability`: `$this->opening_liability`
  - `payment`: `$this->payment`
  - `interest`: `$this->interest`
  - `principal`: `$this->principal`
  - `closing_liability`: `$this->closing_liability`
  - `rou_opening`: `$this->rou_opening`
  - `depreciation`: `$this->depreciation`
  - `rou_closing`: `$this->rou_closing`
  - `status`: `$this->status`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contract`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->filled('version_number'))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leases/contracts/{id}/versions`

- **Route Name**: `api.v1.leases.contracts.versions`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseContractController@versions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\LeaseAccounting\Http\Resources\LeaseScheduleVersionResource`
  - `id`: `$this->id`
  - `lease_contract_id`: `$this->lease_contract_id`
  - `version_number`: `$this->version_number`
  - `reason`: `$this->reason`
  - `effective_date`: `$this->effective_date->toDateString()`
  - `start_period_number`: `$this->start_period_number`
  - `end_period_number`: `$this->end_period_number`
  - `discount_rate_percent`: `$this->discount_rate_percent`
  - `payment_amount`: `$this->payment_amount`
  - `liability_before`: `$this->liability_before`
  - `liability_after`: `$this->liability_after`
  - `rou_before`: `$this->rou_before`
  - `rou_after`: `$this->rou_after`
  - `liability_adjustment`: `$this->liability_adjustment`
  - `rou_adjustment`: `$this->rou_adjustment`
  - `result_amount`: `$this->result_amount`
  - `total_undiscounted`: `$this->total_undiscounted`
  - `journal_entry_id`: `$this->journal_entry_id`
  - `status`: `$this->status`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $contract`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/leases/postings/run`

- **Route Name**: `api.v1.leases.postings.run`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeasePostingController@run`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\PostLeasePeriodsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `through_date`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->postings->runForTenant($this->tenantId(), CarbonImmutable::parse((string) $request->validated('through_date')), $this->userId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'postAny', LeaseContract::class`
- **Service / Action Calls**: `$this->postings->runForTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/leases/reports/maturity`

- **Route Name**: `api.v1.leases.reports.maturity`
- **Action**: `Modules\LeaseAccounting\Http\Controllers\LeaseReportController@maturity`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:leases`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\LeaseAccounting\Http\Requests\MaturityReportRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `currency`: `['nullable', Rule::in(config('leases.currencies'))]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->reports->report($this->tenantId(), $asOf, $request->filled('currency') ? (string) $request->validated('currency') : null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', LeaseContract::class`
- **Service / Action Calls**: `$this->reports->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

