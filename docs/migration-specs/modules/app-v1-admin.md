# Modulo: APP V1 ADMIN

Totale endpoint: **11**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/admin/access-options` | `admin.access-options` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/tenant-access-requests` | `admin.tenant-access-requests.index` | `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/tenant-access-requests/{id}/approve` | `admin.tenant-access-requests.approve` | `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@approve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/tenant-access-requests/{id}/move` | `admin.tenant-access-requests.move` | `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@move` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/admin/tenant-access-requests/{id}/reject` | `admin.tenant-access-requests.reject` | `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@reject` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/tenants` | `admin.tenants.index` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@tenants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/tenants/{id}/plan` | `admin.tenants.plan` | `App\Http\Controllers\Api\V1\Admin\TenantPlanController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/users` | `admin.users.index` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@users` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/admin/users/{userId}/tenants` | `admin.users.tenants.index` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@userTenants` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/admin/users/{userId}/tenants/{tenantId}` | `admin.users.tenants.update` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@saveUserTenant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |
| `DELETE` | `/api/v1/admin/users/{userId}/tenants/{tenantId}` | `admin.users.tenants.destroy` | `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@removeUserTenant` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsurePlatformAdmin, App\Http\Middleware\SetLocale` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/admin/access-options`

- **Route Name**: `admin.access-options`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401)
- **Inline Response**: `successResponse(data: ['roles' => $this->memberships->roles(), 'modules' => $this->memberships->modules(), 'levels' => $this->memberships->levels()], message: 'Access options retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->roles()`, `$this->memberships->modules()`, `$this->memberships->levels()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/tenant-access-requests`

- **Route Name**: `admin.tenant-access-requests.index`
- **Action**: `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in([TenantAccessRequest::PENDING, TenantAccessRequest::APPROVED, TenantAccessRequest::REJECTED])]`
  - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **JsonResource**: `App\Http\Resources\TenantAccessRequestResource`
  - `id`: `$this->id`
  - `status`: `$this->status`
  - `requested_company_name`: `$this->requested_company_name`
  - `requested_tax_id`: `$this->requested_tax_id`
  - `requested_country`: `$this->requested_country`
  - `tenant`: `$this->tenant ? ['id' => $this->tenant->id, 'name' => $this->tenant->name] : null`
  - `user`: `['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email, 'email_verified_at' => $this->user->email_verified_at?->toIso8601String()]`
  - `decided_by`: `$this->decided_by`
  - `decided_at`: `$this->decided_at?->toIso8601String()`
  - `rejection_reason`: `$this->rejection_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['user', 'tenant']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/tenant-access-requests/{id}/approve`

- **Route Name**: `admin.tenant-access-requests.approve`
- **Action**: `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@approve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Admin\DecideTenantAccessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role`: `['nullable', 'string', 'in:owner,admin,accountant,accountant_readonly,secretary,customs,childcare_manager,educator,receptionist,technician,member']`
    - `tenant_id`: `[$this->routeIs('admin.tenant-access-requests.move') ? 'required' : 'prohibited', 'uuid', 'exists:tenants,id']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decisions->approve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/tenant-access-requests/{id}/move`

- **Route Name**: `admin.tenant-access-requests.move`
- **Action**: `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@move`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Admin\DecideTenantAccessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role`: `['nullable', 'string', 'in:owner,admin,accountant,accountant_readonly,secretary,customs,childcare_manager,educator,receptionist,technician,member']`
    - `tenant_id`: `[$this->routeIs('admin.tenant-access-requests.move') ? 'required' : 'prohibited', 'uuid', 'exists:tenants,id']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decisions->move()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/admin/tenant-access-requests/{id}/reject`

- **Route Name**: `admin.tenant-access-requests.reject`
- **Action**: `App\Http\Controllers\Api\V1\Admin\TenantAccessRequestController@reject`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Admin\DecideTenantAccessRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `role`: `['nullable', 'string', 'in:owner,admin,accountant,accountant_readonly,secretary,customs,childcare_manager,educator,receptionist,technician,member']`
    - `tenant_id`: `[$this->routeIs('admin.tenant-access-requests.move') ? 'required' : 'prohibited', 'uuid', 'exists:tenants,id']`
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->decisions->reject()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/tenants`

- **Route Name**: `admin.tenants.index`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@tenants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `search`: `['nullable', 'string', 'max:100']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **Inline Response**: `successResponse(data: $page->items(), message: 'Tenants retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/tenants/{id}/plan`

- **Route Name**: `admin.tenants.plan`
- **Action**: `App\Http\Controllers\Api\V1\Admin\TenantPlanController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Admin\UpdateTenantPlanRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `plan_code`: `['sometimes', 'string', Rule::in(app(AccessPlanLimits::class)->planCodes())]`
    - `max_users`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:1000000']`
    - `max_custom_roles`: `['sometimes', 'nullable', 'integer', 'min:0', 'max:100000']`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse(data: $this->limits->describe($tenant), message: 'Plan saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->limits->update()`, `$this->audit->record()`, `$this->limits->describe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/users`

- **Route Name**: `admin.users.index`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@users`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `search`: `['nullable', 'string', 'max:100']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 422)
- **Inline Response**: `successResponse(data: $page->items(), message: 'Users retrieved', meta: ['current_page' => $page->currentPage(), 'from' => $page->firstItem(), 'last_page' => $page->lastPage(), 'per_page' => $page->perPage(), 'to' => $page->lastItem(), 'total' => $page->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/admin/users/{userId}/tenants`

- **Route Name**: `admin.users.tenants.index`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@userTenants`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 404)
- **Inline Response**: `successResponse(data: $this->memberships->tenantsOf($user), message: 'Tenant access retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->tenantsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/admin/users/{userId}/tenants/{tenantId}`

- **Route Name**: `admin.users.tenants.update`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@saveUserTenant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `userId`, `tenantId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\SaveTenantMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `[$this->routeIs('settings.users.store') ? 'required' : 'prohibited', 'email:rfc', 'max:255']`
    - `role`: `['sometimes', 'string', Rule::in($memberships->roles())]`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in($memberships->levels())]`

#### Response Schema (Status: 200, 401, 404, 422)
- **Inline Response**: `successResponse(data: $this->memberships->tenantsOf($user), message: 'Tenant access saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->save()`, `$this->memberships->tenantsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SodConflictException)`
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/admin/users/{userId}/tenants/{tenantId}`

- **Route Name**: `admin.users.tenants.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Admin\UserTenantAccessController@removeUserTenant`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsurePlatformAdmin`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: `userId`, `tenantId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 404)
- **Inline Response**: `successResponse(data: $this->memberships->tenantsOf($user), message: 'Tenant access removed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->remove()`, `$this->memberships->tenantsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

