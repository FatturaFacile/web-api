# Modulo: COLLABORATION WORKSPACE

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/collaboration/calendar-bindings` | `collaboration.workspace.calendar-bindings.index` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `POST` | `/api/v1/collaboration/calendar-bindings` | `collaboration.workspace.calendar-bindings.store` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `PATCH` | `/api/v1/collaboration/calendar-bindings/{id}` | `collaboration.workspace.calendar-bindings.update` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `DELETE` | `/api/v1/collaboration/calendar-bindings/{id}` | `collaboration.workspace.calendar-bindings.destroy` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `POST` | `/api/v1/collaboration/calendar-bindings/{id}/sync-now` | `collaboration.workspace.calendar-bindings.sync-now` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@syncNow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `GET|HEAD` | `/api/v1/collaboration/calendar-providers/{provider}/calendars` | `collaboration.workspace.calendar-providers.calendars` | `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@calendars` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `GET|HEAD` | `/api/v1/collaboration/deliveries` | `collaboration.workspace.deliveries.index` | `Modules\CollaborationWorkspace\Http\Controllers\DeliveryController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace` |
| `POST` | `/api/v1/collaboration/identity/link` | `collaboration.workspace.identity.link` | `Modules\CollaborationWorkspace\Http\Controllers\IdentityController@link` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `DELETE` | `/api/v1/collaboration/identity/unlink/{platform}` | `collaboration.workspace.identity.unlink` | `Modules\CollaborationWorkspace\Http\Controllers\IdentityController@unlink` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `PATCH` | `/api/v1/collaboration/integrations/{id}` | `collaboration.workspace.integrations.update` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace` |
| `DELETE` | `/api/v1/collaboration/integrations/{id}` | `collaboration.workspace.integrations.destroy` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace` |
| `GET|HEAD` | `/api/v1/collaboration/integrations/{id}/channels` | `collaboration.workspace.integrations.channels` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@channels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace` |
| `POST` | `/api/v1/collaboration/integrations/{id}/health-check` | `collaboration.workspace.integrations.health-check` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@healthCheck` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace` |
| `POST` | `/api/v1/collaboration/oauth/{platform}/authorize-url` | `collaboration.workspace.oauth.authorize-url` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@authorizeUrl` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `POST` | `/api/v1/collaboration/oauth/{platform}/callback` | `collaboration.workspace.oauth.callback` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@callback` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `GET|HEAD` | `/api/v1/collaboration/status` | `collaboration.workspace.status` | `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@status` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal` |
| `POST` | `/api/webhooks/collaboration/slack/events` | `collaboration.workspace.webhooks.slack.events` | `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@slackEvents` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\CollaborationWorkspace\Http\Middleware\VerifySlackSignature` |
| `POST` | `/api/webhooks/collaboration/slack/interactions` | `collaboration.workspace.webhooks.slack.interactions` | `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@slackInteractions` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\CollaborationWorkspace\Http\Middleware\VerifySlackSignature` |
| `POST` | `/api/webhooks/collaboration/teams/messages` | `collaboration.workspace.webhooks.teams` | `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@teams` | `api, Illuminate\Routing\Middleware\ThrottleRequests:600,1, Modules\CollaborationWorkspace\Http\Middleware\VerifyTeamsBotToken` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/collaboration/calendar-bindings`

- **Route Name**: `collaboration.workspace.calendar-bindings.index`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `provider`: `$this->provider->value`
  - `external_calendar_id`: `$this->external_calendar_id`
  - `external_calendar_name`: `$this->external_calendar_name`
  - `sync_direction`: `$this->sync_direction->value`
  - `sync_crm_meetings`: `$this->sync_crm_meetings`
  - `sync_field_service_visits`: `$this->sync_field_service_visits`
  - `sync_approved_leaves`: `$this->sync_approved_leaves`
  - `sync_tax_deadlines`: `$this->sync_tax_deadlines`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `last_sync_error`: `$this->last_sync_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/calendar-bindings`

- **Route Name**: `collaboration.workspace.calendar-bindings.store`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\StoreCalendarBindingRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `provider`: `['required', 'string', Rule::in(array_map(static fn(CalendarProvider $provider): string => $provider->value, CalendarProvider::cases()))]`
    - `external_calendar_id`: `['required', 'string', 'max:255']`
    - `external_calendar_name`: `['nullable', 'string', 'max:255']`
    - `sync_direction`: `['sometimes', 'string', Rule::in(array_map(static fn(SyncDirection $direction): string => $direction->value, SyncDirection::cases()))]`
    - `sync_crm_meetings`: `['sometimes', 'boolean']`
    - `sync_field_service_visits`: `['sometimes', 'boolean']`
    - `sync_approved_leaves`: `['sometimes', 'boolean']`
    - `sync_tax_deadlines`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `provider`: `$this->provider->value`
  - `external_calendar_id`: `$this->external_calendar_id`
  - `external_calendar_name`: `$this->external_calendar_name`
  - `sync_direction`: `$this->sync_direction->value`
  - `sync_crm_meetings`: `$this->sync_crm_meetings`
  - `sync_field_service_visits`: `$this->sync_field_service_visits`
  - `sync_approved_leaves`: `$this->sync_approved_leaves`
  - `sync_tax_deadlines`: `$this->sync_tax_deadlines`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `last_sync_error`: `$this->last_sync_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bindings->create()`, `$this->tenants->getTenantId()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PATCH /api/v1/collaboration/calendar-bindings/{id}`

- **Route Name**: `collaboration.workspace.calendar-bindings.update`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\UpdateCalendarBindingRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `sync_direction`: `['sometimes', 'string', Rule::in(array_map(static fn(SyncDirection $direction): string => $direction->value, SyncDirection::cases()))]`
    - `sync_crm_meetings`: `['sometimes', 'boolean']`
    - `sync_field_service_visits`: `['sometimes', 'boolean']`
    - `sync_approved_leaves`: `['sometimes', 'boolean']`
    - `sync_tax_deadlines`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `provider`: `$this->provider->value`
  - `external_calendar_id`: `$this->external_calendar_id`
  - `external_calendar_name`: `$this->external_calendar_name`
  - `sync_direction`: `$this->sync_direction->value`
  - `sync_crm_meetings`: `$this->sync_crm_meetings`
  - `sync_field_service_visits`: `$this->sync_field_service_visits`
  - `sync_approved_leaves`: `$this->sync_approved_leaves`
  - `sync_tax_deadlines`: `$this->sync_tax_deadlines`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `last_sync_error`: `$this->last_sync_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bindings->update()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/calendar-bindings/{id}`

- **Route Name**: `collaboration.workspace.calendar-bindings.destroy`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.BINDING_DELETED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bindings->delete()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/calendar-bindings/{id}/sync-now`

- **Route Name**: `collaboration.workspace.calendar-bindings.sync-now`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@syncNow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `provider`: `$this->provider->value`
  - `external_calendar_id`: `$this->external_calendar_id`
  - `external_calendar_name`: `$this->external_calendar_name`
  - `sync_direction`: `$this->sync_direction->value`
  - `sync_crm_meetings`: `$this->sync_crm_meetings`
  - `sync_field_service_visits`: `$this->sync_field_service_visits`
  - `sync_approved_leaves`: `$this->sync_approved_leaves`
  - `sync_tax_deadlines`: `$this->sync_tax_deadlines`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `last_sync_error`: `$this->last_sync_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/calendar-providers/{provider}/calendars`

- **Route Name**: `collaboration.workspace.calendar-providers.calendars`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\CalendarBindingController@calendars`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `provider`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->bindings->calendars((string) request()->user()?->id, $type))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bindings->calendars()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/deliveries`

- **Route Name**: `collaboration.workspace.deliveries.index`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\DeliveryController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\DeliveryResource`
  - `id`: `$this->id`
  - `approval_instance_id`: `$this->approval_instance_id`
  - `approval_step_id`: `$this->approval_step_id`
  - `recipient_user_id`: `$this->recipient_user_id`
  - `recipient_name`: `$this->recipient?->name`
  - `platform_type`: `$this->platform_type->value`
  - `card_state`: `$this->card_state->value`
  - `action_comment`: `$this->action_comment`
  - `actioned_at`: `$this->actioned_at?->toIso8601String()`
  - `expires_at`: `$this->expires_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/identity/link`

- **Route Name**: `collaboration.workspace.identity.link`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IdentityController@link`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\LinkIdentityRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `platform`: `['required', 'string', Rule::in(['teams', 'slack', 'google', ...array_map(static fn(PlatformType $platform): string => $platform->value, PlatformType::cases())])]`
    - `code`: `['required', 'string', 'max:4096']`
    - `state`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IdentityResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_user_id`: `$this->external_user_id`
  - `external_email`: `$this->external_email`
  - `has_calendar_access`: `$this->token('refresh_token') !== null`
  - `verified_at`: `$this->verified_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/identity/unlink/{platform}`

- **Route Name**: `collaboration.workspace.identity.unlink`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IdentityController@unlink`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `platform`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.IDENTITY_UNLINKED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PATCH /api/v1/collaboration/integrations/{id}`

- **Route Name**: `collaboration.workspace.integrations.update`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\UpdateIntegrationRequest`
  - `authorize()`: `return $this->user() !== null;`
  - **Regole**:
    - `default_alerts_channel_id`: `['nullable', 'string', 'max:120']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IntegrationResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_tenant_or_workspace_id`: `$this->external_tenant_or_workspace_id`
  - `external_workspace_name`: `$this->external_workspace_name`
  - `default_alerts_channel_id`: `$this->default_alerts_channel_id`
  - `bot_user_id`: `$this->bot_user_id`
  - `is_active`: `$this->is_active`
  - `has_credentials`: `!empty($this->encrypted_oauth_tokens_json)`
  - `connected_by_user_id`: `$this->connected_by_user_id`
  - `last_health_check_at`: `$this->last_health_check_at?->toIso8601String()`
  - `last_health_status`: `$this->last_health_status`
  - `last_health_error`: `$this->last_health_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/integrations/{id}`

- **Route Name**: `collaboration.workspace.integrations.destroy`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->dictionary->message('COLLAB_WS.MSG.WORKSPACE_DISCONNECTED'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/integrations/{id}/channels`

- **Route Name**: `collaboration.workspace.integrations.channels`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@channels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse([])`
- **Inline Response**: `successResponse($platforms->client($integration->platform_type)->channels($integration))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$integration->platform_type->isChat())`
  - Branch: `catch (ChatPlatformException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/integrations/{id}/health-check`

- **Route Name**: `collaboration.workspace.integrations.health-check`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@healthCheck`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_workspace`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IntegrationResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_tenant_or_workspace_id`: `$this->external_tenant_or_workspace_id`
  - `external_workspace_name`: `$this->external_workspace_name`
  - `default_alerts_channel_id`: `$this->default_alerts_channel_id`
  - `bot_user_id`: `$this->bot_user_id`
  - `is_active`: `$this->is_active`
  - `has_credentials`: `!empty($this->encrypted_oauth_tokens_json)`
  - `connected_by_user_id`: `$this->connected_by_user_id`
  - `last_health_check_at`: `$this->last_health_check_at?->toIso8601String()`
  - `last_health_status`: `$this->last_health_status`
  - `last_health_error`: `$this->last_health_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/oauth/{platform}/authorize-url`

- **Route Name**: `collaboration.workspace.oauth.authorize-url`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@authorizeUrl`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `platform`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\OAuthRequest`
  - `authorize()`: `$purpose = OAuthPurpose::tryFrom((string) $this->input('purpose', OAuthPurpose::Workspace->value)) ?? OAuthPurpose::Workspace;
if ($purpose === OAuthPurpose::Identity) {
    return true;
}
return app(ModuleAccessGate::class)->allows($this->user(), app(TenantContext::class)->getTenantId(), 'collaboration_workspace', 'write');`
  - **Regole**:
    - `purpose`: `['sometimes', 'string', Rule::in(array_map(static fn(OAuthPurpose $purpose): string => $purpose->value, OAuthPurpose::cases()))]`
    - `code`: `[Rule::requiredIf(fn(): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:4096']`
    - `state`: `[Rule::requiredIf(fn(): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($query->handle((string) $this->tenants->getTenantId(), (string) $request->user()?->id, $this->platform($platform), $request->purpose()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/oauth/{platform}/callback`

- **Route Name**: `collaboration.workspace.oauth.callback`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@callback`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: `platform`
- **Query/Input Estratti**:
  - `code`
  - `state`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\CollaborationWorkspace\Http\Requests\OAuthRequest`
  - `authorize()`: `$purpose = OAuthPurpose::tryFrom((string) $this->input('purpose', OAuthPurpose::Workspace->value)) ?? OAuthPurpose::Workspace;
if ($purpose === OAuthPurpose::Identity) {
    return true;
}
return app(ModuleAccessGate::class)->allows($this->user(), app(TenantContext::class)->getTenantId(), 'collaboration_workspace', 'write');`
  - **Regole**:
    - `purpose`: `['sometimes', 'string', Rule::in(array_map(static fn(OAuthPurpose $purpose): string => $purpose->value, OAuthPurpose::cases()))]`
    - `code`: `[Rule::requiredIf(fn(): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:4096']`
    - `state`: `[Rule::requiredIf(fn(): bool => $this->routeIs('collaboration.workspace.oauth.callback')), 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IdentityResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_user_id`: `$this->external_user_id`
  - `external_email`: `$this->external_email`
  - `has_calendar_access`: `$this->token('refresh_token') !== null`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IntegrationResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_tenant_or_workspace_id`: `$this->external_tenant_or_workspace_id`
  - `external_workspace_name`: `$this->external_workspace_name`
  - `default_alerts_channel_id`: `$this->default_alerts_channel_id`
  - `bot_user_id`: `$this->bot_user_id`
  - `is_active`: `$this->is_active`
  - `has_credentials`: `!empty($this->encrypted_oauth_tokens_json)`
  - `connected_by_user_id`: `$this->connected_by_user_id`
  - `last_health_check_at`: `$this->last_health_check_at?->toIso8601String()`
  - `last_health_status`: `$this->last_health_status`
  - `last_health_error`: `$this->last_health_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenants->getTenantId()`, `$this->dictionary->message()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($request->purpose() === OAuthPurpose::Identity)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/status`

- **Route Name**: `collaboration.workspace.status`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\IntegrationController@status`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration_personal`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IntegrationResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_tenant_or_workspace_id`: `$this->external_tenant_or_workspace_id`
  - `external_workspace_name`: `$this->external_workspace_name`
  - `default_alerts_channel_id`: `$this->default_alerts_channel_id`
  - `bot_user_id`: `$this->bot_user_id`
  - `is_active`: `$this->is_active`
  - `has_credentials`: `!empty($this->encrypted_oauth_tokens_json)`
  - `connected_by_user_id`: `$this->connected_by_user_id`
  - `last_health_check_at`: `$this->last_health_check_at?->toIso8601String()`
  - `last_health_status`: `$this->last_health_status`
  - `last_health_error`: `$this->last_health_error`
  - `created_at`: `$this->created_at?->toIso8601String()`
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\IdentityResource`
  - `id`: `$this->id`
  - `platform_type`: `$this->platform_type->value`
  - `external_user_id`: `$this->external_user_id`
  - `external_email`: `$this->external_email`
  - `has_calendar_access`: `$this->token('refresh_token') !== null`
  - `verified_at`: `$this->verified_at?->toIso8601String()`
- **JsonResource**: `Modules\CollaborationWorkspace\Http\Resources\CalendarBindingResource`
  - `id`: `$this->id`
  - `user_id`: `$this->user_id`
  - `provider`: `$this->provider->value`
  - `external_calendar_id`: `$this->external_calendar_id`
  - `external_calendar_name`: `$this->external_calendar_name`
  - `sync_direction`: `$this->sync_direction->value`
  - `sync_crm_meetings`: `$this->sync_crm_meetings`
  - `sync_field_service_visits`: `$this->sync_field_service_visits`
  - `sync_approved_leaves`: `$this->sync_approved_leaves`
  - `sync_tax_deadlines`: `$this->sync_tax_deadlines`
  - `last_synced_at`: `$this->last_synced_at?->toIso8601String()`
  - `last_sync_error`: `$this->last_sync_error`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/collaboration/slack/events`

- **Route Name**: `collaboration.workspace.webhooks.slack.events`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@slackEvents`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\CollaborationWorkspace\Http\Middleware\VerifySlackSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($router->route((array) $request->json()->all()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/collaboration/slack/interactions`

- **Route Name**: `collaboration.workspace.webhooks.slack.interactions`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@slackInteractions`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\CollaborationWorkspace\Http\Middleware\VerifySlackSignature`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `payload` (default: `'{}'`)

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($router->route($payload, $request->ip(), $request->userAgent()) ?? new stdClass())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/webhooks/collaboration/teams/messages`

- **Route Name**: `collaboration.workspace.webhooks.teams`
- **Action**: `Modules\CollaborationWorkspace\Http\Controllers\WebhookController@teams`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:600,1`, `Modules\CollaborationWorkspace\Http\Middleware\VerifyTeamsBotToken`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **Inline Response**: `response()->json($result['body'] ?? new stdClass(), $result['status'])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

