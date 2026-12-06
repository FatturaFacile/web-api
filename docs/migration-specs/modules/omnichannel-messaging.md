# Modulo: OMNICHANNEL MESSAGING

Totale endpoint: **32**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/omnichannel/accounts` | `omnichannel.accounts.index` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `POST` | `/api/v1/omnichannel/accounts` | `omnichannel.accounts.store` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `GET|HEAD` | `/api/v1/omnichannel/accounts/{id}` | `omnichannel.accounts.show` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `PUT` | `/api/v1/omnichannel/accounts/{id}` | `omnichannel.accounts.update` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `DELETE` | `/api/v1/omnichannel/accounts/{id}` | `omnichannel.accounts.destroy` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `POST` | `/api/v1/omnichannel/accounts/{id}/test-connection` | `omnichannel.accounts.test-connection` | `Modules\OmnichannelMessaging\Http\Controllers\AccountController@testConnection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `GET|HEAD` | `/api/v1/omnichannel/analytics` | `omnichannel.analytics` | `Modules\OmnichannelMessaging\Http\Controllers\AnalyticsController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/assignees` | `omnichannel.assignees` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@assignees` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/consents` | `omnichannel.consents.index` | `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/consents` | `omnichannel.consents.store` | `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/consents/{id}/opt-out` | `omnichannel.consents.opt-out` | `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@optOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/entities/{entityType}/{entityId}/context` | `omnichannel.entities.context` | `Modules\OmnichannelMessaging\Http\Controllers\MessageController@context` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/messages/dispatch` | `omnichannel.messages.dispatch` | `Modules\OmnichannelMessaging\Http\Controllers\MessageController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/templates` | `omnichannel.templates.store` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `GET|HEAD` | `/api/v1/omnichannel/templates` | `omnichannel.templates.index` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/templates/preview` | `omnichannel.templates.preview` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `PUT` | `/api/v1/omnichannel/templates/{id}` | `omnichannel.templates.update` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `DELETE` | `/api/v1/omnichannel/templates/{id}` | `omnichannel.templates.destroy` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin` |
| `GET|HEAD` | `/api/v1/omnichannel/templates/{id}` | `omnichannel.templates.show` | `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/threads` | `omnichannel.threads.index` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/threads/{id}` | `omnichannel.threads.show` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/threads/{id}/assign` | `omnichannel.threads.assign` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/threads/{id}/compliance` | `omnichannel.threads.compliance` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@compliance` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/v1/omnichannel/threads/{id}/messages` | `omnichannel.threads.messages` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@messages` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/threads/{id}/read` | `omnichannel.threads.read` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@read` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/threads/{id}/reply` | `omnichannel.threads.reply` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@reply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `POST` | `/api/v1/omnichannel/threads/{id}/status` | `omnichannel.threads.status` | `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@changeStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel` |
| `GET|HEAD` | `/api/webhooks/omnichannel/media/{log}` | `omnichannel.media` | `Modules\OmnichannelMessaging\Http\Controllers\MediaController` | `api, Illuminate\Routing\Middleware\ValidateSignature, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `POST` | `/api/webhooks/omnichannel/sms/{accountId}` | `omnichannel.webhooks.sms` | `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@sms` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature` |
| `POST` | `/api/webhooks/omnichannel/telegram/{accountId}` | `omnichannel.webhooks.telegram` | `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@telegram` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature` |
| `GET|HEAD` | `/api/webhooks/omnichannel/whatsapp/{accountId}` | `omnichannel.webhooks.whatsapp.verify` | `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@verifyWhatsApp` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1` |
| `POST` | `/api/webhooks/omnichannel/whatsapp/{accountId}` | `omnichannel.webhooks.whatsapp.receive` | `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@whatsApp` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/omnichannel/accounts`

- **Route Name**: `omnichannel.accounts.index`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `channel_type`: `$this->channel_type->value`
  - `display_name`: `$this->display_name`
  - `waba_phone_number_id`: `$this->waba_phone_number_id`
  - `waba_business_account_id`: `$this->waba_business_account_id`
  - `telegram_bot_username`: `$this->telegram_bot_username`
  - `alphanumeric_sender_id`: `$this->alphanumeric_sender_id`
  - `agcom_alias_registration_code`: `$this->agcom_alias_registration_code`
  - `opt_out_keywords`: `$this->effectiveOptOutKeywords()`
  - `fallback_delay_minutes`: `$this->fallback_delay_minutes`
  - `is_active`: `$this->is_active`
  - `is_default_for_channel`: `$this->is_default_for_channel`
  - `has_credentials`: `!empty($this->api_credentials_encrypted)`
  - `webhook_url`: `app(AccountService::class)->webhookUrl($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/accounts`

- **Route Name**: `omnichannel.accounts.store`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\StoreAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `return $this->accountRules(true);`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `channel_type`: `$this->channel_type->value`
  - `display_name`: `$this->display_name`
  - `waba_phone_number_id`: `$this->waba_phone_number_id`
  - `waba_business_account_id`: `$this->waba_business_account_id`
  - `telegram_bot_username`: `$this->telegram_bot_username`
  - `alphanumeric_sender_id`: `$this->alphanumeric_sender_id`
  - `agcom_alias_registration_code`: `$this->agcom_alias_registration_code`
  - `opt_out_keywords`: `$this->effectiveOptOutKeywords()`
  - `fallback_delay_minutes`: `$this->fallback_delay_minutes`
  - `is_active`: `$this->is_active`
  - `is_default_for_channel`: `$this->is_default_for_channel`
  - `has_credentials`: `!empty($this->api_credentials_encrypted)`
  - `webhook_url`: `app(AccountService::class)->webhookUrl($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->accounts->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/accounts/{id}`

- **Route Name**: `omnichannel.accounts.show`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `channel_type`: `$this->channel_type->value`
  - `display_name`: `$this->display_name`
  - `waba_phone_number_id`: `$this->waba_phone_number_id`
  - `waba_business_account_id`: `$this->waba_business_account_id`
  - `telegram_bot_username`: `$this->telegram_bot_username`
  - `alphanumeric_sender_id`: `$this->alphanumeric_sender_id`
  - `agcom_alias_registration_code`: `$this->agcom_alias_registration_code`
  - `opt_out_keywords`: `$this->effectiveOptOutKeywords()`
  - `fallback_delay_minutes`: `$this->fallback_delay_minutes`
  - `is_active`: `$this->is_active`
  - `is_default_for_channel`: `$this->is_default_for_channel`
  - `has_credentials`: `!empty($this->api_credentials_encrypted)`
  - `webhook_url`: `app(AccountService::class)->webhookUrl($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/omnichannel/accounts/{id}`

- **Route Name**: `omnichannel.accounts.update`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\UpdateAccountRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = $this->accountRules(false);
// The channel of an account never changes: its templates, threads and credentials belong to it.
unset($rules['channel_type']);
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\AccountResource`
  - `id`: `$this->id`
  - `channel_type`: `$this->channel_type->value`
  - `display_name`: `$this->display_name`
  - `waba_phone_number_id`: `$this->waba_phone_number_id`
  - `waba_business_account_id`: `$this->waba_business_account_id`
  - `telegram_bot_username`: `$this->telegram_bot_username`
  - `alphanumeric_sender_id`: `$this->alphanumeric_sender_id`
  - `agcom_alias_registration_code`: `$this->agcom_alias_registration_code`
  - `opt_out_keywords`: `$this->effectiveOptOutKeywords()`
  - `fallback_delay_minutes`: `$this->fallback_delay_minutes`
  - `is_active`: `$this->is_active`
  - `is_default_for_channel`: `$this->is_default_for_channel`
  - `has_credentials`: `!empty($this->api_credentials_encrypted)`
  - `webhook_url`: `app(AccountService::class)->webhookUrl($this->resource)`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->accounts->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/omnichannel/accounts/{id}`

- **Route Name**: `omnichannel.accounts.destroy`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('omnichannel_messages.account_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->accounts->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/accounts/{id}/test-connection`

- **Route Name**: `omnichannel.accounts.test-connection`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AccountController@testConnection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Query/Input Estratti**:
  - `register_webhook`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\TestConnectionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `register_webhook`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($result, $result['message'], Response::HTTP_OK)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->accounts->testConnection()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/analytics`

- **Route Name**: `omnichannel.analytics`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\AnalyticsController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `from`
  - `to`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle($from?->startOfDay(), $to?->endOfDay()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/assignees`

- **Route Name**: `omnichannel.assignees`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@assignees`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($query->handle())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/consents`

- **Route Name**: `omnichannel.consents.index`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `phone_e164`
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\ConsentResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `phone_e164`: `$this->phone_e164`
  - `channel_type`: `$this->channel_type`
  - `utility_opt_in`: `$this->utility_opt_in`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `opted_out_at`: `$this->opted_out_at?->toIso8601String()`
  - `opt_out_reason`: `$this->opt_out_reason`
  - `consent_source`: `$this->consent_source`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->normalizePhone()`, `$this->consents->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/consents`

- **Route Name**: `omnichannel.consents.store`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\StoreConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `phone_e164`: `['required', 'string', 'max:30']`
    - `channel_type`: `['required', 'string', Rule::in(['whatsapp', 'telegram', 'sms'])]`
    - `contact_id`: `['nullable', 'uuid']`
    - `utility_opt_in`: `['required', 'boolean']`
    - `marketing_opt_in`: `['required', 'boolean']`
    - `consent_source`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\ConsentResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `phone_e164`: `$this->phone_e164`
  - `channel_type`: `$this->channel_type`
  - `utility_opt_in`: `$this->utility_opt_in`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `opted_out_at`: `$this->opted_out_at?->toIso8601String()`
  - `opt_out_reason`: `$this->opt_out_reason`
  - `consent_source`: `$this->consent_source`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->compliance->normalizePhone()`, `$this->consents->record()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($phone === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/consents/{id}/opt-out`

- **Route Name**: `omnichannel.consents.opt-out`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ConsentController@optOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\OptOutConsentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\ConsentResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `phone_e164`: `$this->phone_e164`
  - `channel_type`: `$this->channel_type`
  - `utility_opt_in`: `$this->utility_opt_in`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `opted_out_at`: `$this->opted_out_at?->toIso8601String()`
  - `opt_out_reason`: `$this->opt_out_reason`
  - `consent_source`: `$this->consent_source`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->consents->optOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/entities/{entityType}/{entityId}/context`

- **Route Name**: `omnichannel.entities.context`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\MessageController@context`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `entityType`, `entityId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($builder->build($type, $entityId))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/messages/dispatch`

- **Route Name**: `omnichannel.messages.dispatch`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\MessageController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\DispatchMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['required', 'uuid']`
    - `entity_type`: `['required', 'string', Rule::in(LinkedEntityType::values())]`
    - `entity_id`: `['required', 'uuid']`
    - `recipient_phone`: `['nullable', 'string', 'max:30']`
    - `account_id`: `['nullable', 'uuid']`
    - `variables`: `['sometimes', 'nullable', 'array']`
    - `variables.*`: `['nullable', 'string', 'max:300']`
    - `attach_pdf`: `['sometimes', 'boolean']`
    - `include_payment_link`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\MessageResource`
  - `id`: `$this->id`
  - `thread_id`: `$this->thread_id`
  - `account_id`: `$this->account_id`
  - `template_id`: `$this->template_id`
  - `channel_type`: `$this->channel_type->value`
  - `direction`: `$this->direction->value`
  - `external_message_id`: `$this->external_message_id`
  - `sender_identifier`: `$this->sender_identifier`
  - `recipient_identifier`: `$this->recipient_identifier`
  - `message_body`: `$this->message_body`
  - `attachment_document_type`: `$this->attachment_document_type`
  - `has_attachment`: `$this->attachment_storage_path !== null`
  - `payment_link_url`: `$this->payment_link_url`
  - `interactive_payload`: `$this->interactive_payload`
  - `delivery_status`: `$this->delivery_status->value`
  - `failure_reason`: `$this->failure_reason`
  - `is_fallback_attempt`: `$this->is_fallback_attempt`
  - `is_system`: `$this->is_system`
  - `parent_message_id`: `$this->parent_message_id`
  - `cost_credits_used`: `$this->cost_credits_used`
  - `queued_at`: `$this->queued_at?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/templates`

- **Route Name**: `omnichannel.templates.store`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\StoreTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = $this->templateRules(true);
$rules['template_code'][] = Rule::unique('omni_message_templates', 'template_code')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('account_id', $this->input('account_id'))->where('locale_code', $this->input('locale_code'))->whereNull('deleted_at');
return $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `channel_type`: `$this->whenLoaded('account', fn(): string => $this->account->channel_type->value)`
  - `template_code`: `$this->template_code`
  - `external_template_name`: `$this->external_template_name`
  - `category`: `$this->category->value`
  - `locale_code`: `$this->locale_code`
  - `header_media_type`: `$this->header_media_type->value`
  - `body_text`: `$this->body_text`
  - `body_placeholders_schema`: `$this->body_placeholders_schema ?? []`
  - `interactive_buttons`: `$this->interactive_buttons ?? []`
  - `approval_status`: `$this->approval_status->value`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->templates->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/templates`

- **Route Name**: `omnichannel.templates.index`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `channel_type`: `$this->whenLoaded('account', fn(): string => $this->account->channel_type->value)`
  - `template_code`: `$this->template_code`
  - `external_template_name`: `$this->external_template_name`
  - `category`: `$this->category->value`
  - `locale_code`: `$this->locale_code`
  - `header_media_type`: `$this->header_media_type->value`
  - `body_text`: `$this->body_text`
  - `body_placeholders_schema`: `$this->body_placeholders_schema ?? []`
  - `interactive_buttons`: `$this->interactive_buttons ?? []`
  - `approval_status`: `$this->approval_status->value`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/templates/preview`

- **Route Name**: `omnichannel.templates.preview`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `template_id`
  - `body_text`
  - `interactive_buttons`
  - `variables` (default: `[]`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\PreviewTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['nullable', 'uuid', 'required_without:body_text']`
    - `body_text`: `['nullable', 'string', 'max:1024', 'required_without:template_id']`
    - `interactive_buttons`: `['sometimes', 'nullable', 'array', 'max:3']`
    - `interactive_buttons.*.id`: `['required', 'string', 'max:64']`
    - `interactive_buttons.*.type`: `['required', 'string', Rule::in(['quick_reply', 'url'])]`
    - `interactive_buttons.*.label`: `['required', 'string', 'max:25']`
    - `interactive_buttons.*.url`: `['nullable', 'string', 'max:500']`
    - `variables`: `['sometimes', 'nullable', 'array']`
    - `variables.*`: `['nullable', 'string', 'max:300']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->templates->preview($body, (array) $request->input('variables', []), $buttons))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->templates->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/omnichannel/templates/{id}`

- **Route Name**: `omnichannel.templates.update`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\UpdateTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = $this->templateRules(false);
// The account of a template never changes; code and language only within the uniqueness of the account.
unset($rules['account_id']);
$rules['template_code'][] = Rule::unique('omni_message_templates', 'template_code')->ignore((string) $this->route('id'))->where('tenant_id', app(TenantContext::class)->getTenantId())->where('account_id', $this->input('account_id', $this->accountOfRoute()))->where('locale_code', $this->input('locale_code'))->whereNull('deleted_at');
return $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `channel_type`: `$this->whenLoaded('account', fn(): string => $this->account->channel_type->value)`
  - `template_code`: `$this->template_code`
  - `external_template_name`: `$this->external_template_name`
  - `category`: `$this->category->value`
  - `locale_code`: `$this->locale_code`
  - `header_media_type`: `$this->header_media_type->value`
  - `body_text`: `$this->body_text`
  - `body_placeholders_schema`: `$this->body_placeholders_schema ?? []`
  - `interactive_buttons`: `$this->interactive_buttons ?? []`
  - `approval_status`: `$this->approval_status->value`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->templates->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/omnichannel/templates/{id}`

- **Route Name**: `omnichannel.templates.destroy`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel_admin`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, __('omnichannel_messages.template_deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->templates->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/templates/{id}`

- **Route Name**: `omnichannel.templates.show`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\TemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\TemplateResource`
  - `id`: `$this->id`
  - `account_id`: `$this->account_id`
  - `channel_type`: `$this->whenLoaded('account', fn(): string => $this->account->channel_type->value)`
  - `template_code`: `$this->template_code`
  - `external_template_name`: `$this->external_template_name`
  - `category`: `$this->category->value`
  - `locale_code`: `$this->locale_code`
  - `header_media_type`: `$this->header_media_type->value`
  - `body_text`: `$this->body_text`
  - `body_placeholders_schema`: `$this->body_placeholders_schema ?? []`
  - `interactive_buttons`: `$this->interactive_buttons ?? []`
  - `approval_status`: `$this->approval_status->value`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'account'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/threads`

- **Route Name**: `omnichannel.threads.index`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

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

### `GET|HEAD /api/v1/omnichannel/threads/{id}`

- **Route Name**: `omnichannel.threads.show`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present([$this->find($id)])[0])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/threads/{id}/assign`

- **Route Name**: `omnichannel.threads.assign`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\AssignThreadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['present', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', app(TenantContext::class)->getTenantId())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0], __('omnichannel_messages.thread_assigned'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contact', 'assignedUser', 'latestMessage']`
- **Service / Action Calls**: `$this->threads->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/threads/{id}/compliance`

- **Route Name**: `omnichannel.threads.compliance`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@compliance`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\ConsentResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `phone_e164`: `$this->phone_e164`
  - `channel_type`: `$this->channel_type`
  - `utility_opt_in`: `$this->utility_opt_in`
  - `marketing_opt_in`: `$this->marketing_opt_in`
  - `opted_out_at`: `$this->opted_out_at?->toIso8601String()`
  - `opt_out_reason`: `$this->opt_out_reason`
  - `consent_source`: `$this->consent_source`
  - `recorded_at`: `$this->recorded_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/omnichannel/threads/{id}/messages`

- **Route Name**: `omnichannel.threads.messages`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@messages`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\MessageResource`
  - `id`: `$this->id`
  - `thread_id`: `$this->thread_id`
  - `account_id`: `$this->account_id`
  - `template_id`: `$this->template_id`
  - `channel_type`: `$this->channel_type->value`
  - `direction`: `$this->direction->value`
  - `external_message_id`: `$this->external_message_id`
  - `sender_identifier`: `$this->sender_identifier`
  - `recipient_identifier`: `$this->recipient_identifier`
  - `message_body`: `$this->message_body`
  - `attachment_document_type`: `$this->attachment_document_type`
  - `has_attachment`: `$this->attachment_storage_path !== null`
  - `payment_link_url`: `$this->payment_link_url`
  - `interactive_payload`: `$this->interactive_payload`
  - `delivery_status`: `$this->delivery_status->value`
  - `failure_reason`: `$this->failure_reason`
  - `is_fallback_attempt`: `$this->is_fallback_attempt`
  - `is_system`: `$this->is_system`
  - `parent_message_id`: `$this->parent_message_id`
  - `cost_credits_used`: `$this->cost_credits_used`
  - `queued_at`: `$this->queued_at?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/threads/{id}/read`

- **Route Name**: `omnichannel.threads.read`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@read`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contact', 'assignedUser', 'latestMessage']`
- **Service / Action Calls**: `$this->threads->markRead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/threads/{id}/reply`

- **Route Name**: `omnichannel.threads.reply`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@reply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\ReplyThreadRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `body`: `['required', 'string', 'min:1', 'max:4000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\OmnichannelMessaging\Http\Resources\MessageResource`
  - `id`: `$this->id`
  - `thread_id`: `$this->thread_id`
  - `account_id`: `$this->account_id`
  - `template_id`: `$this->template_id`
  - `channel_type`: `$this->channel_type->value`
  - `direction`: `$this->direction->value`
  - `external_message_id`: `$this->external_message_id`
  - `sender_identifier`: `$this->sender_identifier`
  - `recipient_identifier`: `$this->recipient_identifier`
  - `message_body`: `$this->message_body`
  - `attachment_document_type`: `$this->attachment_document_type`
  - `has_attachment`: `$this->attachment_storage_path !== null`
  - `payment_link_url`: `$this->payment_link_url`
  - `interactive_payload`: `$this->interactive_payload`
  - `delivery_status`: `$this->delivery_status->value`
  - `failure_reason`: `$this->failure_reason`
  - `is_fallback_attempt`: `$this->is_fallback_attempt`
  - `is_system`: `$this->is_system`
  - `parent_message_id`: `$this->parent_message_id`
  - `cost_credits_used`: `$this->cost_credits_used`
  - `queued_at`: `$this->queued_at?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `delivered_at`: `$this->delivered_at?->toIso8601String()`
  - `read_at`: `$this->read_at?->toIso8601String()`
  - `replied_at`: `$this->replied_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/omnichannel/threads/{id}/status`

- **Route Name**: `omnichannel.threads.status`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\ThreadController@changeStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:omnichannel`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\OmnichannelMessaging\Http\Requests\ChangeThreadStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', 'string', Rule::in(ThreadStatus::values())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present([$thread->load(['contact', 'assignedUser', 'latestMessage'])])[0], __('omnichannel_messages.thread_status_changed'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['contact', 'assignedUser', 'latestMessage']`
- **Service / Action Calls**: `$this->threads->changeStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/webhooks/omnichannel/media/{log}`

- **Route Name**: `omnichannel.media`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\MediaController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ValidateSignature`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `log`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->attachments->locate()`, `$this->attachments->disk()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/omnichannel/sms/{accountId}`

- **Route Name**: `omnichannel.webhooks.sms`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@sms`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature`

#### Parametri di Route e Query String
- **Route Params**: `accountId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/omnichannel/telegram/{accountId}`

- **Route Name**: `omnichannel.webhooks.telegram`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@telegram`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature`

#### Parametri di Route e Query String
- **Route Params**: `accountId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/webhooks/omnichannel/whatsapp/{accountId}`

- **Route Name**: `omnichannel.webhooks.whatsapp.verify`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@verifyWhatsApp`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`

#### Parametri di Route e Query String
- **Route Params**: `accountId`
- **Query/Input Estratti**:
  - `hub_mode` (default: `$request->query('hub.mode', ''`)
  - `hub_verify_token` (default: `$request->query('hub.verify_token', ''`)
  - `hub_challenge` (default: `$request->query('hub.challenge', ''`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($account === null || $mode !== 'subscribe' || $expected === '' || !hash_equals($expected, $token))`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/omnichannel/whatsapp/{accountId}`

- **Route Name**: `omnichannel.webhooks.whatsapp.receive`
- **Action**: `Modules\OmnichannelMessaging\Http\Controllers\WebhookController@whatsApp`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\OmnichannelMessaging\Http\Middleware\VerifyOmnichannelWebhookSignature`

#### Parametri di Route e Query String
- **Route Params**: `accountId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

