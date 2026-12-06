# Modulo: HEALTH EXPENSES

Totale endpoint: **8**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/tessera-sanitaria/expenses` | `tessera-sanitaria.expenses.index` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `POST` | `/api/v1/tessera-sanitaria/expenses` | `tessera-sanitaria.expenses.store` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `GET|HEAD` | `/api/v1/tessera-sanitaria/expenses/{id}` | `tessera-sanitaria.expenses.show` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `DELETE` | `/api/v1/tessera-sanitaria/expenses/{id}` | `tessera-sanitaria.expenses.destroy` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `GET|HEAD` | `/api/v1/tessera-sanitaria/export` | `tessera-sanitaria.export` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@export` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `GET|HEAD` | `/api/v1/tessera-sanitaria/settings` | `tessera-sanitaria.settings.show` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `PUT` | `/api/v1/tessera-sanitaria/settings` | `tessera-sanitaria.settings.update` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |
| `GET|HEAD` | `/api/v1/tessera-sanitaria/summary` | `tessera-sanitaria.summary` | `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/tessera-sanitaria/expenses`

- **Route Name**: `tessera-sanitaria.expenses.index`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['nullable', 'integer', 'min:2014', 'max:2100']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($expenses->items(), 'Health expenses retrieved', meta: ['total' => $expenses->total(), 'current_page' => $expenses->currentPage(), 'last_page' => $expenses->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/tessera-sanitaria/expenses`

- **Route Name**: `tessera-sanitaria.expenses.store`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\HealthExpenses\Http\Requests\StoreHealthExpenseRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', 'in:invoice,commercial_document']`
    - `document_id`: `['required', 'uuid']`
    - `expense_type`: `['required', 'in:TK,FC,FV,SV,SP,AD,AS,SR,CT,PI,IC,AA']`
    - `expense_flag`: `['nullable', 'in:1,2']`
    - `payment_date`: `['required', 'date_format:Y-m-d']`
    - `is_advance_payment`: `['nullable', 'boolean']`
    - `amount`: `['nullable', 'numeric', 'gt:0', 'max:99999.99']`
    - `tax_rate`: `['nullable', 'numeric', 'between:0,99.99', 'prohibits:vat_nature']`
    - `vat_nature`: `['nullable', 'string', 'max:4']`
    - `device_number`: `['nullable', 'string', 'regex:/^[0-9]{1,3}$/']`
    - `patient_fiscal_code`: `['nullable', 'required_unless:patient_opposition,true,1', 'string', 'size:16', 'regex:/^[A-Za-z0-9]{16}$/']`
    - `patient_opposition`: `['nullable', 'boolean']`
    - `payment_traceable`: `['required', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($expense, 'Health expense flagged', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$this->currentSettings()->is_enabled)`
  - Branch: `if (HealthExpense::query()->where('document_type', $data['document_type'])->where('document_id', $data['document_id'])->exists())`
  - Branch: `if ($issueDate->toDateString() > $data['payment_date'] && !($data['is_advance_payment'] ?? false))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tessera-sanitaria/expenses/{id}`

- **Route Name**: `tessera-sanitaria.expenses.show`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(HealthExpense::findOrFail($id), 'Health expense retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/tessera-sanitaria/expenses/{id}`

- **Route Name**: `tessera-sanitaria.expenses.destroy`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Health expense flag removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tessera-sanitaria/export`

- **Route Name**: `tessera-sanitaria.export`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@export`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2014', 'max:2100']`
  - `format`: `['nullable', 'in:json,csv']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['format_status' => HealthExpenseExporter::FormatStatus, 'year' => (int) $validated['year'], 'rows' => $rows], 'Health expense data exported')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (($validated['format'] ?? 'json') === 'csv')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tessera-sanitaria/settings`

- **Route Name**: `tessera-sanitaria.settings.show`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->currentSettings(), 'Settings retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tessera-sanitaria/settings`

- **Route Name**: `tessera-sanitaria.settings.update`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `is_enabled`: `['required', 'boolean']`
  - `subject_type`: `['nullable', 'in:professional,structure']`
  - `owner_fiscal_code`: `['nullable', 'string', 'regex:/^[A-Za-z0-9]{11,16}$/']`
  - `region_code`: `['nullable', 'string', 'max:3']`
  - `asl_code`: `['nullable', 'string', 'max:3']`
  - `ssa_code`: `['nullable', 'string', 'max:6']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($settings, 'Settings updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tessera-sanitaria/summary`

- **Route Name**: `tessera-sanitaria.summary`
- **Action**: `Modules\HealthExpenses\Http\Controllers\HealthExpenseController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:health_expenses`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'min:2014', 'max:2100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($exporter->summary((int) $validated['year']), 'Health expense summary retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

