# Modulo: ASSISTANT

Totale endpoint: **7**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/assistant/ask` | `assistant.ask` | `Modules\Assistant\Http\Controllers\AssistantController@ask` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `GET|HEAD` | `/api/v1/assistant/catalogue` | `assistant.catalogue` | `Modules\Assistant\Http\Controllers\AssistantController@catalogue` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `GET|HEAD` | `/api/v1/assistant/logs` | `assistant.logs` | `Modules\Assistant\Http\Controllers\AssistantController@logs` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `POST` | `/api/v1/assistant/logs/{id}/feedback` | `assistant.logs.feedback` | `Modules\Assistant\Http\Controllers\AssistantThreadController@feedback` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `GET|HEAD` | `/api/v1/assistant/threads` | `assistant.threads.index` | `Modules\Assistant\Http\Controllers\AssistantThreadController@index` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `GET|HEAD` | `/api/v1/assistant/threads/{id}` | `assistant.threads.show` | `Modules\Assistant\Http\Controllers\AssistantThreadController@show` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |
| `DELETE` | `/api/v1/assistant/threads/{id}` | `assistant.threads.destroy` | `Modules\Assistant\Http\Controllers\AssistantThreadController@destroy` | `api, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/assistant/ask`

- **Route Name**: `assistant.ask`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantController@ask`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Assistant\Http\Requests\AskAssistantRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `question`: `['required', 'string', 'max:500']`
    - `thread_id`: `['nullable', 'uuid', Rule::exists('assistant_threads', 'id')->where('tenant_id', (string) app(TenantContext::class)->getTenantId())->where('user_id', (string) $this->user()?->id)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->assistant->ask($request->user(), (string) $this->tenantContext->getTenantId(), $request->validated('question'), $request->validated('thread_id')))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->assistant->ask()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/assistant/catalogue`

- **Route Name**: `assistant.catalogue`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantController@catalogue`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse(array_map(static fn(CatalogueQuery $query): array => ['key' => $query->key(), 'description' => $query->description(), 'parameters' => (object) $query->parameters()], $queries))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->assistant->availableTo()`, `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/assistant/logs`

- **Route Name**: `assistant.logs`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantController@logs`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `per_page` (default: `25`)

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `outcome`: `['nullable', Rule::enum(AnswerOutcome::class)]`
  - `user_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Assistant\Http\Resources\AssistantLogResource`
  - `id`: `(string) $this->id`
  - `user_id`: `(string) $this->user_id`
  - `role`: `$this->role`
  - `question`: `$this->question`
  - `resolver`: `$this->resolver`
  - `query_key`: `$this->query_key`
  - `parameters`: `(object) ($this->parameters ?? [])`
  - `outcome`: `$this->outcome`
  - `row_count`: `(int) $this->row_count`
  - `thread_id`: `$this->thread_id`
  - `feedback`: `$this->feedback`
  - `feedback_comment`: `$this->feedback_comment`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->tenantContext->getTenantId()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!in_array($role, ['owner', 'admin'], true))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/assistant/logs/{id}/feedback`

- **Route Name**: `assistant.logs.feedback`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantThreadController@feedback`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Assistant\Http\Requests\AssistantFeedbackRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `rating`: `['required', 'string', Rule::in(AssistantQuestionLog::Ratings)]`
    - `comment`: `['nullable', 'string', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Assistant\Http\Resources\AssistantLogResource`
  - `id`: `(string) $this->id`
  - `user_id`: `(string) $this->user_id`
  - `role`: `$this->role`
  - `question`: `$this->question`
  - `resolver`: `$this->resolver`
  - `query_key`: `$this->query_key`
  - `parameters`: `(object) ($this->parameters ?? [])`
  - `outcome`: `$this->outcome`
  - `row_count`: `(int) $this->row_count`
  - `thread_id`: `$this->thread_id`
  - `feedback`: `$this->feedback`
  - `feedback_comment`: `$this->feedback_comment`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/assistant/threads`

- **Route Name**: `assistant.threads.index`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantThreadController@index`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Assistant\Http\Resources\AssistantThreadResource`
  - `id`: `(string) $this->id`
  - `title`: `$this->title`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `messages`: `AssistantLogResource::collection($this->whenLoaded('messages'))`
  - **Nested Resource `Modules\Assistant\Http\Resources\AssistantLogResource`**:
    - `id`: `(string) $this->id`
    - `user_id`: `(string) $this->user_id`
    - `role`: `$this->role`
    - `question`: `$this->question`
    - `resolver`: `$this->resolver`
    - `query_key`: `$this->query_key`
    - `parameters`: `(object) ($this->parameters ?? [])`
    - `outcome`: `$this->outcome`
    - `row_count`: `(int) $this->row_count`
    - `thread_id`: `$this->thread_id`
    - `feedback`: `$this->feedback`
    - `feedback_comment`: `$this->feedback_comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/assistant/threads/{id}`

- **Route Name**: `assistant.threads.show`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantThreadController@show`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Assistant\Http\Resources\AssistantThreadResource`
  - `id`: `(string) $this->id`
  - `title`: `$this->title`
  - `last_message_at`: `$this->last_message_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `messages`: `AssistantLogResource::collection($this->whenLoaded('messages'))`
  - **Nested Resource `Modules\Assistant\Http\Resources\AssistantLogResource`**:
    - `id`: `(string) $this->id`
    - `user_id`: `(string) $this->user_id`
    - `role`: `$this->role`
    - `question`: `$this->question`
    - `resolver`: `$this->resolver`
    - `query_key`: `$this->query_key`
    - `parameters`: `(object) ($this->parameters ?? [])`
    - `outcome`: `$this->outcome`
    - `row_count`: `(int) $this->row_count`
    - `thread_id`: `$this->thread_id`
    - `feedback`: `$this->feedback`
    - `feedback_comment`: `$this->feedback_comment`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'messages'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/assistant/threads/{id}`

- **Route Name**: `assistant.threads.destroy`
- **Action**: `Modules\Assistant\Http\Controllers\AssistantThreadController@destroy`
- **Middleware**: `api`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:assistant`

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

