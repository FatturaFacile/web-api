# Modulo: INTEGRATIONS

Totale endpoint: **33**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/integrations/api-key-scopes` | `integrations.api-keys.scopes` | `Modules\Integrations\Http\Controllers\ApiKeyController@scopes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/api-keys` | `integrations.api-keys.index` | `Modules\Integrations\Http\Controllers\ApiKeyController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/api-keys` | `integrations.api-keys.store` | `Modules\Integrations\Http\Controllers\ApiKeyController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `DELETE` | `/api/v1/integrations/api-keys/{id}` | `integrations.api-keys.revoke` | `Modules\Integrations\Http\Controllers\ApiKeyController@revoke` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/api-keys/{id}/rotate` | `integrations.api-keys.rotate` | `Modules\Integrations\Http\Controllers\ApiKeyController@rotate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/payment-gateway` | `integrations.payment-gateway.show` | `Modules\Integrations\Http\Controllers\PaymentLinkController@settings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT` | `/api/v1/integrations/payment-gateway` | `integrations.payment-gateway.update` | `Modules\Integrations\Http\Controllers\PaymentLinkController@updateSettings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/webhook-deliveries` | `integrations.webhooks.deliveries.index` | `Modules\Integrations\Http\Controllers\WebhookDeliveryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/webhook-deliveries/{id}` | `integrations.webhooks.deliveries.show` | `Modules\Integrations\Http\Controllers\WebhookDeliveryController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-deliveries/{id}/redeliver` | `integrations.webhooks.deliveries.redeliver` | `Modules\Integrations\Http\Controllers\WebhookDeliveryController@redeliver` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/webhook-endpoints` | `integrations.webhooks.endpoints.index` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-endpoints` | `integrations.webhooks.endpoints.store` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/webhook-endpoints/{id}` | `integrations.webhooks.endpoints.show` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT` | `/api/v1/integrations/webhook-endpoints/{id}` | `integrations.webhooks.endpoints.update` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `DELETE` | `/api/v1/integrations/webhook-endpoints/{id}` | `integrations.webhooks.endpoints.destroy` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-endpoints/{id}/disable` | `integrations.webhooks.endpoints.disable` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@disable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-endpoints/{id}/enable` | `integrations.webhooks.endpoints.enable` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@enable` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-endpoints/{id}/rotate-secret` | `integrations.webhooks.endpoints.rotate-secret` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@rotateSecret` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/integrations/webhook-endpoints/{id}/test` | `integrations.webhooks.endpoints.test` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@test` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/integrations/webhook-events` | `integrations.webhooks.events` | `Modules\Integrations\Http\Controllers\WebhookEndpointController@events` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/openapi.json` | `integrations.openapi.json` | `Modules\Integrations\Http\Controllers\OpenApiSpecController@json` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/openapi.yaml` | `integrations.openapi.yaml` | `Modules\Integrations\Http\Controllers\OpenApiSpecController@yaml` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/payment-links` | `payment-links.index` | `Modules\Integrations\Http\Controllers\PaymentLinkController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links` |
| `POST` | `/api/v1/payment-links` | `payment-links.store` | `Modules\Integrations\Http\Controllers\PaymentLinkController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links` |
| `GET|HEAD` | `/api/v1/payment-links/{id}` | `payment-links.show` | `Modules\Integrations\Http\Controllers\PaymentLinkController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links` |
| `POST` | `/api/v1/payment-links/{id}/cancel` | `payment-links.cancel` | `Modules\Integrations\Http\Controllers\PaymentLinkController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links` |
| `GET|HEAD` | `/api/v1/public/clients` | `public.clients.index` | `Modules\Integrations\Http\Controllers\PublicApi\PublicClientController@index` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:clients:read` |
| `GET|HEAD` | `/api/v1/public/f24/deadlines` | `public.f24.deadlines` | `Modules\Integrations\Http\Controllers\PublicApi\PublicF24Controller@deadlines` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:f24:read` |
| `GET|HEAD` | `/api/v1/public/invoices` | `public.invoices.index` | `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@index` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:read` |
| `POST` | `/api/v1/public/invoices` | `public.invoices.store` | `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@store` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:write` |
| `GET|HEAD` | `/api/v1/public/invoices/{id}` | `public.invoices.show` | `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@show` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:read` |
| `GET|HEAD` | `/api/v1/public/templates` | `public.templates.index` | `Modules\Integrations\Http\Controllers\PublicApi\PublicTemplateController@index` | `api, Modules\Integrations\Http\Middleware\AuthenticateApiKey, App\Http\Middleware\SetLocale, Modules\Integrations\Http\Middleware\RequireApiKeyScope:templates:read` |
| `POST` | `/api/v1/webhooks/payment-links/{tenant}` | `payment-links.webhook` | `Modules\Integrations\Http\Controllers\PaymentLinkWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/integrations/api-key-scopes`

- **Route Name**: `integrations.api-keys.scopes`
- **Action**: `Modules\Integrations\Http\Controllers\ApiKeyController@scopes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['scopes' => array_values((array) config('permissions.api_key_scopes', [])), 'rate_limit_per_minute' => (int) config('api_keys.rate_limit_per_minute'), 'tenant_rate_limit_per_minute' => (int) config('api_keys.tenant_rate_limit_per_minute')], 'API key scopes retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/api-keys`

- **Route Name**: `integrations.api-keys.index`
- **Action**: `Modules\Integrations\Http\Controllers\ApiKeyController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($keys->items(), 'API keys retrieved', meta: ['current_page' => $keys->currentPage(), 'last_page' => $keys->lastPage(), 'per_page' => $keys->perPage(), 'total' => $keys->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/api-keys`

- **Route Name**: `integrations.api-keys.store`
- **Action**: `Modules\Integrations\Http\Controllers\ApiKeyController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `name`: `['required', 'string', 'max:100']`
  - `scopes`: `['required', 'array', 'min:1']`
  - `scopes.*`: `[
    'string',
    Rule::in(config('permissions.api_key_scopes', [])),
    // A key can never do more than the person who creates it.
    function (string $attribute, mixed $scope, Closure $fail) use ($request, $moduleAccess, $tenantContext): void {
        $resolved = ApiKeyScope::resolve($scope);
        if ($resolved === null || !$moduleAccess->allows($request->user(), $tenantContext->getTenantId(), $resolved['module'], $resolved['access'])) {
            $fail(__('validation.in', ['attribute' => $attribute]));
        }
    },
]`
  - `expires_at`: `['nullable', 'date', 'after:now']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse([...$key->toArray(), 'token' => $secret], 'API key created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($resolved === null || !$moduleAccess->allows($request->user(), $tenantContext->getTenantId(), $resolved['module'], $resolved['access']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/integrations/api-keys/{id}`

- **Route Name**: `integrations.api-keys.revoke`
- **Action**: `Modules\Integrations\Http\Controllers\ApiKeyController@revoke`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($key, 'API key revoked')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/api-keys/{id}/rotate`

- **Route Name**: `integrations.api-keys.rotate`
- **Action**: `Modules\Integrations\Http\Controllers\ApiKeyController@rotate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403, 404)
- **Inline Response**: `successResponse([...$key->toArray(), 'token' => $secret, 'replaces' => $old->id], 'API key rotated', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$old->isUsable())`
  - Branch: `if ($resolved === null || !$moduleAccess->allows($request->user(), $tenantContext->getTenantId(), $resolved['module'], $resolved['access']))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/payment-gateway`

- **Route Name**: `integrations.payment-gateway.show`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@settings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['provider' => $settings->provider ?? 'local', 'has_credentials' => !empty($settings?->credentials), 'webhook_url' => route('payment-links.webhook', ['tenant' => $tenantContext->getTenantId()])], 'Payment gateway retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/integrations/payment-gateway`

- **Route Name**: `integrations.payment-gateway.update`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@updateSettings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `provider`: `['required', Rule::in(PaymentGatewayResolver::providers())]`
  - `credentials`: `['nullable', 'array']`
  - `credentials.secret_key`: `['nullable', 'string', 'max:255']`
  - `credentials.webhook_secret`: `['nullable', 'string', 'max:255']`
  - `allowed_payment_methods`: `['nullable', 'array']`
  - `allowed_payment_methods.*`: `['string', Rule::in(PaymentMethods::all())]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(['provider' => $settings->provider, 'has_credentials' => !empty($settings->credentials)], 'Payment gateway saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (array_key_exists('credentials', $data))`
  - Branch: `if (array_key_exists('allowed_payment_methods', $data))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/webhook-deliveries`

- **Route Name**: `integrations.webhooks.deliveries.index`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookDeliveryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `endpoint_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in([WebhookDelivery::StatusPending, WebhookDelivery::StatusRetrying, WebhookDelivery::StatusSucceeded, WebhookDelivery::StatusDead])]`
  - `event_name`: `['nullable', 'string', 'max:100']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookDeliveryResource`
  - `id`: `$this->id`
  - `webhook_endpoint_id`: `$this->webhook_endpoint_id`
  - `event_id`: `$this->event_id`
  - `event_name`: `$this->event_name`
  - `idempotency_key`: `$this->idempotency_key`
  - `status`: `$this->status`
  - `attempts`: `$this->attempts`
  - `next_attempt_at`: `$this->next_attempt_at`
  - `is_test`: `$this->is_test`
  - `last_response_code`: `$this->last_response_code`
  - `last_error`: `$this->last_error`
  - `last_duration_ms`: `$this->last_duration_ms`
  - `delivered_at`: `$this->delivered_at`
  - `created_at`: `$this->created_at`
  - `__spread_14__`: `$this->mergeWhen($this->detailed, fn(): array => ['payload' => $this->payload, 'attempt_log' => $this->attemptLog->map(fn($attempt): array => $attempt->only(['attempt_number', 'succeeded', 'response_code', 'duration_ms', 'error', 'response_excerpt', 'created_at']))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/webhook-deliveries/{id}`

- **Route Name**: `integrations.webhooks.deliveries.show`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookDeliveryController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookDeliveryResource`
  - `id`: `$this->id`
  - `webhook_endpoint_id`: `$this->webhook_endpoint_id`
  - `event_id`: `$this->event_id`
  - `event_name`: `$this->event_name`
  - `idempotency_key`: `$this->idempotency_key`
  - `status`: `$this->status`
  - `attempts`: `$this->attempts`
  - `next_attempt_at`: `$this->next_attempt_at`
  - `is_test`: `$this->is_test`
  - `last_response_code`: `$this->last_response_code`
  - `last_error`: `$this->last_error`
  - `last_duration_ms`: `$this->last_duration_ms`
  - `delivered_at`: `$this->delivered_at`
  - `created_at`: `$this->created_at`
  - `__spread_14__`: `$this->mergeWhen($this->detailed, fn(): array => ['payload' => $this->payload, 'attempt_log' => $this->attemptLog->map(fn($attempt): array => $attempt->only(['attempt_number', 'succeeded', 'response_code', 'duration_ms', 'error', 'response_excerpt', 'created_at']))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-deliveries/{id}/redeliver`

- **Route Name**: `integrations.webhooks.deliveries.redeliver`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookDeliveryController@redeliver`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookDeliveryResource`
  - `id`: `$this->id`
  - `webhook_endpoint_id`: `$this->webhook_endpoint_id`
  - `event_id`: `$this->event_id`
  - `event_name`: `$this->event_name`
  - `idempotency_key`: `$this->idempotency_key`
  - `status`: `$this->status`
  - `attempts`: `$this->attempts`
  - `next_attempt_at`: `$this->next_attempt_at`
  - `is_test`: `$this->is_test`
  - `last_response_code`: `$this->last_response_code`
  - `last_error`: `$this->last_error`
  - `last_duration_ms`: `$this->last_duration_ms`
  - `delivered_at`: `$this->delivered_at`
  - `created_at`: `$this->created_at`
  - `__spread_14__`: `$this->mergeWhen($this->detailed, fn(): array => ['payload' => $this->payload, 'attempt_log' => $this->attemptLog->map(fn($attempt): array => $attempt->only(['attempt_number', 'succeeded', 'response_code', 'duration_ms', 'error', 'response_excerpt', 'created_at']))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->redeliver()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/webhook-endpoints`

- **Route Name**: `integrations.webhooks.endpoints.index`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-endpoints`

- **Route Name**: `integrations.webhooks.endpoints.store`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 201, 401, 403)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/webhook-endpoints/{id}`

- **Route Name**: `integrations.webhooks.endpoints.show`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/integrations/webhook-endpoints/{id}`

- **Route Name**: `integrations.webhooks.endpoints.update`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/integrations/webhook-endpoints/{id}`

- **Route Name**: `integrations.webhooks.endpoints.destroy`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Webhook endpoint deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-endpoints/{id}/disable`

- **Route Name**: `integrations.webhooks.endpoints.disable`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@disable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->disable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-endpoints/{id}/enable`

- **Route Name**: `integrations.webhooks.endpoints.enable`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@enable`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->enable()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-endpoints/{id}/rotate-secret`

- **Route Name**: `integrations.webhooks.endpoints.rotate-secret`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@rotateSecret`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `overlap_hours`: `['nullable', 'integer', 'min:0', 'max:' . (int) config('webhooks.max_secret_overlap_hours')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookEndpointResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `url`: `$this->url`
  - `description`: `$this->description`
  - `status`: `$this->status`
  - `events`: `$this->events`
  - `payload_version`: `$this->payload_version`
  - `secret_hint`: `$this->secret_hint`
  - `secret`: `$this->revealedSecret`
  - `previous_secret_expires_at`: `$this->previous_secret_expires_at !== null && $this->previous_secret_expires_at->isFuture() ? $this->previous_secret_expires_at : null`
  - `consecutive_failures`: `$this->consecutive_failures`
  - `disabled_at`: `$this->disabled_at`
  - `disabled_reason`: `$this->disabled_reason`
  - `last_success_at`: `$this->last_success_at`
  - `last_failure_at`: `$this->last_failure_at`
  - `created_at`: `$this->created_at`
  - `updated_at`: `$this->updated_at`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->endpoints->rotateSecret()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/integrations/webhook-endpoints/{id}/test`

- **Route Name**: `integrations.webhooks.endpoints.test`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@test`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\WebhookDeliveryResource`
  - `id`: `$this->id`
  - `webhook_endpoint_id`: `$this->webhook_endpoint_id`
  - `event_id`: `$this->event_id`
  - `event_name`: `$this->event_name`
  - `idempotency_key`: `$this->idempotency_key`
  - `status`: `$this->status`
  - `attempts`: `$this->attempts`
  - `next_attempt_at`: `$this->next_attempt_at`
  - `is_test`: `$this->is_test`
  - `last_response_code`: `$this->last_response_code`
  - `last_error`: `$this->last_error`
  - `last_duration_ms`: `$this->last_duration_ms`
  - `delivered_at`: `$this->delivered_at`
  - `created_at`: `$this->created_at`
  - `__spread_14__`: `$this->mergeWhen($this->detailed, fn(): array => ['payload' => $this->payload, 'attempt_log' => $this->attemptLog->map(fn($attempt): array => $attempt->only(['attempt_number', 'succeeded', 'response_code', 'duration_ms', 'error', 'response_excerpt', 'created_at']))->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'attemptLog'`
- **Service / Action Calls**: `$this->deliveries->ping()`, `$this->endpoints->recordPing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/integrations/webhook-events`

- **Route Name**: `integrations.webhooks.events`
- **Action**: `Modules\Integrations\Http\Controllers\WebhookEndpointController@events`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(['retention' => config('webhooks.retention'), 'payload_versions' => config('webhooks.payload_versions'), 'default_payload_version' => config('webhooks.default_payload_version'), 'signature' => ['header' => 'X-FF-Webhook-Signature', 'format' => 't=<unix timestamp>,v1=<hex hmac-sha256>[,v1=<hex>]', 'signed_string' => '<t>.<raw request body>', 'algorithm' => 'HMAC-SHA256, key = the signing secret of the endpoint, hex encoded', 'tolerance_seconds' => config('webhooks.signature_tolerance_seconds')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/openapi.json`

- **Route Name**: `integrations.openapi.json`
- **Action**: `Modules\Integrations\Http\Controllers\OpenApiSpecController@json`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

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

### `GET|HEAD /api/v1/openapi.yaml`

- **Route Name**: `integrations.openapi.yaml`
- **Action**: `Modules\Integrations\Http\Controllers\OpenApiSpecController@yaml`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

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

### `GET|HEAD /api/v1/payment-links`

- **Route Name**: `payment-links.index`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `invoice_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($links->items(), 'Payment links retrieved', meta: ['current_page' => $links->currentPage(), 'last_page' => $links->lastPage(), 'per_page' => $links->perPage(), 'total' => $links->total()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payment-links`

- **Route Name**: `payment-links.store`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `invoice_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **Inline Response**: `successResponse($links->create(Invoice::findOrFail($validated['invoice_id'])), 'Payment link created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/payment-links/{id}`

- **Route Name**: `payment-links.show`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(PaymentLink::findOrFail($id), 'Payment link retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/payment-links/{id}/cancel`

- **Route Name**: `payment-links.cancel`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:payment_links`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($links->cancel(PaymentLink::findOrFail($id)), 'Payment link cancelled')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/clients`

- **Route Name**: `public.clients.index`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicClientController@index`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:clients:read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Integrations\Http\Requests\PublicApi\PublicClientIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `search`: `['nullable', 'string', 'min:2', 'max:100']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicClientResource`
  - `id`: `$this->id`
  - `type`: `$this->type`
  - `name`: `$this->company_name ?: trim($this->first_name . ' ' . $this->last_name)`
  - `vat_number`: `$this->vat_number`
  - `fiscal_code`: `$this->fiscal_code`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `country`: `$this->country`
  - `sdi_code`: `$this->sdi_code`
  - `pec`: `$this->pec`
  - `payment_terms_days`: `$this->payment_terms_days`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->clients()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/f24/deadlines`

- **Route Name**: `public.f24.deadlines`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicF24Controller@deadlines`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:f24:read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `include_overdue` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Integrations\Http\Requests\PublicApi\PublicF24DeadlineRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `days_ahead`: `['nullable', 'integer', 'min:1', 'max:365']`
    - `include_overdue`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicF24DeadlineResource`
  - `id`: `$this->id`
  - `payment_date`: `$this->payment_date->toDateString()`
  - `overdue`: `$this->payment_date->lt(now()->startOfDay())`
  - `status`: `$this->status`
  - `taxpayer`: `$this->taxpayer_name`
  - `total_debit`: `(string) $this->total_debit`
  - `total_credit`: `(string) $this->total_credit`
  - `total_payable`: `(string) $this->total_payable`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->f24Deadlines()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/invoices`

- **Route Name**: `public.invoices.index`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@index`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:read`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Integrations\Http\Requests\PublicApi\PublicInvoiceIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['nullable', 'string', 'in:draft,posted,cancelled']`
    - `invoice_type`: `['nullable', 'string', 'in:standard,credit_note,proforma']`
    - `payment_status`: `['nullable', 'string', 'in:unpaid,partial,paid']`
    - `client_id`: `['nullable', 'uuid']`
    - `number`: `['nullable', 'string', 'max:100']`
    - `date_from`: `['nullable', 'date']`
    - `date_to`: `['nullable', 'date']`
    - `per_page`: `['nullable', 'integer', 'min:1', 'max:200']`
    - `page`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicInvoiceResource`
  - `id`: `$this->id`
  - `number`: `$this->invoice_number`
  - `type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `payment_status`: `$this->payment_status`
  - `client_id`: `$this->contact_id`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_tax`: `(string) $this->total_tax`
  - `total_gross`: `(string) $this->total_gross`
  - `total_paid`: `(string) $this->total_paid`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->invoices()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/public/invoices`

- **Route Name**: `public.invoices.store`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@store`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:write`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Integrations\Http\Requests\PublicApi\PublicInvoiceStoreRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `client_id`: `['required', 'uuid', $this->tenantExists('contacts')]`
    - `invoice_type`: `['nullable', 'string', 'in:standard,proforma']`
    - `date`: `['nullable', 'date']`
    - `due_date`: `$this->filled('date') ? ['nullable', 'date', 'after_or_equal:date'] : ['nullable', 'date']`
    - `currency`: `['nullable', 'string', 'size:3']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `lines`: `['required', 'array', 'min:1', 'max:100']`
    - `lines.*.description`: `['required', 'string', 'max:255']`
    - `lines.*.quantity`: `['required', 'numeric', 'min:0.0001']`
    - `lines.*.unit_price`: `['required', 'numeric', 'min:0']`
    - `lines.*.tax_rate`: `['required', 'numeric', 'min:0', 'max:100']`
    - `lines.*.discount_percentage`: `['nullable', 'numeric', 'min:0', 'max:100']`

#### Response Schema (Status: 201, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicInvoiceResource`
  - `id`: `$this->id`
  - `number`: `$this->invoice_number`
  - `type`: `$this->invoice_type`
  - `status`: `$this->status`
  - `payment_status`: `$this->payment_status`
  - `client_id`: `$this->contact_id`
  - `date`: `$this->date->toDateString()`
  - `due_date`: `$this->due_date?->toDateString()`
  - `currency`: `$this->currency`
  - `total_net`: `(string) $this->total_net`
  - `total_tax`: `(string) $this->total_tax`
  - `total_gross`: `(string) $this->total_gross`
  - `total_paid`: `(string) $this->total_paid`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->createInvoice()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/invoices/{id}`

- **Route Name**: `public.invoices.show`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicInvoiceController@show`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:invoices:read`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicInvoiceDetailResource`
  - `__spread_0__`: `parent::toArray($request)`
  - `document_type`: `$this->document_type`
  - `split_payment`: `(bool) $this->split_payment`
  - `reverse_charge`: `(bool) $this->reverse_charge`
  - `notes`: `$this->notes`
  - `lines`: `$this->items->map(fn(SalesInvoiceItem $item): array => ['description' => $item->description, 'quantity' => (string) $item->quantity, 'unit_price' => (string) $item->unit_price, 'tax_rate' => (string) $item->tax_rate, 'discount_percentage' => (string) $item->discount_percentage, 'line_total' => (string) $item->line_total])->all()`
  - `installments`: `$this->installments->map(fn(InvoiceInstallment $installment): array => ['sequence' => $installment->sequence, 'due_date' => $installment->due_date->toDateString(), 'amount' => (string) $installment->amount])->all()`
  - `sdi`: `$sdi === null ? null : ['status' => $sdi->status, 'identifier' => $sdi->sdi_identifier, 'file_name' => $sdi->file_name, 'transmitted_at' => $sdi->transmitted_at?->toIso8601String()]`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->invoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/public/templates`

- **Route Name**: `public.templates.index`
- **Action**: `Modules\Integrations\Http\Controllers\PublicApi\PublicTemplateController@index`
- **Middleware**: `api`, `Modules\Integrations\Http\Middleware\AuthenticateApiKey`, `App\Http\Middleware\SetLocale`, `Modules\Integrations\Http\Middleware\RequireApiKeyScope:templates:read`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Integrations\Http\Requests\PublicApi\PublicTemplateIndexRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['nullable', 'string', 'max:30']`
    - `locale`: `['nullable', 'string', 'max:10']`
    - `code`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Integrations\Http\Resources\PublicApi\PublicTemplateResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `channel`: `$this->channel`
  - `locale`: `$this->locale`
  - `subject`: `$this->subject`
  - `body`: `$this->body`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->queries->templates()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/payment-links/{tenant}`

- **Route Name**: `payment-links.webhook`
- **Action**: `Modules\Integrations\Http\Controllers\PaymentLinkWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `tenant`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `response()->json(['message' => $e->getMessage()], Response::HTTP_BAD_REQUEST)`
- **Inline Response**: `response()->json(['received' => true])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `catch (PaymentGatewayException)`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

