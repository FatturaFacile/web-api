# Modulo: EVENTS

Totale endpoint: **25**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/events` | `api.v1.events.index` | `Modules\Events\Http\Controllers\EventController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events` | `api.v1.events.store` | `Modules\Events\Http\Controllers\EventController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/check-in` | `api.v1.events.check-in` | `Modules\Events\Http\Controllers\RegistrationController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/registrations` | `api.v1.events.registrations.index` | `Modules\Events\Http\Controllers\RegistrationController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/registrations` | `api.v1.events.registrations.store` | `Modules\Events\Http\Controllers\RegistrationController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/registrations/{id}` | `api.v1.events.registrations.show` | `Modules\Events\Http\Controllers\RegistrationController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `PUT` | `/api/v1/events/registrations/{id}` | `api.v1.events.registrations.update` | `Modules\Events\Http\Controllers\RegistrationController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/registrations/{id}/cancel` | `api.v1.events.registrations.cancel` | `Modules\Events\Http\Controllers\RegistrationController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/registrations/{id}/pay` | `api.v1.events.registrations.pay` | `Modules\Events\Http\Controllers\RegistrationController@pay` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/registrations/{id}/qr` | `api.v1.events.registrations.qr` | `Modules\Events\Http\Controllers\RegistrationController@qr` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/sessions` | `api.v1.events.sessions.index` | `Modules\Events\Http\Controllers\ProgrammeController@sessions` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/sessions` | `api.v1.events.sessions.store` | `Modules\Events\Http\Controllers\ProgrammeController@storeSession` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `PUT` | `/api/v1/events/sessions/{id}` | `api.v1.events.sessions.update` | `Modules\Events\Http\Controllers\ProgrammeController@updateSession` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `DELETE` | `/api/v1/events/sessions/{id}` | `api.v1.events.sessions.destroy` | `Modules\Events\Http\Controllers\ProgrammeController@destroySession` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/ticket-types` | `api.v1.events.ticket-types.index` | `Modules\Events\Http\Controllers\ProgrammeController@ticketTypes` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/ticket-types` | `api.v1.events.ticket-types.store` | `Modules\Events\Http\Controllers\ProgrammeController@storeTicketType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `PUT` | `/api/v1/events/ticket-types/{id}` | `api.v1.events.ticket-types.update` | `Modules\Events\Http\Controllers\ProgrammeController@updateTicketType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `DELETE` | `/api/v1/events/ticket-types/{id}` | `api.v1.events.ticket-types.destroy` | `Modules\Events\Http\Controllers\ProgrammeController@destroyTicketType` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/{id}` | `api.v1.events.show` | `Modules\Events\Http\Controllers\EventController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `PUT` | `/api/v1/events/{id}` | `api.v1.events.update` | `Modules\Events\Http\Controllers\EventController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `DELETE` | `/api/v1/events/{id}` | `api.v1.events.destroy` | `Modules\Events\Http\Controllers\EventController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/{id}/cancel` | `api.v1.events.cancel` | `Modules\Events\Http\Controllers\EventController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/{id}/close` | `api.v1.events.close` | `Modules\Events\Http\Controllers\EventController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `POST` | `/api/v1/events/{id}/publish` | `api.v1.events.publish` | `Modules\Events\Http\Controllers\EventController@publish` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |
| `GET|HEAD` | `/api/v1/events/{id}/report` | `api.v1.events.report` | `Modules\Events\Http\Controllers\EventController@report` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/events`

- **Route Name**: `api.v1.events.index`
- **Action**: `Modules\Events\Http\Controllers\EventController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', 'in:' . implode(',', ManagedEvent::Statuses)]`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', ManagedEvent::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events`

- **Route Name**: `api.v1.events.store`
- **Action**: `Modules\Events\Http\Controllers\EventController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\EventRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:5000'], 'venue' => ['nullable', 'string', 'max:200'], 'starts_at' => ['required', 'date_format:Y-m-d H:i:s'], 'ends_at' => ['required', 'date_format:Y-m-d H:i:s'], 'capacity' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'waitlist_enabled' => ['sometimes', 'boolean'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? [...$rules, 'ends_at' => ['required', 'date_format:Y-m-d H:i:s', 'after_or_equal:starts_at']] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', ManagedEvent::class`
- **Service / Action Calls**: `$this->events->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/events/check-in`

- **Route Name**: `api.v1.events.check-in`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\CheckInRequest`
  - **Regole**:
    - `qr_token`: `['required', 'string', 'max:64']`
    - `event_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EventRegistration::class`
- **Eager Loading (`with`/`load`)**: `['event:id,code,name', 'ticketType:id,name']`
- **Service / Action Calls**: `$this->registrations->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/registrations`

- **Route Name**: `api.v1.events.registrations.index`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `event_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', 'in:' . implode(',', EventRegistration::Statuses)]`
  - `checked_in`: `['nullable', 'boolean']`
  - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EventRegistration::class`
- **Eager Loading (`with`/`load`)**: `['event:id,code,name', 'ticketType:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/registrations`

- **Route Name**: `api.v1.events.registrations.store`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\RegistrationRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'attendee_name' => ['required', 'string', 'max:160'], 'attendee_email' => ['nullable', 'email', 'max:190'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], 'ticket_type_id' => ['required', 'uuid', $this->ownRow('evt_ticket_types')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EventRegistration::class`
- **Eager Loading (`with`/`load`)**: `['event:id,code,name', 'ticketType:id,name']`
- **Service / Action Calls**: `$this->registrations->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/registrations/{id}`

- **Route Name**: `api.v1.events.registrations.show`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $registration`
- **Eager Loading (`with`/`load`)**: `['event:id,code,name', 'ticketType:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/events/registrations/{id}`

- **Route Name**: `api.v1.events.registrations.update`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\RegistrationRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['contact_id' => ['nullable', 'uuid', $this->ownRow('contacts')], 'attendee_name' => ['required', 'string', 'max:160'], 'attendee_email' => ['nullable', 'email', 'max:190'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], 'ticket_type_id' => ['required', 'uuid', $this->ownRow('evt_ticket_types')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $registration`
- **Eager Loading (`with`/`load`)**: `['event:id,code,name', 'ticketType:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/registrations/{id}/cancel`

- **Route Name**: `api.v1.events.registrations.cancel`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $registration`
- **Service / Action Calls**: `$this->registrations->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/registrations/{id}/pay`

- **Route Name**: `api.v1.events.registrations.pay`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@pay`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\RegistrationResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `event`: `$this->whenLoaded('event', fn(): array => ['id' => $this->event->id, 'code' => $this->event->code, 'name' => $this->event->name])`
  - `ticket_type_id`: `$this->ticket_type_id`
  - `ticket_type`: `$this->whenLoaded('ticketType', fn(): array => ['id' => $this->ticketType->id, 'name' => $this->ticketType->name])`
  - `contact_id`: `$this->contact_id`
  - `attendee_name`: `$this->attendee_name`
  - `attendee_email`: `$this->attendee_email`
  - `status`: `$this->status`
  - `qr_token`: `$this->qr_token`
  - `price`: `$this->price`
  - `registered_at`: `$this->registered_at->format('Y-m-d H:i:s')`
  - `paid_at`: `$this->paid_at?->format('Y-m-d H:i:s')`
  - `checked_in_at`: `$this->checked_in_at?->format('Y-m-d H:i:s')`
  - `cancelled_at`: `$this->cancelled_at?->format('Y-m-d H:i:s')`
  - `notes`: `$this->notes`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $registration`
- **Service / Action Calls**: `$this->registrations->markPaid()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/registrations/{id}/qr`

- **Route Name**: `api.v1.events.registrations.qr`
- **Action**: `Modules\Events\Http\Controllers\RegistrationController@qr`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => ['qr_token' => $registration->qr_token, 'data_uri' => app(BarcodeService::class)->pngDataUri(BarcodeType::QrCode, $registration->qr_token, 4)]])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $registration`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/sessions`

- **Route Name**: `api.v1.events.sessions.index`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@sessions`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `event_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\SessionResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `title`: `$this->title`
  - `speaker`: `$this->speaker`
  - `room`: `$this->room`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `description`: `$this->description`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EventSession::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/sessions`

- **Route Name**: `api.v1.events.sessions.store`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@storeSession`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\SessionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:160'], 'speaker' => ['nullable', 'string', 'max:160'], 'room' => ['nullable', 'string', 'max:80'], 'starts_at' => ['required', 'date_format:Y-m-d H:i:s'], 'ends_at' => ['required', 'date_format:Y-m-d H:i:s'], 'description' => ['nullable', 'string', 'max:2000']]);
$rules = $this->isMethod('POST') ? [...$rules, 'ends_at' => ['required', 'date_format:Y-m-d H:i:s', 'after_or_equal:starts_at']] : $rules;
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\SessionResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `title`: `$this->title`
  - `speaker`: `$this->speaker`
  - `room`: `$this->room`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `description`: `$this->description`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EventSession::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/events/sessions/{id}`

- **Route Name**: `api.v1.events.sessions.update`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@updateSession`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\SessionRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['title' => ['required', 'string', 'max:160'], 'speaker' => ['nullable', 'string', 'max:160'], 'room' => ['nullable', 'string', 'max:80'], 'starts_at' => ['required', 'date_format:Y-m-d H:i:s'], 'ends_at' => ['required', 'date_format:Y-m-d H:i:s'], 'description' => ['nullable', 'string', 'max:2000']]);
$rules = $this->isMethod('POST') ? [...$rules, 'ends_at' => ['required', 'date_format:Y-m-d H:i:s', 'after_or_equal:starts_at']] : $rules;
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Events\Http\Resources\SessionResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `title`: `$this->title`
  - `speaker`: `$this->speaker`
  - `room`: `$this->room`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `description`: `$this->description`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($session->ends_at->lt($session->starts_at))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/events/sessions/{id}`

- **Route Name**: `api.v1.events.sessions.destroy`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@destroySession`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $session`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/ticket-types`

- **Route Name**: `api.v1.events.ticket-types.index`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@ticketTypes`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Paginazione**: `page`, `per_page` (default 25, max 200).

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `event_id`: `['nullable', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\TicketTypeResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `name`: `$this->name`
  - `price`: `$this->price`
  - `quantity`: `$this->quantity`
  - `is_active`: `$this->is_active`
  - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', EventTicketType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/ticket-types`

- **Route Name**: `api.v1.events.ticket-types.store`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@storeTicketType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\TicketTypeRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'price' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'quantity' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'is_active' => ['sometimes', 'boolean']]);
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], ...$rules] : $rules;`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Events\Http\Resources\TicketTypeResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `name`: `$this->name`
  - `price`: `$this->price`
  - `quantity`: `$this->quantity`
  - `is_active`: `$this->is_active`
  - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', EventTicketType::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `PUT /api/v1/events/ticket-types/{id}`

- **Route Name**: `api.v1.events.ticket-types.update`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@updateTicketType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\TicketTypeRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['name' => ['required', 'string', 'max:120'], 'price' => ['required', 'numeric', 'min:0', 'max:9999999999'], 'quantity' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'is_active' => ['sometimes', 'boolean']]);
return $this->isMethod('POST') ? ['event_id' => ['required', 'uuid', $this->ownRow('evt_events')], ...$rules] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Events\Http\Resources\TicketTypeResource`
  - `id`: `$this->id`
  - `event_id`: `$this->event_id`
  - `name`: `$this->name`
  - `price`: `$this->price`
  - `quantity`: `$this->quantity`
  - `is_active`: `$this->is_active`
  - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $ticket`
- **Service / Action Calls**: `$this->registrations->promoteWaitlist()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/events/ticket-types/{id}`

- **Route Name**: `api.v1.events.ticket-types.destroy`
- **Action**: `Modules\Events\Http\Controllers\ProgrammeController@destroyTicketType`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $ticket`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($ticket->registrations()->exists())`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/{id}`

- **Route Name**: `api.v1.events.show`
- **Action**: `Modules\Events\Http\Controllers\EventController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $event`
- **Eager Loading (`with`/`load`)**: `['sessions', 'ticketTypes' => static fn($query) => $query->withCount(['registrations as sold_count' => static fn($inner) => $inner->where('status', EventRegistration::Confirmed)]`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/events/{id}`

- **Route Name**: `api.v1.events.update`
- **Action**: `Modules\Events\Http\Controllers\EventController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Events\Http\Requests\EventRequest`
  - **Regole**:
    - `__raw__`: `$rules = $this->forMethod(['code' => ['required', 'string', 'max:40'], 'name' => ['required', 'string', 'max:160'], 'description' => ['nullable', 'string', 'max:5000'], 'venue' => ['nullable', 'string', 'max:200'], 'starts_at' => ['required', 'date_format:Y-m-d H:i:s'], 'ends_at' => ['required', 'date_format:Y-m-d H:i:s'], 'capacity' => ['nullable', 'integer', 'min:1', 'max:1000000'], 'waitlist_enabled' => ['sometimes', 'boolean'], 'currency' => ['sometimes', 'string', 'size:3'], 'notes' => ['nullable', 'string', 'max:2000']]);
return $this->isMethod('POST') ? [...$rules, 'ends_at' => ['required', 'date_format:Y-m-d H:i:s', 'after_or_equal:starts_at']] : $rules;`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Service / Action Calls**: `$this->events->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/events/{id}`

- **Route Name**: `api.v1.events.destroy`
- **Action**: `Modules\Events\Http\Controllers\EventController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $event`
- **Service / Action Calls**: `$this->events->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/events/{id}/cancel`

- **Route Name**: `api.v1.events.cancel`
- **Action**: `Modules\Events\Http\Controllers\EventController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Service / Action Calls**: `$this->events->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/{id}/close`

- **Route Name**: `api.v1.events.close`
- **Action**: `Modules\Events\Http\Controllers\EventController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Service / Action Calls**: `$this->events->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/events/{id}/publish`

- **Route Name**: `api.v1.events.publish`
- **Action**: `Modules\Events\Http\Controllers\EventController@publish`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Events\Http\Resources\EventResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `description`: `$this->description`
  - `venue`: `$this->venue`
  - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
  - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
  - `status`: `$this->status`
  - `capacity`: `$this->capacity`
  - `waitlist_enabled`: `$this->waitlist_enabled`
  - `currency`: `$this->currency`
  - `notes`: `$this->notes`
  - `confirmed_count`: `$this->when(array_key_exists('confirmed_count', $attributes), fn(): int => (int) $this->resource->getAttribute('confirmed_count'))`
  - `waitlisted_count`: `$this->when(array_key_exists('waitlisted_count', $attributes), fn(): int => (int) $this->resource->getAttribute('waitlisted_count'))`
  - `sessions`: `SessionResource::collection($this->whenLoaded('sessions'))`
  - `ticket_types`: `TicketTypeResource::collection($this->whenLoaded('ticketTypes'))`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`
  - **Nested Resource `Modules\Events\Http\Resources\SessionResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `title`: `$this->title`
    - `speaker`: `$this->speaker`
    - `room`: `$this->room`
    - `starts_at`: `$this->starts_at->format('Y-m-d H:i:s')`
    - `ends_at`: `$this->ends_at->format('Y-m-d H:i:s')`
    - `description`: `$this->description`
  - **Nested Resource `Modules\Events\Http\Resources\TicketTypeResource`**:
    - `id`: `$this->id`
    - `event_id`: `$this->event_id`
    - `name`: `$this->name`
    - `price`: `$this->price`
    - `quantity`: `$this->quantity`
    - `is_active`: `$this->is_active`
    - `sold_count`: `$this->when(array_key_exists('sold_count', $this->resource->getAttributes()), fn(): int => (int) $this->resource->getAttribute('sold_count'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $event`
- **Service / Action Calls**: `$this->events->publish()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/events/{id}/report`

- **Route Name**: `api.v1.events.report`
- **Action**: `Modules\Events\Http\Controllers\EventController@report`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:events`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `response()->json(['data' => $this->reports->report($event)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $event`
- **Service / Action Calls**: `$this->reports->report()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

