# Modulo: COPILOT

Totale endpoint: **9**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/copilot/actions/{messageId}/confirm` | `copilot.actions.confirm` | `Modules\Copilot\Http\Controllers\CopilotActionController@confirm` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `POST` | `/api/v1/copilot/actions/{messageId}/reject` | `copilot.actions.reject` | `Modules\Copilot\Http\Controllers\CopilotActionController@reject` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `GET|HEAD` | `/api/v1/copilot/audit-logs` | `copilot.audit-logs` | `Modules\Copilot\Http\Controllers\CopilotAdminController@auditLogs` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `GET|HEAD` | `/api/v1/copilot/conversations` | `copilot.conversations.index` | `Modules\Copilot\Http\Controllers\CopilotConversationController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `POST` | `/api/v1/copilot/conversations` | `copilot.conversations.store` | `Modules\Copilot\Http\Controllers\CopilotConversationController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `GET|HEAD` | `/api/v1/copilot/conversations/{id}` | `copilot.conversations.show` | `Modules\Copilot\Http\Controllers\CopilotConversationController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `DELETE` | `/api/v1/copilot/conversations/{id}` | `copilot.conversations.destroy` | `Modules\Copilot\Http\Controllers\CopilotConversationController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `POST` | `/api/v1/copilot/conversations/{id}/messages` | `copilot.messages.store` | `Modules\Copilot\Http\Controllers\CopilotMessageController@store` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |
| `POST` | `/api/v1/copilot/knowledge` | `copilot.knowledge.index` | `Modules\Copilot\Http\Controllers\CopilotAdminController@indexKnowledge` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/copilot/actions/{messageId}/confirm`

- **Route Name**: `copilot.actions.confirm`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotActionController@confirm`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: `messageId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\ConfirmCopilotActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `overrides`: `['nullable', 'array', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotMessageResource`
  - `id`: `(string) $this->id`
  - `conversation_id`: `(string) $this->conversation_id`
  - `role`: `$this->role->value`
  - `content_markdown`: `$this->content_markdown`
  - `citations`: `$this->citations_json ?? []`
  - `visualization`: `$this->visualization_json`
  - `proposed_action`: `$this->proposed_action_json`
  - `action_status`: `$this->action_status?->value`
  - `token_usage`: `$this->token_usage_json`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($message->action_status === ActionStatus::Failed)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/copilot/actions/{messageId}/reject`

- **Route Name**: `copilot.actions.reject`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotActionController@reject`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: `messageId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\RejectCopilotActionRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotMessageResource`
  - `id`: `(string) $this->id`
  - `conversation_id`: `(string) $this->conversation_id`
  - `role`: `$this->role->value`
  - `content_markdown`: `$this->content_markdown`
  - `citations`: `$this->citations_json ?? []`
  - `visualization`: `$this->visualization_json`
  - `proposed_action`: `$this->proposed_action_json`
  - `action_status`: `$this->action_status?->value`
  - `token_usage`: `$this->token_usage_json`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/copilot/audit-logs`

- **Route Name**: `copilot.audit-logs`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotAdminController@auditLogs`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\ListCopilotAuditLogRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `action`: `['nullable', 'string', 'in:prompt,action_proposed,action_confirmed,action_executed,action_failed,action_rejected']`
    - `user_id`: `['nullable', 'uuid']`
    - `from`: `['nullable', 'date_format:Y-m-d']`
    - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
    - `per_page`: `['nullable', 'integer', 'min:5', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotAuditLogResource`
  - `id`: `(string) $this->id`
  - `action`: `$this->action`
  - `actor_user_id`: `$this->actor_user_id`
  - `resource_type`: `$this->resource_type`
  - `resource_id`: `$this->resource_id`
  - `details`: `$this->payload_after`
  - `event_timestamp`: `$this->event_timestamp->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/copilot/conversations`

- **Route Name**: `copilot.conversations.index`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotConversationController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotConversationResource`
  - `id`: `(string) $this->id`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `context_route`: `$this->context_route`
  - `context_entity_type`: `$this->context_entity_type`
  - `context_entity_id`: `$this->context_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `messages`: `CopilotMessageResource::collection($this->whenLoaded('messages'))`
  - **Nested Resource `Modules\Copilot\Http\Resources\CopilotMessageResource`**:
    - `id`: `(string) $this->id`
    - `conversation_id`: `(string) $this->conversation_id`
    - `role`: `$this->role->value`
    - `content_markdown`: `$this->content_markdown`
    - `citations`: `$this->citations_json ?? []`
    - `visualization`: `$this->visualization_json`
    - `proposed_action`: `$this->proposed_action_json`
    - `action_status`: `$this->action_status?->value`
    - `token_usage`: `$this->token_usage_json`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/copilot/conversations`

- **Route Name**: `copilot.conversations.store`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotConversationController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\CreateCopilotConversationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `title`: `['nullable', 'string', 'max:160']`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en,it-CH,de-CH,fr-CH,it-IT']`
    - `context_route`: `['nullable', 'string', 'max:255']`
    - `context_entity_type`: `['nullable', 'string', 'max:80']`
    - `context_entity_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotConversationResource`
  - `id`: `(string) $this->id`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `context_route`: `$this->context_route`
  - `context_entity_type`: `$this->context_entity_type`
  - `context_entity_id`: `$this->context_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `messages`: `CopilotMessageResource::collection($this->whenLoaded('messages'))`
  - **Nested Resource `Modules\Copilot\Http\Resources\CopilotMessageResource`**:
    - `id`: `(string) $this->id`
    - `conversation_id`: `(string) $this->conversation_id`
    - `role`: `$this->role->value`
    - `content_markdown`: `$this->content_markdown`
    - `citations`: `$this->citations_json ?? []`
    - `visualization`: `$this->visualization_json`
    - `proposed_action`: `$this->proposed_action_json`
    - `action_status`: `$this->action_status?->value`
    - `token_usage`: `$this->token_usage_json`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/copilot/conversations/{id}`

- **Route Name**: `copilot.conversations.show`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotConversationController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotConversationResource`
  - `id`: `(string) $this->id`
  - `title`: `$this->title`
  - `locale`: `$this->locale`
  - `context_route`: `$this->context_route`
  - `context_entity_type`: `$this->context_entity_type`
  - `context_entity_id`: `$this->context_entity_id`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - `messages`: `CopilotMessageResource::collection($this->whenLoaded('messages'))`
  - **Nested Resource `Modules\Copilot\Http\Resources\CopilotMessageResource`**:
    - `id`: `(string) $this->id`
    - `conversation_id`: `(string) $this->conversation_id`
    - `role`: `$this->role->value`
    - `content_markdown`: `$this->content_markdown`
    - `citations`: `$this->citations_json ?? []`
    - `visualization`: `$this->visualization_json`
    - `proposed_action`: `$this->proposed_action_json`
    - `action_status`: `$this->action_status?->value`
    - `token_usage`: `$this->token_usage_json`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['messages' => static fn($query) => $query->whereIn('role', [MessageRole::User->value, MessageRole::Assistant->value]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/copilot/conversations/{id}`

- **Route Name**: `copilot.conversations.destroy`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotConversationController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, 'Conversation deleted')`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/copilot/conversations/{id}/messages`

- **Route Name**: `copilot.messages.store`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotMessageController@store`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\SendCopilotMessageRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `prompt`: `['required', 'string', 'max:' . (int) config('copilot.limits.max_prompt_chars', 4000)]`
    - `locale`: `['nullable', 'string', 'in:it,de,fr,en,it-CH,de-CH,fr-CH,it-IT']`
    - `context`: `['nullable', 'array']`
    - `context.route`: `['nullable', 'string', 'max:255']`
    - `context.entity_type`: `['nullable', 'string', 'max:80']`
    - `context.entity_id`: `['nullable', 'string', 'max:64']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Copilot\Http\Resources\CopilotMessageResource`
  - `id`: `(string) $this->id`
  - `conversation_id`: `(string) $this->conversation_id`
  - `role`: `$this->role->value`
  - `content_markdown`: `$this->content_markdown`
  - `citations`: `$this->citations_json ?? []`
  - `visualization`: `$this->visualization_json`
  - `proposed_action`: `$this->proposed_action_json`
  - `action_status`: `$this->action_status?->value`
  - `token_usage`: `$this->token_usage_json`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`, `$this->command->assertCanRun()`, `$this->command->execute()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($this->wantsStream($request))`
  - Branch: `catch (ExternalAiNotAllowedException)`
  - Branch: `catch (CopilotProviderException)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/copilot/knowledge`

- **Route Name**: `copilot.knowledge.index`
- **Action**: `Modules\Copilot\Http\Controllers\CopilotAdminController@indexKnowledge`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:copilot`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Copilot\Http\Requests\IndexCopilotKnowledgeRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `documents`: `['required', 'array', 'min:1', 'max:50']`
    - `documents.*.title`: `['required', 'string', 'max:200']`
    - `documents.*.section_ref`: `['nullable', 'string', 'max:120']`
    - `documents.*.content`: `['required', 'string', 'max:200000']`
    - `documents.*.jurisdiction`: `['required', 'in:CH,IT,GLOBAL']`
    - `documents.*.locale`: `['required', 'in:it,de,fr,en']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **Inline Response**: `successResponse(['chunks' => $chunks], 'Knowledge indexed', Response::HTTP_CREATED)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

