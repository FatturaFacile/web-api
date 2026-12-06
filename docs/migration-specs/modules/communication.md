# Modulo: COMMUNICATION

Totale endpoint: **37**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/communication/assignees` | `communication.assignees` | `Modules\Communication\Http\Controllers\ConversationController@assignees` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/campaigns` | `communication.campaigns.index` | `Modules\Communication\Http\Controllers\CampaignController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/campaigns` | `communication.campaigns.store` | `Modules\Communication\Http\Controllers\CampaignController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/campaigns/{id}` | `communication.campaigns.show` | `Modules\Communication\Http\Controllers\CampaignController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `PUT` | `/api/v1/communication/campaigns/{id}` | `communication.campaigns.update` | `Modules\Communication\Http\Controllers\CampaignController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `DELETE` | `/api/v1/communication/campaigns/{id}` | `communication.campaigns.destroy` | `Modules\Communication\Http\Controllers\CampaignController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/campaigns/{id}/cancel` | `communication.campaigns.cancel` | `Modules\Communication\Http\Controllers\CampaignController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/campaigns/{id}/preview` | `communication.campaigns.preview` | `Modules\Communication\Http\Controllers\CampaignController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/campaigns/{id}/recipients` | `communication.campaigns.recipients` | `Modules\Communication\Http\Controllers\CampaignController@recipients` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/campaigns/{id}/schedule` | `communication.campaigns.schedule` | `Modules\Communication\Http\Controllers\CampaignController@schedule` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/campaigns/{id}/send` | `communication.campaigns.send` | `Modules\Communication\Http\Controllers\CampaignController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/channels` | `communication.channels.index` | `Modules\Communication\Http\Controllers\CommunicationController@channels` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `PUT` | `/api/v1/communication/channels/{channel}` | `communication.channels.update` | `Modules\Communication\Http\Controllers\CommunicationController@updateChannel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `POST` | `/api/v1/communication/channels/{channel}/test` | `communication.channels.test` | `Modules\Communication\Http\Controllers\MessageController@testChannel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations` |
| `GET|HEAD` | `/api/v1/communication/contacts/{id}/preferences` | `communication.contacts.preferences.show` | `Modules\Communication\Http\Controllers\ContactPreferenceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `PUT` | `/api/v1/communication/contacts/{id}/preferences` | `communication.contacts.preferences.update` | `Modules\Communication\Http\Controllers\ContactPreferenceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/conversations` | `communication.conversations.index` | `Modules\Communication\Http\Controllers\ConversationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/conversations/inbound` | `communication.conversations.inbound` | `Modules\Communication\Http\Controllers\ConversationController@receive` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/conversations/{id}` | `communication.conversations.show` | `Modules\Communication\Http\Controllers\ConversationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/conversations/{id}/assign` | `communication.conversations.assign` | `Modules\Communication\Http\Controllers\ConversationController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/conversations/{id}/read` | `communication.conversations.read` | `Modules\Communication\Http\Controllers\ConversationController@read` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/conversations/{id}/reply` | `communication.conversations.reply` | `Modules\Communication\Http\Controllers\ConversationController@reply` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/conversations/{id}/status` | `communication.conversations.status` | `Modules\Communication\Http\Controllers\ConversationController@changeStatus` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/deliveries` | `communication.deliveries` | `Modules\Communication\Http\Controllers\CommunicationController@deliveries` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/deliveries/{id}` | `communication.deliveries.show` | `Modules\Communication\Http\Controllers\CommunicationController@showDelivery` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/documents/send` | `communication.documents.send` | `Modules\Communication\Http\Controllers\CommunicationController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/messages/send` | `communication.messages.send` | `Modules\Communication\Http\Controllers\MessageController@send` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/templates` | `communication.templates.index` | `Modules\Communication\Http\Controllers\TemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/templates` | `communication.templates.store` | `Modules\Communication\Http\Controllers\TemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/templates/letter-pdf` | `communication.templates.letter-pdf` | `Modules\Communication\Http\Controllers\TemplatePreviewController@letterPdf` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/templates/live-preview` | `communication.templates.live-preview` | `Modules\Communication\Http\Controllers\TemplatePreviewController@livePreview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/templates/placeholders` | `communication.templates.placeholders` | `Modules\Communication\Http\Controllers\TemplatePreviewController@placeholders` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `GET|HEAD` | `/api/v1/communication/templates/{id}` | `communication.templates.show` | `Modules\Communication\Http\Controllers\TemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `PUT` | `/api/v1/communication/templates/{id}` | `communication.templates.update` | `Modules\Communication\Http\Controllers\TemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `DELETE` | `/api/v1/communication/templates/{id}` | `communication.templates.destroy` | `Modules\Communication\Http\Controllers\TemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/communication/templates/{id}/preview` | `communication.templates.preview` | `Modules\Communication\Http\Controllers\TemplateController@preview` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication` |
| `POST` | `/api/v1/webhooks/communication/email/{channel}` | `webhooks.communication.email` | `Modules\Communication\Http\Controllers\InboundEmailWebhookController` | `api, Illuminate\Routing\Middleware\ThrottleRequests:120,1` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/communication/assignees`

- **Route Name**: `communication.assignees`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@assignees`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $members->map(static fn(User $user): array => ['id' => (string) $user->id, 'name' => (string) $user->name])->values()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CommunicationConversation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/campaigns`

- **Route Name**: `communication.campaigns.index`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CommunicationCampaign::Statuses)]`
  - `channel`: `['nullable', 'string', 'max:20']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CommunicationCampaign::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/campaigns`

- **Route Name**: `communication.campaigns.store`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\CampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:160'], 'channel' => ['required', Rule::in(ContactChannelPreference::Channels)], 'purpose' => ['sometimes', Rule::in(CommunicationCampaign::Purposes)], 'segment_id' => ['nullable', 'uuid', Rule::exists('crm_segments', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')], 'subject' => ['nullable', 'string', 'max:255'], 'body' => ['required', 'string', 'max:50000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CommunicationCampaign::class`
- **Service / Action Calls**: `$this->campaigns->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/campaigns/{id}`

- **Route Name**: `communication.campaigns.show`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $campaign`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/communication/campaigns/{id}`

- **Route Name**: `communication.campaigns.update`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\CampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `__raw__`: `$rules = ['name' => ['required', 'string', 'max:160'], 'channel' => ['required', Rule::in(ContactChannelPreference::Channels)], 'purpose' => ['sometimes', Rule::in(CommunicationCampaign::Purposes)], 'segment_id' => ['nullable', 'uuid', Rule::exists('crm_segments', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->whereNull('deleted_at')], 'subject' => ['nullable', 'string', 'max:255'], 'body' => ['required', 'string', 'max:50000']];
return $this->isMethod('PUT') ? array_map(static fn(array $rule): array => ['sometimes', ...$rule], $rules) : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $campaign`
- **Service / Action Calls**: `$this->campaigns->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/communication/campaigns/{id}`

- **Route Name**: `communication.campaigns.destroy`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $campaign`
- **Service / Action Calls**: `$this->campaigns->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/communication/campaigns/{id}/cancel`

- **Route Name**: `communication.campaigns.cancel`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $campaign`
- **Service / Action Calls**: `$this->campaigns->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/campaigns/{id}/preview`

- **Route Name**: `communication.campaigns.preview`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->campaigns->preview($campaign)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $campaign`
- **Service / Action Calls**: `$this->campaigns->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/campaigns/{id}/recipients`

- **Route Name**: `communication.campaigns.recipients`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@recipients`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CampaignRecipient::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignRecipientResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `lead_id`: `$this->lead_id`
  - `address`: `$this->address`
  - `status`: `$this->status`
  - `suppression_reason`: `$this->suppression_reason`
  - `delivery_log_id`: `$this->delivery_log_id`
  - `error`: `$this->error`
  - `sent_at`: `$this->sent_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $campaign`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/campaigns/{id}/schedule`

- **Route Name**: `communication.campaigns.schedule`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@schedule`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\ScheduleCampaignRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `scheduled_at`: `['required', 'date', 'after:now']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $campaign`
- **Service / Action Calls**: `$this->campaigns->schedule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/campaigns/{id}/send`

- **Route Name**: `communication.campaigns.send`
- **Action**: `Modules\Communication\Http\Controllers\CampaignController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Communication\Http\Resources\CampaignResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `channel`: `$this->channel`
  - `purpose`: `$this->purpose`
  - `segment_id`: `$this->segment_id`
  - `subject`: `$this->subject`
  - `body`: `$this->body`
  - `status`: `$this->status`
  - `scheduled_at`: `$this->scheduled_at?->toIso8601String()`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `recipients_count`: `$this->recipients_count`
  - `sent_count`: `$this->sent_count`
  - `failed_count`: `$this->failed_count`
  - `suppressed_count`: `$this->suppressed_count`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $campaign`
- **Service / Action Calls**: `$this->campaigns->sendNow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/channels`

- **Route Name**: `communication.channels.index`
- **Action**: `Modules\Communication\Http\Controllers\CommunicationController@channels`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(CommunicationChannel::query()->get()->map(static fn(CommunicationChannel $channel): array => $configurator->present($channel))->all(), 'Channels retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/communication/channels/{channel}`

- **Route Name**: `communication.channels.update`
- **Action**: `Modules\Communication\Http\Controllers\CommunicationController@updateChannel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `channel`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\UpdateChannelRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `driver`: `['required', Rule::in(array_keys(DocumentSender::driversOf((string) $this->route('channel'))))]`
    - `is_enabled`: `['nullable', 'boolean']`
    - `credentials`: `['nullable', 'array']`
    - `credentials.*`: `['nullable', new ScalarText(500)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($configurator->present($settings), 'Channel saved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/channels/{channel}/test`

- **Route Name**: `communication.channels.test`
- **Action**: `Modules\Communication\Http\Controllers\MessageController@testChannel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:integrations`

#### Parametri di Route e Query String
- **Route Params**: `channel`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `recipient`: `['required', ...RecipientRules::for($channel)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->settings()`, `$this->dispatcher->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($settings === null && $channel !== 'email')`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/contacts/{id}/preferences`

- **Route Name**: `communication.contacts.preferences.show`
- **Action**: `Modules\Communication\Http\Controllers\ContactPreferenceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->preferences->overview($this->tenantId(), (string) $contact->id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ContactChannelPreference::class`
- **Service / Action Calls**: `$this->preferences->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/communication/contacts/{id}/preferences`

- **Route Name**: `communication.contacts.preferences.update`
- **Action**: `Modules\Communication\Http\Controllers\ContactPreferenceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\ContactPreferenceRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::in(ContactChannelPreference::Channels)]`
    - `is_opted_out`: `['required', 'boolean']`
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $this->preferences->overview($this->tenantId(), (string) $contact->id)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ContactChannelPreference::class`
- **Service / Action Calls**: `$this->preferences->set()`, `$this->preferences->overview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/conversations`

- **Route Name**: `communication.conversations.index`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).
- **Query/Input Estratti**:
  - `unread`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(CommunicationConversation::Statuses)]`
  - `channel`: `['nullable', Rule::in(ContactChannelPreference::Channels)]`
  - `assigned_to`: `['nullable', 'string']`
  - `unread`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `counterparty_address`: `$this->counterparty_address`
  - `counterparty_name`: `$this->counterparty_name`
  - `contact_id`: `$this->contact_id`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `assigned_to`: `$this->assigned_to`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `unread_count`: `$this->unread_count`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `messages`: `ConversationMessageResource::collection($this->whenLoaded('messages'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Communication\Http\Resources\ConversationMessageResource`**:
    - `id`: `$this->id`
    - `conversation_id`: `$this->conversation_id`
    - `direction`: `$this->direction`
    - `channel`: `$this->channel`
    - `sender_address`: `$this->sender_address`
    - `sender_user_id`: `$this->sender_user_id`
    - `body`: `$this->body`
    - `delivery_log_id`: `$this->delivery_log_id`
    - `delivery_status`: `$this->delivery_status`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CommunicationConversation::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/conversations/inbound`

- **Route Name**: `communication.conversations.inbound`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@receive`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\InboundMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::in(ContactChannelPreference::Channels)]`
    - `address`: `['required', 'string', 'max:190']`
    - `name`: `['nullable', 'string', 'max:160']`
    - `subject`: `['nullable', 'string', 'max:255']`
    - `body`: `['required', 'string', 'max:20000']`
    - `received_at`: `['nullable', 'date']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationMessageResource`
  - `id`: `$this->id`
  - `conversation_id`: `$this->conversation_id`
  - `direction`: `$this->direction`
  - `channel`: `$this->channel`
  - `sender_address`: `$this->sender_address`
  - `sender_user_id`: `$this->sender_user_id`
  - `body`: `$this->body`
  - `delivery_log_id`: `$this->delivery_log_id`
  - `delivery_status`: `$this->delivery_status`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CommunicationConversation::class`
- **Service / Action Calls**: `$this->inbox->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/conversations/{id}`

- **Route Name**: `communication.conversations.show`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `counterparty_address`: `$this->counterparty_address`
  - `counterparty_name`: `$this->counterparty_name`
  - `contact_id`: `$this->contact_id`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `assigned_to`: `$this->assigned_to`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `unread_count`: `$this->unread_count`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `messages`: `ConversationMessageResource::collection($this->whenLoaded('messages'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Communication\Http\Resources\ConversationMessageResource`**:
    - `id`: `$this->id`
    - `conversation_id`: `$this->conversation_id`
    - `direction`: `$this->direction`
    - `channel`: `$this->channel`
    - `sender_address`: `$this->sender_address`
    - `sender_user_id`: `$this->sender_user_id`
    - `body`: `$this->body`
    - `delivery_log_id`: `$this->delivery_log_id`
    - `delivery_status`: `$this->delivery_status`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $conversation`
- **Eager Loading (`with`/`load`)**: `['messages' => static fn($query) => $query->orderBy('occurred_at')]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/conversations/{id}/assign`

- **Route Name**: `communication.conversations.assign`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\AssignConversationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `user_id`: `['present', 'nullable', 'uuid', Rule::exists('tenant_user', 'user_id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `counterparty_address`: `$this->counterparty_address`
  - `counterparty_name`: `$this->counterparty_name`
  - `contact_id`: `$this->contact_id`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `assigned_to`: `$this->assigned_to`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `unread_count`: `$this->unread_count`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `messages`: `ConversationMessageResource::collection($this->whenLoaded('messages'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Communication\Http\Resources\ConversationMessageResource`**:
    - `id`: `$this->id`
    - `conversation_id`: `$this->conversation_id`
    - `direction`: `$this->direction`
    - `channel`: `$this->channel`
    - `sender_address`: `$this->sender_address`
    - `sender_user_id`: `$this->sender_user_id`
    - `body`: `$this->body`
    - `delivery_log_id`: `$this->delivery_log_id`
    - `delivery_status`: `$this->delivery_status`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $conversation`
- **Service / Action Calls**: `$this->inbox->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/conversations/{id}/read`

- **Route Name**: `communication.conversations.read`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@read`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `counterparty_address`: `$this->counterparty_address`
  - `counterparty_name`: `$this->counterparty_name`
  - `contact_id`: `$this->contact_id`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `assigned_to`: `$this->assigned_to`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `unread_count`: `$this->unread_count`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `messages`: `ConversationMessageResource::collection($this->whenLoaded('messages'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Communication\Http\Resources\ConversationMessageResource`**:
    - `id`: `$this->id`
    - `conversation_id`: `$this->conversation_id`
    - `direction`: `$this->direction`
    - `channel`: `$this->channel`
    - `sender_address`: `$this->sender_address`
    - `sender_user_id`: `$this->sender_user_id`
    - `body`: `$this->body`
    - `delivery_log_id`: `$this->delivery_log_id`
    - `delivery_status`: `$this->delivery_status`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $conversation`
- **Service / Action Calls**: `$this->inbox->markRead()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/conversations/{id}/reply`

- **Route Name**: `communication.conversations.reply`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@reply`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\ReplyConversationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `body`: `['required', 'string', 'max:20000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationMessageResource`
  - `id`: `$this->id`
  - `conversation_id`: `$this->conversation_id`
  - `direction`: `$this->direction`
  - `channel`: `$this->channel`
  - `sender_address`: `$this->sender_address`
  - `sender_user_id`: `$this->sender_user_id`
  - `body`: `$this->body`
  - `delivery_log_id`: `$this->delivery_log_id`
  - `delivery_status`: `$this->delivery_status`
  - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $conversation`
- **Service / Action Calls**: `$this->inbox->reply()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/communication/conversations/{id}/status`

- **Route Name**: `communication.conversations.status`
- **Action**: `Modules\Communication\Http\Controllers\ConversationController@changeStatus`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\ChangeConversationStatusRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `status`: `['required', Rule::in(CommunicationConversation::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Communication\Http\Resources\ConversationResource`
  - `id`: `$this->id`
  - `channel`: `$this->channel`
  - `counterparty_address`: `$this->counterparty_address`
  - `counterparty_name`: `$this->counterparty_name`
  - `contact_id`: `$this->contact_id`
  - `subject`: `$this->subject`
  - `status`: `$this->status`
  - `assigned_to`: `$this->assigned_to`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `unread_count`: `$this->unread_count`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `messages`: `ConversationMessageResource::collection($this->whenLoaded('messages'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - **Nested Resource `Modules\Communication\Http\Resources\ConversationMessageResource`**:
    - `id`: `$this->id`
    - `conversation_id`: `$this->conversation_id`
    - `direction`: `$this->direction`
    - `channel`: `$this->channel`
    - `sender_address`: `$this->sender_address`
    - `sender_user_id`: `$this->sender_user_id`
    - `body`: `$this->body`
    - `delivery_log_id`: `$this->delivery_log_id`
    - `delivery_status`: `$this->delivery_status`
    - `occurred_at`: `$this->occurred_at->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $conversation`
- **Service / Action Calls**: `$this->inbox->changeStatus()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/deliveries`

- **Route Name**: `communication.deliveries`
- **Action**: `Modules\Communication\Http\Controllers\CommunicationController@deliveries`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `document_id`: `['nullable', 'uuid']`
  - `channel`: `['nullable', 'in:email,whatsapp,telegram,sms']`
  - `status`: `['nullable', 'in:sent,simulated,failed']`
  - `message_type`: `['nullable', 'in:document,message']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `per_page`: `['nullable', 'integer', 'min:1', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($logs->items(), 'Deliveries retrieved', meta: ['total' => $logs->total(), 'current_page' => $logs->currentPage(), 'last_page' => $logs->lastPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/deliveries/{id}`

- **Route Name**: `communication.deliveries.show`
- **Action**: `Modules\Communication\Http\Controllers\CommunicationController@showDelivery`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(DeliveryLog::query()->findOrFail($id), 'Delivery retrieved')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/documents/send`

- **Route Name**: `communication.documents.send`
- **Action**: `Modules\Communication\Http\Controllers\CommunicationController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\SendDocumentRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `document_type`: `['required', 'in:invoice,quote']`
    - `document_id`: `['required', 'uuid']`
    - `channel`: `['required', Rule::in(RecipientRules::Channels)]`
    - `recipient`: `['nullable', ...RecipientRules::for($this->input('channel'))]`
    - `message`: `['nullable', 'string', 'max:1000']`
    - `locale`: `['nullable', 'regex:/^[a-z]{2}(_[A-Z]{2})?$/']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `response()->json(['success' => false, 'message' => $log->error, 'data' => $log], Response::HTTP_BAD_GATEWAY) : $this->successResponse($log, 'Delivery logged', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/messages/send`

- **Route Name**: `communication.messages.send`
- **Action**: `Modules\Communication\Http\Controllers\MessageController@send`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\SendMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `channel`: `['required', Rule::in(RecipientRules::Channels)]`
    - `recipient`: `['required', ...RecipientRules::for($this->input('channel'))]`
    - `template_code`: `['required', 'string', 'regex:/^[a-z][a-z0-9_.]{1,99}$/']`
    - `locale`: `['nullable', 'regex:/^[a-z]{2}(_[A-Z]{2})?$/']`
    - `variables`: `['nullable', 'array', 'max:50']`
    - `variables.*`: `['nullable', new ScalarText(1000)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->dispatcher->settings()`, `$this->renderer->resolve()`, `$this->renderer->render()`, `$this->dispatcher->dispatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/templates`

- **Route Name**: `communication.templates.index`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)
  - `code`
  - `channel`
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($templates->getCollection()->map(fn(CommunicationTemplate $template): array => $this->present($template))->all(), 'Templates retrieved', meta: ['total' => $templates->total(), 'current_page' => $templates->currentPage(), 'last_page' => $templates->lastPage(), 'per_page' => $templates->perPage()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/templates`

- **Route Name**: `communication.templates.store`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `is_active` (default: `true`)

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'regex:/^[a-z][a-z0-9_.]{1,99}$/']`
    - `channel`: `['required', Rule::in(RecipientRules::Channels), Rule::unique('communication_templates')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('code', $this->input('code'))->where('locale', $this->input('locale'))->ignore($this->route('id'))]`
    - `locale`: `['required', 'regex:/^[a-z]{2}(_[A-Z]{2})?$/']`
    - `subject`: `[$this->input('channel') === 'email' ? 'required' : 'nullable', 'string', 'max:255', 'regex:/^[^\r\n]*$/']`
    - `body`: `['required', 'string', "max:{$bodyLimit}"]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse($this->present($template), 'Template created', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/templates/letter-pdf`

- **Route Name**: `communication.templates.letter-pdf`
- **Action**: `Modules\Communication\Http\Controllers\TemplatePreviewController@letterPdf`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\PreviewTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['nullable', 'uuid', Rule::exists('communication_templates', 'id')->where('tenant_id', $tenantId)]`
    - `subject`: `['nullable', 'string', 'max:255', 'regex:/^[^\r\n]*$/']`
    - `body`: `['required_without:template_id', 'nullable', 'string', 'max:20000']`
    - `document_type`: `['nullable', 'required_with:document_id', Rule::in(['invoice', 'quote'])]`
    - `document_id`: `['nullable', 'uuid']`
    - `variables`: `['nullable', 'array', 'max:50']`
    - `variables.*`: `['nullable', new ScalarText(1000)]`

#### Response Schema (Status: 200, 401, 403, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rendering->letter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/templates/live-preview`

- **Route Name**: `communication.templates.live-preview`
- **Action**: `Modules\Communication\Http\Controllers\TemplatePreviewController@livePreview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\PreviewTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `template_id`: `['nullable', 'uuid', Rule::exists('communication_templates', 'id')->where('tenant_id', $tenantId)]`
    - `subject`: `['nullable', 'string', 'max:255', 'regex:/^[^\r\n]*$/']`
    - `body`: `['required_without:template_id', 'nullable', 'string', 'max:20000']`
    - `document_type`: `['nullable', 'required_with:document_id', Rule::in(['invoice', 'quote'])]`
    - `document_id`: `['nullable', 'uuid']`
    - `variables`: `['nullable', 'array', 'max:50']`
    - `variables.*`: `['nullable', new ScalarText(1000)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->rendering->preview($request->validated()), 'Template rendered')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->rendering->preview()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/templates/placeholders`

- **Route Name**: `communication.templates.placeholders`
- **Action**: `Modules\Communication\Http\Controllers\TemplatePreviewController@placeholders`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(fn(array $entry): array => [...$entry, 'description' => __("communication_placeholders.{$entry['name']}")], $this->placeholders->catalogue()), 'Placeholders listed')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->placeholders->catalogue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/communication/templates/{id}`

- **Route Name**: `communication.templates.show`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse($this->present(CommunicationTemplate::query()->findOrFail($id)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/communication/templates/{id}`

- **Route Name**: `communication.templates.update`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Communication\Http\Requests\SaveTemplateRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `code`: `['required', 'string', 'regex:/^[a-z][a-z0-9_.]{1,99}$/']`
    - `channel`: `['required', Rule::in(RecipientRules::Channels), Rule::unique('communication_templates')->where('tenant_id', app(TenantContext::class)->getTenantId())->where('code', $this->input('code'))->where('locale', $this->input('locale'))->ignore($this->route('id'))]`
    - `locale`: `['required', 'regex:/^[a-z]{2}(_[A-Z]{2})?$/']`
    - `subject`: `[$this->input('channel') === 'email' ? 'required' : 'nullable', 'string', 'max:255', 'regex:/^[^\r\n]*$/']`
    - `body`: `['required', 'string', "max:{$bodyLimit}"]`
    - `is_active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->present($template), 'Template updated')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/communication/templates/{id}`

- **Route Name**: `communication.templates.destroy`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Template deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/communication/templates/{id}/preview`

- **Route Name**: `communication.templates.preview`
- **Action**: `Modules\Communication\Http\Controllers\TemplateController@preview`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:communication`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `variables`: `['nullable', 'array', 'max:50']`
  - `variables.*`: `['nullable', new ScalarText(1000)]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `successResponse($this->renderer->render(CommunicationTemplate::query()->findOrFail($id), $data['variables'] ?? []), 'Template rendered')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->renderer->render()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/webhooks/communication/email/{channel}`

- **Route Name**: `webhooks.communication.email`
- **Action**: `Modules\Communication\Http\Controllers\InboundEmailWebhookController`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:120,1`

#### Parametri di Route e Query String
- **Route Params**: `channel`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['required', 'email:rfc', 'max:190']`
  - `from_name`: `['nullable', 'string', 'max:160']`
  - `subject`: `['nullable', 'string', 'max:255']`
  - `text`: `['required', 'string', 'max:20000']`
  - `received_at`: `['nullable', 'date']`

#### Response Schema (Status: 200, 201, 404, 422)
- **Inline Response**: `response()->json(['message' => __('communication_errors.webhook.unknown_channel')], Response::HTTP_NOT_FOUND)`
- **Inline Response**: `response()->json(['message' => __('communication_errors.webhook.invalid_signature')], Response::HTTP_UNAUTHORIZED)`
- **Inline Response**: `response()->json(['data' => ['id' => $message->id, 'conversation_id' => $message->conversation_id]], Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->runWithTenant()`, `$this->inbox->receive()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($settings === null || $secret === '')`
  - Branch: `if (!ctype_digit($timestamp) || abs(time() - (int) $timestamp) > self::ToleranceSeconds || !hash_equals($expected, strtolower((string) $request->header('X-Signature', ''))))`
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

