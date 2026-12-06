# Modulo: PLUGIN MARKETPLACE

Totale endpoint: **11**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/plugins/catalog` | `plugins.catalog.index` | `Modules\PluginMarketplace\Http\Controllers\CatalogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `GET|HEAD` | `/api/v1/plugins/catalog/{pluginId}` | `plugins.catalog.show` | `Modules\PluginMarketplace\Http\Controllers\CatalogController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `GET|HEAD` | `/api/v1/plugins/executions` | `plugins.executions.index` | `Modules\PluginMarketplace\Http\Controllers\ExecutionLogController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `GET|HEAD` | `/api/v1/plugins/installed` | `plugins.installed.index` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `POST` | `/api/v1/plugins/installed` | `plugins.installed.store` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `GET|HEAD` | `/api/v1/plugins/installed/{id}` | `plugins.installed.show` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `POST` | `/api/v1/plugins/installed/{id}/circuit-breaker/reset` | `plugins.installed.circuit-reset` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@resetCircuitBreaker` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `PUT` | `/api/v1/plugins/installed/{id}/settings` | `plugins.installed.settings` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@configure` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `PATCH` | `/api/v1/plugins/installed/{id}/status` | `plugins.installed.status` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `POST` | `/api/v1/plugins/installed/{id}/upgrade` | `plugins.installed.upgrade` | `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@upgrade` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins` |
| `GET|HEAD` | `/api/v1/plugins/slots/{slot}` | `plugins.slots.show` | `Modules\PluginMarketplace\Http\Controllers\SlotController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugin_slots` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/plugins/catalog`

- **Route Name**: `plugins.catalog.index`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\CatalogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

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

### `GET|HEAD /api/v1/plugins/catalog/{pluginId}`

- **Route Name**: `plugins.catalog.show`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\CatalogController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `pluginId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PluginMarketplace\Http\Resources\CatalogPluginResource`
  - `plugin_id`: `$manifest->plugin_id`
  - `name`: `$manifest->name`
  - `description`: `$manifest->description`
  - `version`: `$manifest->version`
  - `author`: `$manifest->author`
  - `license`: `$manifest->license`
  - `category`: `$manifest->category`
  - `min_core_version`: `$manifest->min_core_version`
  - `max_core_version`: `$manifest->max_core_version`
  - `is_verified`: `$manifest->is_verified`
  - `package_sha256`: `$manifest->package_sha256`
  - `signing_key_fingerprint`: `substr(hash('sha256', $manifest->signature_public_key), 0, 16)`
  - `i18n_prefix`: `PluginIdentity::translationPrefix($manifest->plugin_id)`
  - `required_permissions`: `array_map(static fn(string $scope): array => ['scope' => $scope, 'risk' => PluginPermission::tryFrom($scope)?->risk()->value ?? 'high'], $manifest->required_permissions)`
  - `allowed_outbound_domains`: `$manifest->allowed_outbound_domains`
  - `extension_points`: `$this->declared($entryPoints, 'extension_points', 'point')`
  - `hooks`: `$this->declared($entryPoints, 'hooks', 'event')`
  - `ui_slots`: `$this->declared($entryPoints, 'ui_slots', 'slot')`
  - `has_migrations`: `!empty($entryPoints['migrations'])`
  - `locales`: `array_keys((array) ($entryPoints['localization'] ?? []))`
  - `config_schema`: `$manifest->config_schema_json`
  - `readme`: `$this->when($request->route('pluginId') !== null, $manifest->readme)`
  - `installed`: `$installed === null ? null : ['id' => (string) $installed->id, 'installed_version' => $installed->installed_version, 'is_enabled' => $installed->is_enabled, 'circuit_breaker_state' => $installed->circuit_breaker_state->value]`
  - `update_available`: `$this->updateAvailable`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plugins/executions`

- **Route Name**: `plugins.executions.index`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\ExecutionLogController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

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

### `GET|HEAD /api/v1/plugins/installed`

- **Route Name**: `plugins.installed.index`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\PluginMarketplace\Http\Resources\InstalledPluginResource`
  - `id`: `(string) $installed->id`
  - `plugin_id`: `$installed->plugin_id`
  - `name`: `$manifest?->name`
  - `category`: `$manifest?->category`
  - `is_verified`: `$manifest !== null && $manifest->is_verified`
  - `i18n_prefix`: `PluginIdentity::translationPrefix($installed->plugin_id)`
  - `installed_version`: `$installed->installed_version`
  - `catalog_version`: `$manifest?->version`
  - `update_available`: `$this->updateAvailable`
  - `is_enabled`: `$installed->is_enabled`
  - `circuit_breaker_state`: `$installed->circuit_breaker_state->value`
  - `health`: `match ($installed->circuit_breaker_state) {
    CircuitState::Closed => 'healthy',
    CircuitState::HalfOpen => 'recovering',
    CircuitState::Open => 'tripped',
}`
  - `consecutive_failures`: `$installed->consecutive_failures`
  - `circuit_opened_at`: `$installed->circuit_opened_at?->toIso8601String()`
  - `installed_at`: `$installed->installed_at?->toIso8601String()`
  - `granted_permissions`: `$installed->granted_permissions ?? []`
  - `allowed_outbound_domains`: `$manifest === null ? [] : $manifest->allowed_outbound_domains`
  - `config_schema`: `$manifest?->config_schema_json`
  - `settings`: `$this->maskedSettings`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plugins/installed`

- **Route Name**: `plugins.installed.store`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `plugin_id`
  - `accepted_permissions` (default: `[]`)
  - `accepted_domains` (default: `[]`)
  - `settings` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PluginMarketplace\Http\Requests\InstallPluginRequest`
  - **Regole**:
    - `plugin_id`: `['required', 'string', 'max:120']`
    - `accepted_permissions`: `['present', 'array']`
    - `accepted_permissions.*`: `['string', 'max:60']`
    - `accepted_domains`: `['present', 'array']`
    - `accepted_domains.*`: `['string', 'max:253']`
    - `settings`: `['nullable', 'array']`

#### Response Schema (Status: 201, 401, 403, 422)
- **Inline Response**: `createdResponse($this->resource($query, (string) $installed->id), $this->message('installed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plugins/installed/{id}`

- **Route Name**: `plugins.installed.show`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\PluginMarketplace\Http\Resources\InstalledPluginResource`
  - `id`: `(string) $installed->id`
  - `plugin_id`: `$installed->plugin_id`
  - `name`: `$manifest?->name`
  - `category`: `$manifest?->category`
  - `is_verified`: `$manifest !== null && $manifest->is_verified`
  - `i18n_prefix`: `PluginIdentity::translationPrefix($installed->plugin_id)`
  - `installed_version`: `$installed->installed_version`
  - `catalog_version`: `$manifest?->version`
  - `update_available`: `$this->updateAvailable`
  - `is_enabled`: `$installed->is_enabled`
  - `circuit_breaker_state`: `$installed->circuit_breaker_state->value`
  - `health`: `match ($installed->circuit_breaker_state) {
    CircuitState::Closed => 'healthy',
    CircuitState::HalfOpen => 'recovering',
    CircuitState::Open => 'tripped',
}`
  - `consecutive_failures`: `$installed->consecutive_failures`
  - `circuit_opened_at`: `$installed->circuit_opened_at?->toIso8601String()`
  - `installed_at`: `$installed->installed_at?->toIso8601String()`
  - `granted_permissions`: `$installed->granted_permissions ?? []`
  - `allowed_outbound_domains`: `$manifest === null ? [] : $manifest->allowed_outbound_domains`
  - `config_schema`: `$manifest?->config_schema_json`
  - `settings`: `$this->maskedSettings`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plugins/installed/{id}/circuit-breaker/reset`

- **Route Name**: `plugins.installed.circuit-reset`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@resetCircuitBreaker`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->resource($query, $id), $this->message('circuit_reset'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/plugins/installed/{id}/settings`

- **Route Name**: `plugins.installed.settings`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@configure`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `settings` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PluginMarketplace\Http\Requests\ConfigurePluginSettingsRequest`
  - **Regole**:
    - `settings`: `['required', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->resource($query, $id), $this->message('configured'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/plugins/installed/{id}/status`

- **Route Name**: `plugins.installed.status`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `enabled`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PluginMarketplace\Http\Requests\SetPluginStatusRequest`
  - **Regole**:
    - `enabled`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->resource($query, $id), $this->message($enabled ? 'enabled' : 'disabled'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/plugins/installed/{id}/upgrade`

- **Route Name**: `plugins.installed.upgrade`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\InstalledPluginController@upgrade`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugins`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `accepted_permissions` (default: `[]`)
  - `accepted_domains` (default: `[]`)
  - `accept_breaking`
  - `settings` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\PluginMarketplace\Http\Requests\UpgradePluginRequest`
  - **Regole**:
    - `accepted_permissions`: `['present', 'array']`
    - `accepted_permissions.*`: `['string', 'max:60']`
    - `accepted_domains`: `['present', 'array']`
    - `accepted_domains.*`: `['string', 'max:253']`
    - `accept_breaking`: `['sometimes', 'boolean']`
    - `settings`: `['nullable', 'array']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->resource($query, $id), $this->message('upgraded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/plugins/slots/{slot}`

- **Route Name**: `plugins.slots.show`
- **Action**: `Modules\PluginMarketplace\Http\Controllers\SlotController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:plugin_slots`

#### Parametri di Route e Query String
- **Route Params**: `slot`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['slot' => $uiSlot->value, 'plugins' => $slots->collect($uiSlot)], $this->message('loaded'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

