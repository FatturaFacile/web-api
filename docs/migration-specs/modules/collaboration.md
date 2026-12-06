# Modulo: COLLABORATION

Totale endpoint: **16**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `PUT` | `/api/v1/collaboration/comments/{id}` | `api.v1.collaboration.comments.update` | `Modules\Collaboration\Http\Controllers\CommentController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `DELETE` | `/api/v1/collaboration/comments/{id}` | `api.v1.collaboration.comments.destroy` | `Modules\Collaboration\Http\Controllers\CommentController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/mentionable-users` | `api.v1.collaboration.mentionable-users` | `Modules\Collaboration\Http\Controllers\SearchController@mentionableUsers` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/record-types` | `api.v1.collaboration.record-types` | `Modules\Collaboration\Http\Controllers\SearchController@recordTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/records/{type}/{recordId}/activity` | `api.v1.collaboration.activity.index` | `Modules\Collaboration\Http\Controllers\ActivityController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/records/{type}/{recordId}/comments` | `api.v1.collaboration.comments.index` | `Modules\Collaboration\Http\Controllers\CommentController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `POST` | `/api/v1/collaboration/records/{type}/{recordId}/comments` | `api.v1.collaboration.comments.store` | `Modules\Collaboration\Http\Controllers\CommentController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/records/{type}/{recordId}/tags` | `api.v1.collaboration.records.tags.index` | `Modules\Collaboration\Http\Controllers\TagController@forRecord` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `POST` | `/api/v1/collaboration/records/{type}/{recordId}/tags` | `api.v1.collaboration.records.tags.attach` | `Modules\Collaboration\Http\Controllers\TagController@attach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `DELETE` | `/api/v1/collaboration/records/{type}/{recordId}/tags/{tagId}` | `api.v1.collaboration.records.tags.detach` | `Modules\Collaboration\Http\Controllers\TagController@detach` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/search` | `api.v1.collaboration.search` | `Modules\Collaboration\Http\Controllers\SearchController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/tags` | `api.v1.collaboration.tags.index` | `Modules\Collaboration\Http\Controllers\TagController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `POST` | `/api/v1/collaboration/tags` | `api.v1.collaboration.tags.store` | `Modules\Collaboration\Http\Controllers\TagController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `PUT` | `/api/v1/collaboration/tags/{id}` | `api.v1.collaboration.tags.update` | `Modules\Collaboration\Http\Controllers\TagController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `DELETE` | `/api/v1/collaboration/tags/{id}` | `api.v1.collaboration.tags.destroy` | `Modules\Collaboration\Http\Controllers\TagController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |
| `GET|HEAD` | `/api/v1/collaboration/tags/{id}/records` | `api.v1.collaboration.tags.records` | `Modules\Collaboration\Http\Controllers\TagController@records` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `PUT /api/v1/collaboration/comments/{id}`

- **Route Name**: `api.v1.collaboration.comments.update`
- **Action**: `Modules\Collaboration\Http\Controllers\CommentController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\CommentRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:5000']`
    - `mentions`: `['nullable', 'array', 'max:20']`
    - `mentions.*`: `['uuid', 'distinct', $this->tenantUser()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\CommentResource`
  - `id`: `$this->id`
  - `record_type`: `$this->commentable_type`
  - `record_id`: `$this->commentable_id`
  - `body`: `$this->body`
  - `mentions`: `$this->mentioned_user_ids ?? []`
  - `author`: `['id' => $this->user_id, 'name' => $this->author?->name]`
  - `can_edit`: `$user !== null && $user->can('update', $this->resource)`
  - `can_delete`: `$user !== null && $user->can('delete', $this->resource)`
  - `edited_at`: `$this->edited_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $comment`
- **Eager Loading (`with`/`load`)**: `'author:id,name'`
- **Service / Action Calls**: `$this->comments->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/comments/{id}`

- **Route Name**: `api.v1.collaboration.comments.destroy`
- **Action**: `Modules\Collaboration\Http\Controllers\CommentController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $comment`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/mentionable-users`

- **Route Name**: `api.v1.collaboration.mentionable-users`
- **Action**: `Modules\Collaboration\Http\Controllers\SearchController@mentionableUsers`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `q`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $users->map(static fn(User $user): array => ['id' => (string) $user->id, 'name' => $user->name, 'email' => $user->email])->all()])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/record-types`

- **Route Name**: `api.v1.collaboration.record-types`
- **Action**: `Modules\Collaboration\Http\Controllers\SearchController@recordTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_values(array_map(static fn($type): array => ['key' => $type->key, 'label' => __($type->labelKey)], $types))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->readableBy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/records/{type}/{recordId}/activity`

- **Route Name**: `api.v1.collaboration.activity.index`
- **Action**: `Modules\Collaboration\Http\Controllers\ActivityController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Collaboration\Http\Resources\ActivityResource`
  - `id`: `$this->id`
  - `action`: `$this->action`
  - `module_code`: `$this->module_code`
  - `actor`: `$this->actor_user_id === null ? null : ['id' => $this->actor_user_id, 'name' => $this->user?->name]`
  - `changed_fields`: `array_map('strval', $changed)`
  - `occurred_at`: `$this->event_timestamp->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'user:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/records/{type}/{recordId}/comments`

- **Route Name**: `api.v1.collaboration.comments.index`
- **Action**: `Modules\Collaboration\Http\Controllers\CommentController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Collaboration\Http\Resources\CommentResource`
  - `id`: `$this->id`
  - `record_type`: `$this->commentable_type`
  - `record_id`: `$this->commentable_id`
  - `body`: `$this->body`
  - `mentions`: `$this->mentioned_user_ids ?? []`
  - `author`: `['id' => $this->user_id, 'name' => $this->author?->name]`
  - `can_edit`: `$user !== null && $user->can('update', $this->resource)`
  - `can_delete`: `$user !== null && $user->can('delete', $this->resource)`
  - `edited_at`: `$this->edited_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CollabComment::class`
- **Eager Loading (`with`/`load`)**: `'author:id,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/records/{type}/{recordId}/comments`

- **Route Name**: `api.v1.collaboration.comments.store`
- **Action**: `Modules\Collaboration\Http\Controllers\CommentController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\CommentRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:5000']`
    - `mentions`: `['nullable', 'array', 'max:20']`
    - `mentions.*`: `['uuid', 'distinct', $this->tenantUser()]`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\CommentResource`
  - `id`: `$this->id`
  - `record_type`: `$this->commentable_type`
  - `record_id`: `$this->commentable_id`
  - `body`: `$this->body`
  - `mentions`: `$this->mentioned_user_ids ?? []`
  - `author`: `['id' => $this->user_id, 'name' => $this->author?->name]`
  - `can_edit`: `$user !== null && $user->can('update', $this->resource)`
  - `can_delete`: `$user !== null && $user->can('delete', $this->resource)`
  - `edited_at`: `$this->edited_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CollabComment::class`
- **Eager Loading (`with`/`load`)**: `'author:id,name'`
- **Service / Action Calls**: `$this->comments->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/records/{type}/{recordId}/tags`

- **Route Name**: `api.v1.collaboration.records.tags.index`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@forRecord`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Collaboration\Http\Resources\TagResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`
  - `usage_count`: `$this->taggables_count ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CollabTag::class`
- **Service / Action Calls**: `$this->tags->tagsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/records/{type}/{recordId}/tags`

- **Route Name**: `api.v1.collaboration.records.tags.attach`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@attach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\AttachTagRequest`
  - **Regole**:
    - `tag_id`: `['required_without:name', 'nullable', 'uuid', $this->ownRow('collab_tags')]`
    - `name`: `['required_without:tag_id', 'nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\TagResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`
  - `usage_count`: `$this->taggables_count ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CollabTag::class`
- **Service / Action Calls**: `$this->tags->attach()`, `$this->tags->tagsOf()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/records/{type}/{recordId}/tags/{tagId}`

- **Route Name**: `api.v1.collaboration.records.tags.detach`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@detach`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `type`, `recordId`, `tagId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $tag`
- **Service / Action Calls**: `$this->tags->detach()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/search`

- **Route Name**: `api.v1.collaboration.search`
- **Action**: `Modules\Collaboration\Http\Controllers\SearchController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\SearchRequest`
  - **Regole**:
    - `q`: `['required', 'string', 'min:2', 'max:100']`
    - `types`: `['nullable', 'array']`
    - `types.*`: `['string', Rule::in(array_keys(app(CollaborationRegistry::class)->all()))]`
    - `limit`: `['nullable', 'integer', 'min:1', 'max:10']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->search->search($user, $this->tenantId(), (string) $validated['q'], isset($validated['types']) ? array_values($validated['types']) : null, (int) ($validated['limit'] ?? 5))])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->search->search()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/tags`

- **Route Name**: `api.v1.collaboration.tags.index`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `q`: `['nullable', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\TagResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`
  - `usage_count`: `$this->taggables_count ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', CollabTag::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/collaboration/tags`

- **Route Name**: `api.v1.collaboration.tags.store`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\TagRequest`
  - **Regole**:
    - `name`: `$this->isMethod('PUT') ? ['sometimes', ...$name] : ['required', ...$name]`
    - `color`: `['nullable', 'string', 'regex:/^#[0-9a-fA-F]{6}$/']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\TagResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`
  - `usage_count`: `$this->taggables_count ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', CollabTag::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/collaboration/tags/{id}`

- **Route Name**: `api.v1.collaboration.tags.update`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Collaboration\Http\Requests\TagRequest`
  - **Regole**:
    - `name`: `$this->isMethod('PUT') ? ['sometimes', ...$name] : ['required', ...$name]`
    - `color`: `['nullable', 'string', 'regex:/^#[0-9a-fA-F]{6}$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Collaboration\Http\Resources\TagResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `color`: `$this->color`
  - `usage_count`: `$this->taggables_count ?? null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $tag`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/collaboration/tags/{id}`

- **Route Name**: `api.v1.collaboration.tags.destroy`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $tag`
- **Service / Action Calls**: `$this->tags->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/collaboration/tags/{id}/records`

- **Route Name**: `api.v1.collaboration.tags.records`
- **Action**: `Modules\Collaboration\Http\Controllers\TagController@records`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:collaboration`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `type`: `['nullable', 'string']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **Inline Response**: `response()->json(['data' => $results])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $tag`
- **Service / Action Calls**: `$this->registry->readableBy()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

