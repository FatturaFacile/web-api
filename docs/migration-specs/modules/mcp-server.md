# Modulo: MCP SERVER

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/mcp` | `mcp.endpoint` | `Modules\McpServer\Http\Controllers\McpEndpointController@handle` | `api, Modules\McpServer\Http\Middleware\AuthenticateMcpConnection` |
| `GET|DELETE|HEAD` | `/api/mcp` | `mcp.endpoint.unsupported` | `Modules\McpServer\Http\Controllers\McpEndpointController@unsupported` | `api, Modules\McpServer\Http\Middleware\AuthenticateMcpConnection` |
| `GET|HEAD` | `/api/v1/mcp/catalog` | `mcp.catalog` | `Modules\McpServer\Http\Controllers\McpConnectionController@catalog` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `GET|HEAD` | `/api/v1/mcp/connections` | `mcp.connections.index` | `Modules\McpServer\Http\Controllers\McpConnectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `POST` | `/api/v1/mcp/connections` | `mcp.connections.store` | `Modules\McpServer\Http\Controllers\McpConnectionController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `PUT` | `/api/v1/mcp/connections/{id}` | `mcp.connections.update` | `Modules\McpServer\Http\Controllers\McpConnectionController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `DELETE` | `/api/v1/mcp/connections/{id}` | `mcp.connections.revoke` | `Modules\McpServer\Http\Controllers\McpConnectionController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `POST` | `/api/v1/mcp/connections/{id}/rotate` | `mcp.connections.rotate` | `Modules\McpServer\Http\Controllers\McpConnectionController@rotate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |
| `GET|HEAD` | `/api/v1/mcp/tool-calls` | `mcp.tool-calls.index` | `Modules\McpServer\Http\Controllers\McpConnectionController@toolCalls` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/mcp`

- **Route Name**: `mcp.endpoint`
- **Action**: `Modules\McpServer\Http\Controllers\McpEndpointController@handle`
- **Middleware**: `api`, `Modules\McpServer\Http\Middleware\AuthenticateMcpConnection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 400)
- **Inline Response**: `response()->json(['jsonrpc' => '2.0', 'id' => null, 'error' => ['code' => JsonRpcException::ParseError, 'message' => 'Parse error']], 400)`
- **Inline Response**: `response()->json($responses)`
- **Inline Response**: `response()->json($response)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!is_array($payload) || $payload === [])`
  - Branch: `if (array_is_list($payload))`
  - Branch: `if ($response !== null)`
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|DELETE|HEAD /api/mcp`

- **Route Name**: `mcp.endpoint.unsupported`
- **Action**: `Modules\McpServer\Http\Controllers\McpEndpointController@unsupported`
- **Middleware**: `api`, `Modules\McpServer\Http\Middleware\AuthenticateMcpConnection`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mcp/catalog`

- **Route Name**: `mcp.catalog`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@catalog`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['endpoint' => url('api/mcp'), 'protocol_version' => config('mcp_server.protocol_version'), 'client_types' => config('mcp_server.client_types'), 'tools' => array_values(array_map(fn(McpTool $tool): array => ['name' => $tool->name(), 'title' => $tool->title(), 'description' => $tool->description(), 'is_write' => $tool->isWrite(), 'input_schema' => $tool->inputSchema()], $this->registry->tools())), 'resources' => array_values(array_map(fn(McpResource $resource): array => ['uri' => $resource->uri(), 'name' => $resource->name(), 'description' => $resource->description()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->tools()`, `$this->registry->resources()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mcp/connections`

- **Route Name**: `mcp.connections.index`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\McpServer\Http\Resources\McpConnectionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `client_type`: `$this->client_type`
  - `token_prefix`: `$this->token_prefix`
  - `scopes`: `$this->scopes`
  - `allowed_tools`: `$this->allowed_tools`
  - `client_info`: `$this->client_info`
  - `protocol_version`: `$this->protocol_version`
  - `status`: `$this->revoked_at !== null ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active')`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `last_connected_at`: `$this->last_connected_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mcp/connections`

- **Route Name**: `mcp.connections.store`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\McpServer\Http\Requests\StoreMcpConnectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:100']`
    - `client_type`: `['required', 'string', Rule::in((array) config('mcp_server.client_types'))]`
    - `scopes`: `['nullable', 'array']`
    - `scopes.*`: `['string', 'in:read,write']`
    - `allowed_tools`: `['nullable', 'array']`
    - `allowed_tools.*`: `['string', Rule::in(array_keys(app(McpRegistry::class)->tools()))]`
    - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->withToken($created), __('mcp_server.connection_created'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->connections->create()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/mcp/connections/{id}`

- **Route Name**: `mcp.connections.update`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\McpServer\Http\Requests\UpdateMcpConnectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['sometimes', 'string', 'max:100']`
    - `scopes`: `['sometimes', 'array']`
    - `scopes.*`: `['string', 'in:read,write']`
    - `allowed_tools`: `['sometimes', 'array']`
    - `allowed_tools.*`: `['string', Rule::in(array_keys(app(McpRegistry::class)->tools()))]`
    - `expires_at`: `['sometimes', 'nullable', 'date']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\McpServer\Http\Resources\McpConnectionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `client_type`: `$this->client_type`
  - `token_prefix`: `$this->token_prefix`
  - `scopes`: `$this->scopes`
  - `allowed_tools`: `$this->allowed_tools`
  - `client_info`: `$this->client_info`
  - `protocol_version`: `$this->protocol_version`
  - `status`: `$this->revoked_at !== null ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active')`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `last_connected_at`: `$this->last_connected_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->connections->normaliseScopes()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($validated['scopes']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/mcp/connections/{id}`

- **Route Name**: `mcp.connections.revoke`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\McpServer\Http\Resources\McpConnectionResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `client_type`: `$this->client_type`
  - `token_prefix`: `$this->token_prefix`
  - `scopes`: `$this->scopes`
  - `allowed_tools`: `$this->allowed_tools`
  - `client_info`: `$this->client_info`
  - `protocol_version`: `$this->protocol_version`
  - `status`: `$this->revoked_at !== null ? 'revoked' : ($this->expires_at !== null && $this->expires_at->isPast() ? 'expired' : 'active')`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `last_connected_at`: `$this->last_connected_at?->toIso8601String()`
  - `revoked_at`: `$this->revoked_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->connections->revoke()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/mcp/connections/{id}/rotate`

- **Route Name**: `mcp.connections.rotate`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@rotate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->withToken($this->connections->rotate($connection, $request->user()?->id)), __('mcp_server.connection_rotated'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->connections->rotate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/mcp/tool-calls`

- **Route Name**: `mcp.tool-calls.index`
- **Action**: `Modules\McpServer\Http\Controllers\McpConnectionController@toolCalls`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:mcp_server`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `connection_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', 'in:ok,error,denied']`
  - `tool_name`: `['nullable', 'string', 'max:80']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\McpServer\Http\Resources\McpToolCallResource`
  - `id`: `$this->id`
  - `connection_id`: `$this->mcp_connection_id`
  - `connection_name`: `$this->relationLoaded('connection') ? $this->connection?->name : null`
  - `rpc_method`: `$this->rpc_method`
  - `tool_name`: `$this->tool_name`
  - `arguments`: `$this->arguments`
  - `status`: `$this->status`
  - `error_code`: `$this->error_code`
  - `error_message`: `$this->error_message`
  - `duration_ms`: `$this->duration_ms`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'connection:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

