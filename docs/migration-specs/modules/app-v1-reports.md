# Modulo: APP V1 REPORTS

Totale endpoint: **14**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/email-blacklist` | `email-blacklist.index` | `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `POST` | `/api/v1/email-blacklist` | `email-blacklist.store` | `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `DELETE` | `/api/v1/email-blacklist/{id}` | `email-blacklist.destroy` | `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |
| `GET|HEAD` | `/api/v1/notification-preferences` | `notification-preferences.show` | `App\Http\Controllers\Api\V1\Reports\NotificationPreferenceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/notification-preferences` | `notification-preferences.update` | `App\Http\Controllers\Api\V1\Reports\NotificationPreferenceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/reports/daily-summary/audit-logs` | `reports.daily-summary.audit-logs` | `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@auditLogs` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/reports/daily-summary/preview` | `reports.daily-summary.preview` | `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/reports/daily-summary/send-now` | `reports.daily-summary.send-now` | `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@sendNow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `POST` | `/api/v1/reports/daily-summary/send-test` | `reports.daily-summary.send-test` | `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@sendTest` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `GET|HEAD` | `/api/v1/reports/track/click/{delivery}` | `reports.track.click` | `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@trackClick` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `GET|HEAD` | `/api/v1/reports/track/open/{delivery}` | `reports.track.open` | `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@trackOpen` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `GET|POST|HEAD` | `/api/v1/reports/unsubscribe/{preference}` | `reports.unsubscribe` | `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@unsubscribe` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |
| `GET|HEAD` | `/api/v1/tenant-report-settings` | `tenant-report-settings.show` | `App\Http\Controllers\Api\V1\Reports\TenantReportSettingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale` |
| `PUT` | `/api/v1/tenant-report-settings` | `tenant-report-settings.update` | `App\Http\Controllers\Api\V1\Reports\TenantReportSettingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, App\Http\Middleware\EnsureMobileDeviceActive, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/email-blacklist`

- **Route Name**: `email-blacklist.index`
- **Action**: `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Reports\EmailBlacklistResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `is_global`: `$this->tenant_id === null`
  - `email`: `$this->email`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/email-blacklist`

- **Route Name**: `email-blacklist.store`
- **Action**: `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Reports\StoreEmailBlacklistRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `email`: `['required', 'email:rfc', 'max:190']`
    - `reason`: `['required', 'string', Rule::in(EmailBlacklist::REASONS)]`
    - `notes`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Reports\EmailBlacklistResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `is_global`: `$this->tenant_id === null`
  - `email`: `$this->email`
  - `reason`: `$this->reason`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/email-blacklist/{id}`

- **Route Name**: `email-blacklist.destroy`
- **Action**: `App\Http\Controllers\Api\V1\Reports\EmailBlacklistController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 204, 401, 403, 404)
- **Inline Response**: `response()->json(null, Response::HTTP_NO_CONTENT)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/notification-preferences`

- **Route Name**: `notification-preferences.show`
- **Action**: `App\Http\Controllers\Api\V1\Reports\NotificationPreferenceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Reports\NotificationPreferenceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `enabled`: `$this->enabled`
  - `frequency`: `$this->frequency`
  - `custom_cron`: `$this->custom_cron`
  - `send_time`: `$this->send_time`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `language`: `$this->language`
  - `include_dashboard`: `$this->include_dashboard`
  - `include_billing`: `$this->include_billing`
  - `include_deadlines`: `$this->include_deadlines`
  - `include_crm`: `$this->include_crm`
  - `include_calendar`: `$this->include_calendar`
  - `include_inventory`: `$this->include_inventory`
  - `include_support`: `$this->include_support`
  - `include_news`: `$this->include_news`
  - `include_insights`: `$this->include_insights`
  - `last_sent_at`: `$this->last_sent_at?->toIso8601String()`
  - `last_period_key`: `$this->last_period_key`
  - `unsubscribed_at`: `$this->unsubscribed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
- **JsonResource**: `App\Http\Resources\Reports\TenantReportSettingResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `timezone`: `$this->timezone`
  - `default_frequency`: `$this->default_frequency`
  - `default_send_time`: `$this->default_send_time`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `logo_url`: `$this->logo_url`
  - `primary_color`: `$this->primary_color`
  - `secondary_color`: `$this->secondary_color`
  - `custom_header_html`: `$this->custom_header_html`
  - `custom_footer_html`: `$this->custom_footer_html`
  - `enabled_modules`: `$this->effectiveEnabledModules()`
  - `rate_limit_per_hour`: `$this->rate_limit_per_hour`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($preference === null)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/notification-preferences`

- **Route Name**: `notification-preferences.update`
- **Action**: `App\Http\Controllers\Api\V1\Reports\NotificationPreferenceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Reports\UpdateScheduledNotificationPreferenceRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `enabled`: `['required', 'boolean']`
    - `frequency`: `['required', 'string', Rule::in(NotificationPreference::FREQUENCIES)]`
    - `custom_cron`: `['nullable', 'string', 'max:120', 'required_if:frequency,custom_cron']`
    - `send_time`: `['required', 'string', 'regex:/^([01]\d|2[0-3]):[0-5]\d$/']`
    - `day_of_week`: `['nullable', 'integer', 'min:0', 'max:6']`
    - `day_of_month`: `['nullable', 'integer', 'min:1', 'max:31']`
    - `language`: `['required', 'string', Rule::in(NotificationPreference::SUPPORTED_LANGUAGES)]`
    - `include_dashboard`: `['required', 'boolean']`
    - `include_billing`: `['required', 'boolean']`
    - `include_deadlines`: `['required', 'boolean']`
    - `include_crm`: `['required', 'boolean']`
    - `include_calendar`: `['required', 'boolean']`
    - `include_inventory`: `['required', 'boolean']`
    - `include_support`: `['required', 'boolean']`
    - `include_news`: `['required', 'boolean']`
    - `include_insights`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Reports\NotificationPreferenceResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `enabled`: `$this->enabled`
  - `frequency`: `$this->frequency`
  - `custom_cron`: `$this->custom_cron`
  - `send_time`: `$this->send_time`
  - `day_of_week`: `$this->day_of_week`
  - `day_of_month`: `$this->day_of_month`
  - `language`: `$this->language`
  - `include_dashboard`: `$this->include_dashboard`
  - `include_billing`: `$this->include_billing`
  - `include_deadlines`: `$this->include_deadlines`
  - `include_crm`: `$this->include_crm`
  - `include_calendar`: `$this->include_calendar`
  - `include_inventory`: `$this->include_inventory`
  - `include_support`: `$this->include_support`
  - `include_news`: `$this->include_news`
  - `include_insights`: `$this->include_insights`
  - `last_sent_at`: `$this->last_sent_at?->toIso8601String()`
  - `last_period_key`: `$this->last_period_key`
  - `unsubscribed_at`: `$this->unsubscribed_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ((bool) $validated['enabled'] === true)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/reports/daily-summary/audit-logs`

- **Route Name**: `reports.daily-summary.audit-logs`
- **Action**: `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@auditLogs`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Reports\ScheduledReportDeliveryResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `recipient_email`: `$this->recipient_email`
  - `frequency`: `$this->frequency`
  - `period_key`: `$this->period_key`
  - `language`: `$this->language`
  - `is_test`: `$this->is_test`
  - `status`: `$this->status`
  - `message_id`: `$this->message_id`
  - `provider_status`: `$this->provider_status`
  - `error_message`: `$this->error_message`
  - `queued_at`: `$this->queued_at?->toIso8601String()`
  - `sent_at`: `$this->sent_at?->toIso8601String()`
  - `opened_at`: `$this->opened_at?->toIso8601String()`
  - `clicked_at`: `$this->clicked_at?->toIso8601String()`
  - `open_count`: `$this->open_count`
  - `click_count`: `$this->click_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `App\Http\Resources\Reports\ScheduledReportAuditLogResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `user_id`: `$this->user_id`
  - `delivery_id`: `$this->delivery_id`
  - `event_type`: `$this->event_type`
  - `recipient_email`: `$this->recipient_email`
  - `period_key`: `$this->period_key`
  - `message_id`: `$this->message_id`
  - `provider_status`: `$this->provider_status`
  - `ip_address`: `$this->ip_address`
  - `metadata`: `$this->metadata`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$isAdmin)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/reports/daily-summary/preview`

- **Route Name**: `reports.daily-summary.preview`
- **Action**: `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Reports\PreviewDailySummaryRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `language`: `['nullable', 'string', Rule::in(NotificationPreference::SUPPORTED_LANGUAGES)]`
    - `include_dashboard`: `['nullable', 'boolean']`
    - `include_billing`: `['nullable', 'boolean']`
    - `include_deadlines`: `['nullable', 'boolean']`
    - `include_crm`: `['nullable', 'boolean']`
    - `include_calendar`: `['nullable', 'boolean']`
    - `include_inventory`: `['nullable', 'boolean']`
    - `include_support`: `['nullable', 'boolean']`
    - `include_news`: `['nullable', 'boolean']`
    - `include_insights`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['html' => $html, 'text' => $text, 'summary' => $summary], message: 'Daily summary report preview generated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`, `$this->aggregator->aggregate()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenant instanceof Tenant)`
  - Branch: `if ($enabled)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/reports/daily-summary/send-now`

- **Route Name**: `reports.daily-summary.send-now`
- **Action**: `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@sendNow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Reports\SendNowDailySummaryRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `user_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse(data: ['queued' => true, 'recipient_email' => $targetUser->email, 'is_test' => false], message: 'Daily summary report queued', statusCode: Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Eventi / Job**: `ProcessScheduledReportChunkJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenant instanceof Tenant)`
  - Branch: `if (is_string($targetUserId) && $targetUserId !== (string) $actor->id)`
  - Branch: `if (!in_array($actor->getRoleInTenant((string) $tenant->id), ['owner', 'admin'], true))`
  - Branch: `if (!$member instanceof User)`
  - Branch: `if (EmailBlacklist::isBlacklisted((string) $targetUser->email, (string) $tenant->id))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/reports/daily-summary/send-test`

- **Route Name**: `reports.daily-summary.send-test`
- **Action**: `App\Http\Controllers\Api\V1\Reports\DailySummaryReportController@sendTest`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(data: ['queued' => true, 'recipient_email' => $user->email, 'is_test' => true], message: 'Test daily summary report queued', statusCode: Response::HTTP_ACCEPTED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Eventi / Job**: `ProcessScheduledReportChunkJob`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$tenant instanceof Tenant)`
  - Branch: `if (RateLimiter::tooManyAttempts($rateKey, 5))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/reports/track/click/{delivery}`

- **Route Name**: `reports.track.click`
- **Action**: `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@trackClick`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `delivery`
- **Query/Input Estratti**:
  - `target` (default: `'/dashboard'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$request->hasValidSignature())`
  - Branch: `if ($record !== null)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/reports/track/open/{delivery}`

- **Route Name**: `reports.track.open`
- **Action**: `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@trackOpen`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `delivery`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$request->hasValidSignature())`
  - Branch: `if ($record !== null)`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|POST|HEAD /api/v1/reports/unsubscribe/{preference}`

- **Route Name**: `reports.unsubscribe`
- **Action**: `App\Http\Controllers\Api\V1\Reports\ReportTrackingController@unsubscribe`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `preference`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 403, 404)
- **Inline Response**: `successResponse(data: ['unsubscribed' => true, 'preference_id' => $pref->id], message: 'You have been unsubscribed from scheduled ERP daily reports.')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user'`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$request->hasValidSignature())`
  - Branch: `if ($pref === null)`
  - Branch: `if (is_string($email) && $email !== '')`
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/tenant-report-settings`

- **Route Name**: `tenant-report-settings.show`
- **Action**: `App\Http\Controllers\Api\V1\Reports\TenantReportSettingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `App\Http\Resources\Reports\TenantReportSettingResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `timezone`: `$this->timezone`
  - `default_frequency`: `$this->default_frequency`
  - `default_send_time`: `$this->default_send_time`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `logo_url`: `$this->logo_url`
  - `primary_color`: `$this->primary_color`
  - `secondary_color`: `$this->secondary_color`
  - `custom_header_html`: `$this->custom_header_html`
  - `custom_footer_html`: `$this->custom_footer_html`
  - `enabled_modules`: `$this->effectiveEnabledModules()`
  - `rate_limit_per_hour`: `$this->rate_limit_per_hour`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/tenant-report-settings`

- **Route Name**: `tenant-report-settings.update`
- **Action**: `App\Http\Controllers\Api\V1\Reports\TenantReportSettingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `App\Http\Middleware\EnsureMobileDeviceActive`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:system`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `App\Http\Requests\Reports\UpdateTenantReportSettingRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `timezone`: `['required', 'string', 'timezone:all']`
    - `default_frequency`: `['required', 'string', Rule::in(NotificationPreference::FREQUENCIES)]`
    - `default_send_time`: `['required', 'string', 'regex:/^([01]\d|2[0-3]):[0-5]\d$/']`
    - `sender_name`: `['nullable', 'string', 'max:160']`
    - `sender_email`: `['nullable', 'email:rfc', 'max:190']`
    - `logo_url`: `['nullable', 'string', 'max:500']`
    - `primary_color`: `['required', 'string', 'regex:/^#[0-9A-Fa-f]{6}$/']`
    - `secondary_color`: `['required', 'string', 'regex:/^#[0-9A-Fa-f]{6}$/']`
    - `custom_header_html`: `['nullable', 'string', 'max:5000']`
    - `custom_footer_html`: `['nullable', 'string', 'max:5000']`
    - `enabled_modules`: `['required', 'array', 'min:1']`
    - `enabled_modules.*`: `['string', Rule::in(NotificationPreference::MODULES)]`
    - `rate_limit_per_hour`: `['required', 'integer', 'min:1', 'max:100000']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `App\Http\Resources\Reports\TenantReportSettingResource`
  - `id`: `$this->id`
  - `tenant_id`: `$this->tenant_id`
  - `timezone`: `$this->timezone`
  - `default_frequency`: `$this->default_frequency`
  - `default_send_time`: `$this->default_send_time`
  - `sender_name`: `$this->sender_name`
  - `sender_email`: `$this->sender_email`
  - `logo_url`: `$this->logo_url`
  - `primary_color`: `$this->primary_color`
  - `secondary_color`: `$this->secondary_color`
  - `custom_header_html`: `$this->custom_header_html`
  - `custom_footer_html`: `$this->custom_footer_html`
  - `enabled_modules`: `$this->effectiveEnabledModules()`
  - `rate_limit_per_hour`: `$this->rate_limit_per_hour`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenant()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

