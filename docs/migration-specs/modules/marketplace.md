# Modulo: MARKETPLACE

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/marketplace/connectors` | `api.v1.marketplace.connectors.index` | `Modules\Marketplace\Http\Controllers\CatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/connectors/{key}` | `api.v1.marketplace.connectors.show` | `Modules\Marketplace\Http\Controllers\CatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/installations` | `api.v1.marketplace.installations.index` | `Modules\Marketplace\Http\Controllers\InstallationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations` | `api.v1.marketplace.installations.store` | `Modules\Marketplace\Http\Controllers\InstallationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/installations/{id}` | `api.v1.marketplace.installations.show` | `Modules\Marketplace\Http\Controllers\InstallationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `DELETE` | `/api/v1/marketplace/installations/{id}` | `api.v1.marketplace.installations.destroy` | `Modules\Marketplace\Http\Controllers\InstallationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `PUT` | `/api/v1/marketplace/installations/{id}/configuration` | `api.v1.marketplace.installations.configure` | `Modules\Marketplace\Http\Controllers\InstallationController@configure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations/{id}/disable` | `api.v1.marketplace.installations.disable` | `Modules\Marketplace\Http\Controllers\InstallationController@disable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations/{id}/enable` | `api.v1.marketplace.installations.enable` | `Modules\Marketplace\Http\Controllers\InstallationController@enable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/installations/{id}/health-checks` | `api.v1.marketplace.health-checks.index` | `Modules\Marketplace\Http\Controllers\ActivityController@healthChecks` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations/{id}/health-checks` | `api.v1.marketplace.health-checks.store` | `Modules\Marketplace\Http\Controllers\ActivityController@runHealthCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/installations/{id}/sync-runs` | `api.v1.marketplace.installations.sync-runs.index` | `Modules\Marketplace\Http\Controllers\ActivityController@installationRuns` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations/{id}/sync-runs` | `api.v1.marketplace.installations.sync-runs.store` | `Modules\Marketplace\Http\Controllers\ActivityController@runSync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `POST` | `/api/v1/marketplace/installations/{id}/upgrade` | `api.v1.marketplace.installations.upgrade` | `Modules\Marketplace\Http\Controllers\InstallationController@upgrade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/overview` | `api.v1.marketplace.overview` | `Modules\Marketplace\Http\Controllers\ActivityController@overview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |
| `GET|HEAD` | `/api/v1/marketplace/sync-runs` | `api.v1.marketplace.sync-runs.index` | `Modules\Marketplace\Http\Controllers\ActivityController@runs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/marketplace/connectors`

- **Route Name**: `api.v1.marketplace.connectors.index`
- **Action**: `Modules\Marketplace\Http\Controllers\CatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `category`: `['nullable', Rule::in(ConnectorDefinition::Categories)]`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $entries])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarketplaceInstallation::class`
- **Service / Action Calls**: `$this->registry->definitions()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/connectors/{key}`

- **Route Name**: `api.v1.marketplace.connectors.show`
- **Action**: `Modules\Marketplace\Http\Controllers\CatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `key`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => [...$connector->definition()->toArray(), 'installations' => MarketplaceInstallation::query()->where('connector_key', $key)->count()]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarketplaceInstallation::class`
- **Service / Action Calls**: `$this->registry->find()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/installations`

- **Route Name**: `api.v1.marketplace.installations.index`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(MarketplaceInstallation::Statuses)]`
  - `connector_key`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarketplaceInstallation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations`

- **Route Name**: `api.v1.marketplace.installations.store`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Marketplace\Http\Requests\InstallRequest`
  - **Regole**:
    - `connector_key`: `['required', 'string', 'max:60']`
    - `name`: `['required', 'string', 'max:120']`
    - `granted_scopes`: `['required', 'array', 'min:1', 'max:30']`
    - `granted_scopes.*`: `['string', 'max:60', 'regex:/^[a-z][a-z0-9_]*\.(read|write)$/']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', MarketplaceInstallation::class`
- **Service / Action Calls**: `$this->installations->install()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/installations/{id}`

- **Route Name**: `api.v1.marketplace.installations.show`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $installation`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/marketplace/installations/{id}`

- **Route Name**: `api.v1.marketplace.installations.destroy`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $installation`
- **Service / Action Calls**: `$this->installations->uninstall()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `PUT /api/v1/marketplace/installations/{id}/configuration`

- **Route Name**: `api.v1.marketplace.installations.configure`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@configure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `rate_limit_per_minute`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Marketplace\Http\Requests\ConfigureRequest`
  - **Regole**:
    - `config`: `['present', 'array', 'max:30']`
    - `rate_limit_per_minute`: `['sometimes', 'nullable', 'integer', 'min:1', 'max:10000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->installations->configure()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations/{id}/disable`

- **Route Name**: `api.v1.marketplace.installations.disable`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@disable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->installations->disable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations/{id}/enable`

- **Route Name**: `api.v1.marketplace.installations.enable`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@enable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->installations->enable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/installations/{id}/health-checks`

- **Route Name**: `api.v1.marketplace.health-checks.index`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@healthChecks`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Marketplace\Http\Resources\HealthCheckResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `status`: `$this->status`
  - `latency_ms`: `$this->latency_ms`
  - `message`: `$this->message`
  - `checked_at`: `$this->checked_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $installation`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations/{id}/health-checks`

- **Route Name**: `api.v1.marketplace.health-checks.store`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@runHealthCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 201, 401, 403, 404)
- **JsonResource**: `Modules\Marketplace\Http\Resources\HealthCheckResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `status`: `$this->status`
  - `latency_ms`: `$this->latency_ms`
  - `message`: `$this->message`
  - `checked_at`: `$this->checked_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->health->check()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/installations/{id}/sync-runs`

- **Route Name**: `api.v1.marketplace.installations.sync-runs.index`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@installationRuns`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(MarketplaceSyncRun::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\SyncRunResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->whenLoaded('installation', fn(): ?string => $this->installation?->name)`
  - `resource`: `$this->resource`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `records_processed`: `$this->records_processed`
  - `records_failed`: `$this->records_failed`
  - `message`: `$this->message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $installation`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations/{id}/sync-runs`

- **Route Name**: `api.v1.marketplace.installations.sync-runs.store`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@runSync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Marketplace\Http\Requests\SyncRequest`
  - **Regole**:
    - `resource`: `['required', 'string', 'regex:/^[a-z][a-z0-9_]{0,59}$/']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\SyncRunResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->whenLoaded('installation', fn(): ?string => $this->installation?->name)`
  - `resource`: `$this->resource`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `records_processed`: `$this->records_processed`
  - `records_failed`: `$this->records_failed`
  - `message`: `$this->message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->sync->run()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (ConnectorRateLimitedException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/marketplace/installations/{id}/upgrade`

- **Route Name**: `api.v1.marketplace.installations.upgrade`
- **Action**: `Modules\Marketplace\Http\Controllers\InstallationController@upgrade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Marketplace\Http\Requests\UpgradeRequest`
  - **Regole**:
    - `granted_scopes`: `['nullable', 'array', 'max:30']`
    - `granted_scopes.*`: `['string', 'max:60', 'regex:/^[a-z][a-z0-9_]*\.(read|write)$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $installation`
- **Service / Action Calls**: `$this->installations->upgrade()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/overview`

- **Route Name**: `api.v1.marketplace.overview`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@overview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Marketplace\Http\Resources\InstallationResource`
  - `id`: `$this->id`
  - `connector_key`: `$this->connector_key`
  - `connector_name`: `$definition?->name`
  - `category`: `$definition?->category`
  - `connector_version`: `$this->connector_version`
  - `latest_version`: `$definition?->version`
  - `update_available`: `$definition !== null && version_compare($definition->version, $this->connector_version, '>')`
  - `name`: `$this->name`
  - `status`: `$this->status`
  - `settings`: `$this->settings ?? (object) []`
  - `credentials_set`: `$this->credentialKeysSet()`
  - `granted_scopes`: `$this->granted_scopes`
  - `rate_limit_per_minute`: `$this->rate_limit_per_minute`
  - `effective_rate_limit_per_minute`: `$definition === null ? null : app(InstallationService::class)->effectiveRateLimit($this->resource, $definition)`
  - `configured_at`: `$this->configured_at?->toIso8601String()`
  - `enabled_at`: `$this->enabled_at?->toIso8601String()`
  - `disabled_at`: `$this->disabled_at?->toIso8601String()`
  - `health`: `['status' => $this->last_health_status, 'checked_at' => $this->last_health_checked_at?->toIso8601String(), 'message' => $this->last_health_message]`
  - `last_sync_at`: `$this->last_sync_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
- **JsonResource**: `Modules\Marketplace\Http\Resources\SyncRunResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->whenLoaded('installation', fn(): ?string => $this->installation?->name)`
  - `resource`: `$this->resource`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `records_processed`: `$this->records_processed`
  - `records_failed`: `$this->records_failed`
  - `message`: `$this->message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarketplaceInstallation::class`
- **Eager Loading (`with`/`load`)**: `'installation:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/marketplace/sync-runs`

- **Route Name**: `api.v1.marketplace.sync-runs.index`
- **Action**: `Modules\Marketplace\Http\Controllers\ActivityController@runs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:marketplace`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(MarketplaceSyncRun::Statuses)]`
  - `installation_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Marketplace\Http\Resources\SyncRunResource`
  - `id`: `$this->id`
  - `installation_id`: `$this->installation_id`
  - `installation_name`: `$this->whenLoaded('installation', fn(): ?string => $this->installation?->name)`
  - `resource`: `$this->resource`
  - `trigger`: `$this->trigger`
  - `status`: `$this->status`
  - `started_at`: `$this->started_at->toIso8601String()`
  - `finished_at`: `$this->finished_at?->toIso8601String()`
  - `records_processed`: `$this->records_processed`
  - `records_failed`: `$this->records_failed`
  - `message`: `$this->message`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', MarketplaceSyncRun::class`
- **Eager Loading (`with`/`load`)**: `'installation:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

