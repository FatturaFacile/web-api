# Modulo: WORKSPACE SYNC

Totale endpoint: **6**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/workspace/connections` | `workspace.connections.index` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |
| `DELETE` | `/api/v1/workspace/connections/{id}` | `workspace.connections.revoke` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |
| `POST` | `/api/v1/workspace/connections/{id}/sync` | `workspace.connections.sync` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |
| `POST` | `/api/v1/workspace/connections/{provider}/authorize` | `workspace.connections.authorize` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@authorizeConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |
| `POST` | `/api/v1/workspace/connections/{provider}/callback` | `workspace.connections.callback` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@callback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |
| `GET|HEAD` | `/api/v1/workspace/items` | `workspace.items` | `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@items` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/workspace/connections`

- **Route Name**: `workspace.connections.index`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\WorkspaceSync\Http\Resources\WorkspaceConnectionResource`
  - `id`: `(string) $this->id`
  - `provider`: `$this->provider`
  - `scopes`: `$this->scopes ?? []`
  - `consent_given_at`: `$this->consent_given_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/workspace/connections/{id}`

- **Route Name**: `workspace.connections.revoke`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Connection revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workspace/connections/{id}/sync`

- **Route Name**: `workspace.connections.sync`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['items' => $this->viaProvider(fn(): int => $this->sync->sync($connection))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->sync()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workspace/connections/{provider}/authorize`

- **Route Name**: `workspace.connections.authorize`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@authorizeConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WorkspaceSync\Http\Requests\AuthorizeWorkspaceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `consent`: `['required', 'accepted']`
    - `scopes`: `['required', 'array', 'min:1']`
    - `scopes.*`: `['string', 'distinct', 'in:calendar,mail']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse(['authorization_url' => $this->sync->authorizationUrl($provider, $request->validated('scopes'), $request->user())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->authorizationUrl()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/workspace/connections/{provider}/callback`

- **Route Name**: `workspace.connections.callback`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@callback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\WorkspaceSync\Http\Requests\WorkspaceCallbackRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'max:4096']`
    - `state`: `['required', 'string', 'max:128']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\WorkspaceSync\Http\Resources\WorkspaceConnectionResource`
  - `id`: `(string) $this->id`
  - `provider`: `$this->provider`
  - `scopes`: `$this->scopes ?? []`
  - `consent_given_at`: `$this->consent_given_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->sync->connect()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/workspace/items`

- **Route Name**: `workspace.items`
- **Action**: `Modules\WorkspaceSync\Http\Controllers\WorkspaceConnectionController@items`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:workspace`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `kind`: `['nullable', 'in:calendar_event,email']`
  - `contact_id`: `['nullable', 'uuid']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\WorkspaceSync\Http\Resources\WorkspaceItemResource`
  - `id`: `(string) $this->id`
  - `kind`: `$this->kind`
  - `subject`: `$this->subject`
  - `counterpart`: `$this->counterpart`
  - `starts_at`: `$this->starts_at?->toIso8601String()`
  - `ends_at`: `$this->ends_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($filters['contact_id']))`
  - Branch: `if ($email === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

