# Modulo: CORPORATE GROUP

Totale endpoint: **20**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/corporate-group/companies` | `corporate-group.companies.index` | `Modules\CorporateGroup\Http\Controllers\CompanyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/companies` | `corporate-group.companies.store` | `Modules\CorporateGroup\Http\Controllers\CompanyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/companies/{id}` | `corporate-group.companies.show` | `Modules\CorporateGroup\Http\Controllers\CompanyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `PUT` | `/api/v1/corporate-group/companies/{id}` | `corporate-group.companies.update` | `Modules\CorporateGroup\Http\Controllers\CompanyController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `DELETE` | `/api/v1/corporate-group/companies/{id}` | `corporate-group.companies.destroy` | `Modules\CorporateGroup\Http\Controllers\CompanyController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/companies/{id}/accounting-settings` | `corporate-group.settings.show` | `Modules\CorporateGroup\Http\Controllers\CompanyController@accountingSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `PUT` | `/api/v1/corporate-group/companies/{id}/accounting-settings` | `corporate-group.settings.update` | `Modules\CorporateGroup\Http\Controllers\CompanyController@updateAccountingSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/companies/{id}/members` | `corporate-group.members.index` | `Modules\CorporateGroup\Http\Controllers\CompanyController@members` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/companies/{id}/members` | `corporate-group.members.store` | `Modules\CorporateGroup\Http\Controllers\CompanyController@storeMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `DELETE` | `/api/v1/corporate-group/companies/{id}/members/{userId}` | `corporate-group.members.destroy` | `Modules\CorporateGroup\Http\Controllers\CompanyController@destroyMember` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/companies/{id}/sites` | `corporate-group.sites.index` | `Modules\CorporateGroup\Http\Controllers\CompanyController@sites` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/companies/{id}/sites` | `corporate-group.sites.store` | `Modules\CorporateGroup\Http\Controllers\CompanyController@storeSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `DELETE` | `/api/v1/corporate-group/companies/{id}/sites/{siteId}` | `corporate-group.sites.destroy` | `Modules\CorporateGroup\Http\Controllers\CompanyController@destroySite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/consolidation/runs` | `corporate-group.consolidation.index` | `Modules\CorporateGroup\Http\Controllers\ConsolidationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/consolidation/runs` | `corporate-group.consolidation.store` | `Modules\CorporateGroup\Http\Controllers\ConsolidationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/consolidation/runs/{id}` | `corporate-group.consolidation.show` | `Modules\CorporateGroup\Http\Controllers\ConsolidationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/intercompany/transactions` | `corporate-group.intercompany.index` | `Modules\CorporateGroup\Http\Controllers\IntercompanyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/intercompany/transactions` | `corporate-group.intercompany.store` | `Modules\CorporateGroup\Http\Controllers\IntercompanyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `GET|HEAD` | `/api/v1/corporate-group/intercompany/transactions/{id}` | `corporate-group.intercompany.show` | `Modules\CorporateGroup\Http\Controllers\IntercompanyController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |
| `POST` | `/api/v1/corporate-group/intercompany/transactions/{id}/cancel` | `corporate-group.intercompany.cancel` | `Modules\CorporateGroup\Http\Controllers\IntercompanyController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/corporate-group/companies`

- **Route Name**: `corporate-group.companies.index`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $companies])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/companies`

- **Route Name**: `corporate-group.companies.store`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:30', Rule::unique('companies', 'code')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
  - `legal_name`: `['required', 'string', 'max:255']`
  - `trade_name`: `['nullable', 'string', 'max:255']`
  - `vat_number`: `['nullable', 'string', 'max:30']`
  - `tax_code`: `['nullable', 'string', 'max:30']`
  - `country`: `['nullable', 'string', 'size:2']`
  - `currency`: `['nullable', 'string', 'size:3']`
  - `parent_company_id`: `['nullable', 'uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)]`
  - `consolidation_method`: `['nullable', Rule::in(['full', 'proportional', 'equity'])]`
  - `ownership_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`
  - `shares_master_data`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $company->refresh()], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/companies/{id}`

- **Route Name**: `corporate-group.companies.show`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => Company::query()->with(['sites', 'accountingSettings'])->findOrFail($id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['sites', 'accountingSettings']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/corporate-group/companies/{id}`

- **Route Name**: `corporate-group.companies.update`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `legal_name`: `['sometimes', 'string', 'max:255']`
  - `trade_name`: `['nullable', 'string', 'max:255']`
  - `vat_number`: `['nullable', 'string', 'max:30']`
  - `tax_code`: `['nullable', 'string', 'max:30']`
  - `parent_company_id`: `['nullable', 'uuid', Rule::exists('companies', 'id')->where('tenant_id', $company->tenant_id), Rule::notIn([$company->id])]`
  - `consolidation_method`: `['sometimes', Rule::in(['full', 'proportional', 'equity'])]`
  - `ownership_percentage`: `['sometimes', 'numeric', 'min:0', 'max:100']`
  - `shares_master_data`: `['sometimes', 'boolean']`
  - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $company->refresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-group/companies/{id}`

- **Route Name**: `corporate-group.companies.destroy`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/companies/{id}/accounting-settings`

- **Route Name**: `corporate-group.settings.show`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@accountingSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => CompanyAccountingSetting::query()->where('company_id', $id)->first()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/corporate-group/companies/{id}/accounting-settings`

- **Route Name**: `corporate-group.settings.update`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@updateAccountingSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `ic_receivable_account_id`: `$account()`
  - `ic_payable_account_id`: `$account()`
  - `ic_revenue_account_id`: `$account()`
  - `ic_expense_account_id`: `$account()`
  - `vat_payable_account_id`: `$account()`
  - `vat_receivable_account_id`: `$account()`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $settings->refresh()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/companies/{id}/members`

- **Route Name**: `corporate-group.members.index`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@members`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => CompanyMember::query()->where('company_id', $id)->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/companies/{id}/members`

- **Route Name**: `corporate-group.members.store`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@storeMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `user_id`: `['required', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', $company->tenant_id)]`
  - `role`: `['required', Rule::in(array_keys(P::roleMatrix()))]`
  - `permissions`: `['nullable', 'array']`
  - `permissions.*`: `['string', Rule::in([...P::all(), '*', 'companies.*'])]`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $member->refresh()], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-group/companies/{id}/members/{userId}`

- **Route Name**: `corporate-group.members.destroy`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@destroyMember`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`, `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/companies/{id}/sites`

- **Route Name**: `corporate-group.sites.index`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@sites`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => CompanySite::query()->where('company_id', $id)->orderBy('code')->get()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/companies/{id}/sites`

- **Route Name**: `corporate-group.sites.store`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@storeSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `code`: `['required', 'string', 'max:30', Rule::unique('company_sites', 'code')->where('company_id', $company->id)->whereNull('deleted_at')]`
  - `name`: `['required', 'string', 'max:255']`
  - `site_type`: `['nullable', Rule::in(['headquarters', 'branch', 'plant', 'warehouse', 'office'])]`
  - `address_line`: `['nullable', 'string', 'max:255']`
  - `city`: `['nullable', 'string', 'max:120']`
  - `postal_code`: `['nullable', 'string', 'max:20']`
  - `province`: `['nullable', 'string', 'max:10']`
  - `country`: `['nullable', 'string', 'size:2']`
  - `cost_center_id`: `['nullable', 'uuid']`
  - `profit_center_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $site->refresh()], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/corporate-group/companies/{id}/sites/{siteId}`

- **Route Name**: `corporate-group.sites.destroy`
- **Action**: `Modules\CorporateGroup\Http\Controllers\CompanyController@destroySite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`, `siteId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, 204)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/consolidation/runs`

- **Route Name**: `corporate-group.consolidation.index`
- **Action**: `Modules\CorporateGroup\Http\Controllers\ConsolidationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $runs])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/consolidation/runs`

- **Route Name**: `corporate-group.consolidation.store`
- **Action**: `Modules\CorporateGroup\Http\Controllers\ConsolidationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['nullable', 'string', 'max:255']`
  - `period_start`: `['required', 'date']`
  - `period_end`: `['required', 'date']`
  - `company_ids`: `['nullable', 'array']`
  - `company_ids.*`: `['uuid', Rule::exists('companies', 'id')->where('tenant_id', $tenantId)]`
  - `group_currency`: `['nullable', 'string', 'size:3']`
  - `exchange_rates`: `['nullable', 'array']`
  - `exchange_rates.*`: `['numeric', 'gt:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->service->report($this->service->consolidate($tenantId, $data, (string) $request->user()?->id))], 201))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->report()`, `$this->service->consolidate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/consolidation/runs/{id}`

- **Route Name**: `corporate-group.consolidation.show`
- **Action**: `Modules\CorporateGroup\Http\Controllers\ConsolidationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->service->report($run)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/intercompany/transactions`

- **Route Name**: `corporate-group.intercompany.index`
- **Action**: `Modules\CorporateGroup\Http\Controllers\IntercompanyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $transactions])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/intercompany/transactions`

- **Route Name**: `corporate-group.intercompany.store`
- **Action**: `Modules\CorporateGroup\Http\Controllers\IntercompanyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `seller_company_id`: `['required', 'uuid', 'different:buyer_company_id']`
  - `buyer_company_id`: `['required', 'uuid']`
  - `transaction_type`: `['nullable', Rule::in(['goods', 'services', 'recharge'])]`
  - `transaction_date`: `['required', 'date']`
  - `currency`: `['nullable', 'string', 'size:3']`
  - `net_amount`: `['required', 'numeric', 'gt:0']`
  - `tax_amount`: `['nullable', 'numeric', 'min:0']`
  - `description`: `['nullable', 'string', 'max:500']`
  - `reference`: `['nullable', 'string', 'max:60']`
  - `lines`: `['nullable', 'array']`
  - `lines.*.description`: `['required_with:lines', 'string']`
  - `lines.*.quantity`: `['required_with:lines', 'numeric', 'gt:0']`
  - `lines.*.unit_price`: `['required_with:lines', 'numeric', 'min:0']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $transaction], 201)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/corporate-group/intercompany/transactions/{id}`

- **Route Name**: `corporate-group.intercompany.show`
- **Action**: `Modules\CorporateGroup\Http\Controllers\IntercompanyController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => array_merge($transaction->toArray(), ['documents' => $visible])])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'documents'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/corporate-group/intercompany/transactions/{id}/cancel`

- **Route Name**: `corporate-group.intercompany.cancel`
- **Action**: `Modules\CorporateGroup\Http\Controllers\IntercompanyController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Modules\CorporateGroup\Http\Middleware\ResolveCompanyContext`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `reversal_date`: `['nullable', 'date']`
  - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->service->cancel($transaction, $data['reversal_date'] ?? null, $data['reason'] ?? null, (string) $request->user()?->id)]))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->service->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

