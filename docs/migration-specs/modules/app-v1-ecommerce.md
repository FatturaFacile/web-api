# Modulo: APP V1 ECOMMERCE

Totale endpoint: **8**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/ecommerce/channels` | `ecommerce.channels.index` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/ecommerce/channels` | `ecommerce.channels.store` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/ecommerce/channels/{id}` | `ecommerce.channels.show` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT|PATCH` | `/api/v1/ecommerce/channels/{id}` | `ecommerce.channels.update` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `DELETE` | `/api/v1/ecommerce/channels/{id}` | `ecommerce.channels.destroy` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/ecommerce/channels/{id}/sync` | `ecommerce.channels.sync` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@sync` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/ecommerce/channels/{id}/test-connection` | `ecommerce.channels.test-connection` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/webhooks/ecommerce/{channelUuid}` | `webhooks.ecommerce` | `App\Http\Controllers\Api\V1\Ecommerce\EcommerceWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:300,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/ecommerce/channels`

- **Route Name**: `ecommerce.channels.index`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\EcommerceChannelResource`
  - `__raw__`: `array_filter(['id' => $this->id, 'name' => $this->name, 'driver' => $this->driver, 'api_url' => $this->api_url, 'is_active' => $this->is_active, 'sync_stock_enabled' => $this->sync_stock_enabled, 'sync_orders_enabled' => $this->sync_orders_enabled, 'last_sync_at' => $this->last_sync_at?->toIso8601String(), 'settings' => $this->settings ?? [], 'credential_keys' => array_keys($this->credentials ?? []), 'webhook_url' => url("/api/v1/webhooks/ecommerce/{$this->id}"), 'webhook_secret' => $this->revealSecret ? $this->webhook_secret : null, 'created_at' => $this->created_at?->toIso8601String()], fn(mixed $value, string $key): bool => $key !== 'webhook_secret' || $value !== null, ARRAY_FILTER_USE_BOTH)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ecommerce/channels`

- **Route Name**: `ecommerce.channels.store`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Ecommerce\StoreEcommerceChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('ecommerce_channels', 'name')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))]`
    - `driver`: `[$presence, Rule::in(app(EcommerceManager::class)->drivers())]`
    - `api_url`: `['nullable', 'string', 'max:255', new PublicHttpUrl()]`
    - `credentials`: `[$presence, 'array']`
    - `credentials.*`: `['nullable', 'string', 'max:500']`
    - `credentials.shop_domain`: `['nullable', 'string', 'max:255', function (string $attribute, mixed $value, Closure $fail): void {
    $domain = strtolower((string) $value);
    if (!ShopifyDriver::isBareHost($domain) || !ShopifyDriver::isMyShopifyDomain($domain) && !app(OutboundUrlGuard::class)->isPublicHost($domain)) {
        $fail(__('ecommerce.errors.invalid_url'));
    }
}]`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:128']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sync_stock_enabled`: `['sometimes', 'boolean']`
    - `sync_orders_enabled`: `['sometimes', 'boolean']`
    - `settings`: `['nullable', 'array']`
    - `settings.order_status_map`: `['nullable', 'array']`
    - `settings.order_status_map.*`: `['string', Rule::in(SalesOrderStatus::manualValues())]`
    - `settings.location_id`: `['nullable', 'string', 'max:30']`
    - `settings.api_version`: `['nullable', 'string', 'regex:/^\d{4}-\d{2}$/']`
    - `settings.currency`: `['nullable', 'string', 'size:3']`
    - `settings.language_id`: `['nullable', 'integer', 'min:1']`
    - `settings.category_id`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\EcommerceChannelResource`
  - `__raw__`: `array_filter(['id' => $this->id, 'name' => $this->name, 'driver' => $this->driver, 'api_url' => $this->api_url, 'is_active' => $this->is_active, 'sync_stock_enabled' => $this->sync_stock_enabled, 'sync_orders_enabled' => $this->sync_orders_enabled, 'last_sync_at' => $this->last_sync_at?->toIso8601String(), 'settings' => $this->settings ?? [], 'credential_keys' => array_keys($this->credentials ?? []), 'webhook_url' => url("/api/v1/webhooks/ecommerce/{$this->id}"), 'webhook_secret' => $this->revealSecret ? $this->webhook_secret : null, 'created_at' => $this->created_at?->toIso8601String()], fn(mixed $value, string $key): bool => $key !== 'webhook_secret' || $value !== null, ARRAY_FILTER_USE_BOTH)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/ecommerce/channels/{id}`

- **Route Name**: `ecommerce.channels.show`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `App\Http\Resources\EcommerceChannelResource`
  - `__raw__`: `array_filter(['id' => $this->id, 'name' => $this->name, 'driver' => $this->driver, 'api_url' => $this->api_url, 'is_active' => $this->is_active, 'sync_stock_enabled' => $this->sync_stock_enabled, 'sync_orders_enabled' => $this->sync_orders_enabled, 'last_sync_at' => $this->last_sync_at?->toIso8601String(), 'settings' => $this->settings ?? [], 'credential_keys' => array_keys($this->credentials ?? []), 'webhook_url' => url("/api/v1/webhooks/ecommerce/{$this->id}"), 'webhook_secret' => $this->revealSecret ? $this->webhook_secret : null, 'created_at' => $this->created_at?->toIso8601String()], fn(mixed $value, string $key): bool => $key !== 'webhook_secret' || $value !== null, ARRAY_FILTER_USE_BOTH)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT|PATCH /api/v1/ecommerce/channels/{id}`

- **Route Name**: `ecommerce.channels.update`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Ecommerce\StoreEcommerceChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `[$presence, 'string', 'max:100', Rule::unique('ecommerce_channels', 'name')->where('tenant_id', app(TenantContext::class)->getTenantId())->ignore($this->route('id'))]`
    - `driver`: `[$presence, Rule::in(app(EcommerceManager::class)->drivers())]`
    - `api_url`: `['nullable', 'string', 'max:255', new PublicHttpUrl()]`
    - `credentials`: `[$presence, 'array']`
    - `credentials.*`: `['nullable', 'string', 'max:500']`
    - `credentials.shop_domain`: `['nullable', 'string', 'max:255', function (string $attribute, mixed $value, Closure $fail): void {
    $domain = strtolower((string) $value);
    if (!ShopifyDriver::isBareHost($domain) || !ShopifyDriver::isMyShopifyDomain($domain) && !app(OutboundUrlGuard::class)->isPublicHost($domain)) {
        $fail(__('ecommerce.errors.invalid_url'));
    }
}]`
    - `webhook_secret`: `['nullable', 'string', 'min:16', 'max:128']`
    - `is_active`: `['sometimes', 'boolean']`
    - `sync_stock_enabled`: `['sometimes', 'boolean']`
    - `sync_orders_enabled`: `['sometimes', 'boolean']`
    - `settings`: `['nullable', 'array']`
    - `settings.order_status_map`: `['nullable', 'array']`
    - `settings.order_status_map.*`: `['string', Rule::in(SalesOrderStatus::manualValues())]`
    - `settings.location_id`: `['nullable', 'string', 'max:30']`
    - `settings.api_version`: `['nullable', 'string', 'regex:/^\d{4}-\d{2}$/']`
    - `settings.currency`: `['nullable', 'string', 'size:3']`
    - `settings.language_id`: `['nullable', 'integer', 'min:1']`
    - `settings.category_id`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `App\Http\Resources\EcommerceChannelResource`
  - `__raw__`: `array_filter(['id' => $this->id, 'name' => $this->name, 'driver' => $this->driver, 'api_url' => $this->api_url, 'is_active' => $this->is_active, 'sync_stock_enabled' => $this->sync_stock_enabled, 'sync_orders_enabled' => $this->sync_orders_enabled, 'last_sync_at' => $this->last_sync_at?->toIso8601String(), 'settings' => $this->settings ?? [], 'credential_keys' => array_keys($this->credentials ?? []), 'webhook_url' => url("/api/v1/webhooks/ecommerce/{$this->id}"), 'webhook_secret' => $this->revealSecret ? $this->webhook_secret : null, 'created_at' => $this->created_at?->toIso8601String()], fn(mixed $value, string $key): bool => $key !== 'webhook_secret' || $value !== null, ARRAY_FILTER_USE_BOTH)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (isset($data['credentials']))`
  - Branch: `if (isset($data['settings']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/ecommerce/channels/{id}`

- **Route Name**: `ecommerce.channels.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('ecommerce.messages.channel_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ecommerce/channels/{id}/sync`

- **Route Name**: `ecommerce.channels.sync`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@sync`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Ecommerce\SyncEcommerceChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `filters`: `['nullable', 'array', 'min:1']`
    - `filters.*`: `['string', Rule::in(['orders', 'stock', 'products'])]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, __('ecommerce.messages.sync_done'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eventi / Job**: `PushStockToEcommerceJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$channel->is_active)`
  - Branch: `if (in_array('products', $filters, true))`
  - Branch: `if (in_array('orders', $filters, true))`
  - Branch: `if (in_array('stock', $filters, true))`
  - Branch: `if ($channel->sync_stock_enabled)`
  - Branch: `catch (EcommerceException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/ecommerce/channels/{id}/test-connection`

- **Route Name**: `ecommerce.channels.test-connection`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceChannelController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(['connected' => $connected, 'driver' => $channel->driver], __($connected ? 'ecommerce.messages.connection_ok' : 'ecommerce.messages.connection_failed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (EcommerceException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/ecommerce/{channelUuid}`

- **Route Name**: `webhooks.ecommerce`
- **Action**: `App\Http\Controllers\Api\V1\Ecommerce\EcommerceWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:300,1`

#### Parametri di Route e Query String
- **Route Params**: `channelUuid`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse(['replayed' => true], __('ecommerce.messages.webhook_replayed'))`
- **Inline Response**: `successResponse($process->execute($channel, $request), __('ecommerce.messages.webhook_processed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($channel === null)`
  - Branch: `if (!$driver->verifyWebhookSignature($request))`
  - Branch: `if ($claim['status'] === WebhookReplayGuard::EXPIRED)`
  - Branch: `if ($claim['status'] === WebhookReplayGuard::REPLAYED)`
  - Branch: `catch (EcommerceException)`
  - Branch: `catch (Throwable)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

