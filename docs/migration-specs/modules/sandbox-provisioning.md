# Modulo: SANDBOX PROVISIONING

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/demo/catalog` | `sandbox.demo.catalog` | `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@catalog` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public` |
| `POST` | `/api/v1/demo/environments` | `sandbox.demo.launch` | `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@create` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-launch` |
| `GET|HEAD` | `/api/v1/demo/environments/{id}` | `sandbox.demo.status` | `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public` |
| `POST` | `/api/v1/demo/environments/{id}/session` | `sandbox.demo.session` | `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@session` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public` |
| `GET|HEAD` | `/api/v1/sandbox/current` | `sandbox.current` | `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@current` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo` |
| `POST` | `/api/v1/sandbox/current/persona` | `sandbox.current.persona` | `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@persona` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo` |
| `POST` | `/api/v1/sandbox/current/reset` | `sandbox.current.reset` | `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@resetCurrent` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo` |
| `GET|HEAD` | `/api/v1/sandbox/current/sinkhole-logs` | `sandbox.current.sinkhole` | `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@sinkholeLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo` |
| `GET|HEAD` | `/api/v1/sandbox/environments` | `sandbox.environments.index` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |
| `POST` | `/api/v1/sandbox/environments/clone` | `sandbox.environments.clone` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@clone` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |
| `GET|HEAD` | `/api/v1/sandbox/environments/{id}` | `sandbox.environments.show` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |
| `DELETE` | `/api/v1/sandbox/environments/{id}` | `sandbox.environments.destroy` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |
| `POST` | `/api/v1/sandbox/environments/{id}/reset` | `sandbox.environments.reset` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@reset` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |
| `GET|HEAD` | `/api/v1/sandbox/environments/{id}/sinkhole-logs` | `sandbox.environments.sinkhole` | `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@sinkholeLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/demo/catalog`

- **Route Name**: `sandbox.demo.catalog`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@catalog`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `successResponse($query->handle($this->localeOf($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/demo/environments`

- **Route Name**: `sandbox.demo.launch`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@create`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-launch`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SandboxProvisioning\Http\Requests\LaunchDemoRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `blueprint_code`: `['required', 'string', 'max:60', Rule::exists('demo_seed_blueprints', 'code')->where('is_active', true)]`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse([...(array) $payload, 'access_token' => $token], __('sandbox_provisioning.messages.launched'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->environments->openDemo()`, `$this->status->handle()`
- **Eventi / Job**: `ProvisionDemoEnvironmentJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/demo/environments/{id}`

- **Route Name**: `sandbox.demo.status`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/demo/environments/{id}/session`

- **Route Name**: `sandbox.demo.session`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\DemoLaunchController@session`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:sandbox-demo-public`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `token_mode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SandboxProvisioning\Http\Requests\StartDemoSessionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `persona`: `['nullable', 'string', Rule::in(DemoPersona::codes())]`
    - `token_mode`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->personas->handle()`, `$this->status->handle()`, `$this->login->respond()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($environment->status !== EnvironmentStatus::Ready)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sandbox/current`

- **Route Name**: `sandbox.current`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@current`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($payload ?? ['is_sandbox' => false])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sandbox/current/persona`

- **Route Name**: `sandbox.current.persona`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@persona`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `token_mode`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SandboxProvisioning\Http\Requests\SwitchPersonaRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `persona`: `['required', 'string', Rule::in(DemoPersona::codes())]`
    - `token_mode`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->personas->handle()`, `$this->status->handle()`, `$this->login->respond()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sandbox/current/reset`

- **Route Name**: `sandbox.current.reset`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@resetCurrent`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request), activePersona: $this->activePersona((string) $request->user()?->getAuthIdentifier(), $tenantId))), __('sandbox_provisioning.messages.reset'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->reset->handle()`, `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sandbox/current/sinkhole-logs`

- **Route Name**: `sandbox.current.sinkhole`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxSessionController@sinkholeLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_demo`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `channel`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\SandboxProvisioning\Http\Resources\SinkholeLogResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel->value`
  - `destination`: `$this->destination`
  - `subject`: `$this->subject`
  - `payload`: `$this->payload`
  - `status`: `$this->status`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sandbox/environments`

- **Route Name**: `sandbox.environments.index`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($items, meta: ['locale' => $locale, 'texts' => $this->texts->texts($locale)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->presenter->present()`, `$this->texts->texts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sandbox/environments/clone`

- **Route Name**: `sandbox.environments.clone`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@clone`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `mask_pii_on_clone`
  - `ttl_hours`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\SandboxProvisioning\Http\Requests\CloneSandboxRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `mask_pii_on_clone`: `['sometimes', 'boolean']`
    - `ttl_hours`: `['nullable', 'integer', 'min:1', 'max:' . (int) config('sandbox_demo.max_ttl_hours', 336)]`
    - `locale`: `['nullable', 'string', Rule::in(['it', 'en', 'de', 'fr'])]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $locale)), __('sandbox_provisioning.messages.clone_opened'), Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->status->handle()`
- **Eventi / Job**: `ProvisionDemoEnvironmentJob`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sandbox/environments/{id}`

- **Route Name**: `sandbox.environments.show`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $this->owned($id)->id, locale: $this->localeOf($request)))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/sandbox/environments/{id}`

- **Route Name**: `sandbox.environments.destroy`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))), __('sandbox_provisioning.messages.purged'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/sandbox/environments/{id}/reset`

- **Route Name**: `sandbox.environments.reset`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@reset`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->status->handle(new GetSandboxProvisioningStatusQuery(environmentId: $environment->id, locale: $this->localeOf($request))), __('sandbox_provisioning.messages.reset'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->status->handle()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/sandbox/environments/{id}/sinkhole-logs`

- **Route Name**: `sandbox.environments.sinkhole`
- **Action**: `Modules\SandboxProvisioning\Http\Controllers\SandboxAdminController@sinkholeLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:sandbox_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `channel`
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\SandboxProvisioning\Http\Resources\SinkholeLogResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel->value`
  - `destination`: `$this->destination`
  - `subject`: `$this->subject`
  - `payload`: `$this->payload`
  - `status`: `$this->status`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

