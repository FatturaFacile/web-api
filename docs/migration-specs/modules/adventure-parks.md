# Modulo: ADVENTURE PARKS

Totale endpoint: **43**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/adventure-parks/courses/daily-opening-check` | `adventure-parks.daily-check.show` | `Modules\AdventureParks\Http\Controllers\DailyCheckController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/courses/daily-opening-check` | `adventure-parks.daily-check.store` | `Modules\AdventureParks\Http\Controllers\DailyCheckController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/dashboard` | `adventure-parks.dashboard` | `Modules\AdventureParks\Http\Controllers\DashboardController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/lookups` | `adventure-parks.lookups` | `Modules\AdventureParks\Http\Controllers\LookupController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/ppe` | `adventure-parks.ppe.index` | `Modules\AdventureParks\Http\Controllers\PpeController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/ppe` | `adventure-parks.ppe.store` | `Modules\AdventureParks\Http\Controllers\PpeController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/ppe/alerts` | `adventure-parks.ppe.alerts` | `Modules\AdventureParks\Http\Controllers\PpeController@alerts` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/ppe/batch` | `adventure-parks.ppe.batch` | `Modules\AdventureParks\Http\Controllers\PpeController@batch` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/ppe/{id}` | `adventure-parks.ppe.show` | `Modules\AdventureParks\Http\Controllers\PpeController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `PUT` | `/api/v1/adventure-parks/ppe/{id}` | `adventure-parks.ppe.update` | `Modules\AdventureParks\Http\Controllers\PpeController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `DELETE` | `/api/v1/adventure-parks/ppe/{id}` | `adventure-parks.ppe.destroy` | `Modules\AdventureParks\Http\Controllers\PpeController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/ppe/{id}/inspections` | `adventure-parks.ppe.inspections.index` | `Modules\AdventureParks\Http\Controllers\PpeController@inspections` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/ppe/{id}/inspections` | `adventure-parks.ppe.inspections.store` | `Modules\AdventureParks\Http\Controllers\PpeController@storeInspection` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/public/size-recommendation` | `adventure-parks.public.size-recommendation` | `Modules\AdventureParks\Http\Controllers\PublicWaiverController@recommendation` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/adventure-parks/public/waiver/{token}` | `adventure-parks.public.waiver.show` | `Modules\AdventureParks\Http\Controllers\PublicWaiverController@show` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `POST` | `/api/v1/adventure-parks/public/waiver/{token}/sign` | `adventure-parks.public.waiver.sign` | `Modules\AdventureParks\Http\Controllers\PublicWaiverController@sign` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:30,1` |
| `GET|HEAD` | `/api/v1/adventure-parks/school-bookings` | `adventure-parks.school-bookings.index` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/school-bookings` | `adventure-parks.school-bookings.store` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/school-bookings/quote` | `adventure-parks.school-bookings.quote` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@quote` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/school-bookings/{id}` | `adventure-parks.school-bookings.show` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `PUT` | `/api/v1/adventure-parks/school-bookings/{id}` | `adventure-parks.school-bookings.update` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `DELETE` | `/api/v1/adventure-parks/school-bookings/{id}` | `adventure-parks.school-bookings.destroy` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/school-bookings/{id}/complete` | `adventure-parks.school-bookings.complete` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/school-bookings/{id}/confirm` | `adventure-parks.school-bookings.confirm` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@confirm` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/school-bookings/{id}/generate-fattura-pa` | `adventure-parks.school-bookings.generate-fattura-pa` | `Modules\AdventureParks\Http\Controllers\SchoolBookingController@generateFatturaPa` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/slots` | `adventure-parks.slots.index` | `Modules\AdventureParks\Http\Controllers\SlotController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/slots` | `adventure-parks.slots.store` | `Modules\AdventureParks\Http\Controllers\SlotController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/slots/availability` | `adventure-parks.slots.availability` | `Modules\AdventureParks\Http\Controllers\DashboardController@availability` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `PUT` | `/api/v1/adventure-parks/slots/{id}` | `adventure-parks.slots.update` | `Modules\AdventureParks\Http\Controllers\SlotController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `DELETE` | `/api/v1/adventure-parks/slots/{id}` | `adventure-parks.slots.destroy` | `Modules\AdventureParks\Http\Controllers\SlotController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/tickets` | `adventure-parks.tickets.index` | `Modules\AdventureParks\Http\Controllers\TicketController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets` | `adventure-parks.tickets.store` | `Modules\AdventureParks\Http\Controllers\TicketController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/tickets/by-code/{codeOrToken}` | `adventure-parks.tickets.by-code` | `Modules\AdventureParks\Http\Controllers\TicketController@byCode` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/tickets/{id}` | `adventure-parks.tickets.show` | `Modules\AdventureParks\Http\Controllers\TicketController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets/{id}/assign-ppe` | `adventure-parks.tickets.assign-ppe` | `Modules\AdventureParks\Http\Controllers\TicketController@assignPpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets/{id}/briefing` | `adventure-parks.tickets.briefing` | `Modules\AdventureParks\Http\Controllers\TicketController@briefing` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets/{id}/no-show` | `adventure-parks.tickets.no-show` | `Modules\AdventureParks\Http\Controllers\TicketController@noShow` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets/{id}/return-ppe` | `adventure-parks.tickets.return-ppe` | `Modules\AdventureParks\Http\Controllers\TicketController@returnPpe` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/tickets/{id}/start-course` | `adventure-parks.tickets.start-course` | `Modules\AdventureParks\Http\Controllers\TicketController@startCourse` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `GET|HEAD` | `/api/v1/adventure-parks/workshops` | `adventure-parks.workshops.index` | `Modules\AdventureParks\Http\Controllers\WorkshopController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `POST` | `/api/v1/adventure-parks/workshops` | `adventure-parks.workshops.store` | `Modules\AdventureParks\Http\Controllers\WorkshopController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `PUT` | `/api/v1/adventure-parks/workshops/{id}` | `adventure-parks.workshops.update` | `Modules\AdventureParks\Http\Controllers\WorkshopController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |
| `DELETE` | `/api/v1/adventure-parks/workshops/{id}` | `adventure-parks.workshops.destroy` | `Modules\AdventureParks\Http\Controllers\WorkshopController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/adventure-parks/courses/daily-opening-check`

- **Route Name**: `adventure-parks.daily-check.show`
- **Action**: `Modules\AdventureParks\Http\Controllers\DailyCheckController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\DateQueryRequest`
  - `authorize()`: `return Gate::allows('viewAny', Ticket::class);`
  - **Regole**:
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\DailyCheckResource`
  - `id`: `$this->id`
  - `check_date`: `$this->check_date->toDateString()`
  - `checked_by_name`: `$this->checked_by_name`
  - `items`: `$this->items`
  - `outcome`: `$this->outcome`
  - `signature`: `$this->signature`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->dailyCheckFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/courses/daily-opening-check`

- **Route Name**: `adventure-parks.daily-check.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\DailyCheckController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\DailyCheckRequest`
  - `authorize()`: `return Gate::allows('operate', DailyCourseCheck::class);`
  - **Regole**:
    - `check_date`: `['required', 'date_format:Y-m-d']`
    - `checked_by_name`: `['required', 'string', 'max:150']`
    - `items`: `['required', 'array', 'min:1', 'max:50']`
    - `items.*.key`: `['required', 'string', Rule::in((array) config('adventure_parks.daily_check_items'))]`
    - `items.*.ok`: `['required', 'boolean']`
    - `items.*.notes`: `['nullable', 'string', 'max:500']`
    - `signature`: `['required', 'string', 'max:' . (int) config('adventure_parks.signature_max_length', 700000)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\DailyCheckResource`
  - `id`: `$this->id`
  - `check_date`: `$this->check_date->toDateString()`
  - `checked_by_name`: `$this->checked_by_name`
  - `items`: `$this->items`
  - `outcome`: `$this->outcome`
  - `signature`: `$this->signature`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->recordDailyCheck()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/dashboard`

- **Route Name**: `adventure-parks.dashboard`
- **Action**: `Modules\AdventureParks\Http\Controllers\DashboardController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\DateQueryRequest`
  - `authorize()`: `return Gate::allows('viewAny', Ticket::class);`
  - **Regole**:
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->overview->dashboard($this->day($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overview->dashboard()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/lookups`

- **Route Name**: `adventure-parks.lookups`
- **Action**: `Modules\AdventureParks\Http\Controllers\LookupController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->overview->lookups())`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overview->lookups()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/ppe`

- **Route Name**: `adventure-parks.ppe.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\PpeIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', PpeAsset::class);`
  - **Regole**:
    - `category`: `['nullable', Rule::enum(PpeCategory::class)]`
    - `size`: `['nullable', Rule::enum(PpeSize::class)]`
    - `status`: `['nullable', Rule::enum(PpeStatus::class)]`
    - `search`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\PpeResource`
  - `id`: `$this->id`
  - `serial_code`: `$this->serial_code`
  - `category`: `$this->category`
  - `size`: `$this->size`
  - `min_height_cm`: `$this->min_height_cm`
  - `max_height_cm`: `$this->max_height_cm`
  - `min_weight_kg`: `$this->min_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `batch_number`: `$this->batch_number`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `first_use_date`: `$this->first_use_date?->toDateString()`
  - `manufacturer_max_lifespan_date`: `$this->manufacturer_max_lifespan_date->toDateString()`
  - `rental_cycle_count`: `$this->rental_cycle_count`
  - `cumulative_usage_hours`: `(float) $this->cumulative_usage_hours`
  - `last_inspection_date`: `$this->last_inspection_date?->toDateString()`
  - `next_inspection_due_date`: `$this->next_inspection_due_date?->toDateString()`
  - `status`: `$this->status`
  - `blocked_reason`: `$reason`
  - `lifespan_remaining_days`: `$this->lifespanRemainingDays($today)`
  - `lifespan_percent_used`: `$this->lifespanPercentUsed($today)`
  - `is_assignable`: `$reason === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/ppe`

- **Route Name**: `adventure-parks.ppe.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SavePpeRequest`
  - `authorize()`: `return Gate::allows('manage', PpeAsset::class);`
  - **Regole**:
    - `serial_code`: `[$required, 'string', 'max:60', $serial]`
    - `category`: `[$required, Rule::enum(PpeCategory::class)]`
    - `size`: `['nullable', Rule::enum(PpeSize::class)]`
    - `min_height_cm`: `['nullable', 'integer', 'between:30,260']`
    - `max_height_cm`: `['nullable', 'integer', 'between:30,260', 'gte:min_height_cm']`
    - `min_weight_kg`: `['nullable', 'integer', 'between:1,320']`
    - `max_weight_kg`: `['nullable', 'integer', 'between:1,320', 'gte:min_weight_kg']`
    - `brand`: `['nullable', 'string', 'max:100']`
    - `model`: `['nullable', 'string', 'max:100']`
    - `batch_number`: `['nullable', 'string', 'max:60']`
    - `purchase_date`: `['nullable', 'date_format:Y-m-d']`
    - `first_use_date`: `['nullable', 'date_format:Y-m-d']`
    - `manufacturer_max_lifespan_date`: `[$required, 'date_format:Y-m-d']`
    - `rental_cycle_count`: `['nullable', 'integer', 'min:0']`
    - `cumulative_usage_hours`: `['nullable', 'numeric', 'min:0']`
    - `last_inspection_date`: `['nullable', 'date_format:Y-m-d']`
    - `next_inspection_due_date`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['nullable', Rule::enum(PpeStatus::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\PpeResource`
  - `id`: `$this->id`
  - `serial_code`: `$this->serial_code`
  - `category`: `$this->category`
  - `size`: `$this->size`
  - `min_height_cm`: `$this->min_height_cm`
  - `max_height_cm`: `$this->max_height_cm`
  - `min_weight_kg`: `$this->min_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `batch_number`: `$this->batch_number`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `first_use_date`: `$this->first_use_date?->toDateString()`
  - `manufacturer_max_lifespan_date`: `$this->manufacturer_max_lifespan_date->toDateString()`
  - `rental_cycle_count`: `$this->rental_cycle_count`
  - `cumulative_usage_hours`: `(float) $this->cumulative_usage_hours`
  - `last_inspection_date`: `$this->last_inspection_date?->toDateString()`
  - `next_inspection_due_date`: `$this->next_inspection_due_date?->toDateString()`
  - `status`: `$this->status`
  - `blocked_reason`: `$reason`
  - `lifespan_remaining_days`: `$this->lifespanRemainingDays($today)`
  - `lifespan_percent_used`: `$this->lifespanPercentUsed($today)`
  - `is_assignable`: `$reason === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/ppe/alerts`

- **Route Name**: `adventure-parks.ppe.alerts`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@alerts`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `successResponse($this->registry->alerts(CarbonImmutable::today()))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->alerts()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/ppe/batch`

- **Route Name**: `adventure-parks.ppe.batch`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@batch`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\BatchPpeRequest`
  - `authorize()`: `return Gate::allows('manage', PpeAsset::class);`
  - **Regole**:
    - `category`: `['required', Rule::enum(PpeCategory::class)]`
    - `size`: `['nullable', Rule::enum(PpeSize::class)]`
    - `prefix`: `['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9][A-Za-z0-9\-]*$/']`
    - `count`: `['required', 'integer', 'between:1,500']`
    - `brand`: `['nullable', 'string', 'max:100']`
    - `model`: `['nullable', 'string', 'max:100']`
    - `batch_number`: `['nullable', 'string', 'max:60']`
    - `purchase_date`: `['nullable', 'date_format:Y-m-d']`
    - `first_use_date`: `['nullable', 'date_format:Y-m-d']`
    - `manufacturer_max_lifespan_date`: `['required', 'date_format:Y-m-d']`
    - `next_inspection_due_date`: `['nullable', 'date_format:Y-m-d']`
    - `min_height_cm`: `['nullable', 'integer', 'between:30,260']`
    - `max_height_cm`: `['nullable', 'integer', 'between:30,260', 'gte:min_height_cm']`
    - `min_weight_kg`: `['nullable', 'integer', 'between:1,320']`
    - `max_weight_kg`: `['nullable', 'integer', 'between:1,320', 'gte:min_weight_kg']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\PpeResource`
  - `id`: `$this->id`
  - `serial_code`: `$this->serial_code`
  - `category`: `$this->category`
  - `size`: `$this->size`
  - `min_height_cm`: `$this->min_height_cm`
  - `max_height_cm`: `$this->max_height_cm`
  - `min_weight_kg`: `$this->min_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `batch_number`: `$this->batch_number`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `first_use_date`: `$this->first_use_date?->toDateString()`
  - `manufacturer_max_lifespan_date`: `$this->manufacturer_max_lifespan_date->toDateString()`
  - `rental_cycle_count`: `$this->rental_cycle_count`
  - `cumulative_usage_hours`: `(float) $this->cumulative_usage_hours`
  - `last_inspection_date`: `$this->last_inspection_date?->toDateString()`
  - `next_inspection_due_date`: `$this->next_inspection_due_date?->toDateString()`
  - `status`: `$this->status`
  - `blocked_reason`: `$reason`
  - `lifespan_remaining_days`: `$this->lifespanRemainingDays($today)`
  - `lifespan_percent_used`: `$this->lifespanPercentUsed($today)`
  - `is_assignable`: `$reason === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->createBatch()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/ppe/{id}`

- **Route Name**: `adventure-parks.ppe.show`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\PpeResource`
  - `id`: `$this->id`
  - `serial_code`: `$this->serial_code`
  - `category`: `$this->category`
  - `size`: `$this->size`
  - `min_height_cm`: `$this->min_height_cm`
  - `max_height_cm`: `$this->max_height_cm`
  - `min_weight_kg`: `$this->min_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `batch_number`: `$this->batch_number`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `first_use_date`: `$this->first_use_date?->toDateString()`
  - `manufacturer_max_lifespan_date`: `$this->manufacturer_max_lifespan_date->toDateString()`
  - `rental_cycle_count`: `$this->rental_cycle_count`
  - `cumulative_usage_hours`: `(float) $this->cumulative_usage_hours`
  - `last_inspection_date`: `$this->last_inspection_date?->toDateString()`
  - `next_inspection_due_date`: `$this->next_inspection_due_date?->toDateString()`
  - `status`: `$this->status`
  - `blocked_reason`: `$reason`
  - `lifespan_remaining_days`: `$this->lifespanRemainingDays($today)`
  - `lifespan_percent_used`: `$this->lifespanPercentUsed($today)`
  - `is_assignable`: `$reason === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/adventure-parks/ppe/{id}`

- **Route Name**: `adventure-parks.ppe.update`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SavePpeRequest`
  - `authorize()`: `return Gate::allows('manage', PpeAsset::class);`
  - **Regole**:
    - `serial_code`: `[$required, 'string', 'max:60', $serial]`
    - `category`: `[$required, Rule::enum(PpeCategory::class)]`
    - `size`: `['nullable', Rule::enum(PpeSize::class)]`
    - `min_height_cm`: `['nullable', 'integer', 'between:30,260']`
    - `max_height_cm`: `['nullable', 'integer', 'between:30,260', 'gte:min_height_cm']`
    - `min_weight_kg`: `['nullable', 'integer', 'between:1,320']`
    - `max_weight_kg`: `['nullable', 'integer', 'between:1,320', 'gte:min_weight_kg']`
    - `brand`: `['nullable', 'string', 'max:100']`
    - `model`: `['nullable', 'string', 'max:100']`
    - `batch_number`: `['nullable', 'string', 'max:60']`
    - `purchase_date`: `['nullable', 'date_format:Y-m-d']`
    - `first_use_date`: `['nullable', 'date_format:Y-m-d']`
    - `manufacturer_max_lifespan_date`: `[$required, 'date_format:Y-m-d']`
    - `rental_cycle_count`: `['nullable', 'integer', 'min:0']`
    - `cumulative_usage_hours`: `['nullable', 'numeric', 'min:0']`
    - `last_inspection_date`: `['nullable', 'date_format:Y-m-d']`
    - `next_inspection_due_date`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['nullable', Rule::enum(PpeStatus::class)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\PpeResource`
  - `id`: `$this->id`
  - `serial_code`: `$this->serial_code`
  - `category`: `$this->category`
  - `size`: `$this->size`
  - `min_height_cm`: `$this->min_height_cm`
  - `max_height_cm`: `$this->max_height_cm`
  - `min_weight_kg`: `$this->min_weight_kg`
  - `max_weight_kg`: `$this->max_weight_kg`
  - `brand`: `$this->brand`
  - `model`: `$this->model`
  - `batch_number`: `$this->batch_number`
  - `purchase_date`: `$this->purchase_date?->toDateString()`
  - `first_use_date`: `$this->first_use_date?->toDateString()`
  - `manufacturer_max_lifespan_date`: `$this->manufacturer_max_lifespan_date->toDateString()`
  - `rental_cycle_count`: `$this->rental_cycle_count`
  - `cumulative_usage_hours`: `(float) $this->cumulative_usage_hours`
  - `last_inspection_date`: `$this->last_inspection_date?->toDateString()`
  - `next_inspection_due_date`: `$this->next_inspection_due_date?->toDateString()`
  - `status`: `$this->status`
  - `blocked_reason`: `$reason`
  - `lifespan_remaining_days`: `$this->lifespanRemainingDays($today)`
  - `lifespan_percent_used`: `$this->lifespanPercentUsed($today)`
  - `is_assignable`: `$reason === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adventure-parks/ppe/{id}`

- **Route Name**: `adventure-parks.ppe.destroy`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/ppe/{id}/inspections`

- **Route Name**: `adventure-parks.ppe.inspections.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@inspections`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `ppe_id`: `$this->ppe_asset_id`
  - `inspection_type`: `$this->inspection_type`
  - `outcome`: `$this->outcome`
  - `inspected_on`: `$this->inspected_on->toDateString()`
  - `inspector_name`: `$this->inspector_name`
  - `inspector_license_number`: `$this->inspector_license_number`
  - `signature`: `$this->signature`
  - `notes`: `$this->notes`
  - `checklist`: `$this->checklist ?? []`
  - `next_due_date`: `$this->next_due_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/ppe/{id}/inspections`

- **Route Name**: `adventure-parks.ppe.inspections.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\PpeController@storeInspection`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\InspectionRequest`
  - `authorize()`: `return Gate::allows('operate', PpeInspectionLog::class);`
  - **Regole**:
    - `inspection_type`: `['required', Rule::enum(InspectionType::class)]`
    - `outcome`: `['required', Rule::enum(InspectionOutcome::class)]`
    - `inspected_on`: `['required', 'date_format:Y-m-d']`
    - `inspector_name`: `['nullable', 'string', 'max:150']`
    - `inspector_license_number`: `[Rule::requiredIf(fn(): bool => $this->input('inspection_type') === InspectionType::AnnualEn365->value), 'nullable', 'string', 'max:60']`
    - `signature`: `['nullable', 'string', 'max:' . (int) config('adventure_parks.signature_max_length', 700000)]`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `checklist`: `['nullable', 'array', 'max:50']`
    - `checklist.*.key`: `['required', 'string', 'max:60']`
    - `checklist.*.ok`: `['required', 'boolean']`
    - `next_due_date`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:inspected_on']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `ppe_id`: `$this->ppe_asset_id`
  - `inspection_type`: `$this->inspection_type`
  - `outcome`: `$this->outcome`
  - `inspected_on`: `$this->inspected_on->toDateString()`
  - `inspector_name`: `$this->inspector_name`
  - `inspector_license_number`: `$this->inspector_license_number`
  - `signature`: `$this->signature`
  - `notes`: `$this->notes`
  - `checklist`: `$this->checklist ?? []`
  - `next_due_date`: `$this->next_due_date?->toDateString()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->registry->inspect()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/public/size-recommendation`

- **Route Name**: `adventure-parks.public.size-recommendation`
- **Action**: `Modules\AdventureParks\Http\Controllers\PublicWaiverController@recommendation`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SizeRecommendationRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `height_cm`: `['required', 'numeric', 'between:40,250']`
    - `weight_kg`: `['required', 'numeric', 'between:5,300']`

#### Response Schema (Status: 200, 422)
- **Inline Response**: `successResponse(['size' => SizeRecommender::fromConfig()->recommend((float) $data['height_cm'], (float) $data['weight_kg'])->value])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/public/waiver/{token}`

- **Route Name**: `adventure-parks.public.waiver.show`
- **Action**: `Modules\AdventureParks\Http\Controllers\PublicWaiverController@show`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`
- **Query/Input Estratti**:
  - `locale`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 404)
- **Inline Response**: `successResponse($this->waivers->withTicketByToken($token, fn(Ticket $ticket): array => $this->waivers->page($ticket, is_string($locale) ? $locale : null)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->waivers->withTicketByToken()`, `$this->waivers->page()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/public/waiver/{token}/sign`

- **Route Name**: `adventure-parks.public.waiver.sign`
- **Action**: `Modules\AdventureParks\Http\Controllers\PublicWaiverController@sign`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:30,1`

#### Parametri di Route e Query String
- **Route Params**: `token`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SignWaiverRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `signer`: `['required', 'array']`
    - `signer.full_name`: `['required', 'string', 'max:150']`
    - `signer.fiscal_code`: `['required', 'string', 'max:20']`
    - `signer.phone`: `['required', 'string', 'max:40']`
    - `signer.email`: `['required', 'email', 'max:190']`
    - `signer.birth_date`: `['nullable', 'date_format:Y-m-d', 'before:today']`
    - `signer.height_cm`: `['required', 'numeric', 'between:40,250']`
    - `signer.weight_kg`: `['required', 'numeric', 'between:5,300']`
    - `minors`: `['nullable', 'array', 'max:100']`
    - `minors.*.full_name`: `['required', 'string', 'max:150']`
    - `minors.*.birth_date`: `['required', 'date_format:Y-m-d', 'before:today']`
    - `minors.*.height_cm`: `['required', 'numeric', 'between:40,250']`
    - `minors.*.weight_kg`: `['required', 'numeric', 'between:5,300']`
    - `signature_data`: `['required', 'string', 'regex:/^data:image\/(png|jpeg);base64,[A-Za-z0-9+\/=]+$/', 'max:' . (int) config('adventure_parks.signature_max_length', 700000)]`
    - `accepted_rules`: `['required', 'accepted']`
    - `locale`: `['nullable', 'string', Rule::in((array) config('adventure_parks.waiver_locales'))]`

#### Response Schema (Status: 200, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->waivers->withTicketByToken()`, `$this->waivers->sign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/school-bookings`

- **Route Name**: `adventure-parks.school-bookings.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SchoolBookingIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', SchoolBooking::class);`
  - **Regole**:
    - `status`: `['nullable', Rule::enum(SchoolBookingStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/school-bookings`

- **Route Name**: `adventure-parks.school-bookings.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveSchoolBookingRequest`
  - `authorize()`: `return Gate::allows('manage', SchoolBooking::class);`
  - `prepareForValidation()`: `if (!$this->has('split_payment')) {
    $this->merge(['split_payment' => true]);
}`
  - **Regole**:
    - `institute_name`: `['required', 'string', 'max:200']`
    - `mechanographic_code`: `['nullable', 'string', 'max:20']`
    - `ipa_office_code`: `['required', 'string', 'alpha_num', 'size:6']`
    - `cig_code`: `[Rule::requiredIf(fn(): bool => $this->boolean('split_payment')), 'nullable', 'string', 'alpha_num', 'size:10']`
    - `cup_code`: `['nullable', 'string', 'alpha_num', 'size:15']`
    - `split_payment`: `['required', 'boolean']`
    - `visit_date`: `['required', 'date_format:Y-m-d']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'after:start_time']`
    - `workshop_ids`: `['required', 'array', 'min:1', 'max:20']`
    - `workshop_ids.*`: `['uuid', 'distinct']`
    - `picnic_reserved`: `['sometimes', 'boolean']`
    - `paying_students`: `['required', 'integer', 'min:1', 'max:2000']`
    - `disabled_students`: `['nullable', 'integer', 'min:0', 'max:2000']`
    - `accompanying_teachers`: `['nullable', 'integer', 'min:0', 'max:500']`
    - `customer_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/school-bookings/quote`

- **Route Name**: `adventure-parks.school-bookings.quote`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@quote`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SchoolQuoteRequest`
  - `authorize()`: `return Gate::allows('viewAny', SchoolBooking::class);`
  - **Regole**:
    - `paying_students`: `['required', 'integer', 'min:0', 'max:2000']`
    - `disabled_students`: `['nullable', 'integer', 'min:0', 'max:2000']`
    - `accompanying_teachers`: `['nullable', 'integer', 'min:0', 'max:500']`
    - `workshop_ids`: `['nullable', 'array', 'max:20']`
    - `workshop_ids.*`: `['uuid']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->bookings->quote((int) $data['paying_students'], (int) ($data['disabled_students'] ?? 0), (int) ($data['accompanying_teachers'] ?? 0), array_values((array) ($data['workshop_ids'] ?? []))))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->quote()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/school-bookings/{id}`

- **Route Name**: `adventure-parks.school-bookings.show`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->fresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/adventure-parks/school-bookings/{id}`

- **Route Name**: `adventure-parks.school-bookings.update`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveSchoolBookingRequest`
  - `authorize()`: `return Gate::allows('manage', SchoolBooking::class);`
  - `prepareForValidation()`: `if (!$this->has('split_payment')) {
    $this->merge(['split_payment' => true]);
}`
  - **Regole**:
    - `institute_name`: `['required', 'string', 'max:200']`
    - `mechanographic_code`: `['nullable', 'string', 'max:20']`
    - `ipa_office_code`: `['required', 'string', 'alpha_num', 'size:6']`
    - `cig_code`: `[Rule::requiredIf(fn(): bool => $this->boolean('split_payment')), 'nullable', 'string', 'alpha_num', 'size:10']`
    - `cup_code`: `['nullable', 'string', 'alpha_num', 'size:15']`
    - `split_payment`: `['required', 'boolean']`
    - `visit_date`: `['required', 'date_format:Y-m-d']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'after:start_time']`
    - `workshop_ids`: `['required', 'array', 'min:1', 'max:20']`
    - `workshop_ids.*`: `['uuid', 'distinct']`
    - `picnic_reserved`: `['sometimes', 'boolean']`
    - `paying_students`: `['required', 'integer', 'min:1', 'max:2000']`
    - `disabled_students`: `['nullable', 'integer', 'min:0', 'max:2000']`
    - `accompanying_teachers`: `['nullable', 'integer', 'min:0', 'max:500']`
    - `customer_contact_id`: `['nullable', 'uuid', Rule::exists('contacts', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adventure-parks/school-bookings/{id}`

- **Route Name**: `adventure-parks.school-bookings.destroy`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/school-bookings/{id}/complete`

- **Route Name**: `adventure-parks.school-bookings.complete`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\ManageActionRequest`
  - `authorize()`: `return Gate::allows('manage', SchoolBooking::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/school-bookings/{id}/confirm`

- **Route Name**: `adventure-parks.school-bookings.confirm`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@confirm`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\ManageActionRequest`
  - `authorize()`: `return Gate::allows('manage', SchoolBooking::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->confirm()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/school-bookings/{id}/generate-fattura-pa`

- **Route Name**: `adventure-parks.school-bookings.generate-fattura-pa`
- **Action**: `Modules\AdventureParks\Http\Controllers\SchoolBookingController@generateFatturaPa`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\InvoiceActionRequest`
  - `authorize()`: `return Gate::allows('invoice', SchoolBooking::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SchoolBookingResource`
  - `id`: `$this->id`
  - `institute_name`: `$this->institute_name`
  - `mechanographic_code`: `$this->mechanographic_code`
  - `ipa_office_code`: `$this->ipa_office_code`
  - `cig_code`: `$this->cig_code`
  - `cup_code`: `$this->cup_code`
  - `split_payment`: `$this->split_payment`
  - `visit_date`: `$this->visit_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `workshops`: `$this->workshopLines->map(fn(SchoolBookingWorkshop $line): array => ['workshop_id' => $line->workshop_id, 'code' => $line->workshop?->code, 'quantity_students' => $line->quantity_students])->values()->all()`
  - `picnic_reserved`: `$this->picnic_reserved`
  - `picnic_seats`: `$this->picnic_seats`
  - `paying_students`: `$this->paying_students`
  - `disabled_students`: `$this->disabled_students`
  - `accompanying_teachers`: `$this->accompanying_teachers`
  - `free_teachers`: `$this->free_teachers`
  - `charged_teachers`: `$this->charged_teachers`
  - `total_amount`: `(float) $this->total_amount`
  - `vat_rate`: `(float) $this->vat_rate`
  - `status`: `$this->status`
  - `customer_contact_id`: `$this->customer_contact_id`
  - `fattura_invoice_id`: `$this->fattura_invoice_id`
  - `fattura_number`: `$this->fattura_number`
  - `invoiced_at`: `$this->invoiced_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->generateInvoice()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/slots`

- **Route Name**: `adventure-parks.slots.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\SlotController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SlotTemplateResource`
  - `id`: `$this->id`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `duration_minutes`: `$this->window()->durationMinutes()`
  - `wristband_color`: `$this->wristband_color`
  - `weekdays`: `$this->weekdays`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->slots->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/slots`

- **Route Name**: `adventure-parks.slots.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\SlotController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveSlotRequest`
  - `authorize()`: `return Gate::allows('manage', SlotTemplate::class);`
  - **Regole**:
    - `start_time`: `[$required, 'date_format:H:i']`
    - `end_time`: `[$required, 'date_format:H:i', 'after:start_time']`
    - `wristband_color`: `['nullable', 'string', Rule::in((array) config('adventure_parks.wristband_palette'))]`
    - `weekdays`: `['nullable', 'array', 'max:7']`
    - `weekdays.*`: `['integer', 'between:1,7', 'distinct']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SlotTemplateResource`
  - `id`: `$this->id`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `duration_minutes`: `$this->window()->durationMinutes()`
  - `wristband_color`: `$this->wristband_color`
  - `weekdays`: `$this->weekdays`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->slots->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/slots/availability`

- **Route Name**: `adventure-parks.slots.availability`
- **Action**: `Modules\AdventureParks\Http\Controllers\DashboardController@availability`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\DateQueryRequest`
  - `authorize()`: `return Gate::allows('viewAny', Ticket::class);`
  - **Regole**:
    - `date`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `successResponse($this->overview->availability($this->day($request)))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->overview->availability()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/adventure-parks/slots/{id}`

- **Route Name**: `adventure-parks.slots.update`
- **Action**: `Modules\AdventureParks\Http\Controllers\SlotController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveSlotRequest`
  - `authorize()`: `return Gate::allows('manage', SlotTemplate::class);`
  - **Regole**:
    - `start_time`: `[$required, 'date_format:H:i']`
    - `end_time`: `[$required, 'date_format:H:i', 'after:start_time']`
    - `wristband_color`: `['nullable', 'string', Rule::in((array) config('adventure_parks.wristband_palette'))]`
    - `weekdays`: `['nullable', 'array', 'max:7']`
    - `weekdays.*`: `['integer', 'between:1,7', 'distinct']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\SlotTemplateResource`
  - `id`: `$this->id`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `duration_minutes`: `$this->window()->durationMinutes()`
  - `wristband_color`: `$this->wristband_color`
  - `weekdays`: `$this->weekdays`
  - `is_active`: `$this->is_active`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->slots->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adventure-parks/slots/{id}`

- **Route Name**: `adventure-parks.slots.destroy`
- **Action**: `Modules\AdventureParks\Http\Controllers\SlotController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->slots->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/tickets`

- **Route Name**: `adventure-parks.tickets.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\TicketIndexRequest`
  - `authorize()`: `return Gate::allows('viewAny', Ticket::class);`
  - **Regole**:
    - `date`: `['nullable', 'date_format:Y-m-d']`
    - `status`: `['nullable', Rule::enum(TicketStatus::class)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->booking->list()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets`

- **Route Name**: `adventure-parks.tickets.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\BookTicketRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`
  - **Regole**:
    - `slot_id`: `['required', 'uuid', Rule::exists('adv_slot_templates', 'id')->where('tenant_id', $tenantId)->whereNull('deleted_at')]`
    - `slot_date`: `['required', 'date_format:Y-m-d']`
    - `contact_name`: `['required', 'string', 'max:150']`
    - `contact_email`: `['nullable', 'email', 'max:190']`
    - `contact_phone`: `['nullable', 'string', 'max:40']`
    - `payment_status`: `['nullable', Rule::enum(PaymentStatus::class)]`
    - `lines`: `['required', 'array', 'min:1', 'max:8']`
    - `lines.*.size`: `['required', 'string', Rule::in(SlotAvailabilityService::BOOKABLE_SIZES)]`
    - `lines.*.quantity`: `['required', 'integer', 'min:1', 'max:200']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->booking->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/tickets/by-code/{codeOrToken}`

- **Route Name**: `adventure-parks.tickets.by-code`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@byCode`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `codeOrToken`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->booking->findByCodeOrToken()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/tickets/{id}`

- **Route Name**: `adventure-parks.tickets.show`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->booking->fresh()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets/{id}/assign-ppe`

- **Route Name**: `adventure-parks.tickets.assign-ppe`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@assignPpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\AssignPpeRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`
  - **Regole**:
    - `participant_id`: `['required', 'uuid']`
    - `barcode`: `['required', 'string', 'max:60']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->desk->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets/{id}/briefing`

- **Route Name**: `adventure-parks.tickets.briefing`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@briefing`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\BriefingRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`
  - **Regole**:
    - `instructor_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->desk->completeBriefing()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets/{id}/no-show`

- **Route Name**: `adventure-parks.tickets.no-show`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@noShow`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\OperateActionRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->desk->noShow()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets/{id}/return-ppe`

- **Route Name**: `adventure-parks.tickets.return-ppe`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@returnPpe`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\ReturnPpeRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`
  - **Regole**:
    - `barcodes`: `['nullable', 'array', 'max:200']`
    - `barcodes.*`: `['string', 'max:60']`
    - `usage_hours`: `['nullable', 'numeric', 'min:0', 'max:24']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->desk->returnPpe()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/tickets/{id}/start-course`

- **Route Name**: `adventure-parks.tickets.start-course`
- **Action**: `Modules\AdventureParks\Http\Controllers\TicketController@startCourse`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\OperateActionRequest`
  - `authorize()`: `return Gate::allows('operate', Ticket::class);`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\TicketResource`
  - `id`: `$this->id`
  - `booking_code`: `$this->booking_code`
  - `public_token`: `$this->public_token`
  - `slot_date`: `$this->slot_date->toDateString()`
  - `slot`: `['id' => $this->slot_template_id, 'start_time' => $this->start_time, 'end_time' => $this->end_time, 'wristband_color' => $this->wristband_color]`
  - `contact_name`: `$this->contact_name`
  - `contact_email`: `$this->contact_email`
  - `contact_phone`: `$this->contact_phone`
  - `headcount`: `$this->headcount`
  - `lines`: `$this->lines->map(fn($line): array => ['size' => $line->size, 'quantity' => $line->quantity])->values()->all()`
  - `participants`: `$this->participants->map(fn(TicketParticipant $participant): array => ['id' => $participant->id, 'full_name' => $participant->full_name, 'is_minor' => $participant->is_minor, 'birth_date' => $participant->birth_date?->toDateString(), 'height_cm' => $participant->height_cm === null ? null : (float) $participant->height_cm, 'weight_kg' => $participant->weight_kg === null ? null : (float) $participant->weight_kg, 'size' => $participant->size, 'assignments' => $participant->assignments->map(fn(TicketPpeAssignment $assignment): array => ['id' => $assignment->id, 'ppe_id' => $assignment->ppe_asset_id, 'serial_code' => $assignment->asset?->serial_code, 'category' => $assignment->asset?->category, 'assigned_at' => $assignment->assigned_at->toIso8601String(), 'returned_at' => $assignment->returned_at?->toIso8601String()])->values()->all()])->values()->all()`
  - `wristband_color`: `$this->wristband_color`
  - `payment_status`: `$this->payment_status`
  - `status`: `$this->status`
  - `waiver_signed`: `$this->waiver !== null`
  - `waiver_url_path`: `'/waiver/' . $this->public_token`
  - `briefing_completed`: `$this->waiver?->briefing_completed_at !== null`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->desk->startCourse()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/adventure-parks/workshops`

- **Route Name**: `adventure-parks.workshops.index`
- **Action**: `Modules\AdventureParks\Http\Controllers\WorkshopController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\WorkshopResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `duration_minutes`: `$this->duration_minutes`
  - `max_participants`: `$this->max_participants`
  - `price_per_student`: `(float) $this->price_per_student`
  - `is_active`: `$this->is_active`
  - `name`: `$this->localizedName(app()->getLocale())`
  - `name_translations`: `$this->name_translations ?? []`
  - `description_translations`: `$this->description_translations ?? []`
  - `is_standard`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogue->all()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/adventure-parks/workshops`

- **Route Name**: `adventure-parks.workshops.store`
- **Action**: `Modules\AdventureParks\Http\Controllers\WorkshopController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveWorkshopRequest`
  - `authorize()`: `return Gate::allows('manage', EducationalWorkshop::class);`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'regex:/^[A-Za-z0-9_]{2,40}$/'] : ['prohibited']`
    - `duration_minutes`: `[$required, 'integer', 'between:10,720']`
    - `max_participants`: `[$required, 'integer', 'between:1,500']`
    - `price_per_student`: `[$required, 'numeric', 'min:0', 'max:9999']`
    - `name_translations`: `['nullable', 'array']`
    - `name_translations.*`: `['nullable', 'string', 'max:150']`
    - `description_translations`: `['nullable', 'array']`
    - `description_translations.*`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\WorkshopResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `duration_minutes`: `$this->duration_minutes`
  - `max_participants`: `$this->max_participants`
  - `price_per_student`: `(float) $this->price_per_student`
  - `is_active`: `$this->is_active`
  - `name`: `$this->localizedName(app()->getLocale())`
  - `name_translations`: `$this->name_translations ?? []`
  - `description_translations`: `$this->description_translations ?? []`
  - `is_standard`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogue->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/adventure-parks/workshops/{id}`

- **Route Name**: `adventure-parks.workshops.update`
- **Action**: `Modules\AdventureParks\Http\Controllers\WorkshopController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\AdventureParks\Http\Requests\SaveWorkshopRequest`
  - `authorize()`: `return Gate::allows('manage', EducationalWorkshop::class);`
  - **Regole**:
    - `code`: `$creating ? ['required', 'string', 'regex:/^[A-Za-z0-9_]{2,40}$/'] : ['prohibited']`
    - `duration_minutes`: `[$required, 'integer', 'between:10,720']`
    - `max_participants`: `[$required, 'integer', 'between:1,500']`
    - `price_per_student`: `[$required, 'numeric', 'min:0', 'max:9999']`
    - `name_translations`: `['nullable', 'array']`
    - `name_translations.*`: `['nullable', 'string', 'max:150']`
    - `description_translations`: `['nullable', 'array']`
    - `description_translations.*`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\AdventureParks\Http\Resources\WorkshopResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `duration_minutes`: `$this->duration_minutes`
  - `max_participants`: `$this->max_participants`
  - `price_per_student`: `(float) $this->price_per_student`
  - `is_active`: `$this->is_active`
  - `name`: `$this->localizedName(app()->getLocale())`
  - `name_translations`: `$this->name_translations ?? []`
  - `description_translations`: `$this->description_translations ?? []`
  - `is_standard`: `$this->tenant_id === null`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogue->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/adventure-parks/workshops/{id}`

- **Route Name**: `adventure-parks.workshops.destroy`
- **Action**: `Modules\AdventureParks\Http\Controllers\WorkshopController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:adventure_parks`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **Inline Response**: `successResponse(null, $this->message('deleted'))`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->catalogue->delete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

