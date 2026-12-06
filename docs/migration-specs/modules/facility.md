# Modulo: FACILITY

Totale endpoint: **61**

## 1. Tabella Riepilogativa Endpoint

| Metodo | URI | Nome Rotta | Controller@Metodo | Middleware / Policy |
|---|---|---|---|---|
| `GET|HEAD` | `/api/v1/facility/booking-rules` | `api.v1.facility.booking-rules.index` | `Modules\Facility\Http\Controllers\BookingRuleController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/booking-rules/{kind}` | `api.v1.facility.booking-rules.update` | `Modules\Facility\Http\Controllers\BookingRuleController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/booking-series` | `api.v1.facility.booking-series.index` | `Modules\Facility\Http\Controllers\BookingSeriesController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/booking-series` | `api.v1.facility.booking-series.store` | `Modules\Facility\Http\Controllers\BookingSeriesController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/booking-series/{id}` | `api.v1.facility.booking-series.show` | `Modules\Facility\Http\Controllers\BookingSeriesController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/booking-series/{id}/cancel` | `api.v1.facility.booking-series.cancel` | `Modules\Facility\Http\Controllers\BookingSeriesController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/bookings` | `api.v1.facility.bookings.index` | `Modules\Facility\Http\Controllers\BookingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/bookings` | `api.v1.facility.bookings.store` | `Modules\Facility\Http\Controllers\BookingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/bookings/check` | `api.v1.facility.bookings.check` | `Modules\Facility\Http\Controllers\BookingController@check` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/bookings/{id}` | `api.v1.facility.bookings.show` | `Modules\Facility\Http\Controllers\BookingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/bookings/{id}/cancel` | `api.v1.facility.bookings.cancel` | `Modules\Facility\Http\Controllers\BookingController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/bookings/{id}/check-in` | `api.v1.facility.bookings.check-in` | `Modules\Facility\Http\Controllers\BookingController@checkIn` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/buildings` | `api.v1.facility.buildings.index` | `Modules\Facility\Http\Controllers\BuildingController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/buildings` | `api.v1.facility.buildings.store` | `Modules\Facility\Http\Controllers\BuildingController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/buildings/{id}` | `api.v1.facility.buildings.show` | `Modules\Facility\Http\Controllers\BuildingController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/buildings/{id}` | `api.v1.facility.buildings.update` | `Modules\Facility\Http\Controllers\BuildingController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `DELETE` | `/api/v1/facility/buildings/{id}` | `api.v1.facility.buildings.destroy` | `Modules\Facility\Http\Controllers\BuildingController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/buildings/{id}/tree` | `api.v1.facility.buildings.tree` | `Modules\Facility\Http\Controllers\SpaceController@tree` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/inspection-templates` | `api.v1.facility.inspection-templates.index` | `Modules\Facility\Http\Controllers\InspectionTemplateController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/inspection-templates` | `api.v1.facility.inspection-templates.store` | `Modules\Facility\Http\Controllers\InspectionTemplateController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/inspection-templates/generate` | `api.v1.facility.inspection-templates.generate` | `Modules\Facility\Http\Controllers\InspectionTemplateController@generate` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/inspection-templates/{id}` | `api.v1.facility.inspection-templates.show` | `Modules\Facility\Http\Controllers\InspectionTemplateController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/inspection-templates/{id}` | `api.v1.facility.inspection-templates.update` | `Modules\Facility\Http\Controllers\InspectionTemplateController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `DELETE` | `/api/v1/facility/inspection-templates/{id}` | `api.v1.facility.inspection-templates.destroy` | `Modules\Facility\Http\Controllers\InspectionTemplateController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/inspections` | `api.v1.facility.inspections.index` | `Modules\Facility\Http\Controllers\InspectionController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/inspections/{id}` | `api.v1.facility.inspections.show` | `Modules\Facility\Http\Controllers\InspectionController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/inspections/{id}/cancel` | `api.v1.facility.inspections.cancel` | `Modules\Facility\Http\Controllers\InspectionController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/inspections/{id}/complete` | `api.v1.facility.inspections.complete` | `Modules\Facility\Http\Controllers\InspectionController@complete` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/inspections/{id}/start` | `api.v1.facility.inspections.start` | `Modules\Facility\Http\Controllers\InspectionController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/meters` | `api.v1.facility.meters.index` | `Modules\Facility\Http\Controllers\MeterController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/meters` | `api.v1.facility.meters.store` | `Modules\Facility\Http\Controllers\MeterController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/meters/summary` | `api.v1.facility.meters.summary` | `Modules\Facility\Http\Controllers\MeterController@summary` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/meters/{id}` | `api.v1.facility.meters.show` | `Modules\Facility\Http\Controllers\MeterController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/meters/{id}` | `api.v1.facility.meters.update` | `Modules\Facility\Http\Controllers\MeterController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `DELETE` | `/api/v1/facility/meters/{id}` | `api.v1.facility.meters.destroy` | `Modules\Facility\Http\Controllers\MeterController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/meters/{id}/readings` | `api.v1.facility.meters.readings.index` | `Modules\Facility\Http\Controllers\MeterController@readings` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/meters/{id}/readings` | `api.v1.facility.meters.readings.store` | `Modules\Facility\Http\Controllers\MeterController@recordReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `DELETE` | `/api/v1/facility/meters/{id}/readings/{readingId}` | `api.v1.facility.meters.readings.destroy` | `Modules\Facility\Http\Controllers\MeterController@deleteReading` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/overview` | `api.v1.facility.overview` | `Modules\Facility\Http\Controllers\OverviewController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/service-requests` | `api.v1.facility.service-requests.index` | `Modules\Facility\Http\Controllers\ServiceRequestController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests` | `api.v1.facility.service-requests.store` | `Modules\Facility\Http\Controllers\ServiceRequestController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/service-requests/board` | `api.v1.facility.service-requests.board` | `Modules\Facility\Http\Controllers\ServiceRequestController@board` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/service-requests/{id}` | `api.v1.facility.service-requests.show` | `Modules\Facility\Http\Controllers\ServiceRequestController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/service-requests/{id}` | `api.v1.facility.service-requests.update` | `Modules\Facility\Http\Controllers\ServiceRequestController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/assign` | `api.v1.facility.service-requests.assign` | `Modules\Facility\Http\Controllers\ServiceRequestController@assign` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/cancel` | `api.v1.facility.service-requests.cancel` | `Modules\Facility\Http\Controllers\ServiceRequestController@cancel` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/close` | `api.v1.facility.service-requests.close` | `Modules\Facility\Http\Controllers\ServiceRequestController@close` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/service-requests/{id}/comments` | `api.v1.facility.service-requests.comments.index` | `Modules\Facility\Http\Controllers\ServiceRequestController@comments` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/comments` | `api.v1.facility.service-requests.comments.store` | `Modules\Facility\Http\Controllers\ServiceRequestController@addComment` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/hold` | `api.v1.facility.service-requests.hold` | `Modules\Facility\Http\Controllers\ServiceRequestController@hold` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/link-work-order` | `api.v1.facility.service-requests.link-work-order` | `Modules\Facility\Http\Controllers\ServiceRequestController@linkWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/raise-work-order` | `api.v1.facility.service-requests.raise-work-order` | `Modules\Facility\Http\Controllers\ServiceRequestController@raiseWorkOrder` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/reopen` | `api.v1.facility.service-requests.reopen` | `Modules\Facility\Http\Controllers\ServiceRequestController@reopen` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/resolve` | `api.v1.facility.service-requests.resolve` | `Modules\Facility\Http\Controllers\ServiceRequestController@resolve` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/service-requests/{id}/start` | `api.v1.facility.service-requests.start` | `Modules\Facility\Http\Controllers\ServiceRequestController@start` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/spaces` | `api.v1.facility.spaces.index` | `Modules\Facility\Http\Controllers\SpaceController@index` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `POST` | `/api/v1/facility/spaces` | `api.v1.facility.spaces.store` | `Modules\Facility\Http\Controllers\SpaceController@store` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/spaces/available` | `api.v1.facility.spaces.available` | `Modules\Facility\Http\Controllers\SpaceController@available` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `GET|HEAD` | `/api/v1/facility/spaces/{id}` | `api.v1.facility.spaces.show` | `Modules\Facility\Http\Controllers\SpaceController@show` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `PUT` | `/api/v1/facility/spaces/{id}` | `api.v1.facility.spaces.update` | `Modules\Facility\Http\Controllers\SpaceController@update` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |
| `DELETE` | `/api/v1/facility/spaces/{id}` | `api.v1.facility.spaces.destroy` | `Modules\Facility\Http\Controllers\SpaceController@destroy` | `api, Illuminate\Auth\Middleware\Authenticate:sanctum, tenant, App\Http\Middleware\SetLocale, Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility` |

---

## 2. Dettaglio Endpoint (Contratto 1:1 & Matrice Branch)

### `GET|HEAD /api/v1/facility/booking-rules`

- **Route Name**: `api.v1.facility.booking-rules.index`
- **Action**: `Modules\Facility\Http\Controllers\BookingRuleController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => array_map(fn(string $kind): array => ['space_kind' => $kind, ...$this->bookings->rulesFor($kind), 'customized' => in_array($kind, $customized, true)], FacilitySpace::BookableKinds)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityBookingRule::class`
- **Service / Action Calls**: `$this->bookings->rulesFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/booking-rules/{kind}`

- **Route Name**: `api.v1.facility.booking-rules.update`
- **Action**: `Modules\Facility\Http\Controllers\BookingRuleController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `kind`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BookingRuleRequest`
  - **Regole**:
    - `max_bookings_per_user_per_day`: `['nullable', 'integer', 'min:1', 'max:50']`
    - `max_minutes_per_booking`: `['nullable', 'integer', 'min:15', 'max:10080']`
    - `max_advance_days`: `['nullable', 'integer', 'min:0', 'max:730']`
    - `checkin_grace_minutes`: `['required', 'integer', 'min:0', 'max:240']`
    - `requires_checkin`: `['required', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingRuleResource`
  - `id`: `$this->id`
  - `space_kind`: `$this->space_kind`
  - `max_bookings_per_user_per_day`: `$this->max_bookings_per_user_per_day`
  - `max_minutes_per_booking`: `$this->max_minutes_per_booking`
  - `max_advance_days`: `$this->max_advance_days`
  - `checkin_grace_minutes`: `$this->checkin_grace_minutes`
  - `requires_checkin`: `$this->requires_checkin`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilityBookingRule::class`
- **Service / Action Calls**: `$this->bookings->saveRule()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/booking-series`

- **Route Name**: `api.v1.facility.booking-series.index`
- **Action**: `Modules\Facility\Http\Controllers\BookingSeriesController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mine`
  - `status`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingSeriesResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `user_id`: `$this->user_id`
  - `title`: `$this->title`
  - `recurrence`: `$this->recurrence`
  - `weekdays`: `$this->weekdays`
  - `start_date`: `$this->start_date->toDateString()`
  - `until_date`: `$this->until_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `status`: `$this->status`
  - `occurrences`: `$this->occurrences`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityBookingSeries::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/booking-series`

- **Route Name**: `api.v1.facility.booking-series.store`
- **Action**: `Modules\Facility\Http\Controllers\BookingSeriesController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BookingSeriesRequest`
  - **Regole**:
    - `space_id`: `['required', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `recurrence`: `['required', Rule::in(FacilityBookingSeries::Recurrences)]`
    - `weekdays`: `['required_if:recurrence,weekly', 'nullable', 'array', 'min:1', 'max:7']`
    - `weekdays.*`: `['integer', 'between:1,7', 'distinct']`
    - `start_date`: `['required', 'date_format:Y-m-d']`
    - `until_date`: `['required', 'date_format:Y-m-d', 'after_or_equal:start_date']`
    - `start_time`: `['required', 'date_format:H:i']`
    - `end_time`: `['required', 'date_format:H:i', 'after:start_time']`
    - `title`: `['nullable', 'string', 'max:150']`
    - `skip_conflicts`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingSeriesResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `user_id`: `$this->user_id`
  - `title`: `$this->title`
  - `recurrence`: `$this->recurrence`
  - `weekdays`: `$this->weekdays`
  - `start_date`: `$this->start_date->toDateString()`
  - `until_date`: `$this->until_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `status`: `$this->status`
  - `occurrences`: `$this->occurrences`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FacilityBookingSeries::class`
- **Service / Action Calls**: `$this->bookings->createSeries()`
- **Matrice Branch & Edge Case da Testare**:
  - Branch: `if ($userId !== $this->actorId() && !app(FacilityPolicy::class)->manage($this->actor()))`
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/booking-series/{id}`

- **Route Name**: `api.v1.facility.booking-series.show`
- **Action**: `Modules\Facility\Http\Controllers\BookingSeriesController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingSeriesResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `user_id`: `$this->user_id`
  - `title`: `$this->title`
  - `recurrence`: `$this->recurrence`
  - `weekdays`: `$this->weekdays`
  - `start_date`: `$this->start_date->toDateString()`
  - `until_date`: `$this->until_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `status`: `$this->status`
  - `occurrences`: `$this->occurrences`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $series`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/booking-series/{id}/cancel`

- **Route Name**: `api.v1.facility.booking-series.cancel`
- **Action**: `Modules\Facility\Http\Controllers\BookingSeriesController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\CancelBookingRequest`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingSeriesResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `user_id`: `$this->user_id`
  - `title`: `$this->title`
  - `recurrence`: `$this->recurrence`
  - `weekdays`: `$this->weekdays`
  - `start_date`: `$this->start_date->toDateString()`
  - `until_date`: `$this->until_date->toDateString()`
  - `start_time`: `$this->start_time`
  - `end_time`: `$this->end_time`
  - `status`: `$this->status`
  - `occurrences`: `$this->occurrences`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->bookings->cancelSeries()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/bookings`

- **Route Name**: `api.v1.facility.bookings.index`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mine`
  - `active`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d', 'after_or_equal:from']`
  - `space_id`: `['nullable', 'uuid']`
  - `building_id`: `['nullable', 'uuid']`
  - `member_id`: `['nullable', 'uuid']`
  - `status`: `['nullable', Rule::in(FacilityBooking::Statuses)]`
  - `mine`: `['nullable', 'boolean']`
  - `active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityBooking::class`
- **Eager Loading (`with`/`load`)**: `['user:id,name', 'space:id,building_id,kind,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/bookings`

- **Route Name**: `api.v1.facility.bookings.store`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BookingRequest`
  - **Regole**:
    - `space_id`: `['required', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `title`: `['nullable', 'string', 'max:150']`
    - `attendees`: `['nullable', 'integer', 'min:1', 'max:1000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FacilityBooking::class`
- **Eager Loading (`with`/`load`)**: `['user:id,name', 'space:id,building_id,kind,code,name']`
- **Service / Action Calls**: `$this->bookings->book()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/facility/bookings/check`

- **Route Name**: `api.v1.facility.bookings.check`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@check`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BookingCheckRequest`
  - **Regole**:
    - `space_id`: `['required', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `user_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `booking_id`: `['nullable', 'uuid', $this->tenantOwns('fac_bookings')]`
    - `starts_at`: `['required', 'date']`
    - `ends_at`: `['required', 'date', 'after:starts_at']`
    - `attendees`: `['nullable', 'integer', 'min:1', 'max:1000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FacilityBooking::class`
- **Service / Action Calls**: `$this->bookings->check()`, `$this->bookings->rulesFor()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/bookings/{id}`

- **Route Name**: `api.v1.facility.bookings.show`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $booking`
- **Eager Loading (`with`/`load`)**: `['user:id,name', 'space:id,building_id,kind,code,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/bookings/{id}/cancel`

- **Route Name**: `api.v1.facility.bookings.cancel`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\CancelBookingRequest`
  - **Regole**:
    - `reason`: `['nullable', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'cancelBooking', $booking`
- **Eager Loading (`with`/`load`)**: `['user:id,name', 'space:id,building_id,kind,code,name']`
- **Service / Action Calls**: `$this->bookings->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/bookings/{id}/check-in`

- **Route Name**: `api.v1.facility.bookings.check-in`
- **Action**: `Modules\Facility\Http\Controllers\BookingController@checkIn`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\BookingResource`
  - `id`: `$this->id`
  - `space_id`: `$this->space_id`
  - `series_id`: `$this->series_id`
  - `user_id`: `$this->user_id`
  - `user`: `$this->whenLoaded('user', fn(): ?array => $this->user === null ? null : ['id' => $this->user->id, 'name' => $this->user->name])`
  - `space`: `$this->whenLoaded('space', fn(): array => ['id' => $this->space->id, 'code' => $this->space->code, 'name' => $this->space->name, 'kind' => $this->space->kind, 'building_id' => $this->space->building_id])`
  - `title`: `$this->title`
  - `attendees`: `$this->attendees`
  - `starts_at`: `$this->starts_at->toIso8601String()`
  - `ends_at`: `$this->ends_at->toIso8601String()`
  - `status`: `$this->status`
  - `checked_in_at`: `$this->checked_in_at?->toIso8601String()`
  - `released_at`: `$this->released_at?->toIso8601String()`
  - `cancelled_at`: `$this->cancelled_at?->toIso8601String()`
  - `cancel_reason`: `$this->cancel_reason`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'checkIn', $booking`
- **Eager Loading (`with`/`load`)**: `['user:id,name', 'space:id,building_id,kind,code,name']`
- **Service / Action Calls**: `$this->bookings->checkIn()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/buildings`

- **Route Name**: `api.v1.facility.buildings.index`
- **Action**: `Modules\Facility\Http\Controllers\BuildingController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `active`
  - `q`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Facility\Http\Resources\BuildingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityBuilding::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/buildings`

- **Route Name**: `api.v1.facility.buildings.store`
- **Action**: `Modules\Facility\Http\Controllers\BuildingController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BuildingRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30', $this->uniqueInTenant('fac_buildings', 'code')]`
    - `name`: `['required', 'string', 'max:150']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BuildingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilityBuilding::class`
- **Service / Action Calls**: `$this->spaces->createBuilding()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/buildings/{id}`

- **Route Name**: `api.v1.facility.buildings.show`
- **Action**: `Modules\Facility\Http\Controllers\BuildingController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\BuildingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $building`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/buildings/{id}`

- **Route Name**: `api.v1.facility.buildings.update`
- **Action**: `Modules\Facility\Http\Controllers\BuildingController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\BuildingRequest`
  - **Regole**:
    - `code`: `['required', 'string', 'max:30', $this->uniqueInTenant('fac_buildings', 'code')]`
    - `name`: `['required', 'string', 'max:150']`
    - `city`: `['nullable', 'string', 'max:100']`
    - `country`: `['nullable', 'string', 'size:2', 'alpha']`
    - `notes`: `['nullable', 'string', 'max:2000']`
    - `is_active`: `['sometimes', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\BuildingResource`
  - `id`: `$this->id`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `city`: `$this->city`
  - `country`: `$this->country`
  - `notes`: `$this->notes`
  - `is_active`: `$this->is_active`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $building`
- **Service / Action Calls**: `$this->spaces->updateBuilding()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/facility/buildings/{id}`

- **Route Name**: `api.v1.facility.buildings.destroy`
- **Action**: `Modules\Facility\Http\Controllers\BuildingController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $building`
- **Service / Action Calls**: `$this->spaces->deleteBuilding()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/buildings/{id}/tree`

- **Route Name**: `api.v1.facility.buildings.tree`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@tree`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $building`
- **Service / Action Calls**: `$this->spaces->tree()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/inspection-templates`

- **Route Name**: `api.v1.facility.inspection-templates.index`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `active`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `frequency`: `$this->frequency`
  - `interval_count`: `$this->interval_count`
  - `checklist`: `$this->checklist`
  - `assignee_id`: `$this->assignee_id`
  - `next_due_date`: `$this->next_due_date->toDateString()`
  - `lead_days`: `$this->lead_days`
  - `last_generated_on`: `$this->last_generated_on?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', FacilityInspectionTemplate::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/inspection-templates`

- **Route Name**: `api.v1.facility.inspection-templates.store`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\InspectionTemplateRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `building_id`: `['nullable', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `frequency`: `['required', Rule::in(FacilityInspectionTemplate::Frequencies)]`
    - `interval_count`: `['sometimes', 'integer', 'min:1', 'max:52']`
    - `checklist`: `['required', 'array', 'min:1', 'max:100']`
    - `checklist.*.key`: `['nullable', 'string', 'max:60']`
    - `checklist.*.label`: `['required', 'string', 'max:190']`
    - `checklist.*.type`: `['sometimes', Rule::in(FacilityInspectionTemplate::ItemTypes)]`
    - `checklist.*.required`: `['sometimes', 'boolean']`
    - `assignee_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `next_due_date`: `['required', 'date_format:Y-m-d']`
    - `lead_days`: `['sometimes', 'integer', 'min:0', 'max:' . InspectionService::MaxLeadDays]`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `frequency`: `$this->frequency`
  - `interval_count`: `$this->interval_count`
  - `checklist`: `$this->checklist`
  - `assignee_id`: `$this->assignee_id`
  - `next_due_date`: `$this->next_due_date->toDateString()`
  - `lead_days`: `$this->lead_days`
  - `last_generated_on`: `$this->last_generated_on?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilityInspectionTemplate::class`
- **Service / Action Calls**: `$this->inspections->createTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/facility/inspection-templates/generate`

- **Route Name**: `api.v1.facility.inspection-templates.generate`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@generate`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\GenerateInspectionsRequest`
  - **Regole**:
    - `as_of`: `['nullable', 'date_format:Y-m-d']`
    - `template_id`: `['nullable', 'uuid', $this->tenantOwns('fac_inspection_templates')]`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilityInspectionTemplate::class`
- **Service / Action Calls**: `$this->inspections->generateDue()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/inspection-templates/{id}`

- **Route Name**: `api.v1.facility.inspection-templates.show`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `frequency`: `$this->frequency`
  - `interval_count`: `$this->interval_count`
  - `checklist`: `$this->checklist`
  - `assignee_id`: `$this->assignee_id`
  - `next_due_date`: `$this->next_due_date->toDateString()`
  - `lead_days`: `$this->lead_days`
  - `last_generated_on`: `$this->last_generated_on?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $template`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/inspection-templates/{id}`

- **Route Name**: `api.v1.facility.inspection-templates.update`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\InspectionTemplateRequest`
  - **Regole**:
    - `name`: `['required', 'string', 'max:150']`
    - `building_id`: `['nullable', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `frequency`: `['required', Rule::in(FacilityInspectionTemplate::Frequencies)]`
    - `interval_count`: `['sometimes', 'integer', 'min:1', 'max:52']`
    - `checklist`: `['required', 'array', 'min:1', 'max:100']`
    - `checklist.*.key`: `['nullable', 'string', 'max:60']`
    - `checklist.*.label`: `['required', 'string', 'max:190']`
    - `checklist.*.type`: `['sometimes', Rule::in(FacilityInspectionTemplate::ItemTypes)]`
    - `checklist.*.required`: `['sometimes', 'boolean']`
    - `assignee_id`: `['nullable', 'uuid', $this->tenantMember()]`
    - `next_due_date`: `['required', 'date_format:Y-m-d']`
    - `lead_days`: `['sometimes', 'integer', 'min:0', 'max:' . InspectionService::MaxLeadDays]`
    - `is_active`: `['sometimes', 'boolean']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionTemplateResource`
  - `id`: `$this->id`
  - `name`: `$this->name`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `frequency`: `$this->frequency`
  - `interval_count`: `$this->interval_count`
  - `checklist`: `$this->checklist`
  - `assignee_id`: `$this->assignee_id`
  - `next_due_date`: `$this->next_due_date->toDateString()`
  - `lead_days`: `$this->lead_days`
  - `last_generated_on`: `$this->last_generated_on?->toDateString()`
  - `is_active`: `$this->is_active`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $template`
- **Service / Action Calls**: `$this->inspections->updateTemplate()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/facility/inspection-templates/{id}`

- **Route Name**: `api.v1.facility.inspection-templates.destroy`
- **Action**: `Modules\Facility\Http\Controllers\InspectionTemplateController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $template`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/inspections`

- **Route Name**: `api.v1.facility.inspections.index`
- **Action**: `Modules\Facility\Http\Controllers\InspectionController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mine`
  - `open`
  - `overdue`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(FacilityInspection::Statuses)]`
  - `assignee_id`: `['nullable', 'uuid']`
  - `building_id`: `['nullable', 'uuid']`
  - `template_id`: `['nullable', 'uuid']`
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`
  - `mine`: `['nullable', 'boolean']`
  - `open`: `['nullable', 'boolean']`
  - `overdue`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', FacilityInspection::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/inspections/{id}`

- **Route Name**: `api.v1.facility.inspections.show`
- **Action**: `Modules\Facility\Http\Controllers\InspectionController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $inspection`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/inspections/{id}/cancel`

- **Route Name**: `api.v1.facility.inspections.cancel`
- **Action**: `Modules\Facility\Http\Controllers\InspectionController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $inspection`
- **Service / Action Calls**: `$this->inspections->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/inspections/{id}/complete`

- **Route Name**: `api.v1.facility.inspections.complete`
- **Action**: `Modules\Facility\Http\Controllers\InspectionController@complete`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\CompleteInspectionRequest`
  - `prepareForValidation()`: `$answers = $this->input('answers');
if (is_array($answers)) {
    foreach ($answers as $index => $answer) {
        if (is_array($answer) && isset($answer['value']) && is_scalar($answer['value'])) {
            $answers[$index]['value'] = (string) $answer['value'];
        }
    }
    $this->merge(['answers' => $answers]);
}`
  - **Regole**:
    - `answers`: `['required', 'array', 'min:1', 'max:100']`
    - `answers.*.key`: `['required', 'string', 'max:60']`
    - `answers.*.result`: `['nullable', Rule::in(['pass', 'fail', 'na'])]`
    - `answers.*.value`: `['nullable', 'string', 'max:500']`
    - `answers.*.notes`: `['nullable', 'string', 'max:1000']`
    - `notes`: `['nullable', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $inspection`
- **Service / Action Calls**: `$this->inspections->complete()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/inspections/{id}/start`

- **Route Name**: `api.v1.facility.inspections.start`
- **Action**: `Modules\Facility\Http\Controllers\InspectionController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\InspectionResource`
  - `id`: `$this->id`
  - `template_id`: `$this->template_id`
  - `number`: `$this->number`
  - `title`: `$this->title`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `assignee_id`: `$this->assignee_id`
  - `due_date`: `$this->due_date->toDateString()`
  - `status`: `$this->status`
  - `result`: `$this->result`
  - `checklist`: `$this->checklist`
  - `started_at`: `$this->started_at?->toIso8601String()`
  - `completed_at`: `$this->completed_at?->toIso8601String()`
  - `completed_by`: `$this->completed_by`
  - `notes`: `$this->notes`
  - `service_request_id`: `$this->service_request_id`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $inspection`
- **Service / Action Calls**: `$this->inspections->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/meters`

- **Route Name**: `api.v1.facility.meters.index`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `active`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `building_id`: `['nullable', 'uuid']`
  - `kind`: `['nullable', Rule::in(FacilityMeter::Kinds)]`
  - `active`: `['nullable', 'boolean']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `tariff_per_unit`: `$this->tariff_per_unit`
  - `currency`: `$this->currency`
  - `rollover_value`: `$this->rollover_value`
  - `is_active`: `$this->is_active`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `last_read_on`: `$this->last_read_on?->toDateString()`
  - `last_value`: `$this->last_value`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', FacilityMeter::class`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/meters`

- **Route Name**: `api.v1.facility.meters.store`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\MeterRequest`
  - **Regole**:
    - `building_id`: `['required', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `kind`: `['required', Rule::in(FacilityMeter::Kinds)]`
    - `code`: `['required', 'string', 'max:40', $this->uniqueInTenant('fac_meters', 'code')]`
    - `name`: `['required', 'string', 'max:150']`
    - `unit`: `['required', 'string', 'max:10']`
    - `tariff_per_unit`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `currency`: `['sometimes', Rule::in(FacilityMeter::Currencies)]`
    - `rollover_value`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `is_active`: `['sometimes', 'boolean']`
    - `installed_on`: `['nullable', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `tariff_per_unit`: `$this->tariff_per_unit`
  - `currency`: `$this->currency`
  - `rollover_value`: `$this->rollover_value`
  - `is_active`: `$this->is_active`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `last_read_on`: `$this->last_read_on?->toDateString()`
  - `last_value`: `$this->last_value`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilityMeter::class`
- **Service / Action Calls**: `$this->meters->createMeter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/meters/summary`

- **Route Name**: `api.v1.facility.meters.summary`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@summary`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `year`: `['required', 'integer', 'between:2000,2100']`
  - `building_id`: `['nullable', 'uuid']`
  - `kind`: `['nullable', Rule::in(FacilityMeter::Kinds)]`

#### Response Schema (Status: 200, 401, 403, 422)
- **Inline Response**: `response()->json(['data' => $this->meters->monthlySummary((int) $filters['year'], $filters['building_id'] ?? null, $filters['kind'] ?? null)])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', FacilityMeter::class`
- **Service / Action Calls**: `$this->meters->monthlySummary()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/meters/{id}`

- **Route Name**: `api.v1.facility.meters.show`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `tariff_per_unit`: `$this->tariff_per_unit`
  - `currency`: `$this->currency`
  - `rollover_value`: `$this->rollover_value`
  - `is_active`: `$this->is_active`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `last_read_on`: `$this->last_read_on?->toDateString()`
  - `last_value`: `$this->last_value`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $meter`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/meters/{id}`

- **Route Name**: `api.v1.facility.meters.update`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\MeterRequest`
  - **Regole**:
    - `building_id`: `['required', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `kind`: `['required', Rule::in(FacilityMeter::Kinds)]`
    - `code`: `['required', 'string', 'max:40', $this->uniqueInTenant('fac_meters', 'code')]`
    - `name`: `['required', 'string', 'max:150']`
    - `unit`: `['required', 'string', 'max:10']`
    - `tariff_per_unit`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `currency`: `['sometimes', Rule::in(FacilityMeter::Currencies)]`
    - `rollover_value`: `['nullable', 'numeric', 'gt:0', 'max:9999999999999']`
    - `is_active`: `['sometimes', 'boolean']`
    - `installed_on`: `['nullable', 'date_format:Y-m-d']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `unit`: `$this->unit`
  - `tariff_per_unit`: `$this->tariff_per_unit`
  - `currency`: `$this->currency`
  - `rollover_value`: `$this->rollover_value`
  - `is_active`: `$this->is_active`
  - `installed_on`: `$this->installed_on?->toDateString()`
  - `last_read_on`: `$this->last_read_on?->toDateString()`
  - `last_value`: `$this->last_value`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $meter`
- **Service / Action Calls**: `$this->meters->updateMeter()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/facility/meters/{id}`

- **Route Name**: `api.v1.facility.meters.destroy`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $meter`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/meters/{id}/readings`

- **Route Name**: `api.v1.facility.meters.readings.index`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@readings`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `from`: `['nullable', 'date_format:Y-m-d']`
  - `to`: `['nullable', 'date_format:Y-m-d']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterReadingResource`
  - `id`: `$this->id`
  - `meter_id`: `$this->meter_id`
  - `read_on`: `$this->read_on->toDateString()`
  - `value`: `$this->value`
  - `consumption`: `$this->consumption`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `reading_type`: `$this->reading_type`
  - `recorded_by`: `$this->recorded_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $meter`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/meters/{id}/readings`

- **Route Name**: `api.v1.facility.meters.readings.store`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@recordReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\MeterReadingRequest`
  - **Regole**:
    - `read_on`: `['required', 'date_format:Y-m-d', 'before_or_equal:today']`
    - `value`: `['required', 'numeric', 'min:0', 'max:9999999999999']`
    - `reading_type`: `['sometimes', Rule::in(FacilityMeterReading::Types)]`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\MeterReadingResource`
  - `id`: `$this->id`
  - `meter_id`: `$this->meter_id`
  - `read_on`: `$this->read_on->toDateString()`
  - `value`: `$this->value`
  - `consumption`: `$this->consumption`
  - `cost`: `$this->cost`
  - `currency`: `$this->currency`
  - `reading_type`: `$this->reading_type`
  - `recorded_by`: `$this->recorded_by`
  - `notes`: `$this->notes`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $meter`
- **Service / Action Calls**: `$this->meters->recordReading()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `DELETE /api/v1/facility/meters/{id}/readings/{readingId}`

- **Route Name**: `api.v1.facility.meters.readings.destroy`
- **Action**: `Modules\Facility\Http\Controllers\MeterController@deleteReading`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`, `readingId`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $meter`
- **Service / Action Calls**: `$this->meters->deleteLatestReading()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/overview`

- **Route Name**: `api.v1.facility.overview`
- **Action**: `Modules\Facility\Http\Controllers\OverviewController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => ['buildings' => FacilityBuilding::query()->where('is_active', true)->count(), 'spaces' => FacilitySpace::query()->where('is_active', true)->count(), 'bookable_spaces' => FacilitySpace::query()->where('is_active', true)->where('is_bookable', true)->count(), 'bookings_today' => FacilityBooking::query()->whereIn('status', FacilityBooking::OccupyingStatuses)->where('starts_at', '>=', $today->utc())->where('starts_at', '<', $today->addDay()->utc())->count(), 'my_upcoming_bookings' => FacilityBooking::query()->where('user_id', $this->actorId())->where('status', FacilityBooking::Booked)`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityBuilding::class`
- **Service / Action Calls**: `$this->policy->isOperator()`, `$this->clock->today()`, `$this->requests->board()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/service-requests`

- **Route Name**: `api.v1.facility.service-requests.index`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `mine`
  - `open`
  - `overdue`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `status`: `['nullable', Rule::in(FacilityServiceRequest::Statuses)]`
  - `category`: `['nullable', Rule::in(FacilityServiceRequest::Categories)]`
  - `priority`: `['nullable', Rule::in(FacilityServiceRequest::Priorities)]`
  - `assignee_id`: `['nullable', 'uuid']`
  - `building_id`: `['nullable', 'uuid']`
  - `mine`: `['nullable', 'boolean']`
  - `open`: `['nullable', 'boolean']`
  - `overdue`: `['nullable', 'boolean']`
  - `q`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\ServiceRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `category`: `$this->category`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `requester_id`: `$this->requester_id`
  - `assignee_id`: `$this->assignee_id`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $this->requester === null ? null : ['id' => $this->requester->id, 'name' => $this->requester->name])`
  - `assignee`: `$this->whenLoaded('assignee', fn(): ?array => $this->assignee === null ? null : ['id' => $this->assignee->id, 'name' => $this->assignee->name])`
  - `asset_id`: `$this->asset_id`
  - `work_order_id`: `$this->work_order_id`
  - `inspection_id`: `$this->inspection_id`
  - `due_at`: `$this->due_at->toIso8601String()`
  - `is_overdue`: `$this->isOverdue()`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `hold_reason`: `$this->hold_reason`
  - `resolution_notes`: `$this->resolution_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityServiceRequest::class`
- **Eager Loading (`with`/`load`)**: `['requester:id,name', 'assignee:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests`

- **Route Name**: `api.v1.facility.service-requests.store`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ServiceRequestRequest`
  - **Regole**:
    - `category`: `['required', Rule::in(FacilityServiceRequest::Categories)]`
    - `priority`: `['sometimes', Rule::in(FacilityServiceRequest::Priorities)]`
    - `title`: `['required', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `building_id`: `['nullable', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\ServiceRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `category`: `$this->category`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `requester_id`: `$this->requester_id`
  - `assignee_id`: `$this->assignee_id`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $this->requester === null ? null : ['id' => $this->requester->id, 'name' => $this->requester->name])`
  - `assignee`: `$this->whenLoaded('assignee', fn(): ?array => $this->assignee === null ? null : ['id' => $this->assignee->id, 'name' => $this->assignee->name])`
  - `asset_id`: `$this->asset_id`
  - `work_order_id`: `$this->work_order_id`
  - `inspection_id`: `$this->inspection_id`
  - `due_at`: `$this->due_at->toIso8601String()`
  - `is_overdue`: `$this->isOverdue()`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `hold_reason`: `$this->hold_reason`
  - `resolution_notes`: `$this->resolution_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'create', FacilityServiceRequest::class`
- **Eager Loading (`with`/`load`)**: `['requester:id,name', 'assignee:id,name']`
- **Service / Action Calls**: `$this->requests->create()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/service-requests/board`

- **Route Name**: `api.v1.facility.service-requests.board`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@board`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403)
- **Inline Response**: `response()->json(['data' => $this->requests->board($this->policy->isOperator($this->actor()) ? null : $this->actorId())])`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilityServiceRequest::class`
- **Service / Action Calls**: `$this->requests->board()`, `$this->policy->isOperator()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/service-requests/{id}`

- **Route Name**: `api.v1.facility.service-requests.show`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\ServiceRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `category`: `$this->category`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `requester_id`: `$this->requester_id`
  - `assignee_id`: `$this->assignee_id`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $this->requester === null ? null : ['id' => $this->requester->id, 'name' => $this->requester->name])`
  - `assignee`: `$this->whenLoaded('assignee', fn(): ?array => $this->assignee === null ? null : ['id' => $this->assignee->id, 'name' => $this->assignee->name])`
  - `asset_id`: `$this->asset_id`
  - `work_order_id`: `$this->work_order_id`
  - `inspection_id`: `$this->inspection_id`
  - `due_at`: `$this->due_at->toIso8601String()`
  - `is_overdue`: `$this->isOverdue()`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `hold_reason`: `$this->hold_reason`
  - `resolution_notes`: `$this->resolution_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['requester:id,name', 'assignee:id,name']`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/service-requests/{id}`

- **Route Name**: `api.v1.facility.service-requests.update`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ServiceRequestRequest`
  - **Regole**:
    - `category`: `['required', Rule::in(FacilityServiceRequest::Categories)]`
    - `priority`: `['sometimes', Rule::in(FacilityServiceRequest::Priorities)]`
    - `title`: `['required', 'string', 'max:190']`
    - `description`: `['nullable', 'string', 'max:4000']`
    - `building_id`: `['nullable', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `space_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\ServiceRequestResource`
  - `id`: `$this->id`
  - `number`: `$this->number`
  - `category`: `$this->category`
  - `priority`: `$this->priority`
  - `status`: `$this->status`
  - `title`: `$this->title`
  - `description`: `$this->description`
  - `building_id`: `$this->building_id`
  - `space_id`: `$this->space_id`
  - `requester_id`: `$this->requester_id`
  - `assignee_id`: `$this->assignee_id`
  - `requester`: `$this->whenLoaded('requester', fn(): ?array => $this->requester === null ? null : ['id' => $this->requester->id, 'name' => $this->requester->name])`
  - `assignee`: `$this->whenLoaded('assignee', fn(): ?array => $this->assignee === null ? null : ['id' => $this->assignee->id, 'name' => $this->assignee->name])`
  - `asset_id`: `$this->asset_id`
  - `work_order_id`: `$this->work_order_id`
  - `inspection_id`: `$this->inspection_id`
  - `due_at`: `$this->due_at->toIso8601String()`
  - `is_overdue`: `$this->isOverdue()`
  - `assigned_at`: `$this->assigned_at?->toIso8601String()`
  - `responded_at`: `$this->responded_at?->toIso8601String()`
  - `resolved_at`: `$this->resolved_at?->toIso8601String()`
  - `closed_at`: `$this->closed_at?->toIso8601String()`
  - `hold_reason`: `$this->hold_reason`
  - `resolution_notes`: `$this->resolution_notes`
  - `created_at`: `$this->created_at?->toIso8601String()`
  - `updated_at`: `$this->updated_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `['requester:id,name', 'assignee:id,name']`
- **Service / Action Calls**: `$this->requests->update()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/assign`

- **Route Name**: `api.v1.facility.service-requests.assign`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@assign`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\AssignRequestRequest`
  - **Regole**:
    - `assignee_id`: `['required', 'uuid', $this->tenantMember()]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->assign()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/cancel`

- **Route Name**: `api.v1.facility.service-requests.cancel`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@cancel`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->requests->cancel()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/close`

- **Route Name**: `api.v1.facility.service-requests.close`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@close`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->close()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/service-requests/{id}/comments`

- **Route Name**: `api.v1.facility.service-requests.comments.index`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@comments`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\RequestCommentResource`
  - `id`: `$this->id`
  - `service_request_id`: `$this->service_request_id`
  - `author_id`: `$this->author_id`
  - `author`: `$this->whenLoaded('author', fn(): ?array => $this->author === null ? null : ['id' => $this->author->id, 'name' => $this->author->name])`
  - `body`: `$this->body`
  - `is_internal`: `$this->is_internal`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'author:id,name'`
- **Service / Action Calls**: `$this->policy->isOperator()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/comments`

- **Route Name**: `api.v1.facility.service-requests.comments.store`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@addComment`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\RequestCommentRequest`
  - **Regole**:
    - `body`: `['required', 'string', 'max:4000']`
    - `is_internal`: `['sometimes', 'boolean']`

#### Response Schema (Status: 201, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\RequestCommentResource`
  - `id`: `$this->id`
  - `service_request_id`: `$this->service_request_id`
  - `author_id`: `$this->author_id`
  - `author`: `$this->whenLoaded('author', fn(): ?array => $this->author === null ? null : ['id' => $this->author->id, 'name' => $this->author->name])`
  - `body`: `$this->body`
  - `is_internal`: `$this->is_internal`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Eager Loading (`with`/`load`)**: `'author:id,name'`
- **Service / Action Calls**: `$this->policy->isOperator()`, `$this->requests->comment()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/hold`

- **Route Name**: `api.v1.facility.service-requests.hold`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@hold`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ReasonRequest`
  - **Regole**:
    - `reason`: `['required', 'string', 'max:255']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->hold()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/link-work-order`

- **Route Name**: `api.v1.facility.service-requests.link-work-order`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@linkWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\LinkWorkOrderRequest`
  - **Regole**:
    - `work_order_id`: `['required', 'uuid']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->linkWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/raise-work-order`

- **Route Name**: `api.v1.facility.service-requests.raise-work-order`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@raiseWorkOrder`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\RaiseWorkOrderRequest`
  - **Regole**:
    - `asset_id`: `['nullable', 'uuid', $this->tenantOwns('eam_fixed_assets')]`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->raiseWorkOrder()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/reopen`

- **Route Name**: `api.v1.facility.service-requests.reopen`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@reopen`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Service / Action Calls**: `$this->requests->reopen()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/resolve`

- **Route Name**: `api.v1.facility.service-requests.resolve`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@resolve`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\ResolveRequestRequest`
  - **Regole**:
    - `resolution_notes`: `['required', 'string', 'max:4000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->resolve()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/service-requests/{id}/start`

- **Route Name**: `api.v1.facility.service-requests.start`
- **Action**: `Modules\Facility\Http\Controllers\ServiceRequestController@start`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'operate', $serviceRequest`
- **Service / Action Calls**: `$this->requests->start()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/spaces`

- **Route Name**: `api.v1.facility.spaces.index`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@index`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno
- **GridQuery (`gridPaginate`)**: `page`, `per_page` (default 25, max 200), `sort_by`, `sort_dir` (`asc`|`desc`), `filter[<col>][]`, `filter_like[<col>]`, `grid_group_by`, `grid_values`, `grid_scope=filtered`.
- **Query/Input Estratti**:
  - `bookable`
  - `active`

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `building_id`: `['nullable', 'uuid']`
  - `parent_id`: `['nullable', 'uuid']`
  - `kind`: `['nullable', Rule::in(FacilitySpace::Kinds)]`
  - `bookable`: `['nullable', 'boolean']`
  - `active`: `['nullable', 'boolean']`
  - `q`: `['nullable', 'string', 'max:100']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilitySpace::class`
- **Eager Loading (`with`/`load`)**: `'building:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `POST /api/v1/facility/spaces`

- **Route Name**: `api.v1.facility.spaces.store`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@store`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\SpaceRequest`
  - **Regole**:
    - `building_id`: `['required', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `kind`: `['required', Rule::in(FacilitySpace::Kinds)]`
    - `code`: `['required', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:150']`
    - `floor_level`: `['nullable', 'integer', 'between:-20,200']`
    - `capacity`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `area_sqm`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `is_bookable`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `amenities`: `['nullable', 'array', 'max:30']`
    - `amenities.*`: `['string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 201, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', FacilitySpace::class`
- **Service / Action Calls**: `$this->spaces->createSpace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `201` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/spaces/available`

- **Route Name**: `api.v1.facility.spaces.available`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@available`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: nessuno

#### Request Schema & Regole di Validazione
- **Validazione Inline (`validate` / `Validator::make`)**:
  - `starts_at`: `['required', 'date']`
  - `ends_at`: `['required', 'date', 'after:starts_at']`
  - `building_id`: `['nullable', 'uuid']`
  - `kind`: `['nullable', Rule::in(FacilitySpace::BookableKinds)]`
  - `min_capacity`: `['nullable', 'integer', 'min:1']`

#### Response Schema (Status: 200, 401, 403, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'viewAny', FacilitySpace::class`
- **Service / Action Calls**: `$this->bookings->availableSpaces()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `GET|HEAD /api/v1/facility/spaces/{id}`

- **Route Name**: `api.v1.facility.spaces.show`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@show`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 200, 401, 403, 404)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'view', $space`
- **Eager Loading (`with`/`load`)**: `'building:id,code,name'`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `PUT /api/v1/facility/spaces/{id}`

- **Route Name**: `api.v1.facility.spaces.update`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@update`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- **FormRequest**: `Modules\Facility\Http\Requests\SpaceRequest`
  - **Regole**:
    - `building_id`: `['required', 'uuid', $this->tenantOwns('fac_buildings')]`
    - `parent_id`: `['nullable', 'uuid', $this->tenantOwns('fac_spaces')]`
    - `kind`: `['required', Rule::in(FacilitySpace::Kinds)]`
    - `code`: `['required', 'string', 'max:40']`
    - `name`: `['required', 'string', 'max:150']`
    - `floor_level`: `['nullable', 'integer', 'between:-20,200']`
    - `capacity`: `['nullable', 'integer', 'min:1', 'max:100000']`
    - `area_sqm`: `['nullable', 'numeric', 'min:0', 'max:99999999']`
    - `is_bookable`: `['sometimes', 'boolean']`
    - `is_active`: `['sometimes', 'boolean']`
    - `amenities`: `['nullable', 'array', 'max:30']`
    - `amenities.*`: `['string', 'max:60']`
    - `notes`: `['nullable', 'string', 'max:2000']`

#### Response Schema (Status: 200, 401, 403, 404, 422)
- **JsonResource**: `Modules\Facility\Http\Resources\SpaceResource`
  - `id`: `$this->id`
  - `building_id`: `$this->building_id`
  - `parent_id`: `$this->parent_id`
  - `kind`: `$this->kind`
  - `code`: `$this->code`
  - `name`: `$this->name`
  - `floor_level`: `$this->floor_level`
  - `capacity`: `$this->capacity`
  - `area_sqm`: `$this->area_sqm`
  - `is_bookable`: `$this->is_bookable`
  - `is_active`: `$this->is_active`
  - `amenities`: `$this->amenities ?? []`
  - `notes`: `$this->notes`
  - `building`: `$this->whenLoaded('building', fn(): array => ['id' => $this->building->id, 'code' => $this->building->code, 'name' => $this->building->name])`
  - `created_at`: `$this->created_at?->toIso8601String()`

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $space`
- **Service / Action Calls**: `$this->spaces->updateSpace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Edge Case: `422` payload non valido / violazione regole di validazione
  - Happy Path: esecuzione completa con stato `200` e verifica persistenza/risposta.

### `DELETE /api/v1/facility/spaces/{id}`

- **Route Name**: `api.v1.facility.spaces.destroy`
- **Action**: `Modules\Facility\Http\Controllers\SpaceController@destroy`
- **Middleware**: `api`, `Illuminate\Auth\Middleware\Authenticate:sanctum`, `tenant`, `App\Http\Middleware\SetLocale`, `Enterprise\MultiTenant\Http\Middleware\EnsureModuleAccess:facility`

#### Parametri di Route e Query String
- **Route Params**: `id`

#### Request Schema & Regole di Validazione
- Nessuna validazione `FormRequest` o inline rilevata.

#### Response Schema (Status: 204, 401, 403, 404)
- Risposta standard `{success, message, data}` / stream / download.

#### Logica di Business e Matrice Branch (Coverage 90–100%)
- **Transazione DB**: No
- **Policy / Authorize**: `'manage', $space`
- **Service / Action Calls**: `$this->spaces->deleteSpace()`
- **Matrice Branch & Edge Case da Testare**:
  - Edge Case: `401` utente non autenticato / sessione scaduta
  - Edge Case: `403` permesso/ruolo/tenant non autorizzato
  - Edge Case: `404` risorsa inesistente o appartenente ad altro tenant
  - Happy Path: esecuzione completa con stato `204` e verifica persistenza/risposta.

