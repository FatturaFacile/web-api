# Modulo: APP V1 SETTINGS

Totale endpoint: **27**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/settings/access-options` | `settings.access-options` | `App\Http\Controllers\Api\V1\Settings\TenantMemberController@options` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/audit` | `settings.access.audit` | `App\Http\Controllers\Api\V1\Settings\AccessOverviewController@audit` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/delegations` | `settings.access.delegations.index` | `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/access/delegations` | `settings.access.delegations.store` | `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/access/delegations/{id}` | `settings.access.delegations.destroy` | `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/limits` | `settings.access.limits` | `App\Http\Controllers\Api\V1\Settings\AccessOverviewController@limits` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/matrix` | `settings.access.matrix` | `App\Http\Controllers\Api\V1\Settings\AccessRoleController@matrix` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/roles` | `settings.access.roles.index` | `App\Http\Controllers\Api\V1\Settings\AccessRoleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/access/roles` | `settings.access.roles.store` | `App\Http\Controllers\Api\V1\Settings\AccessRoleController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/access/roles/{id}` | `settings.access.roles.update` | `App\Http\Controllers\Api\V1\Settings\AccessRoleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/access/roles/{id}` | `settings.access.roles.destroy` | `App\Http\Controllers\Api\V1\Settings\AccessRoleController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/access/teams` | `settings.access.teams.index` | `App\Http\Controllers\Api\V1\Settings\AccessTeamController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/access/teams` | `settings.access.teams.store` | `App\Http\Controllers\Api\V1\Settings\AccessTeamController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/access/teams/{id}` | `settings.access.teams.update` | `App\Http\Controllers\Api\V1\Settings\AccessTeamController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/access/teams/{id}` | `settings.access.teams.destroy` | `App\Http\Controllers\Api\V1\Settings\AccessTeamController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/access/teams/{id}/members` | `settings.access.teams.members` | `App\Http\Controllers\Api\V1\Settings\AccessTeamController@members` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/settings/invitations` | `settings.invitations.index` | `App\Http\Controllers\Api\V1\Settings\InvitationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/invitations` | `settings.invitations.store` | `App\Http\Controllers\Api\V1\Settings\InvitationController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/invitations/{id}` | `settings.invitations.destroy` | `App\Http\Controllers\Api\V1\Settings\InvitationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/invitations/{id}/resend` | `settings.invitations.resend` | `App\Http\Controllers\Api\V1\Settings\InvitationController@resend` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users` | `settings.users.store` | `App\Http\Controllers\Api\V1\Settings\TenantMemberController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users/import` | `settings.users.import` | `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@import` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `PUT` | `/api/v1/settings/users/{userId}` | `settings.users.update` | `App\Http\Controllers\Api\V1\Settings\TenantMemberController@update` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/settings/users/{userId}` | `settings.users.destroy` | `App\Http\Controllers\Api\V1\Settings\TenantMemberController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users/{userId}/reactivate` | `settings.users.reactivate` | `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@reactivate` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users/{userId}/suspend` | `settings.users.suspend` | `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@suspend` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/settings/users/{userId}/unlock` | `settings.users.unlock` | `App\Http\Controllers\Api\V1\Settings\MemberUnlockController@unlock` | `api, Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/settings/access-options`

- **Route Name**: `settings.access-options`
- **Action**: `App\Http\Controllers\Api\V1\Settings\TenantMemberController@options`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['roles' => $this->memberships->roles(), 'modules' => $this->memberships->modules(), 'levels' => $this->memberships->levels()], message: 'Access options retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->memberships->roles()`, `$this->memberships->modules()`, `$this->memberships->levels()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/audit`

- **Route Name**: `settings.access.audit`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessOverviewController@audit`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['sometimes', 'nullable', 'string', 'in:' . implode(',', AccessAudit::Types)]`
  - `per_page`: `['sometimes', 'integer', 'min:5', 'max:100']`
  - `page`: `['sometimes', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Access\AccessAuditEventResource`
  - `id`: `$this->id`
  - `event`: `$event`
  - `type`: `implode('.', array_slice(explode('.', $event), 0, 2))`
  - `subject_id`: `$this->resource_id`
  - `actor`: `$this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name, 'email' => $this->user->email]`
  - `old_values`: `$this->old_values`
  - `new_values`: `$this->new_values`
  - `ip_address`: `$this->ip_address`
  - `created_at`: `Carbon::parse($this->event_timestamp)->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!empty($validated['type']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/delegations`

- **Route Name**: `settings.access.delegations.index`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Access\DelegationResource`
  - `id`: `$this->id`
  - `delegator`: `$this->party($this->delegator)`
  - `delegate`: `$this->party($this->delegate)`
  - `role`: `$this->role`
  - `modules`: `$this->modules`
  - `reason`: `$this->reason`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `status`: `$this->status()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->list()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/access/delegations`

- **Route Name**: `settings.access.delegations.store`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveDelegationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `delegate_id`: `['required', 'uuid']`
    - `delegator_id`: `['sometimes', 'nullable', 'uuid']`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `modules`: `['sometimes', 'nullable', 'array']`
    - `modules.*`: `['string', Rule::in(app(TenantMembershipService::class)->modules())]`
    - `reason`: `['sometimes', 'nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Access\DelegationResource`
  - `id`: `$this->id`
  - `delegator`: `$this->party($this->delegator)`
  - `delegate`: `$this->party($this->delegate)`
  - `role`: `$this->role`
  - `modules`: `$this->modules`
  - `reason`: `$this->reason`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `status`: `$this->status()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->delegations->create()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/access/delegations/{id}`

- **Route Name**: `settings.access.delegations.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessDelegationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Delegation revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->delegations->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/limits`

- **Route Name**: `settings.access.limits`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessOverviewController@limits`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->limits->describe($this->tenantContext->getTenant()), message: 'Access limits retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->limits->describe()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/matrix`

- **Route Name**: `settings.access.matrix`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessRoleController@matrix`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: $this->roles->matrix($this->tenantContext->getTenant()), message: 'Access matrix retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->matrix()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/roles`

- **Route Name**: `settings.access.roles.index`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessRoleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Access\CustomRoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_role`: `$this->base_role`
  - `modules`: `(object) $this->modules`
  - `members`: `(int) ($this->getAttribute('members') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->overview()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/access/roles`

- **Route Name**: `settings.access.roles.store`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessRoleController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveCustomRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'min:2', 'max:120']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `base_role`: `[$creating ? 'required' : 'sometimes', 'string', Rule::in(app(CustomRoleService::class)->baseRoles())]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in(app(TenantMembershipService::class)->levels())]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Access\CustomRoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_role`: `$this->base_role`
  - `modules`: `(object) $this->modules`
  - `members`: `(int) ($this->getAttribute('members') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->roles->create()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/access/roles/{id}`

- **Route Name**: `settings.access.roles.update`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessRoleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveCustomRoleRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$creating ? 'required' : 'sometimes', 'string', 'min:2', 'max:120']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `base_role`: `[$creating ? 'required' : 'sometimes', 'string', Rule::in(app(CustomRoleService::class)->baseRoles())]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in(app(TenantMembershipService::class)->levels())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Access\CustomRoleResource`
  - `id`: `$this->id`
  - `key`: `$this->key`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `base_role`: `$this->base_role`
  - `modules`: `(object) $this->modules`
  - `members`: `(int) ($this->getAttribute('members') ?? 0)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->roles->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/access/roles/{id}`

- **Route Name**: `settings.access.roles.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessRoleController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Custom role deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->roles->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/access/teams`

- **Route Name**: `settings.access.teams.index`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessTeamController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Access\AccessTeamResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `custom_role_id`: `$this->custom_role_id`
  - `member_ids`: `$this->getAttribute('member_ids') ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->teams->list()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/access/teams`

- **Route Name**: `settings.access.teams.store`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessTeamController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveTeamRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'min:2', 'max:120']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Access\AccessTeamResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `custom_role_id`: `$this->custom_role_id`
  - `member_ids`: `$this->getAttribute('member_ids') ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->teams->create()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/access/teams/{id}`

- **Route Name**: `settings.access.teams.update`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessTeamController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveTeamRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$this->isMethod('POST') ? 'required' : 'sometimes', 'string', 'min:2', 'max:120']`
    - `description`: `['sometimes', 'nullable', 'string', 'max:500']`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Access\AccessTeamResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `custom_role_id`: `$this->custom_role_id`
  - `member_ids`: `$this->getAttribute('member_ids') ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->teams->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/access/teams/{id}`

- **Route Name**: `settings.access.teams.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessTeamController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Team deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->teams->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/access/teams/{id}/members`

- **Route Name**: `settings.access.teams.members`
- **Action**: `App\Http\Controllers\Api\V1\Settings\AccessTeamController@members`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SetTeamMembersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_ids`: `['present', 'array', 'max:1000']`
    - `user_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\Access\AccessTeamResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `custom_role_id`: `$this->custom_role_id`
  - `member_ids`: `$this->getAttribute('member_ids') ?? []`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->teams->setMembers()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (SodConflictException)`
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/settings/invitations`

- **Route Name**: `settings.invitations.index`
- **Action**: `App\Http\Controllers\Api\V1\Settings\InvitationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Access\InvitationResource`
  - `id`: `$this->id`
  - `email`: `$this->email`
  - `role`: `$this->role`
  - `custom_role_id`: `$this->custom_role_id`
  - `modules`: `$this->modules === null ? null : (object) $this->modules`
  - `team_ids`: `$this->team_ids ?? []`
  - `status`: `$this->effectiveStatus()`
  - `invited_by`: `$this->inviter?->name`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `last_sent_at`: `$this->last_sent_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->invitations->list()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/invitations`

- **Route Name**: `settings.invitations.store`
- **Action**: `App\Http\Controllers\Api\V1\Settings\InvitationController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\SaveInvitationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `['required', 'email:rfc', 'max:255']`
    - `role`: `['sometimes', 'string', Rule::in(array_values(array_diff($memberships->roles(), ['owner'])))]`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in($memberships->levels())]`
    - `team_ids`: `['sometimes', 'array']`
    - `team_ids.*`: `['uuid', Rule::exists('access_teams', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Access\InvitationResource`
  - `id`: `$this->id`
  - `email`: `$this->email`
  - `role`: `$this->role`
  - `custom_role_id`: `$this->custom_role_id`
  - `modules`: `$this->modules === null ? null : (object) $this->modules`
  - `team_ids`: `$this->team_ids ?? []`
  - `status`: `$this->effectiveStatus()`
  - `invited_by`: `$this->inviter?->name`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `last_sent_at`: `$this->last_sent_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'inviter'`
- **Service / Action Calls**: `$this->invitations->invite()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/invitations/{id}`

- **Route Name**: `settings.invitations.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Settings\InvitationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Invitation revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->invitations->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/invitations/{id}/resend`

- **Route Name**: `settings.invitations.resend`
- **Action**: `App\Http\Controllers\Api\V1\Settings\InvitationController@resend`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\Access\InvitationResource`
  - `id`: `$this->id`
  - `email`: `$this->email`
  - `role`: `$this->role`
  - `custom_role_id`: `$this->custom_role_id`
  - `modules`: `$this->modules === null ? null : (object) $this->modules`
  - `team_ids`: `$this->team_ids ?? []`
  - `status`: `$this->effectiveStatus()`
  - `invited_by`: `$this->inviter?->name`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `accepted_at`: `$this->accepted_at?->toIso8601String()`
  - `last_sent_at`: `$this->last_sent_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'inviter'`
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->invitations->resend()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users`

- **Route Name**: `settings.users.store`
- **Action**: `App\Http\Controllers\Api\V1\Settings\TenantMemberController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\SaveTenantMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `[$this->routeIs('settings.users.store') ? 'required' : 'prohibited', 'email:rfc', 'max:255']`
    - `role`: `['sometimes', 'string', Rule::in($memberships->roles())]`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in($memberships->levels())]`

#### Response Schema (Status: 201, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($user === null)`
  - Branch: `if ($this->tenantContext->getTenant()->users()->where('users.id', $user->id)->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/import`

- **Route Name**: `settings.users.import`
- **Action**: `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@import`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\Access\ImportUsersRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `file`: `['required', 'file', 'mimes:csv,txt', 'max:' . (int) config('access.import_max_kilobytes')]`
    - `dry_run`: `['sometimes', 'boolean']`
    - `default_role`: `['sometimes', 'nullable', 'string', Rule::in(app(CustomRoleService::class)->baseRoles())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: $report, message: $request->dryRun() ? 'Import checked' : 'Import completed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->import->run()`, `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/settings/users/{userId}`

- **Route Name**: `settings.users.update`
- **Action**: `App\Http\Controllers\Api\V1\Settings\TenantMemberController@update`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\SaveTenantMemberRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `email`: `[$this->routeIs('settings.users.store') ? 'required' : 'prohibited', 'email:rfc', 'max:255']`
    - `role`: `['sometimes', 'string', Rule::in($memberships->roles())]`
    - `custom_role_id`: `['sometimes', 'nullable', 'uuid', Rule::exists('tenant_custom_roles', 'id')->where('tenant_id', app(TenantContext::class)->getTenantId())->whereNull('deleted_at')]`
    - `modules`: `['sometimes', 'array']`
    - `modules.*`: `['string', Rule::in($memberships->levels())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/settings/users/{userId}`

- **Route Name**: `settings.users.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Settings\TenantMemberController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(message: 'Member removed from the tenant')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->memberships->remove()`, `$this->audit->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($refusal = $this->refuseSelfOrOwnerChange($request, $user))`
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{userId}/reactivate`

- **Route Name**: `settings.users.reactivate`
- **Action**: `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@reactivate`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: $this->memberships->member($tenant, $userId), message: 'Member reactivated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->limits->assertRoomForUsers()`, `$this->memberships->reactivate()`, `$this->audit->record()`, `$this->memberships->member()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($refusal = $this->refuseSelfOrOwnerChange($request, $user))`
  - Branch: `if ($user->pivot->suspended_at !== null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{userId}/suspend`

- **Route Name**: `settings.users.suspend`
- **Action**: `App\Http\Controllers\Api\V1\Settings\MemberLifecycleController@suspend`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(data: $this->memberships->member($tenant, $userId), message: 'Member suspended')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->memberships->suspend()`, `$this->audit->record()`, `$this->memberships->member()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($refusal = $this->refuseSelfOrOwnerChange($request, $user))`
  - Branch: `catch (DomainException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/settings/users/{userId}/unlock`

- **Route Name**: `settings.users.unlock`
- **Action**: `App\Http\Controllers\Api\V1\Settings\MemberUnlockController@unlock`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:sensitive-system`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `userId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Settings\UnlockMemberRequest`
  - `authorize()`: `return $this->user() instanceof User;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(data: $this->memberships->member($tenant, $userId), message: __('advanced_auth.messages.member_unlocked'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->lockout->unlock()`, `$this->memberships->member()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

