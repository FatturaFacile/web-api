# Modulo: VISITORS

Totale endpoint: **19**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `POST` | `/api/v1/visitor-kiosk/check-in` | `api.v1.visitor-kiosk.check-in` | `Modules\Visitors\Http\Controllers\KioskApiController@checkIn` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk` |
| `POST` | `/api/v1/visitor-kiosk/check-out` | `api.v1.visitor-kiosk.check-out` | `Modules\Visitors\Http\Controllers\KioskApiController@checkOut` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk` |
| `GET|HEAD` | `/api/v1/visitor-kiosk/expected` | `api.v1.visitor-kiosk.expected` | `Modules\Visitors\Http\Controllers\KioskApiController@expected` | `api, App\Http\Middleware\SetLocale, Illuminate\Routing\Middleware\ThrottleRequests:60,1, Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk` |
| `GET|HEAD` | `/api/v1/visitors/kiosks` | `api.v1.visitors.kiosks.index` | `Modules\Visitors\Http\Controllers\KioskController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/kiosks` | `api.v1.visitors.kiosks.store` | `Modules\Visitors\Http\Controllers\KioskController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `DELETE` | `/api/v1/visitors/kiosks/{id}` | `api.v1.visitors.kiosks.destroy` | `Modules\Visitors\Http\Controllers\KioskController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/kiosks/{id}/rotate-secret` | `api.v1.visitors.kiosks.rotate` | `Modules\Visitors\Http\Controllers\KioskController@rotate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `GET|HEAD` | `/api/v1/visitors/on-site` | `api.v1.visitors.on-site` | `Modules\Visitors\Http\Controllers\VisitController@onSite` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `GET|HEAD` | `/api/v1/visitors/visitors` | `api.v1.visitors.visitors.index` | `Modules\Visitors\Http\Controllers\VisitorController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/visitors` | `api.v1.visitors.visitors.store` | `Modules\Visitors\Http\Controllers\VisitorController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `GET|HEAD` | `/api/v1/visitors/visitors/{id}` | `api.v1.visitors.visitors.show` | `Modules\Visitors\Http\Controllers\VisitorController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `PUT` | `/api/v1/visitors/visitors/{id}` | `api.v1.visitors.visitors.update` | `Modules\Visitors\Http\Controllers\VisitorController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `DELETE` | `/api/v1/visitors/visitors/{id}` | `api.v1.visitors.visitors.destroy` | `Modules\Visitors\Http\Controllers\VisitorController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `GET|HEAD` | `/api/v1/visitors/visits` | `api.v1.visitors.visits.index` | `Modules\Visitors\Http\Controllers\VisitController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/visits` | `api.v1.visitors.visits.store` | `Modules\Visitors\Http\Controllers\VisitController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `GET|HEAD` | `/api/v1/visitors/visits/{id}` | `api.v1.visitors.visits.show` | `Modules\Visitors\Http\Controllers\VisitController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/visits/{id}/cancel` | `api.v1.visitors.visits.cancel` | `Modules\Visitors\Http\Controllers\VisitController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/visits/{id}/check-in` | `api.v1.visitors.visits.check-in` | `Modules\Visitors\Http\Controllers\VisitController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |
| `POST` | `/api/v1/visitors/visits/{id}/check-out` | `api.v1.visitors.visits.check-out` | `Modules\Visitors\Http\Controllers\VisitController@checkOut` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `POST /api/v1/visitor-kiosk/check-in`

- **Route Name**: `api.v1.visitor-kiosk.check-in`
- **Action**: `Modules\Visitors\Http\Controllers\KioskApiController@checkIn`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\KioskCheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `visit_id`: `['required_without:visitor', 'nullable', 'uuid', $this->tenantOwns('visitor_visits')->where('status', VisitorVisit::Expected)]`
    - `visitor`: `['required_without:visit_id', 'nullable', 'array']`
    - `visitor.first_name`: `['required_with:visitor', 'string', 'max:100']`
    - `visitor.last_name`: `['required_with:visitor', 'string', 'max:100']`
    - `visitor.company_name`: `['nullable', 'string', 'max:150']`
    - `visitor.email`: `['nullable', 'email', 'max:255']`
    - `visitor.phone`: `['nullable', 'string', 'max:40']`
    - `host_user_id`: `['required_with:visitor', 'nullable', 'uuid', $this->tenantMember()]`
    - `purpose`: `['nullable', 'string', 'max:500']`
    - `badge_number`: `['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/']`
  - **Messaggi Custom**: `visit_id.exists => __('visitors_errors.visit.not_expected_here')`

#### Response Schema (Status: 201, 404, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskVisitResource`
  - `id`: `$this->id`
  - `visitor_name`: `$this->visitor?->kioskName()`
  - `host_name`: `$this->host?->name`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->visits->checkIn()`, `$this->visits->walkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/visitor-kiosk/check-out`

- **Route Name**: `api.v1.visitor-kiosk.check-out`
- **Action**: `Modules\Visitors\Http\Controllers\KioskApiController@checkOut`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\KioskCheckOutRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `badge_number`: `['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/']`

#### Response Schema (Status: 200, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskVisitResource`
  - `id`: `$this->id`
  - `visitor_name`: `$this->visitor?->kioskName()`
  - `host_name`: `$this->host?->name`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->visits->checkOutByBadge()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitor-kiosk/expected`

- **Route Name**: `api.v1.visitor-kiosk.expected`
- **Action**: `Modules\Visitors\Http\Controllers\KioskApiController@expected`
- **Middleware**: `api`, `App\Http\Middleware\SetLocale`, `Illuminate\Routing\Middleware\ThrottleRequests:60,1`, `Modules\Visitors\Http\Middleware\AuthenticateVisitorKiosk`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskVisitResource`
  - `id`: `$this->id`
  - `visitor_name`: `$this->visitor?->kioskName()`
  - `host_name`: `$this->host?->name`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['visitor', 'host']`
- **Matrice Branch & Edge Case da Testare**:
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/kiosks`

- **Route Name**: `api.v1.visitors.kiosks.index`
- **Action**: `Modules\Visitors\Http\Controllers\KioskController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `device_key`: `$this->device_key`
  - `is_active`: `$this->is_active`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `secret`: `$this->when($this->secret !== null, $this->secret)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageKiosks', VisitorKiosk::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/kiosks`

- **Route Name**: `api.v1.visitors.kiosks.store`
- **Action**: `Modules\Visitors\Http\Controllers\KioskController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\KioskRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `name`: `['required', 'string', 'max:100']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `device_key`: `$this->device_key`
  - `is_active`: `$this->is_active`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `secret`: `$this->when($this->secret !== null, $this->secret)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageKiosks', VisitorKiosk::class`
- **Service / Action Calls**: `$this->kiosks->register()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/visitors/kiosks/{id}`

- **Route Name**: `api.v1.visitors.kiosks.destroy`
- **Action**: `Modules\Visitors\Http\Controllers\KioskController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageKiosks', $kiosk`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `POST /api/v1/visitors/kiosks/{id}/rotate-secret`

- **Route Name**: `api.v1.visitors.kiosks.rotate`
- **Action**: `Modules\Visitors\Http\Controllers\KioskController@rotate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Visitors\Http\Resources\KioskResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `device_key`: `$this->device_key`
  - `is_active`: `$this->is_active`
  - `last_seen_at`: `$this->last_seen_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `secret`: `$this->when($this->secret !== null, $this->secret)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manageKiosks', $kiosk`
- **Service / Action Calls**: `$this->kiosks->rotateSecret()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/on-site`

- **Route Name**: `api.v1.visitors.on-site`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@onSite`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'receive', VisitorVisit::class`
- **Service / Action Calls**: `$this->visits->onSite()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/visitors`

- **Route Name**: `api.v1.visitors.visitors.index`
- **Action**: `Modules\Visitors\Http\Controllers\VisitorController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **Query/Input Estratti**:
  - `contact_id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `company_name`: `$this->company_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
  - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', Visitor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/visitors`

- **Route Name**: `api.v1.visitors.visitors.store`
- **Action**: `Modules\Visitors\Http\Controllers\VisitorController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\VisitorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `first_name`: `[$presence, 'string', 'max:100']`
    - `last_name`: `[$presence, 'string', 'max:100']`
    - `company_name`: `['nullable', 'string', 'max:150']`
    - `email`: `['nullable', 'email', 'max:255']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `document_number`: `['nullable', 'string', 'max:50']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `company_name`: `$this->company_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
  - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'receive', Visitor::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/visitors/{id}`

- **Route Name**: `api.v1.visitors.visitors.show`
- **Action**: `Modules\Visitors\Http\Controllers\VisitorController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `company_name`: `$this->company_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
  - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $visitor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/visitors/visitors/{id}`

- **Route Name**: `api.v1.visitors.visitors.update`
- **Action**: `Modules\Visitors\Http\Controllers\VisitorController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\VisitorRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `first_name`: `[$presence, 'string', 'max:100']`
    - `last_name`: `[$presence, 'string', 'max:100']`
    - `company_name`: `['nullable', 'string', 'max:150']`
    - `email`: `['nullable', 'email', 'max:255']`
    - `phone`: `['nullable', 'string', 'max:40']`
    - `document_number`: `['nullable', 'string', 'max:50']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitorResource`
  - `id`: `$this->id`
  - `contact_id`: `$this->contact_id`
  - `first_name`: `$this->first_name`
  - `last_name`: `$this->last_name`
  - `full_name`: `$this->fullName()`
  - `company_name`: `$this->company_name`
  - `email`: `$this->email`
  - `phone`: `$this->phone`
  - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
  - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'update', $visitor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/visitors/visitors/{id}`

- **Route Name**: `api.v1.visitors.visitors.destroy`
- **Action**: `Modules\Visitors\Http\Controllers\VisitorController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'delete', $visitor`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/visits`

- **Route Name**: `api.v1.visitors.visits.index`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `date`: `['nullable', 'date_format:Y-m-d']`
  - `status`: `['nullable', Rule::in(VisitorVisit::Statuses)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', VisitorVisit::class`
- **Eager Loading (`with`/`load`)**: `['visitor', 'host']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/visits`

- **Route Name**: `api.v1.visitors.visits.store`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\VisitRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `visitor_id`: `['required_without:visitor', 'nullable', 'uuid', $this->tenantOwns('visitors')]`
    - `visitor`: `['required_without:visitor_id', 'nullable', 'array']`
    - `visitor.contact_id`: `['nullable', 'uuid', $this->tenantExists('contacts')]`
    - `visitor.first_name`: `['required_with:visitor', 'string', 'max:100']`
    - `visitor.last_name`: `['required_with:visitor', 'string', 'max:100']`
    - `visitor.company_name`: `['nullable', 'string', 'max:150']`
    - `visitor.email`: `['nullable', 'email', 'max:255']`
    - `visitor.phone`: `['nullable', 'string', 'max:40']`
    - `host_user_id`: `['required', 'uuid', $this->tenantMember()]`
    - `expected_at`: `['required', 'date']`
    - `expected_until`: `['nullable', 'date', 'after:expected_at']`
    - `purpose`: `['nullable', 'string', 'max:500']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', VisitorVisit::class`
- **Service / Action Calls**: `$this->visits->expect()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if (!$policy->isReception($request->user()) && (string) $data['host_user_id'] !== (string) $request->user()->id)`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/visitors/visits/{id}`

- **Route Name**: `api.v1.visitors.visits.show`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $visit`
- **Eager Loading (`with`/`load`)**: `['visitor', 'host']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/visits/{id}/cancel`

- **Route Name**: `api.v1.visitors.visits.cancel`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancel', $visit`
- **Service / Action Calls**: `$this->visits->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/visits/{id}/check-in`

- **Route Name**: `api.v1.visitors.visits.check-in`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Visitors\Http\Requests\CheckInRequest`
  - `authorize()`: `return true;`
  - **Regole**:
    - `badge_number`: `['required', 'string', 'max:30', 'regex:/^[A-Za-z0-9._-]+$/']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'receive', $visit`
- **Service / Action Calls**: `$this->visits->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/visitors/visits/{id}/check-out`

- **Route Name**: `api.v1.visitors.visits.check-out`
- **Action**: `Modules\Visitors\Http\Controllers\VisitController@checkOut`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:visitors`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Visitors\Http\Resources\VisitResource`
  - `id`: `$this->id`
  - `visitor_id`: `$this->visitor_id`
  - `visitor`: `new VisitorResource($this->whenLoaded('visitor'))`
  - `host_user_id`: `$this->host_user_id`
  - `host`: `$this->whenLoaded('host', fn(): ?array => $this->host === null ? null : ['id' => $this->host->id, 'name' => $this->host->name])`
  - `expected_at`: `$this->expected_at?->toIso8601String()`
  - `expected_until`: `$this->expected_until?->toIso8601String()`
  - `purpose`: `$this->purpose`
  - `status`: `$this->status`
  - `badge_number`: `$this->badge_number`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `checked_out_at`: `$this->checked_out_at?->toIso8601String()`
  - `kiosk_id`: `$this->kiosk_id`
  - `host_notified_at`: `$this->host_notified_at?->toIso8601String()`
  - **Nested Resource `Modules\Visitors\Http\Resources\VisitorResource`**:
    - `id`: `$this->id`
    - `contact_id`: `$this->contact_id`
    - `first_name`: `$this->first_name`
    - `last_name`: `$this->last_name`
    - `full_name`: `$this->fullName()`
    - `company_name`: `$this->company_name`
    - `email`: `$this->email`
    - `phone`: `$this->phone`
    - `has_document`: `$this->document_number !== null && $this->document_number !== ''`
    - `last_visit_at`: `$this->last_visit_at?->toIso8601String()`
    - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'receive', $visit`
- **Service / Action Calls**: `$this->visits->checkOut()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

