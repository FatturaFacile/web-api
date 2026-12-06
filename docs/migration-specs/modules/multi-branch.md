# Modulo: MULTI BRANCH

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/multi-branch/art36/activities` | `multi-branch.art36.activities.index` | `Modules\MultiBranch\Http\Controllers\Art36Controller@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/art36/activities` | `multi-branch.art36.activities.store` | `Modules\MultiBranch\Http\Controllers\Art36Controller@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/art36/activities/{id}` | `multi-branch.art36.activities.show` | `Modules\MultiBranch\Http\Controllers\Art36Controller@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/art36/activities/{id}` | `multi-branch.art36.activities.update` | `Modules\MultiBranch\Http\Controllers\Art36Controller@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `DELETE` | `/api/v1/multi-branch/art36/activities/{id}` | `multi-branch.art36.activities.destroy` | `Modules\MultiBranch\Http\Controllers\Art36Controller@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/art36/settlement` | `multi-branch.art36.settlement` | `Modules\MultiBranch\Http\Controllers\Art36Controller@settlement` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/art36/transfers` | `multi-branch.art36.transfers.index` | `Modules\MultiBranch\Http\Controllers\Art36Controller@transfers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/art36/transfers` | `multi-branch.art36.transfers.store` | `Modules\MultiBranch\Http\Controllers\Art36Controller@issueTransfer` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/branches` | `multi-branch.branches.index` | `Modules\MultiBranch\Http\Controllers\BranchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/branches` | `multi-branch.branches.store` | `Modules\MultiBranch\Http\Controllers\BranchController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/branches/{id}` | `multi-branch.branches.show` | `Modules\MultiBranch\Http\Controllers\BranchController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/branches/{id}` | `multi-branch.branches.update` | `Modules\MultiBranch\Http\Controllers\BranchController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `DELETE` | `/api/v1/multi-branch/branches/{id}` | `multi-branch.branches.destroy` | `Modules\MultiBranch\Http\Controllers\BranchController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/branches/{id}/letterhead` | `multi-branch.branches.letterhead` | `Modules\MultiBranch\Http\Controllers\BranchController@letterhead` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/context` | `multi-branch.context` | `Modules\MultiBranch\Http\Controllers\ContextController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/geo-price-lists` | `multi-branch.geo-price-lists.index` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/geo-price-lists` | `multi-branch.geo-price-lists.store` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/geo-price-lists/resolve-price` | `multi-branch.geo-price-lists.resolve` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/geo-price-lists/{id}` | `multi-branch.geo-price-lists.show` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/geo-price-lists/{id}` | `multi-branch.geo-price-lists.update` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `DELETE` | `/api/v1/multi-branch/geo-price-lists/{id}` | `multi-branch.geo-price-lists.destroy` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/geo-price-lists/{id}/overrides` | `multi-branch.geo-price-lists.overrides` | `Modules\MultiBranch\Http\Controllers\GeoPriceListController@overrides` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/reports/branch-profit-and-loss` | `multi-branch.reports.profit-and-loss` | `Modules\MultiBranch\Http\Controllers\ReportController@profitAndLoss` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/sequences` | `multi-branch.sequences.index` | `Modules\MultiBranch\Http\Controllers\SequenceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/sequences` | `multi-branch.sequences.store` | `Modules\MultiBranch\Http\Controllers\SequenceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/sequences/allocate` | `multi-branch.sequences.allocate` | `Modules\MultiBranch\Http\Controllers\SequenceController@allocate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `POST` | `/api/v1/multi-branch/sequences/preview` | `multi-branch.sequences.preview` | `Modules\MultiBranch\Http\Controllers\SequenceController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/sequences/{id}` | `multi-branch.sequences.show` | `Modules\MultiBranch\Http\Controllers\SequenceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/sequences/{id}` | `multi-branch.sequences.update` | `Modules\MultiBranch\Http\Controllers\SequenceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `DELETE` | `/api/v1/multi-branch/sequences/{id}` | `multi-branch.sequences.destroy` | `Modules\MultiBranch\Http\Controllers\SequenceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `GET|HEAD` | `/api/v1/multi-branch/users/{userId}/branch-assignments` | `multi-branch.assignments.show` | `Modules\MultiBranch\Http\Controllers\ContextController@assignments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |
| `PUT` | `/api/v1/multi-branch/users/{userId}/branch-assignments` | `multi-branch.assignments.update` | `Modules\MultiBranch\Http\Controllers\ContextController@updateAssignments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/multi-branch/art36/activities`

- **Route Name**: `multi-branch.art36.activities.index`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `branch_type`: `['sometimes', 'string', 'max:60']`
    - `branch_id`: `['sometimes', 'uuid']`
    - `document_type`: `['sometimes', 'string', 'max:40']`
    - `fiscal_year`: `['sometimes', 'integer', 'between:2000,2100']`
    - `currency_code`: `['sometimes', 'string', 'size:3']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/art36/activities`

- **Route Name**: `multi-branch.art36.activities.store`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveVatActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `activity_code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('separate_vat_activities_art36', 'activity_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `ateco_code`: `['nullable', 'string', 'regex:/^\d{2}(\.\d{1,2}(\.\d{1,2})?)?$/']`
    - `description`: `[$required, 'string', 'max:255']`
    - `regime_type`: `[$required, Rule::in(Art36RegimeType::values())]`
    - `pro_rata_deduction_pct`: `['sometimes', 'numeric', 'between:0,100']`
    - `is_main_activity`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\VatActivityResource`
  - `id`: `$this->id`
  - `activity_code`: `$this->activity_code`
  - `ateco_code`: `$this->ateco_code`
  - `description`: `$this->description`
  - `regime_type`: `$this->regime_type->value`
  - `pro_rata_deduction_pct`: `$this->pro_rata_deduction_pct`
  - `is_main_activity`: `$this->is_main_activity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/art36/activities/{id}`

- **Route Name**: `multi-branch.art36.activities.show`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\VatActivityResource`
  - `id`: `$this->id`
  - `activity_code`: `$this->activity_code`
  - `ateco_code`: `$this->ateco_code`
  - `description`: `$this->description`
  - `regime_type`: `$this->regime_type->value`
  - `pro_rata_deduction_pct`: `$this->pro_rata_deduction_pct`
  - `is_main_activity`: `$this->is_main_activity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/art36/activities/{id}`

- **Route Name**: `multi-branch.art36.activities.update`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveVatActivityRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `activity_code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('separate_vat_activities_art36', 'activity_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `ateco_code`: `['nullable', 'string', 'regex:/^\d{2}(\.\d{1,2}(\.\d{1,2})?)?$/']`
    - `description`: `[$required, 'string', 'max:255']`
    - `regime_type`: `[$required, Rule::in(Art36RegimeType::values())]`
    - `pro_rata_deduction_pct`: `['sometimes', 'numeric', 'between:0,100']`
    - `is_main_activity`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\VatActivityResource`
  - `id`: `$this->id`
  - `activity_code`: `$this->activity_code`
  - `ateco_code`: `$this->ateco_code`
  - `description`: `$this->description`
  - `regime_type`: `$this->regime_type->value`
  - `pro_rata_deduction_pct`: `$this->pro_rata_deduction_pct`
  - `is_main_activity`: `$this->is_main_activity`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/multi-branch/art36/activities/{id}`

- **Route Name**: `multi-branch.art36.activities.destroy`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('activity_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/art36/settlement`

- **Route Name**: `multi-branch.art36.settlement`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@settlement`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SettlementRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `year`: `['required', 'integer', 'between:2000,2100']`
    - `period_type`: `['required', Rule::in(['monthly', 'quarterly'])]`
    - `period`: `['required', 'integer', 'between:1,12']`
    - `opening_credit`: `['sometimes', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($result, $this->message('settlement_calculated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/art36/transfers`

- **Route Name**: `multi-branch.art36.transfers.index`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@transfers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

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

### `POST /api/v1/multi-branch/art36/transfers`

- **Route Name**: `multi-branch.art36.transfers.store`
- **Action**: `Modules\MultiBranch\Http\Controllers\Art36Controller@issueTransfer`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\InternalTransferRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from_activity_id`: `['required', 'uuid', $activity]`
    - `to_activity_id`: `['required', 'uuid', 'different:from_activity_id', $activity]`
    - `transfer_date`: `['required', 'date_format:Y-m-d']`
    - `taxable_amount`: `['required', 'numeric', 'gt:0']`
    - `vat_rate`: `['required', 'numeric', 'gt:0', 'max:100']`
    - `description`: `['required', 'string', 'max:255']`
    - `branch_id`: `['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\InternalTransferResource`
  - `id`: `$this->id`
  - `document_number`: `$this->document_number`
  - `document_type_code`: `'TD27'`
  - `transfer_date`: `$this->transfer_date->format('Y-m-d')`
  - `from_activity_id`: `$this->from_activity_id`
  - `from_activity_code`: `$this->relationLoaded('fromActivity') ? $this->fromActivity?->activity_code : null`
  - `to_activity_id`: `$this->to_activity_id`
  - `to_activity_code`: `$this->relationLoaded('toActivity') ? $this->toActivity?->activity_code : null`
  - `branch_id`: `$this->branch_id`
  - `description`: `$this->description`
  - `taxable_amount`: `$this->taxable_amount`
  - `vat_rate`: `$this->vat_rate`
  - `vat_amount`: `$this->vat_amount`
  - `deduction_percentage`: `$this->deduction_percentage`
  - `deductible_vat`: `$this->deductible_vat`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['fromActivity', 'toActivity']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/branches`

- **Route Name**: `multi-branch.branches.index`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `branch_type`: `['sometimes', 'string', 'max:60']`
    - `branch_id`: `['sometimes', 'uuid']`
    - `document_type`: `['sometimes', 'string', 'max:40']`
    - `fiscal_year`: `['sometimes', 'integer', 'between:2000,2100']`
    - `currency_code`: `['sometimes', 'string', 'size:3']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/branches`

- **Route Name**: `multi-branch.branches.store`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveBranchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `branch_code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('company_branch_locations', 'branch_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `branch_type`: `[$required, Rule::in(BranchType::values())]`
    - `bur_ree_establishment_id`: `['nullable', 'string', 'max:30']`
    - `zefix_branch_uid`: `['nullable', 'string', 'max:30']`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `default_language`: `['sometimes', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `qr_iban`: `['nullable', 'string', 'max:40']`
    - `bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `rea_office_province`: `['nullable', 'string', 'size:2']`
    - `rea_local_unit_number`: `['nullable', 'string', 'max:20']`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `default_warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `default_bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `default_geo_price_list_id`: `['nullable', 'uuid', Rule::exists('geographic_regional_price_lists', 'id')->where('tenant_id', $tenantId)]`
    - `address_street`: `['nullable', 'string', 'max:200']`
    - `address_city`: `['nullable', 'string', 'max:120']`
    - `address_postal_code`: `['nullable', 'string', 'max:12']`
    - `address_country`: `['sometimes', Rule::in(['CH', 'IT', 'LI'])]`
    - `letterhead_header_html`: `['nullable', 'string', 'max:20000']`
    - `letterhead_footer_html`: `['nullable', 'string', 'max:20000']`
    - `logo_media_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `is_headquarters`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\BranchResource`
  - `id`: `$this->id`
  - `branch_code`: `$this->branch_code`
  - `name`: `$this->name`
  - `branch_type`: `$this->branch_type->value`
  - `bur_ree_establishment_id`: `$this->bur_ree_establishment_id`
  - `zefix_branch_uid`: `$this->zefix_branch_uid`
  - `canton_code`: `$this->canton_code`
  - `default_language`: `$this->default_language`
  - `qr_iban`: `$this->qr_iban`
  - `bank_account_id`: `$this->bank_account_id`
  - `rea_office_province`: `$this->rea_office_province`
  - `rea_local_unit_number`: `$this->rea_local_unit_number`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `separate_vat_activity_code`: `$this->relationLoaded('vatActivity') ? $this->vatActivity?->activity_code : null`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `default_bank_account_id`: `$this->default_bank_account_id`
  - `default_geo_price_list_id`: `$this->default_geo_price_list_id`
  - `address_street`: `$this->address_street`
  - `address_city`: `$this->address_city`
  - `address_postal_code`: `$this->address_postal_code`
  - `address_country`: `$this->address_country`
  - `letterhead_header_html`: `$this->letterhead_header_html`
  - `letterhead_footer_html`: `$this->letterhead_footer_html`
  - `logo_media_id`: `$this->logo_media_id`
  - `is_active`: `$this->is_active`
  - `is_headquarters`: `$this->is_headquarters`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/branches/{id}`

- **Route Name**: `multi-branch.branches.show`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\BranchResource`
  - `id`: `$this->id`
  - `branch_code`: `$this->branch_code`
  - `name`: `$this->name`
  - `branch_type`: `$this->branch_type->value`
  - `bur_ree_establishment_id`: `$this->bur_ree_establishment_id`
  - `zefix_branch_uid`: `$this->zefix_branch_uid`
  - `canton_code`: `$this->canton_code`
  - `default_language`: `$this->default_language`
  - `qr_iban`: `$this->qr_iban`
  - `bank_account_id`: `$this->bank_account_id`
  - `rea_office_province`: `$this->rea_office_province`
  - `rea_local_unit_number`: `$this->rea_local_unit_number`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `separate_vat_activity_code`: `$this->relationLoaded('vatActivity') ? $this->vatActivity?->activity_code : null`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `default_bank_account_id`: `$this->default_bank_account_id`
  - `default_geo_price_list_id`: `$this->default_geo_price_list_id`
  - `address_street`: `$this->address_street`
  - `address_city`: `$this->address_city`
  - `address_postal_code`: `$this->address_postal_code`
  - `address_country`: `$this->address_country`
  - `letterhead_header_html`: `$this->letterhead_header_html`
  - `letterhead_footer_html`: `$this->letterhead_footer_html`
  - `logo_media_id`: `$this->logo_media_id`
  - `is_active`: `$this->is_active`
  - `is_headquarters`: `$this->is_headquarters`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/branches/{id}`

- **Route Name**: `multi-branch.branches.update`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveBranchRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `branch_code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('company_branch_locations', 'branch_code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($id)]`
    - `name`: `[$required, 'string', 'max:200']`
    - `branch_type`: `[$required, Rule::in(BranchType::values())]`
    - `bur_ree_establishment_id`: `['nullable', 'string', 'max:30']`
    - `zefix_branch_uid`: `['nullable', 'string', 'max:30']`
    - `canton_code`: `['nullable', 'string', 'size:2']`
    - `default_language`: `['sometimes', Rule::in(['it', 'de', 'fr', 'en'])]`
    - `qr_iban`: `['nullable', 'string', 'max:40']`
    - `bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `rea_office_province`: `['nullable', 'string', 'size:2']`
    - `rea_local_unit_number`: `['nullable', 'string', 'max:20']`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `default_warehouse_id`: `['nullable', 'uuid', Rule::exists('warehouses', 'id')->where('tenant_id', $tenantId)]`
    - `default_bank_account_id`: `['nullable', 'uuid', Rule::exists('bank_accounts', 'id')->where('tenant_id', $tenantId)]`
    - `default_geo_price_list_id`: `['nullable', 'uuid', Rule::exists('geographic_regional_price_lists', 'id')->where('tenant_id', $tenantId)]`
    - `address_street`: `['nullable', 'string', 'max:200']`
    - `address_city`: `['nullable', 'string', 'max:120']`
    - `address_postal_code`: `['nullable', 'string', 'max:12']`
    - `address_country`: `['sometimes', Rule::in(['CH', 'IT', 'LI'])]`
    - `letterhead_header_html`: `['nullable', 'string', 'max:20000']`
    - `letterhead_footer_html`: `['nullable', 'string', 'max:20000']`
    - `logo_media_id`: `['nullable', 'uuid']`
    - `is_active`: `['sometimes', 'boolean']`
    - `is_headquarters`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\BranchResource`
  - `id`: `$this->id`
  - `branch_code`: `$this->branch_code`
  - `name`: `$this->name`
  - `branch_type`: `$this->branch_type->value`
  - `bur_ree_establishment_id`: `$this->bur_ree_establishment_id`
  - `zefix_branch_uid`: `$this->zefix_branch_uid`
  - `canton_code`: `$this->canton_code`
  - `default_language`: `$this->default_language`
  - `qr_iban`: `$this->qr_iban`
  - `bank_account_id`: `$this->bank_account_id`
  - `rea_office_province`: `$this->rea_office_province`
  - `rea_local_unit_number`: `$this->rea_local_unit_number`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `separate_vat_activity_code`: `$this->relationLoaded('vatActivity') ? $this->vatActivity?->activity_code : null`
  - `default_warehouse_id`: `$this->default_warehouse_id`
  - `default_bank_account_id`: `$this->default_bank_account_id`
  - `default_geo_price_list_id`: `$this->default_geo_price_list_id`
  - `address_street`: `$this->address_street`
  - `address_city`: `$this->address_city`
  - `address_postal_code`: `$this->address_postal_code`
  - `address_country`: `$this->address_country`
  - `letterhead_header_html`: `$this->letterhead_header_html`
  - `letterhead_footer_html`: `$this->letterhead_footer_html`
  - `logo_media_id`: `$this->logo_media_id`
  - `is_active`: `$this->is_active`
  - `is_headquarters`: `$this->is_headquarters`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/multi-branch/branches/{id}`

- **Route Name**: `multi-branch.branches.destroy`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('branch_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/branches/{id}/letterhead`

- **Route Name**: `multi-branch.branches.letterhead`
- **Action**: `Modules\MultiBranch\Http\Controllers\BranchController@letterhead`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->letterhead($id), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/context`

- **Route Name**: `multi-branch.context`
- **Action**: `Modules\MultiBranch\Http\Controllers\ContextController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($service->context((string) $this->userId()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/geo-price-lists`

- **Route Name**: `multi-branch.geo-price-lists.index`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `branch_type`: `['sometimes', 'string', 'max:60']`
    - `branch_id`: `['sometimes', 'uuid']`
    - `document_type`: `['sometimes', 'string', 'max:40']`
    - `fiscal_year`: `['sometimes', 'integer', 'between:2000,2100']`
    - `currency_code`: `['sometimes', 'string', 'size:3']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/geo-price-lists`

- **Route Name**: `multi-branch.geo-price-lists.store`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveGeoPriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('geographic_regional_price_lists', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `currency_code`: `[$required, Rule::in(['CHF', 'EUR'])]`
    - `base_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)]`
    - `region_canton_or_branch_list`: `['nullable', 'array']`
    - `region_canton_or_branch_list.countries`: `['nullable', 'array']`
    - `region_canton_or_branch_list.countries.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.cantons`: `['nullable', 'array']`
    - `region_canton_or_branch_list.cantons.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.regions`: `['nullable', 'array']`
    - `region_canton_or_branch_list.regions.*`: `['string', 'max:60']`
    - `region_canton_or_branch_list.provinces`: `['nullable', 'array']`
    - `region_canton_or_branch_list.provinces.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.branch_ids`: `['nullable', 'array']`
    - `region_canton_or_branch_list.branch_ids.*`: `['uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `regional_markup_or_discount_pct`: `['sometimes', 'numeric', 'between:-100,1000']`
    - `transport_zone_surcharge_type`: `['sometimes', Rule::in(SurchargeType::values())]`
    - `transport_zone_surcharge_value`: `['sometimes', 'numeric', 'min:0']`
    - `transport_zone_weight_tiers`: `['nullable', 'array']`
    - `transport_zone_weight_tiers.*.up_to_kg`: `['nullable', 'numeric', 'gt:0']`
    - `transport_zone_weight_tiers.*.amount`: `['required_with:transport_zone_weight_tiers', 'numeric', 'min:0']`
    - `priority`: `['sometimes', 'integer', 'between:0,100000']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d']`
    - `is_active`: `['sometimes', 'boolean']`
    - `overrides`: `['sometimes', 'array', 'max:5000']`
    - `overrides.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `overrides.*.override_unit_price`: `['required', 'numeric', 'min:0']`
    - `overrides.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\GeoPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency_code`: `$this->currency_code`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `region_canton_or_branch_list`: `GeoZoneMatcher::normalize($this->region_canton_or_branch_list)`
  - `regional_markup_or_discount_pct`: `$this->regional_markup_or_discount_pct`
  - `transport_zone_surcharge_type`: `$this->transport_zone_surcharge_type->value`
  - `transport_zone_surcharge_value`: `$this->transport_zone_surcharge_value`
  - `transport_zone_weight_tiers`: `$this->transport_zone_weight_tiers ?? []`
  - `priority`: `$this->priority`
  - `valid_from`: `$this->valid_from?->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `overrides_count`: `$this->overrides_count ?? ($this->relationLoaded('overrides') ? $this->overrides->count() : null)`
  - `overrides`: `$this->relationLoaded('overrides') ? $this->overrides->map(static fn($row): array => ['id' => $row->id, 'product_id' => $row->product_id, 'override_unit_price' => $row->override_unit_price, 'min_quantity' => $row->min_quantity])->values()->all() : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/geo-price-lists/resolve-price`

- **Route Name**: `multi-branch.geo-price-lists.resolve`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ResolvePriceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `product_id`: `['required', 'uuid']`
    - `quantity`: `['required', 'numeric', 'gt:0']`
    - `date`: `['sometimes', 'date_format:Y-m-d']`
    - `country`: `['nullable', 'string', 'size:2']`
    - `canton`: `['nullable', 'string', 'size:2']`
    - `region`: `['nullable', 'string', 'max:60']`
    - `province`: `['nullable', 'string', 'size:2']`
    - `branch_id`: `['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `currency`: `['nullable', Rule::in(['CHF', 'EUR'])]`
    - `weight_kg`: `['nullable', 'numeric', 'min:0']`
    - `price_list_id`: `['nullable', 'uuid', Rule::exists('geographic_regional_price_lists', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($price->toArray(), $this->message('price_resolved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/geo-price-lists/{id}`

- **Route Name**: `multi-branch.geo-price-lists.show`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\GeoPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency_code`: `$this->currency_code`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `region_canton_or_branch_list`: `GeoZoneMatcher::normalize($this->region_canton_or_branch_list)`
  - `regional_markup_or_discount_pct`: `$this->regional_markup_or_discount_pct`
  - `transport_zone_surcharge_type`: `$this->transport_zone_surcharge_type->value`
  - `transport_zone_surcharge_value`: `$this->transport_zone_surcharge_value`
  - `transport_zone_weight_tiers`: `$this->transport_zone_weight_tiers ?? []`
  - `priority`: `$this->priority`
  - `valid_from`: `$this->valid_from?->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `overrides_count`: `$this->overrides_count ?? ($this->relationLoaded('overrides') ? $this->overrides->count() : null)`
  - `overrides`: `$this->relationLoaded('overrides') ? $this->overrides->map(static fn($row): array => ['id' => $row->id, 'product_id' => $row->product_id, 'override_unit_price' => $row->override_unit_price, 'min_quantity' => $row->min_quantity])->values()->all() : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/geo-price-lists/{id}`

- **Route Name**: `multi-branch.geo-price-lists.update`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveGeoPriceListRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `[$required, 'string', 'max:30', 'regex:/^[A-Za-z0-9._\-]+$/', Rule::unique('geographic_regional_price_lists', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')->ignore($this->route('id'))]`
    - `name`: `[$required, 'string', 'max:200']`
    - `currency_code`: `[$required, Rule::in(['CHF', 'EUR'])]`
    - `base_price_list_id`: `['nullable', 'uuid', Rule::exists('price_lists', 'id')->where('tenant_id', $tenantId)]`
    - `region_canton_or_branch_list`: `['nullable', 'array']`
    - `region_canton_or_branch_list.countries`: `['nullable', 'array']`
    - `region_canton_or_branch_list.countries.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.cantons`: `['nullable', 'array']`
    - `region_canton_or_branch_list.cantons.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.regions`: `['nullable', 'array']`
    - `region_canton_or_branch_list.regions.*`: `['string', 'max:60']`
    - `region_canton_or_branch_list.provinces`: `['nullable', 'array']`
    - `region_canton_or_branch_list.provinces.*`: `['string', 'size:2']`
    - `region_canton_or_branch_list.branch_ids`: `['nullable', 'array']`
    - `region_canton_or_branch_list.branch_ids.*`: `['uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `regional_markup_or_discount_pct`: `['sometimes', 'numeric', 'between:-100,1000']`
    - `transport_zone_surcharge_type`: `['sometimes', Rule::in(SurchargeType::values())]`
    - `transport_zone_surcharge_value`: `['sometimes', 'numeric', 'min:0']`
    - `transport_zone_weight_tiers`: `['nullable', 'array']`
    - `transport_zone_weight_tiers.*.up_to_kg`: `['nullable', 'numeric', 'gt:0']`
    - `transport_zone_weight_tiers.*.amount`: `['required_with:transport_zone_weight_tiers', 'numeric', 'min:0']`
    - `priority`: `['sometimes', 'integer', 'between:0,100000']`
    - `valid_from`: `['nullable', 'date_format:Y-m-d']`
    - `valid_to`: `['nullable', 'date_format:Y-m-d']`
    - `is_active`: `['sometimes', 'boolean']`
    - `overrides`: `['sometimes', 'array', 'max:5000']`
    - `overrides.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `overrides.*.override_unit_price`: `['required', 'numeric', 'min:0']`
    - `overrides.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\GeoPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency_code`: `$this->currency_code`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `region_canton_or_branch_list`: `GeoZoneMatcher::normalize($this->region_canton_or_branch_list)`
  - `regional_markup_or_discount_pct`: `$this->regional_markup_or_discount_pct`
  - `transport_zone_surcharge_type`: `$this->transport_zone_surcharge_type->value`
  - `transport_zone_surcharge_value`: `$this->transport_zone_surcharge_value`
  - `transport_zone_weight_tiers`: `$this->transport_zone_weight_tiers ?? []`
  - `priority`: `$this->priority`
  - `valid_from`: `$this->valid_from?->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `overrides_count`: `$this->overrides_count ?? ($this->relationLoaded('overrides') ? $this->overrides->count() : null)`
  - `overrides`: `$this->relationLoaded('overrides') ? $this->overrides->map(static fn($row): array => ['id' => $row->id, 'product_id' => $row->product_id, 'override_unit_price' => $row->override_unit_price, 'min_quantity' => $row->min_quantity])->values()->all() : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/multi-branch/geo-price-lists/{id}`

- **Route Name**: `multi-branch.geo-price-lists.destroy`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('price_list_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/geo-price-lists/{id}/overrides`

- **Route Name**: `multi-branch.geo-price-lists.overrides`
- **Action**: `Modules\MultiBranch\Http\Controllers\GeoPriceListController@overrides`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SyncOverridesRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `overrides`: `['present', 'array', 'max:5000']`
    - `overrides.*.product_id`: `['required', 'uuid', Rule::exists('products', 'id')->where('tenant_id', $tenantId)]`
    - `overrides.*.override_unit_price`: `['required', 'numeric', 'min:0']`
    - `overrides.*.min_quantity`: `['nullable', 'numeric', 'gt:0']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\GeoPriceListResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `currency_code`: `$this->currency_code`
  - `base_price_list_id`: `$this->base_price_list_id`
  - `region_canton_or_branch_list`: `GeoZoneMatcher::normalize($this->region_canton_or_branch_list)`
  - `regional_markup_or_discount_pct`: `$this->regional_markup_or_discount_pct`
  - `transport_zone_surcharge_type`: `$this->transport_zone_surcharge_type->value`
  - `transport_zone_surcharge_value`: `$this->transport_zone_surcharge_value`
  - `transport_zone_weight_tiers`: `$this->transport_zone_weight_tiers ?? []`
  - `priority`: `$this->priority`
  - `valid_from`: `$this->valid_from?->format('Y-m-d')`
  - `valid_to`: `$this->valid_to?->format('Y-m-d')`
  - `is_active`: `$this->is_active`
  - `overrides_count`: `$this->overrides_count ?? ($this->relationLoaded('overrides') ? $this->overrides->count() : null)`
  - `overrides`: `$this->relationLoaded('overrides') ? $this->overrides->map(static fn($row): array => ['id' => $row->id, 'product_id' => $row->product_id, 'override_unit_price' => $row->override_unit_price, 'min_quantity' => $row->min_quantity])->values()->all() : null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/reports/branch-profit-and-loss`

- **Route Name**: `multi-branch.reports.profit-and-loss`
- **Action**: `Modules\MultiBranch\Http\Controllers\ReportController@profitAndLoss`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ProfitAndLossRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `from`: `['required', 'date_format:Y-m-d']`
    - `to`: `['required', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `branch_ids`: `['sometimes', 'array']`
    - `branch_ids.*`: `['uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($handler->handle(new GetBranchProfitAndLossQuery($data['from'], $data['to'], $data['branch_ids'] ?? null)), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/sequences`

- **Route Name**: `multi-branch.sequences.index`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\ListFilterRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['sometimes', 'nullable', 'string', 'max:100']`
    - `is_active`: `['sometimes', 'boolean']`
    - `branch_type`: `['sometimes', 'string', 'max:60']`
    - `branch_id`: `['sometimes', 'uuid']`
    - `document_type`: `['sometimes', 'string', 'max:40']`
    - `fiscal_year`: `['sometimes', 'integer', 'between:2000,2100']`
    - `currency_code`: `['sometimes', 'string', 'size:3']`
    - `per_page`: `['sometimes', 'integer', 'between:1,100']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/sequences`

- **Route Name**: `multi-branch.sequences.store`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveSequenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `branch_id`: `[$required, 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `document_type`: `[$required, Rule::in(SequenceDocumentType::values())]`
    - `fiscal_year`: `[$required, 'integer', 'between:2000,2100']`
    - `prefix_pattern`: `[$required, 'string', 'max:120']`
    - `padding_length`: `['sometimes', 'integer', 'between:1,12']`
    - `strict_chronological_lock`: `['sometimes', 'boolean']`
    - `sdi_series_code`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\SequenceResource`
  - `id`: `$this->id`
  - `branch_id`: `$this->branch_id`
  - `branch_code`: `$branch?->branch_code`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `activity_code`: `$activity?->activity_code`
  - `document_type`: `$this->document_type->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix_pattern`: `$this->prefix_pattern`
  - `padding_length`: `$this->padding_length`
  - `current_last_number`: `$this->current_last_number`
  - `last_issued_document_date`: `$this->last_issued_document_date?->format('Y-m-d')`
  - `strict_chronological_lock`: `$this->strict_chronological_lock`
  - `sdi_series_code`: `$this->sdi_series_code`
  - `last_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number)`
  - `next_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number + 1)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/sequences/allocate`

- **Route Name**: `multi-branch.sequences.allocate`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@allocate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\AllocateNumberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `sequence_id`: `['required_without:branch_id', 'nullable', 'uuid', Rule::exists('sectional_document_sequences', 'id')->where('tenant_id', $tenantId)]`
    - `branch_id`: `['required_without:sequence_id', 'nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `document_type`: `['required_without:sequence_id', 'nullable', Rule::in(SequenceDocumentType::values())]`
    - `fiscal_year`: `['nullable', 'integer', 'between:2000,2100']`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `document_date`: `['required', 'date_format:Y-m-d']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($number->toArray(), $this->message('number_allocated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/multi-branch/sequences/preview`

- **Route Name**: `multi-branch.sequences.preview`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\PreviewSequenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `branch_id`: `['required', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `fiscal_year`: `['sometimes', 'integer', 'between:2000,2100']`
    - `prefix_pattern`: `['required', 'string', 'max:120']`
    - `padding_length`: `['sometimes', 'integer', 'between:1,12']`
    - `current_last_number`: `['sometimes', 'integer', 'min:0']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($service->preview($request->validated()), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/sequences/{id}`

- **Route Name**: `multi-branch.sequences.show`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\SequenceResource`
  - `id`: `$this->id`
  - `branch_id`: `$this->branch_id`
  - `branch_code`: `$branch?->branch_code`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `activity_code`: `$activity?->activity_code`
  - `document_type`: `$this->document_type->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix_pattern`: `$this->prefix_pattern`
  - `padding_length`: `$this->padding_length`
  - `current_last_number`: `$this->current_last_number`
  - `last_issued_document_date`: `$this->last_issued_document_date?->format('Y-m-d')`
  - `strict_chronological_lock`: `$this->strict_chronological_lock`
  - `sdi_series_code`: `$this->sdi_series_code`
  - `last_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number)`
  - `next_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number + 1)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/sequences/{id}`

- **Route Name**: `multi-branch.sequences.update`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveSequenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `branch_id`: `[$required, 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `separate_vat_activity_art36_id`: `['nullable', 'uuid', Rule::exists('separate_vat_activities_art36', 'id')->where('tenant_id', $tenantId)]`
    - `document_type`: `[$required, Rule::in(SequenceDocumentType::values())]`
    - `fiscal_year`: `[$required, 'integer', 'between:2000,2100']`
    - `prefix_pattern`: `[$required, 'string', 'max:120']`
    - `padding_length`: `['sometimes', 'integer', 'between:1,12']`
    - `strict_chronological_lock`: `['sometimes', 'boolean']`
    - `sdi_series_code`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\MultiBranch\Http\Resources\SequenceResource`
  - `id`: `$this->id`
  - `branch_id`: `$this->branch_id`
  - `branch_code`: `$branch?->branch_code`
  - `separate_vat_activity_art36_id`: `$this->separate_vat_activity_art36_id`
  - `activity_code`: `$activity?->activity_code`
  - `document_type`: `$this->document_type->value`
  - `fiscal_year`: `$this->fiscal_year`
  - `prefix_pattern`: `$this->prefix_pattern`
  - `padding_length`: `$this->padding_length`
  - `current_last_number`: `$this->current_last_number`
  - `last_issued_document_date`: `$this->last_issued_document_date?->format('Y-m-d')`
  - `strict_chronological_lock`: `$this->strict_chronological_lock`
  - `sdi_series_code`: `$this->sdi_series_code`
  - `last_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number)`
  - `next_formatted_number`: `$this->render($branch?->branch_code, $activity?->activity_code, $this->current_last_number + 1)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/multi-branch/sequences/{id}`

- **Route Name**: `multi-branch.sequences.destroy`
- **Action**: `Modules\MultiBranch\Http\Controllers\SequenceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('sequence_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/multi-branch/users/{userId}/branch-assignments`

- **Route Name**: `multi-branch.assignments.show`
- **Action**: `Modules\MultiBranch\Http\Controllers\ContextController@assignments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($service->forUser($userId)->map(static fn(UserBranchAssignment $row): array => ['id' => $row->id, 'user_id' => $row->user_id, 'branch_id' => $row->branch_id, 'branch_code' => $row->branch?->branch_code, 'is_default_branch' => $row->is_default_branch, 'can_view_all_branches' => $row->can_view_all_branches])->values()->all(), $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/multi-branch/users/{userId}/branch-assignments`

- **Route Name**: `multi-branch.assignments.update`
- **Action**: `Modules\MultiBranch\Http\Controllers\ContextController@updateAssignments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:multi_branch`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\MultiBranch\Http\Requests\SaveAssignmentsRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `assignments`: `['present', 'array', 'max:500']`
    - `assignments.*.branch_id`: `['nullable', 'uuid', Rule::exists('company_branch_locations', 'id')->where('tenant_id', $tenantId)]`
    - `assignments.*.is_default_branch`: `['sometimes', 'boolean']`
    - `assignments.*.can_view_all_branches`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($service->replace($userId, $request->validated('assignments'))->map(static fn(UserBranchAssignment $row): array => ['id' => $row->id, 'user_id' => $row->user_id, 'branch_id' => $row->branch_id, 'branch_code' => $row->branch?->branch_code, 'is_default_branch' => $row->is_default_branch, 'can_view_all_branches' => $row->can_view_all_branches])->values()->all(), $this->message('assignments_saved'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

